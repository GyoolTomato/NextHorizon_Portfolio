using Observer;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class Manager_Damage : Singleton<Manager_Damage>
{
    //
    Queue<DamageRequest> _damages = new Queue<DamageRequest>();

    struct DamageRequest
    {
        //
        public int _skillKey;
        public Character _owner;
        public Character _target;
        public int _damage;


        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        /// <param name="damage"></param>
        public DamageRequest(int skillKey, Character owner, Character target, int damage)
        {
            _skillKey = skillKey;
            _owner = owner;
            _target = target;
            _damage = damage;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public void Init()
    {
        _damages.Clear();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="owner"></param>
    /// <param name="target"></param>
    /// <param name="damage"></param>
    public void AddDamage(int skillKey, Character owner, Character target, float damagePercent)
    {
        //
        AddDamage(skillKey, owner, owner.pComStats.pAtk, owner.pComStats.pCriRate, owner.pComStats.pCriDmg, owner.pComStats.pFocus, target, damagePercent);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="atk"></param>
    /// <param name="criRate"></param>
    /// <param name="criDmg"></param>
    /// <param name="target"></param>
    /// <param name="damagePercent"></param>
    public void AddDamage(int skillKey, int atk, int criRate, float criDmg, int focus, Character target, float damagePercent)
    {
        //
        AddDamage(skillKey, null, atk, criRate, criDmg, focus, target, damagePercent);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="atk"></param>
    /// <param name="criRate"></param>
    /// <param name="criDmg"></param>
    /// <param name="target"></param>
    /// <param name="damagePercent"></param>
    void AddDamage(int skillKey, Character owner, int atk, int criRate, float criDmg, int focus, Character target, float damagePercent)
    {
        //
        var avoidValue = target.pComStats.pAvoid - focus;
        if (Manager_Calculate.Instance.IsPrize(avoidValue < 0 ? 0 : avoidValue))
        {
            return;
        }

        //
        var damage = (atk - target.pComStats.pDef) * damagePercent;

        //
        if (Manager_Calculate.Instance.IsPrize(criRate))
        {
            damage *= criDmg;
        }

        //
        _damages.Enqueue(new DamageRequest(skillKey, owner, target, Mathf.FloorToInt(damage)));
    }

    /// <summary>
    /// 
    /// </summary>
    public void Update()
    {
        if (_damages.Count > 0)
        {
            while (_damages.Count > 0)
            {
                //
                var data = _damages.Dequeue();

                //
                if (data._target == null)
                    continue;

                //
                if (data._target.pComStats.IsDead() == false)
                {
                    ObserverTracker<DamageTaken>.Instance.Broadcast(new DamageTaken(data._skillKey, data._owner, data._target, data._damage));

                    data._target.Damage(data._damage);
                }
            }
        }
    }
}
