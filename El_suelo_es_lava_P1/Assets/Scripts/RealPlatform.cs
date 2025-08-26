using System.Collections;
using UnityEngine;

public class RealPlatform : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(Activation());
        }

    }
    private IEnumerator Activation()
    {
        yield return new WaitForSeconds(2f);
        Debug.Log("Activacion de material o shader");
    }
}
