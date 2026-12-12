using System;

// Token: 0x02000BA6 RID: 2982
internal class spr\u2582
{
	// Token: 0x06005D38 RID: 23864 RVA: 0x004A4EE4 File Offset: 0x004A3EE4
	public spr\u2582()
	{
	}

	// Token: 0x06005D39 RID: 23865 RVA: 0x004A4EF8 File Offset: 0x004A3EF8
	public spr\u2582(int A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x06005D3A RID: 23866 RVA: 0x004A4F14 File Offset: 0x004A3F14
	public int ᜃ()
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return this.ᜀ;
	}

	// Token: 0x06005D3B RID: 23867 RVA: 0x004A4F58 File Offset: 0x004A3F58
	public double ᜁ()
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return (double)this.ᜃ() / 100.0;
	}

	// Token: 0x06005D3C RID: 23868 RVA: 0x004A4FA4 File Offset: 0x004A3FA4
	public double ᜂ()
	{
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		return (double)spr\u1AD4.ᜈ(this.ᜁ());
	}

	// Token: 0x06005D3D RID: 23869 RVA: 0x004A4FEC File Offset: 0x004A3FEC
	public bool ᜀ(spr\u2582 A_0)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return true;
			case 2:
				if (object.ReferenceEquals(this, A_0))
				{
					num = 0;
					continue;
				}
				goto IL_005C;
			case 3:
				return false;
			}
			if (object.ReferenceEquals(null, A_0))
			{
				num = 3;
			}
			else
			{
				num = 2;
			}
		}
		return false;
		IL_005C:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return true;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			return A_0.ᜀ == this.ᜀ;
		}
	}

	// Token: 0x06005D3E RID: 23870 RVA: 0x004A5088 File Offset: 0x004A4088
	public virtual bool ᜀ(object A_0)
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (object.ReferenceEquals(this, A_0))
				{
					goto IL_00A7;
				}
				num = 3;
				continue;
			case 1:
				goto IL_0039;
			case 2:
				return true;
			case 3:
				if (A_0.GetType() != typeof(spr\u2582))
				{
					num = 5;
					continue;
				}
				goto IL_00B4;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A7;
				default:
					goto IL_007D;
				}
				break;
			}
			if (object.ReferenceEquals(null, A_0))
			{
				num = 1;
				continue;
			}
			num = 0;
			continue;
			IL_00A7:
			num = 2;
		}
		IL_0039:
		if (true)
		{
		}
		return false;
		IL_007D:
		if (false)
		{
		}
		return false;
		IL_00B4:
		return this.ᜀ((spr\u2582)A_0);
	}

	// Token: 0x06005D3F RID: 23871 RVA: 0x004A5158 File Offset: 0x004A4158
	public virtual int ᜀ()
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return this.ᜀ;
	}

	// Token: 0x04004021 RID: 16417
	private readonly int ᜀ;
}
