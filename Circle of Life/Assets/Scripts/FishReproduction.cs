
using UnityEngine;
using System.Collections;

public class FishReproduction : MonoBehaviour
{
    public GameObject eggPrefab;

    public float startingSize = 0.6f;
    public float hatchTime = 3f;

    public int generation = 1;

    private FishSize fishSize;
    private FishController controller;
    private FishEating eating;
    private Rigidbody rb;

    private bool isHatching = false;

    void Start()
    {
        fishSize = GetComponent<FishSize>();
        controller = GetComponent<FishController>();
        eating = GetComponent<FishEating>();
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (isHatching)
            return;

        if (fishSize.size >= fishSize.maxSize)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                StartCoroutine(LayEgg());
            }
        }
    }

    IEnumerator LayEgg()
    {
        isHatching = true;

        controller.enabled = false;
        eating.enabled = false;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        Collider[] colliders = GetComponentsInChildren<Collider>();
        Renderer[] renderers = GetComponentsInChildren<Renderer>();

        foreach (Collider col in colliders)
            col.enabled = false;

        GameObject egg = Instantiate(
            eggPrefab,
            transform.position,
            Quaternion.identity
        );

        transform.localScale = new Vector3(
            startingSize,
            startingSize,
            startingSize * 2f
        );

        foreach (Renderer rend in renderers)
            rend.enabled = false;

        Debug.Log("Egg laid! Hatching...");

        yield return new WaitForSeconds(hatchTime);

        fishSize.size = startingSize;

        transform.localScale = new Vector3(
            startingSize,
            startingSize,
            startingSize * 2f
        );

        generation++;

        Destroy(egg);

        foreach (Renderer r in renderers)
        {
            r.enabled = r.gameObject != gameObject;
        }

        foreach (Collider col in colliders)
            col.enabled = true;

        controller.currentStamina = controller.maxStamina;

        eating.ActivateProtection();

        controller.enabled = true;
        eating.enabled = true;
        
        isHatching = false;

        Debug.Log("Generation: " + generation);
        Debug.Log("The circle of life continues!");
    }
}
