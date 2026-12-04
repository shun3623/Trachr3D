using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("参照設定")]
    [SerializeField] private Transform cameraTransform;

    [Header("感度と制限")]
    [SerializeField] public float sensitivity;
    [SerializeField] private float topClamp;
    [SerializeField] private float bottomClamp;

    [Header("効果音設定")]
    [SerializeField] private AudioSource seAudioSource;
    [SerializeField] private AudioClip failedSE;
    private bool hasPlayfailedSE = false;

    private float xRotation = 0f;
    private float yRotation = 0f;
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if(cameraTransform != null)
        {
            xRotation = cameraTransform.localEulerAngles.x;
            yRotation = cameraTransform.localEulerAngles.y;
        }
    }

    void Update()
    {
        Vector2 mouseDelta = Pointer.current.delta.ReadValue() * sensitivity;

        // 左右回転はPlayer本体を回転させる
        transform.Rotate(Vector3.up * mouseDelta.x);

        // 上下回転だけカメラを回転させる
        yRotation += mouseDelta.x;
        xRotation -= mouseDelta.y;
        xRotation = Mathf.Clamp(xRotation, topClamp, bottomClamp);

        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }

    // PlayerControllerから「カメラのむいている水平方向」を取得するためのメソッド
    public Vector3 GetForwardDirection()
    {
        Vector3 forward = cameraTransform.forward;
        forward.y = 0f;
        return forward.normalized;
    }

    public Vector3 GetRightDirection()
    {
        Vector3 right = cameraTransform.right;
        right.y = 0f;
        return right.normalized;
    }

    public void PlayCaughtSequence(Transform enemyHead)
    {
        // 通常のマウス回転更新を止める
        this.enabled = false;

        // 演出コルーチン開始
        StartCoroutine(JumpscareRoutine(enemyHead));
    }

    // 敵に捕まった時のカメラシェイク処理
    private IEnumerator JumpscareRoutine(Transform enemyTransform)
    {
        // 効果音の再生
        if(!hasPlayfailedSE)
        {
            
            hasPlayfailedSE = true;
            if(seAudioSource != null && failedSE != null)
            {
                seAudioSource.PlayOneShot(failedSE);
            }
        }

        // カメラを敵に強制的に向ける
        if(enemyTransform != null && cameraTransform != null)
        {
            // 敵への水平方向を計算
            Vector3 direction = enemyTransform.position - transform.position;
            direction.y = 0;
            
            if(direction.sqrMagnitude > 0.001f)
            {
                // プレイヤーの体を敵の方向に向ける
                transform.rotation = Quaternion.LookRotation(direction);
            }

            // 敵の位置から高さ1.5m(顔付近)の座標を計算して強制的にカメラを向ける
            Vector3 headPosition = enemyTransform.position + Vector3.up * 1.5f;
            cameraTransform.LookAt(headPosition);
        }

        // 遷移先シーン名を取得してフェードアウトを開始
        string nextScene = (GameManager.Instance != null) ? GameManager.Instance.failedSceneName : "GameOverScene";

        // カメラシェイクと同時に「赤へのフェードアウト」を開始
        if(SceneFader.Instance != null)
        {
            SceneFader.Instance.FadeToScene(GameManager.Instance.failedSceneName, Color.red, 2.0f);
        }

        // カメラシェイク
        if(cameraTransform != null)
        {
            Vector3 originalPos = cameraTransform.localPosition;
            float duration = 2f;      // 揺れる時間
           float magnitude = 0.15f;    // 揺れの強さ
           float elapsed = 0f;

            while(elapsed < duration)
            {
                float x = Random.Range(-1f, 1f) * magnitude;
                float y = Random.Range(-1f, 1f) * magnitude;

                cameraTransform.localPosition = originalPos + new Vector3(x, y, 0);
                elapsed += Time.deltaTime;
                yield return null;
            }

            cameraTransform.localPosition = originalPos;
        }

        // SceneFader が存在しない場合の予備処理
        if(SceneFader.Instance == null)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(nextScene);
        }
    }
}
