using UnityEngine;

/// <summary>
/// プレイヤーのスキルを管理するクラス
/// </summary>
public class PlayerSkill : MonoBehaviour
{
    // エネミーマネージャーからキル数持ってきて

    // キルのノルマ
    private readonly int KILL_QUOTA = 10;

    [Header("プレイヤーを取得")]
    [SerializeField] private GameObject player = null;

    [Header("スキルの攻撃力")]
    [SerializeField] private SkillData skillData = null;

    [Header("プレイヤーがアタックしたかの判定をする")]
    [SerializeField] private bool isAttack = false;

    [Header("スキル発動したかどうかの判定")]
    [SerializeField] public bool isSkill = false;

    [Header("スキルの射出速度")] // 7,000がちょうどいい
    [SerializeField] private int skillFireSpeed = 0;

    //[Header("スキルの発動条件キル数")]
    //[SerializeField] private int skillCount = 0;

    [Header("スキル使用可能数")]
    [SerializeField] private int skillAvailableNumber = 0;

    [Header("PlayerSkill1Generatorを取得する")]
    [SerializeField] private PlayerSkill1Generator playerSkill1 = null;

    [Header("skill1のトランスフォームを取得する")]
    [SerializeField] private Transform skill1 = null;

    [Header("カメラを切り替えたかの判定をする")]
    [SerializeField] private bool isChangeCamera = false;

    [Header("スキル発動時のカメラを取得する")]
    [SerializeField] private Camera subCamera = null;

    ///// <summary>
    ///// キル数カウントのためのメソッド
    ///// </summary>
    //public void SetSkillCounter(int skillCounter)
    //{
    //    skillCount = skillCounter;
    //}

    private void Start()
    {
        isChangeCamera = false;
    }

    private void Update()
    {
        Debug.Log("isCAaameraChange" + isChangeCamera);
        Debug.Log("(skillCount >= KILL_QUOTA" + (EnemyManager.Instance.skillKillCount >= KILL_QUOTA));
        Debug.Log("使用回数加算" + skillAvailableNumber);


        if (Input.GetKeyDown(KeyCode.G))
        {
            isChangeCamera = !isChangeCamera;
        }


        if (!isSkill)
        {
            // まだスキルが使えないことを知らせるテキスト
            // 未発動の時、薄くテキストを表示しておいて、発動可能になったときに濃く表示する
        }
        else
        {

        }

        if (EnemyManager.Instance.skillKillCount >= KILL_QUOTA)
        {
            // 10体倒したらスキルの使用を有効にする
            skillAvailableNumber++;

            isSkill = true;

            // スキルの使用可能数を更新
            UIManager.Instance.SetPossiblePlayerSkill(skillAvailableNumber);

            // スキルの使用回数が増えたため、リセット
            EnemyManager.Instance.skillKillCount = 0;


        }

        if (isChangeCamera)
        {
            // 10体倒したときに加算される変数が1以上の時に実行
            if (skillAvailableNumber >= 1)
            {
                // マウスの左クリックで発動
                if (Input.GetMouseButtonDown(0))
                {
                    Debug.Log("ボタン押されたよ");

                    // 空中視点からカーソルを操作し、そのカーソルからRayを飛ばし、位置を取得
                    Ray ray = subCamera.ScreenPointToRay(Input.mousePosition);

                    // スキル1の球を生成する
                    PlayerSkill1Generator skill1 = Instantiate(playerSkill1);

                    // 指定した位置に向かって放たれる
                    skill1.Shoot(ray.direction * skillFireSpeed);

                    skillAvailableNumber--;

                    isSkill = false;
                }
            }
        }
    }

}
