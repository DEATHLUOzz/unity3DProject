using UnityEngine;

public class WaypointWalker : MonoBehaviour
{
    public Transform[] waypoints;
    public float speed = 3f;
    public float reachDistance = 0.2f;

    private int currentIndex = 0;
    private Animator animator;
    private RobotController robotController;
    private bool isWaiting = false;
    private bool isTalking = false; // 🔑 新增：讲解中状态

    void Start()
    {
        animator = GetComponent<Animator>();
        robotController = GetComponent<RobotController>();

        if (animator != null)
            animator.applyRootMotion = false;

        // 👋 程序一开始就显示欢迎语
        if (robotController != null)
        {
            isTalking = true;
            UIManager.ShowPrompt("Welcome! Let's start the journey.");
            robotController.Speak("Welcome! Let's start the journey.", null, () =>
            {
                UIManager.HidePrompt();
                isTalking = false;
            });
        }
    }

    void Update()
    {
        if (waypoints.Length == 0 || currentIndex >= waypoints.Length) return;
        if (isWaiting || isTalking) return; // ❌ 如果在等待或讲解，就不继续走

        Transform target = waypoints[currentIndex];

        // 移动
        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        // 朝向目标
        Vector3 direction = (target.position - transform.position).normalized;
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(direction),
                Time.deltaTime * 5f
            );
        }

        // 播放走路动画
        if (animator != null)
        {
            animator.SetBool("isWalking", true);
        }

        // 到达目标点
        if (Vector3.Distance(transform.position, target.position) < reachDistance)
        {
            WaypointAction action = target.GetComponent<WaypointAction>();
            if (action != null && action.shouldTalk)
            {
                isWaiting = true;
                animator.SetBool("isWalking", false);
                UIManager.ShowPrompt("Press 1 to listen or 2 to skip.");
            }
            else
            {
                currentIndex++;
                if (currentIndex >= waypoints.Length)
                {
                    if (animator != null) animator.SetBool("isWalking", false);
                    currentIndex = waypoints.Length - 1;
                    enabled = false;

                    // 🎬 结束语
                    if (robotController != null)
                    {
                        isTalking = true;
                        UIManager.ShowPrompt("The journey has ended. Thank you!");
                        robotController.Speak("The journey has ended. Thank you!", null, () =>
                        {
                            UIManager.HidePrompt();
                            isTalking = false;
                        });
                    }
                }
            }
        }
    }

    // 继续行走
    public void ContinueWalking()
    {
        isWaiting = false;
        UIManager.HidePrompt();
        currentIndex++;
    }

    // 播放讲解
    public void PlayTalk(WaypointAction action)
    {
        if (robotController != null)
        {
            isTalking = true; // 🔒 锁定输入
            robotController.Speak(action.talkText, action.talkClip, () =>
            {
                isTalking = false; // 🔓 解锁输入
                isWaiting = false;
                UIManager.HidePrompt();
                currentIndex++;
            });
        }
        else
        {
            isWaiting = false;
            UIManager.HidePrompt();
            currentIndex++;
        }
    }

    // Getter
    public bool IsWaiting() => isWaiting;
    public bool IsTalking() => isTalking;
    public int GetCurrentIndex() => currentIndex;
}
