using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("プレイヤー操作")]
    [Tooltip("入力"), SerializeField]
    private InputActionReference moveActionRef;
    [Tooltip("ジャンプ入力"), SerializeField]
    private InputActionReference jumpActionRef;
    [Tooltip("移動速度"), Range(0.0f, 15.0f), SerializeField]
    private float moveSpeed = 5.0f;
    [Tooltip("ブースト時間"), SerializeField]
    private float boostDuration = 2.0f;
    [Tooltip("ブースト速度加算倍率"), Range(0.1f, 2.0f), SerializeField]
    float boostMultiplier = 1.0f;
    [Tooltip("ジャンプ力"), SerializeField]
    private float jumpPower = 5.0f;
    [Tooltip("回転速度"), SerializeField, Range(0.0f, 0.3f)]
    private float rotationSmoothTime = 0.12f;
    [Header("重力")]
    [Tooltip("常にかけ続ける最小重力"), SerializeField]
    private float minGravity = 2.0f;
    [Tooltip("重力最大値"), SerializeField]
    private float maxGravity = 10.0f;

    // 移動
    private float rotationVelocity = 0.0f;      // 現在回転速度
    private float targetRotation   = 0.0f;      // 入力から得た角度
    private float currentSpeed = 0.0f;         // 移動速度

    // ブースト 
    private float currentBoostSpeed = 0.0f; // 現在のブースト速度 
    private float boostTimer = 0.0f;           // ブースト残り時間

    // 重力 
    private float gravity = 0.0f;

    // 入力
    private Vector2 input;

    // コンポーネント 
    private CharacterController cc;
    private Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cc = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        // 「移動」アクションの入力値を取得 
        input = moveActionRef.action.ReadValue<Vector2>();

        Boost();    // ブースト
        Gravity();  // 重力 
        Jump();     // ジャンプ 
        Move();     // 移動
        Rotate();    // 回転
        SetAnimation(); // アニメーション設定
    }

    // 移動
    private void Move()
    {
        // 現在の移動量を設定 
        currentSpeed = moveSpeed * input.magnitude;

        // キャラの移動 
        float speed = currentSpeed * Time.deltaTime;
        Vector3 vertical = new Vector3(0.0f, gravity, 0.0f) * Time.deltaTime;

        // 移動軸
        Vector3 axis = Quaternion.Euler(0.0f, targetRotation, 0.0f) * Vector3.forward;

        // 移動 
        Vector3 move = speed * axis;
        // 現在のブースト速度に移動軸と入力時のベクトルの長さを掛ける
        Vector3 boost = currentBoostSpeed * axis * input.magnitude * Time.deltaTime;
        cc.Move(move + vertical + boost);
    }

    // ジャンプ 
    private void Jump()
    {
        // プレイヤーが地面に付いているか 
        bool isGrounded = cc.isGrounded;

        // ジャンプボタンを入力したか 
        bool inputJump = jumpActionRef.action.WasPressedThisFrame();

        // 両方が true の場合、上方向に加速度を付ける 
        if (isGrounded && inputJump)
        {
            gravity = jumpPower;
        }
    }

    // 重力 
    private void Gravity()
    {
        // 地面に接していないは重力発生 
        if (!cc.isGrounded)
        {
            // Physics.gravity.y は Edit->ProjectSettings->Physics->Settings->Gravityの値を参照
                        gravity += Physics.gravity.y * Time.deltaTime;

            // 重力最大値以上にならないように修正する。 
            if (gravity < -maxGravity)
            {
                gravity = -maxGravity;
            }
        }
        else
        {
            // 少し下方向に力を加える事で、地面判定をより強固な物にする 
            gravity = -minGravity;
        }
    }

    // 回転 
    private void Rotate()
    {
        // 入力値があれば回転を行う 
        if (input.magnitude != 0.0f)
        {
            // スティック入力(x,y)から向いている方向をラジアンで求め、度に変換 
            // (-1～1) -> (-180～180) 
            float inputRotate = Mathf.Atan2(input.x, input.y) * Mathf.Rad2Deg;

            // 現在の回転値に入力回転を代入 
            targetRotation = inputRotate + Camera.main.transform.eulerAngles.y;

            // 入力方向へ滑らか(スムーズ)に回転を行う 
            //https://docs.unity3d.com/ja/2018.4/ScriptReference/Mathf.SmoothDampAngle.html 

            float rotation = Mathf.SmoothDampAngle(transform.eulerAngles.y,
            targetRotation, ref rotationVelocity, rotationSmoothTime);

            // プレイヤーを回転させる 
            transform.rotation = Quaternion.Euler(0.0f, rotation, 0.0f);
        }
    }
    private void SetAnimation()
    {
        // 移動速度によってアニメーションを変更 
        animator.SetFloat("Speed", currentSpeed / moveSpeed);

        // 地面判定はCharacterControllerコンポーネントが持っている 
        animator.SetBool("Ground", cc.isGrounded);
    }

    // ブースト 
    private void Boost()
    {
        // ブースト中 
        if (boostTimer > 0.0f)
        {
            // ブースト速度を適用 
            currentBoostSpeed = moveSpeed * boostMultiplier;

            // ブースト残り時間を減少 
            boostTimer -= Time.deltaTime;
        }
        else
        {
            // ブーストの数値を初期化 
            currentBoostSpeed = 0.0f;
            boostTimer = 0.0f;
        }
    }

    // 星を取得した 
    public void GetStar()
    {
        // ブースト発生 
        boostTimer = boostDuration;
    }
}

