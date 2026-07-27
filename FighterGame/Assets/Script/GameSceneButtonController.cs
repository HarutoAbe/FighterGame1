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
            SceneManager.LoadScene("SampleScene");
        }
        else if (number == 1)
        {
            SceneManager.LoadScene("Title");
        }
    }
}
