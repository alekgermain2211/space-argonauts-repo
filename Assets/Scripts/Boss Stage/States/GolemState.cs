using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class GolemState
{
    protected GolemBehaviour attachedBehaviour;


    protected Transform transform;

    public GolemState(GolemBehaviour _attachedBehaviour)
    {
        attachedBehaviour = _attachedBehaviour;
        transform = _attachedBehaviour.transform;
    }
    public abstract void Execute();
    public abstract void OnDeath();
    public abstract void OnTriggerEnter(Collider colision);
    public virtual void HitAnimation() { }
}
