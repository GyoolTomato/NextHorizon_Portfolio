using UnityEngine;

public class Skill_GaleStep : SkillBase
{
    float _speedBuff;
    float _speedBuffLifeTime;
    float _atkSpdBuff;
    float _atkSpdBuffLifeTime;
    float _avoidBuff;
    float _avoidBuffLifeTime;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="parameters"></param>
    public Skill_GaleStep(Character owner, params float[] parameters)
        : base(owner, ESkillType.GaleStep, parameters)
    {
        _speedBuff          = GetParams(0);
        _speedBuffLifeTime  = GetParams(1);
        _atkSpdBuff         = GetParams(2);
        _atkSpdBuffLifeTime = GetParams(3);
        _avoidBuff          = GetParams(4);
        _avoidBuffLifeTime  = GetParams(5);        
    }

    /// <summary>
    /// 
    /// </summary>
    public override void OnActive()
    {
        Manager_Buff.AddBuff(pOwner, pOwner, EBuffType.SpeedBuff, _speedBuff, _speedBuffLifeTime);
        Manager_Buff.AddBuff(pOwner, pOwner, EBuffType.AtkSpdBuff, _atkSpdBuff, _atkSpdBuffLifeTime);
        Manager_Buff.AddBuff(pOwner, pOwner, EBuffType.AvoidBuff, _avoidBuff, _avoidBuffLifeTime);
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

    }
}
