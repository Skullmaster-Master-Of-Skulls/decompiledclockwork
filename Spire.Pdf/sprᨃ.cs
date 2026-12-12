using System;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;

// Token: 0x020008AF RID: 2223
internal class sprᨃ : spr\u1A59
{
	// Token: 0x0600450C RID: 17676 RVA: 0x00374500 File Offset: 0x00373500
	public sprᨃ(spr\u1A55 A_0, bool A_1)
	{
		this.ᜀ = A_0;
		this.ᜂ = A_1;
		if (A_0.ᜑ() == J_COLOR_SPACE.JCS_GRAYSCALE)
		{
			this.ᜁ = true;
		}
		else if (A_0.ᜑ() == J_COLOR_SPACE.JCS_RGB)
		{
			if (A_0.ᜩ())
			{
				this.ᜁ = true;
			}
			else
			{
				this.ᜁ = false;
			}
		}
		else
		{
			A_0.ᜀ(1005, new object[0]);
		}
		A_0.\u1715();
		this.ᜅ = A_0.\u1735() * A_0.\u1716();
		this.ᜄ = this.ᜅ;
		while ((this.ᜅ & 3) != 0)
		{
			this.ᜅ++;
		}
		this.ᜆ = this.ᜅ - this.ᜄ;
		this.ᜃ = spr\u1DA9.ᜃ(this.ᜅ, A_0.\u1733());
		this.ᜃ.ᜀ(A_0);
		this.ᜇ = 0;
		if (A_0.\u173B() != null)
		{
			sprᴜ sprᴜ = A_0.\u173B() as sprᴜ;
			if (sprᴜ != null)
			{
				sprᴜ.ᜁ++;
			}
		}
		this.ᜁ = spr\u1DA9.ᜁ(this.ᜅ, 1);
		this.ᜂ = 1;
	}

	// Token: 0x0600450D RID: 17677 RVA: 0x00374654 File Offset: 0x00373654
	public override void ᜀ()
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
	}

	// Token: 0x0600450E RID: 17678 RVA: 0x00374690 File Offset: 0x00373690
	public override void ᜀ(int A_0)
	{
		while (!this.ᜁ)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				this.ᜂ(A_0);
				return;
			}
		}
		if (true)
		{
		}
		this.ᜁ(A_0);
	}

	// Token: 0x0600450F RID: 17679 RVA: 0x003746E4 File Offset: 0x003736E4
	public override void ᜁ()
	{
		switch (0)
		{
		default:
		{
			int num = 12;
			for (;;)
			{
				sprᴜ sprᴜ;
				int num2;
				int num3;
				byte[][] array;
				int num4;
				switch (num)
				{
				case 0:
					if (sprᴜ != null)
					{
						num = 14;
						continue;
					}
					goto IL_01FF;
				case 1:
					num = 17;
					continue;
				case 2:
					if (num2 <= 0)
					{
						if (true)
						{
						}
						num = 1;
						continue;
					}
					num = 0;
					continue;
				case 3:
					this.ᜂ();
					num = 11;
					continue;
				case 4:
					goto IL_00BB;
				case 5:
					goto IL_01D6;
				case 6:
					if (num3 <= 0)
					{
						num = 16;
						continue;
					}
					this.ᜀ.WriteByte(array[0][num4]);
					num4++;
					num3--;
					num = 8;
					continue;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01D1;
					}
					if (false)
					{
					}
					sprᴜ.ᜀ++;
					num = 10;
					continue;
				case 8:
					goto IL_011D;
				case 9:
					goto IL_011D;
				case 10:
					goto IL_0182;
				case 11:
					goto IL_01D1;
				case 13:
					goto IL_01FF;
				case 14:
					sprᴜ.ᜀ(this.ᜀ.\u1733() - num2);
					sprᴜ.ᜁ(this.ᜀ.\u1733());
					sprᴜ.ᜀ();
					num = 13;
					continue;
				case 15:
					goto IL_01D6;
				case 16:
					num2--;
					num = 5;
					continue;
				case 17:
					if (sprᴜ != null)
					{
						num = 7;
						continue;
					}
					goto IL_024A;
				}
				if (this.ᜂ)
				{
					num = 3;
					continue;
				}
				this.ᜃ();
				num = 4;
				continue;
				IL_00BB:
				sprᴜ = this.ᜀ.\u173B() as sprᴜ;
				num2 = this.ᜀ.\u1733();
				num = 15;
				continue;
				IL_01D1:
				goto IL_00BB;
				IL_011D:
				num = 6;
				continue;
				IL_01D6:
				num = 2;
				continue;
				IL_01FF:
				array = this.ᜃ.ᜀ(num2 - 1, 1);
				num4 = 0;
				num3 = this.ᜅ;
				num = 9;
			}
			IL_0182:
			IL_024A:
			this.ᜀ.Flush();
			return;
		}
		}
	}

	// Token: 0x06004510 RID: 17680 RVA: 0x00374948 File Offset: 0x00373948
	private new void ᜂ(int A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				byte[][] array = this.ᜃ.ᜀ(this.ᜇ, 1);
				this.ᜇ++;
				int num = 0;
				int num2 = 0;
				int num3 = this.ᜀ.\u1735();
				int num4 = 1;
				for (;;)
				{
					int num5;
					switch (num4)
					{
					case 0:
						goto IL_00F4;
					case 1:
						goto IL_0125;
					case 2:
						if (num3 <= 0)
						{
							num4 = 7;
							continue;
						}
						array[0][num2 + 2] = this.ᜁ[0][num];
						num++;
						array[0][num2 + 1] = this.ᜁ[0][num];
						num++;
						array[0][num2] = this.ᜁ[0][num];
						num++;
						num2 += 3;
						num3--;
						num4 = 3;
						continue;
					case 3:
						goto IL_0125;
					case 4:
						if (--num5 < 0)
						{
							num4 = 6;
							continue;
						}
						array[0][num2] = 0;
						num2++;
						num4 = 5;
						continue;
					case 5:
						goto IL_00F4;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_008B;
						default:
							goto IL_0167;
						}
						break;
					case 7:
						if (true)
						{
						}
						goto IL_008B;
					}
					break;
					IL_008B:
					num5 = this.ᜆ;
					num4 = 0;
					continue;
					IL_00F4:
					num4 = 4;
					continue;
					IL_0125:
					num4 = 2;
				}
			}
			IL_0167:
			if (false)
			{
			}
			return;
		}
	}

	// Token: 0x06004511 RID: 17681 RVA: 0x00374AC4 File Offset: 0x00373AC4
	private new void ᜁ(int A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				byte[][] array = this.ᜃ.ᜀ(this.ᜇ, 1);
				this.ᜇ++;
				int num = 0;
				int num2 = this.ᜀ.\u1735();
				int num3 = 0;
				for (;;)
				{
					int num4;
					switch (num3)
					{
					case 0:
						goto IL_00F7;
					case 1:
						goto IL_00F7;
					case 2:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0089;
						default:
							goto IL_012E;
						}
						break;
					case 3:
						goto IL_0089;
					case 4:
						if (--num4 < 0)
						{
							num3 = 2;
							continue;
						}
						array[0][num] = 0;
						num++;
						num3 = 5;
						continue;
					case 5:
						goto IL_00C3;
					case 6:
						if (num2 <= 0)
						{
							num3 = 3;
							continue;
						}
						array[0][num] = this.ᜁ[0][num];
						num++;
						num2--;
						num3 = 1;
						continue;
					case 7:
						goto IL_00C3;
					}
					break;
					IL_0089:
					num4 = this.ᜆ;
					num3 = 7;
					continue;
					IL_00C3:
					num3 = 4;
					continue;
					IL_00F7:
					num3 = 6;
				}
			}
			IL_012E:
			if (false)
			{
			}
			return;
		}
	}

	// Token: 0x06004512 RID: 17682 RVA: 0x00374C08 File Offset: 0x00373C08
	private void ᜃ()
	{
		switch (0)
		{
		default:
		{
			int num = 7;
			for (;;)
			{
				byte[] array;
				int num2;
				int num3;
				byte[] array2;
				switch (num)
				{
				case 0:
					goto IL_00BD;
				case 1:
					if (true)
					{
					}
					goto IL_0221;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0192;
					default:
						if (false)
						{
						}
						sprᨃ.ᜀ(array, 24, (int)(this.ᜀ.ᜭ() * 100));
						sprᨃ.ᜀ(array, 28, (int)(this.ᜀ.\u171B() * 100));
						num = 0;
						continue;
					}
					break;
				case 3:
					goto IL_01F4;
				case 4:
					if (this.ᜀ.\u1737() == DensityUnit.DotsCm)
					{
						num = 2;
						continue;
					}
					goto IL_00BD;
				case 5:
					this.ᜀ(num2, 4);
					num = 9;
					continue;
				case 6:
					goto IL_0221;
				case 8:
					num3 = 8;
					num2 = 256;
					num = 10;
					continue;
				case 9:
					return;
				case 10:
					goto IL_0221;
				case 11:
					if (num2 > 0)
					{
						num = 5;
						continue;
					}
					return;
				case 12:
					if (this.ᜀ.ᜩ())
					{
						num = 8;
						continue;
					}
					num3 = 24;
					num2 = 0;
					num = 1;
					continue;
				case 13:
					try
					{
						this.ᜀ.Write(array2, 0, 14);
						goto IL_0077;
					}
					catch (Exception ex)
					{
						this.ᜀ.ᜀ(0, J_MESSAGE_CODE.JERR_FILE_WRITE, new object[] { ex.Message });
						this.ᜀ.ᜀ(J_MESSAGE_CODE.JERR_FILE_WRITE);
						goto IL_0077;
					}
					goto IL_01F4;
					try
					{
						IL_0077:
						this.ᜀ.Write(array, 0, 40);
						goto IL_00F6;
					}
					catch (Exception ex2)
					{
						this.ᜀ.ᜀ(0, J_MESSAGE_CODE.JERR_FILE_WRITE, new object[] { ex2.Message });
						this.ᜀ.ᜀ(J_MESSAGE_CODE.JERR_FILE_WRITE);
						goto IL_00F6;
					}
					goto IL_00BD;
					IL_00F6:
					num = 11;
					continue;
				}
				if (this.ᜀ.ᜑ() == J_COLOR_SPACE.JCS_RGB)
				{
					num = 3;
					continue;
				}
				goto IL_0192;
				IL_00BD:
				sprᨃ.ᜁ(array, 32, num2);
				num = 13;
				continue;
				IL_0192:
				num3 = 8;
				num2 = 256;
				num = 6;
				continue;
				IL_01F4:
				num = 12;
				continue;
				IL_0221:
				int num4 = 54 + num2 * 4;
				int num5 = num4 + this.ᜅ * this.ᜀ.\u1733();
				array2 = new byte[14];
				array = new byte[40];
				array2[0] = 66;
				array2[1] = 77;
				sprᨃ.ᜀ(array2, 2, num5);
				sprᨃ.ᜀ(array2, 10, num4);
				sprᨃ.ᜁ(array, 0, 40);
				sprᨃ.ᜀ(array, 4, this.ᜀ.\u1735());
				sprᨃ.ᜀ(array, 8, this.ᜀ.\u1733());
				sprᨃ.ᜁ(array, 12, 1);
				sprᨃ.ᜁ(array, 14, num3);
				num = 4;
			}
			return;
		}
		}
	}

	// Token: 0x06004513 RID: 17683 RVA: 0x00374F30 File Offset: 0x00373F30
	private new void ᜂ()
	{
		switch (0)
		{
		default:
		{
			int num = 1;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (false)
					{
					}
					byte[] array;
					byte[] array2;
					int num2;
					int num3;
					switch (num)
					{
					case 0:
						return;
					case 2:
						for (;;)
						{
							try
							{
								this.ᜀ.Write(array, 0, 14);
								goto IL_0087;
							}
							catch (Exception ex)
							{
								this.ᜀ.ᜀ(0, J_MESSAGE_CODE.JERR_FILE_WRITE, new object[] { ex.Message });
								this.ᜀ.ᜀ(J_MESSAGE_CODE.JERR_FILE_WRITE);
								goto IL_0087;
							}
							goto IL_0121;
							try
							{
								IL_0087:
								if (true)
								{
								}
								this.ᜀ.Write(array2, 0, 12);
								goto IL_0137;
							}
							catch (Exception ex2)
							{
								this.ᜀ.ᜀ(0, J_MESSAGE_CODE.JERR_FILE_WRITE, new object[] { ex2.Message });
								this.ᜀ.ᜀ(J_MESSAGE_CODE.JERR_FILE_WRITE);
								goto IL_0137;
							}
						}
						break;
					case 3:
						if (this.ᜀ.ᜩ())
						{
							num = 7;
							continue;
						}
						num2 = 24;
						num3 = 0;
						num = 5;
						continue;
					case 4:
						goto IL_019B;
					case 5:
						goto IL_019B;
					case 6:
						this.ᜀ(num3, 3);
						num = 0;
						continue;
					case 7:
						goto IL_0121;
					case 8:
						num = 3;
						continue;
					case 9:
						goto IL_019B;
					case 10:
						if (num3 > 0)
						{
							num = 6;
							continue;
						}
						return;
					}
					if (this.ᜀ.ᜑ() == J_COLOR_SPACE.JCS_RGB)
					{
						num = 8;
						continue;
					}
					num2 = 8;
					num3 = 256;
					num = 4;
					continue;
					IL_0121:
					num2 = 8;
					num3 = 256;
					num = 9;
					continue;
					IL_019B:
					int num4 = 26 + num3 * 3;
					int num5 = num4 + this.ᜅ * this.ᜀ.\u1733();
					array = new byte[14];
					array2 = new byte[12];
					array[0] = 66;
					array[1] = 77;
					sprᨃ.ᜀ(array, 2, num5);
					sprᨃ.ᜀ(array, 10, num4);
					sprᨃ.ᜁ(array2, 0, 12);
					sprᨃ.ᜁ(array2, 4, this.ᜀ.\u1735());
					sprᨃ.ᜁ(array2, 6, this.ᜀ.\u1733());
					sprᨃ.ᜁ(array2, 8, 1);
					sprᨃ.ᜁ(array2, 10, num2);
					num = 2;
					continue;
				}
				}
				IL_0137:
				num = 10;
			}
			return;
		}
		}
	}

	// Token: 0x06004514 RID: 17684 RVA: 0x003751D0 File Offset: 0x003741D0
	private new void ᜀ(int A_0, int A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				byte[][] array = this.ᜀ.ᜠ();
				int num = this.ᜀ.\u171C();
				int num2 = 0;
				int num3 = 28;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						num2 = 0;
						num3 = 29;
						continue;
					case 1:
						goto IL_00E7;
					case 2:
						goto IL_010F;
					case 3:
						if (this.ᜀ.\u1713() == 3)
						{
							num3 = 0;
							continue;
						}
						num2 = 0;
						num3 = 20;
						continue;
					case 4:
						if (num2 >= num)
						{
							num3 = 26;
							continue;
						}
						this.ᜀ.WriteByte(array[2][num2]);
						this.ᜀ.WriteByte(array[1][num2]);
						this.ᜀ.WriteByte(array[0][num2]);
						num3 = 16;
						continue;
					case 5:
						this.ᜀ.WriteByte(0);
						num3 = 14;
						continue;
					case 6:
						return;
					case 7:
						this.ᜀ.ᜀ(1026, new object[] { num2 });
						num3 = 8;
						continue;
					case 8:
						goto IL_026D;
					case 9:
						num3 = 3;
						continue;
					case 10:
						if (num2 >= 256)
						{
							num3 = 31;
							continue;
						}
						this.ᜀ.WriteByte((byte)num2);
						this.ᜀ.WriteByte((byte)num2);
						this.ᜀ.WriteByte((byte)num2);
						num3 = 32;
						continue;
					case 11:
						this.ᜀ.WriteByte(0);
						num3 = 1;
						continue;
					case 12:
						goto IL_03AA;
					case 13:
						goto IL_0458;
					case 14:
						goto IL_01F0;
					case 15:
						if (A_1 == 4)
						{
							goto IL_015B;
						}
						goto IL_01F0;
					case 16:
						if (true)
						{
						}
						if (A_1 == 4)
						{
							num3 = 22;
							continue;
						}
						goto IL_010F;
					case 17:
						goto IL_0434;
					case 18:
						goto IL_0213;
					case 19:
						goto IL_0458;
					case 20:
						goto IL_0434;
					case 21:
						num3 = 19;
						continue;
					case 22:
						this.ᜀ.WriteByte(0);
						num3 = 2;
						continue;
					case 23:
						goto IL_026D;
					case 24:
						if (num2 >= num)
						{
							num3 = 21;
							continue;
						}
						this.ᜀ.WriteByte(array[0][num2]);
						this.ᜀ.WriteByte(array[0][num2]);
						this.ᜀ.WriteByte(array[0][num2]);
						num3 = 33;
						continue;
					case 25:
						if (num2 > A_0)
						{
							num3 = 7;
							continue;
						}
						goto IL_026D;
					case 26:
						num3 = 13;
						continue;
					case 27:
						goto IL_01C8;
					case 28:
						if (array != null)
						{
							num3 = 9;
							continue;
						}
						num2 = 0;
						num3 = 27;
						continue;
					case 29:
						goto IL_0213;
					case 30:
						if (num2 >= A_0)
						{
							num3 = 6;
							continue;
						}
						this.ᜀ.WriteByte(0);
						this.ᜀ.WriteByte(0);
						this.ᜀ.WriteByte(0);
						num3 = 15;
						continue;
					case 31:
						goto IL_0458;
					case 32:
						if (A_1 == 4)
						{
							num3 = 11;
							continue;
						}
						goto IL_00E7;
					case 33:
						if (A_1 == 4)
						{
							num3 = 35;
							continue;
						}
						goto IL_03AA;
					case 34:
						goto IL_01C8;
					case 35:
						this.ᜀ.WriteByte(0);
						num3 = 12;
						continue;
					}
					break;
					IL_00E7:
					num2++;
					num3 = 34;
					continue;
					IL_010F:
					num2++;
					num3 = 18;
					continue;
					IL_015B:
					num3 = 5;
					continue;
					IL_0213:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_015B;
					default:
						if (false)
						{
						}
						num3 = 4;
						continue;
					}
					IL_01C8:
					num3 = 10;
					continue;
					IL_01F0:
					num2++;
					num3 = 23;
					continue;
					IL_026D:
					num3 = 30;
					continue;
					IL_03AA:
					num2++;
					num3 = 17;
					continue;
					IL_0434:
					num3 = 24;
					continue;
					IL_0458:
					num3 = 25;
				}
			}
			return;
		}
	}

	// Token: 0x06004515 RID: 17685 RVA: 0x0037565C File Offset: 0x0037465C
	private new static void ᜁ(byte[] A_0, int A_1, int A_2)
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
		A_0[A_1] = (byte)(A_2 & 255);
		A_0[A_1 + 1] = (byte)((A_2 >> 8) & 255);
	}

	// Token: 0x06004516 RID: 17686 RVA: 0x003756B4 File Offset: 0x003746B4
	private new static void ᜀ(byte[] A_0, int A_1, int A_2)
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
		A_0[A_1] = (byte)(A_2 & 255);
		A_0[A_1 + 1] = (byte)((A_2 >> 8) & 255);
		A_0[A_1 + 2] = (byte)((A_2 >> 16) & 255);
		A_0[A_1 + 3] = (byte)((A_2 >> 24) & 255);
	}

	// Token: 0x04003195 RID: 12693
	private new spr\u1A55 ᜀ;

	// Token: 0x04003196 RID: 12694
	private new bool ᜁ;

	// Token: 0x04003197 RID: 12695
	private new bool ᜂ;

	// Token: 0x04003198 RID: 12696
	private spr\u2544<byte> ᜃ;

	// Token: 0x04003199 RID: 12697
	private int ᜄ;

	// Token: 0x0400319A RID: 12698
	private int ᜅ;

	// Token: 0x0400319B RID: 12699
	private int ᜆ;

	// Token: 0x0400319C RID: 12700
	private int ᜇ;
}
