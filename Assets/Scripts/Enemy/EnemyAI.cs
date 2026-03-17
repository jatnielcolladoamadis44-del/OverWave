using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(EnemyHealth))]
public class EnemyAI : MonoBehaviour
{
    [Header("Stats")]
    public float detectionRange = 100f;
    public float attackRange = 2f;
    public float attackDamage = 10f;
    public float attackCooldown = 1.5f;
    public float moveSpeed = 3.5f;

    private NavMeshAgent _agent;
    private Transform _player;
    private float _lastAttackTime;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _agent.speed = moveSpeed;
    }

    private void Start()
    {
        if (PlayerHealth.Instance != null)
            _player = PlayerHealth.Instance.transform;
    }

    private void Update()
    {
        if (_player == null) return;
        float dist = Vector3.Distance(transform.position, _player.position);

        if (dist <= attackRange)
        {
            _agent.isStopped = true;
            transform.LookAt(new Vector3(_player.position.x, transform.position.y, _player.position.z));
            if (Time.time - _lastAttackTime >= attackCooldown)
            {
                _lastAttackTime = Time.time;
                PlayerHealth.Instance?.TakeDamage(attackDamage);
            }
        }
        else if (dist <= detectionRange)
        {
            _agent.isStopped = false;
            _agent.SetDestination(_player.position);
        }
        else
        {
            _agent.isStopped = true;
        }
    }
}