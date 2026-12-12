using System;

// Token: 0x020007DD RID: 2013
internal class sprᬲ : sprᾄ
{
	// Token: 0x06003DEB RID: 15851 RVA: 0x00325C64 File Offset: 0x00324C64
	public sprᬲ(ushort A_0, ushort A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x06003DEC RID: 15852 RVA: 0x00325C7C File Offset: 0x00324C7C
	internal override void ᜀ(spr\u2545 A_0)
	{
		int num;
		uint num2;
		int num3;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_007C:
			if ((long)num >= (long)((ulong)num2))
			{
				num3 = 0;
			}
			else
			{
				this.ᜀ[num] = new sprᬲ.ᜀ();
				this.ᜀ[num].ᜀ = A_0.ᜑ();
				this.ᜀ[num].ᜁ = A_0.ᜑ();
				this.ᜀ[num].ᜂ = A_0.ᜑ();
				num++;
				num3 = 1;
			}
			break;
		default:
			if (false)
			{
			}
			goto IL_0034;
		}
		for (;;)
		{
			IL_001E:
			switch (num3)
			{
			case 0:
				goto IL_008A;
			case 1:
				goto IL_0074;
			case 2:
				goto IL_0074;
			case 3:
				goto IL_007C;
			}
			goto IL_0034;
			IL_0074:
			num3 = 3;
		}
		IL_008A:
		base.ᜀ(A_0);
		return;
		IL_0034:
		if (true)
		{
		}
		A_0.ᜑ();
		A_0.ᜑ();
		num2 = A_0.ᜑ();
		this.ᜀ = new sprᬲ.ᜀ[num2];
		num = 0;
		num3 = 2;
		goto IL_001E;
	}

	// Token: 0x06003DED RID: 15853 RVA: 0x00325D74 File Offset: 0x00324D74
	public override int ᜀ(char A_0)
	{
		int num;
		for (;;)
		{
			num = 0;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if ((uint)A_0 >= this.ᜀ[num].ᜀ)
					{
						num2 = 6;
						continue;
					}
					return 0;
				case 1:
					goto IL_00E3;
				case 2:
					goto IL_00E1;
				case 3:
					num2 = 0;
					continue;
				case 4:
					goto IL_00E3;
				case 5:
					num2 = 7;
					continue;
				case 6:
					goto IL_013B;
				case 7:
					if ((uint)A_0 <= this.ᜀ[num].ᜁ)
					{
						num2 = 2;
						continue;
					}
					goto IL_006F;
				case 8:
					if (num >= this.ᜀ.Length)
					{
						num2 = 11;
						continue;
					}
					num2 = 10;
					continue;
				case 9:
					if ((uint)A_0 >= this.ᜀ[num].ᜁ)
					{
						goto IL_013B;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E3;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				case 10:
					if ((uint)A_0 >= this.ᜀ[num].ᜀ)
					{
						num2 = 5;
						continue;
					}
					goto IL_006F;
				case 11:
					return 0;
				}
				break;
				IL_006F:
				if (true)
				{
				}
				num2 = 9;
				continue;
				IL_00E3:
				num2 = 8;
				continue;
				IL_013B:
				num++;
				num2 = 4;
			}
		}
		IL_00E1:
		return (int)(this.ᜀ[num].ᜂ + (uint)A_0 - this.ᜀ[num].ᜀ);
	}

	// Token: 0x04002C45 RID: 11333
	private new sprᬲ.ᜀ[] ᜀ;

	// Token: 0x020007DE RID: 2014
	private new class ᜀ
	{
		// Token: 0x04002C46 RID: 11334
		public uint ᜀ;

		// Token: 0x04002C47 RID: 11335
		public uint ᜁ;

		// Token: 0x04002C48 RID: 11336
		public uint ᜂ;
	}
}
