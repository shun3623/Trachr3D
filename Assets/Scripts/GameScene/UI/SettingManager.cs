using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class SettingManager : MonoBehaviour
{
    [Header("UI参照")]
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private Slider volumeSlider;

    [Header("対象の参照")]
    [SerializeField] private CameraController cameraController;

    private ColorAdjustments colorAdjustments;

    void Start()
    {
        // スライダーの値が変わった時に実行する処理を登録
        sensitivitySlider.onValueChanged.AddListener(OnSensitivityChanged);
        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
    }

    // --- 各設定の適用処理 ---
    public void OnSensitivityChanged(float value)
    {
        if(cameraController != null)
        {
            cameraController.sensitivity = value;
        }
    }

    public void OnVolumeChanged(float value)
    {
        // ゲーム全体の主音量(0.0 ～ 1.0)を直接変更
        AudioListener.volume = value;
    }

}
