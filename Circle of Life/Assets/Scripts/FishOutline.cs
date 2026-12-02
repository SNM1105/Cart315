
using UnityEngine;
using System.Collections.Generic;

public class FishOutline : MonoBehaviour
{
    public Material outlineMaterial;

    public Color edibleColor = Color.green;
    public Color predatorColor = Color.red;
    public Color neutralColor = Color.white;

    private FishSize mySize;
    private FishSize playerSize;
    private FishEating playerEating;

    private List<MeshRenderer> outlines =
        new List<MeshRenderer>();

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

        properties = new MaterialPropertyBlock();

        MeshFilter[] meshes =
            GetComponentsInChildren<MeshFilter>();

        foreach (MeshFilter mesh in meshes)
        {
            // Ignore the original sphere and the eyes
            if (mesh.transform == transform ||
                mesh.name.Contains("Eye") ||
                mesh.name.Contains("Pupil"))
                continue;

            GameObject outline = new GameObject("Outline");

            outline.transform.SetParent(
                mesh.transform, false
            );

            MeshFilter filter =
                outline.AddComponent<MeshFilter>();

            filter.sharedMesh = mesh.sharedMesh;

            MeshRenderer rend =
                outline.AddComponent<MeshRenderer>();

            rend.sharedMaterial = outlineMaterial;

            rend.shadowCastingMode =
                UnityEngine.Rendering.ShadowCastingMode.Off;

            rend.receiveShadows = false;

            outlines.Add(rend);
        }
    }

    void Update()
    {
        if (playerSize == null || playerEating == null)
            return;

        float ratio = playerEating.requiredSizeRatio;

        Color outlineColor = neutralColor;

        if (playerSize.size >= mySize.size * ratio)
        {
            outlineColor = edibleColor;
        }
        else if (mySize.size >= playerSize.size * ratio)
        {
            outlineColor = predatorColor;
        }

        properties.SetColor(
            "_OutlineColor", outlineColor
        );

        foreach (MeshRenderer rend in outlines)
        {
            rend.SetPropertyBlock(properties);
        }
    }
}
