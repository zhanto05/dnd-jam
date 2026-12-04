using UnityEngine;

public class CharmBulletScript : MonoBehaviour
{
    [SerializeField]
    float speed;
    [SerializeField]
    float lifetime;
    [SerializeField]
    Rigidbody rb;
    [SerializeField]
    int terrainMask;
    [SerializeField]
    int entityMask;

    [SerializeField]
    GameObject trailPrefab;
    Transform trailInstance;
    [SerializeField]
    GameObject hitFx;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.linearVelocity = transform.forward * speed;
        trailInstance = Instantiate(trailPrefab, transform.position, Quaternion.identity).transform;
        Invoke("Despawn", lifetime);
    }

    // Update is called once per frame
    void Update()
    {
        trailInstance.position = transform.position;
    }

    private void OnTriggerEnter(Collider other)
    {
        //print(other.gameObject.name + " on layer " + other.gameObject.layer);
        if (other.gameObject.layer != terrainMask && other.gameObject.layer != entityMask)
        {
            return;
        }
        if (other.gameObject.layer == terrainMask)
        {
            Despawn();
            return;
        }
        /*ignore objects that:
         * A) dont have an enemy controller script
         * B) are already charmed
         * C) are already paired to another enemy
         * */
        if (other.gameObject.TryGetComponent<BaseEnemyController>(out BaseEnemyController enemyController) && !GameControllerScript.instance.charmedEnemies.Contains(enemyController) && !enemyController.isPaired)
        {
            enemyController.OnCharm();
            Despawn();
            return;
        }
    }


    void Despawn()
    {
        ParticleSystem trailParticles = trailInstance.gameObject.GetComponent<ParticleSystem>();
        if (trailParticles.isPlaying)
        {
            trailParticles.Stop();
        }
        if (hitFx != null)
        {
            Instantiate(hitFx, transform.position, Quaternion.identity);
        }
        Destroy(gameObject);
    }
}
