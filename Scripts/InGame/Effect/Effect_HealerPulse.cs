using UnityEngine;

public class Effect_HealerPulse : EffectBase
{
    /// <summary>
    /// 
    /// </summary>
    public Effect_HealerPulse() : base(EEffect.HealerPulse)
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
