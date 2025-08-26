using System;
using System.Collections;
using System.Net.Sockets;
using UnityEngine;

public class Key : MonoBehaviour
{
    private Transform gate;
    private Animator anim;
    private void Start()
    {
        anim = gameObject.GetComponent<Animator>();
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(VanishKey());
        }
    }

    private IEnumerator VanishKey()
    {
        yield return new WaitForSeconds(2f);
        //anim.Play("Desaparecer");
    }
}
