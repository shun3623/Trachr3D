using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    private Animator animator;
    private CharacterController characterController;
    private Vector2 moveInput;
    private bool isRunningInput;

    [Header("移動設定")]
    [SerializeField] private float moveSpeed;       // 移動スピード
    [SerializeField] private float runSpeed;        // 走るスピード
    [SerializeField] private float gravity;         // 重力

    [Header("スタミナ設定")]
    [SerializeField] private Slider staminaSlider;
    [SerializeField] private float maxStamina;      // 最大スタミナ
    [SerializeField] private float staminaDrain;    // 走った時の1秒当たりの消費量
    [SerializeField] private float staminaRegen;    // 走った時の1秒あたりの回復量
    [SerializeField]private float currentStamina;
    [SerializeField]private bool isExhausted;                       // スタミナ切れ状態フラグ

    [Header("参照設定")]
    [SerializeField] private CameraController cameraController;

    [Header("効果音設定")]
    [SerializeField] private AudioSource seAudioSource;
    [SerializeField] private AudioClip breathSE;

    private bool isBreathing = false;   // 重複再生防止フラグ

    private Vector3 velocity;

    void Start()
    {
        animator = GetComponent<Animator>();
        characterController = GetComponent<CharacterController>();
        currentStamina = maxStamina;

        // スタミナゲージの初期化
        if(staminaSlider != null)
        {
            staminaSlider.maxValue = maxStamina;
            staminaSlider.value = currentStamina;
        }
    }

    void Update()
    {
        // キー入力チェック
        if(Keyboard.current != null)
        {
            isRunningInput = Keyboard.current.leftShiftKey.isPressed;
        }

        // 実際に移動入力があり、走っているかチェック
        bool isMoving = moveInput.sqrMagnitude > 0.01f;
        bool isTryingToRun = isMoving && isRunningInput && !isExhausted;

        // スタミナの消費・回復処理
        if(isTryingToRun)
        {
            currentStamina -= staminaDrain * Time.deltaTime;
            if(currentStamina <= 0f)
            {
                currentStamina = 0f;
                isExhausted = true;     // スタミナ切れ状態
                isBreathing = true;
                if (seAudioSource != null && breathSE != null)
                {
                    seAudioSource.PlayOneShot(breathSE);
                }
            }
        }
        else
        {
            // 走っていないときは回復
            if(currentStamina < maxStamina)
            {
                currentStamina += staminaRegen * Time.deltaTime;
                if(currentStamina >= maxStamina)
                {
                    currentStamina = maxStamina;
                    isExhausted = false;    // スタミナ全開で疲労解除
                    isBreathing = false;    // SEフラグをリセット
                }
            }
        }

        // スタミナゲージの表示を現在のスタミナに更新
        if(staminaSlider != null)
        {
            staminaSlider.value = currentStamina;
        }

        Move(isTryingToRun);

        // アニメーション更新
        if (animator != null)
        {
            // Animatorのパラメータを更新
            animator.SetBool("isWalking", isMoving);
            animator.SetBool("isRunning", isTryingToRun);
        }
    }

    void UpdateStaminaSE()
    {
        // スタミナが0になり、かつまだ息切れ音が鳴っていない場合
        if(currentStamina <= 0 && !isBreathing)
        {
            
        }
        // スタミナが回復したらフラグをリセットして次回またならせるようにする
        else if(currentStamina > 20f && isBreathing)
        {
            
        }
    }

    // InputSystemの「Move」アクションから自動的に呼ばれるメソッド
    void OnMove(InputValue value)
    {
        // 入力値(WASDやスティックの方向)を取得
        moveInput = value.Get<Vector2>();
    }

    void Move(bool isRunning)
    {
        // 入力がない場合は何もしない
        if (moveInput.sqrMagnitude < 0.01f || cameraController == null) return;

        // 地面についていたらY方向の速度をリセット
        if(characterController.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // CameraControllerから水平方向の前・右ベクトルを取得
        Vector3 forward = cameraController.GetForwardDirection();
        Vector3 right = cameraController.GetRightDirection();

        // WASD入力に応じた移動ベクトルを計算
        Vector3 moveDirection = (forward * moveInput.y) + (right * moveInput.x);

        // 走っているかどうかで適応するスピードを切り替える
        float currentSpeed = isRunning ? runSpeed : moveSpeed;

        // CharacterControllerを使って移動
        characterController.Move(moveDirection * currentSpeed * Time.deltaTime);

        // 重力の適用
        velocity.y += gravity * Time.deltaTime;
        characterController.Move(velocity * Time.deltaTime);

    }
}
