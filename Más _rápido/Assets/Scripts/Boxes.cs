using UnityEngine;

public class Boxes : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Attack"))
        {
            Debug.Log("Has destruido la caja");
            Destroy(gameObject);
        }
       

    }
}
