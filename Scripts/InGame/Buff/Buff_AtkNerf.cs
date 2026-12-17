using UnityEngine;

public class Buff_AtkNerf : BuffBase
{
    //
    int _value;


    /// <summary>
    /// 
    /// </summary>
    /// <param name="parameters"></param>
    public Buff_AtkNerf(Character owner, Character source, params float[] parameters)
        : base(owner, source, EBuffType.AtkNerf, parameters)
    {
        _value = Mathf.FloorToInt(GetParams(0));
        _lifeTime = GetParams(1);

        OnActive();
    }

    /// <summary>
    /// 
    /// </summary>
    public override void OnActive()
    {
        pOwner.pComStats.pAtk_Decrease += _value;
    }

    /// <summary>
    /// 
    /// </summary>
    public override void OnRemove()
    {
        pOwner.pComStats.pAtk_Decrease -= _value;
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
