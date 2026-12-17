using System;
using UnityEngine;

public class Skill_VitalProtocol : SkillBase
{
    float _damageBuffRate;
    float _activeSkillTriggerHp;
    float _coolTime;
    int _realDamageBuff;
    int _savedHp;
    float _timer;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="parameters"></param>
    public Skill_VitalProtocol(Character owner, params float[] parameters)
        : base(owner, ESkillType.VitalProtocol, parameters)
    {
        _damageBuffRate = GetParams(0);
        _activeSkillTriggerHp = GetParams(1);
        _coolTime = GetParams(2);
        _realDamageBuff = 0;
        _savedHp = 0;
        _timer = 0f;

        OnActive();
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
        if (pOwner.pComStats.pHp != _savedHp)
        {
            _savedHp = pOwner.pComStats.pHp;

            pOwner.pComStats.pAtk_Increase -= _realDamageBuff;
            _realDamageBuff = Mathf.FloorToInt(_damageBuffRate * (pOwner.pComStats.pHp / Convert.ToSingle(pOwner.pComStats.pHpMax)));
            pOwner.pComStats.pAtk_Increase += _realDamageBuff;
        }

        //
        if (pOwner.pComStats.pHp <= _activeSkillTriggerHp && _timer <= 0f)
        {
            _timer = _coolTime;
        }
        else
        {
            _timer -= Manager_Game.pGameDeltaTime;
        }
    }
}
