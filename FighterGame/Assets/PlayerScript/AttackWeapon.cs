using UnityEngine;

/// <summary>
/// プレイヤーの武器のクラス
/// </summary>
public class AttackWeapon : MonoBehaviour
{
    [Header("武器のステータスを取得")]
    [SerializeField] private PlayerWeaponStatus playerWeaponStatus = null;

    [Header("EnemyControllerを取得")]
    [SerializeField] private EnemyController enemyController = null;

    
}
