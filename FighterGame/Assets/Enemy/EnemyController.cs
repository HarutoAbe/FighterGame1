using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

/// <summary>
/// 敵の動き関連のクラス
/// </summary>
public class EnemyController : MonoBehaviour
{

    // シングルトン使えば良かった！！！

    [Header("PlayerControllerを取得")]
    [SerializeField] private PlayerController playerController = null;

    [Header("UnitHPGaugeの取得")]
    [SerializeField] private UnitHPGauge unitHPGauge = null;

    [Header("武器のステータスを取得")]
    [SerializeField] private PlayerWeaponStatus playerWeaponStatus = null;

    [Header("エージェントコンポーネントの取得")]
    [SerializeField] private NavMeshAgent agent = null;

    [Header("プレイヤーのトランスフォームを取得")]
    [SerializeField] private Transform player = null;

    [Header("ダメージを受けたかの判定")]
    [SerializeField] private bool isDamageSuffered = false;

    [Header("スキルでのダメージを受けたかの判定")]
    [SerializeField] private bool isSkillDamage = false;

    [Header("敵のステータスを取得")]
    [SerializeField] private EnemyStatus enemyStatus = null;

    [Header("死んだかどうかの判定")]
    [SerializeField] public bool isDead = false;

    [Header("GameDirectorの取得")]
    [SerializeField] private GameDirector gameDirector = null;

    [Header("敵の攻撃したかの判定")]
    [SerializeField] private bool isEnemyAttack = false;

    [Header("リジッドボディの取得")]
    [SerializeField] private Rigidbody enemyRigidbody = null;

    [Header("敵の現在のHP")]
    [SerializeField] public float currentEnemyHP = 0.0f;

    [Header("敵の瀕死HP")]
    [SerializeField] public int dyingEnemyHP = 0;

    private int temp = 0;

    /// <summary>
    /// 設定するメソッド
    /// </summary>
    private void Start()
    {
        currentEnemyHP = enemyStatus.maxEnemyHP;

        if (unitHPGauge == null)
        {
            unitHPGauge = GetComponentInChildren<UnitHPGauge>();
        }

        if (gameDirector == null)
        {
            gameDirector = GameObject.FindWithTag("GameDirector").GetComponent<GameDirector>();
        }

        if (playerController == null)
        {
            playerController = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
        }

        if (player == null)
        {
            player = GameObject.FindWithTag("Player").transform;
        }
    }

    /// <summary>
    /// 敵の主要な操作処理
    /// </summary>
    private void Update()
    {

        if (!playerController.isUnrivaled)
        {
            agent.SetDestination(player.position);
        }

        // スキル1のダメージを受ける
        if (isSkillDamage)
        {
            // スキルのデータから持ってくる
            currentEnemyHP = currentEnemyHP - 100;
            isSkillDamage = false;
        }

        // 敵が死んだかどうかチェック
        EnemyDead();



        //Debug.Log(fdjsa);
    }

    /// <summary>
    /// 攻撃を受けた際の処理
    /// </summary>
    public void DamageSuffered(int weaponDamage)
    {
        Debug.Log("ダメージ受けました");

        currentEnemyHP -= weaponDamage;

        currentEnemyHP = Mathf.Max(currentEnemyHP, 0);

        // 自分のHPゲージだけ更新
        if (unitHPGauge != null)
        {
            unitHPGauge.SetUnitGaugeRatio( (int)currentEnemyHP, (int)enemyStatus.maxEnemyHP, dyingEnemyHP);
        }

        // 吹っ飛ばし
        Vector3 jumpForce = new Vector3(enemyStatus.jumpUp * 2, enemyStatus.jumpUp * 5, 0.0f);

        enemyRigidbody.AddForce(jumpForce);
    }


    /// <summary>
    /// 敵が死んだときのメソッド
    /// </summary>
    private void EnemyDead()
    {
        // 敵死
        if (currentEnemyHP <= 0)
        {
            EnemyManager.enemyManagerInstance.EnemyKilled(this);

            Debug.Log("死んだ");
            Destroy(gameObject);
        }
    }
       
    /// <summary>
    /// 当たり判定メソッド
    /// </summary>
    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Sword"))
        {
            isDamageSuffered = true;

            DamageSuffered(playerWeaponStatus.playerAtatckDamage);

            Debug.Log(playerWeaponStatus.playerAtatckDamage + "ｇｊｆｋどｓｊｇひれつぉｈｊ");
        }
    }


    /// <summary>
    /// 当たり判定メソッド
    /// </summary>
    public void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Sword"))
        {
            isDamageSuffered = false;
        }
    }

    /// <summary>
    /// 当たり判定メソッド
    /// </summary>
    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            isEnemyAttack = true;
        }

        if (other.gameObject.CompareTag("Skill1"))
        {
            isSkillDamage = true;
        }
    }

    /// <summary>
    /// 当たり判定メソッド
    /// </summary>
    public void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            isEnemyAttack = false;
        }
    }
}
