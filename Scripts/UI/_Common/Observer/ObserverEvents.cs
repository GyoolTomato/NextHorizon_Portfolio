namespace Observer
{
    // 클라이언트 전용 옵저버 이벤트
    public readonly struct Healed : IObserverEvent
    {
        public int SkillKey { get; }
        public Character Owner { get; }
        public Character Target { get; }
        public int Value { get; }

        public Healed(int skillKey, Character owner, Character target, int value)
        {
            SkillKey = skillKey;
            Owner = owner;
            Target = target;
            Value = value;
        }
    }

    public readonly struct DamageTaken : IObserverEvent
    {
        public int SkillKey { get; }
        public Character Owner { get; }
        public Character Target { get; }
        public int Value { get; }

        public DamageTaken(int skillKey, Character owner, Character target, int value)
        {
            SkillKey = skillKey;
            Owner = owner;
            Target = target;
            Value = value;
        }
    }

    public readonly struct ShieldGained : IObserverEvent
    {
        public int SkillKey { get; }
        public Character Owner { get; }
        public Character Target { get; }
        public int Value { get; }

        public ShieldGained(int skillKey, Character owner, Character target, int value)
        {
            SkillKey = skillKey;
            Owner = owner;
            Target = target;
            Value = value;
        }
    }
}
