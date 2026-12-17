using UnityEngine;

public class Effect_Thunder : EffectBase
{
    /// <summary>
    /// 
    /// </summary>
    public Effect_Thunder() : base(EEffect.Thunder)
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
