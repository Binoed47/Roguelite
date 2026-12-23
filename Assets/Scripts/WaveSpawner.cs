using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class WaveSpawner : MonoBehaviour
{
    [SerializeField] PlayerHealth player;
    [SerializeField] Weapon weapon;
    [SerializeField] GameObject chaser;
    [SerializeField] GameObject rusher;
    [SerializeField] GameObject shooter;
    [SerializeField] Transform[] spawnPoints;
    [SerializeField] int firstWaveSize = 2;
    [SerializeField] float spawnDelay = 0.4f;
    [SerializeField] float waveDelay = 2f;
    [SerializeField] Text waveText;
    [SerializeField] Text locationText;
    [SerializeField] Text message;
    [SerializeField] Image curtain;
    [SerializeField] SpriteRenderer room;
    [SerializeField] Sprite[] locations;

    [SerializeField] GameObject browser;
    [SerializeField] Image[] previews;
    [SerializeField] Text heading;
    [SerializeField] Text controls;

    int location;
    int cleared;
    int enemiesAlive;
    int selected;
    int wave;
    int nextPoint;
    bool finished;
    GameMenu menu;

    public event Action RoomCleared;

    void Start()
    {
        player.Died += StopWaves;
        menu = Instantiate(Resources.Load<GameMenu>("GameMenu"), waveText.canvas.transform);
        menu.Setup(this);
    }

    public void StartRun()
    {
        BeginRoom(0);
    }

    public void RetryLocation()
    {
        BeginRoom(location);
    }

    void OnDestroy()
    {
        player.Died -= StopWaves;
    }

    void Update()
    {
        Keyboard keys = Keyboard.current;
        if (keys == null)
            return;

        if (!browser.activeInHierarchy)
        {
            if (Time.timeScale > 0 && keys.mKey.wasPressedThisFrame)
                OpenLocations();
            return;
        }

        int previous = selected;
        if (keys.upArrowKey.wasPressedThisFrame && selected >= 5)
            selected -= 5;
        if (keys.downArrowKey.wasPressedThisFrame && selected + 5 < locations.Length && selected + 5 <= cleared)
            selected += 5;
        if (keys.leftArrowKey.wasPressedThisFrame)
            selected = Mathf.Max(0, selected - 1);
        if (keys.rightArrowKey.wasPressedThisFrame)
            selected = Mathf.Min(selected + 1, Mathf.Min(cleared, locations.Length - 1));

        if (selected != previous)
            ShowLocations();
        if (keys.enterKey.wasPressedThisFrame)
            BeginRoom(selected);
        else if (!finished && (keys.mKey.wasPressedThisFrame || keys.escapeKey.wasPressedThisFrame))
        {
            browser.SetActive(false);
            curtain.gameObject.SetActive(false);
            Time.timeScale = 1;
        }
    }

    void OpenLocations()
    {
        message.gameObject.SetActive(false);
        browser.SetActive(true);
        selected = location;
        Time.timeScale = 0;
        curtain.gameObject.SetActive(true);
        ShowLocations();
    }

    void ShowLocations()
    {
        heading.text = $"LOCATIONS   <color=#FFCE73>{cleared} / {locations.Length} CLEAR</color>";
        if (finished)
            heading.text = "ALL LOCATIONS CLEAR";

        for (int i = 0; i < previews.Length; i++)
        {
            Image preview = previews[i];
            Image frame = preview.transform.parent.GetComponent<Image>();
            frame.color = new Color32(66, 75, 96, 255);
            preview.color = Color.white;
            if (i > cleared)
                preview.color = new Color32(48, 52, 72, 255);
            else if (i == selected)
                frame.color = new Color32(255, 190, 75, 255);
        }

        string action = "TRAVEL";
        if (selected == location)
            action = "RESTART";
        string keys = $"<color=#FFCE73>ENTER</color> {action}";
        if (cleared > 0)
            keys = "<color=#FFCE73>ARROWS</color> SELECT      " + keys;
        if (!finished)
            keys += "      <color=#FFCE73>ESC</color> RESUME";

        controls.text = $"{selected + 1}   {LocationName(selected)}      WAVES {selected * 2 + 1} AND {selected * 2 + 2}\n\n{keys}";
    }

    public void NextLocation()
    {
        if (location + 1 < locations.Length)
            BeginRoom(location + 1);
        else
        {
            finished = true;
            OpenLocations();
        }
    }

    void BeginRoom(int index)
    {
        StopAllCoroutines();
        finished = false;
        location = index;
        nextPoint = index % spawnPoints.Length;
        foreach (EnemyHealth enemy in FindObjectsByType<EnemyHealth>())
            Destroy(enemy.gameObject);
        foreach (Bullet shot in FindObjectsByType<Bullet>())
            Destroy(shot.gameObject);
        ClearShots();
        StartCoroutine(Travel());
    }

    IEnumerator Travel()
    {
        browser.SetActive(false);
        message.gameObject.SetActive(true);
        Time.timeScale = 0;
        curtain.gameObject.SetActive(true);
        message.text = $"LOCATION {location + 1}\n\n{LocationName(location)}";
        weapon.SetLocation(location);
        if (location == 0)
            message.text += "\n\nSPACE TO DASH WHILE MOVING";
        else if (location == 1 && weapon.Unlocked == 1)
        {
            weapon.UnlockNext();
            message.text += "\n\nSHOTGUN UNLOCKED";
        }
        else if (location == 3 && weapon.Unlocked == 2)
        {
            weapon.UnlockNext();
            message.text += "\n\nASSAULT RIFLE UNLOCKED";
        }

        room.sprite = locations[location];
        player.Rest();
        locationText.text = $"{location + 1}   {LocationName(location)}     <color=#FFCC65>M</color> LOCATIONS";
        waveText.text = $"WAVE {location * 2 + 1}";
        yield return new WaitForSecondsRealtime(1.2f);
        curtain.gameObject.SetActive(false);
        Time.timeScale = 1;
        StartCoroutine(SpawnWaves());
    }

    string LocationName(int index)
    {
        if (index == 0)
            return "KOI COURT";
        return locations[index].name;
    }

    void StopWaves()
    {
        StopAllCoroutines();
        ClearShots();
        menu.GameOver(LocationName(location), wave);
    }

    void ClearShots()
    {
        foreach (EnemyBullet shot in FindObjectsByType<EnemyBullet>())
            Destroy(shot.gameObject);
    }

    GameObject EnemyFor(int index)
    {
        if (wave == 1)
            return chaser;
        if (index % 4 == 0)
            return shooter;
        if (index % 4 == 1)
            return rusher;
        return chaser;
    }

    IEnumerator SpawnWaves()
    {
        wave = location * 2 + 1;
        yield return SpawnWave();
        yield return new WaitForSeconds(waveDelay);
        wave++;
        yield return SpawnWave();

        if (location < cleared)
        {
            NextLocation();
            yield break;
        }

        cleared++;
        RoomCleared?.Invoke();
    }

    IEnumerator SpawnWave()
    {
        waveText.text = $"WAVE {wave}";
        int count = firstWaveSize + wave - 1;
        int bonusHp = wave - 1 + 3 * location;
        int limit = Mathf.Min(4 + location, 7);
        enemiesAlive = 0;

        for (int i = 0; i < count; i++)
        {
            while (enemiesAlive >= limit)
                yield return null;

            Transform point = NextSpawn();
            while (Vector2.Distance(player.transform.position, point.position) < 3f)
            {
                yield return null;
                point = NextSpawn();
            }

            GameObject enemy = Instantiate(EnemyFor(i), point.position, Quaternion.identity);
            EnemyHealth health = enemy.GetComponent<EnemyHealth>();
            health.AddHealth(bonusHp);
            health.Died += EnemyDied;
            enemiesAlive++;
            if (i < count - 1)
                yield return new WaitForSeconds(spawnDelay);
        }

        while (enemiesAlive > 0)
            yield return null;

        ClearShots();
        waveText.text = $"WAVE {wave} CLEAR";
    }

    Transform NextSpawn()
    {
        Transform point = spawnPoints[nextPoint];
        nextPoint = (nextPoint + 1) % spawnPoints.Length;
        return point;
    }

    void EnemyDied()
    {
        enemiesAlive--;
    }
}
