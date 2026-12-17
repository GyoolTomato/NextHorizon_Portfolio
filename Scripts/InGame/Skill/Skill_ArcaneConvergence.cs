using UnityEngine;

public class Skill_ArcaneConvergence : SkillBase
{
    //
    float _damage;
    float _addDamage;
    float _chargeTime;
    bool _isWaiting;
    float _chargeTimer;
    Buff_Mana _buffMana;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="parameters"></param>
    public Skill_ArcaneConvergence(Character owner, params float[] parameters)
        : base(owner, ESkillType.ArcaneConvergence, parameters)
    {
        _damage = GetParams(0);
        _addDamage = GetParams(1);
        _chargeTime = GetParams(2);
        _isWaiting = false;
        _chargeTimer = _chargeTime;
        _buffMana = Manager_Buff.GetBuff(pOwner, EBuffType.Mana) as Buff_Mana;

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

    }
}
