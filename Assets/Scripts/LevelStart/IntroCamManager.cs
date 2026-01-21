using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [SerializeField] private List<GameObject> virtualCam;
    [SerializeField] private GameObject countdown;
    void Start()
    {
        StartCoroutine(CameraSwitch());
    }

    private IEnumerator CameraSwitch()
    {
        yield return new WaitForSeconds(3);
        countdown.SetActive(true);
        virtualCam[1].SetActive(true);
        yield return new WaitForSeconds(4);
        virtualCam[2].SetActive(true);
    }
}
