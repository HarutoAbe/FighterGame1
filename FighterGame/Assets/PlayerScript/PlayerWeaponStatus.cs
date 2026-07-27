using UnityEngine;

/// <summary>
/// プレイヤーの武器のパラメーター設定するクラス/スクリプタブルオブジェクト
/// </summary>
[CreateAssetMenu(fileName = "PlayerWeaponStatus", menuName = "Scriptable Objects/PlayerWeaponStatus")]
public class PlayerWeaponStatus : ScriptableObject
{
    [Header("与えるダメージ")]
    [SerializeField] public int playerAtatckDamage = 0;

    [Header("攻撃のクールタイム")]
    [SerializeField] public float playerWeaponCoolTime = 0;
}