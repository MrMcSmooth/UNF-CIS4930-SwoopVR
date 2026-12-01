
using UnityEngine;
using UnityEngine.AI;
using MimicSpace;

[RequireComponent(typeof(Mimic))]
public class AlienLogic : MonoBehaviour
{
    private enum AlienState
    {
        Patrol,
        Chase,
        Flee,
        Hide
    }

    [Header("References")]
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Transform player;
    [SerializeField] private Transform patrolPointA;
    [SerializeField] private Transform patrolPointB;
    [SerializeField] private Transform hideSpot;

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float chaseSpeed = 3.5f;
    [SerializeField] private float scaredSpeed = 5f;
    [SerializeField] private float pointDistance = 0.5f;

    [Header("Chase Settings")]
    [SerializeField] private float chaseDistance = 8f;
    [SerializeField] private float loseDistance = 12f;
    [SerializeField] private float chaseStopDistance = 1.5f;
    [SerializeField] private float chaseUpdateInterval = 0.2f;

    [Header("Death Settings")]
    [SerializeField] private float killDistance = 1.2f;
    [SerializeField] private float killHeightDifference = 1.5f;
    [SerializeField] private LayerMask deathObstacleMask;

    private bool playerKilled = false;

    [Header("Mimic Animation")]
    [SerializeField] private float bodyHeight = 0.8f;
    [SerializeField] private float rotationSpeed = 8f;

    [Header("Alien Scare")]
    [SerializeField] private Material newMaterial;
    [SerializeField] private float sMaxDuration = 12f;
    [SerializeField] private float sDrain = 1f;
    public float sDuration = 12f;

    [Header("Hiding")]
    [SerializeField] private float hideDuration = 5f;

    [Header("Debug")]
    [SerializeField] private AlienState currentState = AlienState.Patrol;

    private Mimic myMimic;
    private Renderer alienRenderer;
    private Material originalMaterial;
    private Transform currentPatrolPoint;

    private float hideTimer;
    private float nextChaseUpdate;

    private void FindPlayer()
    {
        if (Loading.Instance != null)
        {
            player = Loading.Instance.PlayerCamera;
        }
        else if (Camera.main != null)
        {
            player = Camera.main.transform;
        }
    }

    void Start()
    {
        myMimic = GetComponent<Mimic>();

        FindPlayer();

        if (agent == null)
        {
            Debug.LogError("NavMesh Agent is not assigned!");
            enabled = false;
            return;
        }

        if (myMimic == null)
        {
            Debug.LogError("Mimic component is missing!");
            enabled = false;
            return;
        }

        if (!agent.isOnNavMesh)
        {
            NavMeshQueryFilter filter = new NavMeshQueryFilter
            {
                agentTypeID = agent.agentTypeID,
                areaMask = agent.areaMask
            };

            if (NavMesh.SamplePosition(
                agent.transform.position,
                out NavMeshHit hit,
                2f,
                filter))
            {
                if (!agent.Warp(hit.position))
                {
                    Debug.LogError("Failed to warp agent onto NavMesh!");
                    enabled = false;
                    return;
                }
            }
            else
            {
                Debug.LogError("No valid NavMesh near navigator!");
                enabled = false;
                return;
            }
        }

        if (agent.transform == transform ||
            agent.transform.IsChildOf(transform) ||
            transform.IsChildOf(agent.transform))
        {
            Debug.LogError(
                "Alien and Navigator must be separate objects!",
                this
            );

            enabled = false;
            return;
        }
        agent.updateRotation = false;

        alienRenderer = GetComponent<Renderer>();

        if (alienRenderer == null)
            alienRenderer = GetComponentInChildren<Renderer>();

        if (alienRenderer != null)
            originalMaterial = alienRenderer.material;

        sDuration = sMaxDuration;
        currentPatrolPoint = patrolPointA;

        BeginPatrol();
    }

    void Update()
    {
        if (agent == null || !agent.isOnNavMesh || playerKilled)
            return;

        if (Loading.Instance != null &&
            Loading.Instance.IsReloading)
            return;

        // Keep looking until the persistent player is found.
        if (player == null)
            FindPlayer();

        if (player != null &&
            (currentState == AlienState.Patrol ||
            currentState == AlienState.Chase))
        {
            float distance = HorizontalDistance(
                agent.transform.position,
                player.position
            );

            if (currentState == AlienState.Patrol &&
                distance <= chaseDistance)
            {
                BeginChase();
            }
            else if (currentState == AlienState.Chase &&
                    distance >= loseDistance)
            {
                BeginPatrol();
            }

            // Kill the player only while chasing.
            if (currentState == AlienState.Chase &&
                distance <= killDistance &&
                Mathf.Abs(transform.position.y -
                        player.position.y) <= killHeightDifference)
            {
                // Prevent killing through walls.
                bool blocked = Physics.Linecast(
                    transform.position,
                    player.position,
                    deathObstacleMask,
                    QueryTriggerInteraction.Ignore
                );

                if (!blocked)
                {
                    KillPlayer();
                    return;
                }
            }
        }

        switch (currentState)
        {
            case AlienState.Patrol:
                Patrol();
                break;

            case AlienState.Chase:
                Chase();
                break;

            case AlienState.Flee:
                Flee();
                break;

            case AlienState.Hide:
                UpdateHiding();
                break;
        }

        UpdateMimicMovement();
    }



    private void BeginPatrol()
    {
        currentState = AlienState.Patrol;

        agent.isStopped = false;
        agent.speed = walkSpeed;
        agent.stoppingDistance = 0.1f;

        if (currentPatrolPoint == null)
            currentPatrolPoint = patrolPointA != null
                ? patrolPointA : patrolPointB;

        if (currentPatrolPoint != null)
            SetNavDestination(currentPatrolPoint.position);
        else
            agent.ResetPath();
    }

    private void Patrol()
    {
        if (patrolPointA == null || patrolPointB == null)
            return;

        if (!agent.pathPending &&
            agent.hasPath &&
            agent.remainingDistance <= pointDistance)
        {
            currentPatrolPoint =
                currentPatrolPoint == patrolPointA
                ? patrolPointB
                : patrolPointA;

            SetNavDestination(currentPatrolPoint.position);
        }
    }

    private void BeginChase()
    {
        currentState = AlienState.Chase;

        agent.isStopped = false;
        agent.speed = chaseSpeed;
        agent.stoppingDistance = chaseStopDistance;

        nextChaseUpdate = 0f;
    }

    private void Chase()
    {
        if (player == null)
        {
            BeginPatrol();
            return;
        }

        if (Time.time < nextChaseUpdate)
            return;

        SetNavDestination(player.position);

        nextChaseUpdate =
            Time.time + chaseUpdateInterval;
    }

    private void KillPlayer()
    {
        if (playerKilled)
            return;

        if (Loading.Instance == null)
        {
            Debug.LogError("Loading manager not found!");
            return;
        }

        if (!Loading.Instance.RestartLevel())
            return;

        playerKilled = true;

        agent.isStopped = true;
        agent.ResetPath();

        myMimic.velocity = Vector3.zero;

        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.ClearDialogue();
            DialogueManager.Instance.ClearObjective();
        }

        Debug.Log("Player was killed by the alien.");
    }

    public void Scared()
    {
        if (!isActiveAndEnabled ||
            playerKilled ||
            agent == null ||
            !agent.isOnNavMesh)
        {
            return;
        }

        if (currentState == AlienState.Flee ||
            currentState == AlienState.Hide)
        {
            return;
        }

        Debug.Log("Alien received scare command!");

        if (hideSpot == null)
        {
            Debug.LogWarning("Alien has no hide spot!");
            return;
        }

        NavMeshQueryFilter filter = new NavMeshQueryFilter
        {
            agentTypeID = agent.agentTypeID,
            areaMask = agent.areaMask
        };

        if (!NavMesh.SamplePosition(
            hideSpot.position,
            out NavMeshHit hit,
            2f,
            filter))
        {
            Debug.LogWarning("Hide spot is not near a NavMesh!");
            return;
        }

        NavMeshPath path = new NavMeshPath();

        if (!agent.CalculatePath(hit.position, path) ||
            path.status != NavMeshPathStatus.PathComplete)
        {
            Debug.LogWarning("Alien cannot reach its hide spot!");
            return;
        }

        agent.ResetPath();
        agent.isStopped = false;
        agent.speed = scaredSpeed;
        agent.stoppingDistance = 0.1f;

        if (!agent.SetPath(path))
        {
            Debug.LogWarning("Failed to assign escape path!");
            BeginPatrol();
            return;
        }

        currentState = AlienState.Flee;
        sDuration = sMaxDuration;

        if (alienRenderer != null && newMaterial != null)
            alienRenderer.material = newMaterial;

        Debug.Log("Mimic is fleeing!");
    }

    private void Flee()
    {
        DrainAlien(sDrain * Time.deltaTime);

        if (sDuration <= 0f)
        {
            FinishScare();
            return;
        }
        if (!agent.pathPending &&
            agent.hasPath &&
            agent.remainingDistance <= pointDistance)
        {
            BeginHiding();
        }
    }


    private void BeginHiding()
    {
        currentState = AlienState.Hide;

        agent.isStopped = true;
        agent.ResetPath();

        hideTimer = hideDuration;

        Debug.Log("Mimic is hiding!");
    }

    private void UpdateHiding()
    {
        hideTimer -= Time.deltaTime;

        if (hideTimer <= 0f)
            FinishScare();
    }

    private void FinishScare()
    {
        if (alienRenderer != null &&
            originalMaterial != null)
        {
            alienRenderer.material = originalMaterial;
        }

        sDuration = sMaxDuration;

        if (player == null)
        {
            BeginPatrol();
            return;
        }

        float distance = HorizontalDistance(
            agent.transform.position,
            player.position
        );

        if (distance <= chaseDistance)
            BeginChase();
        else
            BeginPatrol();

        Debug.Log("Mimic finished hiding/fleeing!");
    }

    public void DrainAlien(float amount)
    {
        sDuration -= amount;
        sDuration = Mathf.Clamp(
            sDuration, 0f, sMaxDuration
        );
    }

    private void SetNavDestination(Vector3 destination)
    {
        NavMeshQueryFilter filter = new NavMeshQueryFilter
        {
            agentTypeID = agent.agentTypeID,
            areaMask = agent.areaMask
        };

        if (NavMesh.SamplePosition(
            destination,
            out NavMeshHit hit,
            3f,
            filter))
        {
            bool success = agent.SetDestination(hit.position);

            Debug.Log(
                "Destination: " + hit.position +
                " | Success: " + success
            );
        }
        else
        {
            Debug.LogWarning(
                "No NavMesh found near: " + destination
            );
        }
    }

    private float HorizontalDistance(Vector3 a, Vector3 b)
    {
        a.y = 0f;
        b.y = 0f;
        return Vector3.Distance(a, b);
    }

    private void UpdateMimicMovement()
    {
        transform.position =
            agent.transform.position +
            Vector3.up * bodyHeight;

        Vector3 velocity = agent.velocity;
        velocity.y = 0f;

        myMimic.velocity = velocity;

        if (velocity.sqrMagnitude > 0.04f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(
                    velocity,
                    Vector3.up
                );

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }
    }
}
