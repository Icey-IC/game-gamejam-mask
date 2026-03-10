using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI面板")]
    public GameObject winPanel;
    public GameObject losePanel;
    public GameObject pausePanel;
    public TextMeshProUGUI messageText;
    public TextMeshProUGUI loseMessageText; // 失败面板的消息文本
    public AudioSource audioSource;
    public AudioClip WINClip;
    public AudioClip MenuClip;


    [Header("计时器UI")]
    public TextMeshProUGUI timerText; // 倒计时显示

    [Header("游戏设置")]
    public float gameTime = 60f; // 游戏时长（秒）
    public int maxClicksInWindow = 5; // 在时间窗口内的最大点击次数
    public float clickWindowDuration = 2f; // 点击检测时间窗口（秒）

    [Header("游戏状态")]
    private bool gameWon = false;
    private bool gameLost = false;
    private bool isPaused = false;
    private float remainingTime;

    // 连点检测
    private List<float> clickTimes = new List<float>();

    // 静态变量，用于在场景之间传递NPC数量增量
    public static int npcCountBonus = 0;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // 初始化UI
        if (winPanel != null)
            winPanel.SetActive(false);

        if (losePanel != null)
            losePanel.SetActive(false);

        if (pausePanel != null)
            pausePanel.SetActive(false);

        Time.timeScale = 1f;

        // 初始化计时器
        remainingTime = gameTime;
        UpdateTimerDisplay();
    }

    void Update()
    {
        // 游戏进行中才更新
        if (!gameWon && !gameLost && !isPaused)
        {
            // 更新倒计时
            remainingTime -= Time.deltaTime;
            UpdateTimerDisplay();

            // 时间到了
            if (remainingTime <= 0)
            {
                OnTimeUp();
                return;
            }

            // 检测点击
            if (Input.GetMouseButtonDown(0))
            {
                // 记录点击时间
                clickTimes.Add(Time.time);

                // 检查是否连点过快
                if (CheckSpamClicking())
                {
                    OnSpamClicking();
                    return;
                }

                // 正常点击检测
                CheckNPCClick();
            }
        }

        // ESC键打开/关闭暂停菜单
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            audioSource.PlayOneShot(MenuClip);
            if (gameWon || gameLost) return;

            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    void UpdateTimerDisplay()
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(remainingTime / 60f);
            int seconds = Mathf.FloorToInt(remainingTime % 60f);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);

            // 时间少于10秒时变红色警告
            if (remainingTime <= 10f)
            {
                timerText.color = Color.red;
            }
            else
            {
                timerText.color = Color.white;
            }
        }
    }

    bool CheckSpamClicking()
    {
        // 清理超出时间窗口的点击记录
        float currentTime = Time.time;
        clickTimes.RemoveAll(t => currentTime - t > clickWindowDuration);

        // 检查在时间窗口内的点击次数
        if (clickTimes.Count > maxClicksInWindow)
        {
            return true;
        }

        return false;
    }

    void OnSpamClicking()
    {
        if (gameLost) return;

        gameLost = true;
        Debug.Log("连点失败！");

        Time.timeScale = 0f;

        if (losePanel != null)
        {
            losePanel.SetActive(true);
        }

        if (loseMessageText != null)
        {
            loseMessageText.text = "很多无辜群众被送进监狱\n\n你被革职了";
        }
    }

    void OnTimeUp()
    {
        if (gameLost) return;

        gameLost = true;
        Debug.Log("时间到！游戏失败！");

        Time.timeScale = 0f;

        if (losePanel != null)
        {
            losePanel.SetActive(true);
        }

        if (loseMessageText != null)
        {
            loseMessageText.text = "时间用尽\n\n面具大盗逃跑了";
        }
    }

    void CheckNPCClick()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 mousePos2D = new Vector2(mousePos.x, mousePos.y);

        RaycastHit2D hit = Physics2D.Raycast(mousePos2D, Vector2.zero);

        if (hit.collider != null)
        {
            SpecialNPC specialNPC = hit.collider.GetComponent<SpecialNPC>();
            if (specialNPC == null)
            {
                specialNPC = hit.collider.GetComponentInParent<SpecialNPC>();
            }

            if (specialNPC != null)
            {
                OnSpecialNPCClicked();
            }
        }
    }

    public void OnSpecialNPCClicked()
    {
        if (gameWon || gameLost) return;

        gameWon = true;
        Debug.Log("游戏胜利！");
        audioSource.PlayOneShot(WINClip);

        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }

        if (messageText != null)
        {
            messageText.text = "恭喜你找到了他！";
        }

        Time.timeScale = 0f;
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;

        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
        }

        Debug.Log("游戏暂停");
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }

        Debug.Log("游戏继续");
    }

    public void ReturnToTitle()
    {
        Debug.Log("返回标题场景");
        Time.timeScale = 1f;

        // 重置NPC数量加成
        npcCountBonus = 0;

        SceneManager.LoadScene(0);
    }

    public void LoadNextScene()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        // 检查是否有下一个场景
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            Debug.Log($"加载场景 {nextSceneIndex}");
            Time.timeScale = 1f;
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            Debug.Log("没有更多场景，增加难度重新开始当前场景！");

            // 增加NPC数量
            npcCountBonus += 10;
            Debug.Log($"NPC数量加成: +{npcCountBonus}");

            Time.timeScale = 1f;
            SceneManager.LoadScene(currentSceneIndex);
        }
    }

    public void RestartScene()
    {
        Debug.Log("重新开始当前场景");

        // 重新开始时不增加难度，保持当前难度
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Debug.Log("退出游戏");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }
}