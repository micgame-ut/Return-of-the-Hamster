using UnityEditor;
using UnityEngine;

// Editor tool: Tools > Bake Sky Cubemaps. Renders the live sky material into HDR cubemaps, each
// with a different cloud offset, and saves them in Assets/Resources/Skies.
public static class SkyBaker
{
    private const string SourceMaterialPath = "Assets/Shaders/StarrySkyVolumeMat.mat";
    private const string OutputFolder = "Assets/Resources/Skies";
    private const int FaceSize = 1024;
    private const int SkyCount = 6;
    private const int Supersample = 2;
    private const float StarAmount = 0.05f;
    private const float StarSize = 0.10f;
    private const float OffsetRange = 427f;   // one full repeat of the baked cloud noise, as in SkyboxSpeedController
    private const float NoGlowSize = 0.00001f;   // the glow grows with the planet, so it is drawn live and kept out of the bake; this is the smallest size the shader accepts

    private static readonly Vector3[] FaceDirections = { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
    private static readonly Vector3[] FaceUps = { Vector3.up, Vector3.up, Vector3.back, Vector3.forward, Vector3.up, Vector3.up };

    [MenuItem("Tools/Bake Sky Cubemaps")]
    private static void Bake()
    {
        Material source = AssetDatabase.LoadAssetAtPath<Material>(SourceMaterialPath);
        if (source == null) { Debug.LogError("SkyBaker: missing " + SourceMaterialPath); return; }
        if (!AssetDatabase.IsValidFolder("Assets/Resources")) AssetDatabase.CreateFolder("Assets", "Resources");
        if (!AssetDatabase.IsValidFolder(OutputFolder)) AssetDatabase.CreateFolder("Assets/Resources", "Skies");

        Material sky = new Material(source);
        var cameraObject = new GameObject("SkyBakerCamera", typeof(Camera), typeof(Skybox));
        var target = new RenderTexture(FaceSize * Supersample, FaceSize * Supersample, 24, RenderTextureFormat.ARGBHalf);
        try
        {
            Camera camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.Skybox;
            camera.cullingMask = 0;
            camera.allowHDR = true;
            camera.fieldOfView = 90f;
            camera.aspect = 1f;
            cameraObject.GetComponent<Skybox>().material = sky;

            sky.SetFloat("_Core_Glow_Size", NoGlowSize);
            sky.SetFloat("_Star_Blink_Speed", 0f);
            sky.SetFloat("_Star_Twinkle", 0f);
            sky.SetFloat("_Star_Amount", StarAmount);
            sky.SetFloat("_Star_Size", StarSize);

            for (int i = 0; i < SkyCount; i++)
            {
                sky.SetFloat("_ScrollOffset", (i + 0.5f) * OffsetRange / SkyCount);
                Cubemap raw = RenderFaces(camera, target);
                SaveCubemap(raw, OutputFolder + "/Sky_" + (i + 1) + ".asset");
                Object.DestroyImmediate(raw);
            }
            AssetDatabase.SaveAssets();
            Debug.Log("SkyBaker: baked " + SkyCount + " skies into " + OutputFolder);
        }
        finally
        {
            Object.DestroyImmediate(target);
            Object.DestroyImmediate(cameraObject);
            Object.DestroyImmediate(sky);
        }
    }

    private static Cubemap RenderFaces(Camera camera, RenderTexture target)
    {
        int size = target.width / Supersample;
        var raw = new Cubemap(size, TextureFormat.RGBAHalf, false);
        var face = new Texture2D(target.width, target.width, TextureFormat.RGBAHalf, false);
        camera.targetTexture = target;
        for (int i = 0; i < 6; i++)
        {
            camera.transform.rotation = Quaternion.LookRotation(FaceDirections[i], FaceUps[i]);
            camera.Render();
            RenderTexture.active = target;
            face.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
            raw.SetPixels(FlipVertically(Downsample(face.GetPixels(), target.width), size), (CubemapFace)i);
        }
        RenderTexture.active = null;
        camera.targetTexture = null;
        raw.Apply(false, false);
        Object.DestroyImmediate(face);
        return raw;
    }

    private static Color[] Downsample(Color[] pixels, int size)
    {
        int small = size / Supersample;
        var result = new Color[small * small];
        for (int y = 0; y < small; y++)
            for (int x = 0; x < small; x++)
            {
                Color sum = Color.clear;
                for (int dy = 0; dy < Supersample; dy++)
                    for (int dx = 0; dx < Supersample; dx++)
                        sum += pixels[(y * Supersample + dy) * size + x * Supersample + dx];
                result[y * small + x] = sum / (Supersample * Supersample);
            }
        return result;
    }

    private static Color[] FlipVertically(Color[] pixels, int size)
    {
        var flipped = new Color[pixels.Length];
        for (int y = 0; y < size; y++)
            System.Array.Copy(pixels, y * size, flipped, (size - 1 - y) * size, size);
        return flipped;
    }

    private static void SaveCubemap(Cubemap raw, string path)
    {
        var compressed = new Cubemap(raw.width, TextureFormat.BC6H, false);
        for (int i = 0; i < 6; i++)
        {
            var face = new Texture2D(raw.width, raw.width, TextureFormat.RGBAHalf, false);
            face.SetPixels(raw.GetPixels((CubemapFace)i));
            face.Apply();
            EditorUtility.CompressTexture(face, TextureFormat.BC6H, TextureCompressionQuality.Normal);
            compressed.SetPixelData(face.GetRawTextureData(), 0, (CubemapFace)i);
            Object.DestroyImmediate(face);
        }
        compressed.Apply(false, true);

        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(compressed, path);
    }
}
