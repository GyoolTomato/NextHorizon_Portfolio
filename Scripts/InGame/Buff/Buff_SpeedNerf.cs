using UnityEngine;

public class Buff_SpeedNerf : BuffBase
{
    //
    float _value;


    /// <summary>
    /// 
    /// </summary>
    /// <param name="parameters"></param>
    public Buff_SpeedNerf(Character owner, Character source, params float[] parameters)
        : base(owner, source, EBuffType.SpeedNerf, parameters)
    {
        _value = GetParams(0);
        _lifeTime = GetParams(1);

        OnActive();
    }

    /// <summary>
    /// 
    /// </summary>
    public override void OnActive()
    {
        pOwner.pComStats.pSpeed_Decrease += _value;
    }

    /// <summary>
    /// 
    /// </summary>
    public override void OnRemove()
    {
        pOwner.pComStats.pSpeed_Decrease -= _value;
    }

    /// <summary>
    /// 
    /// </summary>
    public override void Update()
    {
        //
        base.Update();
    }
}
