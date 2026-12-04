using UnityEngine;

public class CameraSwivel : MonoBehaviour
{
    [Header("首振り設定")]
    [SerializeField] private float swivelAngle;   // 左右に振る角度
    [SerializeField] private float swivelSpeed;  // 振るスピード

    private Quaternion baseRotation;

    void Start()
    {
        // 初期角度を覚えておく
        baseRotation = transform.localRotation;
    }

    void Update()
    {
        // Mathf.Sinで-1～1の間を滑らかに往復させる
        float angleOffset = Mathf.Sin(Time.time * swivelSpeed) * swivelAngle;

        // Y軸(左右)だけ回転を足す
        transform.localRotation = baseRotation * Quaternion.Euler(0f, angleOffset, 0f);
    }
}
