using UnityEngine;

public class Skill_VitalWave : SkillBase
{
    float _damage;
    float _shield;
    float _heal;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="parameters"></param>
    public Skill_VitalWave(Character owner, params float[] parameters)
        : base(owner, ESkillType.VitalWave, parameters)
    {
        _damage = GetParams(0);
        _shield = GetParams(1);
        _heal = GetParams(2);
    }

    /// <summary>
    /// 
    /// </summary>
    public override void OnActive()
    {
        //
        var gameObject = Manager_InGamePool.Instance.SpawnEffect(1140003, pOwner.transform.position);
        var effect = gameObject.GetComponent<EffectBase>();

        var hits = effect.GetHits();
        foreach (var character in hits)
        {
            //
            switch (character.pData.pAllyType)
            {
                case EAllyType.Ally:
                    Manager_Buff.AddBuff(character, pOwner, EBuffType.Shield, pOwner.pComStats.pAtk * _shield);
                    Manager_Buff.AddBuff(character, pOwner, EBuffType.Healing, pOwner.pComStats.pAtk * _heal);

                    break;
                case EAllyType.Enemy:
                    character.pComStats.AddDamage(pSkillType, pOwner, pOwner.pComStats.pAtk * _damage);
                    break;
            }
        }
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
