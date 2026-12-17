using UnityEngine;

public class Buff_CriRateBuff : BuffBase
{
    //
    int _value;


    /// <summary>
    /// 
    /// </summary>
    /// <param name="parameters"></param>
    public Buff_CriRateBuff(Character owner, Character source, params float[] parameters)
        : base(owner, source, EBuffType.CriRateBuff, parameters)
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
        pOwner.pComStats.pCriRate_Increase += _value;
    }

    /// <summary>
    /// 
    /// </summary>
    public override void OnRemove()
    {
        pOwner.pComStats.pCriRate_Increase -= _value;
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
