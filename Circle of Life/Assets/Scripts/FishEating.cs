
using UnityEngine;

[RequireComponent(typeof(FishSize))]
public class FishEating : MonoBehaviour
{
    [Header("Eating and Growth")]
    public int score = 0;
    public float growthMultiplier = 0.15f;
    public float requiredSizeRatio = 1.1f;

    public GameManager gameManager;

    [Header("Spawn Protection")]
    public float protectionDuration = 5f;

    private float protectionEndTime;
    private FishSize mySize;
    private bool isDead = false;

    [Header("Eating Sound")]
    public AudioSource eatingAudioSource;
    public AudioClip eatingSound;

    public bool IsProtected =>
        Time.time < protectionEndTime;

    void Awake()
    {
        mySize = GetComponent<FishSize>();
    }

    public void ActivateProtection()
    {
        protectionEndTime = Time.time + protectionDuration;
    }

    void OnTriggerEnter(Collider other)
    {
        if (isDead || !enabled)
            return;

        FishSize otherFish = other.GetComponent<FishSize>();

        if (otherFish == null || otherFish == mySize)
            return;

        // Eat smaller fish
        if (mySize.size >= otherFish.size * requiredSizeRatio)
        {
            float growth = otherFish.size * growthMultiplier;

            // Play eating sound
            if (eatingAudioSource != null && eatingSound != null)
            {
                eatingAudioSource.pitch = Random.Range(0.9f, 1.1f);
                eatingAudioSource.PlayOneShot(eatingSound);
            }

            other.gameObject.SetActive(false);
            Destroy(other.gameObject);

            mySize.Grow(growth);
            score++;

            Debug.Log("Fish eaten! Score: " + score);
        }

        // Get eaten by bigger fish
        else if (
            otherFish.size >= mySize.size * requiredSizeRatio
            && !IsProtected
        )
        {
            isDead = true;
            gameManager.GameOver(score);
            gameObject.SetActive(false);
        }
    }
}
