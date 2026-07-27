using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 敵の生成クラス
/// </summary>
public class EnemyGenerator : MonoBehaviour
{
    [Header("スポーン地点")]
    [SerializeField] private Transform firePosition = null;

    [Header("敵のリジッドボディ")]
    [SerializeField] private Rigidbody enemyRigidbody = null;

    [Header("EnemyGeneratorLifeの取得")]
    [SerializeField] private EnemyGeneratorLife enemyHouseLife = null;

    [Header("敵生成オブジェクトのポジションX")] // 19.8f
    [SerializeField] private float enemtGeneratorPositionX = 0.0f;

    [Header("敵生成オブジェクトのポジションY")] // 3.19f
    [SerializeField] private float enemyGeneratorPositionY = 0.0f;

    [Header("敵生成オブジェクトのポジションZ")]// 4.4f, -14.5f
    [SerializeField] private Vector2 enemyGeneratorPositionZ = new Vector2(0, 0);

    [Header("通常時の敵を生成する頻度")]// 4.0f
    [SerializeField] private float normalEnemySpawnFrequency = 0.0f;

    [Header("瀕死時の敵を生成する頻度")]// 1.0f
    [SerializeField] private float dyingEnemtSpawnFrequency = 0.0f;

    void Start()
    {
        // 初めにコルーチンを呼び出して処理を開始させる
        StartCoroutine(EnemySpawnLoop());
    }

    /// <summary>
    /// ループさせるコルーチンメソッド
    /// </summary>
    private IEnumerator EnemySpawnLoop()
    {
        // 無限ループ
        while (true)
        {
            SpawnEnemy();

            if (!enemyHouseLife.isDying)
            {
                yield return new WaitForSecondsRealtime(normalEnemySpawnFrequency);
            }
            else
            {
                yield return new WaitForSecondsRealtime(dyingEnemtSpawnFrequency);
            }
        }
    }

    /// <summary>
    /// 敵を生成する処理メソッド
    /// </summary>
    private void SpawnEnemy()
    {
        firePosition.localPosition = new Vector3(enemtGeneratorPositionX, enemyGeneratorPositionY, Random.Range(enemyGeneratorPositionZ.x, enemyGeneratorPositionZ.y));
        Rigidbody enemy = Instantiate(enemyRigidbody, firePosition.position, Quaternion.identity);

    }
}
