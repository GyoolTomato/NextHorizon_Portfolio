using System;
using System.Collections.Generic;
using System.Text;


public static class Manager_Skill
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    static SkillBase GetSkill(Character owner, ESkillType type, params float[] parameters)
    {
        SkillBase result = null;

        switch (type)
        {
            case ESkillType.VitalWave        : result = new Skill_VitalWave(owner, parameters); break;
            case ESkillType.RecoveryLink     : result = new Skill_RecoveryLink(owner, parameters); break;
            case ESkillType.VitalProtocol    : result = new Skill_VitalProtocol(owner, parameters); break;
            case ESkillType.ArcaneConvergence: result = new Skill_ArcaneConvergence(owner, parameters); break;
            case ESkillType.LightningStrike  : result = new Skill_LightningStrike(owner, parameters); break;
            case ESkillType.ArcaneReboot     : result = new Skill_ArcaneReboot(owner, parameters); break;
            case ESkillType.GaleStep         : result = new Skill_GaleStep(owner, parameters); break;
            case ESkillType.BlastArrow       : result = new Skill_BlastArrow(owner, parameters); break;
            case ESkillType.HuntersRhythm    : result = new Skill_HuntersRhythm(owner, parameters); break;
        }

        return result;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="character"></param>
    /// <param name="key"></param>
    /// <param name="parameters"></param>
    public static void AddSkill(Character character, int key, params float[] parameters)
    {
        var tableInfo = _103_CharacterSkills.GetItem(key);
        if (tableInfo != null)
        {
            AddSkill(character, tableInfo.type, parameters);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="character"></param>
    /// <param name="type"></param>
    /// <param name="parameters"></param>
    public static void AddSkill(Character character, ESkillType type, params float[] parameters)
    {
        //
        if (character == null)
            return;

        //
        if (character.pDicSkills.ContainsKey(type) == false)
        {
            var skill = GetSkill(character, type, parameters);
            character.pDicSkills.Add(type, skill);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="character"></param>
    /// <param name="type"></param>
    public static void RemoveSkill(Character character, params ESkillType[] type)
    {
        //
        if (character == null)
            return;

        //
        foreach (var item in type)
        {
            if (character.pDicSkills.ContainsKey(item))
            {
                character.pDicSkills[item].OnRemove();
                character.pDicSkills.Remove(item);
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="buffBase"></param>
    public static void RemoveSkill(SkillBase skillBase)
    {
        if (skillBase.pOwner == null)
            return;

        if (skillBase.pOwner.pDicSkills.ContainsKey(skillBase.pSkillType))
        {
            skillBase.pOwner.pDicSkills[skillBase.pSkillType].OnRemove();
            skillBase.pOwner.pDicSkills.Remove(skillBase.pSkillType);
            return;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="owner"></param>
    /// <param name="type"></param>
    /// <returns></returns>
    public static SkillBase GetSkill(Character owner, ESkillType type)
    {
        if (owner == null)
        {
            return null;
        }

        if (owner.pDicSkills.ContainsKey(type))
        {
            return owner.pDicSkills[type];
        }
        else
        {
            return null;
        }
    }
}
