using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GolemAttack : GolemState
{
    public GolemAttack(GolemBehaviour _attachedBehaviour) : base(_attachedBehaviour)
    {
        AudioSystem.GetInstance().PlaySound(ESound.BOSS_LAUGH, transform.position);
        attachedBehaviour.anim.runtimeAnimatorController = attachedBehaviour.attackAnim;
        attachedBehaviour.MeteorAttack();
        attachedBehaviour.StartCoroutine(SwitchToIdle());
        attachedBehaviour.StartCoroutine(StompSound());
    }

    public override void Execute() { }
    public override void OnDeath() { }
    private IEnumerator SwitchToIdle()
    {
        yield return new WaitForSeconds(8f);
        attachedBehaviour.ChangeState(new GolemIdle(attachedBehaviour));
    }
    private IEnumerator StompSound()
    {
        yield return new WaitForSeconds(0.2f);
        AudioSystem.GetInstance().PlaySound(ESound.BOSS_STOMP, transform.position);
        for (int i = 0; i < 3; i++)
        {
            yield return new WaitForSeconds(2f);
            attachedBehaviour.CameraShake();
            AudioSystem.GetInstance().PlaySound(ESound.BOSS_STOMP, transform.position);
        }
    }
    public override void OnTriggerEnter(Collider colision) { }
}

