using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : SingletonMonoBehaviour<EnemyManager>
{
    // GameDirectorとの互換性を図る、スキルカウントの実装

    // インスタンス作成
    public static EnemyManager enemyManagerInstance;

    private List<EnemyController> enemies = new List<EnemyController>();

    [Header("キルされた敵のカウント")]
    [SerializeField] public int killedEnemyCount = 0;

    [Header("スキル使用回数を増やすためのキルカウント")]
    [SerializeField] public int skillKillCount = 0;

    private void Awake()
    {
        enemyManagerInstance = this;
    }



    /// <summary>
    /// 敵をマネージャに登録するメソッド
    /// </summary>
    public void RegisterEnemy(EnemyController enemy)
    {
        enemies.Add(enemy);
    }

    /// <summary>
    /// 敵が死んだときに呼び出されるメソッド
    /// </summary>
    public void EnemyKilled(EnemyController enemy)
    {
        // 敵が死んだとき、管理リストから削除する
        enemies.Remove(enemy);

        // 敵が死んだのをカウントする
        killedEnemyCount++;

        skillKillCount++;
    }
}
