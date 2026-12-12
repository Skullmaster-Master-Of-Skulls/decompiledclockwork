using System;

// Token: 0x020007DF RID: 2015
internal class spr\u21E6 : sprᾄ
{
	// Token: 0x06003DEF RID: 15855 RVA: 0x00325F00 File Offset: 0x00324F00
	public spr\u21E6(ushort A_0, ushort A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x06003DF0 RID: 15856 RVA: 0x00325F18 File Offset: 0x00324F18
	internal override void ᜀ(spr\u2545 A_0)
	{
		for (;;)
		{
			A_0.ᜄ();
			A_0.ᜄ();
			this.ᜀ = new byte[256];
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0040;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0040;
					default:
						if (false)
						{
						}
						goto IL_004A;
					}
					break;
				case 2:
					if (num >= this.ᜀ.Length)
					{
						num2 = 3;
						continue;
					}
					this.ᜀ[num] = A_0.ᜇ();
					num++;
					num2 = 1;
					continue;
				case 3:
					goto IL_0065;
				}
				break;
				IL_004A:
				num2 = 2;
				continue;
				IL_0040:
				if (true)
				{
				}
				goto IL_004A;
			}
		}
		IL_0065:
		base.ᜀ(A_0);
	}

	// Token: 0x06003DF1 RID: 15857 RVA: 0x00325FD8 File Offset: 0x00324FD8
	public override int ᜀ(char A_0)
	{
		int num = 1;
		for (;;)
		{
			if (true)
			{
			}
			switch (num)
			{
			case 0:
				num = 3;
				continue;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006D;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 2:
				goto IL_007D;
			case 3:
				goto IL_006D;
			}
			if (A_0 >= '\0')
			{
				num = 0;
				continue;
			}
			return 0;
			IL_006D:
			if (A_0 > 'ÿ')
			{
				return 0;
			}
			num = 2;
		}
		IL_007D:
		return (int)this.ᜀ[(int)A_0];
	}

	// Token: 0x04002C49 RID: 11337
	private new byte[] ᜀ;
}
