using UnityEngine;

/// <summary>
/// カメラの制御を行うメソッド
/// </summary>
public class CameraScript : MonoBehaviour
{
    [Header("カメラの追従対象")]
    [SerializeField] private Transform playerTransform = null;

    [Header("カメラのトランスフォーム")]
    [SerializeField] private Transform playerCameraTransform = null;

    [Header("マウスの感度")]
    [SerializeField] public float mouseSensitivity = 0.0f;

    [Header("マウスのXとYの動き取得")]
    [SerializeField] private float yaw, pitch = 0.0f;

    [Header("カメラの最小角度")]
    [SerializeField] private float minAngle = 0.0f;

    [Header("カメラの最大角度")]
    [SerializeField] private float maxAngle = 0.0f;


    /// <summary>
    /// カーソルの位置固定と非表示
    /// </summary>
    private void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    /// <summary>
    /// 動きを安定させるため、LateUpdateを使用
    /// </summary>
    private void LateUpdate()
    {
        CameraPosition();
        CameraMovement();
    }

    /// <summary>
    /// カメラのポジションをプレイヤーの位置に固定するメソッド
    /// </summary>
    private void CameraPosition()
    {
        playerCameraTransform.position = playerTransform.position;
    }

    /// <summary>
    /// カメラの回転制御メソッド
    /// </summary>
    private void CameraMovement()
    {
        yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, -60.0f, 60.0f);
        playerCameraTransform.eulerAngles = new Vector3(pitch, yaw, 0.0f);
    }
}
