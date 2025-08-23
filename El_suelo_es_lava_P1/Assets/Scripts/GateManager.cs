using System.Collections;
using UnityEngine;

public class GateManager : MonoBehaviour
{
    [Header("Portales con su destino")]

    [SerializeField] private Transform portalDestination;
    private GameObject player;
    private Rigidbody rigid;
    [SerializeField] float tpWaitTime;

    private void OnTriggerEnter(Collider other)
    {

        if (other.gameObject.CompareTag("Player"))
        {
            player = other.gameObject;
            rigid = player.GetComponent<Rigidbody>();
            StartCoroutine(Teleport());

        }
    }
    private IEnumerator Teleport()
    {
        yield return new WaitForSeconds(tpWaitTime);

        rigid.linearVelocity = Vector3.zero;
        player.transform.position = portalDestination.position;


    }
}
