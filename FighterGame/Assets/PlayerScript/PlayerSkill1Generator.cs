using UnityEngine;

/// <summary>
/// プレイヤーのスキルであるオブジェクトを生成するクラス
/// </summary>
public class PlayerSkill1Generator : MonoBehaviour
{
    [Header("スキルオブジェクトのリジッドボディ")]
    [SerializeField] private Rigidbody skillObjectRigidbody = null;

    [Header("EnemyControllerの取得")]
    [SerializeField] private EnemyController enemyController = null;

    /// <summary>
    /// スキル発動
    /// </summary>
    public void Shoot(Vector3 dir)
    {
        skillObjectRigidbody.AddForce(dir);
        Debug.Log(dir);
    }
}
