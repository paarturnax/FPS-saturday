using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private ParticleSystem explosionFX;
    [SerializeField] private AudioClip explosionSound;
    [SerializeField] private int damage;
    private NavMeshAgent agent;
    private bool isDead;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        agent.SetDestination(player.position);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isDead && other.transform == player)
        {
            other.gameObject.GetComponent<Health>().TakeDamage(damage);
            Die();
        }
    }

    public void Die()
    {
        if (isDead) return;

        isDead = true;
        ParticleSystem spawnedFX = Instantiate(explosionFX, transform.position, Quaternion.identity);
        spawnedFX.Play();
        AudioSource.PlayClipAtPoint(explosionSound, transform.position);
        Destroy(spawnedFX.gameObject, 2f);
        Destroy(gameObject);
    }
}
