using UnityEngine;

public class Buff_DmgBuff : BuffBase
{
    //
    int _value;


    /// <summary>
    /// 
    /// </summary>
    /// <param name="parameters"></param>
    public Buff_DmgBuff(Character owner, Character source, params float[] parameters)
        : base(owner, source, EBuffType.DmgBuff, parameters)
    {
        _value = Mathf.FloorToInt(GetParams(0));
        _lifeTime = GetParams(1);
    }

    /// <summary>
    /// 
    /// </summary>
    public override void OnActive()
    {
        
    }

    /// <summary>
    /// 
    /// </summary>
    public override void OnRemove()
    {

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
