namespace Observer
{
    // 클라이언트 전용 옵저버 이벤트
    public readonly struct Healed : IObserverEvent
    {
        public ESkillType SkillType { get; }
        public EBuffType BuffType { get; }
        public Character Owner { get; }
        public Character Target { get; }
        public int Value { get; }

        public Healed(ESkillType skillType, EBuffType buffType, Character owner, Character target, int value)
        {
            SkillType = skillType;
            BuffType = buffType;
            Owner = owner;
            Target = target;
            Value = value;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public readonly struct NormalAttack : IObserverEvent
    {
        public Character Owner { get; }
        public Character Target { get; }
        public int Value { get; }

        public NormalAttack(Character owner, Character target, int value)
        {
            Owner = owner;
            Target = target;
            Value = value;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public readonly struct DamageTaken : IObserverEvent
    {
        public ESkillType SkillType { get; }
        public EBuffType BuffType { get; }
        public Character Owner { get; }
        public Character Target { get; }
        public int Value { get; }

        public DamageTaken(ESkillType skillType, EBuffType buffType, Character owner, Character target, int value)
        {
            SkillType = skillType;
            BuffType = buffType;
            Owner = owner;
            Target = target;
            Value = value;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public readonly struct ShieldGained : IObserverEvent
    {
        public ESkillType SkillType { get; }
        public EBuffType BuffType { get; }
        public Character Owner { get; }
        public Character Target { get; }
        public int Value { get; }

        public ShieldGained(ESkillType skillType, EBuffType buffType, Character owner, Character target, int value)
        {
            SkillType = skillType;
            BuffType = buffType;
            Owner = owner;
            Target = target;
            Value = value;
        }
    }
}
