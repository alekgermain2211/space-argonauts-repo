using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GolemIdle : GolemState
{
    private bool hitAnim = false;
    public GolemIdle(GolemBehaviour _attachedBehaviour) : base(_attachedBehaviour)
    {
        attachedBehaviour.golemCollider.enabled = true;
        attachedBehaviour.GolemIdleColor();
        attachedBehaviour.StartCoroutine(SwitchToAttack());
        attachedBehaviour.anim.runtimeAnimatorController = attachedBehaviour.idleAnim;
    }
    public override void Execute()
    {
        if (attachedBehaviour.golemHealth <= 0)
        {
            attachedBehaviour.ChangeState(new GolemDead(attachedBehaviour));
        }
    }
    public override void OnTriggerEnter(Collider colision) { }
    public override void OnDeath() { }

    private IEnumerator SwitchToAttack()
    {
        yield return new WaitForSeconds(8.5f);
        attachedBehaviour.golemCollider.enabled = false;
        yield return new WaitForSeconds(0.5f);
        if (attachedBehaviour.golemHealth > 0)
        {
            attachedBehaviour.ChangeState(new GolemAttack(attachedBehaviour));
        }

    }
    public override void HitAnimation()
    {
        if (!hitAnim && attachedBehaviour.golemHealth > 0)
        {
            hitAnim = true;
            attachedBehaviour.StartCoroutine(GolemHitAnimation());
        }
    }
    public IEnumerator GolemHitAnimation()
    {
        attachedBehaviour.anim.runtimeAnimatorController = attachedBehaviour.hitAnim;
        yield return new WaitForSeconds(0.8f);
        attachedBehaviour.anim.runtimeAnimatorController = attachedBehaviour.idleAnim;
        hitAnim = false;
    }
}
                                                          