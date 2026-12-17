using UnityEngine;

public class Effect_Shield : EffectBase
{
    /// <summary>
    /// 
    /// </summary>
    public Effect_Shield() : base(EEffect.Shield)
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
