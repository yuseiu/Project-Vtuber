using UnityEngine;

public abstract class SkillBehavior : MonoBehaviour
{
    protected GameObject caster;
    protected SkillRuntimeData runtime;
    protected Vector2 aim;

    public void Setup(SkillRuntimeData runtime, GameObject caster, Vector2 aim)
    {
        this.runtime = runtime;
        this.caster = caster;
        this.aim = aim;

        Cast();
    }

    protected abstract void Cast();
}
