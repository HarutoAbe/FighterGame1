using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// プレイヤー操作関連のクラス
/// </summary>
public class PlayerController : MonoBehaviour
{
    [Header("プレイヤーのリジッドボディを取得")]
    [SerializeField] private Rigidbody playerRigidbody = null;

    [Header("カメラのトランスフォームを取得")]
    [SerializeField] private Transform cameraTransform = null;

    [Header("プレイヤーのトランスフォームを取得")]
    [SerializeField] private Transform playerTransform = null;

    [Header("プレイヤーのカメラを取得")]
    [SerializeField] private GameObject playerCamera = null;

    [Header("サブカメラを取得")]
    [SerializeField] private Camera subCamera = null;

    [Header("プレイヤーの速さ")]// 10に設定
    [SerializeField] private float speed = 0.0f;

    [Header("プレイヤーが攻撃したかの判定")]
    [SerializeField] public bool isAttack = false;

    [Header("カメラを切り替えたかの判定")]
    [SerializeField] private bool isChangeCamera = false;

    [Header("プレイヤーのスキルクラスを取得")]
    [SerializeField] private PlayerSkill playerSkill = null;

    [Header("プレイヤーの最大体力を設定")]
    [SerializeField] private int maxPlayerHP = 0;

    [Header("プレイヤーの現在の体力")]
    [SerializeField] public int currentPlayerHP = 0;

    [Header("瀕死時の体力を設定")]
    [SerializeField] public int dyingPlayerHP = 0;

    [Header("無敵時間")]
    [SerializeField] public bool isUnrivaled = false;



    /// <summary>
    /// プレイヤーのステータスを初期化するメソッド
    /// </summary>
    private void Start()
    {
        currentPlayerHP = maxPlayerHP;
    }

    /// <summary>
    /// プレイヤーの基本動作のメソッドを呼び出すメソッド
    /// </summary>
    private void Update()
    {
        // プレイヤーが死んだらゲームオーバーシーンをロードする
        //マネージャーを使いたい
        if (currentPlayerHP <= 0)
        {
            SceneChanger.sceneChangerInstance.SceneLoadGameOver();
        }
        // 体力ゲージのUI更新
        UIManager.Instance.SetPlayerHPGauge(currentPlayerHP, maxPlayerHP, dyingPlayerHP);

        PlayerMovement();
        VisibleMauseCursor();
        PlayerAttack();
        ChangeCamera();
    }

    /// <summary>
    /// カメラの切り替えメソッド
    /// </summary>
    private void ChangeCamera()
    {
        if (isChangeCamera)
        {
            if (Input.GetKeyDown(KeyCode.G))
            {
                //空中からの視点をオフ
                subCamera.gameObject.SetActive(false);

                // 一人称視点をオンにする
                playerCamera.SetActive(true);

                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;

                isChangeCamera = false;

                isUnrivaled = false;
            }
        }
        else
        {
            // Gキーを押すと、空中からの視点になる
            if (Input.GetKeyDown(KeyCode.G))
            {
                // カーソルを自由に動かせるようになる
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;

                subCamera.gameObject.SetActive(true);
                playerCamera.SetActive(false);

                //// スキル有効化
                //isSkill = true;

                isChangeCamera = true;

                isUnrivaled = true;
            }
        }
    }

    /// <summary>
    /// プレイヤーの攻撃メソッド
    /// </summary>
    private void PlayerAttack()
    {
        if (!isAttack)
        {
            if (Input.GetMouseButtonDown(0))
            {
                isAttack = true;
            }
        }
    }

    /// <summary>
    /// マウスカーソルを表示させるメソッド
    /// </summary>
    private void VisibleMauseCursor()
    {
        // Escapeキーを入力したら、マウスポインタを自由に操作できる
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }

    /// <summary>
    /// プレイヤーの移動処理
    /// キーボード入力（WASD）を取得し、カメラの向きを基準に移動方向を決定する
    /// </summary>
    private void PlayerMovement()
    {
        // Horizontalは A / D
        // Verticalは W / S
        // 入力値を取得して移動ベクトルを作成
        Vector3 input = new Vector3(Input.GetAxis("Horizontal"), 0.0f, Input.GetAxis("Vertical"));

        // カメラのY軸回転を取得して、プレイヤーの移動方向に反映させる
        // これによりカメラの向き基準の移動ができる
        Quaternion horizontalRotation = Quaternion.AngleAxis(cameraTransform.eulerAngles.y, Vector3.up);

        // 入力方向をカメラ方向に合わせて回転させる
        Vector3 direction = horizontalRotation * input;

        // 移動方向が存在する場合（入力がある場合）
        if (direction.sqrMagnitude > 0.0f)
        {
            // プレイヤーの向きを移動方向に向ける
            playerTransform.rotation = Quaternion.LookRotation(direction);
        }

        // 斜め移動で速度が速くならないように正規化する
        if (direction.sqrMagnitude > 1.0f)
        {
            direction = direction.normalized;
        }

        // 移動速度を掛ける
        direction *= speed;

        // Y方向（ジャンプと重力）の速度は現在のリジッドボディの値を維持
        direction.y = playerRigidbody.linearVelocity.y;

        // 計算した移動ベクトルをRigidbodyに設定してプレイヤーを移動させる
        playerRigidbody.linearVelocity = direction;
    }

}
