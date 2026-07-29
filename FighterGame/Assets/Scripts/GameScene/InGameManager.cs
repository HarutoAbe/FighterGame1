using UnityEngine;

/// <summary>
/// 未使用
/// </summary>
public class InGameManager : SingletonMonoBehaviour<InGameManager>
{
    // 敵を倒した数に応じて増える。マックス10行ったら0にリセット
    [SerializeField] public int skillCounter = 0;

    public void DeadPlayer(int currentPlayerHP)
    {

    }
}
