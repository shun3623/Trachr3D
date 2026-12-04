using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;

public class PlayerInteraction : MonoBehaviour
{
    [Header("参照")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private TextMeshProUGUI interactUI;
    [SerializeField] private Image progressImage;
    //[SerializeField] private SanitySystem sanitySystem;

    [Header("設定")]
    [SerializeField] private float interactDistance;     // インタラクトできる距離
    [SerializeField] private LayerMask interactableLayer;       // 対象のレイヤー

    private SpawnController currentInteractable;

    private float currentHoldTime = 0f;

    void Update()
    {
        CheckForInteractable();
    }

    private void CheckForInteractable()
    {
        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        RaycastHit hit;

        // 画面中央から前方へ Ray を飛ばす
        if(Physics.Raycast(ray, out hit, interactDistance, interactableLayer))
        {
            // --- 最初のアイテム(単発押し)
            SpawnController leg = hit.collider.GetComponent<SpawnController>();
            if(leg != null && leg.canInteract)
            {
                ShowUI("[F] 調べる");
                ResetProgress();

                if(Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
                {
                    leg.Interact();
                    
                    //if(sanitySystem != null && !sanitySystem.enabled)
                    //{
                    //    sanitySystem.enabled = true;
                    //}
                }
                return;
            }

            // --- 回収用アイテム ---
            InteractableItem item = hit.collider.GetComponent<InteractableItem>();
            if (item != null)
            {
                ShowUI("[F長押し] 回収する");

                if (Keyboard.current != null && Keyboard.current.fKey.isPressed)
                {
                    currentHoldTime += Time.deltaTime;

                    if (progressImage != null)
                    {
                        progressImage.gameObject.SetActive(true);
                        progressImage.fillAmount = currentHoldTime / item.HoldTime;
                    }

                    // 長押し完了
                    if (currentHoldTime >= item.HoldTime)
                    {
                        ResetProgress();
                        item.Collect();
                    }
                }
                else
                {
                    // キーを離したらゲージリセット
                    ResetProgress();
                }
                return;
            }
        }

        // 対象から外れた場合
        HideUI();
        ResetProgress();
    }

    private void ShowUI(string text)
    {
        if(interactUI != null)
        {
            interactUI.text = text;
            interactUI.gameObject.SetActive(true);
        }
    }

    private void HideUI()
    {
        if(interactUI != null)
        {
            interactUI.gameObject.SetActive(false);
        }
    }

    private void ResetProgress()
    {
        currentHoldTime = 0f;
        if(progressImage != null)
        {
            progressImage.fillAmount = 0f;
            progressImage.gameObject.SetActive(false);
        }
    }

    // ゲームオーバー時の操作ロック
    public void LockInteraction()
    {
        this.enabled = false;

        HideUI();
        ResetProgress();
    }
}
