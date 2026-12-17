using UnityEngine;

public class Effect_LaserWithCircle : EffectBase
{
    /// <summary>
    /// 
    /// </summary>
    public Effect_LaserWithCircle() : base(EEffect.LaserWithCircle)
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
