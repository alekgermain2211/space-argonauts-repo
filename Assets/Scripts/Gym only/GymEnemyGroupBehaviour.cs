using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyGroupBehaviour : MonoBehaviour
{
    [SerializeField] private GameObject movingCameraTest;
   
    void Start()
    {
        StartCoroutine(EnemyTimer());
    }

    private IEnumerator EnemyTimer()
    {
 
        transform.parent = movingCameraTest.transform;
        transform.localPosition= new Vector3(0, 0, 350);
        yield return new WaitForSeconds(10f);
        transform.parent = null;
    }
}
