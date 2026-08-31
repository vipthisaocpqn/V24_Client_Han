namespace RxjhServer;

public class 群攻击类
{
    public int RemainingHp;

    private int _characterId;

    private int _skillId;

    private int _attackPower;

    private int _attackType;

    private int _totalHp;

    public int CharacterId
    {
        get
        {
            return _characterId;
        }
        set
        {
            _characterId = value;
        }
    }

    public int SkillId
    {
        get
        {
            return _skillId;
        }
        set
        {
            _skillId = value;
        }
    }

    public int AttackPower
    {
        get
        {
            return _attackPower;
        }
        set
        {
            _attackPower = value;
        }
    }

    public int AttackType
    {
        get
        {
            return _attackType;
        }
        set
        {
            _attackType = value;
        }
    }

    public int TotalHp
    {
        get
        {
            return _totalHp;
        }
        set
        {
            _totalHp = value;
        }
    }

    // Chinese compatibility wrappers
    public int 剩余血量
    {
        get => RemainingHp;
        set => RemainingHp = value;
    }

    public int 人物ID
    {
        get => CharacterId;
        set => CharacterId = value;
    }

    public int 武功ID
    {
        get => SkillId;
        set => SkillId = value;
    }

    public int 攻击力
    {
        get => AttackPower;
        set => AttackPower = value;
    }

    public int 攻击类型
    {
        get => AttackType;
        set => AttackType = value;
    }

    public int 总血量
    {
        get => TotalHp;
        set => TotalHp = value;
    }

    public 群攻击类(int characterId, int skillId, int attackPower, int attackType)
    {
        CharacterId = characterId;
        SkillId = skillId;
        AttackPower = attackPower;
        AttackType = attackType;
    }
}

// Alias for backward compatibility
public class GroupAttackEntry : 群攻击类
{
    public GroupAttackEntry(int characterId, int skillId, int attackPower, int attackType)
        : base(characterId, skillId, attackPower, attackType)
    {
    }
}