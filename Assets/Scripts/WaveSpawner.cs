using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class WaveSpawner : MonoBehaviour
{
    [SerializeField] PlayerHealth player;
    [SerializeField] GameObject chaser;
    [SerializeField] GameObject rusher;
    [SerializeField] GameObject shooter;
    [SerializeField] Transform[] spawnPoints;
    [SerializeField] int[] waveSizes = { 2, 3, 4 };
    [SerializeField] float spawnDelay = 0.4f;
    [SerializeField] float waveDelay = 2f;
    [SerializeField] Text waveText;

    public event Action RoomCleared;

    void Start()
    {
        player.Died += StopWaves;
        StartCoroutine(SpawnWaves());
    }

    void OnDestroy()
    {
        player.Died -= StopWaves;
    }

    void StopWaves()
    {
        StopAllCoroutines();
        ClearShots();
        waveText.text = "FALLEN";
    }

    void ClearShots()
    {
        foreach (EnemyBullet shot in FindObjectsByType<EnemyBullet>())
            Destroy(shot.gameObject);
    }

    GameObject EnemyFor(int wave, int index)
    {
        if (wave == 0)
            return chaser;

        if (index == 0 || index == 3)
            return shooter;

        if (index == 1)
            return rusher;

        return chaser;
    }

    IEnumerator SpawnWaves()
    {
        int nextPoint = 0;

        for (int wave = 0; wave < waveSizes.Length; wave++)
        {
            if (wave > 0)
            {
                waveText.text = "WAVE CLEAR";
                yield return new WaitForSeconds(waveDelay);
            }

            waveText.text = $"WAVE {wave + 1}/{waveSizes.Length}";
            GameObject[] enemies = new GameObject[waveSizes[wave]];
            int spawned = 0;

            while (spawned < enemies.Length)
            {
                Transform point = spawnPoints[nextPoint];
                nextPoint = (nextPoint + 1) % spawnPoints.Length;

                if (Vector2.Distance(player.transform.position, point.position) < 3f)
                {
                    yield return null;
                    continue;
                }

                enemies[spawned] = Instantiate(EnemyFor(wave, spawned), point.position, Quaternion.identity);
                spawned++;

                if (spawned < enemies.Length)
                    yield return new WaitForSeconds(spawnDelay);
            }

            foreach (GameObject enemy in enemies)
            {
                while (enemy != null)
                    yield return null;
            }
            ClearShots();
        }

        waveText.text = "ROOM CLEAR";
        if (RoomCleared != null)
            RoomCleared();
    }
}
