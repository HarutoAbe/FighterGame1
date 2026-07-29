using UnityEngine;

/// <summary>
/// スキルでアタックした時の判定クラス
/// </summary>
public class SkillAttack : MonoBehaviour
{
    [Header("スキルが当たったかの判定")]
    [SerializeField] private bool isSkillAttack = false;

    [Header("スキルデータの取得")]
    [SerializeField] private SkillData skillData = null;

    [Header("EnemyControllerの取得")]
    [SerializeField] private EnemyController enemyController = null;


    private void Update()
    {
        if (isSkillAttack)
        {
            SkillCollision();
        }
    }

    /// <summary>
    /// スキルの当たり判定
    /// </summary>
    private void SkillCollision()
    {
        if (isSkillAttack)
        {
            // 当たったらダメージを与える
            enemyController.DamageSuffered(skillData.skillDamage);
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            isSkillAttack = true;
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if(other.gameObject.CompareTag("Enemy"))
        {
            isSkillAttack = false;
        }
    }
}
