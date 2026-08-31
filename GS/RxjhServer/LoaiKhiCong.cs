using System;

namespace RxjhServer;

public class LoaiKhiCong
{
    private byte[] _skillDataBytes;

    public int SkillId;

    public byte[] SkillDataBytes
    {
        get
        {
            return _skillDataBytes;
        }
        set
         {
            _skillDataBytes = value;
        }
    }

    public int SkillAmount
    {
        get
        {
            return BitConverter.ToInt16(SkillDataBytes, 0);
        }
        set
        {
            Buffer.BlockCopy(BitConverter.GetBytes(value), 0, SkillDataBytes, 0, 2);
        }
    }

    // Chinese compatibility wrappers
    public int 气功ID
    {
        get => SkillId;
        set => SkillId = value;
    }

    public byte[] 气功_byte
    {
        get => SkillDataBytes;
        set => SkillDataBytes = value;
    }

    public int 气功量
    {
        get => SkillAmount;
        set => SkillAmount = value;
    }

    public LoaiKhiCong()
    {
    }

    public LoaiKhiCong(byte[] skillDataBytes)
    {
        SkillDataBytes = skillDataBytes;
    }
}
