using UnityEngine;
using UnityEngine.UIElements;

public class Boxes : MonoBehaviour
{
    public GameObject money;
    GameObject spawnedMoney;


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Attack"))
        {
            Debug.Log("Has destruido la caja");
            Destroy(gameObject);
            SpawnMoney();

        }
    }
    void SpawnMoney()
    {
        spawnedMoney = Instantiate(money, transform.position, transform.rotation);
        Debug.Log("SpawnMoney");
    }
}
