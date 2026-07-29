using TMPro;
using UnityEngine;

/// <summary>
/// テキスト表示させるクラス
/// UIMnagerにまとめたい
public class GameDirector : MonoBehaviour
{
    [Header("敵をキルした数を表示するテキスト")]
    [SerializeField] private TextMeshProUGUI killCount = null;

    [Header("スキルの使用可能数を表示するテキスト")]
    [SerializeField] private TextMeshProUGUI skillAvaibale = null;

    [Header("スキルの使用可能数を保存する変数")]
    [SerializeField] private int skillAvaibaleCount = 0;


    /// <summary>
    /// キルした数を更新
    /// </summary>
    private void Update()
    {
        TextUpdate();

       
    }

    private void TextUpdate()
    {
        killCount.text = "倒した数：" + EnemyManager.enemyManagerInstance.killedEnemyCount.ToString() + "人";
        skillAvaibale.text = "スキルの使用可能数：" + skillAvaibaleCount + "回";

    }

    public void GetSkillAvaibaleNumber(int skillAvaibaleNumber)
    {
        skillAvaibaleCount = skillAvaibaleNumber;
    }
}
