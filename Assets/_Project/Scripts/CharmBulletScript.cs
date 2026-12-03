using UnityEngine;

public class CharmBulletScript : MonoBehaviour
{
    [SerializeField]
    float speed;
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
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        print(other.gameObject.name + " on layer " + other.gameObject.layer);
        if (other.gameObject.layer != terrainMask && other.gameObject.layer != entityMask)
        {
            return;
        }
        if (other.gameObject.layer == terrainMask)
        {
            Despawn();
            return;
        }
        if (other.gameObject.TryGetComponent<BaseEnemyController>(out BaseEnemyController enemyController))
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
