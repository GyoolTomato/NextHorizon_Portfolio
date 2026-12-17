using UnityEngine;

public class Buff_CriDmgNerf : BuffBase
{
    //
    float _value;


    /// <summary>
    /// 
    /// </summary>
    /// <param name="parameters"></param>
    public Buff_CriDmgNerf(Character owner, Character source, params float[] parameters)
        : base(owner, source, EBuffType.CriDmgNerf, parameters)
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
        pOwner.pComStats.pCriDmg_Decrease += _value;
    }

    /// <summary>
    /// 
    /// </summary>
    public override void OnRemove()
    {
        pOwner.pComStats.pCriDmg_Decrease -= _value;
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
