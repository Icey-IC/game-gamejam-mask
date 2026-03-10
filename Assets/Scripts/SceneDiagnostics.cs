using UnityEngine;

public class SceneDiagnostics : MonoBehaviour
{
    void Start()
    {
        Invoke("DiagnoseScene", 0.5f);
    }

    void DiagnoseScene()
    {
        Debug.Log("=== 场景诊断 ===");

        // 检查相机
        Camera cam = Camera.main;
        if (cam != null)
        {
            Debug.Log($"相机: {cam.name}, 位置: {cam.transform.position}, 正交: {cam.orthographic}, Size: {cam.orthographicSize}");
        }
        else
        {
            Debug.LogError("? 找不到主相机！");
        }

        // 检查NPC
        NPCController[] npcs = FindObjectsOfType<NPCController>();
        Debug.Log($"NPC数量: {npcs.Length}");

        if (npcs.Length > 0)
        {
            GameObject firstNPC = npcs[0].gameObject;
            Debug.Log($"第一个NPC: {firstNPC.name}, 位置: {firstNPC.transform.position}");

            SpriteRenderer sr = firstNPC.GetComponentInChildren<SpriteRenderer>();
            if (sr != null)
            {
                Debug.Log($"  SpriteRenderer: enabled={sr.enabled}, sprite={sr.sprite?.name}");
                Debug.Log($"  Sorting Layer: {sr.sortingLayerName}, Order: {sr.sortingOrder}");
                Debug.Log($"  Color: {sr.color}");
            }
            else
            {
                Debug.LogWarning("  ? 没有SpriteRenderer！");
            }
        }

        // 检查Canvas
        Canvas[] canvases = FindObjectsOfType<Canvas>();
        Debug.Log($"Canvas数量: {canvases.Length}");
        foreach (Canvas canvas in canvases)
        {
            Debug.Log($"  Canvas: {canvas.name}, RenderMode: {canvas.renderMode}, SortOrder: {canvas.sortingOrder}");
        }
    }
}