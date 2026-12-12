using System;
using System.IO;
using System.Text;

// Token: 0x02000950 RID: 2384
internal class sprᡚ : sprᲾ
{
	// Token: 0x060048FB RID: 18683 RVA: 0x003A7BFC File Offset: 0x003A6BFC
	internal sprᡚ()
	{
	}

	// Token: 0x060048FC RID: 18684 RVA: 0x003A7C44 File Offset: 0x003A6C44
	private spr\u25A8.FontFamily ᜀ(byte[] A_0)
	{
		for (;;)
		{
			byte b = A_0[3];
			int num = 6;
			for (;;)
			{
				byte b3;
				switch (num)
				{
				case 0:
					return spr\u25A8.FontFamily.Unspecified;
				case 1:
					num = 0;
					continue;
				case 2:
				{
					byte b2;
					switch (b2)
					{
					case 2:
						goto IL_0099;
					case 3:
						return spr\u25A8.FontFamily.Script;
					case 4:
						return spr\u25A8.FontFamily.Decorative;
					default:
						num = 1;
						continue;
					}
					break;
				}
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0099;
					default:
						if (false)
						{
						}
						switch (b3)
						{
						case 2:
						case 3:
						case 4:
						case 5:
							return spr\u25A8.FontFamily.Roman;
						case 6:
						case 7:
						case 8:
						case 9:
						case 10:
							return spr\u25A8.FontFamily.Unspecified;
						case 11:
						case 12:
						case 13:
							return spr\u25A8.FontFamily.Swiss;
						default:
							num = 4;
							continue;
						}
						break;
					}
					break;
				case 4:
					if (true)
					{
					}
					num = 5;
					continue;
				case 5:
					goto IL_0055;
				case 6:
				{
					if (b == 9)
					{
						num = 7;
						continue;
					}
					byte b2 = A_0[0];
					num = 2;
					continue;
				}
				case 7:
					return spr\u25A8.FontFamily.Modern;
				}
				break;
				IL_0099:
				b3 = A_0[1];
				num = 3;
			}
		}
		return spr\u25A8.FontFamily.Modern;
		IL_0055:
		return spr\u25A8.FontFamily.Unspecified;
	}

	// Token: 0x060048FD RID: 18685 RVA: 0x003A7D6C File Offset: 0x003A6D6C
	internal sprᡚ(spr\u240A.ᜃ A_0)
	{
		using (BinaryReader binaryReader = new BinaryReader(new MemoryStream(A_0.ᜄ)))
		{
			this.ᜃ.ᜉ(binaryReader);
			goto IL_00DE;
		}
		goto IL_0111;
		for (;;)
		{
			IL_00DE:
			this.ᜁ = (int)A_0.ᜇ;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
				{
					foreach (uint num in A_0.ᜊ)
					{
						binaryWriter.Write(num);
					}
					foreach (uint num2 in A_0.ᜋ)
					{
						binaryWriter.Write(num2);
					}
					this.ᜄ = memoryStream.ToArray();
				}
				break;
			}
		}
		IL_0111:
		this.ᜅ = Encoding.Unicode.GetString(A_0.\u1719);
		this.ᜀ.ᜀ(true);
		this.ᜀ.ᜀ(this.ᜀ(A_0.ᜄ));
		this.ᜀ.ᜀ(spr\u25A8.Prq.Variable);
	}

	// Token: 0x060048FE RID: 18686 RVA: 0x003A7EF8 File Offset: 0x003A6EF8
	internal spr\u25A8 ᜂ()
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

	// Token: 0x060048FF RID: 18687 RVA: 0x003A7F3C File Offset: 0x003A6F3C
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
		return this.ᜁ;
	}

	// Token: 0x06004900 RID: 18688 RVA: 0x003A7F80 File Offset: 0x003A6F80
	internal void ᜀ(int A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x06004901 RID: 18689 RVA: 0x003A7FC4 File Offset: 0x003A6FC4
	internal byte ᜇ()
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

	// Token: 0x06004902 RID: 18690 RVA: 0x003A8008 File Offset: 0x003A7008
	internal void ᜀ(byte A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x06004903 RID: 18691 RVA: 0x003A804C File Offset: 0x003A704C
	internal spr\u1D3F ᜃ()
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
		return this.ᜃ;
	}

	// Token: 0x06004904 RID: 18692 RVA: 0x003A8090 File Offset: 0x003A7090
	internal byte[] ᜈ()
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
		return this.ᜄ;
	}

	// Token: 0x06004905 RID: 18693 RVA: 0x003A80D4 File Offset: 0x003A70D4
	internal void ᜁ(byte[] A_0)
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
		this.ᜄ = A_0;
	}

	// Token: 0x06004906 RID: 18694 RVA: 0x003A8118 File Offset: 0x003A7118
	internal string ᜄ()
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
		return this.ᜅ;
	}

	// Token: 0x06004907 RID: 18695 RVA: 0x003A815C File Offset: 0x003A715C
	internal void ᜂ(string A_0)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.ᜅ = A_0;
	}

	// Token: 0x06004908 RID: 18696 RVA: 0x003A81A0 File Offset: 0x003A71A0
	internal string ᜅ()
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
		return this.ᜆ;
	}

	// Token: 0x06004909 RID: 18697 RVA: 0x003A81E4 File Offset: 0x003A71E4
	internal void ᜀ(string A_0)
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
		this.ᜆ = A_0;
	}

	// Token: 0x0600490A RID: 18698 RVA: 0x003A8228 File Offset: 0x003A7228
	public short ᜆ()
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
		return (short)(39 + this.ᜄ().Length * 2 + 2 + ((this.ᜅ().Length == 0) ? 0 : (this.ᜅ().Length * 2 + 2)));
	}

	// Token: 0x0600490B RID: 18699 RVA: 0x003A829C File Offset: 0x003A729C
	public static sprᡚ ᜀ()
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
		sprᡚ sprᡚ = new sprᡚ();
		sprᡚ.ᜀ(400);
		return sprᡚ;
	}

	// Token: 0x0600490C RID: 18700 RVA: 0x003A82EC File Offset: 0x003A72EC
	protected override void ᜀ(BinaryReader A_0)
	{
		if (true)
		{
		}
		for (;;)
		{
			A_0.ReadByte();
			this.ᜂ().ᜉ(A_0);
			this.ᜀ(sprῖ.ᜁ(A_0));
			this.ᜀ(A_0.ReadByte());
			short num = sprῖ.ᜀ(A_0);
			this.ᜃ().ᜉ(A_0);
			this.ᜁ(A_0.ReadBytes(24));
			this.ᜂ(this.ᜁ(A_0));
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num != 0)
					{
						num2 = 1;
						continue;
					}
					return;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						this.ᜀ(this.ᜁ(A_0));
						num2 = 2;
						continue;
					}
					break;
				case 2:
					return;
				}
				break;
			}
		}
	}

	// Token: 0x0600490D RID: 18701 RVA: 0x003A83C4 File Offset: 0x003A73C4
	private string ᜁ(BinaryReader A_0)
	{
		string text;
		for (;;)
		{
			text = "";
			int num = 3;
			for (;;)
			{
				char c;
				switch (num)
				{
				case 0:
					if (c == '\0')
					{
						return text;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_003F;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num = 2;
						continue;
					}
					break;
				case 1:
					goto IL_003F;
				case 2:
					text += c;
					num = 1;
					continue;
				case 3:
					goto IL_003F;
				}
				break;
				IL_003F:
				c = (char)sprῖ.ᜁ(A_0);
				num = 0;
			}
		}
		return text;
	}

	// Token: 0x0600490E RID: 18702 RVA: 0x003A8460 File Offset: 0x003A7460
	protected override void ᜀ(BinaryWriter A_0)
	{
		for (;;)
		{
			sprῖ.ᜀ(A_0, this.ᜆ());
			this.ᜂ().ᜉ(A_0);
			sprῖ.ᜀ(A_0, this.ᜁ());
			A_0.Write(this.ᜇ());
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					A_0.Write(Encoding.Unicode.GetBytes(this.ᜅ() + '\0'));
					goto IL_014A;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_014A;
					default:
						if (false)
						{
						}
						A_0.Write(this.ᜈ());
						A_0.Write(Encoding.Unicode.GetBytes(this.ᜄ() + '\0'));
						num = 2;
						continue;
					}
					break;
				case 2:
					if (this.ᜅ() != null)
					{
						num = 7;
						continue;
					}
					return;
				case 3:
				{
					sprῖ.ᜀ(A_0, (short)((this.ᜅ() == null || this.ᜅ() == "") ? 0 : (this.ᜄ().Length + 1)));
					this.ᜃ().ᜉ(A_0);
					int num2 = 0;
					num = 8;
					continue;
				}
				case 4:
				{
					if (true)
					{
					}
					int num2;
					if (num2 >= 8)
					{
						num = 1;
						continue;
					}
					this.ᜈ()[num2] = 1;
					num2++;
					num = 5;
					continue;
				}
				case 5:
					goto IL_00A4;
				case 6:
					if (!(this.ᜅ() == ""))
					{
						num = 0;
						continue;
					}
					return;
				case 7:
					num = 6;
					continue;
				case 8:
					goto IL_00A4;
				case 9:
					return;
				}
				break;
				IL_00A4:
				num = 4;
				continue;
				IL_014A:
				num = 9;
			}
		}
	}

	// Token: 0x0600490F RID: 18703 RVA: 0x003A8640 File Offset: 0x003A7640
	internal void ᜁ(string A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 767;
			for (;;)
			{
				int num45;
				byte[] bytes;
				switch (num)
				{
				case 0:
					num = 135;
					continue;
				case 1:
				{
					int num2;
					if (num2 >= 12736)
					{
						num = 551;
						continue;
					}
					goto IL_31BE;
				}
				case 2:
				{
					int num2;
					if (num2 <= 119647)
					{
						num = 399;
						continue;
					}
					goto IL_1027;
				}
				case 3:
					goto IL_4479;
				case 4:
					goto IL_3FD7;
				case 5:
				{
					int num2;
					if (num2 >= 2432)
					{
						num = 348;
						continue;
					}
					goto IL_13A8;
				}
				case 6:
				{
					int num2;
					if (num2 <= 11903)
					{
						num = 740;
						continue;
					}
					goto IL_3DB5;
				}
				case 7:
				{
					byte[] array = this.ᜈ();
					int num3 = 4;
					array[num3] |= 4;
					num = 94;
					continue;
				}
				case 8:
				{
					int num2;
					if (num2 >= 43312)
					{
						num = 826;
						continue;
					}
					goto IL_2676;
				}
				case 9:
					num = 266;
					continue;
				case 10:
				{
					byte[] array2 = this.ᜈ();
					int num4 = 12;
					array2[num4] |= 32;
					num = 815;
					continue;
				}
				case 11:
				{
					byte[] array3 = this.ᜈ();
					int num5 = 14;
					array3[num5] |= 2;
					num = 342;
					continue;
				}
				case 12:
				{
					int num2;
					if (num2 <= 255)
					{
						num = 432;
						continue;
					}
					goto IL_3A77;
				}
				case 13:
					goto IL_116C;
				case 14:
				{
					int num2;
					if (num2 <= 7935)
					{
						num = 507;
						continue;
					}
					goto IL_40F7;
				}
				case 15:
				{
					int num2;
					if (num2 >= 9280)
					{
						num = 715;
						continue;
					}
					goto IL_1F82;
				}
				case 16:
				{
					int num2;
					if (num2 <= 1919)
					{
						num = 694;
						continue;
					}
					goto IL_0E3B;
				}
				case 17:
					goto IL_1380;
				case 18:
				{
					int num2;
					if (num2 <= 1535)
					{
						num = 731;
						continue;
					}
					goto IL_4479;
				}
				case 19:
				{
					int num2;
					if (num2 <= 66351)
					{
						num = 556;
						continue;
					}
					goto IL_1C62;
				}
				case 20:
					goto IL_2F35;
				case 21:
				{
					int num2;
					if (num2 >= 9312)
					{
						num = 630;
						continue;
					}
					goto IL_40CF;
				}
				case 22:
					num = 497;
					continue;
				case 23:
				{
					byte[] array4 = this.ᜈ();
					int num6 = 2;
					array4[num6] |= 2;
					num = 349;
					continue;
				}
				case 24:
				{
					byte[] array5 = this.ᜈ();
					int num7 = 8;
					array5[num7] |= 4;
					num = 212;
					continue;
				}
				case 25:
				{
					int num2;
					if (num2 <= 11567)
					{
						num = 27;
						continue;
					}
					goto IL_1473;
				}
				case 26:
					goto IL_3215;
				case 27:
				{
					byte[] array6 = this.ᜈ();
					int num8 = 3;
					array6[num8] |= 4;
					num = 274;
					continue;
				}
				case 28:
				{
					int num2;
					if (num2 <= 5951)
					{
						num = 685;
						continue;
					}
					goto IL_47A3;
				}
				case 29:
					goto IL_3025;
				case 30:
					num = 817;
					continue;
				case 31:
					goto IL_45C2;
				case 32:
					num = 763;
					continue;
				case 33:
				{
					int num2;
					if (num2 <= 9599)
					{
						num = 548;
						continue;
					}
					goto IL_29EE;
				}
				case 34:
					num = 790;
					continue;
				case 35:
				{
					int num2;
					if (num2 <= 1327)
					{
						num = 354;
						continue;
					}
					goto IL_423E;
				}
				case 36:
				{
					int num2;
					if (num2 >= 65856)
					{
						num = 478;
						continue;
					}
					goto IL_4D66;
				}
				case 37:
					num = 85;
					continue;
				case 38:
					goto IL_4B2E;
				case 39:
				{
					byte[] array7 = this.ᜈ();
					int num9 = 15;
					array7[num9] |= 2;
					num = 824;
					continue;
				}
				case 40:
				{
					byte[] array8 = this.ᜈ();
					int num10 = 13;
					array8[num10] |= 128;
					num = 561;
					continue;
				}
				case 41:
				{
					int num2;
					if (num2 >= 42784)
					{
						num = 311;
						continue;
					}
					goto IL_3A4F;
				}
				case 42:
				{
					byte[] array9 = this.ᜈ();
					int num11 = 14;
					array9[num11] |= 8;
					num = 63;
					continue;
				}
				case 43:
				{
					int num2;
					if (num2 <= 13311)
					{
						num = 255;
						continue;
					}
					goto IL_4753;
				}
				case 44:
					num = 351;
					continue;
				case 45:
					goto IL_3A77;
				case 46:
				{
					byte[] array10 = this.ᜈ();
					int num12 = 0;
					array10[num12] |= 64;
					num = 303;
					continue;
				}
				case 47:
				{
					int num2;
					if (num2 >= 43008)
					{
						num = 659;
						continue;
					}
					goto IL_5CAD;
				}
				case 48:
				{
					int num2;
					if (num2 >= 65072)
					{
						num = 550;
						continue;
					}
					goto IL_3F27;
				}
				case 49:
					num = 833;
					continue;
				case 50:
				{
					int num2;
					if (num2 <= 65039)
					{
						num = 203;
						continue;
					}
					goto IL_3505;
				}
				case 51:
				{
					int num2;
					if (num2 >= 256)
					{
						num = 32;
						continue;
					}
					goto IL_45EA;
				}
				case 52:
				{
					byte[] array11 = this.ᜈ();
					int num13 = 8;
					array11[num13] |= 8;
					num = 336;
					continue;
				}
				case 53:
				{
					int num2;
					if (num2 >= 3456)
					{
						num = 9;
						continue;
					}
					goto IL_1B9A;
				}
				case 54:
				{
					byte[] array12 = this.ᜈ();
					int num14 = 2;
					array12[num14] |= 32;
					num = 645;
					continue;
				}
				case 55:
				{
					int num2;
					if (num2 >= 1792)
					{
						num = 554;
						continue;
					}
					goto IL_542D;
				}
				case 56:
				{
					int num2;
					if (num2 <= 6015)
					{
						num = 838;
						continue;
					}
					goto IL_4C46;
				}
				case 57:
					num = 184;
					continue;
				case 58:
					goto IL_432E;
				case 59:
				{
					byte[] array13 = this.ᜈ();
					int num15 = 0;
					array13[num15] |= 16;
					num = 176;
					continue;
				}
				case 60:
					num = 98;
					continue;
				case 61:
				{
					int num2;
					if (num2 <= 65103)
					{
						num = 552;
						continue;
					}
					goto IL_3F27;
				}
				case 62:
					goto IL_5CFD;
				case 63:
					goto IL_53DD;
				case 64:
				{
					byte[] array14 = this.ᜈ();
					int num16 = 1;
					array14[num16] |= 2;
					num = 280;
					continue;
				}
				case 65:
				{
					int num2;
					if (num2 <= 8591)
					{
						num = 299;
						continue;
					}
					goto IL_3215;
				}
				case 66:
					num = 571;
					continue;
				case 67:
				{
					int num2;
					if (num2 >= 2944)
					{
						num = 846;
						continue;
					}
					goto IL_5CD5;
				}
				case 68:
				{
					int num2;
					if (num2 >= 44032)
					{
						num = 521;
						continue;
					}
					goto IL_2EBD;
				}
				case 69:
				{
					int num2;
					if (num2 >= 8352)
					{
						num = 724;
						continue;
					}
					goto IL_224C;
				}
				case 70:
				{
					int num2;
					if (num2 >= 1328)
					{
						num = 72;
						continue;
					}
					goto IL_252F;
				}
				case 71:
				{
					int num2;
					if (num2 <= 67647)
					{
						num = 619;
						continue;
					}
					goto IL_4F5C;
				}
				case 72:
					num = 503;
					continue;
				case 73:
					goto IL_2318;
				case 74:
				{
					byte[] array15 = this.ᜈ();
					int num17 = 13;
					array15[num17] |= 64;
					num = 96;
					continue;
				}
				case 75:
				{
					int num2;
					if (num2 <= 43007)
					{
						num = 828;
						continue;
					}
					goto IL_3A4F;
				}
				case 76:
					goto IL_3E55;
				case 77:
					num = 488;
					continue;
				case 78:
				{
					byte[] array16 = this.ᜈ();
					int num18 = 14;
					array16[num18] |= 1;
					num = 851;
					continue;
				}
				case 79:
				{
					byte[] array17 = this.ᜈ();
					int num19 = 2;
					array17[num19] |= 128;
					num = 179;
					continue;
				}
				case 80:
				{
					int num2;
					if (num2 <= 64335)
					{
						num = 131;
						continue;
					}
					goto IL_352D;
				}
				case 81:
					num = 481;
					continue;
				case 82:
				{
					int num2;
					if (num2 >= 65024)
					{
						num = 519;
						continue;
					}
					goto IL_3505;
				}
				case 83:
				{
					int num2;
					if (num2 >= 8592)
					{
						num = 438;
						continue;
					}
					goto IL_5CFD;
				}
				case 84:
					goto IL_190F;
				case 85:
				{
					int num2;
					if (num2 <= 9983)
					{
						num = 278;
						continue;
					}
					goto IL_5C59;
				}
				case 86:
				{
					int num2;
					if (num2 <= 6527)
					{
						num = 249;
						continue;
					}
					goto IL_2BF8;
				}
				case 87:
					goto IL_1A7A;
				case 88:
					num = 743;
					continue;
				case 89:
					goto IL_4697;
				case 90:
				{
					byte[] array18 = this.ᜈ();
					int num20 = 7;
					array18[num20] |= 8;
					num = 200;
					continue;
				}
				case 91:
					num = 617;
					continue;
				case 92:
				{
					int num2;
					if (num2 <= 5919)
					{
						num = 284;
						continue;
					}
					goto IL_4EB5;
				}
				case 93:
				{
					byte[] array19 = this.ᜈ();
					int num21 = 11;
					array19[num21] |= 4;
					num = 167;
					continue;
				}
				case 94:
					goto IL_3671;
				case 95:
					num = 768;
					continue;
				case 96:
					goto IL_56F5;
				case 97:
					goto IL_33BB;
				case 98:
				{
					int num2;
					if (num2 <= 127023)
					{
						num = 643;
						continue;
					}
					goto IL_294E;
				}
				case 99:
				{
					int num2;
					if (num2 >= 7936)
					{
						num = 385;
						continue;
					}
					goto IL_3B72;
				}
				case 100:
					goto IL_1893;
				case 101:
				{
					int num2;
					if (num2 <= 4095)
					{
						num = 375;
						continue;
					}
					goto IL_1D8A;
				}
				case 102:
				{
					int num2;
					if (num2 <= 917631)
					{
						num = 241;
						continue;
					}
					goto IL_1B46;
				}
				case 103:
					num = 231;
					continue;
				case 104:
				{
					byte[] array20 = this.ᜈ();
					int num22 = 15;
					array20[num22] |= 4;
					num = 502;
					continue;
				}
				case 105:
					num = 223;
					continue;
				case 106:
					goto IL_104F;
				case 107:
					goto IL_34DD;
				case 108:
				{
					int num2;
					if (num2 >= 4256)
					{
						num = 243;
						continue;
					}
					goto IL_4B56;
				}
				case 109:
					num = 387;
					continue;
				case 110:
				{
					int num2;
					if (num2 <= 5119)
					{
						num = 722;
						continue;
					}
					goto IL_45C2;
				}
				case 111:
				{
					byte[] array21 = this.ᜈ();
					int num23 = 13;
					array21[num23] |= 1;
					num = 460;
					continue;
				}
				case 112:
				{
					int num2;
					if (num2 >= 9216)
					{
						num = 105;
						continue;
					}
					goto IL_12B0;
				}
				case 113:
				{
					byte[] array22 = this.ᜈ();
					int num24 = 0;
					array22[num24] |= 16;
					num = 107;
					continue;
				}
				case 114:
				{
					int num2;
					if (num2 >= 6016)
					{
						num = 408;
						continue;
					}
					goto IL_1E8B;
				}
				case 115:
					num = 738;
					continue;
				case 116:
				{
					int num2;
					if (num2 >= 2304)
					{
						num = 287;
						continue;
					}
					goto IL_5C31;
				}
				case 117:
				{
					int num2;
					if (num2 >= 10752)
					{
						num = 172;
						continue;
					}
					goto IL_2F35;
				}
				case 118:
				{
					byte[] array23 = this.ᜈ();
					int num25 = 10;
					array23[num25] |= 1;
					num = 649;
					continue;
				}
				case 119:
				{
					int num2;
					if (num2 >= 65056)
					{
						num = 755;
						continue;
					}
					goto IL_336B;
				}
				case 120:
				{
					int num2;
					if (num2 < 1024)
					{
						goto IL_28AE;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_4147;
					default:
						if (false)
						{
						}
						num = 204;
						continue;
					}
					break;
				}
				case 121:
					goto IL_0E3B;
				case 122:
				{
					byte[] array24 = this.ᜈ();
					int num26 = 6;
					array24[num26] |= 1;
					num = 307;
					continue;
				}
				case 123:
					num = 473;
					continue;
				case 124:
					goto IL_2676;
				case 125:
				{
					int num2;
					if (num2 <= 2943)
					{
						num = 802;
						continue;
					}
					goto IL_4CBE;
				}
				case 126:
					goto IL_1CDD;
				case 127:
					goto IL_567D;
				case 128:
					num = 6;
					continue;
				case 129:
					goto IL_2926;
				case 130:
				{
					byte[] array25 = this.ᜈ();
					int num27 = 4;
					array25[num27] |= 64;
					num = 776;
					continue;
				}
				case 131:
				{
					byte[] array26 = this.ᜈ();
					int num28 = 7;
					array26[num28] |= 64;
					num = 309;
					continue;
				}
				case 132:
				{
					int num2;
					if (num2 >= 1280)
					{
						num = 199;
						continue;
					}
					goto IL_423E;
				}
				case 133:
				{
					byte[] array27 = this.ᜈ();
					int num29 = 6;
					array27[num29] |= 2;
					num = 379;
					continue;
				}
				case 134:
					num = 723;
					continue;
				case 135:
				{
					int num2;
					if (num2 <= 12255)
					{
						num = 294;
						continue;
					}
					goto IL_2BD0;
				}
				case 136:
				{
					int num2;
					if (num2 >= 42240)
					{
						num = 456;
						continue;
					}
					goto IL_4A8E;
				}
				case 137:
				{
					int num2;
					if (num2 >= 8400)
					{
						num = 667;
						continue;
					}
					goto IL_3671;
				}
				case 138:
				{
					int num2;
					if (num2 <= 119375)
					{
						num = 744;
						continue;
					}
					goto IL_4FAC;
				}
				case 139:
				{
					int num2;
					if (num2 >= 12272)
					{
						num = 276;
						continue;
					}
					goto IL_4D12;
				}
				case 140:
					num = 186;
					continue;
				case 141:
				{
					int num2;
					if (num2 >= 7168)
					{
						num = 44;
						continue;
					}
					goto IL_519A;
				}
				case 142:
					num = 676;
					continue;
				case 143:
					num = 320;
					continue;
				case 144:
				{
					byte[] array28 = this.ᜈ();
					int num30 = 7;
					array28[num30] |= 16;
					num = 218;
					continue;
				}
				case 145:
				{
					int num2;
					if (num2 >= 42128)
					{
						num = 518;
						continue;
					}
					goto IL_1F5A;
				}
				case 146:
				{
					int num2;
					if (num2 >= 917504)
					{
						num = 849;
						continue;
					}
					goto IL_1B46;
				}
				case 147:
				{
					int num2;
					if (num2 >= 66000)
					{
						num = 403;
						continue;
					}
					goto IL_42DE;
				}
				case 148:
				{
					byte[] array29 = this.ᜈ();
					int num31 = 9;
					array29[num31] |= 2;
					num = 766;
					continue;
				}
				case 149:
				{
					int num2;
					if (num2 >= 8304)
					{
						num = 564;
						continue;
					}
					goto IL_3649;
				}
				case 150:
				{
					byte[] array30 = this.ᜈ();
					int num32 = 14;
					array30[num32] |= 4;
					num = 747;
					continue;
				}
				case 151:
				{
					int num2;
					if (num2 >= 3072)
					{
						num = 95;
						continue;
					}
					goto IL_1549;
				}
				case 152:
					num = 741;
					continue;
				case 153:
					num = 646;
					continue;
				case 154:
					goto IL_2BD0;
				case 155:
				{
					byte[] array31 = this.ᜈ();
					int num33 = 1;
					array31[num33] |= 2;
					num = 511;
					continue;
				}
				case 156:
				{
					int num2;
					if (num2 >= 65536)
					{
						num = 425;
						continue;
					}
					goto IL_21D0;
				}
				case 157:
				{
					byte[] array32 = this.ᜈ();
					int num34 = 10;
					array32[num34] |= 8;
					num = 126;
					continue;
				}
				case 158:
				{
					int num2;
					if (num2 >= 12448)
					{
						num = 300;
						continue;
					}
					goto IL_5582;
				}
				case 159:
					goto IL_4BF6;
				case 160:
					goto IL_4991;
				case 161:
				{
					int num2;
					if (num2 >= 7552)
					{
						num = 381;
						continue;
					}
					goto IL_3955;
				}
				case 162:
				{
					int num2;
					if (num2 >= 880)
					{
						num = 486;
						continue;
					}
					goto IL_13F8;
				}
				case 163:
				{
					byte[] array33 = this.ᜈ();
					int num35 = 12;
					array33[num35] |= 32;
					num = 526;
					continue;
				}
				case 164:
				{
					byte[] array34 = this.ᜈ();
					int num36 = 1;
					array34[num36] |= 128;
					num = 173;
					continue;
				}
				case 165:
					num = 515;
					continue;
				case 166:
					num = 397;
					continue;
				case 167:
					goto IL_5295;
				case 168:
					goto IL_5A95;
				case 169:
				{
					byte[] array35 = this.ᜈ();
					int num37 = 10;
					array35[num37] |= 128;
					num = 780;
					continue;
				}
				case 170:
				{
					int num2;
					if (num2 <= 11007)
					{
						num = 733;
						continue;
					}
					goto IL_2F35;
				}
				case 171:
				{
					byte[] array36 = this.ᜈ();
					int num38 = 2;
					array36[num38] |= 16;
					num = 707;
					continue;
				}
				case 172:
					num = 170;
					continue;
				case 173:
					goto IL_5C31;
				case 174:
				{
					int num2;
					if (num2 <= 10223)
					{
						num = 745;
						continue;
					}
					goto IL_2D98;
				}
				case 175:
				{
					int num2;
					if (num2 <= 43135)
					{
						num = 553;
						continue;
					}
					goto IL_4BF6;
				}
				case 176:
					goto IL_30F2;
				case 177:
				{
					int num2;
					if (num2 >= 384)
					{
						num = 813;
						continue;
					}
					goto IL_1893;
				}
				case 178:
				{
					int num2;
					if (num2 <= 7551)
					{
						num = 59;
						continue;
					}
					goto IL_30F2;
				}
				case 179:
					goto IL_4912;
				case 180:
					goto IL_43A8;
				case 181:
					goto IL_13D0;
				case 182:
					goto IL_45EA;
				case 183:
					goto IL_29EE;
				case 184:
				{
					int num2;
					if (num2 <= 66527)
					{
						num = 111;
						continue;
					}
					goto IL_51C2;
				}
				case 185:
				{
					int num2;
					if (num2 <= 11743)
					{
						num = 666;
						continue;
					}
					goto IL_5C09;
				}
				case 186:
				{
					int num2;
					if (num2 <= 7679)
					{
						num = 702;
						continue;
					}
					goto IL_4991;
				}
				case 187:
					num = 110;
					continue;
				case 188:
				{
					int num2;
					if (num2 <= 5791)
					{
						num = 544;
						continue;
					}
					goto IL_3621;
				}
				case 189:
				{
					int num2;
					if (num2 <= 12287)
					{
						num = 90;
						continue;
					}
					goto IL_4D12;
				}
				case 190:
				{
					int num2;
					if (num2 >= 66432)
					{
						num = 485;
						continue;
					}
					goto IL_1521;
				}
				case 191:
				{
					int num2;
					if (num2 >= 13056)
					{
						num = 546;
						continue;
					}
					goto IL_4753;
				}
				case 192:
				{
					if (true)
					{
					}
					int num2;
					if (num2 >= 9728)
					{
						num = 37;
						continue;
					}
					goto IL_5C59;
				}
				case 193:
				{
					int num2;
					if (num2 <= 591)
					{
						num = 637;
						continue;
					}
					goto IL_1893;
				}
				case 194:
				{
					byte[] array37 = this.ᜈ();
					int num39 = 13;
					array37[num39] |= 64;
					num = 498;
					continue;
				}
				case 195:
				{
					byte[] array38 = this.ᜈ();
					int num40 = 12;
					array38[num40] |= 1;
					num = 449;
					continue;
				}
				case 196:
				{
					int num2;
					if (num2 >= 8448)
					{
						num = 464;
						continue;
					}
					goto IL_116C;
				}
				case 197:
					goto IL_5A42;
				case 198:
					goto IL_4306;
				case 199:
					num = 35;
					continue;
				case 200:
					goto IL_4D12;
				case 201:
					num = 453;
					continue;
				case 202:
				{
					byte[] array39 = this.ᜈ();
					int num41 = 14;
					array39[num41] |= 32;
					num = 124;
					continue;
				}
				case 203:
				{
					byte[] array40 = this.ᜈ();
					int num42 = 11;
					array40[num42] |= 8;
					num = 411;
					continue;
				}
				case 204:
					num = 491;
					continue;
				case 205:
				{
					int num2;
					if (num2 >= 74752)
					{
						num = 123;
						continue;
					}
					goto IL_56F5;
				}
				case 206:
				{
					byte[] array41 = this.ᜈ();
					int num43 = 2;
					array41[num43] |= 64;
					num = 316;
					continue;
				}
				case 207:
				{
					int num2;
					if (num2 >= 4096)
					{
						num = 389;
						continue;
					}
					goto IL_41E7;
				}
				case 208:
				{
					byte[] array42 = this.ᜈ();
					int num44 = 11;
					array42[num44] |= 128;
					num = 106;
					continue;
				}
				case 209:
				{
					int num2;
					if (num2 <= 11519)
					{
						num = 359;
						continue;
					}
					goto IL_46BF;
				}
				case 210:
					goto IL_1F5A;
				case 211:
				{
					int num2;
					if (num2 <= 12783)
					{
						num = 450;
						continue;
					}
					goto IL_31BE;
				}
				case 212:
					goto IL_2AEF;
				case 213:
					num = 804;
					continue;
				case 214:
					num = 325;
					continue;
				case 215:
				{
					if (num45 >= bytes.Length)
					{
						num = 555;
						continue;
					}
					int num2 = ((int)bytes[num45 + 1] << 8) | (int)bytes[num45];
					num = 495;
					continue;
				}
				case 216:
					num = 291;
					continue;
				case 217:
					goto IL_4147;
				case 218:
					goto IL_1C3A;
				case 219:
				{
					int num2;
					if (num2 <= 42559)
					{
						num = 642;
						continue;
					}
					goto IL_4A8E;
				}
				case 220:
				{
					byte[] array43 = this.ᜈ();
					int num46 = 13;
					array43[num46] |= 2;
					num = 301;
					continue;
				}
				case 221:
					goto IL_1027;
				case 222:
				{
					int num2;
					if (num2 <= 11775)
					{
						num = 155;
						continue;
					}
					goto IL_24DF;
				}
				case 223:
				{
					int num2;
					if (num2 <= 9279)
					{
						num = 653;
						continue;
					}
					goto IL_12B0;
				}
				case 224:
				{
					int num2;
					if (num2 <= 10623)
					{
						num = 818;
						continue;
					}
					goto IL_2507;
				}
				case 225:
					goto IL_1BEA;
				case 226:
					goto IL_58E3;
				case 227:
				{
					int num2;
					if (num2 <= 5887)
					{
						num = 706;
						continue;
					}
					goto IL_5DCC;
				}
				case 228:
				{
					byte[] array44 = this.ᜈ();
					int num47 = 15;
					array44[num47] |= 1;
					num = 282;
					continue;
				}
				case 229:
					num = 529;
					continue;
				case 230:
				{
					int num2;
					if (num2 >= 40960)
					{
						num = 760;
						continue;
					}
					goto IL_1CDD;
				}
				case 231:
				{
					int num2;
					if (num2 <= 43231)
					{
						num = 42;
						continue;
					}
					goto IL_53DD;
				}
				case 232:
				{
					int num2;
					if (num2 <= 65663)
					{
						num = 10;
						continue;
					}
					goto IL_21D0;
				}
				case 233:
				{
					byte[] array45 = this.ᜈ();
					int num48 = 7;
					array45[num48] |= 8;
					num = 477;
					continue;
				}
				case 234:
					num = 613;
					continue;
				case 235:
					num = 822;
					continue;
				case 236:
				{
					byte[] array46 = this.ᜈ();
					int num49 = 11;
					array46[num49] |= 4;
					num = 198;
					continue;
				}
				case 237:
				{
					int num2;
					if (num2 >= 1920)
					{
						num = 66;
						continue;
					}
					goto IL_1571;
				}
				case 238:
				{
					int num2;
					if (num2 <= 65999)
					{
						num = 509;
						continue;
					}
					goto IL_43A8;
				}
				case 239:
					num = 366;
					continue;
				case 240:
				{
					int num2;
					if (num2 >= 592)
					{
						num = 235;
						continue;
					}
					goto IL_34DD;
				}
				case 241:
				{
					byte[] array47 = this.ᜈ();
					int num50 = 11;
					array47[num50] |= 16;
					num = 567;
					continue;
				}
				case 242:
				{
					int num2;
					if (num2 >= 119552)
					{
						num = 400;
						continue;
					}
					goto IL_1027;
				}
				case 243:
					num = 557;
					continue;
				case 244:
				{
					byte[] array48 = this.ᜈ();
					int num51 = 5;
					array48[num51] |= 32;
					num = 468;
					continue;
				}
				case 245:
					goto IL_44F2;
				case 246:
				{
					byte[] array49 = this.ᜈ();
					int num52 = 9;
					array49[num52] |= 32;
					num = 825;
					continue;
				}
				case 247:
					goto IL_3436;
				case 248:
					goto IL_336B;
				case 249:
				{
					byte[] array50 = this.ᜈ();
					int num53 = 11;
					array50[num53] |= 64;
					num = 455;
					continue;
				}
				case 250:
					num = 583;
					continue;
				case 251:
				{
					int num2;
					if (num2 <= 40959)
					{
						num = 831;
						continue;
					}
					goto IL_11E8;
				}
				case 252:
					goto IL_1A52;
				case 253:
				{
					int num2;
					if (num2 >= 131072)
					{
						num = 423;
						continue;
					}
					goto IL_52E5;
				}
				case 254:
					num = 178;
					continue;
				case 255:
				{
					byte[] array51 = this.ᜈ();
					int num54 = 6;
					array51[num54] |= 128;
					num = 748;
					continue;
				}
				case 256:
				{
					int num2;
					if (num2 <= 66463)
					{
						num = 792;
						continue;
					}
					goto IL_1521;
				}
				case 257:
				{
					int num2;
					if (num2 >= 19968)
					{
						num = 661;
						continue;
					}
					goto IL_11E8;
				}
				case 258:
				{
					int num2;
					if (num2 >= 1536)
					{
						num = 589;
						continue;
					}
					goto IL_2976;
				}
				case 259:
				{
					byte[] array52 = this.ᜈ();
					int num55 = 11;
					array52[num55] |= 8;
					num = 181;
					continue;
				}
				case 260:
					goto IL_5C09;
				case 261:
				{
					int num2;
					if (num2 <= 65535)
					{
						num = 452;
						continue;
					}
					goto IL_43FD;
				}
				case 262:
				{
					byte[] array53 = this.ᜈ();
					int num56 = 3;
					array53[num56] |= 1;
					num = 168;
					continue;
				}
				case 263:
				{
					byte[] array54 = this.ᜈ();
					int num57 = 11;
					array54[num57] |= 32;
					num = 225;
					continue;
				}
				case 264:
					num = 371;
					continue;
				case 265:
					goto IL_3BF1;
				case 266:
				{
					int num2;
					if (num2 <= 3583)
					{
						num = 148;
						continue;
					}
					goto IL_1B9A;
				}
				case 267:
					num = 628;
					continue;
				case 268:
				{
					int num2;
					if (num2 >= 10176)
					{
						num = 601;
						continue;
					}
					goto IL_2D98;
				}
				case 269:
				{
					int num2;
					if (num2 <= 8351)
					{
						num = 459;
						continue;
					}
					goto IL_3649;
				}
				case 270:
				{
					int num2;
					if (num2 >= 3584)
					{
						num = 153;
						continue;
					}
					goto IL_5A95;
				}
				case 271:
					goto IL_542D;
				case 272:
				{
					int num2;
					if (num2 <= 5759)
					{
						num = 246;
						continue;
					}
					goto IL_20A9;
				}
				case 273:
					goto IL_2507;
				case 274:
					goto IL_1473;
				case 275:
				{
					int num2;
					if (num2 >= 6144)
					{
						num = 393;
						continue;
					}
					goto IL_4C96;
				}
				case 276:
					num = 189;
					continue;
				case 277:
				{
					int num2;
					if (num2 >= 2560)
					{
						num = 769;
						continue;
					}
					goto IL_2F85;
				}
				case 278:
				{
					byte[] array55 = this.ᜈ();
					int num58 = 5;
					array55[num58] |= 64;
					num = 625;
					continue;
				}
				case 279:
					goto IL_423E;
				case 280:
					goto IL_28AE;
				case 281:
					num = 639;
					continue;
				case 282:
					goto IL_42DE;
				case 283:
				{
					int num2;
					if (num2 <= 66047)
					{
						num = 228;
						continue;
					}
					goto IL_42DE;
				}
				case 284:
				{
					byte[] array56 = this.ᜈ();
					int num59 = 10;
					array56[num59] |= 16;
					num = 713;
					continue;
				}
				case 285:
					goto IL_1571;
				case 286:
				{
					int num2;
					if (num2 <= 12351)
					{
						num = 122;
						continue;
					}
					goto IL_1077;
				}
				case 287:
					num = 703;
					continue;
				case 288:
				{
					byte[] array57 = this.ᜈ();
					int num60 = 2;
					array57[num60] |= 4;
					num = 217;
					continue;
				}
				case 289:
				{
					int num2;
					if (num2 <= 4255)
					{
						num = 775;
						continue;
					}
					goto IL_41E7;
				}
				case 290:
					num = 347;
					continue;
				case 291:
				{
					int num2;
					if (num2 <= 879)
					{
						num = 46;
						continue;
					}
					goto IL_3D65;
				}
				case 292:
				{
					byte[] array58 = this.ᜈ();
					int num61 = 10;
					array58[num61] |= 1;
					num = 84;
					continue;
				}
				case 293:
					goto IL_2C74;
				case 294:
				{
					byte[] array59 = this.ᜈ();
					int num62 = 7;
					array59[num62] |= 8;
					num = 154;
					continue;
				}
				case 295:
				{
					int num2;
					if (num2 >= 768)
					{
						num = 216;
						continue;
					}
					goto IL_3D65;
				}
				case 296:
				{
					int num2;
					if (num2 <= 8191)
					{
						num = 410;
						continue;
					}
					goto IL_3B72;
				}
				case 297:
				{
					int num2;
					if (num2 >= 119648)
					{
						num = 77;
						continue;
					}
					goto IL_2340;
				}
				case 298:
					goto IL_1F82;
				case 299:
				{
					byte[] array60 = this.ᜈ();
					int num63 = 4;
					array60[num63] |= 16;
					num = 26;
					continue;
				}
				case 300:
					num = 329;
					continue;
				case 301:
					goto IL_5F74;
				case 302:
				{
					int num2;
					if (num2 <= 67903)
					{
						num = 442;
						continue;
					}
					goto IL_3436;
				}
				case 303:
					goto IL_3D65;
				case 304:
				{
					int num2;
					if (num2 >= 11520)
					{
						num = 819;
						continue;
					}
					goto IL_1473;
				}
				case 305:
					goto IL_38B5;
				case 306:
					goto IL_224C;
				case 307:
					goto IL_1077;
				case 308:
				{
					int num2;
					if (num2 <= 65071)
					{
						num = 705;
						continue;
					}
					goto IL_336B;
				}
				case 309:
					goto IL_352D;
				case 310:
					goto IL_3A4F;
				case 311:
					num = 75;
					continue;
				case 312:
				{
					int num2;
					if (num2 <= 10175)
					{
						num = 595;
						continue;
					}
					goto IL_2FD5;
				}
				case 313:
				{
					int num2;
					if (num2 <= 55215)
					{
						num = 809;
						continue;
					}
					goto IL_2EBD;
				}
				case 314:
				{
					int num2;
					if (num2 <= 1023)
					{
						num = 725;
						continue;
					}
					goto IL_13F8;
				}
				case 315:
					goto IL_5147;
				case 316:
					goto IL_38DD;
				case 317:
					num = 80;
					continue;
				case 318:
					num = 419;
					continue;
				case 319:
					num = 771;
					continue;
				case 320:
				{
					int num2;
					if (num2 <= 11263)
					{
						num = 848;
						continue;
					}
					goto IL_41BF;
				}
				case 321:
				{
					int num2;
					if (num2 >= 6400)
					{
						num = 698;
						continue;
					}
					goto IL_1BEA;
				}
				case 322:
				{
					int num2;
					if (num2 >= 4608)
					{
						num = 439;
						continue;
					}
					goto IL_481B;
				}
				case 323:
				{
					int num2;
					if (num2 >= 7616)
					{
						num = 140;
						continue;
					}
					goto IL_4991;
				}
				case 324:
					num = 534;
					continue;
				case 325:
				{
					int num2;
					if (num2 <= 12591)
					{
						num = 413;
						continue;
					}
					goto IL_2318;
				}
				case 326:
					goto IL_3CC1;
				case 327:
					num = 474;
					continue;
				case 328:
				{
					int num2;
					if (num2 >= 65040)
					{
						num = 142;
						continue;
					}
					goto IL_58E3;
				}
				case 329:
				{
					int num2;
					if (num2 <= 12543)
					{
						num = 841;
						continue;
					}
					goto IL_5582;
				}
				case 330:
					num = 312;
					continue;
				case 331:
				{
					int num2;
					if (num2 >= 10240)
					{
						num = 267;
						continue;
					}
					goto IL_459A;
				}
				case 332:
					goto IL_23E6;
				case 333:
				{
					byte[] array61 = this.ᜈ();
					int num64 = 4;
					array61[num64] |= 32;
					num = 540;
					continue;
				}
				case 334:
				{
					byte[] array62 = new byte[24];
					this.ᜁ(array62);
					num = 407;
					continue;
				}
				case 335:
					num = 663;
					continue;
				case 336:
					goto IL_0DBC;
				case 337:
				{
					byte[] array63 = this.ᜈ();
					int num65 = 1;
					array63[num65] |= 32;
					num = 559;
					continue;
				}
				case 338:
				{
					int num2;
					if (num2 >= 5952)
					{
						num = 134;
						continue;
					}
					goto IL_376A;
				}
				case 339:
				{
					int num2;
					if (num2 <= 6319)
					{
						num = 829;
						continue;
					}
					goto IL_4C96;
				}
				case 340:
				{
					byte[] array64 = this.ᜈ();
					int num66 = 14;
					array64[num66] |= 64;
					num = 326;
					continue;
				}
				case 341:
				{
					byte[] array65 = this.ᜈ();
					int num67 = 2;
					array65[num67] |= 1;
					num = 700;
					continue;
				}
				case 342:
					goto IL_519A;
				case 343:
					goto IL_11E8;
				case 344:
				{
					int num2;
					if (num2 >= 688)
					{
						num = 49;
						continue;
					}
					goto IL_3FD7;
				}
				case 345:
					goto IL_481B;
				case 346:
				{
					int num2;
					if (num2 >= 19904)
					{
						num = 88;
						continue;
					}
					goto IL_26C6;
				}
				case 347:
				{
					int num2;
					if (num2 <= 66383)
					{
						num = 800;
						continue;
					}
					goto IL_2C74;
				}
				case 348:
					num = 655;
					continue;
				case 349:
					goto IL_2F85;
				case 350:
				{
					int num2;
					if (num2 >= 66640)
					{
						num = 81;
						continue;
					}
					goto IL_5F74;
				}
				case 351:
				{
					int num2;
					if (num2 <= 7247)
					{
						num = 11;
						continue;
					}
					goto IL_519A;
				}
				case 352:
					goto IL_4F5C;
				case 353:
					num = 480;
					continue;
				case 354:
				{
					byte[] array66 = this.ᜈ();
					int num68 = 1;
					array66[num68] |= 2;
					num = 279;
					continue;
				}
				case 355:
					num = 405;
					continue;
				case 356:
				{
					int num2;
					if (num2 >= 9472)
					{
						num = 414;
						continue;
					}
					goto IL_29EE;
				}
				case 357:
				{
					int num2;
					if (num2 <= 9215)
					{
						num = 465;
						continue;
					}
					goto IL_472B;
				}
				case 358:
				{
					int num2;
					if (num2 >= 65136)
					{
						num = 391;
						continue;
					}
					goto IL_0DBC;
				}
				case 359:
				{
					byte[] array67 = this.ᜈ();
					int num69 = 1;
					array67[num69] |= 1;
					num = 483;
					continue;
				}
				case 360:
				{
					int num2;
					if (num2 <= 43359)
					{
						num = 202;
						continue;
					}
					goto IL_2676;
				}
				case 361:
				{
					int num2;
					if (num2 >= 8192)
					{
						num = 684;
						continue;
					}
					goto IL_27C1;
				}
				case 362:
				{
					byte[] array68 = this.ᜈ();
					int num70 = 14;
					array68[num70] |= 16;
					num = 821;
					continue;
				}
				case 363:
					num = 543;
					continue;
				case 364:
				{
					int num2;
					if (num2 >= 11904)
					{
						num = 319;
						continue;
					}
					goto IL_3025;
				}
				case 365:
					num = 370;
					continue;
				case 366:
				{
					int num2;
					if (num2 <= 119039)
					{
						num = 638;
						continue;
					}
					goto IL_30CA;
				}
				case 367:
					goto IL_19B3;
				case 368:
				{
					int num2;
					if (num2 >= 5792)
					{
						num = 566;
						continue;
					}
					goto IL_5DCC;
				}
				case 369:
					num = 19;
					continue;
				case 370:
				{
					int num2;
					if (num2 <= 13055)
					{
						num = 839;
						continue;
					}
					goto IL_4E62;
				}
				case 371:
				{
					int num2;
					if (num2 <= 7039)
					{
						num = 823;
						continue;
					}
					goto IL_4C6E;
				}
				case 372:
				{
					int num2;
					if (num2 >= 12544)
					{
						num = 214;
						continue;
					}
					goto IL_2318;
				}
				case 373:
				{
					int num2;
					if (num2 >= 11568)
					{
						num = 91;
						continue;
					}
					goto IL_149B;
				}
				case 374:
					goto IL_12B0;
				case 375:
				{
					byte[] array69 = this.ᜈ();
					int num71 = 8;
					array69[num71] |= 64;
					num = 714;
					continue;
				}
				case 376:
				{
					int num2;
					if (num2 >= 7248)
					{
						num = 499;
						continue;
					}
					goto IL_428E;
				}
				case 377:
					num = 772;
					continue;
				case 378:
				{
					byte[] array70 = this.ᜈ();
					int num72 = 1;
					array70[num72] |= 2;
					num = 632;
					continue;
				}
				case 379:
					goto IL_16BC;
				case 380:
				{
					byte[] array71 = this.ᜈ();
					int num73 = 8;
					array71[num73] |= 16;
					num = 315;
					continue;
				}
				case 381:
					num = 560;
					continue;
				case 382:
				{
					int num2;
					if (num2 <= 4991)
					{
						num = 746;
						continue;
					}
					goto IL_481B;
				}
				case 383:
				{
					int num2;
					if (num2 >= 11744)
					{
						num = 709;
						continue;
					}
					goto IL_24DF;
				}
				case 384:
					num = 708;
					continue;
				case 385:
					num = 296;
					continue;
				case 386:
				{
					int num2;
					if (num2 >= 3328)
					{
						num = 668;
						continue;
					}
					goto IL_4912;
				}
				case 387:
				{
					int num2;
					if (num2 <= 66639)
					{
						num = 169;
						continue;
					}
					goto IL_28D6;
				}
				case 388:
				{
					int num2;
					if (num2 <= 7103)
					{
						num = 78;
						continue;
					}
					goto IL_299E;
				}
				case 389:
					num = 289;
					continue;
				case 390:
					goto IL_47A3;
				case 391:
					num = 533;
					continue;
				case 392:
					num = 65;
					continue;
				case 393:
					num = 339;
					continue;
				case 394:
					goto IL_1C62;
				case 395:
				{
					int num2;
					if (num2 <= 6655)
					{
						num = 292;
						continue;
					}
					goto IL_190F;
				}
				case 396:
					goto IL_3955;
				case 397:
				{
					int num2;
					if (num2 <= 63743)
					{
						num = 144;
						continue;
					}
					goto IL_1C3A;
				}
				case 398:
				{
					int num2;
					if (num2 >= 5920)
					{
						num = 531;
						continue;
					}
					goto IL_47A3;
				}
				case 399:
				{
					byte[] array72 = this.ᜈ();
					int num74 = 13;
					array72[num74] |= 32;
					num = 221;
					continue;
				}
				case 400:
					num = 2;
					continue;
				case 401:
				{
					int num2;
					if (num2 <= 42127)
					{
						num = 157;
						continue;
					}
					goto IL_1CDD;
				}
				case 402:
					goto IL_41BF;
				case 403:
					num = 283;
					continue;
				case 404:
				{
					int num2;
					if (num2 >= 65664)
					{
						num = 581;
						continue;
					}
					goto IL_5A42;
				}
				case 405:
				{
					int num2;
					if (num2 <= 12799)
					{
						num = 806;
						continue;
					}
					goto IL_5B3D;
				}
				case 406:
				{
					int num2;
					if (num2 <= 7295)
					{
						num = 150;
						continue;
					}
					goto IL_428E;
				}
				case 407:
					goto IL_1A33;
				case 408:
					num = 712;
					continue;
				case 409:
				{
					int num2;
					if (num2 >= 12784)
					{
						num = 355;
						continue;
					}
					goto IL_5B3D;
				}
				case 410:
				{
					byte[] array73 = this.ᜈ();
					int num75 = 3;
					array73[num75] |= 64;
					num = 720;
					continue;
				}
				case 411:
					goto IL_3505;
				case 412:
					num = 590;
					continue;
				case 413:
				{
					byte[] array74 = this.ᜈ();
					int num76 = 6;
					array74[num76] |= 8;
					num = 73;
					continue;
				}
				case 414:
					num = 33;
					continue;
				case 415:
				{
					int num2;
					if (num2 <= 5023)
					{
						num = 607;
						continue;
					}
					goto IL_195F;
				}
				case 416:
				{
					int num2;
					if (num2 <= 42783)
					{
						num = 504;
						continue;
					}
					goto IL_4E12;
				}
				case 417:
					goto IL_5D7C;
				case 418:
				{
					int num2;
					if (num2 >= 7424)
					{
						num = 254;
						continue;
					}
					goto IL_30F2;
				}
				case 419:
				{
					int num2;
					if (num2 <= 9727)
					{
						num = 244;
						continue;
					}
					goto IL_5EC8;
				}
				case 420:
				{
					int num2;
					if (num2 >= 12704)
					{
						num = 596;
						continue;
					}
					goto IL_567D;
				}
				case 421:
				{
					int num2;
					if (num2 >= 42560)
					{
						num = 501;
						continue;
					}
					goto IL_183C;
				}
				case 422:
				{
					byte[] array75 = this.ᜈ();
					int num77 = 3;
					array75[num77] |= 128;
					num = 830;
					continue;
				}
				case 423:
					num = 585;
					continue;
				case 424:
				{
					int num2;
					if (num2 >= 11264)
					{
						num = 681;
						continue;
					}
					goto IL_2926;
				}
				case 425:
					num = 232;
					continue;
				case 426:
				{
					byte[] array76 = this.ᜈ();
					int num78 = 0;
					array76[num78] |= 32;
					num = 4;
					continue;
				}
				case 427:
				{
					int num2;
					if (num2 >= 66464)
					{
						num = 57;
						continue;
					}
					goto IL_51C2;
				}
				case 428:
					goto IL_4E62;
				case 429:
				{
					byte[] array77 = this.ᜈ();
					int num79 = 12;
					array77[num79] |= 16;
					num = 436;
					continue;
				}
				case 430:
				{
					int num2;
					if (num2 >= 73728)
					{
						num = 30;
						continue;
					}
					goto IL_5DA4;
				}
				case 431:
				{
					byte[] array78 = this.ᜈ();
					int num80 = 7;
					array78[num80] |= 2;
					num = 38;
					continue;
				}
				case 432:
				{
					byte[] array79 = this.ᜈ();
					int num81 = 0;
					array79[num81] |= 2;
					num = 45;
					continue;
				}
				case 433:
				{
					int num2;
					if (num2 >= 67872)
					{
						num = 695;
						continue;
					}
					goto IL_3436;
				}
				case 434:
				{
					byte[] array80 = this.ᜈ();
					int num82 = 5;
					array80[num82] |= 16;
					num = 472;
					continue;
				}
				case 435:
					goto IL_3649;
				case 436:
					goto IL_5CAD;
				case 437:
				{
					int num2;
					if (num2 <= 6623)
					{
						num = 208;
						continue;
					}
					goto IL_104F;
				}
				case 438:
					num = 716;
					continue;
				case 439:
					num = 382;
					continue;
				case 440:
				{
					int num2;
					if (num2 <= 9471)
					{
						num = 788;
						continue;
					}
					goto IL_40CF;
				}
				case 441:
				{
					int num2;
					if (num2 >= 3200)
					{
						num = 587;
						continue;
					}
					goto IL_38DD;
				}
				case 442:
				{
					byte[] array81 = this.ᜈ();
					int num83 = 15;
					array81[num83] |= 2;
					num = 247;
					continue;
				}
				case 443:
				{
					int num2;
					if (num2 >= 10496)
					{
						num = 837;
						continue;
					}
					goto IL_2507;
				}
				case 444:
				{
					byte[] array82 = this.ᜈ();
					int num84 = 10;
					array82[num84] |= 8;
					num = 210;
					continue;
				}
				case 445:
					goto IL_459A;
				case 446:
				{
					int num2;
					if (num2 >= 43520)
					{
						num = 234;
						continue;
					}
					goto IL_3CC1;
				}
				case 447:
				{
					int num2;
					if (num2 >= 5984)
					{
						num = 609;
						continue;
					}
					goto IL_4C46;
				}
				case 448:
					goto IL_40CF;
				case 449:
					goto IL_583F;
				case 450:
				{
					byte[] array83 = this.ᜈ();
					int num85 = 7;
					array83[num85] |= 32;
					num = 484;
					continue;
				}
				case 451:
				{
					int num2;
					if (num2 >= 9632)
					{
						num = 318;
						continue;
					}
					goto IL_5EC8;
				}
				case 452:
				{
					byte[] array84 = this.ᜈ();
					int num86 = 8;
					array84[num86] |= 32;
					num = 604;
					continue;
				}
				case 453:
				{
					int num2;
					if (num2 <= 2047)
					{
						num = 545;
						continue;
					}
					goto IL_23E6;
				}
				case 454:
				{
					int num2;
					if (num2 >= 65936)
					{
						num = 674;
						continue;
					}
					goto IL_43A8;
				}
				case 455:
					goto IL_2BF8;
				case 456:
					num = 219;
					continue;
				case 457:
				{
					int num2;
					if (num2 >= 6480)
					{
						num = 558;
						continue;
					}
					goto IL_2BF8;
				}
				case 458:
				{
					int num2;
					if (num2 >= 66176)
					{
						num = 324;
						continue;
					}
					goto IL_0F36;
				}
				case 459:
				{
					byte[] array85 = this.ᜈ();
					int num87 = 4;
					array85[num87] |= 1;
					num = 435;
					continue;
				}
				case 460:
					goto IL_51C2;
				case 461:
				{
					int num2;
					if (num2 >= 11648)
					{
						num = 626;
						continue;
					}
					goto IL_5C09;
				}
				case 462:
					goto IL_4E12;
				case 463:
				{
					int num2;
					if (num2 >= 1424)
					{
						num = 482;
						continue;
					}
					goto IL_4479;
				}
				case 464:
					num = 479;
					continue;
				case 465:
				{
					byte[] array86 = this.ᜈ();
					int num88 = 4;
					array86[num88] |= 128;
					num = 570;
					continue;
				}
				case 466:
					num = 209;
					continue;
				case 467:
				{
					int num2;
					if (num2 >= 64256)
					{
						num = 317;
						continue;
					}
					goto IL_352D;
				}
				case 468:
					goto IL_5EC8;
				case 469:
				{
					byte[] array87 = this.ᜈ();
					int num89 = 12;
					array87[num89] |= 8;
					num = 578;
					continue;
				}
				case 470:
				{
					byte[] array88 = this.ᜈ();
					int num90 = 8;
					array88[num90] |= 2;
					num = 226;
					continue;
				}
				case 471:
					goto IL_5DCC;
				case 472:
					goto IL_42B6;
				case 473:
				{
					int num2;
					if (num2 <= 74879)
					{
						num = 74;
						continue;
					}
					goto IL_56F5;
				}
				case 474:
				{
					int num2;
					if (num2 <= 2815)
					{
						num = 288;
						continue;
					}
					goto IL_4147;
				}
				case 475:
				{
					int num2;
					if (num2 >= 7040)
					{
						num = 693;
						continue;
					}
					goto IL_299E;
				}
				case 476:
					goto IL_5B3D;
				case 477:
					goto IL_3146;
				case 478:
					num = 742;
					continue;
				case 479:
				{
					int num2;
					if (num2 <= 8527)
					{
						num = 616;
						continue;
					}
					goto IL_116C;
				}
				case 480:
				{
					int num2;
					if (num2 <= 65519)
					{
						num = 380;
						continue;
					}
					goto IL_5147;
				}
				case 481:
				{
					int num2;
					if (num2 <= 66687)
					{
						num = 220;
						continue;
					}
					goto IL_5F74;
				}
				case 482:
					num = 18;
					continue;
				case 483:
					goto IL_46BF;
				case 484:
					goto IL_31BE;
				case 485:
					num = 256;
					continue;
				case 486:
					num = 314;
					continue;
				case 487:
				{
					int num2;
					if (num2 <= 8447)
					{
						num = 7;
						continue;
					}
					goto IL_3671;
				}
				case 488:
				{
					int num2;
					if (num2 <= 119679)
					{
						num = 40;
						continue;
					}
					goto IL_2340;
				}
				case 489:
				{
					int num2;
					if (num2 <= 3839)
					{
						num = 717;
						continue;
					}
					goto IL_5DF4;
				}
				case 490:
				{
					int num2;
					if (num2 >= 2688)
					{
						num = 327;
						continue;
					}
					goto IL_4147;
				}
				case 491:
				{
					int num2;
					if (num2 <= 1279)
					{
						num = 64;
						continue;
					}
					goto IL_28AE;
				}
				case 492:
				{
					int num2;
					if (num2 >= 4992)
					{
						num = 753;
						continue;
					}
					goto IL_195F;
				}
				case 493:
				{
					int num2;
					if (num2 >= 8528)
					{
						num = 392;
						continue;
					}
					goto IL_3215;
				}
				case 494:
				{
					int num2;
					if (num2 >= 9984)
					{
						num = 330;
						continue;
					}
					goto IL_2FD5;
				}
				case 495:
				{
					int num2;
					if (num2 >= 0)
					{
						num = 22;
						continue;
					}
					goto IL_5F4C;
				}
				case 496:
				{
					int num2;
					if (num2 >= 43264)
					{
						num = 675;
						continue;
					}
					goto IL_3581;
				}
				case 497:
				{
					int num2;
					if (num2 <= 127)
					{
						num = 565;
						continue;
					}
					goto IL_5F4C;
				}
				case 498:
					goto IL_5DA4;
				case 499:
					num = 406;
					continue;
				case 500:
				{
					int num2;
					if (num2 <= 12447)
					{
						num = 133;
						continue;
					}
					goto IL_16BC;
				}
				case 501:
					num = 522;
					continue;
				case 502:
					goto IL_2B17;
				case 503:
				{
					int num2;
					if (num2 <= 1423)
					{
						num = 689;
						continue;
					}
					goto IL_252F;
				}
				case 504:
				{
					byte[] array89 = this.ᜈ();
					int num91 = 0;
					array89[num91] |= 32;
					num = 462;
					continue;
				}
				case 505:
				{
					int num2;
					if (num2 >= 13312)
					{
						num = 729;
						continue;
					}
					goto IL_19B3;
				}
				case 506:
					goto IL_4CBE;
				case 507:
				{
					byte[] array90 = this.ᜈ();
					int num92 = 3;
					array90[num92] |= 32;
					num = 784;
					continue;
				}
				case 508:
				{
					int num2;
					if (num2 >= 8960)
					{
						num = 801;
						continue;
					}
					goto IL_472B;
				}
				case 509:
				{
					byte[] array91 = this.ᜈ();
					int num93 = 14;
					array91[num93] |= 128;
					num = 180;
					continue;
				}
				case 510:
				{
					int num2;
					if (num2 >= 11360)
					{
						num = 794;
						continue;
					}
					goto IL_1380;
				}
				case 511:
					goto IL_24DF;
				case 512:
				{
					byte[] array92 = this.ᜈ();
					int num94 = 7;
					array92[num94] |= 8;
					num = 597;
					continue;
				}
				case 513:
					goto IL_4A8E;
				case 514:
					goto IL_4FAC;
				case 515:
				{
					int num2;
					if (num2 <= 65855)
					{
						num = 163;
						continue;
					}
					goto IL_449E;
				}
				case 516:
				{
					int num2;
					if (num2 <= 195103)
					{
						num = 761;
						continue;
					}
					goto IL_3BF1;
				}
				case 517:
					goto IL_2FD5;
				case 518:
					num = 814;
					continue;
				case 519:
					num = 50;
					continue;
				case 520:
					num = 500;
					continue;
				case 521:
					num = 313;
					continue;
				case 522:
				{
					int num2;
					if (num2 <= 42655)
					{
						num = 378;
						continue;
					}
					goto IL_183C;
				}
				case 523:
				{
					byte[] array93 = this.ᜈ();
					int num95 = 12;
					array93[num95] |= 4;
					num = 791;
					continue;
				}
				case 524:
				{
					int num2;
					if (num2 <= 66735)
					{
						num = 648;
						continue;
					}
					goto IL_4697;
				}
				case 525:
				{
					int num2;
					if (num2 >= 119808)
					{
						num = 696;
						continue;
					}
					goto IL_3E55;
				}
				case 526:
					goto IL_449E;
				case 527:
					num = 272;
					continue;
				case 528:
				{
					int num2;
					if (num2 <= 3071)
					{
						num = 171;
						continue;
					}
					goto IL_5CD5;
				}
				case 529:
				{
					int num2;
					if (num2 <= 65135)
					{
						num = 24;
						continue;
					}
					goto IL_2AEF;
				}
				case 530:
				{
					byte[] array94 = this.ᜈ();
					int num96 = 3;
					array94[num96] |= 32;
					num = 17;
					continue;
				}
				case 531:
					num = 28;
					continue;
				case 532:
					goto IL_2886;
				case 533:
				{
					int num2;
					if (num2 <= 65279)
					{
						num = 52;
						continue;
					}
					goto IL_0DBC;
				}
				case 534:
				{
					int num2;
					if (num2 <= 66207)
					{
						num = 39;
						continue;
					}
					goto IL_0F36;
				}
				case 535:
				{
					byte[] array95 = this.ᜈ();
					int num97 = 4;
					array95[num97] |= 32;
					num = 62;
					continue;
				}
				case 536:
				{
					int num2;
					if (num2 >= 119296)
					{
						num = 757;
						continue;
					}
					goto IL_4FAC;
				}
				case 537:
				{
					int num2;
					if (num2 <= 11391)
					{
						num = 530;
						continue;
					}
					goto IL_1380;
				}
				case 538:
				{
					int num2;
					if (num2 <= 3327)
					{
						num = 206;
						continue;
					}
					goto IL_38DD;
				}
				case 539:
				{
					byte[] array96 = this.ᜈ();
					int num98 = 11;
					array96[num98] |= 2;
					num = 76;
					continue;
				}
				case 540:
					goto IL_36EE;
				case 541:
				{
					int num2;
					if (num2 >= 4352)
					{
						num = 412;
						continue;
					}
					goto IL_56A5;
				}
				case 542:
				{
					int num2;
					if (num2 >= 194560)
					{
						num = 847;
						continue;
					}
					goto IL_3BF1;
				}
				case 543:
				{
					int num2;
					if (num2 <= 9631)
					{
						num = 434;
						continue;
					}
					goto IL_42B6;
				}
				case 544:
				{
					byte[] array97 = this.ᜈ();
					int num99 = 9;
					array97[num99] |= 64;
					num = 592;
					continue;
				}
				case 545:
				{
					byte[] array98 = this.ᜈ();
					int num100 = 1;
					array98[num100] |= 64;
					num = 332;
					continue;
				}
				case 546:
					num = 43;
					continue;
				case 547:
				{
					int num2;
					if (num2 <= 43311)
					{
						num = 362;
						continue;
					}
					goto IL_3581;
				}
				case 548:
				{
					byte[] array99 = this.ᜈ();
					int num101 = 5;
					array99[num101] |= 8;
					num = 183;
					continue;
				}
				case 549:
				{
					int num2;
					if (num2 >= 1984)
					{
						num = 201;
						continue;
					}
					goto IL_23E6;
				}
				case 550:
					num = 61;
					continue;
				case 551:
					num = 211;
					continue;
				case 552:
				{
					byte[] array100 = this.ᜈ();
					int num102 = 8;
					array100[num102] |= 2;
					num = 608;
					continue;
				}
				case 553:
				{
					byte[] array101 = this.ᜈ();
					int num103 = 6;
					array101[num103] |= 32;
					num = 159;
					continue;
				}
				case 554:
					num = 781;
					continue;
				case 555:
					return;
				case 556:
				{
					byte[] array102 = this.ᜈ();
					int num104 = 10;
					array102[num104] |= 32;
					num = 394;
					continue;
				}
				case 557:
				{
					int num2;
					if (num2 <= 4351)
					{
						num = 701;
						continue;
					}
					goto IL_4B56;
				}
				case 558:
					num = 86;
					continue;
				case 559:
					goto IL_2976;
				case 560:
				{
					int num2;
					if (num2 <= 7615)
					{
						num = 690;
						continue;
					}
					goto IL_3955;
				}
				case 561:
					goto IL_2340;
				case 562:
				{
					int num2;
					if (num2 >= 10624)
					{
						num = 281;
						continue;
					}
					goto IL_44F2;
				}
				case 563:
					goto IL_5F4C;
				case 564:
					num = 269;
					continue;
				case 565:
				{
					byte[] array103 = this.ᜈ();
					int num105 = 0;
					array103[num105] |= 1;
					num = 563;
					continue;
				}
				case 566:
					num = 227;
					continue;
				case 567:
					goto IL_1B46;
				case 568:
				{
					int num2;
					if (num2 >= 8704)
					{
						num = 384;
						continue;
					}
					goto IL_1260;
				}
				case 569:
					goto IL_195F;
				case 570:
					goto IL_472B;
				case 571:
				{
					int num2;
					if (num2 <= 1983)
					{
						num = 636;
						continue;
					}
					goto IL_1571;
				}
				case 572:
					num = 188;
					continue;
				case 573:
				{
					int num2;
					if (num2 >= 67584)
					{
						num = 777;
						continue;
					}
					goto IL_4F5C;
				}
				case 574:
				{
					byte[] array104 = this.ᜈ();
					int num106 = 6;
					array104[num106] |= 16;
					num = 87;
					continue;
				}
				case 575:
				{
					int num2;
					if (num2 >= 6656)
					{
						num = 711;
						continue;
					}
					goto IL_583F;
				}
				case 576:
					goto IL_2D98;
				case 577:
				{
					byte[] array105 = this.ᜈ();
					int num107 = 15;
					array105[num107] |= 2;
					num = 532;
					continue;
				}
				case 578:
					goto IL_26C6;
				case 579:
					num = 773;
					continue;
				case 580:
					goto IL_3DB5;
				case 581:
					num = 658;
					continue;
				case 582:
				{
					int num2;
					if (num2 >= 6528)
					{
						num = 807;
						continue;
					}
					goto IL_104F;
				}
				case 583:
				{
					int num2;
					if (num2 <= 12703)
					{
						num = 233;
						continue;
					}
					goto IL_3146;
				}
				case 584:
				{
					int num2;
					if (num2 >= 65520)
					{
						num = 640;
						continue;
					}
					goto IL_43FD;
				}
				case 585:
				{
					int num2;
					if (num2 <= 173791)
					{
						num = 512;
						continue;
					}
					goto IL_52E5;
				}
				case 586:
					num = 719;
					continue;
				case 587:
					num = 538;
					continue;
				case 588:
				{
					byte[] array106 = this.ᜈ();
					int num108 = 0;
					array106[num108] |= 4;
					num = 182;
					continue;
				}
				case 589:
					num = 670;
					continue;
				case 590:
				{
					int num2;
					if (num2 <= 4607)
					{
						num = 779;
						continue;
					}
					goto IL_56A5;
				}
				case 591:
					num = 799;
					continue;
				case 592:
					goto IL_3621;
				case 593:
				{
					int num2;
					if (num2 >= 66352)
					{
						num = 290;
						continue;
					}
					goto IL_2C74;
				}
				case 594:
				{
					int num2;
					if (num2 >= 12800)
					{
						num = 365;
						continue;
					}
					goto IL_4E62;
				}
				case 595:
				{
					byte[] array107 = this.ᜈ();
					int num109 = 5;
					array107[num109] |= 128;
					num = 517;
					continue;
				}
				case 596:
					num = 795;
					continue;
				case 597:
					goto IL_52E5;
				case 598:
				{
					int num2;
					if (num2 <= 9311)
					{
						num = 783;
						continue;
					}
					goto IL_1F82;
				}
				case 599:
				{
					int num2;
					if (num2 >= 11776)
					{
						num = 128;
						continue;
					}
					goto IL_3DB5;
				}
				case 600:
				{
					int num2;
					if (num2 <= 6479)
					{
						num = 263;
						continue;
					}
					goto IL_1BEA;
				}
				case 601:
					num = 174;
					continue;
				case 602:
				{
					byte[] array108 = this.ᜈ();
					int num110 = 7;
					array108[num110] |= 64;
					num = 252;
					continue;
				}
				case 603:
				{
					int num2;
					if (num2 <= 66271)
					{
						num = 577;
						continue;
					}
					goto IL_2886;
				}
				case 604:
					goto IL_43FD;
				case 605:
					num = 14;
					continue;
				case 606:
				{
					byte[] array109 = this.ᜈ();
					int num111 = 7;
					array109[num111] |= 8;
					num = 29;
					continue;
				}
				case 607:
				{
					byte[] array110 = this.ᜈ();
					int num112 = 9;
					array110[num112] |= 8;
					num = 569;
					continue;
				}
				case 608:
					goto IL_3F27;
				case 609:
					num = 56;
					continue;
				case 610:
				{
					int num2;
					if (num2 >= 43136)
					{
						num = 103;
						continue;
					}
					goto IL_53DD;
				}
				case 611:
				{
					int num2;
					if (num2 >= 12288)
					{
						num = 704;
						continue;
					}
					goto IL_1077;
				}
				case 612:
				{
					int num2;
					if (num2 >= 64336)
					{
						num = 579;
						continue;
					}
					goto IL_1A52;
				}
				case 613:
				{
					int num2;
					if (num2 <= 43615)
					{
						num = 340;
						continue;
					}
					goto IL_3CC1;
				}
				case 614:
				{
					int num2;
					if (num2 >= 5024)
					{
						num = 187;
						continue;
					}
					goto IL_45C2;
				}
				case 615:
					num = 416;
					continue;
				case 616:
				{
					byte[] array111 = this.ᜈ();
					int num113 = 4;
					array111[num113] |= 8;
					num = 13;
					continue;
				}
				case 617:
				{
					int num2;
					if (num2 <= 11647)
					{
						num = 523;
						continue;
					}
					goto IL_149B;
				}
				case 618:
				{
					int num2;
					if (num2 <= 19903)
					{
						num = 811;
						continue;
					}
					goto IL_19B3;
				}
				case 619:
				{
					byte[] array112 = this.ᜈ();
					int num114 = 13;
					array112[num114] |= 8;
					num = 352;
					continue;
				}
				case 620:
				{
					int num2;
					if (num2 >= 5760)
					{
						num = 572;
						continue;
					}
					goto IL_3621;
				}
				case 621:
				{
					int num2;
					if (num2 >= 118784)
					{
						num = 239;
						continue;
					}
					goto IL_30CA;
				}
				case 622:
				{
					int num2;
					if (num2 >= 12032)
					{
						num = 0;
						continue;
					}
					goto IL_2BD0;
				}
				case 623:
				{
					byte[] array113 = this.ᜈ();
					int num115 = 7;
					array113[num115] |= 32;
					num = 305;
					continue;
				}
				case 624:
				{
					int num2;
					if (num2 >= 6912)
					{
						num = 264;
						continue;
					}
					goto IL_4C6E;
				}
				case 625:
					goto IL_5C59;
				case 626:
					num = 185;
					continue;
				case 627:
					goto IL_4C6E;
				case 628:
				{
					int num2;
					if (num2 <= 10495)
					{
						num = 680;
						continue;
					}
					goto IL_459A;
				}
				case 629:
				{
					int num2;
					if (num2 >= 1044480)
					{
						num = 586;
						continue;
					}
					goto IL_4306;
				}
				case 630:
					num = 440;
					continue;
				case 631:
				{
					int num2;
					if (num2 >= 3840)
					{
						num = 835;
						continue;
					}
					goto IL_1D8A;
				}
				case 632:
					goto IL_183C;
				case 633:
				{
					int num2;
					if (num2 >= 1048576)
					{
						num = 665;
						continue;
					}
					goto IL_5295;
				}
				case 634:
					num = 524;
					continue;
				case 635:
				{
					int num2;
					if (num2 >= 3712)
					{
						num = 735;
						continue;
					}
					goto IL_5DF4;
				}
				case 636:
				{
					byte[] array114 = this.ᜈ();
					int num116 = 9;
					array114[num116] |= 1;
					num = 285;
					continue;
				}
				case 637:
				{
					byte[] array115 = this.ᜈ();
					int num117 = 0;
					array115[num117] |= 8;
					num = 100;
					continue;
				}
				case 638:
				{
					byte[] array116 = this.ᜈ();
					int num118 = 11;
					array116[num118] |= 1;
					num = 749;
					continue;
				}
				case 639:
				{
					int num2;
					if (num2 <= 10751)
					{
						num = 664;
						continue;
					}
					goto IL_44F2;
				}
				case 640:
					num = 261;
					continue;
				case 641:
					num = 603;
					continue;
				case 642:
				{
					byte[] array117 = this.ᜈ();
					int num119 = 1;
					array117[num119] |= 16;
					num = 513;
					continue;
				}
				case 643:
				{
					byte[] array118 = this.ᜈ();
					int num120 = 15;
					array118[num120] |= 4;
					num = 692;
					continue;
				}
				case 644:
				{
					int num2;
					if (num2 >= 10224)
					{
						num = 34;
						continue;
					}
					goto IL_36EE;
				}
				case 645:
					goto IL_1549;
				case 646:
				{
					int num2;
					if (num2 <= 3711)
					{
						num = 262;
						continue;
					}
					goto IL_5A95;
				}
				case 647:
				{
					int num2;
					if (num2 >= 126976)
					{
						num = 60;
						continue;
					}
					goto IL_294E;
				}
				case 648:
				{
					byte[] array119 = this.ᜈ();
					int num121 = 13;
					array119[num121] |= 4;
					num = 89;
					continue;
				}
				case 649:
					goto IL_1E8B;
				case 650:
				{
					byte[] array120 = this.ᜈ();
					int num122 = 11;
					array120[num122] |= 1;
					num = 417;
					continue;
				}
				case 651:
				{
					int num2;
					if (num2 >= 127024)
					{
						num = 377;
						continue;
					}
					goto IL_2B17;
				}
				case 652:
					num = 762;
					continue;
				case 653:
				{
					byte[] array121 = this.ᜈ();
					int num123 = 5;
					array121[num123] |= 1;
					num = 374;
					continue;
				}
				case 654:
					goto IL_4B56;
				case 655:
				{
					int num2;
					if (num2 <= 2559)
					{
						num = 341;
						continue;
					}
					goto IL_13A8;
				}
				case 656:
				{
					int num2;
					if (num2 >= 5120)
					{
						num = 527;
						continue;
					}
					goto IL_20A9;
				}
				case 657:
				{
					byte[] array122 = this.ᜈ();
					int num124 = 8;
					array122[num124] |= 128;
					num = 271;
					continue;
				}
				case 658:
				{
					int num2;
					if (num2 <= 65791)
					{
						num = 660;
						continue;
					}
					goto IL_5A42;
				}
				case 659:
					num = 850;
					continue;
				case 660:
				{
					byte[] array123 = this.ᜈ();
					int num125 = 12;
					array123[num125] |= 32;
					num = 197;
					continue;
				}
				case 661:
					num = 251;
					continue;
				case 662:
				{
					byte[] array124 = this.ᜈ();
					int num126 = 4;
					array124[num126] |= 2;
					num = 306;
					continue;
				}
				case 663:
				{
					int num2;
					if (num2 <= 12687)
					{
						num = 574;
						continue;
					}
					goto IL_1A7A;
				}
				case 664:
				{
					byte[] array125 = this.ᜈ();
					int num127 = 4;
					array125[num127] |= 64;
					num = 245;
					continue;
				}
				case 665:
					num = 677;
					continue;
				case 666:
				{
					byte[] array126 = this.ᜈ();
					int num128 = 9;
					array126[num128] |= 8;
					num = 260;
					continue;
				}
				case 667:
					num = 487;
					continue;
				case 668:
					num = 796;
					continue;
				case 669:
				{
					int num2;
					if (num2 >= 63744)
					{
						num = 115;
						continue;
					}
					goto IL_38B5;
				}
				case 670:
				{
					int num2;
					if (num2 <= 1791)
					{
						num = 337;
						continue;
					}
					goto IL_2976;
				}
				case 671:
				{
					byte[] array127 = this.ᜈ();
					int num129 = 13;
					array127[num129] |= 16;
					num = 728;
					continue;
				}
				case 672:
				{
					int num2;
					if (num2 >= 55296)
					{
						num = 152;
						continue;
					}
					goto IL_4B2E;
				}
				case 673:
				{
					int num2;
					if (num2 <= 67871)
					{
						num = 798;
						continue;
					}
					goto IL_33BB;
				}
				case 674:
					num = 238;
					continue;
				case 675:
					num = 547;
					continue;
				case 676:
				{
					int num2;
					if (num2 <= 65055)
					{
						num = 470;
						continue;
					}
					goto IL_58E3;
				}
				case 677:
				{
					int num2;
					if (num2 <= 1114109)
					{
						num = 93;
						continue;
					}
					goto IL_5295;
				}
				case 678:
					num = 175;
					continue;
				case 679:
				{
					int num2;
					if (num2 <= 8303)
					{
						num = 422;
						continue;
					}
					goto IL_27C1;
				}
				case 680:
				{
					byte[] array128 = this.ᜈ();
					int num130 = 10;
					array128[num130] |= 4;
					num = 445;
					continue;
				}
				case 681:
					num = 774;
					continue;
				case 682:
				{
					int num2;
					if (num2 >= 68096)
					{
						num = 652;
						continue;
					}
					goto IL_3905;
				}
				case 683:
				{
					int num2;
					if (num2 >= 9600)
					{
						num = 363;
						continue;
					}
					goto IL_42B6;
				}
				case 684:
					num = 679;
					continue;
				case 685:
				{
					byte[] array129 = this.ᜈ();
					int num131 = 10;
					array129[num131] |= 16;
					num = 390;
					continue;
				}
				case 686:
				{
					byte[] array130 = this.ᜈ();
					int num132 = 12;
					array130[num132] |= 64;
					num = 737;
					continue;
				}
				case 687:
				{
					int num2;
					if (num2 <= 2687)
					{
						num = 23;
						continue;
					}
					goto IL_2F85;
				}
				case 688:
					num = 92;
					continue;
				case 689:
				{
					byte[] array131 = this.ᜈ();
					int num133 = 1;
					array131[num133] |= 4;
					num = 786;
					continue;
				}
				case 690:
				{
					byte[] array132 = this.ᜈ();
					int num134 = 0;
					array132[num134] |= 16;
					num = 396;
					continue;
				}
				case 691:
					num = 395;
					continue;
				case 692:
					goto IL_294E;
				case 693:
					num = 388;
					continue;
				case 694:
				{
					byte[] array133 = this.ᜈ();
					int num135 = 1;
					array133[num135] |= 32;
					num = 121;
					continue;
				}
				case 695:
					num = 302;
					continue;
				case 696:
					num = 812;
					continue;
				case 697:
				{
					int num2;
					if (num2 >= 65280)
					{
						num = 353;
						continue;
					}
					goto IL_5147;
				}
				case 698:
					num = 600;
					continue;
				case 699:
				{
					int num2;
					if (num2 >= 11392)
					{
						num = 466;
						continue;
					}
					goto IL_46BF;
				}
				case 700:
					goto IL_13A8;
				case 701:
				{
					byte[] array134 = this.ᜈ();
					int num136 = 3;
					array134[num136] |= 4;
					num = 654;
					continue;
				}
				case 702:
				{
					byte[] array135 = this.ᜈ();
					int num137 = 0;
					array135[num137] |= 64;
					num = 160;
					continue;
				}
				case 703:
				{
					int num2;
					if (num2 <= 2431)
					{
						num = 164;
						continue;
					}
					goto IL_5C31;
				}
				case 704:
					num = 286;
					continue;
				case 705:
				{
					byte[] array136 = this.ᜈ();
					int num138 = 8;
					array136[num138] |= 1;
					num = 248;
					continue;
				}
				case 706:
				{
					byte[] array137 = this.ᜈ();
					int num139 = 9;
					array137[num139] |= 128;
					num = 471;
					continue;
				}
				case 707:
					goto IL_5CD5;
				case 708:
				{
					int num2;
					if (num2 <= 8959)
					{
						num = 130;
						continue;
					}
					goto IL_1260;
				}
				case 709:
					num = 222;
					continue;
				case 710:
					goto IL_2EBD;
				case 711:
					num = 734;
					continue;
				case 712:
				{
					int num2;
					if (num2 <= 6143)
					{
						num = 118;
						continue;
					}
					goto IL_1E8B;
				}
				case 713:
					goto IL_4EB5;
				case 714:
					goto IL_1D8A;
				case 715:
					num = 598;
					continue;
				case 716:
				{
					int num2;
					if (num2 <= 8703)
					{
						num = 535;
						continue;
					}
					goto IL_5CFD;
				}
				case 717:
				{
					byte[] array138 = this.ᜈ();
					int num140 = 3;
					array138[num140] |= 2;
					num = 789;
					continue;
				}
				case 718:
				{
					byte[] array139 = this.ᜈ();
					int num141 = 10;
					array139[num141] |= 16;
					num = 778;
					continue;
				}
				case 719:
				{
					int num2;
					if (num2 <= 1048573)
					{
						num = 236;
						continue;
					}
					goto IL_4306;
				}
				case 720:
					goto IL_3B72;
				case 721:
					num = 125;
					continue;
				case 722:
				{
					byte[] array140 = this.ᜈ();
					int num142 = 9;
					array140[num142] |= 16;
					num = 31;
					continue;
				}
				case 723:
				{
					int num2;
					if (num2 <= 5983)
					{
						num = 718;
						continue;
					}
					goto IL_376A;
				}
				case 724:
					num = 836;
					continue;
				case 725:
				{
					byte[] array141 = this.ᜈ();
					int num143 = 0;
					array141[num143] |= 128;
					num = 754;
					continue;
				}
				case 726:
				{
					int num2;
					if (num2 >= 119040)
					{
						num = 213;
						continue;
					}
					goto IL_5D7C;
				}
				case 727:
					goto IL_5582;
				case 728:
					goto IL_3905;
				case 729:
					num = 618;
					continue;
				case 730:
				{
					byte[] array142 = this.ᜈ();
					int num144 = 6;
					array142[num144] |= 8;
					num = 127;
					continue;
				}
				case 731:
				{
					byte[] array143 = this.ᜈ();
					int num145 = 1;
					array143[num145] |= 8;
					num = 3;
					continue;
				}
				case 732:
				{
					int num2;
					if (num2 >= 67840)
					{
						num = 793;
						continue;
					}
					goto IL_33BB;
				}
				case 733:
				{
					byte[] array144 = this.ᜈ();
					int num146 = 4;
					array144[num146] |= 64;
					num = 20;
					continue;
				}
				case 734:
				{
					int num2;
					if (num2 <= 6687)
					{
						num = 195;
						continue;
					}
					goto IL_583F;
				}
				case 735:
					num = 489;
					continue;
				case 736:
				{
					int num2;
					if (num2 >= 65792)
					{
						num = 165;
						continue;
					}
					goto IL_449E;
				}
				case 737:
					goto IL_4D66;
				case 738:
				{
					int num2;
					if (num2 <= 64255)
					{
						num = 623;
						continue;
					}
					goto IL_38B5;
				}
				case 739:
				{
					byte[] array145 = this.ᜈ();
					int num147 = 12;
					array145[num147] |= 2;
					num = 129;
					continue;
				}
				case 740:
				{
					byte[] array146 = this.ᜈ();
					int num148 = 3;
					array146[num148] |= 128;
					num = 580;
					continue;
				}
				case 741:
				{
					int num2;
					if (num2 <= 57343)
					{
						num = 431;
						continue;
					}
					goto IL_4B2E;
				}
				case 742:
				{
					int num2;
					if (num2 <= 65935)
					{
						num = 686;
						continue;
					}
					goto IL_4D66;
				}
				case 743:
				{
					int num2;
					if (num2 <= 19967)
					{
						num = 469;
						continue;
					}
					goto IL_26C6;
				}
				case 744:
				{
					byte[] array147 = this.ᜈ();
					int num149 = 11;
					array147[num149] |= 1;
					num = 514;
					continue;
				}
				case 745:
				{
					byte[] array148 = this.ᜈ();
					int num150 = 4;
					array148[num150] |= 64;
					num = 576;
					continue;
				}
				case 746:
				{
					byte[] array149 = this.ᜈ();
					int num151 = 9;
					array149[num151] |= 8;
					num = 345;
					continue;
				}
				case 747:
					goto IL_428E;
				case 748:
					goto IL_4753;
				case 749:
					goto IL_30CA;
				case 750:
					num = 16;
					continue;
				case 751:
					goto IL_1521;
				case 752:
				{
					int num2;
					if (num2 >= 66560)
					{
						num = 109;
						continue;
					}
					goto IL_28D6;
				}
				case 753:
					num = 415;
					continue;
				case 754:
					goto IL_13F8;
				case 755:
					num = 308;
					continue;
				case 756:
					goto IL_56A5;
				case 757:
					num = 138;
					continue;
				case 758:
					goto IL_432E;
				case 759:
					goto IL_41E7;
				case 760:
					num = 401;
					continue;
				case 761:
				{
					byte[] array150 = this.ᜈ();
					int num152 = 7;
					array150[num152] |= 32;
					num = 265;
					continue;
				}
				case 762:
				{
					int num2;
					if (num2 <= 68191)
					{
						num = 671;
						continue;
					}
					goto IL_3905;
				}
				case 763:
				{
					int num2;
					if (num2 <= 383)
					{
						num = 588;
						continue;
					}
					goto IL_45EA;
				}
				case 764:
				{
					int num2;
					if (num2 >= 7680)
					{
						num = 605;
						continue;
					}
					goto IL_40F7;
				}
				case 765:
				{
					int num2;
					if (num2 >= 65104)
					{
						num = 229;
						continue;
					}
					goto IL_2AEF;
				}
				case 766:
					goto IL_1B9A;
				case 768:
				{
					int num2;
					if (num2 <= 3199)
					{
						num = 54;
						continue;
					}
					goto IL_1549;
				}
				case 769:
					num = 687;
					continue;
				case 770:
				{
					int num2;
					if (num2 >= 43072)
					{
						num = 678;
						continue;
					}
					goto IL_4BF6;
				}
				case 771:
				{
					int num2;
					if (num2 <= 12031)
					{
						num = 606;
						continue;
					}
					goto IL_3025;
				}
				case 772:
				{
					int num2;
					if (num2 <= 127135)
					{
						num = 104;
						continue;
					}
					goto IL_2B17;
				}
				case 773:
				{
					int num2;
					if (num2 <= 65023)
					{
						num = 602;
						continue;
					}
					goto IL_1A52;
				}
				case 774:
				{
					int num2;
					if (num2 <= 11359)
					{
						num = 739;
						continue;
					}
					goto IL_2926;
				}
				case 775:
				{
					byte[] array151 = this.ᜈ();
					int num153 = 9;
					array151[num153] |= 4;
					num = 759;
					continue;
				}
				case 776:
					goto IL_1260;
				case 777:
					num = 71;
					continue;
				case 778:
					goto IL_376A;
				case 779:
				{
					byte[] array152 = this.ᜈ();
					int num154 = 3;
					array152[num154] |= 16;
					num = 756;
					continue;
				}
				case 780:
					goto IL_28D6;
				case 781:
				{
					int num2;
					if (num2 <= 1871)
					{
						num = 657;
						continue;
					}
					goto IL_542D;
				}
				case 782:
				{
					int num2;
					if (num2 >= 66688)
					{
						num = 634;
						continue;
					}
					goto IL_4697;
				}
				case 783:
				{
					byte[] array153 = this.ᜈ();
					int num155 = 5;
					array153[num155] |= 2;
					num = 298;
					continue;
				}
				case 784:
					goto IL_40F7;
				case 785:
				{
					int num2;
					if (num2 >= 11008)
					{
						num = 143;
						continue;
					}
					goto IL_41BF;
				}
				case 786:
					goto IL_252F;
				case 787:
				{
					int num2;
					if (num2 >= 66208)
					{
						num = 641;
						continue;
					}
					goto IL_2886;
				}
				case 788:
				{
					byte[] array154 = this.ᜈ();
					int num156 = 5;
					array154[num156] |= 4;
					num = 448;
					continue;
				}
				case 789:
					goto IL_5DF4;
				case 790:
				{
					int num2;
					if (num2 <= 10239)
					{
						num = 333;
						continue;
					}
					goto IL_36EE;
				}
				case 791:
					goto IL_149B;
				case 792:
				{
					byte[] array155 = this.ᜈ();
					int num157 = 12;
					array155[num157] |= 128;
					num = 751;
					continue;
				}
				case 793:
					num = 673;
					continue;
				case 794:
					num = 537;
					continue;
				case 795:
				{
					int num2;
					if (num2 <= 12735)
					{
						num = 730;
						continue;
					}
					goto IL_567D;
				}
				case 796:
				{
					int num2;
					if (num2 <= 3455)
					{
						num = 79;
						continue;
					}
					goto IL_4912;
				}
				case 797:
				{
					int num2;
					if (num2 >= 2816)
					{
						num = 721;
						continue;
					}
					goto IL_4CBE;
				}
				case 798:
				{
					byte[] array156 = this.ᜈ();
					int num158 = 7;
					array156[num158] |= 4;
					num = 97;
					continue;
				}
				case 799:
				{
					int num2;
					if (num2 <= 917999)
					{
						num = 259;
						continue;
					}
					goto IL_13D0;
				}
				case 800:
				{
					byte[] array157 = this.ᜈ();
					int num159 = 10;
					array157[num159] |= 64;
					num = 293;
					continue;
				}
				case 801:
					num = 357;
					continue;
				case 802:
				{
					byte[] array158 = this.ᜈ();
					int num160 = 2;
					array158[num160] |= 8;
					num = 506;
					continue;
				}
				case 803:
				{
					int num2;
					if (num2 >= 42752)
					{
						num = 615;
						continue;
					}
					goto IL_4E12;
				}
				case 804:
				{
					int num2;
					if (num2 <= 119295)
					{
						num = 650;
						continue;
					}
					goto IL_5D7C;
				}
				case 805:
				{
					int num2;
					if (num2 >= 12688)
					{
						num = 250;
						continue;
					}
					goto IL_3146;
				}
				case 806:
				{
					byte[] array159 = this.ᜈ();
					int num161 = 6;
					array159[num161] |= 4;
					num = 476;
					continue;
				}
				case 807:
					num = 437;
					continue;
				case 808:
					goto IL_4C46;
				case 809:
				{
					byte[] array160 = this.ᜈ();
					int num162 = 7;
					array160[num162] |= 1;
					num = 710;
					continue;
				}
				case 810:
				{
					int num2;
					if (num2 >= 128)
					{
						num = 832;
						continue;
					}
					goto IL_3A77;
				}
				case 811:
				{
					byte[] array161 = this.ᜈ();
					int num163 = 7;
					array161[num163] |= 8;
					num = 367;
					continue;
				}
				case 812:
				{
					int num2;
					if (num2 <= 120831)
					{
						num = 539;
						continue;
					}
					goto IL_3E55;
				}
				case 813:
					num = 193;
					continue;
				case 814:
				{
					int num2;
					if (num2 <= 42191)
					{
						num = 444;
						continue;
					}
					goto IL_1F5A;
				}
				case 815:
					goto IL_21D0;
				case 816:
				{
					int num2;
					if (num2 >= 917760)
					{
						num = 591;
						continue;
					}
					goto IL_13D0;
				}
				case 817:
				{
					int num2;
					if (num2 <= 74751)
					{
						num = 194;
						continue;
					}
					goto IL_5DA4;
				}
				case 818:
				{
					byte[] array162 = this.ᜈ();
					int num164 = 4;
					array162[num164] |= 32;
					num = 273;
					continue;
				}
				case 819:
					num = 25;
					continue;
				case 820:
				{
					int num2;
					if (num2 >= 57344)
					{
						num = 166;
						continue;
					}
					goto IL_1C3A;
				}
				case 821:
					goto IL_3581;
				case 822:
				{
					int num2;
					if (num2 <= 687)
					{
						num = 113;
						continue;
					}
					goto IL_34DD;
				}
				case 823:
				{
					byte[] array163 = this.ᜈ();
					int num165 = 3;
					array163[num165] |= 8;
					num = 627;
					continue;
				}
				case 824:
					goto IL_0F36;
				case 825:
					goto IL_20A9;
				case 826:
					num = 360;
					continue;
				case 827:
				{
					int num2;
					if (num2 >= 5888)
					{
						num = 688;
						continue;
					}
					goto IL_4EB5;
				}
				case 828:
				{
					byte[] array164 = this.ᜈ();
					int num166 = 3;
					array164[num166] |= 32;
					num = 310;
					continue;
				}
				case 829:
				{
					byte[] array165 = this.ᜈ();
					int num167 = 10;
					array165[num167] |= 2;
					num = 842;
					continue;
				}
				case 830:
					goto IL_27C1;
				case 831:
				{
					byte[] array166 = this.ᜈ();
					int num168 = 7;
					array166[num168] |= 8;
					num = 343;
					continue;
				}
				case 832:
					num = 12;
					continue;
				case 833:
				{
					int num2;
					if (num2 <= 767)
					{
						num = 426;
						continue;
					}
					goto IL_3FD7;
				}
				case 834:
				{
					int num2;
					if (num2 >= 66304)
					{
						num = 369;
						continue;
					}
					goto IL_1C62;
				}
				case 835:
					num = 101;
					continue;
				case 836:
				{
					int num2;
					if (num2 <= 8399)
					{
						num = 662;
						continue;
					}
					goto IL_224C;
				}
				case 837:
					num = 224;
					continue;
				case 838:
				{
					byte[] array167 = this.ᜈ();
					int num169 = 10;
					array167[num169] |= 16;
					num = 808;
					continue;
				}
				case 839:
				{
					byte[] array168 = this.ᜈ();
					int num170 = 6;
					array168[num170] |= 64;
					num = 428;
					continue;
				}
				case 840:
				{
					int num2;
					if (num2 >= 6624)
					{
						num = 691;
						continue;
					}
					goto IL_190F;
				}
				case 841:
				{
					byte[] array169 = this.ᜈ();
					int num171 = 6;
					array169[num171] |= 4;
					num = 727;
					continue;
				}
				case 842:
					goto IL_4C96;
				case 843:
				{
					int num2;
					if (num2 >= 1872)
					{
						num = 750;
						continue;
					}
					goto IL_0E3B;
				}
				case 844:
				{
					int num2;
					if (num2 >= 12352)
					{
						num = 520;
						continue;
					}
					goto IL_16BC;
				}
				case 845:
				{
					int num2;
					if (num2 >= 12592)
					{
						num = 335;
						continue;
					}
					goto IL_1A7A;
				}
				case 846:
					num = 528;
					continue;
				case 847:
					num = 516;
					continue;
				case 848:
				{
					byte[] array170 = this.ᜈ();
					int num172 = 4;
					array170[num172] |= 32;
					num = 402;
					continue;
				}
				case 849:
					num = 102;
					continue;
				case 850:
				{
					int num2;
					if (num2 <= 43055)
					{
						num = 429;
						continue;
					}
					goto IL_5CAD;
				}
				case 851:
					goto IL_299E;
				}
				if (this.ᜈ() == null)
				{
					num = 334;
					continue;
				}
				goto IL_1A33;
				IL_0DBC:
				num = 697;
				continue;
				IL_0E3B:
				num = 549;
				continue;
				IL_0F36:
				num = 787;
				continue;
				IL_1027:
				num = 430;
				continue;
				IL_104F:
				num = 575;
				continue;
				IL_1077:
				num = 844;
				continue;
				IL_116C:
				num = 493;
				continue;
				IL_11E8:
				num = 253;
				continue;
				IL_1260:
				num = 268;
				continue;
				IL_12B0:
				num = 15;
				continue;
				IL_1380:
				num = 41;
				continue;
				IL_13A8:
				num = 277;
				continue;
				IL_13D0:
				num = 146;
				continue;
				IL_13F8:
				num = 699;
				continue;
				IL_1473:
				num = 624;
				continue;
				IL_149B:
				num = 346;
				continue;
				IL_1521:
				num = 427;
				continue;
				IL_1549:
				num = 441;
				continue;
				IL_1571:
				num = 53;
				continue;
				IL_16BC:
				num = 158;
				continue;
				IL_183C:
				num = 70;
				continue;
				IL_1893:
				num = 240;
				continue;
				IL_190F:
				num = 275;
				continue;
				IL_195F:
				num = 461;
				continue;
				IL_19B3:
				num = 257;
				continue;
				IL_1A33:
				bytes = Encoding.Unicode.GetBytes(A_0);
				num45 = 0;
				num = 58;
				continue;
				IL_1A52:
				num = 119;
				continue;
				IL_1A7A:
				num = 770;
				continue;
				IL_1B46:
				num = 321;
				continue;
				IL_1B9A:
				num = 207;
				continue;
				IL_1BEA:
				num = 457;
				continue;
				IL_1C3A:
				num = 1;
				continue;
				IL_1C62:
				num = 593;
				continue;
				IL_1CDD:
				num = 145;
				continue;
				IL_1D8A:
				num = 55;
				continue;
				IL_1E8B:
				num = 840;
				continue;
				IL_1F5A:
				num = 827;
				continue;
				IL_1F82:
				num = 21;
				continue;
				IL_20A9:
				num = 620;
				continue;
				IL_21D0:
				num = 404;
				continue;
				IL_224C:
				num = 137;
				continue;
				IL_2318:
				num = 420;
				continue;
				IL_2340:
				num = 475;
				continue;
				IL_23E6:
				num = 116;
				continue;
				IL_24DF:
				num = 421;
				continue;
				IL_2507:
				num = 785;
				continue;
				IL_252F:
				num = 463;
				continue;
				IL_2676:
				num = 446;
				continue;
				IL_26C6:
				num = 47;
				continue;
				IL_27C1:
				num = 599;
				continue;
				IL_2886:
				num = 433;
				continue;
				IL_28AE:
				num = 132;
				continue;
				IL_28D6:
				num = 621;
				continue;
				IL_2926:
				num = 373;
				continue;
				IL_294E:
				num = 651;
				continue;
				IL_2976:
				num = 843;
				continue;
				IL_299E:
				num = 141;
				continue;
				IL_29EE:
				num = 683;
				continue;
				IL_2AEF:
				num = 358;
				continue;
				IL_2B17:
				num45 += 2;
				num = 758;
				continue;
				IL_2BD0:
				num = 139;
				continue;
				IL_2BF8:
				num = 582;
				continue;
				IL_2C74:
				num = 752;
				continue;
				IL_2D98:
				num = 562;
				continue;
				IL_2EBD:
				num = 672;
				continue;
				IL_2F35:
				num = 508;
				continue;
				IL_2F85:
				num = 490;
				continue;
				IL_2FD5:
				num = 611;
				continue;
				IL_3025:
				num = 622;
				continue;
				IL_30CA:
				num = 726;
				continue;
				IL_30F2:
				num = 161;
				continue;
				IL_3146:
				num = 505;
				continue;
				IL_31BE:
				num = 669;
				continue;
				IL_3215:
				num = 83;
				continue;
				IL_336B:
				num = 328;
				continue;
				IL_33BB:
				num = 364;
				continue;
				IL_3436:
				num = 647;
				continue;
				IL_34DD:
				num = 418;
				continue;
				IL_3505:
				num = 816;
				continue;
				IL_352D:
				num = 612;
				continue;
				IL_3581:
				num = 8;
				continue;
				IL_3621:
				num = 368;
				continue;
				IL_3649:
				num = 69;
				continue;
				IL_3671:
				num = 196;
				continue;
				IL_36EE:
				num = 443;
				continue;
				IL_376A:
				num = 447;
				continue;
				IL_38B5:
				num = 542;
				continue;
				IL_38DD:
				num = 386;
				continue;
				IL_3905:
				num = 242;
				continue;
				IL_3955:
				num = 344;
				continue;
				IL_3A4F:
				num = 99;
				continue;
				IL_3A77:
				num = 51;
				continue;
				IL_3B72:
				num = 361;
				continue;
				IL_3BF1:
				num = 467;
				continue;
				IL_3CC1:
				num = 454;
				continue;
				IL_3D65:
				num = 323;
				continue;
				IL_3DB5:
				num = 149;
				continue;
				IL_3E55:
				num = 629;
				continue;
				IL_3F27:
				num = 765;
				continue;
				IL_3FD7:
				num = 803;
				continue;
				IL_40CF:
				num = 356;
				continue;
				IL_40F7:
				num = 510;
				continue;
				IL_4147:
				num = 797;
				continue;
				IL_41BF:
				num = 568;
				continue;
				IL_41E7:
				num = 322;
				continue;
				IL_423E:
				num = 383;
				continue;
				IL_428E:
				num = 610;
				continue;
				IL_42B6:
				num = 451;
				continue;
				IL_42DE:
				num = 458;
				continue;
				IL_4306:
				num = 633;
				continue;
				IL_432E:
				num = 215;
				continue;
				IL_43A8:
				num = 147;
				continue;
				IL_43FD:
				num = 631;
				continue;
				IL_4479:
				num = 136;
				continue;
				IL_449E:
				num = 36;
				continue;
				IL_44F2:
				num = 117;
				continue;
				IL_459A:
				num = 230;
				continue;
				IL_45C2:
				num = 656;
				continue;
				IL_45EA:
				num = 177;
				continue;
				IL_4697:
				num = 573;
				continue;
				IL_46BF:
				num = 120;
				continue;
				IL_472B:
				num = 112;
				continue;
				IL_4753:
				num = 68;
				continue;
				IL_47A3:
				num = 338;
				continue;
				IL_481B:
				num = 492;
				continue;
				IL_4912:
				num = 270;
				continue;
				IL_4991:
				num = 162;
				continue;
				IL_4A8E:
				num = 258;
				continue;
				IL_4B2E:
				num = 732;
				continue;
				IL_4B56:
				num = 304;
				continue;
				IL_4BF6:
				num = 594;
				continue;
				IL_4C46:
				num = 834;
				continue;
				IL_4C6E:
				num = 541;
				continue;
				IL_4C96:
				num = 331;
				continue;
				IL_4CBE:
				num = 67;
				continue;
				IL_4D12:
				num = 805;
				continue;
				IL_4D66:
				num = 190;
				continue;
				IL_4E12:
				num = 295;
				continue;
				IL_4E62:
				num = 191;
				continue;
				IL_4EB5:
				num = 398;
				continue;
				IL_4F5C:
				num = 682;
				continue;
				IL_4FAC:
				num = 525;
				continue;
				IL_5147:
				num = 584;
				continue;
				IL_519A:
				num = 376;
				continue;
				IL_51C2:
				num = 350;
				continue;
				IL_5295:
				num = 82;
				continue;
				IL_52E5:
				num = 820;
				continue;
				IL_53DD:
				num = 496;
				continue;
				IL_542D:
				num = 237;
				continue;
				IL_5582:
				num = 409;
				continue;
				IL_567D:
				num = 845;
				continue;
				IL_56A5:
				num = 764;
				continue;
				IL_56F5:
				num = 297;
				continue;
				IL_583F:
				num = 424;
				continue;
				IL_58E3:
				num = 48;
				continue;
				IL_5A42:
				num = 736;
				continue;
				IL_5A95:
				num = 635;
				continue;
				IL_5B3D:
				num = 372;
				continue;
				IL_5C09:
				num = 614;
				continue;
				IL_5C31:
				num = 5;
				continue;
				IL_5C59:
				num = 494;
				continue;
				IL_5CAD:
				num = 156;
				continue;
				IL_5CD5:
				num = 151;
				continue;
				IL_5CFD:
				num = 644;
				continue;
				IL_5D7C:
				num = 536;
				continue;
				IL_5DA4:
				num = 205;
				continue;
				IL_5DCC:
				num = 114;
				continue;
				IL_5DF4:
				num = 108;
				continue;
				IL_5EC8:
				num = 192;
				continue;
				IL_5F4C:
				num = 810;
				continue;
				IL_5F74:
				num = 782;
			}
			return;
		}
		}
	}

	// Token: 0x040034D4 RID: 13524
	private new spr\u25A8 ᜀ = new spr\u25A8();

	// Token: 0x040034D5 RID: 13525
	private int ᜁ;

	// Token: 0x040034D6 RID: 13526
	private byte ᜂ = 1;

	// Token: 0x040034D7 RID: 13527
	private spr\u1D3F ᜃ = spr\u1D3F.ᜀ();

	// Token: 0x040034D8 RID: 13528
	private byte[] ᜄ;

	// Token: 0x040034D9 RID: 13529
	private string ᜅ = "";

	// Token: 0x040034DA RID: 13530
	private string ᜆ = "";
}
