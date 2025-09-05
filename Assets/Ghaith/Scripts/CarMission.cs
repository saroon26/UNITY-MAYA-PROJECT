using UnityEngine;

public class EnableOnPlayer : MonoBehaviour
{
    public GameObject Car;
    public GameObject Carfinal;
    public GameObject Bunny;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            Car.SetActive(true);

        if (other.CompareTag("Player"))
            Bunny.SetActive(true);
    }
}
