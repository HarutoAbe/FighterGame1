using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// プレイヤーの攻撃クラス
/// </summary>
public class AttackController : MonoBehaviour
{
    // 
    private readonly float X_ROTATION = -15.0f;
    private readonly float Y_ROTATION = -49.0f;
    private readonly float Z_ROTATION = -0.0f;
    private readonly float COLLIDER_DURATION = 0.2f;
    //

    //
    private readonly float INITIAL_X_ROTATION = 0.2f;
    private readonly float INITIAL_Y_ROTATION = 130.0f;
    private readonly float INITIAL_Z_ROTATION = 0.0f;
    private readonly float RESET_DURATION = 0.5f;
    //

    [Header("武器の初期ポジションのベクトル")]
    private readonly Vector3 weaponVector3 = Vector3.zero;

    [Header("PlayerControllerの取得")]
    [SerializeField] private PlayerController playerController = null;

    [Header("武器用オブジェクトのコライダーを取得")]
    [SerializeField] private CapsuleCollider swordCollider = null;

    /// <summary>
    /// 武器の位置を更新
    /// </summary>
    private void Update()
    {
        WeaponAttack();
    }

    /// <summary>
    /// 武器の挙動メソッド
    /// </summary>
    private void WeaponAttack()
    {
        if (playerController.isAttack)
        {
            swordCollider.enabled = true;
            transform.DOLocalRotate(new Vector3(X_ROTATION, Y_ROTATION, Z_ROTATION), COLLIDER_DURATION).OnComplete(() =>
            {
                playerController.isAttack = false;
            });
        }
        else
        {
            swordCollider.enabled = false;
            transform.DOLocalRotate(new Vector3(INITIAL_X_ROTATION, INITIAL_Y_ROTATION, INITIAL_Z_ROTATION), RESET_DURATION);

        }
    }
}
