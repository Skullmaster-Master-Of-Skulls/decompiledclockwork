using System;
using System.IO;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;

// Token: 0x02000A8A RID: 2698
internal class sprᣘ : sprᤛ
{
	// Token: 0x0600549A RID: 21658 RVA: 0x00440208 File Offset: 0x0043F208
	public sprᣘ(spr\u207A A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x0600549B RID: 21659 RVA: 0x00440224 File Offset: 0x0043F224
	public override void ᜁ()
	{
		switch (0)
		{
		default:
		{
			int num3;
			int num4;
			for (;;)
			{
				byte[] array = new byte[14];
				int num = 18;
				for (;;)
				{
					int num2;
					byte[] array2;
					int num6;
					int num7;
					int num8;
					int num9;
					int num10;
					int num11;
					int num12;
					int num13;
					int num14;
					switch (num)
					{
					case 0:
						if (sprᣘ.ᜁ(array, 0) != 19778)
						{
							num = 9;
							continue;
						}
						goto IL_0A7B;
					case 1:
						goto IL_0752;
					case 2:
						goto IL_03F3;
					case 3:
						if (num2 != 24)
						{
							num = 41;
							continue;
						}
						this.ᜀ.ᜀ(1, 1008, new object[] { num3, num4 });
						num = 71;
						continue;
					case 4:
						if (!sprᣘ.ᜀ(this.ᜀ, array2, 0, 4))
						{
							num = 61;
							continue;
						}
						goto IL_0752;
					case 5:
					{
						int num5;
						if (num5 != 8)
						{
							num = 13;
							continue;
						}
						num6 = 3;
						this.ᜀ.ᜀ(1, 1011, new object[] { num3, num4 });
						num = 62;
						continue;
					}
					case 6:
						if (this.ᜀ.\u173B() != null)
						{
							num = 35;
							continue;
						}
						goto IL_0AE3;
					case 7:
						this.ᜃ = spr\u1DA9.ᜃ(this.ᜅ, num4);
						this.ᜃ.ᜀ(this.ᜀ);
						this.ᜁ = sprᣘ.PixelRowsMethod.preload;
						num = 6;
						continue;
					case 8:
						goto IL_0825;
					case 9:
						this.ᜀ.ᜀ(1007, new object[0]);
						num = 79;
						continue;
					case 10:
						this.ᜀ.ᜀ(1004, new object[0]);
						num = 28;
						continue;
					case 11:
						goto IL_084C;
					case 12:
						num = 55;
						continue;
					case 13:
						num = 51;
						continue;
					case 14:
					{
						if (num7 != 12)
						{
							if (true)
							{
							}
							num = 32;
							continue;
						}
						num3 = sprᣘ.ᜁ(array2, 4);
						num4 = sprᣘ.ᜁ(array2, 6);
						num8 = sprᣘ.ᜁ(array2, 8);
						this.ᜆ = sprᣘ.ᜁ(array2, 10);
						int num5 = this.ᜆ;
						num = 5;
						continue;
					}
					case 15:
						this.ᜀ.ᜀ(1002, new object[0]);
						num = 38;
						continue;
					case 16:
						if (num9 < 0)
						{
							num = 53;
							continue;
						}
						goto IL_0981;
					case 17:
						num = 69;
						continue;
					case 18:
						if (!sprᣘ.ᜀ(this.ᜀ, array, 0, 14))
						{
							num = 77;
							continue;
						}
						goto IL_065F;
					case 19:
						if (num6 > 0)
						{
							num = 34;
							continue;
						}
						goto IL_084C;
					case 20:
						goto IL_09C6;
					case 21:
						this.ᜀ.ᜀ(1001, new object[0]);
						num = 73;
						continue;
					case 22:
						goto IL_0247;
					case 23:
						if (num7 != 40)
						{
							num = 78;
							continue;
						}
						goto IL_031C;
					case 24:
						if (num8 != 1)
						{
							num = 25;
							continue;
						}
						goto IL_0247;
					case 25:
						this.ᜀ.ᜀ(1004, new object[0]);
						num = 68;
						continue;
					case 26:
						goto IL_04EB;
					case 27:
						goto IL_0981;
					case 28:
						goto IL_01C0;
					case 29:
						if (num10 != 0)
						{
							num = 54;
							continue;
						}
						goto IL_0A59;
					case 30:
						goto IL_04EB;
					case 31:
						goto IL_03B9;
					case 32:
						num = 23;
						continue;
					case 33:
						if (num8 != 1)
						{
							num = 10;
							continue;
						}
						goto IL_01C0;
					case 34:
						num = 44;
						continue;
					case 35:
					{
						sprᴜ sprᴜ = this.ᜀ.\u173B() as sprᴜ;
						num = 42;
						continue;
					}
					case 36:
						if (num11 > 64)
						{
							num = 8;
							continue;
						}
						goto IL_03F3;
					case 37:
						goto IL_0A59;
					case 38:
						goto IL_063A;
					case 39:
						goto IL_0491;
					case 40:
						goto IL_063A;
					case 41:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_020A;
						default:
							if (false)
							{
							}
							num = 15;
							continue;
						}
						break;
					case 42:
					{
						sprᴜ sprᴜ;
						if (sprᴜ != null)
						{
							num = 43;
							continue;
						}
						goto IL_0AE3;
					}
					case 43:
					{
						sprᴜ sprᴜ;
						sprᴜ.ᜁ++;
						num = 20;
						continue;
					}
					case 44:
						if (num12 <= 0)
						{
							num = 56;
							continue;
						}
						num = 64;
						continue;
					case 45:
						this.ᜀ.ᜀ(1003, new object[0]);
						num = 80;
						continue;
					case 46:
						this.ᜀ.ᜀ(J_MESSAGE_CODE.JERR_INPUT_EOF);
						num = 31;
						continue;
					case 47:
						if (--num9 < 0)
						{
							num = 58;
							continue;
						}
						goto IL_020A;
					case 48:
						goto IL_092E;
					case 49:
						num = 45;
						continue;
					case 50:
						goto IL_092E;
					case 51:
					{
						int num5;
						if (num5 != 24)
						{
							num = 17;
							continue;
						}
						this.ᜀ.ᜀ(1, 1010, new object[] { num3, num4 });
						num = 26;
						continue;
					}
					case 52:
						if (num11 >= 12)
						{
							num = 66;
							continue;
						}
						goto IL_0825;
					case 53:
						this.ᜀ.ᜀ(1003, new object[0]);
						num = 74;
						continue;
					case 54:
						this.ᜀ.ᜀ(1006, new object[0]);
						num = 37;
						continue;
					case 55:
						if (num13 > 0)
						{
							num = 81;
							continue;
						}
						goto IL_0247;
					case 56:
						num12 = 256;
						num = 39;
						continue;
					case 57:
						goto IL_065F;
					case 58:
						num = 76;
						continue;
					case 59:
						if (num2 != 8)
						{
							num = 60;
							continue;
						}
						num6 = 4;
						this.ᜀ.ᜀ(1, 1009, new object[] { num3, num4 });
						num = 40;
						continue;
					case 60:
						num = 3;
						continue;
					case 61:
						this.ᜀ.ᜀ(J_MESSAGE_CODE.JERR_INPUT_EOF);
						num = 1;
						continue;
					case 62:
						goto IL_04EB;
					case 63:
						goto IL_092E;
					case 64:
						if (num12 > 256)
						{
							num = 21;
							continue;
						}
						goto IL_0491;
					case 65:
						if (num14 > 0)
						{
							num = 12;
							continue;
						}
						goto IL_0247;
					case 66:
						num = 36;
						continue;
					case 67:
						if (num7 != 64)
						{
							num = 49;
							continue;
						}
						goto IL_031C;
					case 68:
						goto IL_0247;
					case 69:
						this.ᜀ.ᜀ(1002, new object[0]);
						num = 30;
						continue;
					case 70:
						this.ᜅ = num3 * 3;
						num = 48;
						continue;
					case 71:
						goto IL_063A;
					case 72:
						if ((this.ᜅ & 3) == 0)
						{
							num = 7;
							continue;
						}
						this.ᜅ++;
						num = 50;
						continue;
					case 73:
						goto IL_0491;
					case 74:
						goto IL_0981;
					case 75:
						if (!sprᣘ.ᜀ(this.ᜀ, array2, 4, num11 - 4))
						{
							num = 46;
							continue;
						}
						goto IL_03B9;
					case 76:
						if (this.ᜆ == 24)
						{
							num = 70;
							continue;
						}
						this.ᜅ = num3;
						num = 63;
						continue;
					case 77:
						this.ᜀ.ᜀ(J_MESSAGE_CODE.JERR_INPUT_EOF);
						num = 57;
						continue;
					case 78:
						num = 67;
						continue;
					case 79:
						goto IL_0A7B;
					case 80:
						goto IL_0247;
					case 81:
						this.ᜀ.ᜁ((short)(num14 / 100));
						this.ᜀ.ᜀ((short)(num13 / 100));
						this.ᜀ.ᜀ(DensityUnit.DotsCm);
						num = 22;
						continue;
					}
					break;
					IL_01C0:
					num = 29;
					continue;
					IL_020A:
					this.ᜃ();
					num = 27;
					continue;
					IL_0247:
					int num15;
					num9 = num15 - (num11 + 14);
					num = 19;
					continue;
					IL_031C:
					num3 = sprᣘ.ᜀ(array2, 4);
					num4 = sprᣘ.ᜀ(array2, 8);
					num8 = sprᣘ.ᜁ(array2, 12);
					this.ᜆ = sprᣘ.ᜁ(array2, 14);
					num10 = sprᣘ.ᜀ(array2, 16);
					num14 = sprᣘ.ᜀ(array2, 24);
					num13 = sprᣘ.ᜀ(array2, 28);
					num12 = sprᣘ.ᜀ(array2, 32);
					num2 = this.ᜆ;
					num = 59;
					continue;
					IL_03B9:
					num3 = 0;
					num4 = 0;
					num12 = 0;
					num6 = 0;
					num7 = num11;
					num = 14;
					continue;
					IL_03F3:
					num = 75;
					continue;
					IL_0491:
					this.ᜂ = spr\u1DA9.ᜁ(num12, 3);
					this.ᜀ(num12, num6);
					num9 -= num12 * num6;
					num = 11;
					continue;
					IL_04EB:
					num = 24;
					continue;
					IL_063A:
					num = 33;
					continue;
					IL_065F:
					num = 0;
					continue;
					IL_0752:
					num11 = sprᣘ.ᜀ(array2, 0);
					num = 52;
					continue;
					IL_0825:
					this.ᜀ.ᜀ(1003, new object[0]);
					num = 2;
					continue;
					IL_084C:
					num = 16;
					continue;
					IL_092E:
					num = 72;
					continue;
					IL_0981:
					num = 47;
					continue;
					IL_0A59:
					num = 65;
					continue;
					IL_0A7B:
					num15 = sprᣘ.ᜀ(array, 10);
					array2 = new byte[64];
					num = 4;
				}
			}
			IL_09C6:
			IL_0AE3:
			this.ᜁ = spr\u1DA9.ᜁ(num3 * 3, 1);
			this.ᜂ = 1U;
			this.ᜀ.ᜁ(J_COLOR_SPACE.JCS_RGB);
			this.ᜀ.ᜂ(3);
			this.ᜀ.ᜅ(8);
			this.ᜀ.ᜁ(num3);
			this.ᜀ.ᜄ(num4);
			return;
		}
		}
	}

	// Token: 0x0600549C RID: 21660 RVA: 0x00440D6C File Offset: 0x0043FD6C
	public override int ᜂ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_005A;
			case 2:
				if (this.ᜁ == sprᣘ.PixelRowsMethod.use8bit)
				{
					num = 0;
					continue;
				}
				goto IL_0089;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_007C;
				}
				break;
			}
			if (this.ᜁ == sprᣘ.PixelRowsMethod.preload)
			{
				if (true)
				{
				}
				num = 3;
			}
			else
			{
				num = 2;
			}
		}
		IL_005A:
		return this.ᜆ();
		IL_007C:
		if (false)
		{
		}
		return this.ᜄ();
		IL_0089:
		return this.ᜅ();
	}

	// Token: 0x0600549D RID: 21661 RVA: 0x00440E08 File Offset: 0x0043FE08
	public override void ᜀ()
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
	}

	// Token: 0x0600549E RID: 21662 RVA: 0x00440E44 File Offset: 0x0043FE44
	private int ᜆ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜄ--;
				byte[][] array = this.ᜃ.ᜀ(this.ᜄ, 1);
				int num = 0;
				int num2 = 0;
				int num3 = this.ᜀ.ᜧ();
				int num4 = 3;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						goto IL_006C;
					case 1:
						return 1;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_006C;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							goto IL_0063;
						}
						break;
					case 3:
						goto IL_0063;
					}
					break;
					IL_0063:
					num4 = 0;
					continue;
					IL_006C:
					if (num3 <= 0)
					{
						num4 = 1;
					}
					else
					{
						int num5 = (int)array[0][num];
						num++;
						this.ᜁ[0][num2] = this.ᜂ[0][num5];
						num2++;
						this.ᜁ[0][num2] = this.ᜂ[1][num5];
						num2++;
						this.ᜁ[0][num2] = this.ᜂ[2][num5];
						num2++;
						num3--;
						num4 = 2;
					}
				}
			}
			return 1;
		}
	}

	// Token: 0x0600549F RID: 21663 RVA: 0x00440F6C File Offset: 0x0043FF6C
	private int ᜅ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜄ--;
				byte[][] array = this.ᜃ.ᜀ(this.ᜄ, 1);
				int num = 0;
				int num2 = 0;
				int num3 = this.ᜀ.ᜧ();
				int num4 = 2;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						goto IL_006C;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_006C;
						default:
							if (false)
							{
							}
							goto IL_0063;
						}
						break;
					case 2:
						goto IL_0063;
					case 3:
						return 1;
					}
					break;
					IL_0063:
					num4 = 0;
					continue;
					IL_006C:
					if (num3 <= 0)
					{
						num4 = 3;
					}
					else
					{
						this.ᜁ[0][num2 + 2] = array[0][num];
						num++;
						this.ᜁ[0][num2 + 1] = array[0][num];
						num++;
						this.ᜁ[0][num2] = array[0][num];
						num++;
						num2 += 3;
						num3--;
						if (true)
						{
						}
						num4 = 1;
					}
				}
			}
			return 1;
		}
	}

	// Token: 0x060054A0 RID: 21664 RVA: 0x0044107C File Offset: 0x0044007C
	private int ᜄ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				sprᴜ sprᴜ = this.ᜀ.\u173B() as sprᴜ;
				int num = 0;
				int num2 = 5;
				for (;;)
				{
					int num3;
					int num4;
					int num5;
					switch (num2)
					{
					case 0:
						this.ᜀ.ᜀ(J_MESSAGE_CODE.JERR_INPUT_EOF);
						num2 = 6;
						continue;
					case 1:
						goto IL_012E;
					case 2:
						num2 = 20;
						continue;
					case 3:
						num++;
						num2 = 13;
						continue;
					case 4:
						num2 = 9;
						continue;
					case 5:
						goto IL_02B8;
					case 6:
						goto IL_0207;
					case 7:
						goto IL_0202;
					case 8:
						goto IL_0277;
					case 9:
						if (sprᴜ != null)
						{
							num2 = 10;
							continue;
						}
						goto IL_009F;
					case 10:
						sprᴜ.ᜀ++;
						num2 = 19;
						continue;
					case 11:
						if (num >= this.ᜀ.ᜣ())
						{
							num2 = 4;
							continue;
						}
						num2 = 21;
						continue;
					case 12:
						goto IL_0251;
					case 13:
						goto IL_02B8;
					case 14:
						num2 = 23;
						continue;
					case 15:
						goto IL_019D;
					case 16:
						sprᴜ.ᜀ(num);
						sprᴜ.ᜁ(this.ᜀ.ᜣ());
						sprᴜ.ᜀ();
						num2 = 12;
						continue;
					case 17:
						if (num3 != 8)
						{
							num2 = 14;
							continue;
						}
						this.ᜁ = sprᣘ.PixelRowsMethod.use8bit;
						num2 = 1;
						continue;
					case 18:
						if (num4 == -1)
						{
							num2 = 0;
							continue;
						}
						goto IL_0207;
					case 19:
						goto IL_009F;
					case 20:
						IL_01DE:
						this.ᜀ.ᜀ(1002, new object[0]);
						num2 = 7;
						continue;
					case 21:
						if (sprᴜ != null)
						{
							num2 = 16;
							continue;
						}
						goto IL_0251;
					case 22:
						if (num5 <= 0)
						{
							num2 = 3;
							continue;
						}
						num4 = this.ᜀ.ReadByte();
						num2 = 18;
						continue;
					case 23:
						if (num3 != 24)
						{
							num2 = 2;
							continue;
						}
						this.ᜁ = sprᣘ.PixelRowsMethod.use24bit;
						num2 = 15;
						continue;
					case 24:
						goto IL_0277;
					}
					break;
					IL_009F:
					num3 = this.ᜆ;
					num2 = 17;
					continue;
					IL_0277:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01DE;
					default:
						if (false)
						{
						}
						num2 = 22;
						continue;
					}
					IL_0207:
					byte[][] array;
					int num6;
					array[0][num6] = (byte)num4;
					num6++;
					num5--;
					num2 = 24;
					continue;
					IL_0251:
					array = this.ᜃ.ᜀ(num, 1);
					num6 = 0;
					num5 = this.ᜅ;
					num2 = 8;
					continue;
					IL_02B8:
					num2 = 11;
				}
			}
			IL_012E:
			if (true)
			{
			}
			IL_019D:
			IL_0202:
			this.ᜄ = this.ᜀ.ᜣ();
			return this.ᜂ();
		}
	}

	// Token: 0x060054A1 RID: 21665 RVA: 0x004413A8 File Offset: 0x004403A8
	private int ᜃ()
	{
		int num;
		for (;;)
		{
			num = this.ᜀ.ReadByte();
			if (true)
			{
			}
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num == -1)
					{
						num2 = 2;
						continue;
					}
					return num;
				case 1:
					return num;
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
						this.ᜀ.ᜀ(J_MESSAGE_CODE.JERR_INPUT_EOF);
						num2 = 1;
						continue;
					}
					break;
				}
				break;
			}
		}
		return num;
	}

	// Token: 0x060054A2 RID: 21666 RVA: 0x00441434 File Offset: 0x00440434
	private new void ᜀ(int A_0, int A_1)
	{
		for (;;)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
				{
					int num2;
					if (num2 >= A_0)
					{
						num = 6;
						continue;
					}
					this.ᜂ[2][num2] = (byte)this.ᜃ();
					this.ᜂ[1][num2] = (byte)this.ᜃ();
					this.ᜂ[0][num2] = (byte)this.ᜃ();
					this.ᜃ();
					num2++;
					num = 7;
					continue;
				}
				case 2:
					switch (A_1)
					{
					case 3:
					{
						int num3 = 0;
						num = 8;
						continue;
					}
					case 4:
					{
						int num2 = 0;
						num = 10;
						continue;
					}
					default:
						num = 5;
						continue;
					}
					break;
				case 3:
				{
					int num3;
					if (num3 >= A_0)
					{
						num = 0;
						continue;
					}
					this.ᜂ[2][num3] = (byte)this.ᜃ();
					this.ᜂ[1][num3] = (byte)this.ᜃ();
					this.ᜂ[0][num3] = (byte)this.ᜃ();
					num3++;
					num = 9;
					continue;
				}
				case 4:
					goto IL_0108;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						num = 4;
						continue;
					}
					break;
				case 6:
					return;
				case 7:
					goto IL_00CF;
				case 8:
					goto IL_011D;
				case 9:
					goto IL_011D;
				case 10:
					goto IL_00CF;
				}
				break;
				IL_00CF:
				num = 1;
				continue;
				IL_011D:
				num = 3;
			}
		}
		return;
		IL_0108:
		this.ᜀ.ᜀ(1001, new object[0]);
	}

	// Token: 0x060054A3 RID: 21667 RVA: 0x004415D4 File Offset: 0x004405D4
	private new static bool ᜀ(Stream A_0, byte[] A_1, int A_2, int A_3)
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
		int num = A_0.Read(A_1, A_2, A_3);
		return num == A_3;
	}

	// Token: 0x060054A4 RID: 21668 RVA: 0x00441620 File Offset: 0x00440620
	private new static int ᜁ(byte[] A_0, int A_1)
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
		return (int)A_0[A_1] + ((int)A_0[A_1 + 1] << 8);
	}

	// Token: 0x060054A5 RID: 21669 RVA: 0x00441668 File Offset: 0x00440668
	private new static int ᜀ(byte[] A_0, int A_1)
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
		return (int)A_0[A_1] + ((int)A_0[A_1 + 1] << 8) + ((int)A_0[A_1 + 2] << 16) + ((int)A_0[A_1 + 3] << 24);
	}

	// Token: 0x04003C8E RID: 15502
	private new spr\u207A ᜀ;

	// Token: 0x04003C8F RID: 15503
	private new sprᣘ.PixelRowsMethod ᜁ;

	// Token: 0x04003C90 RID: 15504
	private new byte[][] ᜂ;

	// Token: 0x04003C91 RID: 15505
	private spr\u2544<byte> ᜃ;

	// Token: 0x04003C92 RID: 15506
	private int ᜄ;

	// Token: 0x04003C93 RID: 15507
	private int ᜅ;

	// Token: 0x04003C94 RID: 15508
	private int ᜆ;

	// Token: 0x02000A8B RID: 2699
	private enum PixelRowsMethod
	{
		// Token: 0x04003C96 RID: 15510
		preload,
		// Token: 0x04003C97 RID: 15511
		use8bit,
		// Token: 0x04003C98 RID: 15512
		use24bit
	}
}
