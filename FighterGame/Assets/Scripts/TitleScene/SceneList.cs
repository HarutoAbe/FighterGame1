using UnityEngine;

/// <summary>
/// ゲームシーンのリスト
/// </summary>
public class SceneList : SingletonMonoBehaviour<SceneList>
{
    protected void Awake()
    {
        if (!CheckInstance())
        {
            return;
        }

        DontDestroyOnLoad(gameObject);
    }

    [Header("タイトルシーンの変数")]
    [SerializeField] public readonly string TITLE_SCENE = "Title";

    [Header("メインシーンの変数")]
    [SerializeField] public readonly string MAINGAME_SCENE = "SampleScene";

    [Header("ゲームオーバーシーンの変数")]
    [SerializeField] public readonly string GAMEOVER_SCENE = "GameOver";

    [Header("クリアシーンの変数")]
    [SerializeField] public readonly string CLEAR_SCENE = "ClearScene";
}
