using UnityEngine;

public class NewMonoBehaviourScript1 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("OnTriggerEnter");
    }

    // Update is called once per frame
    void OnTriggerStay(Collider other)
    {
        Debug.Log("OnTriggerStay");
    }

    void OnTriggerExut(Collider other)
    {
        Debug.Log("OnTriggerExut");
    }
}
