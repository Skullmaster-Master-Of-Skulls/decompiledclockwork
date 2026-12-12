using System;
using System.Collections;

// Token: 0x02000419 RID: 1049
internal class spr\u23AD : sprᾄ
{
	// Token: 0x06001AC3 RID: 6851 RVA: 0x00151F3C File Offset: 0x00150F3C
	public spr\u23AD(ushort A_0, ushort A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x06001AC4 RID: 6852 RVA: 0x00151F64 File Offset: 0x00150F64
	internal override void ᜀ(spr\u2545 A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				A_0.ᜄ();
				A_0.ᜄ();
				Hashtable hashtable = new Hashtable();
				int num = 0;
				int num2 = 1;
				for (;;)
				{
					int num7;
					switch (num2)
					{
					case 0:
						goto IL_01AC;
					case 1:
						goto IL_0148;
					case 2:
						goto IL_0227;
					case 3:
					{
						long num3;
						long num4;
						this.ᜂ = new ushort[num3 - num4 + 1L];
						A_0.ᜀ(num4);
						long num5 = 0L;
						num2 = 12;
						continue;
					}
					case 4:
					{
						long num4;
						long num6;
						if (num6 < num4)
						{
							num2 = 16;
							continue;
						}
						goto IL_0227;
					}
					case 5:
						goto IL_0148;
					case 6:
						if (num >= 256)
						{
							num2 = 8;
							continue;
						}
						this.ᜁ[num] = (int)A_0.ᜄ();
						hashtable[this.ᜁ[num]] = null;
						num++;
						num2 = 5;
						continue;
					case 7:
						goto IL_0184;
					case 8:
					{
						this.ᜀ = new spr\u23AD.ᜀ[hashtable.Count];
						long num4 = A_0.ᜅ() - 1L;
						long num3 = 0L;
						num7 = 0;
						if (true)
						{
						}
						num2 = 15;
						continue;
					}
					case 9:
					{
						long num8;
						long num3 = num8;
						num2 = 14;
						continue;
					}
					case 10:
					{
						if (num7 >= this.ᜀ.Length)
						{
							num2 = 3;
							continue;
						}
						this.ᜀ[num7] = default(spr\u23AD.ᜀ);
						this.ᜀ[num7].ᜀ = A_0.ᜄ();
						this.ᜀ[num7].ᜁ = A_0.ᜄ();
						this.ᜀ[num7].ᜂ = A_0.ᜎ();
						this.ᜀ[num7].ᜃ = A_0.ᜄ();
						long num6 = A_0.ᜊ() + (long)((ulong)this.ᜀ[num7].ᜃ);
						long num8 = A_0.ᜊ() + (long)((ulong)this.ᜀ[num7].ᜃ) + (long)((ulong)this.ᜀ[num7].ᜁ);
						num2 = 4;
						continue;
					}
					case 11:
					{
						long num5;
						if (num5 >= (long)this.ᜂ.Length)
						{
							num2 = 0;
							continue;
						}
						this.ᜂ[(int)(checked((IntPtr)num5))] = A_0.ᜄ();
						num5 += 1L;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_008D;
						default:
							if (false)
							{
							}
							num2 = 7;
							continue;
						}
						break;
					}
					case 12:
						goto IL_0184;
					case 13:
					{
						long num3;
						long num8;
						if (num8 > num3)
						{
							num2 = 9;
							continue;
						}
						goto IL_016D;
					}
					case 14:
						goto IL_016D;
					case 15:
						goto IL_008D;
					case 16:
					{
						long num6;
						long num4 = num6;
						num2 = 2;
						continue;
					}
					case 17:
						goto IL_008D;
					}
					break;
					IL_008D:
					num2 = 10;
					continue;
					IL_0148:
					num2 = 6;
					continue;
					IL_016D:
					num7++;
					num2 = 17;
					continue;
					IL_0184:
					num2 = 11;
					continue;
					IL_0227:
					num2 = 13;
				}
			}
			IL_01AC:
			base.ᜀ(A_0);
			return;
		}
	}

	// Token: 0x06001AC5 RID: 6853 RVA: 0x001522A8 File Offset: 0x001512A8
	public override int ᜀ(char A_0)
	{
		switch (0)
		{
		default:
		{
			int num3;
			for (;;)
			{
				byte[] bytes = BitConverter.GetBytes((short)A_0);
				byte b = bytes[1];
				int num = this.ᜁ[(int)b] / 8;
				byte b2 = bytes[0];
				spr\u23AD.ᜀ ᜀ = this.ᜀ[num];
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if ((ushort)b2 < ᜀ.ᜀ + ᜀ.ᜁ)
						{
							num2 = 2;
							continue;
						}
						return 0;
					case 1:
						goto IL_010A;
					case 2:
						num3 = (int)this.ᜂ[(int)(ᜀ.ᜀ + (ushort)b2)];
						num2 = 4;
						continue;
					case 3:
						if (ᜀ.ᜀ <= (ushort)b2)
						{
							num2 = 5;
							continue;
						}
						return 0;
					case 4:
						if (num3 != 0)
						{
							num2 = 6;
							continue;
						}
						goto IL_010A;
					case 5:
						if (true)
						{
						}
						num2 = 0;
						continue;
					case 6:
						goto IL_008A;
					}
					break;
					IL_008A:
					num3 += (int)ᜀ.ᜂ;
					num3 %= 65536;
					num2 = 1;
					continue;
					IL_010A:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008A;
					default:
						goto IL_0120;
					}
				}
			}
			IL_0120:
			if (false)
			{
			}
			return num3;
		}
		}
	}

	// Token: 0x040018EE RID: 6382
	private new spr\u23AD.ᜀ[] ᜀ;

	// Token: 0x040018EF RID: 6383
	private int[] ᜁ = new int[256];

	// Token: 0x040018F0 RID: 6384
	private ushort[] ᜂ;

	// Token: 0x0200041A RID: 1050
	private new struct ᜀ
	{
		// Token: 0x040018F1 RID: 6385
		public ushort ᜀ;

		// Token: 0x040018F2 RID: 6386
		public ushort ᜁ;

		// Token: 0x040018F3 RID: 6387
		public short ᜂ;

		// Token: 0x040018F4 RID: 6388
		public ushort ᜃ;
	}
}
