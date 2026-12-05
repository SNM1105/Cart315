
using UnityEngine;

public class StartMenu : MonoBehaviour
{
    public GameObject startScreen;
    public GameObject hud;

    public FishController fishController;
    public FishEating fishEating;
    public FishReproduction fishReproduction;

    void Start()
    {
        Time.timeScale = 0f;

        startScreen.SetActive(true);
        hud.SetActive(false);

        fishController.enabled = false;
        fishEating.enabled = false;
        fishReproduction.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void PlayGame()
    {
        startScreen.SetActive(false);
        hud.SetActive(true);

        fishController.enabled = true;
        fishEating.enabled = true;
        fishReproduction.enabled = true;

        Time.timeScale = 1f;
    }
}
