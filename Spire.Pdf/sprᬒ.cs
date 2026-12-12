using System;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;

// Token: 0x02000A1E RID: 2590
internal class sprᬒ
{
	// Token: 0x06004FF5 RID: 20469 RVA: 0x00409780 File Offset: 0x00408780
	public sprᬒ(spr\u207A A_0)
	{
		this.ᜍ = A_0;
		this.ᜎ = true;
		switch (A_0.ᜎ)
		{
		case J_COLOR_SPACE.JCS_GRAYSCALE:
			if (A_0.ᜍ != 1)
			{
				A_0.ᜀ(J_MESSAGE_CODE.JERR_BAD_IN_COLORSPACE);
			}
			break;
		case J_COLOR_SPACE.JCS_RGB:
		case J_COLOR_SPACE.JCS_YCbCr:
			if (A_0.ᜍ != 3)
			{
				A_0.ᜀ(J_MESSAGE_CODE.JERR_BAD_IN_COLORSPACE);
			}
			break;
		case J_COLOR_SPACE.JCS_CMYK:
		case J_COLOR_SPACE.JCS_YCCK:
			if (A_0.ᜍ != 4)
			{
				A_0.ᜀ(J_MESSAGE_CODE.JERR_BAD_IN_COLORSPACE);
			}
			break;
		default:
			if (A_0.ᜍ < 1)
			{
				A_0.ᜀ(J_MESSAGE_CODE.JERR_BAD_IN_COLORSPACE);
			}
			break;
		}
		this.ᜀ();
		switch (A_0.ᜑ)
		{
		case J_COLOR_SPACE.JCS_GRAYSCALE:
			if (A_0.ᜐ != 1)
			{
				A_0.ᜀ(J_MESSAGE_CODE.JERR_BAD_J_COLORSPACE);
			}
			if (A_0.ᜎ == J_COLOR_SPACE.JCS_GRAYSCALE)
			{
				this.ᜐ = true;
				return;
			}
			if (A_0.ᜎ == J_COLOR_SPACE.JCS_RGB)
			{
				this.ᜎ = false;
				this.\u1712 = true;
				return;
			}
			if (A_0.ᜎ == J_COLOR_SPACE.JCS_YCbCr)
			{
				this.ᜐ = true;
				return;
			}
			A_0.ᜀ(J_MESSAGE_CODE.JERR_CONVERSION_NOTIMPL);
			return;
		case J_COLOR_SPACE.JCS_RGB:
			if (A_0.ᜐ != 3)
			{
				A_0.ᜀ(J_MESSAGE_CODE.JERR_BAD_J_COLORSPACE);
			}
			if (A_0.ᜎ == J_COLOR_SPACE.JCS_RGB)
			{
				this.ᜑ = true;
				return;
			}
			A_0.ᜀ(J_MESSAGE_CODE.JERR_CONVERSION_NOTIMPL);
			return;
		case J_COLOR_SPACE.JCS_YCbCr:
			if (A_0.ᜐ != 3)
			{
				A_0.ᜀ(J_MESSAGE_CODE.JERR_BAD_J_COLORSPACE);
			}
			if (A_0.ᜎ == J_COLOR_SPACE.JCS_RGB)
			{
				this.ᜎ = false;
				this.\u1713 = true;
				return;
			}
			if (A_0.ᜎ == J_COLOR_SPACE.JCS_YCbCr)
			{
				this.ᜑ = true;
				return;
			}
			A_0.ᜀ(J_MESSAGE_CODE.JERR_CONVERSION_NOTIMPL);
			return;
		case J_COLOR_SPACE.JCS_CMYK:
			if (A_0.ᜐ != 4)
			{
				A_0.ᜀ(J_MESSAGE_CODE.JERR_BAD_J_COLORSPACE);
			}
			if (A_0.ᜎ == J_COLOR_SPACE.JCS_CMYK)
			{
				this.ᜑ = true;
				return;
			}
			A_0.ᜀ(J_MESSAGE_CODE.JERR_CONVERSION_NOTIMPL);
			return;
		case J_COLOR_SPACE.JCS_YCCK:
			if (A_0.ᜐ != 4)
			{
				A_0.ᜀ(J_MESSAGE_CODE.JERR_BAD_J_COLORSPACE);
			}
			if (A_0.ᜎ == J_COLOR_SPACE.JCS_CMYK)
			{
				this.ᜎ = false;
				this.ᜏ = true;
				return;
			}
			if (A_0.ᜎ == J_COLOR_SPACE.JCS_YCCK)
			{
				this.ᜑ = true;
				return;
			}
			A_0.ᜀ(J_MESSAGE_CODE.JERR_CONVERSION_NOTIMPL);
			return;
		default:
			if (A_0.ᜑ == A_0.ᜎ)
			{
				if (A_0.ᜐ == A_0.ᜍ)
				{
					goto IL_0299;
				}
			}
			A_0.ᜀ(J_MESSAGE_CODE.JERR_CONVERSION_NOTIMPL);
			IL_0299:
			this.ᜑ = true;
			return;
		}
	}

	// Token: 0x06004FF6 RID: 20470 RVA: 0x00409A30 File Offset: 0x00408A30
	public void ᜂ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜁ();
				num = 1;
				continue;
			case 1:
				goto IL_0046;
			}
			goto IL_001C;
			IL_002C:
			num = 0;
			continue;
			IL_001C:
			if (true)
			{
			}
			if (!this.ᜎ)
			{
				goto IL_002C;
			}
			IL_0046:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_002C;
			default:
				goto IL_005C;
			}
		}
		IL_005C:
		if (false)
		{
		}
	}

	// Token: 0x06004FF7 RID: 20471 RVA: 0x00409AAC File Offset: 0x00408AAC
	public void ᜅ(byte[][] A_0, int A_1, byte[][][] A_2, int A_3, int A_4)
	{
		int num = 7;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0133;
				}
				break;
			case 1:
				goto IL_0118;
			case 2:
				if (this.\u1713)
				{
					num = 9;
					continue;
				}
				num = 6;
				continue;
			case 3:
				goto IL_00B9;
			case 4:
				if (true)
				{
				}
				if (this.ᜐ)
				{
					num = 0;
					continue;
				}
				num = 5;
				continue;
			case 5:
				if (this.\u1712)
				{
					num = 1;
					continue;
				}
				num = 2;
				continue;
			case 6:
				if (this.ᜑ)
				{
					num = 3;
					continue;
				}
				goto IL_0147;
			case 8:
				goto IL_0048;
			case 9:
				goto IL_00E7;
			}
			IL_0038:
			if (this.ᜏ)
			{
				num = 8;
				continue;
			}
			num = 4;
			continue;
			goto IL_0038;
		}
		IL_0048:
		this.ᜂ(A_0, A_1, A_2, A_3, A_4);
		return;
		IL_00B9:
		this.ᜀ(A_0, A_1, A_2, A_3, A_4);
		return;
		IL_00E7:
		this.ᜄ(A_0, A_1, A_2, A_3, A_4);
		return;
		IL_0118:
		this.ᜃ(A_0, A_1, A_2, A_3, A_4);
		return;
		IL_0133:
		if (false)
		{
		}
		this.ᜁ(A_0, A_1, A_2, A_3, A_4);
		return;
		IL_0147:
		this.ᜍ.ᜀ(J_MESSAGE_CODE.JERR_CONVERSION_NOTIMPL);
	}

	// Token: 0x06004FF8 RID: 20472 RVA: 0x00409C10 File Offset: 0x00408C10
	private void ᜁ()
	{
		for (;;)
		{
			this.\u1714 = new int[2048];
			int i = 0;
			int num = 1;
			for (;;)
			{
				IL_0002:
				switch (num)
				{
				case 0:
					goto IL_0037;
				case 1:
					goto IL_0037;
				case 2:
					while (i <= 255)
					{
						this.\u1714[i] = sprᬒ.ᜀ(0.299) * i;
						this.\u1714[i + 256] = sprᬒ.ᜀ(0.587) * i;
						this.\u1714[i + 512] = sprᬒ.ᜀ(0.114) * i + 32768;
						this.\u1714[i + 768] = -sprᬒ.ᜀ(0.16874) * i;
						this.\u1714[i + 1024] = -sprᬒ.ᜀ(0.33126) * i;
						this.\u1714[i + 1280] = sprᬒ.ᜀ(0.5) * i + 8388608 + 32768 - 1;
						this.\u1714[i + 1536] = -sprᬒ.ᜀ(0.41869) * i;
						this.\u1714[i + 1792] = -sprᬒ.ᜀ(0.08131) * i;
						i++;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num = 0;
							goto IL_0002;
						}
					}
					num = 3;
					continue;
				case 3:
					return;
				}
				break;
				IL_0037:
				num = 2;
			}
		}
	}

	// Token: 0x06004FF9 RID: 20473 RVA: 0x00409DB8 File Offset: 0x00408DB8
	private void ᜀ()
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
		this.ᜏ = false;
		this.ᜐ = false;
		this.ᜑ = false;
		this.\u1712 = false;
		this.\u1713 = false;
	}

	// Token: 0x06004FFA RID: 20474 RVA: 0x00409E18 File Offset: 0x00408E18
	private static int ᜀ(double A_0)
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
		return (int)(A_0 * 65536.0 + 0.5);
	}

	// Token: 0x06004FFB RID: 20475 RVA: 0x00409E6C File Offset: 0x00408E6C
	private void ᜄ(byte[][] A_0, int A_1, byte[][][] A_2, int A_3, int A_4)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = this.ᜍ.ᜋ;
				int num2 = 0;
				int num3 = 5;
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						int num4;
						if (num4 >= num)
						{
							num3 = 7;
							continue;
						}
						int num6;
						int num5 = (int)A_0[A_1 + num2][num6];
						int num7 = (int)A_0[A_1 + num2][num6 + 1];
						int num8 = (int)A_0[A_1 + num2][num6 + 2];
						num6 += 3;
						A_2[0][A_3][num4] = (byte)(this.\u1714[num5] + this.\u1714[num7 + 256] + this.\u1714[num8 + 512] >> 16);
						A_2[1][A_3][num4] = (byte)(this.\u1714[num5 + 768] + this.\u1714[num7 + 1024] + this.\u1714[num8 + 1280] >> 16);
						A_2[2][A_3][num4] = (byte)(this.\u1714[num5 + 1280] + this.\u1714[num7 + 1536] + this.\u1714[num8 + 1792] >> 16);
						num4++;
						num3 = 1;
						continue;
					}
					case 1:
						goto IL_0070;
					case 2:
						goto IL_0070;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_008F;
						default:
							goto IL_00D6;
						}
						break;
					case 4:
						if (true)
						{
						}
						goto IL_00A0;
					case 5:
						goto IL_00A0;
					case 6:
					{
						if (num2 >= A_4)
						{
							num3 = 3;
							continue;
						}
						int num6 = 0;
						int num4 = 0;
						goto IL_008F;
					}
					case 7:
						A_3++;
						num2++;
						num3 = 4;
						continue;
					}
					break;
					IL_0070:
					num3 = 0;
					continue;
					IL_008F:
					num3 = 2;
					continue;
					IL_00A0:
					num3 = 6;
				}
			}
			IL_00D6:
			if (false)
			{
			}
			return;
		}
	}

	// Token: 0x06004FFC RID: 20476 RVA: 0x0040A048 File Offset: 0x00409048
	private void ᜃ(byte[][] A_0, int A_1, byte[][][] A_2, int A_3, int A_4)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = this.ᜍ.ᜋ;
				int num2 = 0;
				int num3 = 0;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_0097;
					case 1:
						goto IL_006D;
					case 2:
					{
						if (num2 >= A_4)
						{
							num3 = 7;
							continue;
						}
						int num4 = 0;
						int num5 = 0;
						goto IL_0089;
					}
					case 3:
					{
						int num5;
						if (num5 >= num)
						{
							num3 = 5;
							continue;
						}
						int num4;
						int num6 = (int)A_0[A_1 + num2][num4];
						int num7 = (int)A_0[A_1 + num2][num4 + 1];
						int num8 = (int)A_0[A_1 + num2][num4 + 2];
						num4 += 3;
						A_2[0][A_3][num5] = (byte)(this.\u1714[num6] + this.\u1714[num7 + 256] + this.\u1714[num8 + 512] >> 16);
						num5++;
						num3 = 1;
						continue;
					}
					case 4:
						goto IL_006D;
					case 5:
						A_3++;
						num2++;
						if (true)
						{
						}
						num3 = 6;
						continue;
					case 6:
						goto IL_0097;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0089;
						default:
							goto IL_00CA;
						}
						break;
					}
					break;
					IL_006D:
					num3 = 3;
					continue;
					IL_0089:
					num3 = 4;
					continue;
					IL_0097:
					num3 = 2;
				}
			}
			IL_00CA:
			if (false)
			{
			}
			return;
		}
	}

	// Token: 0x06004FFD RID: 20477 RVA: 0x0040A1A0 File Offset: 0x004091A0
	private void ᜂ(byte[][] A_0, int A_1, byte[][][] A_2, int A_3, int A_4)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = this.ᜍ.ᜋ;
				int num2 = 0;
				int num3 = 1;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_0068;
					case 1:
						goto IL_0095;
					case 2:
						goto IL_0068;
					case 3:
					{
						if (num2 >= A_4)
						{
							num3 = 6;
							continue;
						}
						int num4 = 0;
						int num5 = 0;
						goto IL_0087;
					}
					case 4:
						A_3++;
						num2++;
						num3 = 5;
						continue;
					case 5:
						goto IL_0095;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0087;
						default:
							goto IL_00D3;
						}
						break;
					case 7:
					{
						int num5;
						if (num5 >= num)
						{
							num3 = 4;
							continue;
						}
						int num4;
						int num6 = (int)(byte.MaxValue - A_0[A_1 + num2][num4]);
						int num7 = (int)(byte.MaxValue - A_0[A_1 + num2][num4 + 1]);
						int num8 = (int)(byte.MaxValue - A_0[A_1 + num2][num4 + 2]);
						A_2[3][A_3][num5] = A_0[A_1 + num2][num4 + 3];
						num4 += 4;
						A_2[0][A_3][num5] = (byte)(this.\u1714[num6] + this.\u1714[num7 + 256] + this.\u1714[num8 + 512] >> 16);
						A_2[1][A_3][num5] = (byte)(this.\u1714[num6 + 768] + this.\u1714[num7 + 1024] + this.\u1714[num8 + 1280] >> 16);
						A_2[2][A_3][num5] = (byte)(this.\u1714[num6 + 1280] + this.\u1714[num7 + 1536] + this.\u1714[num8 + 1792] >> 16);
						num5++;
						num3 = 0;
						continue;
					}
					}
					break;
					IL_0068:
					num3 = 7;
					continue;
					IL_0087:
					num3 = 2;
					continue;
					IL_0095:
					if (true)
					{
					}
					num3 = 3;
				}
			}
			IL_00D3:
			if (false)
			{
			}
			return;
		}
	}

	// Token: 0x06004FFE RID: 20478 RVA: 0x0040A39C File Offset: 0x0040939C
	private void ᜁ(byte[][] A_0, int A_1, byte[][][] A_2, int A_3, int A_4)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = this.ᜍ.ᜋ;
				int num2 = this.ᜍ.ᜍ;
				int num3 = 0;
				int num4 = 2;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0097;
						default:
							goto IL_00D8;
						}
						break;
					case 1:
						goto IL_0079;
					case 2:
						goto IL_00A5;
					case 3:
						goto IL_00A5;
					case 4:
					{
						if (num3 >= A_4)
						{
							num4 = 0;
							continue;
						}
						int num5 = 0;
						int num6 = 0;
						goto IL_0097;
					}
					case 5:
						goto IL_0079;
					case 6:
						if (true)
						{
						}
						A_3++;
						num3++;
						num4 = 3;
						continue;
					case 7:
					{
						int num6;
						if (num6 >= num)
						{
							num4 = 6;
							continue;
						}
						int num5;
						A_2[0][A_3][num6] = A_0[A_1 + num3][num5];
						num5 += num2;
						num6++;
						num4 = 1;
						continue;
					}
					}
					break;
					IL_0079:
					num4 = 7;
					continue;
					IL_0097:
					num4 = 5;
					continue;
					IL_00A5:
					num4 = 4;
				}
			}
			IL_00D8:
			if (false)
			{
			}
			return;
		}
	}

	// Token: 0x06004FFF RID: 20479 RVA: 0x0040A4C0 File Offset: 0x004094C0
	private void ᜀ(byte[][] A_0, int A_1, byte[][][] A_2, int A_3, int A_4)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = this.ᜍ.ᜐ;
				int num2 = this.ᜍ.ᜋ;
				int num3 = 0;
				int num4 = 11;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						goto IL_006C;
					case 1:
						goto IL_006C;
					case 2:
						goto IL_00F4;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AA;
						}
						if (false)
						{
						}
						goto IL_00F4;
					case 4:
					{
						if (true)
						{
						}
						int num5;
						num5++;
						num4 = 1;
						continue;
					}
					case 5:
					{
						if (num3 >= A_4)
						{
							num4 = 7;
							continue;
						}
						int num5 = 0;
						num4 = 0;
						continue;
					}
					case 6:
						goto IL_00AA;
					case 7:
						return;
					case 8:
					{
						int num6;
						if (num6 >= num2)
						{
							num4 = 4;
							continue;
						}
						int num5;
						int num7;
						A_2[num5][A_3][num6] = A_0[A_1 + num3][num7 + num5];
						num7 += num;
						num6++;
						num4 = 3;
						continue;
					}
					case 9:
						A_3++;
						num3++;
						num4 = 6;
						continue;
					case 10:
					{
						int num5;
						if (num5 >= num)
						{
							num4 = 9;
							continue;
						}
						int num7 = 0;
						int num6 = 0;
						num4 = 2;
						continue;
					}
					case 11:
						goto IL_00AA;
					}
					break;
					IL_006C:
					num4 = 10;
					continue;
					IL_00AA:
					num4 = 5;
					continue;
					IL_00F4:
					num4 = 8;
				}
			}
			return;
		}
	}

	// Token: 0x040039BF RID: 14783
	private const int ᜀ = 16;

	// Token: 0x040039C0 RID: 14784
	private const int ᜁ = 8388608;

	// Token: 0x040039C1 RID: 14785
	private const int ᜂ = 32768;

	// Token: 0x040039C2 RID: 14786
	private const int ᜃ = 0;

	// Token: 0x040039C3 RID: 14787
	private const int ᜄ = 256;

	// Token: 0x040039C4 RID: 14788
	private const int ᜅ = 512;

	// Token: 0x040039C5 RID: 14789
	private const int ᜆ = 768;

	// Token: 0x040039C6 RID: 14790
	private const int ᜇ = 1024;

	// Token: 0x040039C7 RID: 14791
	private const int ᜈ = 1280;

	// Token: 0x040039C8 RID: 14792
	private const int ᜉ = 1280;

	// Token: 0x040039C9 RID: 14793
	private const int ᜊ = 1536;

	// Token: 0x040039CA RID: 14794
	private const int ᜋ = 1792;

	// Token: 0x040039CB RID: 14795
	private const int ᜌ = 2048;

	// Token: 0x040039CC RID: 14796
	private spr\u207A ᜍ;

	// Token: 0x040039CD RID: 14797
	private bool ᜎ;

	// Token: 0x040039CE RID: 14798
	private bool ᜏ;

	// Token: 0x040039CF RID: 14799
	private bool ᜐ;

	// Token: 0x040039D0 RID: 14800
	private bool ᜑ;

	// Token: 0x040039D1 RID: 14801
	private bool \u1712;

	// Token: 0x040039D2 RID: 14802
	private bool \u1713;

	// Token: 0x040039D3 RID: 14803
	private int[] \u1714;
}
