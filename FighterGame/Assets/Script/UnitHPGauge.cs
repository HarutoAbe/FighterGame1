using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// キャラクターの体力ゲージを更新するクラス
/// </summary>
public class UnitHPGauge : MonoBehaviour
{
    private readonly Color DYING_HP_GAUGE_COLOR = Color.red;

    [Header("HPゲージの画像を取得")]
    [SerializeField] private Image hPGaugeImage = null;

    public void SetUnitGaugeRatio(int currentHP, int maxHP, int dyingHP)
    {
        if (hPGaugeImage == null)
        {
            return;
        }

        if (maxHP <= 0)
        {
            return;
        }

        // 上限と下限を定める
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);

        if (currentHP < dyingHP)
        {
            hPGaugeImage.color = DYING_HP_GAUGE_COLOR;
        }
        else
        {
            hPGaugeImage.color = Color.white;
        }

        hPGaugeImage.fillAmount = (float)currentHP / maxHP;
    }
}