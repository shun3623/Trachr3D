using UnityEngine;
using UnityEditor;      // Unityのエディタ(開発画面)専用の機能を使うための宣言

public class ConvertTerrainTrees : MonoBehaviour
{
    // Unityの上部のメニューバーに「Tools > Convert Terrain Trees...」ボタンを作る
    [MenuItem("Tools/Convert Terrain Trees to GameObjects")]
    static void Convert()
    {
        // 現在シーンにあるTerrain(地形)を取得する
        Terrain terrain = Terrain.activeTerrain;
        if (terrain == null) return;    // Terrainがなければ何もしない

        // Terrainの中身(木の配置データなど)を取り出す
        TerrainData data = terrain.terrainData;

        // 置き換えた気をまとめてきれいに整理するための「空の親オブジェクト」を1作る
        GameObject parent = new GameObject("Converted_Trees");

        // Terrainに植えられている木を1本ずつ順番に処理する
        foreach(TreeInstance tree in data.treeInstances)
        {
            // 木の正確な位置(ワールド座標)を計算する
            // (Terrain状の相対位置 0 ～ 1 に Terrainの実際の大きさを掛け合わせる)
            Vector3 pos = Vector3.Scale(tree.position, data.size) + terrain.transform.position;

            // その木の種類(元のPrefabアセット)を特定して読み込む
            GameObject prefab = data.treePrototypes[tree.prototypeIndex].prefab;

            // クローンではなく「Prefabとの繋がり」を保ったままシーン上に生成する
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);

            // 生成した木の「位置・回転・大きさ」をTerrainの木と全く同じに設定する
            instance.transform.position = pos;
            instance.transform.rotation = Quaternion.Euler(0, tree.rotation * Mathf.Rad2Deg, 0);
            instance.transform.localScale = new Vector3(tree.widthScale, tree.heightScale, tree.widthScale);

            // 「Converted_Trees」の中に子要素として入れる
            instance.transform.parent = parent.transform;
        }

        // Terrain側の「ペイントされた木(裏データ)」を空っぽにして消す
        // Terrain側のペイント木をクリアして重複を防ぐ
        data.treeInstances = new TreeInstance[0];
    }

}
