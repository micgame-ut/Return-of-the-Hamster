using UnityEngine;

// Picks one of the baked skies at random when a level starts, never the one the last level used,
// and shows it as the skybox. Only the picked cubemap is loaded.
[DefaultExecutionOrder(-50)]
public class RandomSkybox : MonoBehaviour
{
    private static readonly int BakedSkyId = Shader.PropertyToID("_BakedSky");

    [Tooltip("The sky material that reads the baked cubemap (StarrySkyBakedMat). It becomes the skybox when the level starts.")]
    [SerializeField] private Material bakedSkyMaterial;

    [Tooltip("The folder inside a Resources folder that holds the baked skies, named Sky_1, Sky_2 and so on.")]
    [SerializeField] private string resourceFolder = "Skies";

    [Tooltip("How many baked skies are in that folder.")]
    [SerializeField, Min(1)] private int skyCount = 6;

    private static int lastIndex = -1;   // the sky the previous level used
    private Cubemap sky;

    private void Awake()
    {
        if (bakedSkyMaterial == null) return;

        int index = lastIndex < 0 || skyCount == 1
            ? Random.Range(0, skyCount)
            : (lastIndex + 1 + Random.Range(0, skyCount - 1)) % skyCount;
        lastIndex = index;

        sky = Resources.Load<Cubemap>(resourceFolder + "/Sky_" + (index + 1));
        if (sky == null)
        {
            Debug.LogWarning("RandomSkybox: no sky found at Resources/" + resourceFolder + "/Sky_" + (index + 1) + ". The live sky is used.");
            return;
        }

        Shader.SetGlobalTexture(BakedSkyId, sky);
        RenderSettings.skybox = bakedSkyMaterial;
    }

    private void OnDestroy()
    {
        if (sky == null || skyCount == 1) return;
        if (Shader.GetGlobalTexture(BakedSkyId) == sky) Shader.SetGlobalTexture(BakedSkyId, null);
        Resources.UnloadAsset(sky);
    }
}
