using System;
using System.IO;
using Spire.CompoundFile.Doc;

// Token: 0x0200042A RID: 1066
[CLSCompliant(false)]
internal class spr\u2070 : spr\u23F8
{
	// Token: 0x06003B56 RID: 15190 RVA: 0x00370C8C File Offset: 0x0036FC8C
	internal spr\u2070()
	{
	}

	// Token: 0x06003B57 RID: 15191 RVA: 0x00370CA0 File Offset: 0x0036FCA0
	internal spr\u2070(byte[] A_0)
		: base(A_0)
	{
	}

	// Token: 0x06003B58 RID: 15192 RVA: 0x00370CB4 File Offset: 0x0036FCB4
	internal spr\u2070(Stream A_0, int A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x06003B59 RID: 15193 RVA: 0x00370CCC File Offset: 0x0036FCCC
	internal override void ᜀ(byte[] A_0, int A_1, int A_2)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_019B:
				num2 = 0;
				break;
			case 1:
				goto IL_0037;
			default:
				goto IL_0037;
			}
			for (;;)
			{
				IL_0048:
				switch (num2)
				{
				case 0:
					if (A_2 < 0)
					{
						num2 = 2;
						continue;
					}
					num2 = 5;
					continue;
				case 1:
					return;
				case 2:
					goto IL_01BA;
				case 3:
					goto IL_0129;
				case 4:
					goto IL_017D;
				case 5:
				{
					if (A_1 + A_2 > A_0.Length)
					{
						num2 = 7;
						continue;
					}
					if (true)
					{
					}
					int num3 = A_0.Length;
					int num4 = 16;
					int num5 = num3 / num4;
					this.ᜀ = new int[num5 + 1];
					this.ᜁ = new spr\u2572[num5];
					A_1 = (num5 + 1) * 4;
					Buffer.BlockCopy(A_0, 0, this.ᜀ, 0, A_1);
					int num6 = 0;
					num2 = 4;
					continue;
				}
				case 6:
					goto IL_017D;
				case 7:
					goto IL_0109;
				case 8:
					goto IL_008E;
				case 9:
				{
					int num5;
					int num6;
					if (num6 >= num5)
					{
						num2 = 1;
						continue;
					}
					this.ᜁ[num6] = new spr\u2572(A_0, A_1);
					num6++;
					A_1 += 12;
					num2 = 6;
					continue;
				}
				case 10:
					if (A_1 != 0)
					{
						num2 = 3;
						continue;
					}
					goto IL_019B;
				}
				if (A_0 == null)
				{
					num2 = 8;
					continue;
				}
				num2 = 10;
				continue;
				IL_017D:
				num2 = 9;
			}
			IL_008E:
			throw new ArgumentNullException(ClipboardData.b("፱ٳѵ㱷᭹ࡻώ", num));
			IL_0109:
			throw new ArgumentOutOfRangeException(ClipboardData.b("\u1b71㭳ၵṷॹ\u197b\u0a7dꁿ\ua981ꒃ\uef85쮇\ue589曆\ue08d\ue48f", num));
			IL_0129:
			throw new ArgumentOutOfRangeException(ClipboardData.b("\u1b71㭳ၵṷॹ\u197b\u0a7d", num));
			IL_01BA:
			throw new ArgumentOutOfRangeException(ClipboardData.b("\u1b71㝳\u1975൷ᑹࡻ", num));
			IL_0037:
			if (false)
			{
			}
			num2 = 11;
			goto IL_0048;
		}
		}
	}

	// Token: 0x06003B5A RID: 15194 RVA: 0x00370EC0 File Offset: 0x0036FEC0
	internal override int ᜀ(byte[] A_0, int A_1)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			int num2 = 7;
			int num4;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
				{
					if (A_1 + num3 > A_0.Length)
					{
						num2 = 3;
						continue;
					}
					num4 = A_1;
					int num5 = this.ᜀ.Length * 4;
					Buffer.BlockCopy(this.ᜀ, 0, A_0, A_1, num5);
					A_1 += num5;
					int num6 = 0;
					int num7 = this.ᜁ.Length;
					num2 = 5;
					continue;
				}
				case 1:
					num2 = 0;
					continue;
				case 2:
				{
					int num6;
					int num7;
					if (num6 >= num7)
					{
						num2 = 4;
						continue;
					}
					this.ᜁ[num6].ᜀ(A_0, A_1);
					A_1 += this.ᜁ[num6].ᜇ();
					num6++;
					num2 = 6;
					continue;
				}
				case 3:
					goto IL_0190;
				case 4:
					goto IL_0121;
				case 5:
					if (true)
					{
					}
					goto IL_00E8;
				case 6:
					goto IL_00E8;
				case 8:
					goto IL_0067;
				case 9:
					if (A_1 >= 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_00AC;
				}
				if (A_0 == null)
				{
					num2 = 8;
					continue;
				}
				IL_00C0:
				num3 = this.ᜇ();
				num2 = 9;
				continue;
				IL_00E8:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00C0;
				default:
					if (false)
					{
					}
					num2 = 2;
					break;
				}
			}
			IL_0067:
			throw new ArgumentNullException(ClipboardData.b("୩ṫᱭ㑯፱s\u1775", num));
			IL_00AC:
			throw new ArgumentOutOfRangeException(ClipboardData.b("\u0369⍫\u086dᙯűᅳɵ", num));
			IL_0121:
			return A_1 - num4;
			IL_0190:
			goto IL_00AC;
		}
		}
	}

	// Token: 0x06003B5B RID: 15195 RVA: 0x00371068 File Offset: 0x00370068
	internal int[] ᜀ()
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
		return this.ᜀ;
	}

	// Token: 0x06003B5C RID: 15196 RVA: 0x003710AC File Offset: 0x003700AC
	internal spr\u2572[] ᜁ()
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
		return this.ᜁ;
	}

	// Token: 0x06003B5D RID: 15197 RVA: 0x003710F0 File Offset: 0x003700F0
	internal override int ᜇ()
	{
		int num;
		for (;;)
		{
			num = this.ᜀ.Length * 4;
			int num2 = 0;
			int num3 = this.ᜁ.Length;
			int num4 = 2;
			for (;;)
			{
				switch (num4)
				{
				case 0:
					if (num2 >= num3)
					{
						if (true)
						{
						}
						num4 = 1;
						continue;
					}
					num += this.ᜁ[num2].ᜇ();
					num2++;
					num4 = 3;
					continue;
				case 1:
					return num;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009B;
					default:
						if (false)
						{
						}
						goto IL_005E;
					}
					break;
				case 3:
					goto IL_009B;
				}
				break;
				IL_005E:
				num4 = 0;
				continue;
				IL_009B:
				goto IL_005E;
			}
		}
		return num;
	}

	// Token: 0x06003B5E RID: 15198 RVA: 0x0037119C File Offset: 0x0037019C
	internal int ᜂ()
	{
		if (this.ᜁ == null)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0008;
			}
			if (false)
			{
			}
			return 0;
		}
		IL_0008:
		if (true)
		{
		}
		return this.ᜁ.Length;
	}

	// Token: 0x06003B5F RID: 15199 RVA: 0x003711EC File Offset: 0x003701EC
	internal void ᜀ(int A_0)
	{
		int num = 14;
		for (;;)
		{
			IL_0009:
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00C6;
				case 1:
					return;
				case 2:
					if (A_0 != this.ᜂ())
					{
						num2 = 4;
						continue;
					}
					return;
				case 4:
				{
					this.ᜁ = new spr\u2572[A_0];
					this.ᜀ = new int[A_0 + 1];
					int num3 = 0;
					num2 = 0;
					continue;
				}
				case 5:
					goto IL_00C6;
				case 6:
					goto IL_006C;
				case 7:
				{
					int num3;
					if (num3 >= A_0)
					{
						num2 = 1;
						continue;
					}
					this.ᜁ[num3] = new spr\u2572();
					num3++;
					num2 = 5;
					continue;
				}
				}
				if (A_0 >= 0)
				{
					num2 = 2;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0009;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num2 = 6;
					continue;
				}
				IL_00C6:
				num2 = 7;
			}
		}
		IL_006C:
		throw new ArgumentOutOfRangeException(ClipboardData.b("ㅳᡵ౷ࡹᕻ᭽\uf37f솁\ueb83\uf385\ue687ﺉ", num));
	}

	// Token: 0x04002B96 RID: 11158
	private new int[] ᜀ;

	// Token: 0x04002B97 RID: 11159
	private new spr\u2572[] ᜁ;
}
