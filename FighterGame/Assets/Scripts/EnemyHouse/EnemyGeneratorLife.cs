using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


/// <summary>
/// 敵を生成するオブジェクトの体力管理
/// </summary>
public class EnemyGeneratorLife : MonoBehaviour
{
    [Header("敵スポナーの耐久力")]
    [SerializeField] public int maxEnemyGeneratorlLife = 0;

    [Header("現在の耐久力")]
    [SerializeField] public int currentenemyGeneratorLife = 0;

    [Header("HPゲージの取得")]
    [SerializeField] private Image HPGauge = null;

    [Header("ダメージを受けた判定")]
    [SerializeField] public bool isDamage = false;

    [Header("")]
    [SerializeField] public bool isDying = false;

   /// <summary>
   /// 初期化
   /// </summary>
    private void Start()
    {
        currentenemyGeneratorLife = maxEnemyGeneratorlLife;
    }

    // Update is called once per frame
    private void Update()
    {
        if (isDamage)
        {
            Debug.Log("ダメージ食らった");

            // 現在の体力から-10する処理
            currentenemyGeneratorLife = currentenemyGeneratorLife - 10;
            isDamage = false;
        }

        // 死ぬ
        if(currentenemyGeneratorLife <= 0)
        {
            // クリアシーン
            SceneChanger.Instance.SceneLoadClear();        }

        // 50以下で瀕死。赤色のゲージに変更
        if(currentenemyGeneratorLife <= 100)
        {
            HPGauge.color = Color.red;
            isDying = true;
        }

        // UIのHPゲージを減らす処理
        HPGauge.fillAmount =  (float)currentenemyGeneratorLife / (float)maxEnemyGeneratorlLife;
        // Debug.Log(currentenemyGeneratorLife);
    }

    public void OnCollisionEnter(Collision collision)
    {
        // プレイヤーから攻撃を受けたときに実行される処理
        if (collision.gameObject.CompareTag("Sword"))
        {
            isDamage = true;
        }
        
    }
}
