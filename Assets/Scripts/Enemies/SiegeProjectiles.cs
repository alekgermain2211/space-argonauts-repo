using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SiegeProjectiles : MonoBehaviour
{
    private void OnCollisionEnter()
    {
        Destroy(gameObject);
    }
}
