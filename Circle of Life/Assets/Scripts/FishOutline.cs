
using UnityEngine;

public class FishOutline : MonoBehaviour
{
    public Material outlineMaterial;

    public Color edibleColor = Color.green;
    public Color predatorColor = Color.red;
    public Color neutralColor = Color.white;

    private FishSize mySize;
    private FishSize playerSize;
    private FishEating playerEating;

    private MeshRenderer outlineRenderer;
    private MaterialPropertyBlock properties;

    void Start()
    {
        mySize = GetComponent<FishSize>();

        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player == null)
            return;

        playerSize = player.GetComponent<FishSize>();
        playerEating = player.GetComponent<FishEating>();

        GameObject outline = new GameObject("Outline");

        outline.transform.SetParent(transform, false);

        MeshFilter meshFilter =
            outline.AddComponent<MeshFilter>();

        meshFilter.sharedMesh =
            GetComponent<MeshFilter>().sharedMesh;

        outlineRenderer =
            outline.AddComponent<MeshRenderer>();

        outlineRenderer.sharedMaterial = outlineMaterial;

        outlineRenderer.shadowCastingMode =
            UnityEngine.Rendering.ShadowCastingMode.Off;

        outlineRenderer.receiveShadows = false;

        properties = new MaterialPropertyBlock();
    }

    void Update()
    {
        if (playerSize == null || outlineRenderer == null)
            return;

        Color outlineColor;

        float ratio = playerEating.requiredSizeRatio;

        if (playerSize.size >= mySize.size * ratio)
        {
            outlineColor = edibleColor;
        }
        else if (mySize.size >= playerSize.size * ratio)
        {
            outlineColor = predatorColor;
        }
        else
        {
            outlineColor = neutralColor;
        }

        properties.SetColor("_OutlineColor", outlineColor);

        outlineRenderer.SetPropertyBlock(properties);
    }
}