using UnityEngine;

/// <summary>
/// 敵のステータスを設定するクラス/スクリプタブルオブジェクト
/// </summary>
[CreateAssetMenu(fileName = "EnemyStatus", menuName = "Scriptable Objects/EnemyStatus")]
public class EnemyStatus : ScriptableObject
{
    [Header("ジャンプ力の数値")]
    [SerializeField] public float jumpUp = 0.0f;

    [Header("敵の最大体力")]
    [SerializeField] public float maxEnemyHP = 0.0f;

    [Header("プレイヤーの近くで止まる距離")]
    [SerializeField] public float stopDistance = 0.0f;

    // スピード、プレイヤーとの距離のデータも加える
    // 行動経路を採点方式で実装の場合、持ち点も加える
}
