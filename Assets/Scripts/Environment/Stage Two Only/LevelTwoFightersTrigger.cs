using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelTwoFightersTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag =="Player")
        {
            EventSystem.GetInstance().TriggerEvent(EEvents.ON_FIGHTERS_SPAWN, null);
        }
    }
}
