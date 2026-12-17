using UnityEngine;

public class Effect_Hit : EffectBase
{
    /// <summary>
    /// 
    /// </summary>
    public Effect_Hit() : base(EEffect.Hit)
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
