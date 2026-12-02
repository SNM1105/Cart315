
using UnityEngine;

public class FishAppearance : MonoBehaviour
{
    public Renderer body;
    public Renderer[] fins;

    public Color[] fishColors =
    {
        new Color(1f, 0.6f, 0.2f),
        new Color(0.2f, 0.6f, 1f),
        new Color(0.8f, 0.3f, 0.8f),
        new Color(1f, 0.3f, 0.3f),
        new Color(1f, 0.85f, 0.2f),
        new Color(0.2f, 0.8f, 0.6f)
    };

    void Start()
    {
        Color chosenColor =
            fishColors[Random.Range(0, fishColors.Length)];

        MaterialPropertyBlock properties =
            new MaterialPropertyBlock();

        properties.SetColor("_BaseColor", chosenColor);
        body.SetPropertyBlock(properties);

        Color finColor = chosenColor * 0.7f;
        finColor.a = 1f;

        properties.SetColor("_BaseColor", finColor);

        foreach (Renderer fin in fins)
        {
            fin.SetPropertyBlock(properties);
        }
    }
}
