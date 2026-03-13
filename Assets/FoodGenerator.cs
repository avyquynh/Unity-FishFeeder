using UnityEngine;
using System.Collections;
public class FoodGenerator : MonoBehaviour
{
    public GameObject foodPrefab;    
    public float interval = 2f;
    void Start()
    {
        StartCoroutine(GenerateFoodCoroutine());
    }
IEnumerator GenerateFoodCoroutine()
    {
        while (true) 
        {
            GenerateFood();
            yield return new WaitForSeconds(interval);
        }
    }
    void GenerateFood() {
        if (foodPrefab != null) {
            Vector3 randomSpot = new Vector3(
                Random.Range(-5f, 5f), 
                0.6f, 
                Random.Range(-5f, 5f) 
            );

            Instantiate(foodPrefab, randomSpot, Quaternion.identity);
        }

        else
        {
            Debug.LogError("Please drag your food object into the Food Prefab slot!");
        }
    }
}
