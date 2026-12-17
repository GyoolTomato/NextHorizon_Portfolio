using UnityEngine;

public class Buff_DefBuff : BuffBase
{
    //
    int _value;


    /// <summary>
    /// 
    /// </summary>
    /// <param name="parameters"></param>
    public Buff_DefBuff(Character owner, Character source, params float[] parameters)
        : base(owner, source, EBuffType.DefBuff, parameters)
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
        pOwner.pComStats.pDef_Increase += _value;
    }

    /// <summary>
    /// 
    /// </summary>
    public override void OnRemove()
    {
        pOwner.pComStats.pDef_Increase -= _value;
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
