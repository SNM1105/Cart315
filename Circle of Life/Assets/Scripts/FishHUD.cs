
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FishHUD : MonoBehaviour
{
    [Header("Player References")]
    public FishSize fishSize;
    public FishEating fishEating;
    public FishReproduction fishReproduction;
    public FishController fishController;

    [Header("UI References")]
    public TMP_Text scoreText;
    public TMP_Text generationText;
    public TMP_Text growthText;
    public TMP_Text eggPrompt;
    public Image growthBarFill;
    public TMP_Text protectionText;

    [Header("Stamina UI")]
    public TMP_Text staminaText;
    public Image staminaBarFill;

    void Update()
    {
        if (!fishSize.gameObject.activeInHierarchy)
        {
            gameObject.SetActive(false);
            return;
        }

        scoreText.text = "Fish eaten: " + fishEating.score;

        generationText.text =
            "Generation: " + fishReproduction.generation;

        // Growth
        float growth = Mathf.InverseLerp(
            fishReproduction.startingSize,
            fishSize.maxSize,
            fishSize.size
        );

        growthBarFill.fillAmount = growth;

        growthText.text =
            "Growth: " +
            Mathf.RoundToInt(growth * 100f) + "%";

        // Stamina
        float stamina =
            fishController.currentStamina /
            fishController.maxStamina;

        staminaBarFill.fillAmount = stamina;

        staminaText.text =
            "Stamina: " +
            Mathf.RoundToInt(stamina * 100f) + "%";

        // Egg prompt
        bool fullyGrown =
            fishSize.size >= fishSize.maxSize;

        eggPrompt.gameObject.SetActive(
            fullyGrown && fishEating.enabled
        );

        protectionText.gameObject.SetActive(
            fishEating.IsProtected
        );
    }
}
