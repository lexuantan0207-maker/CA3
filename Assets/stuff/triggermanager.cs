using UnityEngine;

public class triggermanager : MonoBehaviour
{
    public GameObject nextTrigger;

    private void OnTriggerEnter(Collider other)
    {
        nextTrigger.SetActive(true);
    }
}