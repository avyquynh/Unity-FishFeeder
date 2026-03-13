using UnityEngine;

public class FishMovement : MonoBehaviour
{
    public float speed;
    public float rotationSpeed;
    
    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Collision Happened with " + collision.gameObject);
        Destroy(collision.gameObject);
        healthbar.health = healthbar.health + 10f;
    }

    public HealthBar healthbar;
    void Start()
    {
     
    }

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        transform.Translate(0, 0, v * speed * Time.deltaTime);
        transform.Rotate(0, h * rotationSpeed * Time.deltaTime, 0);
    }
}
