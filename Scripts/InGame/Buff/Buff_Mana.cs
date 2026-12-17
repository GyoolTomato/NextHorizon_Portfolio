using System;
using UnityEngine;

public class Buff_Mana : BuffBase
{
    //
    public Action pOnAddMana { set; get; }


    //
    public int pManaCount { private set; get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="parameters"></param>
    public Buff_Mana(Character owner, Character source, params float[] parameters)
        : base(owner, source, EBuffType.Mana, parameters)
    {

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
    /// <param name="count"></param>
    public void AddManaCount(int count)
    {
        pManaCount += count;

        if (pManaCount < 0)
            pManaCount = 0;

        pOnAddMana?.Invoke();
    }
}
