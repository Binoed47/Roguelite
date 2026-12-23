using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameMenu : MonoBehaviour
{
    [SerializeField] Text title;
    [SerializeField] Text subtitle;
    [SerializeField] Text primary;
    [SerializeField] Text hint;
    [SerializeField] GameObject backdrop;
    [SerializeField] GameObject newRun;
    [SerializeField] GameObject home;
    [SerializeField] GameObject help;

    WaveSpawner waves;
    bool lost;
    static bool quickStart;

    public void Setup(WaveSpawner spawner)
    {
        waves = spawner;
        Time.timeScale = 0;
        if (quickStart)
        {
            quickStart = false;
            Play();
        }
    }

    void Update()
    {
        Keyboard keys = Keyboard.current;
        if (keys == null)
            return;

        if (keys.enterKey.wasPressedThisFrame)
            Play();
        else if (lost && keys.rKey.wasPressedThisFrame)
            NewRun();
        else if (lost && keys.escapeKey.wasPressedThisFrame)
            MainMenu();
    }

    public void GameOver(string place, int wave)
    {
        lost = true;
        Time.timeScale = 0;
        title.text = "GAME OVER";
        subtitle.text = $"{place}    /    WAVE {wave}";
        primary.text = "RETRY LOCATION";
        hint.text = "ENTER RETRY    R NEW RUN    ESC MENU";
        backdrop.SetActive(false);
        newRun.SetActive(true);
        home.SetActive(true);
        help.SetActive(false);
        gameObject.SetActive(true);
    }

    public void Play()
    {
        gameObject.SetActive(false);
        if (lost)
            waves.RetryLocation();
        else
            waves.StartRun();
    }

    public void NewRun()
    {
        Reload(true);
    }

    public void MainMenu()
    {
        Reload(false);
    }

    void Reload(bool startNow)
    {
        quickStart = startNow;
        Time.timeScale = 1;
        SceneManager.LoadScene("PracticeRoom");
    }
}
