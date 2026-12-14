using UnityEngine;
using UnityEngine.InputSystem;
public class NewMonoBehaviourScript : MonoBehaviour
{
    [Header("カメラ操作")]
    [Tooltip("入力"), SerializeField]
    private InputActionReference cameraRef;
    [Tooltip("感度"), SerializeField]
    private Vector2 lookSensitivity = new Vector2(7.5f, 5.0f);
    [Tooltip("Cinemachine のターゲット"), SerializeField]
    private Transform targetTr;

    private float targetYaw;    // ヨー角 
    private float targetPitch;  // ピッチ角

    // 初期化 
    private void Start()
    {
        // カーソルを非表示 
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        // Inspector で設定した Action の値を取得 
        Vector2 input = cameraRef.action.ReadValue<Vector2>();

        // 回転する 
        // 縦軸で回転 
        targetYaw += input.x * lookSensitivity.x * Time.deltaTime;

        // 横軸で回転 
        targetPitch += input.y * lookSensitivity.y * Time.deltaTime;
        // pitch と yaw を使って回転する 
        targetTr.rotation = Quaternion.Euler(targetPitch, targetYaw, 0.0f);
    }
}
