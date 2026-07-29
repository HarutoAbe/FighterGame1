using UnityEngine;


/// <summary>
/// スキルデータを設定するクラス/スクリプタブルオブジェクト
/// </summary>
[CreateAssetMenu(fileName = "SkillData", menuName = "Scriptable Objects/SkillData")]
public class SkillData : ScriptableObject
{
    [Header("スキルの攻撃力")]
    [SerializeField] public int skillDamage = 0;

}
