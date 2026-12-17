using UnityEngine;

public class Effect_Explosion : EffectBase
{
    /// <summary>
    /// 
    /// </summary>
    public Effect_Explosion() : base(EEffect.Explosion)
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
