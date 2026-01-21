using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GolemDead : GolemState
{
    private bool isDead = true;
    public GolemDead(GolemBehaviour _attachedBehaviour) : base(_attachedBehaviour)
    {
        attachedBehaviour.golemHealthBar.SetActive(false);
        EventSystem.GetInstance().TriggerEvent(EEvents.ON_DISABLING_COLLIDER, null);
    }
    public override void Execute()
    {
        if (isDead)
        {
            OnDeath();
            isDead = false;
        }
        attachedBehaviour.StartCoroutine(OnGolemDefeated());
    }
    public override void OnDeath()
    {
        attachedBehaviour.OnDeath();
    }
    public override void OnTriggerEnter(Collider colision)
    { }
    private IEnumerator OnGolemDefeated()
    {
        attachedBehaviour.anim.runtimeAnimatorController = attachedBehaviour.backRunAnim;
        attachedBehaviour.transform.Translate(Vector3.back * 200 * Time.deltaTime);
        yield return new WaitForSeconds(3f);
        EventSystem.GetInstance().TriggerEvent(EEvents.ON_CUTSCENE_START, null);
        attachedBehaviour.endCutscene.SetActive(true);
    }
}
