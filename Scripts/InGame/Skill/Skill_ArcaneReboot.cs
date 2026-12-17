using UnityEngine;

public class Skill_ArcaneReboot : SkillBase
{
    //
    float _remainHpRate;
    float _shieldRate;
    float _addDamage;
    Buff_Mana _buffMana;
    int _savedManaCount;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="parameters"></param>
    public Skill_ArcaneReboot(Character owner, params float[] parameters)
        : base(owner, ESkillType.ArcaneReboot, parameters)
    {
        _remainHpRate = GetParams(0);
        _shieldRate = GetParams(1);
        _addDamage = GetParams(2);
        _buffMana = Manager_Buff.GetBuff(pOwner, EBuffType.Mana) as Buff_Mana;
        _buffMana.pOnAddMana += OnAddMana;
        _savedManaCount = _buffMana.pManaCount;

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

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public float RebornHpRate()
    {
        if (_buffMana.pManaCount > 0)
        {
            _buffMana.AddManaCount(-1);
            Manager_Buff.AddBuff(pOwner, pOwner, EBuffType.Shield, pOwner.pComStats.pAtk * _shieldRate, -1);

            return _remainHpRate;
        }

        return 0f;
    }

    /// <summary>
    /// 
    /// </summary>
    void OnAddMana()
    {
        pOwner.pComStats.pAtk_Increase += Mathf.FloorToInt((_buffMana.pManaCount - _savedManaCount) * _addDamage);
        _savedManaCount = _buffMana.pManaCount;
    }
}
