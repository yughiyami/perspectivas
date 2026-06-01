using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class AnimalWander : MonoBehaviour
{
    [Header("Settings")]
    public float wanderRadius = 10f;
    public float fleeDistance = 2f;
    public float walkSpeed = 2f;
    public float runSpeed = 5f;
    
    [Header("State")]
    public bool isHeld = false;

    private NavMeshAgent agent;
    private Animator animator;
    private Transform player;
    private float idleTimer;
    private bool isIdling = true;

    private Rigidbody rb;

    void Start()
    {
        agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();
        rb.isKinematic = true; // Kinematic by default for NavMesh
        
        GameObject playerObj = GameObject.Find("Player");
        if (playerObj != null) player = playerObj.transform;
        else if (Camera.main != null) player = Camera.main.transform;

        SetNewIdleTime();
    }

    void Update()
    {
        if (isHeld)
        {
            HandleHeldState();
            return;
        }

        // Handle falling if not on NavMesh and not close to ground
        if (!agent.enabled)
        {
            if (UnityEngine.AI.NavMesh.SamplePosition(transform.position, out UnityEngine.AI.NavMeshHit hit, 0.5f, UnityEngine.AI.NavMesh.AllAreas))
            {
                agent.enabled = true;
                rb.isKinematic = true;
            }
            else
            {
                // If in the air, ensure gravity is working
                if (rb.isKinematic) 
                {
                    rb.isKinematic = false;
                    rb.useGravity = true;
                }
                UpdateAnimator();
                return;
            }
        }

        if (!agent.isActiveAndEnabled || !agent.isOnNavMesh)
        {
            UpdateAnimator(); 
            return;
        }

        // Rest of the update logic...
        float distanceToPlayer = player != null ? Vector3.Distance(transform.position, player.position) : float.MaxValue;

        if (distanceToPlayer < fleeDistance)
        {
            FleeFromPlayer();
        }
        else if (isIdling)
        {
            idleTimer -= Time.deltaTime;
            if (idleTimer <= 0)
            {
                isIdling = false;
                Wander();
            }
        }
        else
        {
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
            {
                StartIdling();
            }
        }

        UpdateAnimator();
    }

    void HandleHeldState()
    {
        if (agent.enabled)
        {
            agent.enabled = false;
        }
        
        animator.SetBool("isWalking", false);
        animator.SetBool("isRunning", false);
        
        if (HasParameter("State")) animator.SetFloat("State", 0f);
        if (HasParameter("Vert")) animator.SetFloat("Vert", 0f);
    }

    void Wander()
    {
        if (!agent.isActiveAndEnabled || !agent.isOnNavMesh) return;

        Vector3 randomDirection = Random.insideUnitSphere * wanderRadius;
        randomDirection += transform.position;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomDirection, out hit, wanderRadius, 1))
        {
            agent.speed = walkSpeed;
            agent.SetDestination(hit.position);
        }
        else
        {
            StartIdling();
        }
    }

    void FleeFromPlayer()
    {
        if (!agent.isActiveAndEnabled || !agent.isOnNavMesh) return;

        isIdling = false;
        Vector3 fleeDirection = (transform.position - player.position).normalized;
        Vector3 targetPos = transform.position + fleeDirection * wanderRadius;
        
        NavMeshHit hit;
        if (NavMesh.SamplePosition(targetPos, out hit, wanderRadius, 1))
        {
            agent.speed = runSpeed;
            agent.SetDestination(hit.position);
        }
    }

    void StartIdling()
    {
        isIdling = true;
        SetNewIdleTime();
        if (agent.isActiveAndEnabled && agent.isOnNavMesh) agent.ResetPath();
    }

    void SetNewIdleTime()
    {
        idleTimer = Random.Range(3f, 5f);
    }

    void UpdateAnimator()
    {
        if (isHeld)
        {
            if (HasParameter("Vert")) animator.SetFloat("Vert", 0f, 0.1f, Time.deltaTime);
            if (HasParameter("State")) animator.SetFloat("State", 0f, 0.1f, Time.deltaTime);
            animator.SetBool("isWalking", false);
            animator.SetBool("isRunning", false);
            return;
        }

        float speed = agent.velocity.magnitude;
        bool isMoving = speed > 0.1f;
        bool isRunning = isMoving && agent.speed > walkSpeed + 0.5f;

        // ithappy Animator Logic:
        // Vert: 0 = Idle, 1 = Move
        // State (if moving): 0 = Walk, 1 = Run
        
        if (HasParameter("Vert"))
        {
            float targetVert = isMoving ? 1f : 0f;
            animator.SetFloat("Vert", Mathf.MoveTowards(animator.GetFloat("Vert"), targetVert, Time.deltaTime * 5f));
        }

        if (HasParameter("State"))
        {
            float targetState = isRunning ? 1f : 0f;
            // Only update State if we are moving, or keep it 0
            float currentState = animator.GetFloat("State");
            animator.SetFloat("State", Mathf.MoveTowards(currentState, targetState, Time.deltaTime * 5f));
        }

        // Keep bools updated for compatibility with other systems
        animator.SetBool("isWalking", isMoving && !isRunning);
        animator.SetBool("isRunning", isMoving && isRunning);
        
        // Add subtle rotation during idle to look "alive"
        if (isIdling && !isHeld && !isMoving)
        {
            if (Time.time % 7f < 0.01f) 
            {
                 transform.Rotate(0, Random.Range(-30, 30), 0);
            }
        }
    }

    private bool HasParameter(string paramName)
    {
        foreach (AnimatorControllerParameter param in animator.parameters)
        {
            if (param.name == paramName) return true;
        }
        return false;
    }
}
