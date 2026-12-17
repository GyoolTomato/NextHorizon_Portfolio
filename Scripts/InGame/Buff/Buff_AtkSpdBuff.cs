using UnityEngine;

public class Buff_AtkSpdBuff : BuffBase
{
    //
    float _value;


    /// <summary>
    /// 
    /// </summary>
    /// <param name="parameters"></param>
    public Buff_AtkSpdBuff(Character owner, Character source, params float[] parameters)
        : base(owner, source, EBuffType.AtkSpdBuff, parameters)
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
        pOwner.pComStats.pAtkSpd_Increase += _value;
    }

    /// <summary>
    /// 
    /// </summary>
    public override void OnRemove()
    {
        pOwner.pComStats.pAtkSpd_Increase -= _value;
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
