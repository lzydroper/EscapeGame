
using UnityEngine;
using UnityEngine.AI;

/*
 * 狱卒，基本框架是ai写的
 * agent部分全是ai写的
 */
namespace NPC
{
    public enum AIState
    {
        Patrol,
        Chase,
        ReturnToPatrol,
        Investigate,
        Animate
    }
    
    public enum AIInvestigatePhase
    {
        MovingToPoint,
        WaitingAtPoint
    }
    
    public class Jailor : MonoBehaviour
    {
        public Animator anim;

        [Header("视觉设置")]
        public float viewRadius = 10f;
        [Range(0, 360)] public float viewAngle = 120f;
        public LayerMask obstacleMask;

        [Header("感知冷却")]
        public float detectionCooldown = 2f;
        private float lastDetectionTime = -Mathf.Infinity;
        
        [Header("听觉冷却")]
        public float hearingCooldown = 1.5f;
        private float lastHeardTime = -Mathf.Infinity;
        
        [Header("巡逻设置")]
        public Transform[] patrolPoints = new Transform[2];
        private int currentPatrolIndex = 0;
        public float patrolSpeed = 2.0f;

        [Header("追击设置")]
        public float sightRange = 10f;      // 发现并开始追击的范围 (替代之前的chaseDistance)
        public float loseSightRange = 15f;  // 丢失目标的范围
        public float chaseSpeed = 4.5f;
        private Transform targetToChase;
        
        [Header("调查设置")]
        public float investigationWaitTime = 3.0f;
        private float waitTimer;
        private Vector3 investigationPoint;
        private AIInvestigatePhase currentInvestigatePhase;
        
        private NavMeshAgent agent;
        public AIState currentState;

        // 用于外部强制停止的布尔值
        private bool forceStopRequested = false;
        
        void Start()
        {
            agent = GetComponent<NavMeshAgent>();

            if (patrolPoints == null || patrolPoints.Length < 2 || patrolPoints[0] == null || patrolPoints[1] == null)
            {
                Debug.LogError("请在检视面板中为 'Patrol Points' 数组分配两个有效的 Transform！");
                enabled = false;
                return;
            }

            // 初始状态设置为巡逻
            ChangeState(AIState.Patrol);
        }
        
        void Update()
        {
            // GetChildAnimatorBool();
            // 追击的时候不需要再判断有没有看到了
            if (currentState != AIState.Chase &&
                IsInFieldOfView(Res.I.player.transform))
            {
                if (Time.time >= lastDetectionTime + detectionCooldown)
                {
                    lastDetectionTime = Time.time;
                    OnDetect();
                }
            }
            
            // 无论处于什么状态，都可能需要处理目标被销毁的情况，不可能，目标只有主角
            // if (targetToChase is not null && !targetToChase.gameObject.activeInHierarchy)
            // {
            //     // Debug.Log("追击目标已失效。");
            //     targetToChase = null; // 清除无效目标
            //     if (currentState == AIState.Chase)
            //     {
            //         ChangeState(AIState.ReturnToPatrol); // 如果正在追击，则返回巡逻
            //     }
            // }

            // 根据当前状态执行逻辑
            AIState previousState = currentState; // 记录执行转换检查前的状态

            switch (currentState)
            {
                case AIState.Patrol:
                    CheckPatrolTransitions();
                    if (currentState == previousState) PatrolBehavior(); // 仅当状态未改变时执行行为
                    break;
                case AIState.Chase:
                    CheckChaseTransitions();
                    if (currentState == previousState) ChaseBehavior();
                    break;
                case AIState.ReturnToPatrol:
                    CheckReturnToPatrolTransitions();
                    if (currentState == previousState) ReturnToPatrolBehavior();
                    break;
                case AIState.Investigate:
                    CheckInvestigateTransitions(); // 检查高优先级中断
                    if (currentState == previousState) InvestigateBehavior(); // 仅当状态未改变时执行调查行为
                    break;
                case AIState.Animate:
                    if (currentState == previousState) AnimateBehavior(); // 仅当状态未改变时执行调查行为
                    break;
            }
        }
        
        bool IsInFieldOfView(Transform target)
        {
            Vector3 dirToTarget = (target.position - transform.position).normalized;
            float distanceToTarget = Vector3.Distance(transform.position, target.position);

            if (Vector3.Angle(transform.forward, dirToTarget) < viewAngle / 2 && distanceToTarget <= viewRadius)
            {
                if (!Physics.Raycast(transform.position + Vector3.up * 1.6f, dirToTarget, distanceToTarget, obstacleMask))
                {
                    Debug.DrawRay(transform.position + Vector3.up * 1.6f, dirToTarget * distanceToTarget, Color.red);
                    return true;
                }
            }
            return false;
        }

        // 观测到主角
        private void OnDetect()
        {
            // Debug.Log($"{gameObject.name}：发现了主角");
            // 看到了主角，
            AudioManager.I.bgs_play(SoundBgs.jailor_detected);
            AssignChaseTarget(Res.I.player.transform);
        }
        // 听到异常声音
        public void OnHeard(Vector3 position)
        {
            // 追击的时候不需要判断听
            if (currentState == AIState.Chase ||
                Time.time < lastHeardTime + hearingCooldown) 
                return;

            lastHeardTime = Time.time;

            // Debug.Log($"{gameObject.name}：发现了异常，目标位于：{position}");
            // 发现异常，去调查一下
            GoInvestigateLocation(position);
        }

        // 在视图显示可视区域
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, viewRadius);

            Vector3 left = DirFromAngle(-viewAngle / 2);
            Vector3 right = DirFromAngle(viewAngle / 2);

            Gizmos.color = Color.blue;
            Gizmos.DrawLine(transform.position, transform.position + left * viewRadius);
            Gizmos.DrawLine(transform.position, transform.position + right * viewRadius);
        }

        private Vector3 DirFromAngle(float angleInDegrees)
        {
            angleInDegrees += transform.eulerAngles.y;
            return new Vector3(Mathf.Sin(angleInDegrees * Mathf.Deg2Rad), 0, Mathf.Cos(angleInDegrees * Mathf.Deg2Rad));
        }
        
        private void ChangeState(AIState newState)
        {
            if (currentState == newState && currentState != AIState.Patrol) return; // 避免不必要地重复进入（巡逻可以重复进入以更新目标）

            currentState = newState;
            // Debug.Log($"AI 状态切换到: {newState}");

            switch (newState)
            {
                case AIState.Patrol:
                    // 进入巡逻状态的初始设置
                    // currentPatrolIndex 应该在 ReturnToPatrol 状态结束时或初次进入时被正确设置
                    GoToPatrolPoint(currentPatrolIndex);
                    break;
                case AIState.Chase:
                    // 进入追击状态的初始设置
                    if (targetToChase is not null)
                    {
                        agent.SetDestination(targetToChase.position);
                    }
                    else // 如果没有目标了，不应该进入追击状态
                    {
                        ChangeState(AIState.ReturnToPatrol);
                    }
                    break;
                case AIState.ReturnToPatrol:
                    // 进入返回巡逻状态的初始设置
                    FindAndGoToNearestPatrolPoint();
                    break;
                case AIState.Investigate: // 新增: 进入调查状态的设置
                    currentInvestigatePhase = AIInvestigatePhase.MovingToPoint;
                    if (agent.isOnNavMesh) agent.SetDestination(investigationPoint);
                    // Debug.Log($"开始前往调查地点: {investigationPoint}");
                    break;
            }
        }

        // --- 状态行为函数 ---
        void PatrolBehavior()
        {
            // 如果代理没有待处理的路径并且已接近当前目标点
            if (!agent.pathPending && agent.remainingDistance < 0.5f)
            {
                currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
                GoToPatrolPoint(currentPatrolIndex);
            }
            anim.SetBool("HaveTarget",false);
            
        }

        void ChaseBehavior()
        {
            if (targetToChase is not null)
            {
                agent.SetDestination(targetToChase.position); // 持续更新目标位置
                agent.speed = chaseSpeed; // 追击速度设置，可以根据需要调整或基于其他条件动态变化
                anim.SetBool("HaveTarget", true);
            }
            else // 目标丢失（可能在切换状态后，目标立刻被销毁了）
            {
                ChangeState(AIState.ReturnToPatrol);
            }
        }

        void ReturnToPatrolBehavior()
        {
            // 行为主要是在ChangeState时设置目标，这里等待到达
            if (!agent.pathPending && agent.remainingDistance < 0.5f)
            {
                // 已到达最近的巡逻点，现在可以切换到巡逻状态了
                // currentPatrolIndex 已经被 FindAndGoToNearestPatrolPoint 设置为最近的那个
                // Debug.Log($"已返回到最近巡逻点 {patrolPoints[currentPatrolIndex].name}，开始正常巡逻。");
                ChangeState(AIState.Patrol); // 会自动从 currentPatrolIndex 开始巡逻
            }
        }
        
        void InvestigateBehavior()
        {
            switch (currentInvestigatePhase)
            {
                case AIInvestigatePhase.MovingToPoint:
                    // 到达判断
                    if (!agent.pathPending && agent.remainingDistance < 0.5f)
                    {
                        // Debug.Log($"已到达调查地点 ({investigationPoint})。开始观察 {investigationWaitTime} 秒...");
                        currentInvestigatePhase = AIInvestigatePhase.WaitingAtPoint;
                        waitTimer = investigationWaitTime;
                        if(agent.isOnNavMesh) agent.isStopped = true; // 到达后停止移动以进行观察

                        // 在这里可以触发“环顾四周”的动画
                        // animator.SetTrigger("LookAround");
                    }
                    break;

                case AIInvestigatePhase.WaitingAtPoint:
                    waitTimer -= Time.deltaTime;
                    // 可以在这里持续播放“观察”动画或执行其他观察行为

                    if (waitTimer <= 0f)
                    {
                        // Debug.Log("调查点观察结束，未发现可疑情况。");
                        if(agent.isOnNavMesh) agent.isStopped = false; // 准备移动，恢复NavMeshAgent控制
                        ChangeState(AIState.ReturnToPatrol); // 观察结束，返回巡逻
                    }
                    break;
            }
        }

        void AnimateBehavior()
        {
            // 用来播动画啥的，还没想好
            agent.isStopped = true;
        }

        // --- 状态转换检查函数 ---
        void CheckPatrolTransitions()
        {
            // 1. 检查是否被外部强制停止
            if (forceStopRequested)
            {
                forceStopRequested = false; // 重置请求
                // 注意：在巡逻状态下被强制停止，如果目标也为空，则继续巡逻。
                // 如果有目标，则通常不会在巡逻时强制停止，而是先进入追击。
                // 但如果逻辑上需要在巡逻时也能被"停止"（比如待机），则需要一个 Idle 状态。
                // 按原题意，forceStop 是针对追击的，这里暂时不处理从巡逻直接到返回。
                return;
            }

            // 2. 检查是否有可追击的目标
            if (targetToChase is not null)
            {
                float distanceToTarget = Vector3.Distance(transform.position, targetToChase.position);
                if (distanceToTarget <= sightRange)
                {
                    ChangeState(AIState.Chase);
                }
            }
        }

        void CheckChaseTransitions()
        {
            // 1. 检查是否被外部强制停止
            if (forceStopRequested)
            {
                forceStopRequested = false; // 重置请求
                // Debug.Log("追击被外部请求强制停止。");
                targetToChase = null; // 清除目标，因为是强制停止
                ChangeState(AIState.ReturnToPatrol);
                return;
            }

            // 2. 检查目标是否丢失或太远
            if (targetToChase is null) // 目标可能被销毁
            {
                ChangeState(AIState.ReturnToPatrol);
                return;
            }

            float distanceToTarget = Vector3.Distance(transform.position, targetToChase.position);
            if (distanceToTarget > loseSightRange)
            {
                // Debug.Log($"目标 {targetToChase.name} 超出追击范围。");
                // 可选：是否清除targetToChase？如果只是暂时超出范围，下次接近仍可追击。
                // 如果希望彻底放弃，则 targetToChase = null;
                ChangeState(AIState.ReturnToPatrol);
            }
        }

        void CheckReturnToPatrolTransitions()
        {
            // 1. 检查是否被外部强制停止 (通常在返回时不会再被强制停止，但可以加上)
            if (forceStopRequested)
            {
                forceStopRequested = false;
                // 如果在返回途中又被强制停止，通常是已有新指令，
                // 但按原逻辑，我们只是重置标志。
            }

            // 2. 是否在返回途中又发现了可追击的目标？ (使AI更灵敏)
            if (targetToChase is not null)
            {
                float distanceToTarget = Vector3.Distance(transform.position, targetToChase.position);
                if (distanceToTarget <= sightRange)
                {
                    ChangeState(AIState.Chase);
                }
            }
            // 主要的转换是在 ReturnToPatrolBehavior 中，当到达目标点时切换到 Patrol
        }
        
        void CheckInvestigateTransitions()
        {
            // 优先级 1: 强制停止
            if (forceStopRequested)
            {
                if(agent.isOnNavMesh) agent.isStopped = false; // 确保可以移动
                forceStopRequested = false;
                // Debug.Log("调查被外部请求强制停止。");
                targetToChase = null; // 通常强制停止也意味着放弃当前目标
                ChangeState(AIState.ReturnToPatrol);
                return;
            }

            // 优先级 2: 发现可直接追击的目标 (无论在移动中还是在等待中)
            if (targetToChase is not null)
            {
                float distanceToTarget = Vector3.Distance(transform.position, targetToChase.position);
                if (distanceToTarget <= sightRange)
                {
                    if(agent.isOnNavMesh) agent.isStopped = false; // 确保可以移动
                    // Debug.Log($"在调查状态下 ({currentInvestigatePhase}) 发现可追击目标 {targetToChase.name}！");
                    ChangeState(AIState.Chase);
                }
            }
            // 注意：内部从 WaitingAtPoint 因计时结束而转换到 ReturnToPatrol 的逻辑在 InvestigateBehavior 中处理
        }

        // --- 辅助函数 ---
        void GoToPatrolPoint(int pointIndex)
        {
            if (patrolPoints == null || patrolPoints.Length == 0 || patrolPoints[pointIndex] is null) return;
            agent.SetDestination(patrolPoints[pointIndex].position);
            // Debug.Log($"前往巡逻点: {patrolPoints[pointIndex].name}"); // 避免过多日志
        }

        void FindAndGoToNearestPatrolPoint()
        {
            if (patrolPoints == null || patrolPoints.Length == 0)
            {
                // Debug.LogError("没有巡逻点可返回！");
                ChangeState(AIState.Patrol); // 尝试回到巡逻（虽然可能没有点）
                return;
            }

            float minDistance = Mathf.Infinity;
            int nearestPointIndex = 0;

            for (int i = 0; i < patrolPoints.Length; i++)
            {
                if (patrolPoints[i] is null) continue;
                float distanceToPoint = Vector3.Distance(transform.position, patrolPoints[i].position);
                if (distanceToPoint < minDistance)
                {
                    minDistance = distanceToPoint;
                    nearestPointIndex = i;
                }
            }
            currentPatrolIndex = nearestPointIndex; // 更新当前巡逻点索引为最近的
            GoToPatrolPoint(currentPatrolIndex);
            // Debug.Log($"寻找最近巡逻点: {patrolPoints[currentPatrolIndex].name}，正在前往。");
        }

        // --- 公开接口函数 ---
        // 当外部函数传入一个 Transform 时调用此函数来指定追击目标
        // 暂且内部调用，不确保后续是否会有剧情演出
        public void AssignChaseTarget(Transform newTarget)
        {
            targetToChase = newTarget;
            if (newTarget is not null)
            {
                // Debug.Log($"接收到追击目标: {newTarget.name}");
                // 如果当前不在追击，且目标在视野内，则切换到追击
                // 这个逻辑会由 Patrol 状态的 CheckPatrolTransitions 处理，或者可以这里直接判断切换
                if (currentState == AIState.Patrol) 
                {
                     float distanceToTarget = Vector3.Distance(transform.position, targetToChase.position);
                     if (distanceToTarget <= sightRange)
                     {
                         ChangeState(AIState.Chase);
                     }
                } else if (currentState == AIState.ReturnToPatrol) 
                { // 如果正在返回时分配了新目标
                     float distanceToTarget = Vector3.Distance(transform.position, targetToChase.position);
                     if (distanceToTarget <= sightRange)
                     {
                         ChangeState(AIState.Chase);
                     }
                }
                // 如果当前已经在追击其他目标，则targetToChase会被更新，ChaseBehavior会处理
            }
            else // 如果传入 null，表示取消当前追击（如果AI正在追击）
            {
                if (currentState == AIState.Chase)
                {
                    // Debug.Log("通过 AssignChaseTarget(null) 取消追击。");
                    ChangeState(AIState.ReturnToPatrol);
                }
            }
        }

        // void GetChildAnimatorBool()
        // {
        //     // 获取子物体
        //     Transform child = transform.Find("狱卒模型");
        //
        //     if (child != null)
        //     {
        //         anim = child.GetComponent<Animator>();
        //         if (anim != null)
        //         {
        //             bool value = anim.GetBool("HaveTarget"); // 替换为你的参数名
        //             // Debug.Log("Animator Bool 值为: " + value);     // 喜欢在update写debuglog的都应该被枪毙
        //         }
        //         else
        //         {
        //             Debug.LogWarning("子物体上没有 Animator 组件");
        //         }
        //     }
        //     else
        //     {
        //         Debug.LogWarning("找不到指定的子物体");
        //     }
        // }

        public void GoInvestigateLocation(Vector3 location)
        {
            // Debug.Log($"接收到调查指令，前往地点: {location}");
            investigationPoint = location;
            // 可选: 如果希望调查时完全忽略之前可能存在的 targetToChase，可以在这里清除它
            // targetToChase = null;
            ChangeState(AIState.Investigate); // 切换到调查状态，会从MovingToPoint开始
        }

        // 外部函数调用此方法来通过布尔条件强制停止追击
        public void RequestStopChase(bool stop)
        {
            if (stop)
            {
                // Debug.Log("接收到外部请求，尝试强制停止追击。");
                forceStopRequested = true; // 设置请求标志，由当前状态的转换逻辑处理
            }
            // 如果 stop 为 false，可以考虑是否清除 forceStopRequested，
            // 但通常这个函数只用于触发停止。
        }
        
        // 与玩家发生碰
        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.CompareTag("Player"))
            {
                Debug.Log("逮捕玩家");
            
                // ChangeState(AIState.Animate);
                HintManager.I.ShowHint("<color=red>你被抓住了！</color>");
                Res.I.playerController.Die();
                // 理论上动画播完后自动取消animate状态，但是现在没有animate
            }
        }
    }
}