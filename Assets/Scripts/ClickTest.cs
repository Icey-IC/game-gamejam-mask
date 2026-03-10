using UnityEngine;

public class ClickTest : MonoBehaviour
{
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("=== 鼠标点击了 ===");

            // 获取鼠标世界坐标
            Vector3 mousePos = Input.mousePosition;
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
            Debug.Log($"屏幕坐标: {mousePos}, 世界坐标: {worldPos}");

            // 2D Raycast
            Vector2 worldPos2D = new Vector2(worldPos.x, worldPos.y);
            RaycastHit2D hit = Physics2D.Raycast(worldPos2D, Vector2.zero);

            if (hit.collider != null)
            {
                Debug.Log($"点击到了对象: {hit.collider.gameObject.name}");
                Debug.Log($"对象位置: {hit.collider.transform.position}");
                Debug.Log($"Collider类型: {hit.collider.GetType()}");

                // 检查是否有SpecialNPC组件
                SpecialNPC special = hit.collider.GetComponent<SpecialNPC>();
                if (special == null)
                {
                    special = hit.collider.GetComponentInParent<SpecialNPC>();
                }

                if (special != null)
                {
                    Debug.Log(">>> 这是特殊NPC！<<<");
                    GameManager.Instance?.OnSpecialNPCClicked();
                }
                else
                {
                    NPCController normal = hit.collider.GetComponent<NPCController>();
                    if (normal == null)
                    {
                        normal = hit.collider.GetComponentInParent<NPCController>();
                    }
                    if (normal != null)
                    {
                        Debug.Log("这是普通NPC");
                    }
                }
            }
            else
            {
                Debug.Log("没有点击到任何对象");
            }
        }
    }
}