using UnityEngine;

public class Effect_ExplosionSmog : EffectBase
{
    /// <summary>
    /// 
    /// </summary>
    public Effect_ExplosionSmog() : base(EEffect.ExplosionSmog)
    {

    }

    /// <summary>
    /// 
    /// </summary>
    public override void OnFinish()
    {
        //
        Manager_InGamePool.Instance.RemoveEffect(_key, gameObject);
    }
}
