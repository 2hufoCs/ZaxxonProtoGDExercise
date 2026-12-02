using System;
using UnityEngine;

public class Killbox : MonoBehaviour
{
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Player")) Destroy(other.gameObject);
    }
}
