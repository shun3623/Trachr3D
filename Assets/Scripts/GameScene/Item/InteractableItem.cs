using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class InteractableItem : MonoBehaviour
{
    [Header("長押し設定")]
    [SerializeField] public float HoldTime;        // 回収に必要な秒数
    public void Collect()
    {
        // GameManagerに通知して自身を消去
        if(GameManager.Instance != null)
        {
            GameManager.Instance.AddItem();
        }

        gameObject.SetActive(false);
    }
}
