using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// タイトル画面のボタン操作の管理スクリプト
/// </summary>
public class AllButtonController : MonoBehaviour
{

    [Header("背景の画像を取得")]
    [SerializeField] private Image backGround = null;

    [Header("スタートボタンの取得")]
    [SerializeField] private GameObject start = null;

    [Header("次へのボタンの取得")]
    [SerializeField] private GameObject next = null;

    [Header("戻るボタンの取得")]
    [SerializeField] private GameObject back = null;

    [Header("閉じるボタンの取得")]
    [SerializeField] private GameObject close = null;

    [Header("ページ数")]
    [SerializeField]
    private readonly int[] PAGE_NUMBER =
        new int[] { 0, 1, 2, 3, 4, 5 };

    [Header("ボタンの押した判定をカウント")]
    [SerializeField] private int count = 0;

    [Header("ゲーム説明、操作説明のテキスト")]
    [SerializeField] private TextMeshProUGUI operation1 = null;
    [SerializeField] private TextMeshProUGUI operation2 = null;
    [SerializeField] private TextMeshProUGUI operation3 = null;
    [SerializeField] private TextMeshProUGUI winOperation = null;
    [SerializeField] private TextMeshProUGUI winOperation1 = null;
    [SerializeField] private TextMeshProUGUI lossOperation = null;
    [SerializeField] private TextMeshProUGUI lossOperation1 = null;

    /// <summary>
    /// 初期化
    /// </summary>
    private void Start()
    {
        AllTextOff();
    }

    /// <summary>
    /// ボタンのクリック判定を受けたら処理されるメソッド
    /// </summary>
    public void OnClick(int number)
    {
        // 0は次へ、1は戻る、2は閉じる、3ははじめる

        if (number == 0 || number == 3)
        {
            count++;
        }
        else if (number == 1)
        {
            count--;
        }
        else if (number == 2)
        {
            SceneChanger.Instance.SceneLoadMainGame();
            //SceneManager.LoadScene(SceneList.Instance.MAINGAME_SCENE);
        }


        if (count == PAGE_NUMBER[0])
        {
            AllTextOff();
            start.SetActive(true);
        }
        else if (count == PAGE_NUMBER[1])
        {
            start.SetActive(false);
            backGround.gameObject.SetActive(true);
            operation1.gameObject.SetActive(true);
            operation2.gameObject.SetActive(true);
            operation3.gameObject.SetActive(false);
            winOperation.gameObject.SetActive(false);
            winOperation1.gameObject.SetActive(false);
            lossOperation.gameObject.SetActive(false);
            lossOperation1.gameObject.SetActive(false);

            next.gameObject.SetActive(true);
            back.gameObject.SetActive(true);

        }
        else if (count == PAGE_NUMBER[2])
        {
            operation1.gameObject.SetActive(true);
            operation2.gameObject.SetActive(false);
            operation3.gameObject.SetActive(true);
            winOperation.gameObject.SetActive(false);
            winOperation1.gameObject.SetActive(false);
            lossOperation.gameObject.SetActive(false);
            lossOperation1.gameObject.SetActive(false);
        }
        else if (count == PAGE_NUMBER[3])
        {
            operation1.gameObject.SetActive(false);
            operation2.gameObject.SetActive(false);
            operation3.gameObject.SetActive(false);

            winOperation.gameObject.SetActive(true);
            winOperation1.gameObject.SetActive(true);

            lossOperation.gameObject.SetActive(false);
            lossOperation1.gameObject.SetActive(false);
            next.gameObject.SetActive(true);
            close.SetActive(false);
        }
        else if (count == PAGE_NUMBER[4])
        {
            operation1.gameObject.SetActive(false);
            operation2.gameObject.SetActive(false);
            operation3.gameObject.SetActive(false);
            winOperation.gameObject.SetActive(false);
            winOperation1.gameObject.SetActive(false);
            lossOperation.gameObject.SetActive(true);
            lossOperation1.gameObject.SetActive(true);

            next.gameObject.SetActive(false);
            close.gameObject.SetActive(true);
        }
        else if (count == PAGE_NUMBER[5])
        {
            operation1.gameObject.SetActive(false);
            operation2.gameObject.SetActive(false);
            operation3.gameObject.SetActive(false);
            winOperation.gameObject.SetActive(false);
            winOperation1.gameObject.SetActive(false);
            lossOperation.gameObject.SetActive(false);
            lossOperation1.gameObject.SetActive(false);
            backGround.gameObject.SetActive(false);
            close.SetActive(false);
        }
    }

    private void AllTextOff()
    {
        operation1.gameObject.SetActive(false);
        operation2.gameObject.SetActive(false);
        operation3.gameObject.SetActive(false);
        winOperation.gameObject.SetActive(false);
        winOperation1.gameObject.SetActive(false);
        lossOperation.gameObject.SetActive(false);
        lossOperation1.gameObject.SetActive(false);
        backGround.gameObject.SetActive(false);
        next.gameObject.SetActive(false);
        back.SetActive(false);
    }
}
