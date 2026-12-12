using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;
using Spire.Pdf.General.Render.Decode.Tiff.Enums;
using Spire.Pdf.General.Render.Decode.Tiff.Internal;

// Token: 0x0200059A RID: 1434
internal class spr\u1D67 : spr\u22FB
{
	// Token: 0x06002939 RID: 10553 RVA: 0x001FE710 File Offset: 0x001FD710
	public spr\u1D67(sprὋ A_0, Compression A_1, string A_2)
		: base(A_0, A_1, A_2)
	{
		this.\u1717 = new spr\u1DFA();
	}

	// Token: 0x0600293A RID: 10554 RVA: 0x001FE740 File Offset: 0x001FD740
	private void \u1717()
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
		this.ᜅ = null;
		this.ᜆ = null;
		this.ᜇ = null;
		this.ᜈ = 0;
		this.ᜉ = 0;
		this.ᜊ = null;
		this.ᜋ = 0;
		this.ᜌ = 0;
		this.ᜍ = JpegColorMode.RAW;
		this.ᜎ = JpegTablesMode.NONE;
		this.ᜏ = false;
		this.ᜐ = 0;
		this.ᜑ = null;
		this.\u1712 = 0;
		this.\u1713 = null;
		this.\u1715 = false;
		this.\u1716 = false;
		this.\u1719 = false;
		this.\u171A = null;
		this.\u171B = Photometric.MINISWHITE;
		this.\u171C = 0;
		this.\u171D = new byte[10][][];
		this.\u171E = 0;
		this.ᜟ = 0;
	}

	// Token: 0x0600293B RID: 10555 RVA: 0x001FE82C File Offset: 0x001FD82C
	public override bool ᜀ()
	{
		for (;;)
		{
			for (;;)
			{
				this.ᜀ.ᜁ(spr\u1D67.\u1714, spr\u1D67.\u1714.Length);
				this.\u1717();
				this.\u171A = new sprᯥ(this);
				this.\u1718 = this.ᜀ.ᜰ;
				this.ᜀ.ᜰ = this.\u1717;
				this.ᜌ = 75;
				this.ᜍ = JpegColorMode.RGB;
				this.ᜎ = (JpegTablesMode)3;
				this.ᜀ.ᜡ |= TiffFlags.NOBITREV;
				if (true)
				{
				}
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
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (this.ᜀ.ᜢ == 0U)
							{
								num = 2;
								continue;
							}
							goto IL_0108;
						case 1:
							goto IL_0106;
						case 2:
							this.ᜋ = 2000;
							this.ᜊ = new byte[this.ᜋ];
							num = 1;
							continue;
						}
						break;
					}
					break;
				}
				}
			}
		}
		IL_0106:
		IL_0108:
		this.ᜀ.ᜐ(39);
		return true;
	}

	// Token: 0x0600293C RID: 10556 RVA: 0x001FE950 File Offset: 0x001FD950
	public override bool ᜂ()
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
		return true;
	}

	// Token: 0x0600293D RID: 10557 RVA: 0x001FE98C File Offset: 0x001FD98C
	public override bool ᜁ()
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
		return true;
	}

	// Token: 0x0600293E RID: 10558 RVA: 0x001FE9C8 File Offset: 0x001FD9C8
	public override bool ᜌ()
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
		return this.\u1712();
	}

	// Token: 0x0600293F RID: 10559 RVA: 0x001FEA0C File Offset: 0x001FDA0C
	public override bool ᜁ(short A_0)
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
		return this.ᜂ(A_0);
	}

	// Token: 0x06002940 RID: 10560 RVA: 0x001FEA50 File Offset: 0x001FDA50
	public override bool ᜄ(byte[] A_0, int A_1, int A_2, short A_3)
	{
		if (this.\u1715)
		{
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
				break;
			}
			return this.ᜈ(A_0, A_1, A_2, A_3);
		}
		return this.ᜉ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x06002941 RID: 10561 RVA: 0x001FEAAC File Offset: 0x001FDAAC
	public override bool ᜂ(byte[] A_0, int A_1, int A_2, short A_3)
	{
		if (this.\u1715)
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
				if (true)
				{
				}
				break;
			}
			return this.ᜈ(A_0, A_1, A_2, A_3);
		}
		return this.ᜉ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x06002942 RID: 10562 RVA: 0x001FEB08 File Offset: 0x001FDB08
	public override bool ᜃ(byte[] A_0, int A_1, int A_2, short A_3)
	{
		if (this.\u1715)
		{
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				break;
			}
			return this.ᜈ(A_0, A_1, A_2, A_3);
		}
		return this.ᜉ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x06002943 RID: 10563 RVA: 0x001FEB64 File Offset: 0x001FDB64
	public override bool ᜋ()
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
		return this.\u1716();
	}

	// Token: 0x06002944 RID: 10564 RVA: 0x001FEBA8 File Offset: 0x001FDBA8
	public override bool ᜀ(short A_0)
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
		return this.ᜃ(A_0);
	}

	// Token: 0x06002945 RID: 10565 RVA: 0x001FEBEC File Offset: 0x001FDBEC
	public override bool ᜈ()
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
		return this.\u1715();
	}

	// Token: 0x06002946 RID: 10566 RVA: 0x001FEC30 File Offset: 0x001FDC30
	public override bool ᜁ(byte[] A_0, int A_1, int A_2, short A_3)
	{
		if (this.\u1716)
		{
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				break;
			}
			return this.ᜀ(A_0, A_1, A_2, A_3);
		}
		return this.ᜇ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x06002947 RID: 10567 RVA: 0x001FEC8C File Offset: 0x001FDC8C
	public override bool ᜆ(byte[] A_0, int A_1, int A_2, short A_3)
	{
		if (this.\u1716)
		{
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
				break;
			}
			return this.ᜀ(A_0, A_1, A_2, A_3);
		}
		return this.ᜇ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x06002948 RID: 10568 RVA: 0x001FECE8 File Offset: 0x001FDCE8
	public override bool ᜅ(byte[] A_0, int A_1, int A_2, short A_3)
	{
		if (this.\u1716)
		{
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
				break;
			}
			return this.ᜀ(A_0, A_1, A_2, A_3);
		}
		return this.ᜇ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x06002949 RID: 10569 RVA: 0x001FED44 File Offset: 0x001FDD44
	public override void ᜉ()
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
		this.\u1714();
	}

	// Token: 0x0600294A RID: 10570 RVA: 0x001FED88 File Offset: 0x001FDD88
	public override int ᜃ(int A_0)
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
		return this.ᜂ(A_0);
	}

	// Token: 0x0600294B RID: 10571 RVA: 0x001FEDCC File Offset: 0x001FDDCC
	public override void ᜁ(ref int A_0, ref int A_1)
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
		this.ᜀ(ref A_0, ref A_1);
	}

	// Token: 0x0600294C RID: 10572 RVA: 0x001FEE10 File Offset: 0x001FDE10
	public new bool ᜀ(bool A_0, bool A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int[] array = null;
				bool flag = true;
				int num = 27;
				for (;;)
				{
					sprᨌ[] array2;
					switch (num)
					{
					case 0:
						flag = array[0] == 0;
						num = 36;
						continue;
					case 1:
						if (!this.ᜀ.ᜧ())
						{
							num = 6;
							continue;
						}
						goto IL_0111;
					case 2:
						goto IL_0296;
					case 3:
						if (array != null)
						{
							num = 0;
							continue;
						}
						goto IL_0111;
					case 4:
						goto IL_01BA;
					case 5:
						array = array2[0].ᜊ();
						num = 35;
						continue;
					case 6:
						num = 45;
						continue;
					case 7:
						goto IL_0296;
					case 8:
						if (this.ᜇ.ᜂ())
						{
							num = 10;
							continue;
						}
						goto IL_0149;
					case 9:
						num = 28;
						continue;
					case 10:
						this.ᜅ();
						num = 21;
						continue;
					case 11:
						num = 8;
						continue;
					case 12:
					{
						if (flag)
						{
							num = 23;
							continue;
						}
						bool flag2 = true;
						num = 37;
						continue;
					}
					case 13:
						if (!this.ᜑ())
						{
							num = 26;
							continue;
						}
						goto IL_04C2;
					case 14:
						goto IL_0296;
					case 15:
						if (A_1)
						{
							num = 18;
							continue;
						}
						num = 42;
						continue;
					case 16:
						goto IL_035D;
					case 17:
					{
						bool flag2 = false;
						num = 7;
						continue;
					}
					case 18:
					{
						bool flag2 = true;
						num = 14;
						continue;
					}
					case 19:
						flag = array[0] == 0;
						num = 43;
						continue;
					case 20:
						if (!this.ᜐ())
						{
							num = 39;
							continue;
						}
						goto IL_04C2;
					case 21:
						goto IL_01BA;
					case 22:
					{
						bool flag2;
						if (flag2)
						{
							num = 41;
							continue;
						}
						num = 13;
						continue;
					}
					case 23:
					{
						bool flag2 = false;
						num = 2;
						continue;
					}
					case 24:
						if (this.ᜀ.ᜠ == 0)
						{
							num = 32;
							continue;
						}
						num = 12;
						continue;
					case 25:
						num = 38;
						continue;
					case 26:
						goto IL_04B5;
					case 27:
						if (this.\u1719)
						{
							num = 34;
							continue;
						}
						goto IL_035D;
					case 28:
						if (!this.ᜇ.ᜂ())
						{
							num = 40;
							continue;
						}
						return true;
					case 29:
						array = array2[0].ᜊ();
						num = 3;
						continue;
					case 30:
						if (A_0)
						{
							num = 11;
							continue;
						}
						goto IL_0149;
					case 31:
						if (A_1)
						{
							num = 9;
							continue;
						}
						return true;
					case 32:
					{
						bool flag2 = true;
						num = 44;
						continue;
					}
					case 33:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							if (!this.ᜀ.ᜧ())
							{
								goto IL_02DC;
							}
							break;
						}
						num = 25;
						continue;
					case 34:
						num = 30;
						continue;
					case 35:
						if (array != null)
						{
							num = 19;
							continue;
						}
						goto IL_02DC;
					case 36:
						goto IL_0111;
					case 37:
						goto IL_0296;
					case 38:
						if (array2 != null)
						{
							num = 5;
							continue;
						}
						goto IL_02DC;
					case 39:
						return false;
					case 40:
						this.ᜅ();
						num = 4;
						continue;
					case 41:
						num = 20;
						continue;
					case 42:
						if (A_0)
						{
							num = 17;
							continue;
						}
						num = 24;
						continue;
					case 43:
						goto IL_02DC;
					case 44:
						goto IL_0296;
					case 45:
						if (array2 != null)
						{
							num = 29;
							continue;
						}
						goto IL_0111;
					}
					break;
					IL_0111:
					num = 15;
					continue;
					IL_0149:
					num = 31;
					continue;
					IL_01BA:
					this.\u1719 = false;
					num = 16;
					continue;
					IL_0296:
					num = 22;
					continue;
					IL_02DC:
					array2 = this.ᜀ.ᜃ(TiffTag.STRIPBYTECOUNTS);
					num = 1;
					continue;
					IL_035D:
					array2 = this.ᜀ.ᜃ(TiffTag.TILEBYTECOUNTS);
					num = 33;
				}
			}
			return true;
			IL_04B5:
			if (true)
			{
			}
			return false;
			IL_04C2:
			this.\u1719 = true;
			return true;
		}
	}

	// Token: 0x0600294D RID: 10573 RVA: 0x001FF2E8 File Offset: 0x001FE2E8
	public sprὋ \u1718()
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
		return this.ᜀ;
	}

	// Token: 0x0600294E RID: 10574 RVA: 0x001FF32C File Offset: 0x001FE32C
	public void \u1719()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0154:
			if (true)
			{
			}
			num = 2;
			break;
		default:
			if (false)
			{
			}
			goto IL_005C;
		}
		for (;;)
		{
			IL_001E:
			switch (num)
			{
			case 0:
				if (this.ᜍ == JpegColorMode.RGB)
				{
					goto IL_0154;
				}
				goto IL_01A7;
			case 1:
				if (this.ᜀ.ᜣ.\u1718 == PlanarConfig.CONTIG)
				{
					num = 12;
					continue;
				}
				goto IL_01A7;
			case 2:
				this.ᜀ.ᜡ |= TiffFlags.UPSAMPLED;
				num = 8;
				continue;
			case 3:
				if (this.ᜀ.ᜣ.ᜋ == Photometric.YCBCR)
				{
					num = 5;
					continue;
				}
				goto IL_01A7;
			case 4:
				num = 11;
				continue;
			case 5:
				num = 0;
				continue;
			case 6:
				if (this.ᜀ.ᜧ > 0)
				{
					num = 4;
					continue;
				}
				goto IL_016C;
			case 7:
				goto IL_016C;
			case 8:
				goto IL_01A7;
			case 9:
				return;
			case 10:
				if (this.ᜀ.ᜩ > 0)
				{
					num = 13;
					continue;
				}
				return;
			case 11:
				this.ᜀ.ᜧ = (this.ᜀ.ᜧ() ? this.ᜀ.ᜋ() : (-1));
				num = 7;
				continue;
			case 12:
				num = 3;
				continue;
			case 13:
				this.ᜀ.ᜩ = this.ᜀ.ᜮ();
				num = 9;
				continue;
			}
			goto IL_005C;
			IL_016C:
			num = 10;
			continue;
			IL_01A7:
			num = 6;
		}
		return;
		IL_005C:
		this.ᜀ.ᜡ &= ~TiffFlags.UPSAMPLED;
		num = 1;
		goto IL_001E;
	}

	// Token: 0x0600294F RID: 10575 RVA: 0x001FF518 File Offset: 0x001FE518
	private bool ᜃ(short A_0)
	{
		int num = 16;
		int num2 = 0;
		for (;;)
		{
			bool flag;
			int num3;
			int num4;
			switch (num2)
			{
			case 1:
				goto IL_03D0;
			case 2:
				return false;
			case 3:
				this.ᜅ.ᜉ()[0].ᜂ(1);
				this.ᜅ.ᜉ()[0].ᜁ(1);
				this.ᜅ.ᜉ()[0].ᜇ(1);
				num2 = 55;
				continue;
			case 4:
				if (this.\u171B == Photometric.YCBCR)
				{
					num2 = 26;
					continue;
				}
				this.ᜅ.ᜁ(J_COLOR_SPACE.JCS_UNKNOWN);
				num2 = 41;
				continue;
			case 5:
				if (flag)
				{
					num2 = 33;
					continue;
				}
				this.ᜅ.ᜄ(false);
				this.\u1716 = false;
				num2 = 57;
				continue;
			case 6:
				return false;
			case 7:
				goto IL_04F6;
			case 8:
				if ((this.ᜎ & JpegTablesMode.QUANT) == JpegTablesMode.NONE)
				{
					num2 = 58;
					continue;
				}
				goto IL_073F;
			case 9:
				goto IL_073F;
			case 10:
				if (this.ᜉ != 1)
				{
					num2 = 1;
					continue;
				}
				goto IL_0294;
			case 11:
				if (A_0 > 0)
				{
					num2 = 36;
					continue;
				}
				goto IL_02FE;
			case 12:
				goto IL_04F6;
			case 13:
				goto IL_0294;
			case 14:
				goto IL_0767;
			case 15:
				goto IL_0194;
			case 16:
				if (!this.ᜀ(this.ᜅ.ᜉ(), this.ᜅ.ᜇ()))
				{
					num2 = 2;
					continue;
				}
				goto IL_07CA;
			case 17:
				goto IL_0194;
			case 18:
				if (true)
				{
				}
				goto IL_0676;
			case 19:
				return false;
			case 20:
				if (this.ᜍ == JpegColorMode.RGB)
				{
					num2 = 56;
					continue;
				}
				this.ᜅ.ᜁ(J_COLOR_SPACE.JCS_YCbCr);
				num2 = 23;
				continue;
			case 21:
				if (!this.ᜁ(false))
				{
					goto IL_03A4;
				}
				num2 = 46;
				continue;
			case 22:
				if ((this.ᜎ & JpegTablesMode.HUFF) != JpegTablesMode.NONE)
				{
					num2 = 39;
					continue;
				}
				this.ᜅ.ᜆ(true);
				num2 = 15;
				continue;
			case 23:
				if (this.ᜈ == 1)
				{
					num2 = 38;
					continue;
				}
				goto IL_03D0;
			case 24:
				if (!this.ᜀ(this.ᜌ, false))
				{
					num2 = 53;
					continue;
				}
				num2 = 8;
				continue;
			case 25:
				if (this.ᜀ.ᜣ.\u1718 == PlanarConfig.SEPARATE)
				{
					num2 = 32;
					continue;
				}
				goto IL_02FE;
			case 26:
				num2 = 20;
				continue;
			case 27:
				if (num3 <= 65535)
				{
					num2 = 43;
					continue;
				}
				goto IL_0449;
			case 28:
				if (num4 > this.ᜀ.ᜣ.ᜐ)
				{
					num2 = 52;
					continue;
				}
				goto IL_0676;
			case 29:
				this.ᜅ.ᜂ((int)this.ᜀ.ᜣ.ᜏ);
				num2 = 4;
				continue;
			case 30:
				goto IL_018F;
			case 31:
				goto IL_038D;
			case 32:
				num2 = 11;
				continue;
			case 33:
				this.ᜅ.ᜄ(true);
				this.\u1716 = true;
				num2 = 31;
				continue;
			case 34:
				return false;
			case 35:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_03A4;
				default:
					if (false)
					{
					}
					if (num4 > 65535)
					{
						num2 = 30;
						continue;
					}
					this.ᜅ.ᜁ(num3);
					this.ᜅ.ᜄ(num4);
					flag = false;
					num2 = 37;
					continue;
				}
				break;
			case 36:
				num3 = sprὋ.ᜀ(num3, this.ᜈ);
				num4 = sprὋ.ᜀ(num4, this.ᜉ);
				num2 = 48;
				continue;
			case 37:
				if (this.ᜀ.ᜣ.\u1718 == PlanarConfig.CONTIG)
				{
					num2 = 29;
					continue;
				}
				this.ᜅ.ᜂ(1);
				this.ᜅ.ᜁ(J_COLOR_SPACE.JCS_UNKNOWN);
				num2 = 40;
				continue;
			case 38:
				num2 = 10;
				continue;
			case 39:
				this.ᜅ.ᜆ(false);
				num2 = 17;
				continue;
			case 40:
				if (!this.ᜀ(J_COLOR_SPACE.JCS_UNKNOWN))
				{
					num2 = 6;
					continue;
				}
				this.ᜅ.ᜉ()[0].ᜄ((int)A_0);
				num2 = 45;
				continue;
			case 41:
				if (!this.ᜀ(J_COLOR_SPACE.JCS_UNKNOWN))
				{
					num2 = 34;
					continue;
				}
				goto IL_0767;
			case 42:
				num3 = this.ᜀ.ᜣ.ᜄ;
				num4 = this.ᜀ.ᜣ.ᜅ;
				this.\u171C = this.ᜀ.\u171D();
				num2 = 12;
				continue;
			case 43:
				num2 = 35;
				continue;
			case 44:
				num2 = 54;
				continue;
			case 45:
				if (this.\u171B == Photometric.YCBCR)
				{
					num2 = 44;
					continue;
				}
				goto IL_0767;
			case 46:
				if (flag)
				{
					num2 = 50;
					continue;
				}
				goto IL_07CA;
			case 47:
				if (!this.ᜀ(J_COLOR_SPACE.JCS_YCbCr))
				{
					num2 = 51;
					continue;
				}
				this.ᜅ.ᜉ()[0].ᜅ(this.ᜈ);
				this.ᜅ.ᜉ()[0].ᜃ(this.ᜉ);
				num2 = 14;
				continue;
			case 48:
				goto IL_02FE;
			case 49:
				goto IL_0294;
			case 50:
				num2 = 16;
				continue;
			case 51:
				return false;
			case 52:
				num4 = this.ᜀ.ᜣ.ᜐ;
				num2 = 18;
				continue;
			case 53:
				return false;
			case 54:
				if (A_0 > 0)
				{
					num2 = 3;
					continue;
				}
				goto IL_0767;
			case 55:
				goto IL_0767;
			case 56:
				this.ᜅ.ᜁ(J_COLOR_SPACE.JCS_RGB);
				num2 = 49;
				continue;
			case 57:
				goto IL_038D;
			case 58:
				this.ᜁ(0);
				this.ᜁ(1);
				num2 = 9;
				continue;
			}
			if (this.ᜀ.ᜧ())
			{
				num2 = 42;
				continue;
			}
			num3 = this.ᜀ.ᜣ.ᜁ;
			num4 = this.ᜀ.ᜣ.ᜂ - this.ᜀ.ᜤ;
			num2 = 28;
			continue;
			IL_0194:
			num2 = 5;
			continue;
			IL_0294:
			num2 = 47;
			continue;
			IL_02FE:
			num2 = 27;
			continue;
			IL_038D:
			num2 = 21;
			continue;
			IL_03A4:
			num2 = 19;
			continue;
			IL_03D0:
			flag = true;
			num2 = 13;
			continue;
			IL_04F6:
			num2 = 25;
			continue;
			IL_0676:
			this.\u171C = this.ᜀ.ᜰ();
			num2 = 7;
			continue;
			IL_073F:
			num2 = 22;
			continue;
			IL_0767:
			this.ᜅ.ᜇ(false);
			this.ᜅ.ᜂ(false);
			num2 = 24;
		}
		IL_018F:
		IL_0449:
		sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("쒍삏힑펓욕\uea97ﾙ\ud99b\uf09d쎟춡삣쎥", num), PdfNamedAction.b("\udd8d\ue48f\ue091ﶓ\ue695랗\uee99\uf59b\uf29d얟芡킣즥잧誩삫쾭슯햱톳隵\udeb7햹캻麽調鋁臃臅", num), new object[0]);
		return false;
		IL_07CA:
		this.\u171E = 0;
		return true;
	}

	// Token: 0x06002950 RID: 10576 RVA: 0x001FFCF8 File Offset: 0x001FECF8
	private bool \u1716()
	{
		int num = 8;
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜀ(true, false);
				this.ᜅ.ᜁ(J_COLOR_SPACE.JCS_UNKNOWN);
				this.ᜅ.ᜂ(1);
				int num2 = 34;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_029A;
					case 1:
						if (this.ᜀ.ᜣ.ᜈ != 8)
						{
							num2 = 0;
							continue;
						}
						this.ᜅ.ᜅ((int)this.ᜀ.ᜣ.ᜈ);
						num2 = 28;
						continue;
					case 2:
						if (this.ᜀ.ᜣ.ᜐ < this.ᜀ.ᜣ.ᜂ)
						{
							num2 = 17;
							continue;
						}
						goto IL_0133;
					case 3:
						goto IL_0765;
					case 4:
						return false;
					case 5:
					{
						sprᨌ[] array;
						if (array == null)
						{
							num2 = 38;
							continue;
						}
						goto IL_026C;
					}
					case 6:
						if (this.ᜀ.ᜣ.ᜄ % (this.ᜈ * 8) != 0)
						{
							num2 = 37;
							continue;
						}
						goto IL_0133;
					case 7:
						goto IL_017C;
					case 8:
					{
						int num3;
						if (this.ᜊ[num3] != 0)
						{
							num2 = 19;
							continue;
						}
						num3++;
						num2 = 25;
						continue;
					}
					case 9:
						num2 = 30;
						continue;
					case 10:
						goto IL_017C;
					case 11:
						goto IL_053E;
					case 12:
						if (this.ᜀ.ᜣ.ᜅ % (this.ᜉ * 8) != 0)
						{
							num2 = 11;
							continue;
						}
						num2 = 6;
						continue;
					case 13:
						num2 = 10;
						continue;
					case 14:
						if (this.ᜀ.ᜣ.ᜐ % (this.ᜉ * 8) != 0)
						{
							num2 = 32;
							continue;
						}
						goto IL_0133;
					case 15:
					{
						if (this.ᜊ != null)
						{
							num2 = 16;
							continue;
						}
						bool flag = false;
						num2 = 7;
						continue;
					}
					case 16:
					{
						int num3 = 0;
						num2 = 27;
						continue;
					}
					case 17:
						num2 = 14;
						continue;
					case 18:
						goto IL_026C;
					case 19:
					{
						bool flag = false;
						num2 = 23;
						continue;
					}
					case 20:
						num2 = 29;
						continue;
					case 21:
						if (this.ᜊ != null)
						{
							num2 = 20;
							continue;
						}
						goto IL_029F;
					case 22:
						goto IL_02E0;
					case 23:
						goto IL_017C;
					case 24:
						if (!this.\u1713())
						{
							num2 = 4;
							continue;
						}
						this.ᜀ.ᜡ |= TiffFlags.DIRTYDIRECT;
						this.ᜀ.ᜐ(66);
						num2 = 3;
						continue;
					case 25:
						goto IL_06EA;
					case 26:
						return false;
					case 27:
						goto IL_06EA;
					case 28:
						if (this.ᜀ.ᜧ())
						{
							num2 = 39;
							continue;
						}
						num2 = 2;
						continue;
					case 29:
					{
						bool flag;
						if (flag)
						{
							num2 = 33;
							continue;
						}
						goto IL_0767;
					}
					case 30:
						goto IL_015D;
					case 31:
					{
						bool flag = true;
						num2 = 15;
						continue;
					}
					case 32:
						goto IL_064A;
					case 33:
						goto IL_029F;
					case 34:
					{
						if (!this.ᜏ())
						{
							if (true)
							{
							}
							num2 = 26;
							continue;
						}
						this.\u171B = this.ᜀ.ᜣ.ᜋ;
						Photometric u171B = this.\u171B;
						num2 = 35;
						continue;
					}
					case 35:
					{
						Photometric u171B;
						switch (u171B)
						{
						case Photometric.PALETTE:
						case Photometric.MASK:
							goto IL_0322;
						case Photometric.SEPARATED:
							goto IL_015D;
						case Photometric.YCBCR:
						{
							this.ᜈ = (int)this.ᜀ.ᜣ.ᜧ[0];
							this.ᜉ = (int)this.ᜀ.ᜣ.ᜧ[1];
							sprᨌ[] array = this.ᜀ.ᜃ(TiffTag.REFERENCEBLACKWHITE);
							num2 = 5;
							continue;
						}
						default:
							num2 = 9;
							continue;
						}
						break;
					}
					case 36:
					{
						int num3;
						if (num3 >= 8)
						{
							num2 = 13;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_053E;
						default:
							if (false)
							{
							}
							num2 = 8;
							continue;
						}
						break;
					}
					case 37:
						goto IL_031B;
					case 38:
					{
						float[] array2 = new float[6];
						int num4 = 1 << (int)this.ᜀ.ᜣ.ᜈ;
						array2[0] = 0f;
						array2[1] = (float)((long)num4 - 1L);
						array2[2] = (float)(num4 >> 1);
						array2[3] = array2[1];
						array2[4] = array2[2];
						array2[5] = array2[1];
						this.ᜀ.ᜀ(TiffTag.REFERENCEBLACKWHITE, new object[] { array2 });
						num2 = 18;
						continue;
					}
					case 39:
						num2 = 12;
						continue;
					case 40:
						if ((this.ᜎ & (JpegTablesMode)3) != JpegTablesMode.NONE)
						{
							num2 = 31;
							continue;
						}
						this.ᜀ.\u1713(66);
						num2 = 22;
						continue;
					case 41:
						goto IL_026C;
					}
					break;
					IL_0133:
					num2 = 40;
					continue;
					IL_015D:
					this.ᜈ = 1;
					this.ᜉ = 1;
					num2 = 41;
					continue;
					IL_017C:
					num2 = 21;
					continue;
					IL_026C:
					num2 = 1;
					continue;
					IL_029F:
					num2 = 24;
					continue;
					IL_06EA:
					num2 = 36;
				}
			}
			return false;
			IL_029A:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("첅\ud887쾉쮋\udd8d\uf58f\ue691\ue193\ue695\udd97\uf499ﾛ\uf19d쒟잡", num), PdfNamedAction.b("쒅\ue187ﺉﾋ\ude8d\uf58f\ue091잓\uf795\uf597\uea99\uf09bﮝ肟\ud9a1钣\udba5袧쒩쎫\udaad邯펱\ud8b3\udab5ힷ춹\ud9bb\udabd\ue0bf꓁ꯃ듅\ue8c7胉鳋词韏", num), new object[] { this.ᜀ.ᜣ.ᜈ });
			return false;
			IL_02E0:
			goto IL_0767;
			IL_031B:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("첅\ud887쾉쮋\udd8d\uf58f\ue691\ue193\ue695\udd97\uf499ﾛ\uf19d쒟잡", num), PdfNamedAction.b("첅\ud887쾉쮋꺍\ue48fﮑ\uf893\uf395뢗\ued99\uf59b瞧풟쪡蒣쮥\udda7\ud9a9\ud8ab躭튯ힱ钳\udbb5춷횹좻ힽ낿껁ꇃ\ue6c5Ꟈ곉\ueccb뗍\ue0cf꿑", num), new object[] { this.ᜈ * 8 });
			return false;
			IL_0322:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("첅\ud887쾉쮋\udd8d\uf58f\ue691\ue193\ue695\udd97\uf499ﾛ\uf19d쒟잡", num), PdfNamedAction.b("횅\ue087\ue589\uf88b\ue18dﶏ\uf791\ue093\ue495\uf197蓮햛\uf09d풟잡횣횥\udaa7쾩\ud8ab쾭쒯\udbb1\udbb3\ud8b5颷솹費쎽\ue0bf곁ꯃ닅\ue8c7ꯉꃋꋍ뿏ꗑ뇓닕\uf8d7볙돛곝샟\ua8e1듣ꏥ꿧", num), new object[] { this.\u171B });
			return false;
			IL_053E:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("첅\ud887쾉쮋\udd8d\uf58f\ue691\ue193\ue695\udd97\uf499ﾛ\uf19d쒟잡", num), PdfNamedAction.b("첅\ud887쾉쮋꺍\ue48fﮑ\uf893\uf395뢗\uf299鍊\uf79d잟쪡킣蚥얧\udfa9\udfab\udaad邯킱톳隵햷쾹킻쪽\ua9bf닁\ua8c3ꏅ\ue8c7ꗉ\uaacb\ueecdꯏ\ue2d1꧓", num), new object[] { this.ᜉ * 8 });
			return false;
			IL_064A:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("첅\ud887쾉쮋\udd8d\uf58f\ue691\ue193\ue695\udd97\uf499ﾛ\uf19d쒟잡", num), PdfNamedAction.b("풅\ue787ﶉﾋ\ude8d\uf58f\ue091잓\ue295\uea97\uf399\uec9b뺝춟힡힣튥袧좩즫躭\uddaf잱\ud8b3습톷쪹킻\udbbd\ue0bf귁ꋃ\ue6c5돇韛뇋\ueecd뛏뷑ꛓ\uf6d5鋗諙駛駝", num), new object[] { this.ᜉ * 8 });
			return false;
			IL_0765:
			IL_0767:
			this.ᜄ();
			return true;
		}
	}

	// Token: 0x06002951 RID: 10577 RVA: 0x00200474 File Offset: 0x001FF474
	private bool \u1715()
	{
		switch (0)
		{
		default:
		{
			int num = 8;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					int num2 = 0;
					num = 9;
					continue;
				}
				case 1:
					goto IL_015B;
				case 2:
					goto IL_015B;
				case 3:
					goto IL_0151;
				case 4:
					goto IL_0083;
				case 5:
				{
					int num3 = this.ᜅ.ᜟ() * 8;
					num = 6;
					continue;
				}
				case 6:
				{
					int num3;
					if (this.ᜁ(this.\u171D, num3) != num3)
					{
						num = 3;
						continue;
					}
					goto IL_01AE;
				}
				case 7:
				{
					int num4;
					int num5;
					if (num4 >= 8 * num5)
					{
						num = 11;
						continue;
					}
					int num2;
					int num6;
					Buffer.BlockCopy(this.\u171D[num2][num4 - 1], 0, this.\u171D[num2][num4], 0, num6);
					num4++;
					num = 1;
					continue;
				}
				case 9:
					goto IL_0083;
				case 10:
				{
					int num2;
					if (num2 >= this.ᜅ.ᜇ())
					{
						num = 5;
						continue;
					}
					int num5 = this.ᜅ.ᜉ()[num2].ᜅ();
					int num6 = this.ᜅ.ᜉ()[num2].ᜀ() * 8;
					int num4 = this.\u171E * num5;
					num = 2;
					continue;
				}
				case 11:
				{
					int num2;
					num2++;
					num = 4;
					continue;
				}
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (this.\u171E <= 0)
					{
						goto IL_01AE;
					}
					break;
				}
				num = 0;
				continue;
				IL_0083:
				num = 10;
				continue;
				IL_015B:
				num = 7;
			}
			IL_0151:
			if (true)
			{
			}
			return false;
			IL_01AE:
			return this.ᜎ();
		}
		}
	}

	// Token: 0x06002952 RID: 10578 RVA: 0x00200638 File Offset: 0x001FF638
	private void \u1714()
	{
		for (;;)
		{
			this.ᜀ.ᜰ = this.\u1718;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0059;
					default:
						if (false)
						{
						}
						if (this.\u1719)
						{
							num = 1;
							continue;
						}
						goto IL_0076;
					}
					break;
				case 1:
					goto IL_0059;
				case 2:
					goto IL_0074;
				}
				break;
				IL_0059:
				this.ᜅ();
				num = 2;
			}
		}
		IL_0074:
		IL_0076:
		if (true)
		{
		}
	}

	// Token: 0x06002953 RID: 10579 RVA: 0x002006C4 File Offset: 0x001FF6C4
	private new bool ᜂ(short A_0)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			int num3;
			int num5;
			for (;;)
			{
				spr\u23C0 ᜣ = this.ᜀ.ᜣ;
				int num2 = 44;
				for (;;)
				{
					bool flag;
					int num4;
					switch (num2)
					{
					case 0:
						num2 = 19;
						continue;
					case 1:
						if (flag)
						{
							num2 = 16;
							continue;
						}
						return true;
					case 2:
						if (!this.ᜀ(this.ᜆ.\u1719(), this.ᜆ.ᜋ()))
						{
							num2 = 68;
							continue;
						}
						this.\u171E = 8;
						num2 = 79;
						continue;
					case 3:
						goto IL_0930;
					case 4:
						if (!this.ᜊ())
						{
							num2 = 53;
							continue;
						}
						num2 = 1;
						continue;
					case 5:
						if (num3 > ᜣ.ᜐ)
						{
							num2 = 20;
							continue;
						}
						goto IL_09E9;
					case 6:
						sprὋ.ᜀ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("캃횅춇춉\udc8bﲍ\uf58f횑\uf193\uf595\uf797ﺙ鍊", num), PdfNamedAction.b("삃\ue385\ueb87\ue589\ue18bﺍ\ue28f\uf791\ue793\ue595\uf797\ue899벛\ue99d즟캡좣蚥\udca7\ud8a9햫躭슯ힱ햳튵톷풹\udbbb麽랿ꯁ냃껅\ue8c7막귋ꏍꃏ뻑뷓룕뿗龎ꟛ\ueedd鷟컡鿣ퟥ闧쓩", num), new object[]
						{
							this.ᜆ.\u1719()[0].ᜇ(),
							this.ᜆ.\u1719()[0].ᜅ()
						});
						this.ᜈ = this.ᜆ.\u1719()[0].ᜇ();
						this.ᜉ = this.ᜆ.\u1719()[0].ᜅ();
						num2 = 33;
						continue;
					case 7:
						return false;
					case 8:
						if (this.ᜆ.\u1719()[num4].ᜇ() == 1)
						{
							num2 = 59;
							continue;
						}
						goto IL_01F3;
					case 9:
						if (this.ᜆ.\u1719()[0].ᜅ() > this.ᜉ)
						{
							num2 = 73;
							continue;
						}
						num2 = 24;
						continue;
					case 10:
						if (num4 >= this.ᜆ.ᜋ())
						{
							num2 = 72;
							continue;
						}
						num2 = 8;
						continue;
					case 11:
						if (this.ᜀ(true) != ReadResult.JPEG_HEADER_OK)
						{
							num2 = 78;
							continue;
						}
						num5 = ᜣ.ᜁ;
						num3 = ᜣ.ᜂ - this.ᜀ.ᜤ;
						num2 = 29;
						continue;
					case 12:
						if (this.ᜆ.ᜋ() != (int)((ᜣ.\u1718 == PlanarConfig.CONTIG) ? ᜣ.ᜏ : 1))
						{
							num2 = 21;
							continue;
						}
						num2 = 14;
						continue;
					case 13:
						goto IL_0533;
					case 14:
						if (this.ᜆ.\u1732() != (int)ᜣ.ᜈ)
						{
							num2 = 51;
							continue;
						}
						num2 = 48;
						continue;
					case 15:
						goto IL_08E4;
					case 16:
						num2 = 2;
						continue;
					case 17:
						goto IL_0285;
					case 18:
						goto IL_0AF9;
					case 19:
						if (this.\u171B == Photometric.YCBCR)
						{
							num2 = 63;
							continue;
						}
						goto IL_028C;
					case 20:
						num3 = ᜣ.ᜐ;
						num2 = 47;
						continue;
					case 21:
						goto IL_0734;
					case 22:
						num2 = 67;
						continue;
					case 23:
						goto IL_0B45;
					case 24:
						if (this.ᜀ.ᜁ((TiffTag)33918, TiffType.NOTYPE) == null)
						{
							num2 = 6;
							continue;
						}
						goto IL_0989;
					case 25:
						num2 = 50;
						continue;
					case 26:
						num2 = 31;
						continue;
					case 27:
						goto IL_06AF;
					case 28:
						num2 = 52;
						continue;
					case 29:
						if (this.ᜀ.ᜧ())
						{
							num2 = 65;
							continue;
						}
						num2 = 5;
						continue;
					case 30:
						num2 = 45;
						continue;
					case 31:
						if (this.ᜆ.\u1719()[0].ᜅ() != this.ᜉ)
						{
							num2 = 23;
							continue;
						}
						goto IL_0989;
					case 32:
						goto IL_036C;
					case 33:
						goto IL_0989;
					case 34:
						goto IL_0B29;
					case 35:
						goto IL_02CD;
					case 36:
						goto IL_06AF;
					case 37:
						num2 = 76;
						continue;
					case 38:
						goto IL_0584;
					case 39:
						if (this.ᜆ.\u1739() <= num5)
						{
							num2 = 64;
							continue;
						}
						goto IL_049A;
					case 40:
						if (ᜣ.\u1718 == PlanarConfig.SEPARATE)
						{
							num2 = 46;
							continue;
						}
						goto IL_036C;
					case 41:
						goto IL_0930;
					case 42:
						if (this.ᜆ.ᜬ() > num3)
						{
							goto IL_0279;
						}
						num2 = 12;
						continue;
					case 43:
						return false;
					case 44:
						if (!this.ᜆ())
						{
							num2 = 43;
							continue;
						}
						num2 = 11;
						continue;
					case 45:
						if (this.ᜈ == 1)
						{
							num2 = 22;
							continue;
						}
						goto IL_0B29;
					case 46:
						num2 = 77;
						continue;
					case 47:
						goto IL_09E9;
					case 48:
						if (ᜣ.\u1718 == PlanarConfig.CONTIG)
						{
							num2 = 28;
							continue;
						}
						num2 = 61;
						continue;
					case 49:
						if (ᜣ.\u1718 == PlanarConfig.CONTIG)
						{
							num2 = 0;
							continue;
						}
						goto IL_028C;
					case 50:
						if (this.ᜆ.\u1719()[0].ᜅ() != 1)
						{
							num2 = 15;
							continue;
						}
						goto IL_02CD;
					case 51:
						goto IL_0AA8;
					case 52:
						if (this.ᜆ.\u1719()[0].ᜇ() == this.ᜈ)
						{
							num2 = 26;
							continue;
						}
						goto IL_0B45;
					case 53:
						return false;
					case 54:
						if (this.ᜆ.\u1719()[num4].ᜅ() == 1)
						{
							num4++;
							num2 = 71;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0279;
						default:
							if (false)
							{
							}
							num2 = 18;
							continue;
						}
						break;
					case 55:
						if (this.ᜍ == JpegColorMode.RGB)
						{
							num2 = 75;
							continue;
						}
						goto IL_028C;
					case 56:
						if (this.ᜆ.\u1719()[0].ᜇ() <= this.ᜈ)
						{
							num2 = 62;
							continue;
						}
						goto IL_0A40;
					case 57:
						num5 = sprὋ.ᜀ(num5, this.ᜈ);
						num3 = sprὋ.ᜀ(num3, this.ᜉ);
						num2 = 32;
						continue;
					case 58:
						this.ᜆ.ᜈ(true);
						this.\u1715 = true;
						num2 = 13;
						continue;
					case 59:
						num2 = 54;
						continue;
					case 60:
						goto IL_05EC;
					case 61:
						if (this.ᜆ.\u1719()[0].ᜇ() == 1)
						{
							num2 = 25;
							continue;
						}
						goto IL_0856;
					case 62:
						num2 = 9;
						continue;
					case 63:
						num2 = 55;
						continue;
					case 64:
						num2 = 42;
						continue;
					case 65:
						num5 = ᜣ.ᜄ;
						num3 = ᜣ.ᜅ;
						this.\u171C = this.ᜀ.\u171D();
						num2 = 27;
						continue;
					case 66:
						if (ᜣ.\u1718 == PlanarConfig.CONTIG)
						{
							num2 = 30;
							continue;
						}
						goto IL_0930;
					case 67:
						if (this.ᜉ != 1)
						{
							num2 = 34;
							continue;
						}
						goto IL_0930;
					case 68:
						return false;
					case 69:
						goto IL_0533;
					case 70:
						goto IL_074E;
					case 71:
						goto IL_0584;
					case 72:
						num2 = 35;
						continue;
					case 73:
						goto IL_0367;
					case 74:
						if (flag)
						{
							num2 = 58;
							continue;
						}
						this.ᜆ.ᜈ(false);
						this.\u1715 = false;
						num2 = 69;
						continue;
					case 75:
						this.ᜆ.ᜁ(J_COLOR_SPACE.JCS_YCbCr);
						this.ᜆ.ᜀ(J_COLOR_SPACE.JCS_RGB);
						num2 = 3;
						continue;
					case 76:
						if (this.ᜆ.ᜬ() < num3)
						{
							num2 = 60;
							continue;
						}
						goto IL_074E;
					case 77:
						if (A_0 > 0)
						{
							num2 = 57;
							continue;
						}
						goto IL_036C;
					case 78:
						num2 = 7;
						continue;
					case 79:
						goto IL_0851;
					case 80:
						if (this.ᜆ.\u1739() >= num5)
						{
							num2 = 37;
							continue;
						}
						goto IL_05EC;
					}
					break;
					IL_0279:
					num2 = 17;
					continue;
					IL_028C:
					this.ᜆ.ᜁ(J_COLOR_SPACE.JCS_UNKNOWN);
					this.ᜆ.ᜀ(J_COLOR_SPACE.JCS_UNKNOWN);
					num2 = 66;
					continue;
					IL_02CD:
					flag = false;
					num2 = 49;
					continue;
					IL_036C:
					num2 = 80;
					continue;
					IL_0533:
					num2 = 4;
					continue;
					IL_0584:
					num2 = 10;
					continue;
					IL_05EC:
					sprὋ.ᜀ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("캃횅춇춉\udc8bﲍ\uf58f횑\uf193\uf595\uf797ﺙ鍊", num), PdfNamedAction.b("춃\ueb85\uf887\uf889\ue38bﺍ\uf58f\ue091뒓\udc95좗\udf99\udb9b뺝펟횡횣쾥\ud8a7薩\ud8ab잭\udcafힱ钳억톷삹\ud9bb銽\ue0bfꟁ볃뛅귇꧉룋ꯍ듏\uf2d1꿓\ue6d5ꗗꋙꟛ\uefdd鷟컡쓣臥蟧黩쳫闭싯迱賳践쯷蟹", num), new object[]
					{
						num5,
						num3,
						this.ᜆ.\u1739(),
						this.ᜆ.ᜬ()
					});
					num2 = 70;
					continue;
					IL_06AF:
					num2 = 40;
					continue;
					IL_074E:
					num2 = 39;
					continue;
					IL_0930:
					num2 = 74;
					continue;
					IL_0989:
					num4 = 1;
					num2 = 38;
					continue;
					IL_09E9:
					this.\u171C = this.ᜀ.ᜰ();
					num2 = 36;
					continue;
					IL_0B29:
					flag = true;
					if (true)
					{
					}
					num2 = 41;
					continue;
					IL_0B45:
					sprὋ.ᜀ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("캃횅춇춉\udc8bﲍ\uf58f횑\uf193\uf595\uf797ﺙ鍊", num), PdfNamedAction.b("춃\ueb85\uf887\uf889\ue38bﺍ\uf58f\ue091뒓\udc95좗\udf99\udb9b뺝펟쎡즣횥쒧쎩슫즭邯풱햳햵첷햹캻춽\ue0bf링\uf4c3믅\ue4c7뇉\ufdcb돍\udacf鏑ꓓꛕ맗꣙맛냝铟軡鷣웥鯧苩菫鯭鳯雱퓳铵鷷\udaf9蟻쳽緿⸁缃㔅甇␉", num), new object[]
					{
						this.ᜆ.\u1719()[0].ᜇ(),
						this.ᜆ.\u1719()[0].ᜅ(),
						this.ᜈ,
						this.ᜉ
					});
					num2 = 56;
				}
			}
			return false;
			IL_01F3:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("캃횅춇춉\udc8bﲍ\uf58f횑\uf193\uf595\uf797ﺙ鍊", num), PdfNamedAction.b("춃\ueb85\uf887\uf889\ue38bﺍ\uf58f\ue091뒓\udc95좗\udf99\udb9b뺝펟쎡즣횥쒧쎩슫즭邯풱햳햵첷햹캻춽", num), new object[0]);
			return false;
			IL_0285:
			goto IL_049A;
			IL_0367:
			goto IL_0A40;
			IL_049A:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("캃횅춇춉\udc8bﲍ\uf58f횑\uf193\uf595\uf797ﺙ鍊", num), PdfNamedAction.b("캃횅춇춉겋ﶍ\ue48f\ue091ﶓ\ue695랗\uee99\uf59b\uf29d얟芡힣쾥튧쾩貫쮭좯톱톳펵\udcb7즹鲻\udbbd뢿닁ꇃꗅ볇꿉\ua8cb\ueecd듏믑맓돕뛗꧙뗛뇝軟釡죣웥跧鋩鳫语鏯蛱釳鋵\ud8f7臹쳻菽磿礁㔃笅␇⨉欋愍搏㈑漓␕攗戙望ⴝ崟", num), new object[]
			{
				num5,
				num3,
				this.ᜆ.\u1739(),
				this.ᜆ.ᜬ()
			});
			return false;
			IL_0734:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("캃횅춇춉\udc8bﲍ\uf58f횑\uf193\uf595\uf797ﺙ鍊", num), PdfNamedAction.b("춃\ueb85\uf887\uf889\ue38bﺍ\uf58f\ue091뒓\udc95좗\udf99\udb9b뺝쎟춡즣횥잧쒩즫삭쒯銱ힳ\ud9b5춷풹좻", num), new object[0]);
			return false;
			IL_0851:
			return true;
			IL_0856:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("캃횅춇춉\udc8bﲍ\uf58f횑\uf193\uf595\uf797ﺙ鍊", num), PdfNamedAction.b("춃\ueb85\uf887\uf889\ue38bﺍ\uf58f\ue091뒓\udc95좗\udf99\udb9b뺝펟쎡즣횥쒧쎩슫즭邯풱햳햵첷햹캻춽", num), new object[0]);
			return false;
			IL_08E4:
			goto IL_0856;
			IL_0A40:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("캃횅춇춉\udc8bﲍ\uf58f횑\uf193\uf595\uf797ﺙ鍊", num), PdfNamedAction.b("잃\ue785\ue687\ue489\ue38b揄낏晴ﮓ\uf895\uf797\uef99\uee9b뺝\uea9f\uf2a1\ue1a3\ue1a5袧\ud9a9춫쎭삯\udeb1\uddb3\ud8b5\udfb7骹\udabb\udfbdꎿ뛁ꯃ듅믇\ueac9룋ꛍ뇏ꛑ\uf4d3돕ꃗ맙맛믝蓟싡郣軥蟧駩觫컭華英釳闵釷鳹闻鯽擿Ⰱ", num), new object[0]);
			return false;
			IL_0AA8:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("캃횅춇춉\udc8bﲍ\uf58f횑\uf193\uf595\uf797ﺙ鍊", num), PdfNamedAction.b("춃\ueb85\uf887\uf889\ue38bﺍ\uf58f\ue091뒓\udc95좗\udf99\udb9b뺝쒟쎡킣장袧\udaa9\udeab쮭펯\udbb1잳\udfb5ힷ풹", num), new object[0]);
			return false;
			IL_0AF9:
			goto IL_01F3;
		}
		}
	}

	// Token: 0x06002954 RID: 10580 RVA: 0x0020139C File Offset: 0x0020039C
	private bool \u1713()
	{
		for (;;)
		{
			this.ᜀ(false, false);
			int num = 13;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if ((this.ᜎ & JpegTablesMode.HUFF) != JpegTablesMode.NONE)
					{
						if (true)
						{
						}
						num = 10;
						continue;
					}
					goto IL_0080;
				case 1:
					if (!this.ᜃ())
					{
						num = 6;
						continue;
					}
					num = 11;
					continue;
				case 2:
					return false;
				case 3:
					goto IL_0080;
				case 4:
					this.ᜁ(1);
					num = 14;
					continue;
				case 5:
					return false;
				case 6:
					return false;
				case 7:
					return false;
				case 8:
					if (this.\u171B == Photometric.YCBCR)
					{
						num = 16;
						continue;
					}
					goto IL_0080;
				case 9:
					if ((this.ᜎ & JpegTablesMode.QUANT) != JpegTablesMode.NONE)
					{
						goto IL_0184;
					}
					goto IL_00A3;
				case 10:
					this.ᜀ(0);
					num = 8;
					continue;
				case 11:
					if (!this.ᜍ())
					{
						num = 5;
						continue;
					}
					return true;
				case 12:
					this.ᜁ(0);
					num = 17;
					continue;
				case 13:
					if (!this.ᜀ(this.ᜌ, false))
					{
						num = 7;
						continue;
					}
					num = 15;
					continue;
				case 14:
					goto IL_00A3;
				case 15:
					if (!this.ᜂ(true))
					{
						num = 2;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0184;
					default:
						if (false)
						{
						}
						num = 9;
						continue;
					}
					break;
				case 16:
					this.ᜀ(1);
					num = 3;
					continue;
				case 17:
					if (this.\u171B == Photometric.YCBCR)
					{
						num = 4;
						continue;
					}
					goto IL_00A3;
				}
				break;
				IL_0080:
				num = 1;
				continue;
				IL_00A3:
				num = 0;
				continue;
				IL_0184:
				num = 12;
			}
		}
		return false;
	}

	// Token: 0x06002955 RID: 10581 RVA: 0x0020159C File Offset: 0x0020059C
	private bool \u1712()
	{
		int num = 6;
		for (;;)
		{
			spr\u23C0 ᜣ = this.ᜀ.ᜣ;
			this.ᜀ(false, true);
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					this.ᜈ = (int)ᜣ.ᜧ[0];
					this.ᜉ = (int)ᜣ.ᜧ[1];
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D7;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				case 1:
					goto IL_00D7;
				case 2:
					goto IL_00B4;
				case 3:
					if (this.ᜀ.\u1712(66))
					{
						num2 = 4;
						continue;
					}
					goto IL_00B9;
				case 4:
					this.ᜆ.ᜀ(new spr\u1931(this));
					num2 = 7;
					continue;
				case 5:
					goto IL_0121;
				case 6:
					goto IL_013C;
				case 7:
					if (true)
					{
					}
					if (this.ᜀ(false) != ReadResult.JPEG_HEADER_TABLES_ONLY)
					{
						num2 = 5;
						continue;
					}
					goto IL_00B9;
				}
				break;
				IL_00B9:
				this.\u171B = ᜣ.ᜋ;
				Photometric u171B = this.\u171B;
				num2 = 1;
				continue;
				IL_00D7:
				if (u171B == Photometric.YCBCR)
				{
					num2 = 0;
				}
				else
				{
					this.ᜈ = 1;
					this.ᜉ = 1;
					num2 = 6;
				}
			}
		}
		IL_00B4:
		goto IL_0178;
		IL_0121:
		sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("캃횅춇춉\udf8b\ueb8d\ue48f\ue791\ue493튕ﶗ蓮\uf39b瞧얟", num), PdfNamedAction.b("욃\ue985\uef87ﾉﾋ꺍\uda8f슑톓톕첗ﮙﺛ\uf29d얟톡蒣삥솧쾩삫쪭", num), new object[0]);
		return false;
		IL_013C:
		IL_0178:
		this.ᜆ.ᜀ(new sprᦺ(this));
		this.ᜀ.ᜯ = sprὋ.PostDecodeMethodType.pdmNone;
		return true;
	}

	// Token: 0x06002956 RID: 10582 RVA: 0x00201740 File Offset: 0x00200740
	private new int ᜁ(byte[][] A_0, int A_1)
	{
		int num;
		int num2;
		for (;;)
		{
			num = 0;
			try
			{
				num = this.ᜆ.ᜀ(A_0, A_1);
				goto IL_0004;
			}
			catch (Exception)
			{
				num2 = -1;
			}
			goto IL_0041;
			IL_0004:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			}
			break;
		}
		if (false)
		{
		}
		return num;
		IL_0041:
		if (true)
		{
		}
		return num2;
	}

	// Token: 0x06002957 RID: 10583 RVA: 0x002017A8 File Offset: 0x002007A8
	private bool ᜉ(byte[] A_0, int A_1, int A_2, short A_3)
	{
		int num = 18;
		for (;;)
		{
			if (true)
			{
			}
			int num2 = A_2 / this.\u171C;
			int num3 = 7;
			for (;;)
			{
				byte[][] array;
				switch (num3)
				{
				case 0:
					if (this.ᜆ.ᜥ() >= this.ᜆ.\u1733())
					{
						num3 = 5;
						continue;
					}
					return true;
				case 1:
					if (--num2 <= 0)
					{
						num3 = 4;
						continue;
					}
					goto IL_00F4;
				case 2:
					if (num2 > this.ᜆ.ᜬ())
					{
						num3 = 11;
						continue;
					}
					goto IL_01D9;
				case 3:
					sprὋ.ᜀ(this.ᜀ, this.ᜀ.ᜮ, this.ᜀ.ᜟ, PdfNamedAction.b("\uf68f\ue091\uf593\uf595\uec97\uf399\uf39b\uf09d솟캡蒣향쮧쮩슫슭\ud9af\udcb1톳隵횷햹좻麽늿ꟁꗃꋅ", num), new object[0]);
					num3 = 14;
					continue;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0103;
					default:
						if (false)
						{
						}
						goto IL_0158;
					}
					break;
				case 5:
					goto IL_0189;
				case 6:
					goto IL_01D9;
				case 7:
					if (A_2 % this.\u171C != 0)
					{
						num3 = 3;
						continue;
					}
					goto IL_012C;
				case 8:
					goto IL_00F4;
				case 9:
					if (num2 != 0)
					{
						num3 = 12;
						continue;
					}
					goto IL_0158;
				case 10:
					if (this.ᜁ(array, 1) != 1)
					{
						num3 = 13;
						continue;
					}
					this.ᜀ.ᜤ++;
					Buffer.BlockCopy(array[0], 0, A_0, A_1, this.\u171C);
					A_1 += this.\u171C;
					A_2 -= this.\u171C;
					num3 = 1;
					continue;
				case 11:
					num2 = this.ᜆ.ᜬ();
					num3 = 6;
					continue;
				case 12:
					array = new byte[][] { new byte[this.\u171C] };
					num3 = 8;
					continue;
				case 13:
					return false;
				case 14:
					goto IL_012C;
				}
				break;
				IL_0103:
				num3 = 10;
				continue;
				IL_00F4:
				Array.Clear(array[0], 0, this.\u171C);
				goto IL_0103;
				IL_012C:
				num3 = 2;
				continue;
				IL_0158:
				num3 = 0;
				continue;
				IL_01D9:
				num3 = 9;
			}
		}
		return false;
		IL_0189:
		return this.ᜇ();
	}

	// Token: 0x06002958 RID: 10584 RVA: 0x002019F8 File Offset: 0x002009F8
	private bool ᜈ(byte[] A_0, int A_1, int A_2, short A_3)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = this.ᜆ.ᜬ();
				int num2 = 19;
				for (;;)
				{
					int num4;
					int num5;
					byte[] array;
					int num8;
					int num9;
					int num10;
					int num12;
					int num13;
					switch (num2)
					{
					case 0:
					{
						int num3;
						if (num3-- <= 0)
						{
							num2 = 35;
							continue;
						}
						num4 = 0;
						num2 = 11;
						continue;
					}
					case 1:
						goto IL_0340;
					case 2:
						goto IL_00DD;
					case 3:
						goto IL_03FF;
					case 4:
						if (num5 < A_0.Length)
						{
							num2 = 33;
							continue;
						}
						goto IL_012E;
					case 5:
					{
						int num6 = this.ᜆ.\u1719()[1].ᜄ();
						num2 = 3;
						continue;
					}
					case 6:
					{
						int num7;
						if (num7-- <= 0)
						{
							num2 = 24;
							continue;
						}
						A_0[num5] = array[num8];
						num8++;
						num5 += this.ᜟ;
						num2 = 1;
						continue;
					}
					case 7:
					{
						if (num9 == 1)
						{
							num2 = 29;
							continue;
						}
						int num6;
						int num3 = num6;
						num2 = 2;
						continue;
					}
					case 8:
						goto IL_02F9;
					case 9:
						goto IL_0118;
					case 10:
						goto IL_0340;
					case 11:
						goto IL_04A0;
					case 12:
						num5 += this.ᜟ;
						num2 = 15;
						continue;
					case 13:
						this.\u171E++;
						this.ᜀ.ᜤ += this.ᜉ;
						A_1 += this.\u171C;
						A_2 -= this.\u171C;
						num -= this.ᜉ;
						num2 = 27;
						continue;
					case 14:
						goto IL_04A0;
					case 15:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_04AC;
						default:
							if (false)
							{
							}
							goto IL_00DD;
						}
						break;
					case 16:
						goto IL_012E;
					case 17:
						goto IL_02F9;
					case 18:
						goto IL_04AC;
					case 19:
						if (num != 0)
						{
							num2 = 5;
							continue;
						}
						goto IL_01BB;
					case 20:
						goto IL_01BB;
					case 21:
						if (this.\u171E >= 8)
						{
							num2 = 28;
							continue;
						}
						goto IL_0118;
					case 22:
						goto IL_024F;
					case 23:
					{
						int num11;
						if (num10 >= num11)
						{
							if (true)
							{
							}
							num2 = 16;
							continue;
						}
						array = this.\u171D[num12][this.\u171E * num11 + num10];
						num8 = 0;
						num5 = A_1 + num13;
						num2 = 4;
						continue;
					}
					case 24:
						num2 = 25;
						continue;
					case 25:
						goto IL_0327;
					case 26:
						if (this.ᜆ.ᜥ() >= this.ᜆ.\u1733())
						{
							num2 = 36;
							continue;
						}
						return true;
					case 27:
						if (num <= 0)
						{
							num2 = 20;
							continue;
						}
						goto IL_03FF;
					case 28:
					{
						int num14 = this.ᜆ.ᜧ() * 8;
						num2 = 34;
						continue;
					}
					case 29:
					{
						int num6;
						int num7 = num6;
						num2 = 10;
						continue;
					}
					case 30:
						goto IL_024F;
					case 31:
					{
						if (num12 >= this.ᜆ.ᜋ())
						{
							num2 = 13;
							continue;
						}
						num9 = this.ᜆ.\u1719()[num12].ᜇ();
						int num11 = this.ᜆ.\u1719()[num12].ᜅ();
						num10 = 0;
						num2 = 8;
						continue;
					}
					case 32:
						return false;
					case 33:
						num2 = 7;
						continue;
					case 34:
					{
						int num14;
						if (this.ᜀ(this.\u171D, num14) != num14)
						{
							num2 = 32;
							continue;
						}
						this.\u171E = 0;
						num2 = 9;
						continue;
					}
					case 35:
						goto IL_0327;
					case 36:
						goto IL_01EE;
					}
					break;
					IL_00DD:
					num2 = 0;
					continue;
					IL_0118:
					num13 = 0;
					num12 = 0;
					num2 = 30;
					continue;
					IL_012E:
					num12++;
					num2 = 22;
					continue;
					IL_01BB:
					num2 = 26;
					continue;
					IL_024F:
					num2 = 31;
					continue;
					IL_02F9:
					num2 = 23;
					continue;
					IL_0327:
					num13 += num9;
					num10++;
					num2 = 17;
					continue;
					IL_0340:
					num2 = 6;
					continue;
					IL_04AC:
					if (num4 >= num9)
					{
						num2 = 12;
						continue;
					}
					A_0[num5 + num4] = array[num8];
					num8++;
					num4++;
					num2 = 14;
					continue;
					IL_03FF:
					num2 = 21;
					continue;
					IL_04A0:
					num2 = 18;
				}
			}
			return false;
			IL_01EE:
			return this.ᜇ();
		}
	}

	// Token: 0x06002959 RID: 10585 RVA: 0x00201ECC File Offset: 0x00200ECC
	private bool ᜇ(byte[] A_0, int A_1, int A_2, short A_3)
	{
		int num = 15;
		for (;;)
		{
			int num2 = A_2 / this.\u171C;
			int num3 = 11;
			for (;;)
			{
				byte[][] array;
				switch (num3)
				{
				case 0:
					goto IL_01AB;
				case 1:
					if (!this.ᜀ.ᜧ())
					{
						num3 = 4;
						continue;
					}
					goto IL_01D1;
				case 2:
					goto IL_00FA;
				case 3:
					return true;
				case 4:
					num3 = 16;
					continue;
				case 5:
					return false;
				case 6:
					goto IL_012F;
				case 7:
					this.ᜀ.ᜤ++;
					num3 = 6;
					continue;
				case 8:
					sprὋ.ᜀ(this.ᜀ, this.ᜀ.ᜮ, this.ᜀ.ᜟ, PdfNamedAction.b("\ueb8cﶎ\uf090\uf092\ue194ﺖ\uf698\uf59aﲜ\uf39e膠킢욤욦잨잪쒬솮풰鎲톴\udeb6쪸\ud8ba\udcbc춾ꗀꛂꇄ", num), new object[0]);
					num3 = 2;
					continue;
				case 9:
					if (this.ᜀ(array, 1) == 1)
					{
						num3 = 15;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00FA;
					default:
						if (false)
						{
						}
						num3 = 5;
						continue;
					}
					break;
				case 10:
					if (num2-- <= 0)
					{
						num3 = 3;
						continue;
					}
					Buffer.BlockCopy(A_0, A_1, array[0], 0, this.\u171C);
					if (true)
					{
					}
					num3 = 9;
					continue;
				case 11:
					if (A_2 % this.\u171C != 0)
					{
						num3 = 8;
						continue;
					}
					goto IL_00FA;
				case 12:
					goto IL_01D1;
				case 13:
					num2 = this.ᜀ.ᜣ.ᜂ - this.ᜀ.ᜤ;
					num3 = 12;
					continue;
				case 14:
					goto IL_01AB;
				case 15:
					if (num2 > 0)
					{
						num3 = 7;
						continue;
					}
					goto IL_012F;
				case 16:
					if (this.ᜀ.ᜤ + num2 > this.ᜀ.ᜣ.ᜂ)
					{
						num3 = 13;
						continue;
					}
					goto IL_01D1;
				}
				break;
				IL_00FA:
				num3 = 1;
				continue;
				IL_012F:
				A_1 += this.\u171C;
				num3 = 14;
				continue;
				IL_01AB:
				num3 = 10;
				continue;
				IL_01D1:
				array = new byte[][] { new byte[this.\u171C] };
				num3 = 0;
			}
		}
		return false;
	}

	// Token: 0x0600295A RID: 10586 RVA: 0x00202134 File Offset: 0x00201134
	private new bool ᜀ(byte[] A_0, int A_1, int A_2, short A_3)
	{
		int num = 18;
		switch (0)
		{
		default:
			for (;;)
			{
				int num2 = ((this.ᜅ.ᜧ() + this.ᜈ - 1) / this.ᜈ * (this.ᜈ * this.ᜉ + 2) * this.ᜅ.ᜥ() + 7) / 8;
				int num3 = A_2 / num2 * this.ᜉ;
				int num4 = 2;
				for (;;)
				{
					int num12;
					int num18;
					switch (num4)
					{
					case 0:
					{
						int num5;
						int num6;
						if (num5 >= num6)
						{
							num4 = 27;
							continue;
						}
						int num8;
						int num7 = A_1 + num8;
						int num9;
						byte[] array = this.\u171D[num9][this.\u171E * num6 + num5];
						int num10 = 0;
						num4 = 16;
						continue;
					}
					case 1:
						goto IL_0285;
					case 2:
						if (A_2 % num2 != 0)
						{
							num4 = 20;
							continue;
						}
						goto IL_04ED;
					case 3:
					{
						int num7;
						num7 += this.ᜟ;
						num4 = 31;
						continue;
					}
					case 4:
						if (this.\u171E >= 8)
						{
							num4 = 21;
							continue;
						}
						goto IL_048B;
					case 5:
						goto IL_0350;
					case 6:
						return true;
					case 7:
						goto IL_0418;
					case 8:
						this.\u171E++;
						num4 = 4;
						continue;
					case 9:
						goto IL_0151;
					case 10:
					{
						int num11 = num12;
						num4 = 5;
						continue;
					}
					case 11:
						goto IL_048B;
					case 12:
						goto IL_012B;
					case 13:
					{
						int num11;
						if (num11-- <= 0)
						{
							num4 = 37;
							continue;
						}
						int num7;
						byte[] array;
						int num10;
						array[num10] = A_0[num7];
						num10++;
						num7 += this.ᜟ;
						num4 = 15;
						continue;
					}
					case 14:
						goto IL_0151;
					case 15:
						goto IL_0350;
					case 16:
					{
						if (true)
						{
						}
						int num13;
						if (num13 == 1)
						{
							num4 = 10;
							continue;
						}
						int num14 = num12;
						num4 = 28;
						continue;
					}
					case 17:
					{
						int num15;
						if (this.ᜁ(this.\u171D, num15) != num15)
						{
							num4 = 29;
							continue;
						}
						this.\u171E = 0;
						num4 = 11;
						continue;
					}
					case 18:
					{
						int num14;
						if (num14-- <= 0)
						{
							num4 = 9;
							continue;
						}
						int num16 = 0;
						num4 = 19;
						continue;
					}
					case 19:
						goto IL_0418;
					case 20:
						sprὋ.ᜀ(this.ᜀ, this.ᜀ.ᜮ, this.ᜀ.ᜟ, PdfNamedAction.b("\uf68f\ue091\uf593\uf595\uec97\uf399\uf39b\uf09d솟캡蒣향쮧쮩슫슭\ud9af\udcb1톳隵\udcb7펹쾻\uddbdꆿ냁ꃃꏅ곇", num), new object[0]);
						num4 = 34;
						continue;
					case 21:
					{
						int num15 = this.ᜅ.ᜟ() * 8;
						num4 = 17;
						continue;
					}
					case 22:
					{
						int num13;
						int num16;
						if (num16 >= num13)
						{
							num4 = 3;
							continue;
						}
						int num7;
						byte[] array;
						int num10;
						array[num10] = A_0[num7 + num16];
						num10++;
						num16++;
						num4 = 7;
						continue;
					}
					case 23:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_012B;
						default:
							if (false)
							{
							}
							goto IL_053A;
						}
						break;
					case 24:
					{
						int num8;
						int num13;
						num8 += num13;
						int num5;
						num5++;
						num4 = 35;
						continue;
					}
					case 25:
					{
						if (num3 <= 0)
						{
							num4 = 6;
							continue;
						}
						int num8 = 0;
						int num9 = 0;
						num4 = 38;
						continue;
					}
					case 26:
						goto IL_0285;
					case 27:
					{
						int num9;
						num9++;
						num4 = 23;
						continue;
					}
					case 28:
						goto IL_0231;
					case 29:
						return false;
					case 30:
					{
						int num9;
						if (num9 >= this.ᜅ.ᜇ())
						{
							num4 = 8;
							continue;
						}
						spr\u2387 spr_u = this.ᜅ.ᜉ()[num9];
						int num13 = spr_u.ᜇ();
						int num6 = spr_u.ᜅ();
						int num17 = spr_u.ᜀ() * 8 - num12 * num13;
						int num5 = 0;
						num4 = 12;
						continue;
					}
					case 31:
						goto IL_0231;
					case 32:
						goto IL_043B;
					case 33:
					{
						int num17;
						if (num18 >= num17)
						{
							num4 = 24;
							continue;
						}
						byte[] array;
						int num10;
						array[num10] = array[num10 - 1];
						num10++;
						num18++;
						num4 = 36;
						continue;
					}
					case 34:
						goto IL_04ED;
					case 35:
						goto IL_012B;
					case 36:
						goto IL_043B;
					case 37:
						num4 = 14;
						continue;
					case 38:
						goto IL_053A;
					}
					break;
					IL_012B:
					num4 = 0;
					continue;
					IL_0151:
					num18 = 0;
					num4 = 32;
					continue;
					IL_0231:
					num4 = 18;
					continue;
					IL_0285:
					num4 = 25;
					continue;
					IL_0350:
					num4 = 13;
					continue;
					IL_0418:
					num4 = 22;
					continue;
					IL_043B:
					num4 = 33;
					continue;
					IL_048B:
					this.ᜀ.ᜤ += this.ᜉ;
					A_1 += this.\u171C;
					num3 -= this.ᜉ;
					num4 = 1;
					continue;
					IL_04ED:
					num12 = this.ᜅ.ᜉ()[1].ᜄ();
					num4 = 26;
					continue;
					IL_053A:
					num4 = 30;
				}
			}
			return false;
		}
	}

	// Token: 0x0600295B RID: 10587 RVA: 0x002026AC File Offset: 0x002016AC
	private new int ᜂ(int A_0)
	{
		for (;;)
		{
			A_0 = base.ᜃ(A_0);
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				num = 1;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					return A_0;
				case 1:
					if (true)
					{
					}
					if (A_0 < this.ᜀ.ᜣ.ᜂ)
					{
						num = 2;
						continue;
					}
					return A_0;
				case 2:
					A_0 = sprὋ.ᜁ(A_0, (int)(this.ᜀ.ᜣ.ᜧ[1] * 8));
					num = 0;
					continue;
				}
				break;
			}
		}
		return A_0;
	}

	// Token: 0x0600295C RID: 10588 RVA: 0x00202754 File Offset: 0x00201754
	private new void ᜀ(ref int A_0, ref int A_1)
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
		base.ᜁ(ref A_0, ref A_1);
		A_0 = sprὋ.ᜁ(A_0, (int)(this.ᜀ.ᜣ.ᜧ[0] * 8));
		A_1 = sprὋ.ᜁ(A_1, (int)(this.ᜀ.ᜣ.ᜧ[1] * 8));
	}

	// Token: 0x0600295D RID: 10589 RVA: 0x002027D4 File Offset: 0x002017D4
	private bool ᜑ()
	{
		try
		{
			this.ᜅ = new spr\u207A(new sprᯥ(this));
			this.ᜇ = this.ᜅ;
		}
		catch (Exception)
		{
			return false;
		}
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
		{
			bool flag;
			return flag;
		}
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			return true;
		}
	}

	// Token: 0x0600295E RID: 10590 RVA: 0x00202848 File Offset: 0x00201848
	private bool ᜐ()
	{
		try
		{
			if (true)
			{
			}
			this.ᜆ = new spr\u1A55(new sprᯥ(this));
			this.ᜇ = this.ᜆ;
		}
		catch (Exception)
		{
			return false;
		}
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
		{
			bool flag;
			return flag;
		}
		default:
			if (false)
			{
			}
			return true;
		}
	}

	// Token: 0x0600295F RID: 10591 RVA: 0x002028BC File Offset: 0x002018BC
	private bool ᜏ()
	{
		bool flag;
		try
		{
			this.ᜅ.ᜋ();
		}
		catch (Exception)
		{
			flag = false;
			goto IL_003A;
		}
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_003A:
			if (true)
			{
			}
			return flag;
		default:
			if (false)
			{
			}
			return true;
		}
	}

	// Token: 0x06002960 RID: 10592 RVA: 0x0020291C File Offset: 0x0020191C
	private new bool ᜀ(J_COLOR_SPACE A_0)
	{
		try
		{
			this.ᜅ.ᜀ(A_0);
		}
		catch (Exception)
		{
			return false;
		}
		if (true)
		{
		}
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
		{
			bool flag;
			return flag;
		}
		default:
			if (false)
			{
			}
			return true;
		}
	}

	// Token: 0x06002961 RID: 10593 RVA: 0x00202980 File Offset: 0x00201980
	private new bool ᜀ(int A_0, bool A_1)
	{
		try
		{
			this.ᜅ.ᜁ(A_0, A_1);
		}
		catch (Exception)
		{
			return false;
		}
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
		{
			bool flag;
			return flag;
		}
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			return true;
		}
	}

	// Token: 0x06002962 RID: 10594 RVA: 0x002029E4 File Offset: 0x002019E4
	private new bool ᜂ(bool A_0)
	{
		try
		{
			this.ᜅ.ᜈ(A_0);
		}
		catch (Exception)
		{
			return false;
		}
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
		{
			bool flag;
			return flag;
		}
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			return true;
		}
	}

	// Token: 0x06002963 RID: 10595 RVA: 0x00202A48 File Offset: 0x00201A48
	private new bool ᜁ(bool A_0)
	{
		try
		{
			this.ᜅ.ᜅ(A_0);
		}
		catch (Exception)
		{
			return false;
		}
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
		{
			bool flag;
			return flag;
		}
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			return true;
		}
	}

	// Token: 0x06002964 RID: 10596 RVA: 0x00202AAC File Offset: 0x00201AAC
	private new int ᜀ(byte[][] A_0, int A_1)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return num;
		}
		if (false)
		{
		}
		if (true)
		{
		}
		num = 0;
		int num2;
		try
		{
			return this.ᜅ.ᜀ(A_0, A_1);
		}
		catch (Exception)
		{
			num2 = -1;
		}
		return num2;
	}

	// Token: 0x06002965 RID: 10597 RVA: 0x00202B14 File Offset: 0x00201B14
	private new int ᜁ(byte[][][] A_0, int A_1)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return num;
		}
		if (false)
		{
		}
		if (true)
		{
		}
		num = 0;
		int num2;
		try
		{
			return this.ᜅ.ᜀ(A_0, A_1);
		}
		catch (Exception)
		{
			num2 = -1;
		}
		return num2;
	}

	// Token: 0x06002966 RID: 10598 RVA: 0x00202B7C File Offset: 0x00201B7C
	private bool ᜎ()
	{
		try
		{
			this.ᜅ.ᜆ();
		}
		catch (Exception)
		{
			return false;
		}
		if (true)
		{
		}
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
		{
			bool flag;
			return flag;
		}
		default:
			if (false)
			{
			}
			return true;
		}
	}

	// Token: 0x06002967 RID: 10599 RVA: 0x00202BDC File Offset: 0x00201BDC
	private bool ᜍ()
	{
		try
		{
			this.ᜅ.\u171E();
		}
		catch (Exception)
		{
			return false;
		}
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
		{
			bool flag;
			return flag;
		}
		default:
			if (false)
			{
			}
			if (true)
			{
			}
			return true;
		}
	}

	// Token: 0x06002968 RID: 10600 RVA: 0x00202C3C File Offset: 0x00201C3C
	private new ReadResult ᜀ(bool A_0)
	{
		ReadResult readResult;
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
			readResult = ReadResult.JPEG_SUSPENDED;
			ReadResult readResult2;
			try
			{
				readResult = this.ᜆ.ᜇ(A_0);
				break;
			}
			catch (Exception)
			{
				readResult2 = ReadResult.JPEG_SUSPENDED;
			}
			if (true)
			{
			}
			return readResult2;
		}
		}
		return readResult;
	}

	// Token: 0x06002969 RID: 10601 RVA: 0x00202CA4 File Offset: 0x00201CA4
	private bool ᜊ()
	{
		try
		{
			this.ᜆ.ᜮ();
		}
		catch (Exception)
		{
			return false;
		}
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
		{
			bool flag;
			return flag;
		}
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			return true;
		}
	}

	// Token: 0x0600296A RID: 10602 RVA: 0x00202D08 File Offset: 0x00201D08
	private new int ᜀ(byte[][][] A_0, int A_1)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (true)
			{
			}
			if (false)
			{
			}
			num = 0;
			int num2;
			try
			{
				num = this.ᜆ.ᜀ(A_0, A_1);
				break;
			}
			catch (Exception)
			{
				num2 = -1;
			}
			return num2;
		}
		}
		return num;
	}

	// Token: 0x0600296B RID: 10603 RVA: 0x00202D70 File Offset: 0x00201D70
	private bool ᜇ()
	{
		bool flag;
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
			flag = true;
			bool flag2;
			try
			{
				flag = this.ᜆ.ᜈ();
				break;
			}
			catch (Exception)
			{
				flag2 = false;
			}
			if (true)
			{
			}
			return flag2;
		}
		}
		return flag;
	}

	// Token: 0x0600296C RID: 10604 RVA: 0x00202DD8 File Offset: 0x00201DD8
	private bool ᜆ()
	{
		try
		{
			this.ᜇ.\u173C();
		}
		catch (Exception)
		{
			return false;
		}
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
		{
			bool flag;
			return flag;
		}
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			return true;
		}
	}

	// Token: 0x0600296D RID: 10605 RVA: 0x00202E38 File Offset: 0x00201E38
	private bool ᜅ()
	{
		try
		{
			this.ᜇ.\u173D();
		}
		catch (Exception)
		{
			return false;
		}
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
		{
			bool flag;
			return flag;
		}
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			return true;
		}
	}

	// Token: 0x0600296E RID: 10606 RVA: 0x00202E98 File Offset: 0x00201E98
	private new static byte[][] ᜀ(int A_0, int A_1)
	{
		byte[][] array;
		for (;;)
		{
			array = new byte[A_1][];
			int num = 0;
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return array;
			default:
			{
				if (false)
				{
				}
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (num >= A_1)
						{
							num2 = 2;
							continue;
						}
						array[num] = new byte[A_0];
						num++;
						num2 = 1;
						continue;
					case 1:
						goto IL_0059;
					case 2:
						return array;
					case 3:
						goto IL_0059;
					}
					break;
					IL_0059:
					num2 = 0;
				}
				break;
			}
			}
		}
		return array;
	}

	// Token: 0x0600296F RID: 10607 RVA: 0x00202F30 File Offset: 0x00201F30
	private new bool ᜀ(spr\u2387[] A_0, int A_1)
	{
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				IL_002F:
				num = 0;
				int num2 = 0;
				for (;;)
				{
					IL_0033:
					int num3 = 1;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0033;
							default:
							{
								if (false)
								{
								}
								if (num2 >= A_1)
								{
									num3 = 2;
									continue;
								}
								spr\u2387 spr_u = A_0[num2];
								num += spr_u.ᜇ() * spr_u.ᜅ();
								byte[][] array = spr\u1D67.ᜀ(spr_u.ᜀ() * 8, spr_u.ᜅ() * 8);
								this.\u171D[num2] = array;
								num2++;
								num3 = 3;
								continue;
							}
							}
							break;
						case 1:
							goto IL_003E;
						case 2:
							goto IL_007A;
						case 3:
							goto IL_003E;
						}
						goto IL_002F;
						IL_003E:
						num3 = 0;
					}
				}
			}
			IL_007A:
			this.ᜟ = num;
			return true;
		}
		}
	}

	// Token: 0x06002970 RID: 10608 RVA: 0x0020300C File Offset: 0x0020200C
	private new void ᜁ(int A_0)
	{
		for (;;)
		{
			spr\u2581 spr_u;
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_005B:
				spr_u.ᜀ(false);
				num = 0;
				break;
			default:
				if (false)
				{
				}
				spr_u = this.ᜅ.ᜐ()[A_0];
				num = 1;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_006C;
				case 1:
					if (spr_u != null)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					goto IL_005B;
				}
				break;
			}
		}
		IL_006C:
		if (true)
		{
		}
	}

	// Token: 0x06002971 RID: 10609 RVA: 0x00203090 File Offset: 0x00202090
	private new void ᜀ(int A_0)
	{
		for (;;)
		{
			spr\u1DAF spr_u1DAF = this.ᜅ.\u1718()[A_0];
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0054;
				case 1:
					if (spr_u1DAF != null)
					{
						num = 3;
						continue;
					}
					goto IL_0054;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006A;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						spr_u1DAF.ᜀ(false);
						num = 4;
						continue;
					}
					break;
				case 3:
					spr_u1DAF.ᜀ(false);
					num = 0;
					continue;
				case 4:
					return;
				case 5:
					goto IL_006A;
				}
				break;
				IL_0054:
				spr_u1DAF = this.ᜅ.ᜦ()[A_0];
				num = 5;
				continue;
				IL_006A:
				if (spr_u1DAF == null)
				{
					return;
				}
				num = 2;
			}
		}
	}

	// Token: 0x06002972 RID: 10610 RVA: 0x00203158 File Offset: 0x00202158
	private void ᜄ()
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
		this.ᜅ.ᜀ(new spr\u23C8(this.ᜀ));
	}

	// Token: 0x06002973 RID: 10611 RVA: 0x002031AC File Offset: 0x002021AC
	private bool ᜃ()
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
		this.ᜋ = 1000;
		this.ᜊ = new byte[this.ᜋ];
		this.ᜅ.ᜀ(new spr\u1D54(this));
		return true;
	}

	// Token: 0x06002974 RID: 10612 RVA: 0x00203218 File Offset: 0x00202218
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u1D67()
	{
		int num = 8;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		spr\u1D67.\u1714 = new sprᜃ[]
		{
			new sprᜃ(TiffTag.JPEGTABLES, -3, -3, TiffType.UNDEFINED, 66, false, true, PdfNamedAction.b("첅\ud887쾉쮋\uda8d\uf18f\uf091\uf893\uf395\ueb97", num)),
			new sprᜃ(TiffTag.JPEGQUALITY, 0, 0, TiffType.NOTYPE, 0, true, false, ""),
			new sprᜃ(TiffTag.JPEGCOLORMODE, 0, 0, TiffType.NOTYPE, 0, false, false, ""),
			new sprᜃ(TiffTag.JPEGTABLESMODE, 0, 0, TiffType.NOTYPE, 0, false, false, ""),
			new sprᜃ(TiffTag.FAXRECVPARAMS, 1, 1, TiffType.LONG, 67, true, false, PdfNamedAction.b("삅\ue987\uf289\ude8b\ueb8d\uf38f\ue491쒓\uf795\uea97ﮙ\uf19b\ued9d", num)),
			new sprᜃ(TiffTag.FAXSUBADDRESS, -1, -1, TiffType.ASCII, 68, true, false, PdfNamedAction.b("삅\ue987\uf289\udf8bﮍ\uf28f펑\uf093\uf295\uea97ﾙ\uef9b\ued9d", num)),
			new sprᜃ(TiffTag.FAXRECVTIME, 1, 1, TiffType.LONG, 69, true, false, PdfNamedAction.b("삅\ue987\uf289\ude8b\ueb8d\uf38f\ue491삓ﾕ\uf597ﾙ", num)),
			new sprᜃ(TiffTag.FAXDCS, -1, -1, TiffType.ASCII, 70, true, false, PdfNamedAction.b("삅\ue987\uf289좋\ued8d\ue38f", num))
		};
	}

	// Token: 0x040020A1 RID: 8353
	public new const int ᜀ = 66;

	// Token: 0x040020A2 RID: 8354
	public new const int ᜁ = 67;

	// Token: 0x040020A3 RID: 8355
	public new const int ᜂ = 68;

	// Token: 0x040020A4 RID: 8356
	public new const int ᜃ = 69;

	// Token: 0x040020A5 RID: 8357
	public new const int ᜄ = 70;

	// Token: 0x040020A6 RID: 8358
	internal new spr\u207A ᜅ;

	// Token: 0x040020A7 RID: 8359
	internal new spr\u1A55 ᜆ;

	// Token: 0x040020A8 RID: 8360
	internal spr\u1DA9 ᜇ;

	// Token: 0x040020A9 RID: 8361
	internal new int ᜈ;

	// Token: 0x040020AA RID: 8362
	internal new int ᜉ;

	// Token: 0x040020AB RID: 8363
	internal byte[] ᜊ;

	// Token: 0x040020AC RID: 8364
	internal new int ᜋ;

	// Token: 0x040020AD RID: 8365
	internal new int ᜌ;

	// Token: 0x040020AE RID: 8366
	internal JpegColorMode ᜍ;

	// Token: 0x040020AF RID: 8367
	internal JpegTablesMode ᜎ;

	// Token: 0x040020B0 RID: 8368
	internal bool ᜏ;

	// Token: 0x040020B1 RID: 8369
	internal int ᜐ;

	// Token: 0x040020B2 RID: 8370
	internal string ᜑ;

	// Token: 0x040020B3 RID: 8371
	internal int \u1712;

	// Token: 0x040020B4 RID: 8372
	internal string \u1713;

	// Token: 0x040020B5 RID: 8373
	private static readonly sprᜃ[] \u1714;

	// Token: 0x040020B6 RID: 8374
	private bool \u1715;

	// Token: 0x040020B7 RID: 8375
	private bool \u1716;

	// Token: 0x040020B8 RID: 8376
	private spr\u1C31 \u1717;

	// Token: 0x040020B9 RID: 8377
	private spr\u1C31 \u1718;

	// Token: 0x040020BA RID: 8378
	private bool \u1719;

	// Token: 0x040020BB RID: 8379
	internal new spr\u20F6 \u171A;

	// Token: 0x040020BC RID: 8380
	private Photometric \u171B;

	// Token: 0x040020BD RID: 8381
	private int \u171C;

	// Token: 0x040020BE RID: 8382
	private byte[][][] \u171D = new byte[10][][];

	// Token: 0x040020BF RID: 8383
	private int \u171E;

	// Token: 0x040020C0 RID: 8384
	private int ᜟ;
}
