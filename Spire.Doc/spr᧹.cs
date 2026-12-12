using System;
using System.Collections.Generic;
using System.IO;
using Spire.CompoundFile.Doc;

// Token: 0x0200020D RID: 525
[CLSCompliant(false)]
internal class spr\u19F9 : spr\u23F8
{
	// Token: 0x060018AE RID: 6318 RVA: 0x001789DC File Offset: 0x001779DC
	internal uint[] ᜂ()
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
		return this.ᜁ;
	}

	// Token: 0x060018AF RID: 6319 RVA: 0x00178A20 File Offset: 0x00177A20
	internal spr\u24D2[] ᜄ()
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
		return this.ᜂ;
	}

	// Token: 0x060018B0 RID: 6320 RVA: 0x00178A64 File Offset: 0x00177A64
	internal int ᜁ()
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
		return this.ᜂ.Length;
	}

	// Token: 0x060018B1 RID: 6321 RVA: 0x00178AA8 File Offset: 0x00177AA8
	internal void ᜀ(int A_0)
	{
		int num = 7;
		int num2 = 3;
		for (;;)
		{
			int num3;
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				this.ᜁ = new uint[A_0 + 1];
				num2 = 9;
				continue;
			case 1:
				goto IL_006D;
			case 2:
				num2 = 7;
				continue;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00DA;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 4:
				goto IL_00EE;
			case 5:
				goto IL_00EE;
			case 6:
				if (this.ᜂ != null)
				{
					num2 = 2;
					continue;
				}
				goto IL_008A;
			case 7:
				if (A_0 != this.ᜂ.Length)
				{
					num2 = 10;
					continue;
				}
				return;
			case 8:
				if (num3 >= A_0)
				{
					num2 = 0;
					continue;
				}
				this.ᜂ[num3] = new spr\u24D2();
				num3++;
				num2 = 5;
				continue;
			case 9:
				goto IL_00D8;
			case 10:
				goto IL_008A;
			}
			if (A_0 < 0)
			{
				num2 = 1;
				continue;
			}
			num2 = 6;
			continue;
			IL_008A:
			this.ᜂ = new spr\u24D2[A_0];
			num3 = 0;
			num2 = 4;
			continue;
			IL_00EE:
			num2 = 8;
		}
		IL_006D:
		goto IL_00DA;
		IL_00D8:
		return;
		IL_00DA:
		throw new ArgumentOutOfRangeException(ClipboardData.b("㽬\u1a6eὰr㙴ᡶ౸ᕺॼ", num));
	}

	// Token: 0x060018B2 RID: 6322 RVA: 0x00178BFC File Offset: 0x00177BFC
	internal override int ᜇ()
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
		return 512;
	}

	// Token: 0x060018B3 RID: 6323 RVA: 0x00178C3C File Offset: 0x00177C3C
	internal spr\u19F9()
	{
	}

	// Token: 0x060018B4 RID: 6324 RVA: 0x00178C50 File Offset: 0x00177C50
	internal spr\u19F9(spr\u193A A_0)
	{
		this.ᜀ(A_0);
	}

	// Token: 0x060018B5 RID: 6325 RVA: 0x00178C6C File Offset: 0x00177C6C
	private void ᜀ(spr\u193A A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				byte[] array = A_0.ᜂ();
				this.ᜁ = new uint[(int)(A_0.ᜁ() + 1)];
				byte[] array2 = new byte[(int)A_0.ᜁ()];
				int num = (int)((A_0.ᜁ() + 1) * 4);
				Buffer.BlockCopy(array, 0, this.ᜁ, 0, num);
				Array.Copy(array, num, array2, 0, (int)A_0.ᜁ());
				this.ᜂ = new spr\u24D2[(int)A_0.ᜁ()];
				int num2 = 0;
				if (true)
				{
				}
				int num3 = 3;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AB;
						default:
							goto IL_010B;
						}
						break;
					case 1:
						goto IL_009F;
					case 2:
						goto IL_00AB;
					case 3:
						goto IL_009F;
					}
					break;
					IL_009F:
					num3 = 2;
					continue;
					IL_00AB:
					if (num2 >= (int)A_0.ᜁ())
					{
						num3 = 0;
					}
					else
					{
						int num4 = (int)(array2[num2] * 2);
						this.ᜂ[num2] = new spr\u24D2(array, num4);
						num2++;
						num3 = 1;
					}
				}
			}
			IL_010B:
			if (false)
			{
			}
			return;
		}
	}

	// Token: 0x060018B6 RID: 6326 RVA: 0x00178D8C File Offset: 0x00177D8C
	private spr\u193A ᜀ()
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			spr\u193A spr_u193A;
			int num3;
			int num4;
			byte[] array;
			int num5;
			for (;;)
			{
				spr_u193A = new spr\u193A();
				int num2 = this.ᜁ();
				num3 = 0;
				spr_u193A.ᜀ((byte)num2);
				num4 = (num2 + 1) * 4;
				Buffer.BlockCopy(this.ᜁ, 0, spr_u193A.ᜂ(), 0, num4);
				array = new byte[num2];
				num5 = 511;
				int num6 = num2 - 1;
				int num7 = 11;
				for (;;)
				{
					int num8;
					int num9;
					switch (num7)
					{
					case 0:
						num7 = 3;
						continue;
					case 1:
						goto IL_00CB;
					case 2:
						goto IL_0298;
					case 3:
						goto IL_01B9;
					case 4:
						num8--;
						num7 = 12;
						continue;
					case 5:
						goto IL_01D0;
					case 6:
						if (num8 % 2 != 0)
						{
							num7 = 4;
							continue;
						}
						goto IL_0248;
					case 7:
						if (true)
						{
						}
						num9 = this.ᜂ[num6].ᜇ();
						num8 = num5 - num9;
						num7 = 6;
						continue;
					case 8:
						if (this.ᜂ[num6] != null)
						{
							num7 = 7;
							continue;
						}
						goto IL_0298;
					case 9:
						if (num6 < 0)
						{
							num7 = 0;
							continue;
						}
						num7 = 8;
						continue;
					case 10:
						if (num5 < num4 + array.Length)
						{
							num7 = 13;
							continue;
						}
						goto IL_02AF;
					case 11:
						goto IL_00CB;
					case 12:
						goto IL_0248;
					case 13:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01B9;
						default:
							goto IL_017A;
						}
						break;
					}
					break;
					IL_00CB:
					num7 = 9;
					continue;
					IL_01B9:
					if (num3 > 512)
					{
						num7 = 5;
						continue;
					}
					num7 = 10;
					continue;
					IL_0248:
					num5 = num8;
					array[num6] = (byte)(num5 / 2);
					this.ᜂ[num6].ᜀ(spr_u193A.ᜂ(), num5);
					num3 += num9 + 4 + 1;
					num7 = 2;
					continue;
					IL_0298:
					num6--;
					num7 = 1;
				}
			}
			IL_017A:
			if (false)
			{
			}
			throw new Exception(string.Concat(new object[]
			{
				ClipboardData.b("㝰㡲╴坶㩸፺ർݾꆀ\ue182\uf084\ue186\uef88\uee8aﾌ꾎ﺐ\ue592\uf094\ue596ﾘ\uf79a\uf29c\ue89e趠莢趤螦쪨쎪\uddac\ud7ae醰삲솴횶쮸쾺鶼\udebe뗀蓼\ue5c4", num),
				num5.ToString(),
				ClipboardData.b("㝰ひ啴ቶ\u1778ὺ䝼彾", num),
				num4,
				ClipboardData.b("嵰卲\u1074\u1976ᵸ孺ቼ\u197eꆀ\uf182\ue284\ue586뎈ꮊ", num),
				(num4 + array.Length).ToString()
			}));
			IL_01D0:
			throw new Exception(ClipboardData.b("㝰㡲╴坶㩸፺ർݾꆀ\ue182\uf084\ue186\uef88\uee8aﾌ꾎ﺐ\ue592\uf094\ue596ﾘ\uf79a\uf29c\ue89e鮠莢", num) + num3.ToString());
			IL_02AF:
			array.CopyTo(spr_u193A.ᜂ(), num4);
			return spr_u193A;
		}
		}
	}

	// Token: 0x060018B7 RID: 6327 RVA: 0x00179058 File Offset: 0x00178058
	internal override int ᜀ(byte[] A_0, int A_1)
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
		spr\u193A spr_u193A = this.ᜀ();
		return spr_u193A.ᜀ(A_0, A_1);
	}

	// Token: 0x060018B8 RID: 6328 RVA: 0x001790A4 File Offset: 0x001780A4
	internal int ᜀ(BinaryWriter A_0, Stream A_1)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			long position;
			int num2;
			int num3;
			for (;;)
			{
				position = A_1.Position;
				Dictionary<int, byte> dictionary = new Dictionary<int, byte>();
				num2 = this.ᜁ();
				num3 = 0;
				int num4 = (num2 + 1) * 4;
				byte[] array = new byte[num4];
				Buffer.BlockCopy(this.ᜁ, 0, array, 0, num4);
				A_1.Write(array, 0, array.Length);
				byte[] array2 = new byte[num2];
				int num5 = 511;
				int num6 = num2 - 1;
				int num7 = 18;
				for (;;)
				{
					int num8;
					int num10;
					switch (num7)
					{
					case 0:
						goto IL_00FD;
					case 1:
						goto IL_026A;
					case 2:
					{
						long position2;
						if (position2 > position + 511L)
						{
							num7 = 1;
							continue;
						}
						goto IL_035D;
					}
					case 3:
						if (A_1 == null)
						{
							num7 = 14;
							continue;
						}
						num7 = 2;
						continue;
					case 4:
						if (this.ᜂ[num6] != null)
						{
							num7 = 19;
							continue;
						}
						goto IL_032A;
					case 5:
					{
						if (num3 > 512)
						{
							num7 = 6;
							continue;
						}
						long position2 = A_1.Position;
						A_1.Position = position + (long)num4;
						A_1.Write(array2, 0, array2.Length);
						num7 = 3;
						continue;
					}
					case 6:
						goto IL_01AF;
					case 7:
						num8--;
						num7 = 11;
						continue;
					case 8:
						if (true)
						{
						}
						num7 = 16;
						continue;
					case 9:
						goto IL_032A;
					case 10:
					{
						IL_018A:
						int num9;
						array2[num6] = dictionary[num9];
						num7 = 15;
						continue;
					}
					case 11:
						goto IL_01C8;
					case 12:
					{
						if (num6 < 0)
						{
							num7 = 13;
							continue;
						}
						int num9 = -1;
						num7 = 20;
						continue;
					}
					case 13:
						num7 = 5;
						continue;
					case 14:
						goto IL_02AA;
					case 15:
						goto IL_032A;
					case 16:
					{
						int num9;
						if (this.ᜀ(num6, out num9))
						{
							num7 = 10;
							continue;
						}
						goto IL_021B;
					}
					case 17:
						if (num8 % 2 != 0)
						{
							num7 = 7;
							continue;
						}
						goto IL_01C8;
					case 18:
						goto IL_00FD;
					case 19:
						num10 = this.ᜂ[num6].ᜇ();
						num8 = num5 - num10;
						num7 = 17;
						continue;
					case 20:
						if (num6 < num2 - 1)
						{
							num7 = 8;
							continue;
						}
						goto IL_021B;
					}
					break;
					IL_00FD:
					num7 = 12;
					continue;
					IL_032A:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_018A;
					default:
						if (false)
						{
						}
						num6--;
						num7 = 0;
						continue;
					}
					IL_01C8:
					num5 = num8;
					array2[num6] = (byte)(num5 / 2);
					dictionary.Add(num6, array2[num6]);
					A_1.Position = position + (long)num5;
					this.ᜂ[num6].ᜀ(A_0, A_1, num10);
					num3 += num10 + 4 + 1;
					num7 = 9;
					continue;
					IL_021B:
					num7 = 4;
				}
			}
			IL_01AF:
			throw new Exception(ClipboardData.b("㕲㹴❶奸㡺ᕼ\u0f7e呂ꎂ\ue784\uf286\uef88\ued8a\ue88cﶎ놐ﲒ\ue394\uf296\ueb98ﶚ\uf19c\uf09e횠馢薤", num) + num3.ToString());
			IL_026A:
			throw new Exception(ClipboardData.b("\u1072ᵴݶŸ孺ቼॾ\ue480\uf182\ue384\ueb86\ue688ﲊ", num));
			IL_02AA:
			throw new ArgumentNullException(ClipboardData.b("rŴնᱸ\u1a7aၼ", num));
			IL_035D:
			A_1.Position = position + 511L;
			A_1.WriteByte((byte)num2);
			return (int)A_1.Position;
		}
		}
	}

	// Token: 0x060018B9 RID: 6329 RVA: 0x0017942C File Offset: 0x0017842C
	internal bool ᜀ(int A_0, out int A_1)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				spr\u24D2 spr_u24D = this.ᜂ[A_0];
				flag = false;
				A_1 = -1;
				int num = this.ᜂ.Length - 1;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (num <= A_0)
						{
							num2 = 5;
							continue;
						}
						spr\u24D2 spr_u24D2 = this.ᜂ[num];
						A_1 = num;
						num2 = 4;
						continue;
					}
					case 1:
						goto IL_0053;
					case 2:
						goto IL_0053;
					case 3:
						num--;
						num2 = 2;
						continue;
					case 4:
					{
						spr\u24D2 spr_u24D2;
						if (flag = spr_u24D.ᜁ(spr_u24D2))
						{
							return flag;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return flag;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					}
					case 5:
						return flag;
					}
					break;
					IL_0053:
					num2 = 0;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x04001CC6 RID: 7366
	private new const int ᜀ = 4;

	// Token: 0x04001CC7 RID: 7367
	private new uint[] ᜁ;

	// Token: 0x04001CC8 RID: 7368
	private new spr\u24D2[] ᜂ;
}
