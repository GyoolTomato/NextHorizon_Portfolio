using UnityEngine;

public class Effect_Heal : EffectBase
{
    /// <summary>
    /// 
    /// </summary>
    public Effect_Heal() : base(EEffect.Heal)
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
