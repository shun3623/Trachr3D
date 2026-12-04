using System.Collections.Generic;
using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    [Header("スポーン設定")]
    [SerializeField] private GameObject[] itemPrefabs;      // 配置するアイテムPrefab
    [SerializeField] private Transform[] spawnPoints;       // 候補地のTransformリスト

    public void SpawnItems()
    {
        if(spawnPoints.Length < itemPrefabs.Length)
        {
            return;
        }

        // 候補地リストを複製
        List<Transform> pointsPool = new List<Transform>(spawnPoints);

        foreach(GameObject itemPrefab in itemPrefabs)
        {
            // ランダムに1つ選定して配置
            int randomIndex = Random.Range(0, pointsPool.Count);
            Transform selectedPoint = pointsPool[randomIndex];

            Instantiate(itemPrefab, selectedPoint.position, selectedPoint.rotation);

            // 選んだ場所を候補から除外(重複防止)
            pointsPool.RemoveAt(randomIndex);
        }
    }
}
