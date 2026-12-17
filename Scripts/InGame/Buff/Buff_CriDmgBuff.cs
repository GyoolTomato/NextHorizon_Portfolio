using UnityEngine;

public class Buff_CriDmgBuff : BuffBase
{
    //
    float _value;


    /// <summary>
    /// 
    /// </summary>
    /// <param name="parameters"></param>
    public Buff_CriDmgBuff(Character owner, Character source, params float[] parameters)
        : base(owner, source, EBuffType.CriDmgBuff, parameters)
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
        pOwner.pComStats.pCriDmg_Increase += _value;
    }

    /// <summary>
    /// 
    /// </summary>
    public override void OnRemove()
    {
        pOwner.pComStats.pCriDmg_Increase -= _value;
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
