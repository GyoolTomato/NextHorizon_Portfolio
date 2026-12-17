using UnityEngine;

public class Skill_LightningStrike : SkillBase
{
    //
    float _damage;
    float _coolTime;
    float _MinusbyCount;
    float _coolTimer;
    Buff_Mana _buffMana;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="parameters"></param>
    public Skill_LightningStrike(Character owner, params float[] parameters)
        : base(owner, ESkillType.LightningStrike, parameters)
    {
        _coolTime = GetParams(0);
        _damage = GetParams(1);
        _MinusbyCount = GetParams(2);
        _coolTimer = 0f;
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
        if (_buffMana == null)
        {
            return;
        }

        if (_buffMana.pManaCount > 0)
        {
            if (_coolTimer <= 0f)
            {
                _coolTimer = _coolTime - _MinusbyCount * _buffMana.pManaCount;
                var targets = Manager_SelectTarget.Instance.GetEnemiesNearest(pOwner, 1);
            }            
        }
    }
}
