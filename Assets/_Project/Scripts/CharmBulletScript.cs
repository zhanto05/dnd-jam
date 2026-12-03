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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.linearVelocity = transform.forward * speed;
        Destroy(gameObject, lifetime);
    }

    // Update is called once per frame
    void Update()
    {
        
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
        Destroy(gameObject);
    }
}
