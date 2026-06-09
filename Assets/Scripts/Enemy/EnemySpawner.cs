using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject enemyRightPrefab;

    [SerializeField]
    private GameObject enemyLeftPrefab;

    [SerializeField]
    private Transform player;

    [SerializeField]
    private Transform goal;

    [SerializeField]
    private float spawnDistance = 10f;

    [SerializeField]
    private List<EnemyData> mojiDama
        = new List<EnemyData>();

    void Start()
    {
        StartCoroutine(LeftSpawnLoop());
        StartCoroutine(RightSpawnLoop());
    }

    void Awake()
    {
        Debug.Log(
            $"Spawner Awake : {gameObject.name}"
        );
    }

    // private IEnumerator SpawnLoop()
    // {
    //     while (true)
    //     {
    //         SpawnEnemy();

    //         yield return new WaitForSeconds(
    //             Random.Range(0.5f, 3f)
    //         );
    //     }
    // }
    private IEnumerator LeftSpawnLoop()
    {
        while (true)
        {
            SpawnEnemy(-1);

            yield return new WaitForSeconds(
                Random.Range(1f, 4f)
            );
        }
    }

    private IEnumerator RightSpawnLoop()
    {
        while (true)
        {
            SpawnEnemy(1);

            yield return new WaitForSeconds(
                Random.Range(1f, 4f)
            );
        }
    }


    private void SpawnEnemy(float dirX)
    {
        float yOffset = Random.Range(-1f, 1f);

        Vector3 spawnPos = new Vector3(
            player.position.x + dirX * spawnDistance,
            player.position.y + 3 + yOffset,
            0
        );

        GameObject prefab =
            dirX > 0
            ? enemyRightPrefab
            : enemyLeftPrefab;

        GameObject enemy =
            Instantiate(prefab, spawnPos, Quaternion.identity);

        EnemyScript enemyScript =
            enemy.GetComponent<EnemyScript>();

        if (enemyScript == null)
            return;

        enemyScript.target = goal;

        EnemyData data =
            mojiDama[Random.Range(0, mojiDama.Count)];

        enemyScript.SetCharacter(data.character);

        enemyScript.weakDirection =
            dirX > 0
            ? DirectionType.Right
            : DirectionType.Left;

        enemyScript.weakColor = data.color;

        Debug.Log(
            $"{data.character} " +
            $"Dir={enemyScript.weakDirection} " +
            $"Color={enemyScript.weakColor}"
        );
    }
}