using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// タイトルかゲームシーンに遷移することを選択するクラス
/// </summary>
public class GameSceneButtonController : MonoBehaviour
{
    public void OnClick(int number)
    {
        if (number == 0)
        {
           SceneChanger.Instance.SceneLoadMainGame();
        }
        else if (number == 1)
        {
            SceneChanger.Instance.SceneLoadTitle();
        }
    }
}
