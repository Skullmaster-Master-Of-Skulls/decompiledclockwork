using System;

// Token: 0x02000B26 RID: 2854
internal class sprᝰ : sprᾄ
{
	// Token: 0x0600597B RID: 22907 RVA: 0x00481638 File Offset: 0x00480638
	public sprᝰ(ushort A_0, ushort A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x0600597C RID: 22908 RVA: 0x00481650 File Offset: 0x00480650
	internal override void ᜀ(spr\u2545 A_0)
	{
		for (;;)
		{
			A_0.ᜑ();
			A_0.ᜑ();
			this.ᜁ = A_0.ᜑ();
			this.ᜂ = A_0.ᜑ();
			this.ᜀ = new ushort[this.ᜂ];
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					goto IL_0064;
				case 1:
					goto IL_00A8;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if ((long)num < (long)((ulong)this.ᜂ))
						{
							this.ᜀ[num] = A_0.ᜄ();
							num++;
							num2 = 3;
							continue;
						}
						break;
					}
					num2 = 1;
					continue;
				case 3:
					goto IL_0064;
				}
				break;
				IL_0064:
				num2 = 2;
			}
		}
		IL_00A8:
		base.ᜀ(A_0);
	}

	// Token: 0x0600597D RID: 22909 RVA: 0x00481730 File Offset: 0x00480730
	public override int ᜀ(char A_0)
	{
		int num = 3;
		for (;;)
		{
			if (true)
			{
			}
			switch (num)
			{
			case 0:
				goto IL_0083;
			case 1:
				if ((uint)A_0 >= this.ᜁ + this.ᜂ)
				{
					num = 0;
					continue;
				}
				goto IL_0085;
			case 2:
				num = 1;
				continue;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return 0;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			}
			if ((uint)A_0 < this.ᜁ)
			{
				break;
			}
			num = 2;
		}
		return 0;
		IL_0083:
		return 0;
		IL_0085:
		return (int)this.ᜀ[(int)((UIntPtr)((uint)A_0 - this.ᜁ))];
	}

	// Token: 0x04003EDF RID: 16095
	private new ushort[] ᜀ;

	// Token: 0x04003EE0 RID: 16096
	private uint ᜁ;

	// Token: 0x04003EE1 RID: 16097
	private uint ᜂ;
}
