
using UnityEngine;

public class FishTailAnimation : MonoBehaviour
{
    public float swingSpeed = 8f;
    public float swingAngle = 45f;

    private Quaternion originalRotation;
    private float offset;

    void Start()
    {
        originalRotation = transform.localRotation;
        offset = Random.Range(0f, 6.28f);
    }

    void Update()
    {
        float angle = Mathf.Sin(
            Time.time * swingSpeed + offset
        ) * swingAngle;

        transform.localRotation =
            originalRotation *
            Quaternion.Euler(0f, angle, 0f);
    }
}
