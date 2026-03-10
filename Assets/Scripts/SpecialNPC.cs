using UnityEngine;

public class SpecialNPC : NPCController
{
    [Header("特殊NPC设置")]
    public Sprite[] frontSprites; // 多张正向图片
    private bool isFacingFront = true;
    private int currentFrontSpriteIndex = 0;

    protected override void Start()
    {
        base.Start();
        // 随机选择初始正向图片
        if (frontSprites.Length > 0)
        {
            currentFrontSpriteIndex = Random.Range(0, frontSprites.Length);
            frontSprite = frontSprites[currentFrontSpriteIndex];
        }
    }

    protected override void SetFrontSprite()
    {
        // 如果之前是背向，现在转回正向，则换一张脸
        if (!isFacingFront && frontSprites.Length > 0)
        {
            currentFrontSpriteIndex = Random.Range(0, frontSprites.Length);
            frontSprite = frontSprites[currentFrontSpriteIndex];
        }

        isFacingFront = true;
        base.SetFrontSprite();
    }

    protected override void SetBackSprite()
    {
        isFacingFront = false;
        base.SetBackSprite();
    }

    // 处理点击
    // 在SpecialNPC中，改用这个方法
    void OnMouseDown()
    {
        // 检查点击是否来自子对象
        Debug.Log("点击检测触发，对象: " + gameObject.name);

        // 向上查找SpecialNPC组件
        SpecialNPC special = GetComponentInParent<SpecialNPC>();
        if (special != null && special == this)
        {
            Debug.Log("特殊NPC被点击了！");

            if (GameManager.Instance == null)
            {
                Debug.LogError("GameManager.Instance 为空！");
                return;
            }

            GameManager.Instance.OnSpecialNPCClicked();
        }
    }
}