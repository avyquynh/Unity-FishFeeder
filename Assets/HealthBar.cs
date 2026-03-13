using UnityEngine;

public class HealthBar : MonoBehaviour
{
    public float health = 100;
    public float healthDecayRate = 2;
    public GameObject fish;
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        health = health - Time.deltaTime * healthDecayRate;
        Debug.Log("Health: " + health);
        
        transform.localScale = new Vector3(health / 100f * 10, 1, 1);

        if (health < 0){
            Destroy(fish);
            Destroy(this.gameObject);
        }
    }

    // Debug.Log call
}
