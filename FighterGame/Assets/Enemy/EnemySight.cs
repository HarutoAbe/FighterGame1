using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 敵のプレイヤーに対する当たり判定
/// </summary>
public class EnemySight : MonoBehaviour
{
    [Header("攻撃判定")]
    [SerializeField] public bool isAttackCollision = false;

    [Header("PlayerControllerを取得")]
    [SerializeField] private PlayerController playerController = null;

    [Header("攻撃のクールタイム")]
    [SerializeField] private float attackCoolTime = 0.0f;

    [Header("クールタイムの制限")]// 1.5
    [SerializeField] private float coolTimeRange = 0.0f;

    [Header("プレイヤーに与えるダメージ(通常)")]// 5
    [SerializeField] private int attackDamage = 0;

    [Header("プレイヤーに与えるダメージ(瀕死)")]// 10
    [SerializeField] private int attackDamageDying = 0;

    [Header("EnemyGeneratorLifeの取得")]
    [SerializeField] private EnemyGeneratorLife enemyHouseLife = null;

    private void Start()
    {
        if (playerController == null)
        {
            playerController = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
        }

        if(enemyHouseLife == null)
        {
            enemyHouseLife = GameObject.FindWithTag("EnemyHouse").GetComponent<EnemyGeneratorLife>();
        }
    }

    // ダメージ入力
    private void Update()
    {
        // プレイヤーに攻撃した時
        if (isAttackCollision)
        {
            // クールタイム発生
            attackCoolTime += Time.deltaTime;

            // プレイヤーが無敵状態ではないとき
            if (!playerController.isUnrivaled)
            {

                // マジックナンバー
                if (attackCoolTime >= coolTimeRange)
                {
                    if (!enemyHouseLife.isDying)
                    {
                        // マジックナンバー
                        playerController.currentPlayerHP -= attackDamage;
                    }
                    else
                    {
                        // マジックナンバー
                        playerController.currentPlayerHP -= attackDamageDying;
                        ;
                    }

                    attackCoolTime = 0;
                }
            }
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            isAttackCollision = true;
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            isAttackCollision = false;
        }
    }
}
