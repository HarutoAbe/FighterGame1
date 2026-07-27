using UnityEngine;

/// <summary>
/// ゲーム内のUIマネージャー
/// </summary>
public class UIManager : SingletonMonoBehaviour<UIManager>
{
    [Header("プレイヤーのHPゲージ")]
    [SerializeField] private UnitHPGauge playerHPGauge = null;

    [Header("プレイヤーのキル数")]
    [SerializeField] private EnemyManager enemyManager = null;

    [Header("プレイヤーのスキルカウンター")]
    [SerializeField] private PlayerSkill playerSkill = null;

    [Header("GameDirectorを取得")]
    [SerializeField] private GameDirector gameDirector = null;

    /// <summary>
    /// プレイヤーの現在の体力のゲージを設定
    /// </summary>
    public void SetPlayerHPGauge(int currentPlayerHP, int maxPlayerHP, int dyingPlayerHP)
    {
        playerHPGauge.SetUnitGaugeRatio(currentPlayerHP, maxPlayerHP, dyingPlayerHP);
    }

    /// <summary>
    /// プレイヤーのキル数を設定
    /// まだ未使用
    /// </summary>
    public void SetEnemyKilledCount(int killedEnemyCount)
    {
        //playerSkill.SetSkillCounter(killedEnemyCount);
    }

    /// <summary>
    /// スキルが使用可能かのUIを表示
    /// </summary>
    public void SetPossiblePlayerSkill(int skillAvailable)
    {
        gameDirector.GetSkillAvaibaleNumber(skillAvailable);
    }
}