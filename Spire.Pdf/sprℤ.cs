using System;

// Token: 0x02000AB0 RID: 2736
internal class sprℤ : sprᾄ
{
	// Token: 0x060055DB RID: 21979 RVA: 0x0045186C File Offset: 0x0045086C
	public sprℤ()
		: base(3, 1)
	{
	}

	// Token: 0x060055DC RID: 21980 RVA: 0x00451884 File Offset: 0x00450884
	public sprℤ(ushort A_0, ushort A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x060055DD RID: 21981 RVA: 0x0045189C File Offset: 0x0045089C
	internal override void ᜀ(spr\u2545 A_0)
	{
		for (;;)
		{
			A_0.ᜑ();
			A_0.ᜑ();
			this.ᜀ = new byte[8192];
			int num = 0;
			int num2 = 4;
			for (;;)
			{
				uint num3;
				int num4;
				switch (num2)
				{
				case 0:
					goto IL_013B;
				case 1:
					num3 = A_0.ᜑ();
					this.ᜁ = new sprℤ.ᜀ[num3];
					num4 = 0;
					num2 = 2;
					continue;
				case 2:
					goto IL_011C;
				case 3:
					goto IL_0127;
				case 4:
					goto IL_013D;
				case 5:
					goto IL_013D;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0127;
					default:
						if (false)
						{
						}
						goto IL_011C;
					}
					break;
				case 7:
					if (num >= this.ᜀ.Length)
					{
						num2 = 1;
						continue;
					}
					this.ᜀ[num] = A_0.ᜇ();
					num++;
					num2 = 5;
					continue;
				}
				break;
				IL_0127:
				if ((long)num4 >= (long)((ulong)num3))
				{
					num2 = 0;
					continue;
				}
				this.ᜁ[num4] = new sprℤ.ᜀ();
				this.ᜁ[num4].ᜀ = A_0.ᜑ();
				this.ᜁ[num4].ᜁ = A_0.ᜑ();
				this.ᜁ[num4].ᜂ = A_0.ᜑ();
				num4++;
				if (true)
				{
				}
				num2 = 6;
				continue;
				IL_011C:
				num2 = 3;
				continue;
				IL_013D:
				num2 = 7;
			}
		}
		IL_013B:
		base.ᜀ(A_0);
	}

	// Token: 0x060055DE RID: 21982 RVA: 0x00451A14 File Offset: 0x00450A14
	public override int ᜀ(char A_0)
	{
		int num;
		for (;;)
		{
			num = 0;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00F0;
				case 1:
					if ((uint)A_0 >= this.ᜁ[num].ᜀ)
					{
						num2 = 11;
						continue;
					}
					return 0;
				case 2:
					if ((uint)A_0 < this.ᜁ[num].ᜁ)
					{
						num2 = 10;
						continue;
					}
					goto IL_0141;
				case 3:
					if (num >= this.ᜁ.Length)
					{
						num2 = 5;
						continue;
					}
					num2 = 7;
					continue;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_013C;
					default:
						goto IL_00E8;
					}
					break;
				case 5:
					return 0;
				case 6:
					goto IL_013C;
				case 7:
					if ((uint)A_0 >= this.ᜁ[num].ᜀ)
					{
						num2 = 6;
						continue;
					}
					goto IL_0079;
				case 8:
					if ((uint)A_0 <= this.ᜁ[num].ᜁ)
					{
						num2 = 4;
						continue;
					}
					goto IL_0079;
				case 9:
					goto IL_00F0;
				case 10:
					num2 = 1;
					continue;
				case 11:
					goto IL_0141;
				}
				break;
				IL_0079:
				if (true)
				{
				}
				num2 = 2;
				continue;
				IL_00F0:
				num2 = 3;
				continue;
				IL_013C:
				num2 = 8;
				continue;
				IL_0141:
				num++;
				num2 = 9;
			}
		}
		IL_00E8:
		if (false)
		{
		}
		return (int)(this.ᜁ[num].ᜂ + (uint)A_0 - this.ᜁ[num].ᜀ);
	}

	// Token: 0x04003D46 RID: 15686
	private new byte[] ᜀ;

	// Token: 0x04003D47 RID: 15687
	private sprℤ.ᜀ[] ᜁ;

	// Token: 0x02000AB1 RID: 2737
	private new class ᜀ
	{
		// Token: 0x04003D48 RID: 15688
		public uint ᜀ;

		// Token: 0x04003D49 RID: 15689
		public uint ᜁ;

		// Token: 0x04003D4A RID: 15690
		public uint ᜂ;
	}
}
