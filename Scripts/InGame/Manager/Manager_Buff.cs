using System;
using System.Collections.Generic;
using System.Text;
using static Unity.VisualScripting.Member;


public static class Manager_Buff
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    static BuffBase GetBuff(Character owner, Character source, EBuffType type, params float[] parameters)
    {
        BuffBase result = null;

        switch (type)
        {
            case EBuffType.AtkBuff          : result = new Buff_AtkBuff(owner, source, parameters); break;
            case EBuffType.AtkNerf          : result = new Buff_AtkNerf(owner, source, parameters); break;
            case EBuffType.DefBuff          : result = new Buff_DefBuff(owner, source, parameters); break;
            case EBuffType.DefNerf          : result = new Buff_DefNerf(owner, source, parameters); break;
            case EBuffType.CriRateBuff      : result = new Buff_CriRateBuff(owner, source, parameters); break;
            case EBuffType.CriRateNerf      : result = new Buff_CriRateNerf(owner, source, parameters); break;
            case EBuffType.CriDmgBuff       : result = new Buff_CriDmgBuff(owner, source, parameters); break;
            case EBuffType.CriDmgNerf       : result = new Buff_CriDmgNerf(owner, source, parameters); break;
            case EBuffType.Healing          : result = new Buff_Healing(owner, source, parameters); break;
            case EBuffType.Poison           : result = new Buff_Poison(owner, source, parameters); break;
            case EBuffType.Shield           : result = new Buff_Shield(owner, source, parameters); break;
            case EBuffType.DmgBuff          : result = new Buff_DmgBuff(owner, source, parameters); break;
            case EBuffType.DmgNerf          : result = new Buff_DmgNerf(owner, source, parameters); break;
            case EBuffType.AtkSpdBuff       : result = new Buff_AtkSpdBuff(owner, source, parameters); break;
            case EBuffType.AtkSpdNerf       : result = new Buff_AtkSpdNerf(owner, source, parameters); break;
            case EBuffType.SpeedBuff        : result = new Buff_SpeedBuff(owner, source, parameters); break;
            case EBuffType.SpeedNerf        : result = new Buff_SpeedNerf(owner, source, parameters); break;
            case EBuffType.AvoidBuff        : result = new Buff_AvoidBuff(owner, source, parameters); break;
            case EBuffType.AvoidNerf        : result = new Buff_AvoidNerf(owner, source, parameters); break;
            case EBuffType.Mana             : result = new Buff_Mana(owner, source, parameters); break;
            case EBuffType.VitalWave        : result = new Buff_VitalWave(owner, source, parameters); break;
            case EBuffType.RecoveryLink     : result = new Buff_RecoveryLink(owner, source, parameters); break;
            case EBuffType.VitalProtocol    : result = new Buff_VitalProtocol(owner, source, parameters); break;
            case EBuffType.ArcaneConvergence: result = new Buff_ArcaneConvergence(owner, source, parameters); break;
            case EBuffType.LightningStrike  : result = new Buff_LightningStrike(owner, source, parameters); break;
            case EBuffType.ArcaneReboot     : result = new Buff_ArcaneReboot(owner, source, parameters); break;
            case EBuffType.GaleStep         : result = new Buff_GaleStep(owner, source, parameters); break;
            case EBuffType.BlastArrow       : result = new Buff_BlastArrow(owner, source, parameters); break;
            case EBuffType.HuntersRhythm    : result = new Buff_HuntersRhythm(owner, source, parameters); break;
        }

        return result;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="character"></param>
    /// <param name="type"></param>
    /// <param name="parameters"></param>
    public static void AddBuff(Character owner, Character source, EBuffType type, params float[] parameters)
    {
        //
        if (owner == null)
            return;

        //
        if (owner.pDicBuffs.ContainsKey(type) == false)
            owner.pDicBuffs.Add(type, new List<BuffBase>());

        var buff = GetBuff(owner, source, type, parameters);
        owner.pDicBuffs[type].Add(buff);
        buff.OnActive();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="character"></param>
    /// <param name="type"></param>
    public static void RemoveBuff(Character character, params EBuffType[] type)
    {
        //
        if (character == null)
            return;

        //
        foreach (var item in type)
        {
            if (character.pDicBuffs.ContainsKey(item) && character.pDicBuffs.Count > 0)
            {
                character.pDicBuffs[item][0].OnRemove();
                character.pDicBuffs[item].RemoveAt(0);
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="buffBase"></param>
    public static void RemoveBuff(BuffBase buffBase)
    {
        if (buffBase.pOwner == null)
            return;

        if (buffBase.pOwner.pDicBuffs.ContainsKey(buffBase.pBuffType))
        {
            foreach (var item in buffBase.pOwner.pDicBuffs[buffBase.pBuffType])
            {
                if (ReferenceEquals(item, buffBase))
                {
                    item.OnRemove();
                    buffBase.pOwner.pDicBuffs[buffBase.pBuffType].Remove(item);
                    return;
                }
            } 
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    public static BuffBase GetBuff(Character owner, EBuffType type)
    {
        if (owner == null)
        {
            return null;
        }

        if (owner.pDicBuffs.ContainsKey(type) && owner.pDicBuffs[type].Count > 0)
        {
            return owner.pDicBuffs[type][0];
        }
        else
        {
            return null;
        }
    }
}