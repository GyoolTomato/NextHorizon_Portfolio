using UnityEngine;

public class Effect_Reinforce : EffectBase
{
    /// <summary>
    /// 
    /// </summary>
    public Effect_Reinforce() : base(EEffect.Reinforce)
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
