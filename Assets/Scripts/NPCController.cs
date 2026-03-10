using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class NPCController : MonoBehaviour
{
    [Header("移动设置")]
    public float moveSpeed = 2f;
    public float wanderRadius = 10f;
    public float wanderTimer = 3f;

    [Header("视觉设置")]
    public Sprite frontSprite;
    public Sprite backSprite;
    /*
    public float bobSpeed = 2f;
    public float bobAmount = 0.1f;
    */
    [Header("渲染设置")]
    public float zSortingScale = 0.01f;

    private NavMeshAgent agent;
    private SpriteRenderer spriteRenderer;
    private Transform visualTransform;
    private float timer;
    private float bobTimer;
    private Vector3 lastPosition;
    private bool isInitialized = false; // 添加初始化标记

    float walkTimer;
    float idleTimer;
    float randomPhase;

    public void SetAppearance(Sprite front, Sprite back)
    {
        frontSprite = front;
        backSprite = back;
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = front;
        }
    }

    public void RandomizeMovement(float minSpeed, float maxSpeed, float minTimer, float maxTimer)
    {
        moveSpeed = Random.Range(minSpeed, maxSpeed);
        wanderTimer = Random.Range(minTimer, maxTimer);
        if (agent != null)
        {
            agent.speed = moveSpeed;
        }
    }

    protected virtual void Start()
    {
        randomPhase = Random.Range(0f, Mathf.PI * 2f);

        StartCoroutine(InitializeNPC());
    }

    // 使用协程延迟初始化
    IEnumerator InitializeNPC()
    {
        // 等待一帧，确保NavMesh已经加载
        yield return null;

        agent = GetComponent<NavMeshAgent>();

        // 强制设置2D配置（关键！）
        agent.updateRotation = false;
        agent.updateUpAxis = false;

        // 锁定旋转（额外保险）
        Quaternion fixedRotation = Quaternion.Euler(0, 0, 0);
        transform.rotation = fixedRotation;

        agent.speed = moveSpeed;

        // 确保有Collider
        Collider2D collider = GetComponent<Collider2D>();
        if (collider == null)
        {
            CircleCollider2D circle = gameObject.AddComponent<CircleCollider2D>();
            circle.radius = 0.3f;
        }

        // 查找或创建视觉子对象
        visualTransform = transform.Find("Visual");
        if (visualTransform == null)
        {
            GameObject visualObj = new GameObject("Visual");
            visualObj.transform.SetParent(transform);
            visualObj.transform.localPosition = Vector3.zero;
            visualObj.transform.localRotation = Quaternion.identity; // 确保子对象旋转为0
            visualTransform = visualObj.transform;

            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                SpriteRenderer newSR = visualObj.AddComponent<SpriteRenderer>();
                newSR.sprite = spriteRenderer.sprite;
                newSR.sortingLayerName = spriteRenderer.sortingLayerName;
                newSR.sortingOrder = spriteRenderer.sortingOrder;
                newSR.color = spriteRenderer.color;

                Destroy(spriteRenderer);
                spriteRenderer = newSR;
            }
        }
        else
        {
            spriteRenderer = visualTransform.GetComponent<SpriteRenderer>();
            visualTransform.localRotation = Quaternion.identity; // 重置子对象旋转
        }

        lastPosition = transform.position;
        bobTimer = Random.Range(0f, Mathf.PI * 2f);

        // 再等待一帧确保所有设置生效
        yield return null;

        SetNewDestination();
        UpdateZSorting();

        isInitialized = true;
    }

    protected virtual void Update()
    {
        // 只有初始化完成后才执行Update逻辑
        if (!isInitialized) return;

        // 强制保持旋转为0（额外安全措施）
        transform.rotation = Quaternion.Euler(0, 0, 0);

        timer += Time.deltaTime;
        if (timer >= wanderTimer)
        {
            SetNewDestination();
            timer = 0;
        }

        UpdateDirection();
        UpdateBobbing();
        UpdateZSorting();
    }

    void SetNewDestination()
    {
        if (agent == null || !isInitialized) return;

        Vector3 randomDirection = Random.insideUnitCircle * wanderRadius;
        randomDirection += transform.position;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomDirection, out hit, wanderRadius, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }

    void UpdateDirection()
    {
        if (!isInitialized) return;

        Vector3 velocity = transform.position - lastPosition;
        lastPosition = transform.position;

        if (velocity.magnitude < 0.001f) return;

        if (velocity.y > 0)
        {
            SetFrontSprite();
        }
        else if (velocity.y < 0)
        {
            SetBackSprite();
        }
    }

    protected virtual void SetFrontSprite()
    {
        if (spriteRenderer != null)
            spriteRenderer.sprite = frontSprite;
    }

    protected virtual void SetBackSprite()
    {
        if (spriteRenderer != null)
            spriteRenderer.sprite = backSprite;
    }

    void UpdateBobbing()
    {
        Vector3 pos = visualTransform.localPosition;

        // 站立时的慢浮动（永远存在）
        idleTimer += Time.deltaTime * 0.3f;
        float idleOffset = Mathf.Sin(idleTimer + randomPhase) * 0.03f;

        // 行走时的起伏
        float walkOffset = 0f;
        
        if (agent.velocity.magnitude > 0.1f)
        {
            walkTimer += Time.deltaTime * 6f;
            walkOffset = Mathf.Sin(walkTimer) * 0.06f;
        }
        
        pos.y = idleOffset + walkOffset;
        visualTransform.localPosition = pos;
    }
    void UpdateZSorting()
    {
        if (!isInitialized) return;

        Vector3 pos = transform.position;
        pos.z = pos.y * zSortingScale;
        transform.position = pos;
    }

    // 当对象被禁用时重置初始化状态
    void OnDisable()
    {
        isInitialized = false;
    }
}