using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// シーン遷移の処理をまとめておくクラス
/// </summary>
public class SceneChanger : SingletonMonoBehaviour<SceneChanger>
{
    public static SceneChanger sceneChangerInstance;

    protected void Awake()
    {
        if (!CheckInstance())
        {
            return;
        }

        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// タイトルをロードメソッド
    /// </summary>
    public void SceneLoadTitle()
    {
        SceneManager.LoadScene(SceneList.Instance.TITLE_SCENE);
    }

    /// <summary>
    /// メインゲームをロードするメソッド
    /// </summary>
    public void SceneLoadMainGame()
    {
        SceneManager.LoadScene(SceneList.Instance.MAINGAME_SCENE);
    }

    /// <summary>
    /// クリアシーンをロードするメソッド
    /// </summary>
    public void SceneLoadClear()
    {
        SceneManager.LoadScene(SceneList.Instance.CLEAR_SCENE);
    }

    /// <summary>
    /// ゲームオーバーシーンをロードするメソッド
    /// </summary>
    public void SceneLoadGameOver()
    {
        SceneManager.LoadScene(SceneList.Instance.GAMEOVER_SCENE);
    }
}
