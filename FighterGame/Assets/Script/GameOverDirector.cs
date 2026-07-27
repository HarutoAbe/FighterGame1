using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ゲームオーバーシーン内の管理クラス
/// </summary>
public class GameOverDirector : MonoBehaviour
{
   
    private void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

  
}
