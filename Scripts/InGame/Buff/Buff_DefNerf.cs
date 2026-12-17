using UnityEngine;

public class Buff_DefNerf : BuffBase
{
    //
    int _value;


    /// <summary>
    /// 
    /// </summary>
    /// <param name="parameters"></param>
    public Buff_DefNerf(Character owner, Character source, params float[] parameters)
        : base(owner, source, EBuffType.DefNerf, parameters)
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
        pOwner.pComStats.pDef_Decrease += _value;
    }

    /// <summary>
    /// 
    /// </summary>
    public override void OnRemove()
    {
        pOwner.pComStats.pDef_Decrease -= _value;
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
