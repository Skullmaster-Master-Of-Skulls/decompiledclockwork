using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Tiff.Enums;
using Spire.Pdf.General.Render.Decode.Tiff.Internal;

// Token: 0x0200059B RID: 1435
internal class sprΩ : spr\u22FB
{
	// Token: 0x06002975 RID: 10613 RVA: 0x00203360 File Offset: 0x00202360
	public sprΩ(sprὋ A_0, Compression A_1, string A_2)
		: base(A_0, A_1, A_2)
	{
		this.\u1734 = new spr\u2261();
	}

	// Token: 0x06002976 RID: 10614 RVA: 0x00203384 File Offset: 0x00202384
	private void \u1716()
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
		this.ᜦ = FaxMode.CLASSIC;
		this.ᜧ = Group3Opt.UNKNOWN;
		this.ᜨ = CleanFaxData.CLEAN;
		this.ᜩ = 0;
		this.ᜪ = 0;
		this.ᜫ = 0;
		this.ᜬ = null;
		this.ᜭ = 0;
		this.ᜮ = null;
		this.ᜯ = null;
		this.\u1735 = 0;
		this.\u1736 = 0;
		this.\u1737 = 0;
		this.\u1738 = sprΩ.Decoder.useFax3_1DDecoder;
		this.\u1739 = null;
		this.\u173A = 0;
		this.\u173B = 0;
		this.\u173C = 0;
		this.\u173D = null;
		this.\u173E = 0;
		this.\u173F = 0;
		this.ᝀ = 0;
		this.ᝁ = 0;
		this.ᝂ = 0;
		this.ᝃ = 0;
		this.ᝄ = 0;
		this.ᝅ = sprΩ.Fax3Encoder.useFax1DEncoder;
		this.ᝆ = false;
		this.ᝇ = null;
		this.ᝈ = 0;
		this.ᝉ = 0;
		this.ᝊ = 0;
		this.ᝋ = null;
		this.ᝌ = 0;
	}

	// Token: 0x06002977 RID: 10615 RVA: 0x002034B0 File Offset: 0x002024B0
	public override bool ᜀ()
	{
		for (;;)
		{
			Compression compression = this.ᜁ;
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (compression != Compression.CCITTRLEW)
					{
						num = 2;
						continue;
					}
					goto IL_00B9;
				case 1:
					return false;
				case 2:
					num = 1;
					continue;
				case 3:
					switch (compression)
					{
					case Compression.CCITTRLE:
						goto IL_0074;
					case Compression.CCITTFAX3:
						goto IL_006D;
					case Compression.CCITTFAX4:
						goto IL_009B;
					default:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_006B;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num = 4;
							continue;
						}
						break;
					}
					break;
				case 4:
					goto IL_006B;
				}
				break;
				IL_006B:
				num = 0;
			}
		}
		IL_006D:
		return this.ᜍ();
		IL_0074:
		return this.ᜆ();
		IL_009B:
		return this.ᜄ();
		IL_00B9:
		return this.ᜅ();
	}

	// Token: 0x06002978 RID: 10616 RVA: 0x00203580 File Offset: 0x00202580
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

	// Token: 0x06002979 RID: 10617 RVA: 0x002035BC File Offset: 0x002025BC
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

	// Token: 0x0600297A RID: 10618 RVA: 0x002035F8 File Offset: 0x002025F8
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

	// Token: 0x0600297B RID: 10619 RVA: 0x0020363C File Offset: 0x0020263C
	public override bool ᜁ(short A_0)
	{
		for (;;)
		{
			IL_0014:
			this.\u173B = 0;
			this.\u173A = 0;
			this.\u173C = 0;
			this.\u1739 = sprὋ.ᜂ(this.ᜀ.ᜣ.ᜍ != FillOrder.LSB2MSB);
			if (true)
			{
			}
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0080:
				if (this.\u173E < 0)
				{
					goto IL_00C6;
				}
				num = 2;
				break;
			case 1:
				goto IL_0072;
			default:
				goto IL_0072;
			}
			for (;;)
			{
				IL_0002:
				switch (num)
				{
				case 0:
					goto IL_0080;
				case 1:
					goto IL_00C4;
				case 2:
					this.\u173D[this.\u173E] = this.\u1737;
					this.\u173D[this.\u173E + 1] = 0;
					num = 1;
					continue;
				}
				goto IL_0014;
			}
			IL_0072:
			if (false)
			{
			}
			num = 0;
			goto IL_0002;
		}
		IL_00C4:
		IL_00C6:
		this.ᝊ = 0;
		return true;
	}

	// Token: 0x0600297C RID: 10620 RVA: 0x00203718 File Offset: 0x00202718
	public override bool ᜄ(byte[] A_0, int A_1, int A_2, short A_3)
	{
		for (;;)
		{
			sprΩ.Decoder u = this.\u1738;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					for (;;)
					{
						if (true)
						{
						}
						switch (u)
						{
						case sprΩ.Decoder.useFax3_1DDecoder:
							goto IL_009C;
						case sprΩ.Decoder.useFax3_2DDecoder:
							goto IL_007B;
						case sprΩ.Decoder.useFax4Decoder:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								goto IL_006B;
							}
							break;
						case sprΩ.Decoder.useFax3RLEDecoder:
							goto IL_0092;
						}
						break;
					}
					num = 1;
					continue;
				case 1:
					num = 2;
					continue;
				case 2:
					return false;
				}
				break;
			}
		}
		IL_006B:
		if (false)
		{
		}
		return this.ᜁ(A_0, A_1, A_2);
		IL_007B:
		return this.ᜅ(A_0, A_1, A_2);
		IL_0092:
		return this.ᜂ(A_0, A_1, A_2);
		IL_009C:
		return this.ᜆ(A_0, A_1, A_2);
	}

	// Token: 0x0600297D RID: 10621 RVA: 0x002037CC File Offset: 0x002027CC
	public override bool ᜂ(byte[] A_0, int A_1, int A_2, short A_3)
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
		return this.ᜄ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x0600297E RID: 10622 RVA: 0x00203814 File Offset: 0x00202814
	public override bool ᜃ(byte[] A_0, int A_1, int A_2, short A_3)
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
		return this.ᜄ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x0600297F RID: 10623 RVA: 0x0020385C File Offset: 0x0020285C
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
		return this.\u1712();
	}

	// Token: 0x06002980 RID: 10624 RVA: 0x002038A0 File Offset: 0x002028A0
	public override bool ᜀ(short A_0)
	{
		for (;;)
		{
			if (true)
			{
			}
			this.\u173B = 8;
			this.\u173A = 0;
			this.ᝅ = sprΩ.Fax3Encoder.useFax1DEncoder;
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0140;
				case 1:
					goto IL_009F;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C9;
					default:
					{
						if (false)
						{
						}
						float num2;
						num2 *= 2.54f;
						num = 1;
						continue;
					}
					}
					break;
				case 3:
					goto IL_0187;
				case 4:
				{
					float num2;
					this.ᝉ = ((num2 > 150f) ? 4 : 2);
					this.ᝈ = this.ᝉ - 1;
					num = 3;
					continue;
				}
				case 5:
					if (this.ᝇ != null)
					{
						num = 10;
						continue;
					}
					goto IL_00BE;
				case 6:
				{
					float num2 = this.ᜀ.ᜣ.\u1716;
					num = 7;
					continue;
				}
				case 7:
					if (this.ᜀ.ᜣ.\u1717 == ResUnit.CENTIMETER)
					{
						num = 2;
						continue;
					}
					goto IL_009F;
				case 8:
					goto IL_00C9;
				case 9:
					goto IL_00BE;
				case 10:
					Array.Clear(this.ᝇ, 0, this.ᝇ.Length);
					num = 9;
					continue;
				}
				break;
				IL_009F:
				num = 4;
				continue;
				IL_00BE:
				num = 8;
				continue;
				IL_00C9:
				if (this.\u1715())
				{
					num = 6;
				}
				else
				{
					this.ᝉ = 0;
					this.ᝈ = 0;
					num = 0;
				}
			}
		}
		IL_0140:
		IL_0187:
		this.ᝊ = 0;
		return true;
	}

	// Token: 0x06002981 RID: 10625 RVA: 0x00203A40 File Offset: 0x00202A40
	public override bool ᜈ()
	{
		if (this.ᝆ)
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
			return this.ᜃ();
		}
		return this.ᜏ();
	}

	// Token: 0x06002982 RID: 10626 RVA: 0x00203A94 File Offset: 0x00202A94
	public override bool ᜁ(byte[] A_0, int A_1, int A_2, short A_3)
	{
		if (this.ᝆ)
		{
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0038;
			}
			if (false)
			{
			}
			IL_0038:
			return this.ᜀ(A_0, A_1, A_2);
		}
		return this.ᜃ(A_0, A_1, A_2);
	}

	// Token: 0x06002983 RID: 10627 RVA: 0x00203AEC File Offset: 0x00202AEC
	public override bool ᜆ(byte[] A_0, int A_1, int A_2, short A_3)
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
		return this.ᜁ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x06002984 RID: 10628 RVA: 0x00203B34 File Offset: 0x00202B34
	public override bool ᜅ(byte[] A_0, int A_1, int A_2, short A_3)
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
		return this.ᜁ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x06002985 RID: 10629 RVA: 0x00203B7C File Offset: 0x00202B7C
	public override void \u171A()
	{
		switch (0)
		{
		default:
		{
			int num = 8;
			for (;;)
			{
				int num3;
				int num4;
				switch (num)
				{
				case 0:
				{
					int num2 = 1;
					num = 7;
					continue;
				}
				case 1:
					if (this.\u1715())
					{
						num = 9;
						continue;
					}
					goto IL_012D;
				case 2:
					goto IL_00E5;
				case 3:
					return;
				case 4:
					goto IL_012D;
				case 5:
				{
					int num2 = 1;
					num3 = 12;
					goto IL_0108;
				}
				case 6:
					this.ᜊ();
					num = 3;
					continue;
				case 7:
					goto IL_0092;
				case 8:
					if (true)
					{
					}
					break;
				case 9:
				{
					int num2;
					bool flag = (num2 << 1 != 0) | (this.ᝅ == sprΩ.Fax3Encoder.useFax1DEncoder);
					num = 13;
					continue;
				}
				case 10:
				{
					if (num4 >= 6)
					{
						num = 6;
						continue;
					}
					int num2;
					this.ᜀ(num2, num3);
					num4++;
					num = 2;
					continue;
				}
				case 11:
					goto IL_00E5;
				case 12:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0108;
					default:
						if (false)
						{
						}
						goto IL_0092;
					}
					break;
				case 13:
				{
					bool flag;
					if (flag)
					{
						num = 0;
						continue;
					}
					int num2 = 0;
					num = 12;
					continue;
				}
				}
				if ((this.ᜦ & FaxMode.NORTC) == FaxMode.CLASSIC)
				{
					num = 5;
					continue;
				}
				break;
				IL_0092:
				num3++;
				num = 4;
				continue;
				IL_00E5:
				num = 10;
				continue;
				IL_0108:
				num = 1;
				continue;
				IL_012D:
				num4 = 0;
				num = 11;
			}
			return;
		}
		}
	}

	// Token: 0x06002986 RID: 10630 RVA: 0x00203D1C File Offset: 0x00202D1C
	public override void ᜉ()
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
		this.ᜀ.ᜰ = this.\u1733;
	}

	// Token: 0x06002987 RID: 10631 RVA: 0x00203D68 File Offset: 0x00202D68
	private bool \u1715()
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
		return (this.ᜧ & Group3Opt.ENCODING2D) != (Group3Opt)0;
	}

	// Token: 0x06002988 RID: 10632 RVA: 0x00203DB4 File Offset: 0x00202DB4
	private new void ᜀ(ref int A_0)
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0055;
			case 1:
				goto IL_00FD;
			case 2:
				if (A_0 <= this.ᝀ)
				{
					goto IL_006A;
				}
				goto IL_00FF;
			case 3:
				goto IL_0055;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006A;
				default:
					if (false)
					{
					}
					num = 6;
					continue;
				}
				break;
			case 6:
				if (A_0 >= this.\u1737)
				{
					num = 1;
					continue;
				}
				A_0 += this.\u173D[this.ᝄ] + this.\u173D[this.ᝄ + 1];
				this.ᝄ += 2;
				num = 3;
				continue;
			case 7:
				num = 0;
				continue;
			}
			if (this.ᝃ != this.ᝂ)
			{
				num = 7;
				continue;
			}
			break;
			IL_0055:
			num = 2;
			continue;
			IL_006A:
			num = 5;
		}
		IL_00FD:
		IL_00FF:
		if (true)
		{
		}
	}

	// Token: 0x06002989 RID: 10633 RVA: 0x00203EC8 File Offset: 0x00202EC8
	private new static void ᜀ(ref int A_0, ref int A_1)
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
		int num = A_0;
		A_0 = A_1;
		A_1 = num;
	}

	// Token: 0x0600298A RID: 10634 RVA: 0x00203F10 File Offset: 0x00202F10
	private static bool ᜈ(int A_0)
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
		return A_0 % 4 == 0;
	}

	// Token: 0x0600298B RID: 10635 RVA: 0x00203F54 File Offset: 0x00202F54
	private static bool ᜇ(int A_0)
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
		return A_0 % 2 == 0;
	}

	// Token: 0x0600298C RID: 10636 RVA: 0x00203F98 File Offset: 0x00202F98
	private new static void ᜀ(int A_0, byte[] A_1, ref int A_2, byte A_3)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0073;
			case 1:
				if (true)
				{
				}
				break;
			case 2:
			{
				int num2 = A_0;
				num = 4;
				continue;
			}
			case 3:
				return;
			case 4:
				goto IL_0073;
			case 5:
				A_2 += A_0;
				num = 3;
				continue;
			case 6:
			{
				int num2;
				if (num2 <= 0)
				{
					num = 5;
					continue;
				}
				A_1[A_2 + num2 - 1] = A_3;
				num2--;
				num = 0;
				continue;
			}
			case 7:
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
				num = 8;
				continue;
			case 8:
				if (A_0 > 0)
				{
					num = 2;
					continue;
				}
				return;
			}
			if (A_0 <= 7)
			{
				num = 7;
				continue;
			}
			break;
			IL_0073:
			num = 6;
		}
	}

	// Token: 0x0600298D RID: 10637 RVA: 0x00204088 File Offset: 0x00203088
	private new static void ᜀ(byte[] A_0, int A_1, int[] A_2, int A_3, int A_4, int A_5)
	{
		switch (0)
		{
		default:
		{
			int num = 27;
			for (;;)
			{
				int num3;
				int num6;
				int num9;
				int num10;
				int num11;
				int num13;
				int num14;
				int num15;
				switch (num)
				{
				case 0:
				{
					int num2;
					if (num2 != 0)
					{
						num = 7;
						continue;
					}
					goto IL_018C;
				}
				case 1:
					if (num3 > A_5)
					{
						num = 60;
						continue;
					}
					goto IL_025D;
				case 2:
				{
					int num4;
					if (num3 > 8 - num4)
					{
						num = 43;
						continue;
					}
					int num5 = num6;
					A_0[num5] |= (byte)(sprΩ.ᜥ[num3] >> num4);
					num = 38;
					continue;
				}
				case 3:
					A_2[A_4] = 0;
					A_4++;
					num = 5;
					continue;
				case 4:
					goto IL_03CE;
				case 5:
					goto IL_0567;
				case 6:
				{
					int num7 = num6;
					A_0[num7] |= (byte)(65280 >> num3);
					num = 40;
					continue;
				}
				case 7:
				{
					int num8 = num9;
					int num2;
					A_0[num8] &= (byte)(255 << 8 - num2);
					num9++;
					num3 -= 8 - num2;
					num = 15;
					continue;
				}
				case 8:
					if (num10 != 0)
					{
						num = 52;
						continue;
					}
					goto IL_03CE;
				case 9:
					goto IL_05D7;
				case 10:
					goto IL_07D1;
				case 11:
					goto IL_06C3;
				case 12:
					num = 30;
					continue;
				case 13:
					num = 57;
					continue;
				case 14:
					goto IL_01DF;
				case 15:
					goto IL_018C;
				case 16:
					num = 31;
					continue;
				case 17:
					if (num6 >= num11)
					{
						num = 20;
						continue;
					}
					A_0[num6] = byte.MaxValue;
					num6++;
					num = 9;
					continue;
				case 18:
				{
					int num2;
					if (num3 > 8 - num2)
					{
						num = 33;
						continue;
					}
					int num12 = num9;
					A_0[num12] &= (byte)(~(byte)(sprΩ.ᜥ[num3] >> num2));
					num = 11;
					continue;
				}
				case 19:
					goto IL_02B4;
				case 20:
					goto IL_0381;
				case 21:
					if (num13 / 4 > 1)
					{
						num = 13;
						continue;
					}
					goto IL_0381;
				case 22:
					if (num14 + num3 <= A_5)
					{
						if (true)
						{
						}
						num = 12;
						continue;
					}
					goto IL_0646;
				case 23:
					if (num10 / 4 > 1)
					{
						num = 62;
						continue;
					}
					goto IL_02CA;
				case 24:
				{
					num6 = A_1 + (num14 >> 3);
					int num4 = num14 & 7;
					num = 2;
					continue;
				}
				case 25:
					if (num13 != 0)
					{
						num = 49;
						continue;
					}
					goto IL_0291;
				case 26:
					if (num14 + num3 <= A_5)
					{
						num = 67;
						continue;
					}
					goto IL_016C;
				case 28:
					num = 32;
					continue;
				case 29:
					goto IL_03F1;
				case 30:
					if (num3 > A_5)
					{
						num = 45;
						continue;
					}
					goto IL_01DF;
				case 31:
					if (sprΩ.ᜈ(num9))
					{
						num = 54;
						continue;
					}
					A_0[num9] = 0;
					num9++;
					num10--;
					num = 46;
					continue;
				case 32:
					if (sprΩ.ᜈ(num6))
					{
						num = 66;
						continue;
					}
					A_0[num6] = byte.MaxValue;
					num6++;
					num13--;
					num = 64;
					continue;
				case 33:
					num = 0;
					continue;
				case 34:
					if (A_3 >= A_4)
					{
						num = 68;
						continue;
					}
					num3 = A_2[A_3];
					num = 22;
					continue;
				case 35:
					if (num9 >= num15)
					{
						num = 53;
						continue;
					}
					A_0[num9] = 0;
					num9++;
					num = 44;
					continue;
				case 36:
					if (num10 != 0)
					{
						num = 16;
						continue;
					}
					goto IL_04CA;
				case 37:
					goto IL_0291;
				case 38:
					goto IL_062D;
				case 39:
					goto IL_025D;
				case 40:
					goto IL_062D;
				case 41:
					if (num13 != 0)
					{
						num = 28;
						continue;
					}
					goto IL_04A2;
				case 42:
				{
					int num16 = num6;
					int num4;
					A_0[num16] |= (byte)(255 >> num4);
					num6++;
					num3 -= 8 - num4;
					num = 56;
					continue;
				}
				case 43:
					num = 65;
					continue;
				case 44:
					goto IL_03F1;
				case 45:
					goto IL_0646;
				case 46:
					goto IL_04F1;
				case 47:
					goto IL_03EC;
				case 48:
					goto IL_05D7;
				case 49:
					num = 21;
					continue;
				case 50:
					if (num3 != 0)
					{
						num = 24;
						continue;
					}
					goto IL_02B4;
				case 51:
					if (num3 != 0)
					{
						num = 6;
						continue;
					}
					goto IL_062D;
				case 52:
					num = 23;
					continue;
				case 53:
					goto IL_02CA;
				case 54:
					goto IL_04CA;
				case 55:
					goto IL_04F1;
				case 56:
					goto IL_07F3;
				case 57:
					goto IL_06F3;
				case 58:
					goto IL_057A;
				case 59:
					goto IL_06C3;
				case 60:
					goto IL_016C;
				case 61:
					goto IL_07D1;
				case 62:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_03EC;
					default:
						if (false)
						{
						}
						num = 55;
						continue;
					}
					break;
				case 63:
					if (num3 != 0)
					{
						num = 47;
						continue;
					}
					goto IL_06C3;
				case 64:
					goto IL_06F3;
				case 65:
				{
					int num4;
					if (num4 != 0)
					{
						num = 42;
						continue;
					}
					goto IL_07F3;
				}
				case 66:
					goto IL_04A2;
				case 67:
					num = 1;
					continue;
				case 68:
					return;
				case 69:
				{
					num9 = A_1 + (num14 >> 3);
					int num2 = num14 & 7;
					num = 18;
					continue;
				}
				case 70:
					if (num3 != 0)
					{
						num = 69;
						continue;
					}
					goto IL_057A;
				}
				if (((A_4 - A_3) & 1) != 0)
				{
					num = 3;
					continue;
				}
				goto IL_0567;
				IL_016C:
				A_2[A_3 + 1] = A_5 - num14;
				num3 = A_2[A_3 + 1];
				num = 39;
				continue;
				IL_018C:
				num10 = num3 >> 3;
				num = 8;
				continue;
				IL_01DF:
				num = 70;
				continue;
				IL_025D:
				num = 50;
				continue;
				IL_0291:
				num = 51;
				continue;
				IL_02B4:
				A_3 += 2;
				num = 61;
				continue;
				IL_02CA:
				sprΩ.ᜀ(num10, A_0, ref num9, 0);
				num3 &= 7;
				num = 4;
				continue;
				IL_0381:
				sprΩ.ᜀ(num13, A_0, ref num6, byte.MaxValue);
				num3 &= 7;
				num = 37;
				continue;
				IL_03CE:
				num = 63;
				continue;
				IL_03EC:
				int num17 = num9;
				A_0[num17] &= (byte)(255 >> num3);
				num = 59;
				continue;
				IL_03F1:
				num = 35;
				continue;
				IL_04A2:
				int num18 = num13 - num13 % 4;
				num13 -= num18;
				num11 = num18 + num6;
				num = 48;
				continue;
				IL_04CA:
				int num19 = num10 - num10 % 4;
				num10 -= num19;
				num15 = num19 + num9;
				num = 29;
				continue;
				IL_04F1:
				num = 36;
				continue;
				IL_0567:
				num14 = 0;
				num = 10;
				continue;
				IL_057A:
				num3 = A_2[A_3 + 1];
				num = 26;
				continue;
				IL_05D7:
				num = 17;
				continue;
				IL_062D:
				num14 += A_2[A_3 + 1];
				num = 19;
				continue;
				IL_0646:
				A_2[A_3] = A_5 - num14;
				num3 = A_2[A_3];
				num = 14;
				continue;
				IL_06C3:
				num14 += A_2[A_3];
				num = 58;
				continue;
				IL_06F3:
				num = 41;
				continue;
				IL_07D1:
				num = 34;
				continue;
				IL_07F3:
				num13 = num3 >> 3;
				num = 25;
			}
			return;
		}
		}
	}

	// Token: 0x0600298E RID: 10638 RVA: 0x002048B4 File Offset: 0x002038B4
	private new static int ᜁ(byte[] A_0, int A_1, int A_2, int A_3)
	{
		switch (0)
		{
		default:
		{
			int num;
			int num4;
			for (;;)
			{
				num = A_1 + (A_2 >> 3);
				int num2 = A_3 - A_2;
				int num3 = A_2 & 7;
				num4 = 0;
				int num5 = 37;
				for (;;)
				{
					switch (num5)
					{
					case 0:
						if (sprΩ.ᜈ(num))
						{
							num5 = 35;
							continue;
						}
						num5 = 9;
						continue;
					case 1:
						num4 = (int)sprΩ.ᜣ[((int)A_0[num] << num3) & 255];
						num5 = 27;
						continue;
					case 2:
						if (num3 != 0)
						{
							num5 = 1;
							continue;
						}
						goto IL_019E;
					case 3:
					{
						bool flag = false;
						num5 = 29;
						continue;
					}
					case 4:
					{
						if (num2 < 32)
						{
							num5 = 25;
							continue;
						}
						bool flag = true;
						int num6 = 0;
						num5 = 15;
						continue;
					}
					case 5:
					{
						int num6;
						if (A_0[num + num6] != 0)
						{
							num5 = 3;
							continue;
						}
						num6++;
						num5 = 23;
						continue;
					}
					case 6:
						goto IL_0352;
					case 7:
						num4 += ((num3 > num2) ? num2 : num3);
						num5 = 22;
						continue;
					case 8:
						goto IL_02FD;
					case 9:
						if (A_0[num] != 0)
						{
							num5 = 39;
							continue;
						}
						num4 += 8;
						num2 -= 8;
						num++;
						num5 = 6;
						continue;
					case 10:
						goto IL_011C;
					case 11:
						goto IL_023A;
					case 12:
						if (num2 >= 64)
						{
							num5 = 28;
							continue;
						}
						goto IL_023A;
					case 13:
						goto IL_0352;
					case 14:
						if (num4 > num2)
						{
							num5 = 34;
							continue;
						}
						goto IL_011C;
					case 15:
						goto IL_03D3;
					case 16:
						goto IL_0210;
					case 17:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0210;
						default:
							if (false)
							{
							}
							if (num3 + num4 < 8)
							{
								num5 = 38;
								continue;
							}
							num2 -= num4;
							num++;
							num5 = 36;
							continue;
						}
						break;
					case 18:
						num5 = 21;
						continue;
					case 19:
					{
						int num6;
						if (num6 >= 4)
						{
							num5 = 24;
							continue;
						}
						num5 = 5;
						continue;
					}
					case 20:
						goto IL_02FD;
					case 21:
						if (num2 > 0)
						{
							num5 = 31;
							continue;
						}
						return num4;
					case 22:
						goto IL_03C2;
					case 23:
						goto IL_03D3;
					case 24:
						goto IL_01F4;
					case 25:
						num5 = 33;
						continue;
					case 26:
						goto IL_0420;
					case 27:
						if (true)
						{
						}
						if (num4 > 8 - num3)
						{
							num5 = 43;
							continue;
						}
						goto IL_0420;
					case 28:
						num5 = 13;
						continue;
					case 29:
						goto IL_01F4;
					case 30:
						if (A_0[num] != 0)
						{
							num5 = 40;
							continue;
						}
						num4 += 8;
						num2 -= 8;
						num++;
						num5 = 11;
						continue;
					case 31:
						num3 = (int)sprΩ.ᜣ[(int)A_0[num]];
						num5 = 7;
						continue;
					case 32:
						if (num2 < 8)
						{
							num5 = 18;
							continue;
						}
						num5 = 30;
						continue;
					case 33:
						goto IL_023A;
					case 34:
						num4 = num2;
						num5 = 10;
						continue;
					case 35:
						num5 = 8;
						continue;
					case 36:
						goto IL_019E;
					case 37:
						if (num2 > 0)
						{
							num5 = 41;
							continue;
						}
						goto IL_019E;
					case 38:
						return num4;
					case 39:
						goto IL_0235;
					case 40:
						goto IL_0418;
					case 41:
						num5 = 2;
						continue;
					case 42:
					{
						bool flag;
						if (flag)
						{
							num5 = 16;
							continue;
						}
						goto IL_023A;
					}
					case 43:
						num4 = 8 - num3;
						num5 = 26;
						continue;
					}
					break;
					IL_011C:
					num5 = 17;
					continue;
					IL_019E:
					num5 = 12;
					continue;
					IL_01F4:
					num5 = 42;
					continue;
					IL_0210:
					num4 += 32;
					num2 -= 32;
					num += 4;
					num5 = 20;
					continue;
					IL_023A:
					num5 = 32;
					continue;
					IL_02FD:
					num5 = 4;
					continue;
					IL_0352:
					num5 = 0;
					continue;
					IL_03D3:
					num5 = 19;
					continue;
					IL_0420:
					num5 = 14;
				}
			}
			return num4;
			IL_0235:
			return num4 + (int)sprΩ.ᜣ[(int)A_0[num]];
			IL_03C2:
			return num4;
			IL_0418:
			return num4 + (int)sprΩ.ᜣ[(int)A_0[num]];
		}
		}
	}

	// Token: 0x0600298F RID: 10639 RVA: 0x00204D48 File Offset: 0x00203D48
	private new static int ᜀ(byte[] A_0, int A_1, int A_2, int A_3)
	{
		switch (0)
		{
		default:
		{
			int num;
			int num3;
			for (;;)
			{
				num = A_1 + (A_2 >> 3);
				int num2 = A_2 & 7;
				num3 = 0;
				int num4 = A_3 - A_2;
				int num5 = 17;
				for (;;)
				{
					switch (num5)
					{
					case 0:
						if (A_0[num] != 255)
						{
							num5 = 25;
							continue;
						}
						num3 += 8;
						num4 -= 8;
						num++;
						num5 = 36;
						continue;
					case 1:
						goto IL_03E0;
					case 2:
						goto IL_03CF;
					case 3:
						if (num4 < 8)
						{
							num5 = 15;
							continue;
						}
						if (true)
						{
						}
						num5 = 0;
						continue;
					case 4:
					{
						bool flag;
						if (flag)
						{
							num5 = 29;
							continue;
						}
						goto IL_023F;
					}
					case 5:
						if (num4 > 0)
						{
							num5 = 8;
							continue;
						}
						return num3;
					case 6:
						if (num3 > num4)
						{
							num5 = 35;
							continue;
						}
						goto IL_011C;
					case 7:
					{
						int num6;
						if (A_0[num + num6] != 255)
						{
							num5 = 23;
							continue;
						}
						num6++;
						num5 = 1;
						continue;
					}
					case 8:
						num2 = (int)sprΩ.ᜤ[(int)A_0[num]];
						num5 = 27;
						continue;
					case 9:
						goto IL_019E;
					case 10:
						if (num3 > 8 - num2)
						{
							num5 = 38;
							continue;
						}
						goto IL_043A;
					case 11:
						num5 = 33;
						continue;
					case 12:
					{
						if (num4 < 32)
						{
							num5 = 11;
							continue;
						}
						bool flag = true;
						int num6 = 0;
						num5 = 24;
						continue;
					}
					case 13:
						goto IL_0305;
					case 14:
						goto IL_01F4;
					case 15:
						num5 = 5;
						continue;
					case 16:
						if (A_0[num] != 255)
						{
							num5 = 42;
							continue;
						}
						num3 += 8;
						num4 -= 8;
						num++;
						num5 = 32;
						continue;
					case 17:
						if (num4 > 0)
						{
							num5 = 34;
							continue;
						}
						goto IL_019E;
					case 18:
					{
						int num6;
						if (num6 >= 4)
						{
							num5 = 14;
							continue;
						}
						num5 = 7;
						continue;
					}
					case 19:
						num5 = 37;
						continue;
					case 20:
						goto IL_01F4;
					case 21:
						goto IL_035F;
					case 22:
						num3 = (int)sprΩ.ᜤ[((int)A_0[num] << num2) & 255];
						num5 = 10;
						continue;
					case 23:
					{
						bool flag = false;
						num5 = 20;
						continue;
					}
					case 24:
						goto IL_03E0;
					case 25:
						goto IL_0432;
					case 26:
						goto IL_011C;
					case 27:
						num3 += ((num2 > num4) ? num4 : num2);
						num5 = 2;
						continue;
					case 28:
						return num3;
					case 29:
						goto IL_0210;
					case 30:
						if (num4 >= 64)
						{
							num5 = 41;
							continue;
						}
						goto IL_023F;
					case 31:
						if (num2 != 0)
						{
							num5 = 22;
							continue;
						}
						goto IL_019E;
					case 32:
						goto IL_035F;
					case 33:
						goto IL_023F;
					case 34:
						num5 = 31;
						continue;
					case 35:
						num3 = num4;
						num5 = 26;
						continue;
					case 36:
						goto IL_023F;
					case 37:
						goto IL_0305;
					case 38:
						num3 = 8 - num2;
						num5 = 40;
						continue;
					case 39:
						if (sprΩ.ᜈ(num))
						{
							num5 = 19;
							continue;
						}
						num5 = 16;
						continue;
					case 40:
						goto IL_043A;
					case 41:
						num5 = 21;
						continue;
					case 42:
						goto IL_023A;
					case 43:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0210;
						default:
							if (false)
							{
							}
							if (num2 + num3 < 8)
							{
								num5 = 28;
								continue;
							}
							num4 -= num3;
							num++;
							num5 = 9;
							continue;
						}
						break;
					}
					break;
					IL_011C:
					num5 = 43;
					continue;
					IL_019E:
					num5 = 30;
					continue;
					IL_01F4:
					num5 = 4;
					continue;
					IL_0210:
					num3 += 32;
					num4 -= 32;
					num += 4;
					num5 = 13;
					continue;
					IL_023F:
					num5 = 3;
					continue;
					IL_0305:
					num5 = 12;
					continue;
					IL_035F:
					num5 = 39;
					continue;
					IL_03E0:
					num5 = 18;
					continue;
					IL_043A:
					num5 = 6;
				}
			}
			return num3;
			IL_023A:
			return num3 + (int)sprΩ.ᜤ[(int)A_0[num]];
			IL_03CF:
			return num3;
			IL_0432:
			return num3 + (int)sprΩ.ᜤ[(int)A_0[num]];
		}
		}
	}

	// Token: 0x06002990 RID: 10640 RVA: 0x002051EC File Offset: 0x002041EC
	private new static int ᜁ(byte[] A_0, int A_1, int A_2, int A_3, int A_4)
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
			if (A_4 == 0)
			{
				return A_2 + sprΩ.ᜁ(A_0, A_1, A_2, A_3);
			}
			break;
		}
		return A_2 + sprΩ.ᜀ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x06002991 RID: 10641 RVA: 0x00205244 File Offset: 0x00204244
	private new static int ᜀ(byte[] A_0, int A_1, int A_2, int A_3, int A_4)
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
			if (A_2 >= A_3)
			{
				return A_3;
			}
			break;
		}
		if (true)
		{
		}
		return sprΩ.ᜁ(A_0, A_1, A_2, A_3, A_4);
	}

	// Token: 0x06002992 RID: 10642 RVA: 0x00205294 File Offset: 0x00204294
	private bool \u1714()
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
		return this.ᜀ.ᜬ >= this.ᜀ.ᜭ;
	}

	// Token: 0x06002993 RID: 10643 RVA: 0x002052EC File Offset: 0x002042EC
	private int ᜆ(int A_0)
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
		return this.\u173A & ((1 << A_0) - 1);
	}

	// Token: 0x06002994 RID: 10644 RVA: 0x00205338 File Offset: 0x00204338
	private void ᜅ(int A_0)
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
		this.\u173B -= A_0;
		this.\u173A >>= A_0;
	}

	// Token: 0x06002995 RID: 10645 RVA: 0x00205394 File Offset: 0x00204394
	private new bool ᜂ(int A_0)
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.\u1714())
				{
					num = 6;
					continue;
				}
				this.\u173A |= (int)this.\u1739[(int)this.ᜀ.ᜪ[this.ᜀ.ᜬ]] << this.\u173B;
				this.ᜀ.ᜬ++;
				this.\u173B += 8;
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0066;
				default:
					if (false)
					{
					}
					num = 5;
					continue;
				}
				break;
			case 1:
				if (this.\u173B == 0)
				{
					num = 2;
					continue;
				}
				this.\u173B = A_0;
				num = 3;
				continue;
			case 2:
				return false;
			case 3:
				goto IL_005F;
			case 5:
				goto IL_0108;
			case 6:
				num = 1;
				continue;
			case 7:
				goto IL_0066;
			}
			if (this.\u173B < A_0)
			{
				num = 7;
				continue;
			}
			break;
			IL_0066:
			num = 0;
		}
		IL_005F:
		IL_0108:
		return true;
	}

	// Token: 0x06002996 RID: 10646 RVA: 0x002054D4 File Offset: 0x002044D4
	private new bool ᜁ(int A_0)
	{
		int num = 8;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.\u1714())
				{
					num = 5;
					continue;
				}
				this.\u173A |= (int)this.\u1739[(int)this.ᜀ.ᜪ[this.ᜀ.ᜬ]] << this.\u173B;
				this.ᜀ.ᜬ++;
				this.\u173B += 8;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0085;
				default:
					if (false)
					{
					}
					num = 9;
					continue;
				}
				break;
			case 1:
				num = 4;
				continue;
			case 2:
				num = 0;
				continue;
			case 3:
				return false;
			case 4:
				if (this.\u173B == 0)
				{
					num = 3;
					continue;
				}
				this.\u173B = A_0;
				num = 12;
				continue;
			case 5:
				if (true)
				{
				}
				this.\u173B = A_0;
				num = 7;
				continue;
			case 6:
				if (this.\u173B < A_0)
				{
					num = 2;
					continue;
				}
				return true;
			case 7:
				return true;
			case 9:
				return true;
			case 10:
				if (this.\u1714())
				{
					num = 1;
					continue;
				}
				goto IL_0085;
			case 11:
				num = 10;
				continue;
			case 12:
				return true;
			}
			if (this.\u173B < A_0)
			{
				num = 11;
				continue;
			}
			return true;
			IL_0085:
			this.\u173A |= (int)this.\u1739[(int)this.ᜀ.ᜪ[this.ᜀ.ᜬ]] << this.\u173B;
			this.ᜀ.ᜬ++;
			this.\u173B += 8;
			num = 6;
		}
		return false;
	}

	// Token: 0x06002997 RID: 10647 RVA: 0x002056E8 File Offset: 0x002046E8
	private new bool ᜀ(out sprΩ.ᜀ A_0, int A_1)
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
			if (this.ᜂ(A_1))
			{
				A_0 = sprΩ.ᜀ.ᜀ(sprΩ.\u171A, this.ᜆ(A_1));
				this.ᜅ((int)A_0.ᜁ);
				return true;
			}
			break;
		}
		A_0 = default(sprΩ.ᜀ);
		return false;
	}

	// Token: 0x06002998 RID: 10648 RVA: 0x0020575C File Offset: 0x0020475C
	private new bool ᜀ(out sprΩ.ᜀ A_0, int A_1, bool A_2)
	{
		for (;;)
		{
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
					A_0 = sprΩ.ᜀ.ᜀ(sprΩ.\u171C, this.ᜆ(A_1));
					num = 3;
					continue;
				case 1:
					if (A_2)
					{
						if (true)
						{
						}
						num = 0;
						continue;
					}
					A_0 = sprΩ.ᜀ.ᜀ(sprΩ.\u171B, this.ᜆ(A_1));
					num = 4;
					continue;
				case 2:
					goto IL_0039;
				case 3:
					goto IL_005A;
				case 4:
					goto IL_00AE;
				}
				if (!this.ᜁ(A_1))
				{
					num = 2;
				}
				else
				{
					num = 1;
				}
			}
			IL_00B0:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			default:
				goto IL_00C6;
			}
			IL_005A:
			IL_00AE:
			goto IL_00B0;
		}
		IL_0039:
		A_0 = default(sprΩ.ᜀ);
		return false;
		IL_00C6:
		if (false)
		{
		}
		this.ᜅ((int)A_0.ᜁ);
		return true;
	}

	// Token: 0x06002999 RID: 10649 RVA: 0x00205844 File Offset: 0x00204844
	private bool \u1713()
	{
		int num = 5;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_015E;
			case 1:
				if (true)
				{
				}
				this.ᜅ(8);
				num = 0;
				continue;
			case 2:
				return false;
			case 3:
				goto IL_00F7;
			case 4:
				if (!this.ᜂ(8))
				{
					num = 11;
					continue;
				}
				num = 7;
				continue;
			case 6:
				if (this.ᜆ(11) != 0)
				{
					num = 12;
					continue;
				}
				goto IL_015E;
			case 7:
				if (this.ᜆ(8) == 0)
				{
					num = 1;
					continue;
				}
				goto IL_00F7;
			case 8:
				if (!this.ᜁ(11))
				{
					goto IL_00C6;
				}
				num = 6;
				continue;
			case 9:
				goto IL_00B1;
			case 10:
				if (this.ᜆ(1) != 0)
				{
					num = 14;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00C6;
				default:
					if (false)
					{
					}
					this.ᜅ(1);
					num = 3;
					continue;
				}
				break;
			case 11:
				return false;
			case 12:
				this.ᜅ(1);
				num = 9;
				continue;
			case 13:
				goto IL_00B1;
			case 14:
				goto IL_0119;
			}
			if (this.\u173C == 0)
			{
				num = 13;
				continue;
			}
			goto IL_015E;
			IL_00B1:
			num = 8;
			continue;
			IL_00C6:
			num = 2;
			continue;
			IL_00F7:
			num = 10;
			continue;
			IL_015E:
			num = 4;
		}
		return false;
		IL_0119:
		this.ᜅ(1);
		this.\u173C = 0;
		return true;
	}

	// Token: 0x0600299A RID: 10650 RVA: 0x002059E8 File Offset: 0x002049E8
	private bool \u1712()
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			int num2 = 14;
			int num5;
			for (;;)
			{
				int num3;
				int num4;
				bool flag;
				long num6;
				bool flag2;
				switch (num2)
				{
				case 0:
					this.\u173E = num3;
					num2 = 30;
					continue;
				case 1:
					num2 = 24;
					continue;
				case 2:
					num2 = 21;
					continue;
				case 3:
					num4 = this.ᜀ.\u171D();
					num5 = this.ᜀ.ᜣ.ᜄ;
					num2 = 23;
					continue;
				case 4:
					goto IL_0113;
				case 5:
					if (num3 != 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_03F1;
				case 6:
					if (flag)
					{
						num2 = 12;
						continue;
					}
					this.ᝇ = null;
					if (true)
					{
					}
					num2 = 31;
					continue;
				case 7:
					goto IL_01D7;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0332;
					default:
						if (false)
						{
						}
						if (this.ᜀ.ᜣ.ᜊ == Compression.CCITTFAX3)
						{
							num2 = 25;
							continue;
						}
						goto IL_021E;
					}
					break;
				case 9:
					if (this.ᜀ.ᜧ())
					{
						num2 = 3;
						continue;
					}
					num4 = this.ᜀ.ᜮ();
					num5 = this.ᜀ.ᜣ.ᜁ;
					num2 = 29;
					continue;
				case 10:
					if ((this.ᜧ & Group3Opt.ENCODING2D) == (Group3Opt)0)
					{
						num2 = 2;
						continue;
					}
					num2 = 22;
					continue;
				case 11:
					goto IL_00CE;
				case 12:
					this.ᝇ = new byte[num4 + 1];
					num2 = 17;
					continue;
				case 13:
					goto IL_021E;
				case 15:
					this.\u1738 = sprΩ.Decoder.useFax3_2DDecoder;
					num2 = 13;
					continue;
				case 16:
					if (flag)
					{
						num2 = 28;
						continue;
					}
					goto IL_01D7;
				case 17:
					goto IL_01D2;
				case 18:
					if (num6 > 2147483647L)
					{
						num2 = 26;
						continue;
					}
					num3 = (int)num6;
					num2 = 7;
					continue;
				case 19:
					goto IL_0467;
				case 20:
					if (this.\u1715())
					{
						num2 = 15;
						continue;
					}
					goto IL_021E;
				case 21:
					flag2 = this.ᜀ.ᜣ.ᜊ == Compression.CCITTFAX4;
					goto IL_0303;
				case 22:
					flag2 = true;
					goto IL_0303;
				case 23:
					goto IL_0118;
				case 24:
					if ((long)num3 * 2L > 2147483647L)
					{
						num2 = 4;
						continue;
					}
					this.\u173D = new int[2 * num3];
					this.\u173F = 0;
					num2 = 27;
					continue;
				case 25:
					num2 = 20;
					continue;
				case 26:
					goto IL_028A;
				case 27:
					if (flag)
					{
						num2 = 0;
						continue;
					}
					this.\u173E = -1;
					num2 = 19;
					continue;
				case 28:
					goto IL_0332;
				case 29:
					goto IL_0118;
				case 30:
					goto IL_0467;
				case 31:
					goto IL_0259;
				}
				if (this.ᜀ.ᜣ.ᜈ != 1)
				{
					num2 = 11;
					continue;
				}
				num4 = 0;
				num5 = 0;
				num2 = 9;
				continue;
				IL_0118:
				this.\u1736 = num4;
				this.\u1737 = num5;
				num2 = 10;
				continue;
				IL_01D7:
				num2 = 5;
				continue;
				IL_021E:
				num2 = 6;
				continue;
				IL_0303:
				flag = flag2;
				this.\u173D = null;
				num3 = sprὋ.ᜁ(num5, 32);
				num2 = 16;
				continue;
				IL_0332:
				num6 = (long)num3 * 2L;
				num2 = 18;
				continue;
				IL_0467:
				num2 = 8;
			}
			IL_00CE:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, this.ᜀ.ᜟ, PdfNamedAction.b("욃\uef85ﲇ黎ꎋﶍ\uf18fﾑ\ue493歹ﶗ몙\uf19b\ueb9d펟횡蒣쒥춧誩鶫躭횯\uddb1욳隵ﾷ좹펻쮽낿\ue2c1\uf7c3\ue9c5ﳇ\ueac9꧋ꃍ돏뷑냓뿕뛗뷙\uf3db뫝藟臡诣若臧蓩诫", num), new object[0]);
			return false;
			IL_0113:
			goto IL_03F1;
			IL_01D2:
			IL_0259:
			return true;
			IL_028A:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, this.ᜀ.ᜟ, PdfNamedAction.b("횃\ue985ﾇꪉﲋ\ue78d\ue88f\uf791\uf893\ue595뢗\uf399\uf29b\uea9d얟얡솣풥袧얩\udaab쮭슯풱\ud8b3\ud9b5쾷骹钻첽꾿뗁듃꿅냇꿉ꃋ뷍\uf0cf꧑\ue4d3ꯕ\uf1d7", num), new object[] { num5 });
			return false;
			IL_03F1:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, this.ᜀ.ᜟ, PdfNamedAction.b("횃\ue985ﾇꪉﲋ\ue78d\ue88f\uf791\uf893\ue595뢗\uf399\uf29b\uea9d얟얡솣풥袧얩\udaab쮭슯풱\ud8b3\ud9b5쾷骹钻첽꾿뗁듃꿅냇꿉ꃋ뷍\uf0cf꧑\ue4d3ꯕ\uf1d7", num), new object[] { num5 });
			return false;
		}
		}
	}

	// Token: 0x0600299B RID: 10651 RVA: 0x00205EAC File Offset: 0x00204EAC
	private void ᜆ(string A_0)
	{
		int num = 18;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, A_0, PdfNamedAction.b("\ueb8fꊑ\ue993겕뢗\ud899ﶛ瞧肟송쮣슥춧誩\udbab솭슯횱钳ힵ첷骹킻ힽ꺿ꟁ\ue4c3뷅劉량\ueccbꇍ뛏\uf2d1꿓\ue4d5ꗗ龎ꟛ\ueddd鷟싡쳣黥죧釩\ud8eb鏭\ud9ef", num), new object[]
		{
			this.ᜀ.ᜟ,
			this.ᝊ,
			this.ᜀ.ᜧ() ? PdfNamedAction.b("\ue48fﮑ\uf893\uf395", num) : PdfNamedAction.b("\ue38f\ue691\ue693ﾕ\ue897", num),
			this.ᜀ.ᜧ() ? this.ᜀ.ᜦ : this.ᜀ.ᜥ,
			this.ᝀ
		});
	}

	// Token: 0x0600299C RID: 10652 RVA: 0x00205FAC File Offset: 0x00204FAC
	private void ᜅ(string A_0)
	{
		int num = 16;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, A_0, PdfNamedAction.b("\uf58dꂏ\uef91꺓뚕춗\uf499ﾛ\uf19d춟튡횣쎥\udba7\ud9a9즫쪭邯횱햳습\ud9b7骹钻킽꾿뛁\ue4c3뗅뷇뫉볋ꇍꋏꛑ뇓닕\uf1d7龎뷛ꫝ샟軡跣裥跧쫩韫\udfed路틱鯳郵\ud8f7臹컻菽\u20ff礁㜃笅⠇∉琋⸍欏☑椓㼕", num), new object[]
		{
			this.ᜀ.ᜟ,
			this.ᝊ,
			this.ᜀ.ᜧ() ? PdfNamedAction.b("揄憐ﺑ\uf193", num) : PdfNamedAction.b("ﶍ\ue48f\ue091ﶓ\ue695", num),
			this.ᜀ.ᜧ() ? this.ᜀ.ᜦ : this.ᜀ.ᜥ,
			this.ᝀ
		});
	}

	// Token: 0x0600299D RID: 10653 RVA: 0x002060AC File Offset: 0x002050AC
	private void ᜄ(string A_0)
	{
		int num = 3;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		sprὋ.ᜀ(this.ᜀ, this.ᜀ.ᜮ, A_0, PdfNamedAction.b("婢뎂\uf884붆ꦈ\uf08a벌\uf28e놐\uf292\ue194랖\uf598\uf29a\uf39c爵膠\ud8a2鞤\udaa6覨쒪쮬辮쪰育좴鞶슸辺삼龾\ue9c0꓂\uaac4돆\ue9c8냊\uf8cc닎\ufdd0\uf3d2냔꿖꧘뻚뻜ꯞ蓠蟢엤鳦\udfe8雪쓬", num), new object[]
		{
			this.ᜀ.ᜟ,
			(this.ᝀ < this.\u1737) ? PdfNamedAction.b("톀\uf182\ue084\uea86\ue888ﾊ\uf88cﶎ\uf490뎒킔\ud896햘", num) : PdfNamedAction.b("춀\uea82\ueb84\ue286ꦈ\ue78a\ue88c\ue18e\uf690\ue792ﶔ랖\uf498\uf29a\uee9c\uf29e삠힢욤쾦", num),
			this.ᝊ,
			this.ᜀ.ᜧ() ? PdfNamedAction.b("\uf580\uea82\ue984\ue286", num) : PdfNamedAction.b("\uf280\uf782\uf784\uee86麗", num),
			this.ᜀ.ᜧ() ? this.ᜀ.ᜦ : this.ᜀ.ᜥ,
			this.ᝀ,
			this.\u1737
		});
	}

	// Token: 0x0600299E RID: 10654 RVA: 0x002061EC File Offset: 0x002051EC
	private void ᜃ(string A_0)
	{
		int num = 14;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		sprὋ.ᜀ(this.ᜀ, this.ᜀ.ᜮ, A_0, PdfNamedAction.b("\uf78b뺍\ued8fꢑ뒓욕\uea97ﾙ\uf19bﾝ풟힡횣쎥袧\uefa9\ue3ab\ue8ad邯펱삳隵풷펹튻\udbbd\ue0bf링\uf5c3믅\ue8c7ꗉ\uaacb\ueecdꯏ\ue0d1꧓\uf6d5ꏗ\ue9d9ꇛﻝ죟髡쓣鷥\udce7韩엫", num), new object[]
		{
			this.ᜀ.ᜟ,
			this.ᝊ,
			this.ᜀ.ᜧ() ? PdfNamedAction.b("\uf88b\ue78dﲏ\uf791", num) : PdfNamedAction.b("ﾋ揄\ue28fﮑ\ue493", num),
			this.ᜀ.ᜧ() ? this.ᜀ.ᜦ : this.ᜀ.ᜥ,
			this.ᝀ
		});
	}

	// Token: 0x0600299F RID: 10655 RVA: 0x002062EC File Offset: 0x002052EC
	private bool ᜆ(byte[] A_0, int A_1, int A_2)
	{
		int num = 1;
		for (;;)
		{
			this.ᝂ = this.\u173F;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_014E;
				case 1:
					goto IL_00F4;
				case 2:
					return true;
				case 3:
					goto IL_00F4;
				case 4:
				{
					bool flag;
					if (flag)
					{
						num2 = 8;
						continue;
					}
					goto IL_004E;
				}
				case 5:
				{
					if (!this.\u1713())
					{
						num2 = 6;
						continue;
					}
					bool flag = this.ᜀ(PdfNamedAction.b("㥾\ue080ﮂ뚄쎆\uec88\ue88a\ue28c\ueb8e\uf490ꊒ톔", num));
					num2 = 4;
					continue;
				}
				case 6:
					if (true)
					{
					}
					this.ᜂ(PdfNamedAction.b("㥾\ue080ﮂ뚄쎆\uec88\ue88a\ue28c\ueb8e\uf490ꊒ톔", num));
					num2 = 0;
					continue;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_019A;
					default:
						if (false)
						{
						}
						if (A_2 <= 0)
						{
							num2 = 2;
							continue;
						}
						this.ᝀ = 0;
						this.ᝁ = 0;
						this.ᝃ = this.ᝂ;
						num2 = 5;
						continue;
					}
					break;
				case 8:
					this.ᜯ(A_0, A_1, this.\u173D, this.ᝂ, this.ᝃ, this.\u1737);
					A_1 += this.\u1736;
					A_2 -= this.\u1736;
					this.ᝊ++;
					goto IL_019A;
				}
				break;
				IL_00F4:
				num2 = 7;
				continue;
				IL_019A:
				num2 = 1;
			}
		}
		IL_004E:
		this.ᜯ(A_0, A_1, this.\u173D, this.ᝂ, this.ᝃ, this.\u1737);
		return false;
		IL_014E:
		goto IL_004E;
	}

	// Token: 0x060029A0 RID: 10656 RVA: 0x002064A4 File Offset: 0x002054A4
	private bool ᜅ(byte[] A_0, int A_1, int A_2)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			int num2 = 19;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0102;
				case 1:
				{
					int num3 = this.ᜆ(1);
					this.ᜅ(1);
					this.ᝄ = this.\u173E;
					int num4 = this.\u173D[this.ᝄ];
					this.ᝄ++;
					bool flag = false;
					num2 = 15;
					continue;
				}
				case 3:
				{
					bool flag;
					if (flag)
					{
						num2 = 4;
						continue;
					}
					goto IL_0258;
				}
				case 4:
					this.ᜯ(A_0, A_1, this.\u173D, this.ᝂ, this.ᝃ, this.\u1737);
					this.ᜀ(0);
					sprΩ.ᜀ(ref this.\u173F, ref this.\u173E);
					A_1 += this.\u1736;
					A_2 -= this.\u1736;
					this.ᝊ++;
					num2 = 2;
					continue;
				case 5:
					if (!this.\u1713())
					{
						num2 = 6;
						continue;
					}
					goto IL_00BF;
				case 6:
				{
					bool flag2 = true;
					num2 = 14;
					continue;
				}
				case 7:
				{
					bool flag2;
					if (!flag2)
					{
						num2 = 1;
						continue;
					}
					this.ᜂ(PdfNamedAction.b("춊\uec8c\uf78eꊐ힒\uf094\uf496\uf698ﾚ\uf89c궞\ue5a0", num));
					num2 = 0;
					continue;
				}
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0115;
					default:
					{
						if (false)
						{
						}
						bool flag2 = true;
						num2 = 10;
						continue;
					}
					}
					break;
				case 9:
					goto IL_0082;
				case 10:
					goto IL_0306;
				case 11:
				{
					bool flag2;
					if (!flag2)
					{
						num2 = 17;
						continue;
					}
					goto IL_0306;
				}
				case 12:
				{
					if (true)
					{
					}
					bool flag = this.ᜀ(PdfNamedAction.b("춊\uec8c\uf78eꊐ힒\uf094\uf496\uf698ﾚ\uf89c궞\ue5a0", num));
					num2 = 18;
					continue;
				}
				case 13:
				{
					if (A_2 <= 0)
					{
						num2 = 20;
						continue;
					}
					this.ᝀ = 0;
					this.ᝁ = 0;
					this.ᝃ = this.\u173F;
					this.ᝂ = this.\u173F;
					bool flag2 = false;
					num2 = 5;
					continue;
				}
				case 14:
					goto IL_0115;
				case 15:
				{
					int num3;
					if (num3 != 0)
					{
						num2 = 12;
						continue;
					}
					int num4;
					bool flag = this.ᜀ(PdfNamedAction.b("춊\uec8c\uf78eꊐ힒\uf094\uf496\uf698ﾚ\uf89c궞\ue5a0", num), num4);
					num2 = 9;
					continue;
				}
				case 16:
					if (!this.ᜂ(1))
					{
						num2 = 8;
						continue;
					}
					goto IL_0306;
				case 17:
					num2 = 16;
					continue;
				case 18:
					goto IL_0082;
				case 20:
					return true;
				}
				goto IL_007D;
				IL_0082:
				num2 = 3;
				continue;
				IL_00BF:
				num2 = 11;
				continue;
				IL_0115:
				goto IL_00BF;
				IL_0184:
				num2 = 13;
				continue;
				IL_007D:
				goto IL_0184;
				IL_0306:
				num2 = 7;
			}
			IL_0102:
			IL_0258:
			this.ᜯ(A_0, A_1, this.\u173D, this.ᝂ, this.ᝃ, this.\u1737);
			return false;
		}
		}
	}

	// Token: 0x060029A1 RID: 10657 RVA: 0x002067DC File Offset: 0x002057DC
	private bool ᜑ()
	{
		for (;;)
		{
			int num = 0;
			int num2 = 7;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					num3 = sprΩ.ᜀ(this.ᝋ, this.ᝌ, num, this.\u1737);
					this.ᜀ(num3, true);
					num += num3;
					num2 = 4;
					continue;
				case 1:
					return true;
				case 2:
					num2 = 5;
					continue;
				case 3:
					if ((this.ᜦ & FaxMode.WORDALIGN) != FaxMode.CLASSIC)
					{
						num2 = 11;
						continue;
					}
					return true;
				case 4:
					if (num >= this.\u1737)
					{
						num2 = 13;
						continue;
					}
					goto IL_00E7;
				case 5:
					if (this.\u173B != 8)
					{
						num2 = 6;
						continue;
					}
					goto IL_0053;
				case 6:
					this.ᜊ();
					num2 = 12;
					continue;
				case 7:
					goto IL_00E7;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D1;
					default:
						if (false)
						{
						}
						if (!sprΩ.ᜇ(this.ᜀ.ᜬ))
						{
							num2 = 9;
							continue;
						}
						return true;
					}
					break;
				case 9:
					goto IL_00D1;
				case 10:
					if (num < this.\u1737)
					{
						num2 = 0;
						continue;
					}
					goto IL_01B5;
				case 11:
					num2 = 8;
					continue;
				case 12:
					goto IL_0053;
				case 13:
					goto IL_01B5;
				case 14:
					if ((this.ᜦ & (FaxMode)12) != FaxMode.CLASSIC)
					{
						num2 = 2;
						continue;
					}
					return true;
				}
				break;
				IL_0053:
				num2 = 3;
				continue;
				IL_00D1:
				this.ᜊ();
				num2 = 1;
				continue;
				IL_00E7:
				num3 = sprΩ.ᜁ(this.ᝋ, this.ᝌ, num, this.\u1737);
				this.ᜀ(num3, false);
				num += num3;
				num2 = 10;
				continue;
				IL_01B5:
				num2 = 14;
			}
		}
		return true;
	}

	// Token: 0x060029A2 RID: 10658 RVA: 0x002069C4 File Offset: 0x002059C4
	private bool ᜐ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 0;
				int num2 = 30;
				for (;;)
				{
					int num4;
					int num5;
					int num6;
					int num7;
					int num8;
					int num9;
					int num10;
					switch (num2)
					{
					case 0:
						num2 = 5;
						continue;
					case 1:
						num2 = 17;
						continue;
					case 2:
					{
						int num3;
						if (-3 <= num3)
						{
							num2 = 0;
							continue;
						}
						goto IL_0258;
					}
					case 3:
						goto IL_03DB;
					case 4:
						num4 = 0;
						goto IL_01AE;
					case 5:
					{
						int num3;
						if (num3 > 3)
						{
							num2 = 10;
							continue;
						}
						this.ᜀ(sprΩ.ᜡ[num3 + 3]);
						num = num5;
						num2 = 20;
						continue;
					}
					case 6:
					{
						int num3 = num6 - num5;
						num2 = 2;
						continue;
					}
					case 7:
						num2 = 28;
						continue;
					case 8:
						num7 = 0;
						goto IL_0319;
					case 9:
						if (num8 >= num5)
						{
							num2 = 6;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return true;
						default:
							if (false)
							{
							}
							this.ᜀ(sprΩ.ᜠ);
							num = num8;
							num2 = 3;
							continue;
						}
						break;
					case 10:
						goto IL_0258;
					case 11:
						num5 = sprΩ.ᜁ(this.ᝋ, this.ᝌ, num, this.\u1737, sprΩ.ᜄ(this.ᝋ, this.ᝌ, num));
						num9 = sprΩ.ᜄ(this.ᝋ, this.ᝌ, num);
						num2 = 27;
						continue;
					case 12:
						goto IL_0358;
					case 13:
						goto IL_00CC;
					case 14:
						goto IL_03A5;
					case 15:
						goto IL_00CC;
					case 16:
						num9 = 1;
						num2 = 22;
						continue;
					case 17:
						if (sprΩ.ᜄ(this.ᝋ, this.ᝌ, num) == 0)
						{
							num2 = 23;
							continue;
						}
						this.ᜀ(num5 - num, true);
						this.ᜀ(num10 - num5, false);
						num2 = 14;
						continue;
					case 18:
						num2 = 24;
						continue;
					case 19:
						if (num + num5 != 0)
						{
							if (true)
							{
							}
							num2 = 1;
							continue;
						}
						goto IL_0232;
					case 20:
						goto IL_03DB;
					case 21:
						if (num < this.\u1737)
						{
							num2 = 11;
							continue;
						}
						return true;
					case 22:
						goto IL_0358;
					case 23:
						goto IL_0232;
					case 24:
						num7 = sprΩ.ᜁ(this.ᝋ, this.ᝌ, 0, this.\u1737, 0);
						goto IL_0319;
					case 25:
						if (sprΩ.ᜄ(this.ᝇ, 0, 0) == 0)
						{
							num2 = 7;
							continue;
						}
						num2 = 4;
						continue;
					case 26:
						goto IL_03A5;
					case 27:
						if (num9 == 0)
						{
							num2 = 16;
							continue;
						}
						num9 = 0;
						num2 = 12;
						continue;
					case 28:
						num4 = sprΩ.ᜁ(this.ᝇ, 0, 0, this.\u1737, 0);
						goto IL_01AE;
					case 29:
						goto IL_03DB;
					case 30:
						if (sprΩ.ᜄ(this.ᝋ, this.ᝌ, 0) == 0)
						{
							num2 = 18;
							continue;
						}
						num2 = 8;
						continue;
					}
					break;
					IL_00CC:
					num8 = sprΩ.ᜀ(this.ᝇ, 0, num6, this.\u1737, sprΩ.ᜄ(this.ᝇ, 0, num6));
					num2 = 9;
					continue;
					IL_01AE:
					num6 = num4;
					num2 = 13;
					continue;
					IL_0232:
					this.ᜀ(num5 - num, false);
					this.ᜀ(num10 - num5, true);
					num2 = 26;
					continue;
					IL_0258:
					num10 = sprΩ.ᜀ(this.ᝋ, this.ᝌ, num5, this.\u1737, sprΩ.ᜄ(this.ᝋ, this.ᝌ, num5));
					this.ᜀ(sprΩ.ᜟ);
					num2 = 19;
					continue;
					IL_0319:
					num5 = num7;
					num2 = 25;
					continue;
					IL_0358:
					num6 = sprΩ.ᜁ(this.ᝇ, 0, num, this.\u1737, num9);
					num6 = sprΩ.ᜁ(this.ᝇ, 0, num6, this.\u1737, sprΩ.ᜄ(this.ᝋ, this.ᝌ, num));
					num2 = 15;
					continue;
					IL_03A5:
					num = num10;
					num2 = 29;
					continue;
					IL_03DB:
					num2 = 21;
				}
			}
			return true;
		}
	}

	// Token: 0x060029A3 RID: 10659 RVA: 0x00206E3C File Offset: 0x00205E3C
	private static int ᜄ(byte[] A_0, int A_1, int A_2)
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
		return (A_0[Math.Min(A_1 + (A_2 >> 3), A_0.Length - 1)] >> 7 - (A_2 & 7)) & 1;
	}

	// Token: 0x060029A4 RID: 10660 RVA: 0x00206E94 File Offset: 0x00205E94
	private bool ᜃ(byte[] A_0, int A_1, int A_2)
	{
		for (;;)
		{
			this.ᝋ = A_0;
			this.ᝌ = A_1;
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_023E;
				case 1:
					goto IL_027A;
				case 2:
					goto IL_012B;
				case 3:
					goto IL_01F5;
				case 4:
					this.ᝅ = sprΩ.Fax3Encoder.useFax1DEncoder;
					this.ᝈ = this.ᝉ - 1;
					num = 2;
					continue;
				case 5:
					if (this.ᝈ == 0)
					{
						num = 4;
						continue;
					}
					Buffer.BlockCopy(this.ᝋ, this.ᝌ, this.ᝇ, 0, this.\u1736);
					num = 11;
					continue;
				case 6:
					if (A_2 <= 0)
					{
						num = 12;
						continue;
					}
					num = 17;
					continue;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01DB;
					default:
						if (false)
						{
						}
						if (!this.ᜑ())
						{
							num = 9;
							continue;
						}
						this.ᝅ = sprΩ.Fax3Encoder.useFax2DEncoder;
						num = 14;
						continue;
					}
					break;
				case 8:
					this.ᜇ();
					num = 0;
					continue;
				case 9:
					return false;
				case 10:
					if (!this.ᜑ())
					{
						goto IL_01DB;
					}
					goto IL_012B;
				case 11:
					goto IL_012B;
				case 12:
					return true;
				case 13:
					return false;
				case 14:
					goto IL_027A;
				case 15:
					if (!this.ᜐ())
					{
						num = 13;
						continue;
					}
					this.ᝈ--;
					num = 1;
					continue;
				case 16:
					if (this.ᝅ == sprΩ.Fax3Encoder.useFax1DEncoder)
					{
						num = 22;
						continue;
					}
					num = 15;
					continue;
				case 17:
					if ((this.ᜦ & FaxMode.NOEOL) == FaxMode.CLASSIC)
					{
						num = 8;
						continue;
					}
					goto IL_023E;
				case 18:
					num = 16;
					continue;
				case 19:
					return false;
				case 20:
					goto IL_01F5;
				case 21:
					if (this.\u1715())
					{
						num = 18;
						continue;
					}
					num = 10;
					continue;
				case 22:
					num = 7;
					continue;
				}
				break;
				IL_012B:
				this.ᝌ += this.\u1736;
				A_2 -= this.\u1736;
				if (true)
				{
				}
				num = 20;
				continue;
				IL_01DB:
				num = 19;
				continue;
				IL_01F5:
				num = 6;
				continue;
				IL_023E:
				num = 21;
				continue;
				IL_027A:
				num = 5;
			}
		}
		return false;
	}

	// Token: 0x060029A5 RID: 10661 RVA: 0x00207144 File Offset: 0x00206144
	private bool ᜏ()
	{
		int num = 0;
		for (;;)
		{
			if (true)
			{
			}
			switch (num)
			{
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return true;
				}
				if (false)
				{
				}
				this.ᜊ();
				num = 2;
				continue;
			case 2:
				return true;
			}
			if (this.\u173B == 8)
			{
				break;
			}
			num = 1;
		}
		return true;
	}

	// Token: 0x060029A6 RID: 10662 RVA: 0x002071C0 File Offset: 0x002061C0
	private void ᜎ()
	{
		for (;;)
		{
			this.ᜀ.ᜁ(sprΩ.ᜰ, sprΩ.ᜰ.Length);
			this.\u1716();
			this.\u1735 = this.ᜀ.ᜠ;
			this.\u1733 = this.ᜀ.ᜰ;
			this.ᜀ.ᜰ = this.\u1734;
			this.ᜧ = (Group3Opt)0;
			this.ᜫ = 0;
			this.ᜬ = null;
			this.ᜮ = null;
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						this.ᜀ.ᜡ |= TiffFlags.NOBITREV;
						num = 2;
						continue;
					}
					break;
				case 1:
					if (true)
					{
					}
					if (this.\u1735 == 0)
					{
						num = 0;
						continue;
					}
					goto IL_00F2;
				case 2:
					goto IL_00F0;
				}
				break;
			}
		}
		IL_00F0:
		IL_00F2:
		this.\u173D = null;
		this.ᜀ.ᜀ(TiffTag.FAXFILLFUNC, new object[]
		{
			new sprὋ.ᜀ(sprΩ.ᜀ)
		});
		this.ᝇ = null;
		this.\u1738 = sprΩ.Decoder.useFax3_1DDecoder;
		this.ᝆ = false;
	}

	// Token: 0x060029A7 RID: 10663 RVA: 0x00207304 File Offset: 0x00206304
	private bool ᜍ()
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
		this.ᜎ();
		this.ᜀ.ᜁ(sprΩ.ᜱ, sprΩ.ᜱ.Length);
		return this.ᜀ.ᜀ(TiffTag.FAXMODE, new object[] { FaxMode.NORTC });
	}

	// Token: 0x060029A8 RID: 10664 RVA: 0x00207380 File Offset: 0x00206380
	private void ᜊ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0078;
			case 2:
				this.ᜀ.ᜥ();
				num = 0;
				continue;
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
				if (this.ᜀ.ᜭ < this.ᜀ.ᜫ)
				{
					goto IL_0082;
				}
				break;
			}
			num = 2;
		}
		IL_0078:
		if (true)
		{
		}
		IL_0082:
		this.ᜀ.ᜪ[this.ᜀ.ᜬ] = (byte)this.\u173A;
		this.ᜀ.ᜬ++;
		this.ᜀ.ᜭ++;
		this.\u173A = 0;
		this.\u173B = 8;
	}

	// Token: 0x060029A9 RID: 10665 RVA: 0x00207464 File Offset: 0x00206464
	private new void ᜀ(int A_0, int A_1)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0066;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0066;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					if (A_1 <= this.\u173B)
					{
						num = 4;
						continue;
					}
					this.\u173A |= A_0 >> A_1 - this.\u173B;
					A_1 -= this.\u173B;
					this.ᜊ();
					num = 3;
					continue;
				}
				break;
			case 4:
				this.\u173A |= (A_0 & sprΩ.ᜢ[A_1]) << this.\u173B - A_1;
				this.\u173B -= A_1;
				num = 0;
				continue;
			case 5:
				return;
			case 6:
				this.ᜊ();
				num = 5;
				continue;
			}
			goto IL_002C;
			IL_0066:
			if (this.\u173B == 0)
			{
				num = 6;
				continue;
			}
			break;
			IL_007E:
			num = 1;
			continue;
			IL_002C:
			goto IL_007E;
		}
	}

	// Token: 0x060029AA RID: 10666 RVA: 0x00207590 File Offset: 0x00206590
	private new void ᜀ(sprΩ.ᜁ A_0)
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
		this.ᜀ((int)A_0.ᜁ, (int)A_0.ᜀ);
	}

	// Token: 0x060029AB RID: 10667 RVA: 0x002075E0 File Offset: 0x002065E0
	private new void ᜀ(int A_0, bool A_1)
	{
		short[] array;
		sprΩ.ᜁ ᜁ;
		for (;;)
		{
			array = null;
			int num = 9;
			for (;;)
			{
				switch (num)
				{
				case 0:
					array = sprΩ.\u171E;
					num = 7;
					continue;
				case 1:
					goto IL_013F;
				case 2:
					goto IL_012D;
				case 3:
					ᜁ = sprΩ.ᜁ.ᜀ(array, 63 + (A_0 >> 6));
					this.ᜀ((int)ᜁ.ᜁ, (int)ᜁ.ᜀ);
					A_0 -= (int)ᜁ.ᜂ;
					num = 10;
					continue;
				case 4:
					goto IL_0051;
				case 5:
					goto IL_0051;
				case 6:
					if (A_0 >= 2624)
					{
						this.ᜀ((int)ᜁ.ᜁ, (int)ᜁ.ᜀ);
						A_0 -= (int)ᜁ.ᜂ;
						num = 4;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_012D;
					default:
						if (false)
						{
						}
						num = 8;
						continue;
					}
					break;
				case 7:
					goto IL_013F;
				case 8:
					num = 2;
					continue;
				case 9:
					if (A_1)
					{
						num = 0;
						continue;
					}
					array = sprΩ.\u171D;
					num = 1;
					continue;
				case 10:
					goto IL_010D;
				}
				break;
				IL_0051:
				num = 6;
				continue;
				IL_012D:
				if (A_0 >= 64)
				{
					num = 3;
					continue;
				}
				goto IL_0158;
				IL_013F:
				ᜁ = sprΩ.ᜁ.ᜀ(array, 103);
				num = 5;
			}
		}
		IL_010D:
		IL_0158:
		if (true)
		{
		}
		ᜁ = sprΩ.ᜁ.ᜀ(array, A_0);
		this.ᜀ((int)ᜁ.ᜁ, (int)ᜁ.ᜀ);
	}

	// Token: 0x060029AC RID: 10668 RVA: 0x0020776C File Offset: 0x0020676C
	private void ᜇ()
	{
		int num = 4;
		int num2;
		int num4;
		for (;;)
		{
			int num3;
			switch (num)
			{
			case 0:
				goto IL_0107;
			case 1:
				goto IL_00AD;
			case 2:
				goto IL_015C;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0107;
				default:
					if (false)
					{
					}
					num2++;
					num = 12;
					continue;
				}
				break;
			case 5:
				num = 8;
				continue;
			case 6:
				num3 = this.\u173B + (8 - num3);
				num = 10;
				continue;
			case 7:
				goto IL_0125;
			case 8:
				if (num3 > this.\u173B)
				{
					num = 6;
					continue;
				}
				num3 = this.\u173B - num3;
				num = 1;
				continue;
			case 9:
				num2 <<= 1;
				num = 13;
				continue;
			case 10:
				goto IL_00AD;
			case 11:
				if (this.\u1715())
				{
					num = 9;
					continue;
				}
				goto IL_0192;
			case 12:
				goto IL_014D;
			case 13:
				if (this.ᝅ == sprΩ.Fax3Encoder.useFax1DEncoder)
				{
					num = 3;
					continue;
				}
				goto IL_014D;
			case 14:
				num3 = 4;
				num = 0;
				continue;
			}
			if ((this.ᜧ & Group3Opt.FILLBITS) != (Group3Opt)0)
			{
				num = 14;
				continue;
			}
			goto IL_0125;
			IL_00AD:
			this.ᜀ(0, num3);
			num = 7;
			continue;
			IL_0107:
			if (num3 != this.\u173B)
			{
				if (true)
				{
				}
				num = 5;
				continue;
			}
			IL_0125:
			num2 = 1;
			num4 = 12;
			num = 11;
			continue;
			IL_014D:
			num4++;
			num = 2;
		}
		IL_015C:
		IL_0192:
		this.ᜀ(num2, num4);
	}

	// Token: 0x060029AD RID: 10669 RVA: 0x00207914 File Offset: 0x00206914
	private new void ᜀ(int A_0)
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
		this.\u173D[this.ᝃ] = this.ᝁ + A_0;
		this.ᝃ++;
		this.ᝀ += A_0;
		this.ᝁ = 0;
	}

	// Token: 0x060029AE RID: 10670 RVA: 0x00207988 File Offset: 0x00206988
	private new void ᜂ(string A_0)
	{
		int num = 17;
		for (;;)
		{
			IL_000A:
			switch (num)
			{
			case 0:
				if (((this.ᝃ - this.ᝂ) & 1) != 0)
				{
					num = 15;
					continue;
				}
				goto IL_00F6;
			case 1:
				if (this.ᝀ > this.\u1737)
				{
					num = 19;
					continue;
				}
				return;
			case 2:
				this.ᜄ(A_0);
				num = 18;
				continue;
			case 3:
				goto IL_0227;
			case 4:
				goto IL_010A;
			case 5:
				while (this.ᝃ > this.ᝂ)
				{
					this.ᝃ--;
					this.ᝀ -= this.\u173D[this.ᝃ];
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num = 3;
						goto IL_000A;
					}
				}
				num = 20;
				continue;
			case 6:
				if (this.ᝀ < 0)
				{
					num = 8;
					continue;
				}
				goto IL_0080;
			case 7:
				num = 6;
				continue;
			case 8:
				if (true)
				{
				}
				this.ᝀ = 0;
				num = 11;
				continue;
			case 9:
				if (this.ᝀ > this.\u1737)
				{
					num = 12;
					continue;
				}
				goto IL_016A;
			case 10:
				goto IL_0145;
			case 11:
				goto IL_0080;
			case 12:
				num = 5;
				continue;
			case 13:
				this.ᜀ(0);
				num = 4;
				continue;
			case 14:
				return;
			case 15:
				this.ᜀ(0);
				num = 10;
				continue;
			case 16:
				if (this.ᝀ != this.\u1737)
				{
					num = 2;
					continue;
				}
				return;
			case 18:
				goto IL_0227;
			case 19:
				this.ᜀ(this.\u1737);
				this.ᜀ(0);
				num = 14;
				continue;
			case 20:
				goto IL_016A;
			case 21:
				if (this.ᝀ < this.\u1737)
				{
					num = 7;
					continue;
				}
				num = 1;
				continue;
			}
			if (this.ᝁ != 0)
			{
				num = 13;
				continue;
			}
			goto IL_010A;
			IL_0080:
			num = 0;
			continue;
			IL_010A:
			num = 16;
			continue;
			IL_016A:
			num = 21;
			continue;
			IL_0227:
			num = 9;
		}
		IL_00F6:
		this.ᜀ(this.\u1737 - this.ᝀ);
		return;
		IL_0145:
		goto IL_00F6;
	}

	// Token: 0x060029AF RID: 10671 RVA: 0x00207C28 File Offset: 0x00206C28
	private new void ᜁ(string A_0)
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
		this.ᜃ(A_0);
		this.ᜂ(A_0);
	}

	// Token: 0x060029B0 RID: 10672 RVA: 0x00207C74 File Offset: 0x00206C74
	private new bool ᜀ(string A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				int num = 17;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0270;
					case 1:
						if (flag2)
						{
							num = 4;
							continue;
						}
						goto IL_02A8;
					case 2:
						this.ᝃ -= 2;
						num = 0;
						continue;
					case 3:
					{
						byte b;
						switch (b)
						{
						case 7:
						{
							sprΩ.ᜀ ᜀ;
							this.ᜀ(ᜀ.ᜂ);
							flag2 = true;
							num = 32;
							continue;
						}
						case 8:
						case 10:
							goto IL_02F6;
						case 9:
						case 11:
						{
							sprΩ.ᜀ ᜀ;
							this.ᝀ += ᜀ.ᜂ;
							this.ᝁ += ᜀ.ᜂ;
							num = 10;
							continue;
						}
						case 12:
							this.\u1737 = 1;
							flag = true;
							num = 33;
							continue;
						default:
							num = 36;
							continue;
						}
						break;
					}
					case 4:
						goto IL_0285;
					case 5:
						goto IL_00D5;
					case 6:
						if (!flag)
						{
							num = 20;
							continue;
						}
						goto IL_04F5;
					case 7:
						if (this.\u173D[this.ᝃ - 1] == 0)
						{
							num = 27;
							continue;
						}
						goto IL_0270;
					case 8:
						if (!flag)
						{
							num = 38;
							continue;
						}
						goto IL_04F5;
					case 9:
						goto IL_035F;
					case 10:
						goto IL_030D;
					case 11:
						goto IL_0353;
					case 12:
						goto IL_0353;
					case 13:
						goto IL_02A8;
					case 14:
					{
						sprΩ.ᜀ ᜀ;
						if (!this.ᜀ(out ᜀ, 13, true))
						{
							num = 16;
							continue;
						}
						byte b2 = ᜀ.ᜀ;
						num = 30;
						continue;
					}
					case 15:
						num = 35;
						continue;
					case 16:
						goto IL_03C6;
					case 17:
						goto IL_02A8;
					case 18:
						goto IL_0330;
					case 19:
						if (this.\u173D[this.ᝃ - 2] == 0)
						{
							num = 2;
							continue;
						}
						goto IL_0270;
					case 20:
						num = 28;
						continue;
					case 21:
						num = 1;
						continue;
					case 22:
					{
						sprΩ.ᜀ ᜀ;
						if (!this.ᜀ(out ᜀ, 12, false))
						{
							num = 29;
							continue;
						}
						byte b = ᜀ.ᜀ;
						num = 3;
						continue;
					}
					case 23:
						num = 7;
						continue;
					case 24:
						goto IL_0353;
					case 25:
						num = 5;
						continue;
					case 26:
						goto IL_0353;
					case 27:
						num = 19;
						continue;
					case 28:
						if (this.ᝀ < this.\u1737)
						{
							num = 23;
							continue;
						}
						goto IL_04F5;
					case 29:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_035F;
						default:
							goto IL_04A2;
						}
						break;
					case 30:
					{
						byte b2;
						switch (b2)
						{
						case 8:
						{
							sprΩ.ᜀ ᜀ;
							this.ᜀ(ᜀ.ᜂ);
							flag3 = true;
							num = 12;
							continue;
						}
						case 9:
							goto IL_00D5;
						case 10:
						case 11:
						{
							sprΩ.ᜀ ᜀ;
							this.ᝀ += ᜀ.ᜂ;
							this.ᝁ += ᜀ.ᜂ;
							num = 11;
							continue;
						}
						case 12:
							this.\u173C = 1;
							flag = true;
							num = 24;
							continue;
						default:
							num = 25;
							continue;
						}
						break;
					}
					case 31:
						if (this.ᝀ < this.\u1737)
						{
							num = 34;
							continue;
						}
						goto IL_04F5;
					case 32:
						goto IL_030D;
					case 33:
						goto IL_030D;
					case 34:
						goto IL_039E;
					case 35:
						if (flag3)
						{
							num = 18;
							continue;
						}
						goto IL_039E;
					case 36:
						num = 40;
						continue;
					case 37:
						if (!flag)
						{
							num = 21;
							continue;
						}
						goto IL_0285;
					case 38:
						num = 31;
						continue;
					case 39:
						goto IL_030D;
					case 40:
						goto IL_02F6;
					}
					break;
					IL_00D5:
					this.ᜆ(A_0);
					flag = true;
					num = 26;
					continue;
					IL_0270:
					flag2 = false;
					flag3 = false;
					num = 13;
					continue;
					IL_0285:
					num = 8;
					continue;
					IL_02A8:
					num = 22;
					continue;
					IL_02F6:
					this.ᜆ(A_0);
					flag = true;
					num = 39;
					continue;
					IL_030D:
					num = 37;
					continue;
					IL_0330:
					num = 6;
					continue;
					IL_035F:
					if (!flag)
					{
						num = 15;
						continue;
					}
					goto IL_0330;
					IL_0353:
					num = 9;
					continue;
					IL_039E:
					num = 14;
				}
			}
			IL_03C6:
			if (true)
			{
			}
			this.ᜃ(A_0);
			this.ᜂ(A_0);
			return false;
			IL_04A2:
			if (false)
			{
			}
			this.ᜃ(A_0);
			this.ᜂ(A_0);
			return false;
			IL_04F5:
			this.ᜂ(A_0);
			return true;
		}
	}

	// Token: 0x060029B1 RID: 10673 RVA: 0x00208180 File Offset: 0x00207180
	private new bool ᜀ(string A_0, int A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				bool flag = false;
				int num = 81;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_087F;
					case 1:
						num = 60;
						continue;
					case 2:
						if (!this.ᜂ(1))
						{
							num = 4;
							continue;
						}
						num = 28;
						continue;
					case 3:
						num = 24;
						continue;
					case 4:
						goto IL_048E;
					case 5:
					{
						bool flag2;
						if (!flag2)
						{
							num = 51;
							continue;
						}
						goto IL_05C4;
					}
					case 6:
						num = 36;
						continue;
					case 7:
						goto IL_0646;
					case 8:
						goto IL_0513;
					case 9:
						goto IL_087F;
					case 10:
						if (flag)
						{
							num = 22;
							continue;
						}
						goto IL_0ACF;
					case 11:
						this.ᜆ(A_0);
						flag = true;
						num = 94;
						continue;
					case 12:
						goto IL_087F;
					case 13:
						num = 2;
						continue;
					case 14:
						goto IL_0C32;
					case 15:
						goto IL_0A43;
					case 16:
						goto IL_04EF;
					case 17:
						if (this.ᝁ != 0)
						{
							num = 84;
							continue;
						}
						goto IL_0C73;
					case 18:
						if (!flag)
						{
							num = 83;
							continue;
						}
						goto IL_0C73;
					case 19:
						goto IL_052D;
					case 20:
					{
						byte b;
						switch (b)
						{
						case 8:
						{
							sprΩ.ᜀ ᜀ;
							this.ᜀ(ᜀ.ᜂ);
							bool flag3 = true;
							num = 68;
							continue;
						}
						case 9:
							goto IL_0A43;
						case 10:
						case 11:
						{
							sprΩ.ᜀ ᜀ;
							this.ᝀ += ᜀ.ᜂ;
							this.ᝁ += ᜀ.ᜂ;
							num = 16;
							continue;
						}
						default:
							num = 65;
							continue;
						}
						break;
					}
					case 21:
						goto IL_0ACA;
					case 22:
						num = 55;
						continue;
					case 23:
					{
						bool flag4;
						if (!flag4)
						{
							num = 3;
							continue;
						}
						goto IL_052D;
					}
					case 24:
						if (flag)
						{
							num = 19;
							continue;
						}
						goto IL_09BE;
					case 25:
					{
						sprΩ.ᜀ ᜀ;
						if (!this.ᜀ(out ᜀ, 13, true))
						{
							num = 21;
							continue;
						}
						bool flag3 = false;
						byte b = ᜀ.ᜀ;
						num = 20;
						continue;
					}
					case 26:
					{
						sprΩ.ᜀ ᜀ;
						if (!this.ᜀ(out ᜀ, 7))
						{
							num = 86;
							continue;
						}
						byte b2 = ᜀ.ᜀ;
						num = 63;
						continue;
					}
					case 27:
						if (!flag)
						{
							num = 69;
							continue;
						}
						goto IL_087F;
					case 28:
						if (this.ᜆ(1) == 0)
						{
							num = 11;
							continue;
						}
						goto IL_0B82;
					case 29:
					{
						sprΩ.ᜀ ᜀ;
						if (!this.ᜀ(out ᜀ, 13, true))
						{
							num = 92;
							continue;
						}
						bool flag4 = false;
						byte b3 = ᜀ.ᜀ;
						num = 50;
						continue;
					}
					case 30:
					{
						bool flag5;
						if (!flag5)
						{
							num = 32;
							continue;
						}
						goto IL_066A;
					}
					case 31:
						goto IL_06D9;
					case 32:
						num = 82;
						continue;
					case 33:
						goto IL_066A;
					case 34:
						if (!this.ᜂ(4))
						{
							num = 31;
							continue;
						}
						num = 72;
						continue;
					case 35:
					{
						byte b4;
						switch (b4)
						{
						case 7:
						{
							sprΩ.ᜀ ᜀ;
							this.ᜀ(ᜀ.ᜂ);
							bool flag2 = true;
							num = 7;
							continue;
						}
						case 8:
						case 10:
							goto IL_0A5D;
						case 9:
						case 11:
						{
							sprΩ.ᜀ ᜀ;
							this.ᝀ += ᜀ.ᜂ;
							this.ᝁ += ᜀ.ᜂ;
							num = 88;
							continue;
						}
						default:
							num = 58;
							continue;
						}
						break;
					}
					case 36:
						if (flag)
						{
							num = 70;
							continue;
						}
						goto IL_0AA2;
					case 37:
						goto IL_05C4;
					case 38:
						goto IL_03E5;
					case 39:
						num = 74;
						continue;
					case 40:
						goto IL_0AA2;
					case 41:
						goto IL_0A8B;
					case 42:
						if (this.ᝁ + this.ᝀ < this.\u1737)
						{
							num = 13;
							continue;
						}
						goto IL_0351;
					case 43:
						goto IL_03E5;
					case 44:
						goto IL_0C32;
					case 45:
						goto IL_03E5;
					case 46:
						this.ᜀ(ref A_1);
						num = 0;
						continue;
					case 47:
						goto IL_0646;
					case 48:
						goto IL_087F;
					case 49:
						if (!flag)
						{
							num = 80;
							continue;
						}
						goto IL_0351;
					case 50:
					{
						byte b3;
						switch (b3)
						{
						case 8:
						{
							sprΩ.ᜀ ᜀ;
							this.ᜀ(ᜀ.ᜂ);
							bool flag4 = true;
							num = 43;
							continue;
						}
						case 9:
							goto IL_07BD;
						case 10:
						case 11:
						{
							sprΩ.ᜀ ᜀ;
							this.ᝀ += ᜀ.ᜂ;
							this.ᝁ += ᜀ.ᜂ;
							num = 38;
							continue;
						}
						default:
							num = 1;
							continue;
						}
						break;
					}
					case 51:
						num = 41;
						continue;
					case 52:
						goto IL_031A;
					case 53:
						if (!flag)
						{
							num = 46;
							continue;
						}
						goto IL_087F;
					case 54:
						goto IL_0C32;
					case 55:
						goto IL_087F;
					case 56:
						goto IL_087F;
					case 57:
						goto IL_09BE;
					case 58:
						num = 67;
						continue;
					case 59:
					{
						sprΩ.ᜀ ᜀ;
						if (!this.ᜀ(out ᜀ, 12, false))
						{
							num = 90;
							continue;
						}
						bool flag2 = false;
						byte b4 = ᜀ.ᜀ;
						num = 35;
						continue;
					}
					case 60:
						goto IL_07BD;
					case 61:
						goto IL_04EF;
					case 62:
						num = 8;
						continue;
					case 63:
					{
						byte b2;
						switch (b2)
						{
						case 1:
							this.ᜀ(ref A_1);
							A_1 += this.\u173D[this.ᝄ];
							this.ᝄ++;
							this.ᝁ += A_1 - this.ᝀ;
							this.ᝀ = A_1;
							A_1 += this.\u173D[this.ᝄ];
							this.ᝄ++;
							num = 48;
							continue;
						case 2:
							num = 76;
							continue;
						case 3:
							this.ᜀ(ref A_1);
							this.ᜀ(A_1 - this.ᝀ);
							A_1 += this.\u173D[this.ᝄ];
							this.ᝄ++;
							num = 12;
							continue;
						case 4:
						{
							this.ᜀ(ref A_1);
							sprΩ.ᜀ ᜀ;
							this.ᜀ(A_1 - this.ᝀ + ᜀ.ᜂ);
							A_1 += this.\u173D[this.ᝄ];
							this.ᝄ++;
							num = 64;
							continue;
						}
						case 5:
						{
							this.ᜀ(ref A_1);
							sprΩ.ᜀ ᜀ;
							this.ᜀ(A_1 - this.ᝀ - ᜀ.ᜂ);
							this.ᝄ--;
							A_1 -= this.\u173D[this.ᝄ];
							num = 79;
							continue;
						}
						case 6:
							this.\u173D[this.ᝃ] = this.\u1737 - this.ᝀ;
							this.ᝃ++;
							this.ᜅ(A_0);
							flag = true;
							num = 9;
							continue;
						case 7:
						case 8:
						case 9:
						case 10:
						case 11:
							goto IL_0264;
						case 12:
							this.\u173D[this.ᝃ] = this.\u1737 - this.ᝀ;
							this.ᝃ++;
							num = 34;
							continue;
						default:
							num = 39;
							continue;
						}
						break;
					}
					case 64:
						goto IL_087F;
					case 65:
						num = 15;
						continue;
					case 66:
						this.ᜀ(0);
						num = 78;
						continue;
					case 67:
						goto IL_0A5D;
					case 68:
						goto IL_04EF;
					case 69:
						goto IL_02F2;
					case 70:
						goto IL_0ACF;
					case 71:
					{
						sprΩ.ᜀ ᜀ;
						if (!this.ᜀ(out ᜀ, 12, false))
						{
							num = 52;
							continue;
						}
						bool flag5 = false;
						byte b5 = ᜀ.ᜀ;
						num = 77;
						continue;
					}
					case 72:
						if (this.ᜆ(4) != 0)
						{
							num = 85;
							continue;
						}
						goto IL_0550;
					case 73:
						goto IL_0550;
					case 74:
						goto IL_0264;
					case 75:
						if (!flag)
						{
							num = 40;
							continue;
						}
						goto IL_087F;
					case 76:
						if (((this.ᝃ - this.ᝂ) & 1) != 0)
						{
							num = 57;
							continue;
						}
						goto IL_04BC;
					case 77:
					{
						byte b5;
						switch (b5)
						{
						case 7:
						{
							sprΩ.ᜀ ᜀ;
							this.ᜀ(ᜀ.ᜂ);
							bool flag5 = true;
							num = 44;
							continue;
						}
						case 8:
						case 10:
							goto IL_0513;
						case 9:
						case 11:
						{
							sprΩ.ᜀ ᜀ;
							this.ᝀ += ᜀ.ᜂ;
							this.ᝁ += ᜀ.ᜂ;
							num = 54;
							continue;
						}
						default:
							num = 62;
							continue;
						}
						break;
					}
					case 78:
						goto IL_0C71;
					case 79:
						goto IL_087F;
					case 80:
						this.ᜅ(1);
						num = 89;
						continue;
					case 81:
						goto IL_087F;
					case 82:
						if (flag)
						{
							num = 33;
							continue;
						}
						goto IL_02F2;
					case 83:
						num = 17;
						continue;
					case 84:
						num = 42;
						continue;
					case 85:
						this.ᜆ(A_0);
						num = 73;
						continue;
					case 86:
						goto IL_03E0;
					case 87:
						if (this.ᝀ >= this.\u1737)
						{
							num = 91;
							continue;
						}
						num = 26;
						continue;
					case 88:
						goto IL_0646;
					case 89:
						goto IL_0351;
					case 90:
						goto IL_04E4;
					case 91:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0A8B;
						default:
							if (false)
							{
							}
							num = 18;
							continue;
						}
						break;
					case 92:
						goto IL_09F0;
					case 93:
						if (!flag)
						{
							num = 66;
							continue;
						}
						goto IL_0C73;
					case 94:
						goto IL_0B82;
					case 95:
					{
						bool flag3;
						if (!flag3)
						{
							num = 6;
							continue;
						}
						goto IL_0ACF;
					}
					case 96:
						goto IL_087F;
					}
					break;
					IL_0264:
					this.ᜆ(A_0);
					flag = true;
					num = 56;
					continue;
					IL_02F2:
					num = 71;
					continue;
					IL_0351:
					num = 93;
					continue;
					IL_03E5:
					num = 23;
					continue;
					IL_04BC:
					num = 59;
					continue;
					IL_0A8B:
					if (flag)
					{
						num = 37;
						continue;
					}
					goto IL_04BC;
					IL_04EF:
					num = 95;
					continue;
					IL_0513:
					this.ᜆ(A_0);
					flag = true;
					num = 14;
					continue;
					IL_052D:
					num = 27;
					continue;
					IL_0550:
					this.ᜅ(4);
					this.\u173C = 1;
					flag = true;
					num = 96;
					continue;
					IL_05C4:
					num = 75;
					continue;
					IL_0646:
					num = 5;
					continue;
					IL_066A:
					num = 10;
					continue;
					IL_07BD:
					this.ᜆ(A_0);
					flag = true;
					num = 45;
					continue;
					IL_087F:
					num = 87;
					continue;
					IL_09BE:
					num = 29;
					continue;
					IL_0A43:
					this.ᜆ(A_0);
					flag = true;
					num = 61;
					continue;
					IL_0A5D:
					this.ᜆ(A_0);
					flag = true;
					if (true)
					{
					}
					num = 47;
					continue;
					IL_0AA2:
					num = 25;
					continue;
					IL_0ACF:
					num = 53;
					continue;
					IL_0B82:
					num = 49;
					continue;
					IL_0C32:
					num = 30;
				}
			}
			IL_031A:
			this.ᜁ(A_0);
			return false;
			IL_03E0:
			this.ᜁ(A_0);
			return false;
			IL_048E:
			this.ᜁ(A_0);
			return false;
			IL_04E4:
			this.ᜁ(A_0);
			return false;
			IL_06D9:
			this.ᜁ(A_0);
			return false;
			IL_09F0:
			this.ᜁ(A_0);
			return false;
			IL_0ACA:
			this.ᜁ(A_0);
			return false;
			IL_0C71:
			IL_0C73:
			this.ᜂ(A_0);
			return true;
		}
	}

	// Token: 0x060029B2 RID: 10674 RVA: 0x00208E08 File Offset: 0x00207E08
	private bool ᜆ()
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
		this.ᜎ();
		this.\u1738 = sprΩ.Decoder.useFax3RLEDecoder;
		return this.ᜀ.ᜀ(TiffTag.FAXMODE, new object[] { (FaxMode)7 });
	}

	// Token: 0x060029B3 RID: 10675 RVA: 0x00208E74 File Offset: 0x00207E74
	private bool ᜅ()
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
		this.ᜎ();
		this.\u1738 = sprΩ.Decoder.useFax3RLEDecoder;
		return this.ᜀ.ᜀ(TiffTag.FAXMODE, new object[] { (FaxMode)11 });
	}

	// Token: 0x060029B4 RID: 10676 RVA: 0x00208EE0 File Offset: 0x00207EE0
	private new bool ᜂ(byte[] A_0, int A_1, int A_2)
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			int u173F;
			for (;;)
			{
				u173F = this.\u173F;
				int num2 = 0;
				for (;;)
				{
					bool flag;
					switch (num2)
					{
					case 0:
						goto IL_01BE;
					case 1:
						this.ᜯ(A_0, A_1, this.\u173D, u173F, this.ᝃ, this.\u1737);
						num2 = 15;
						continue;
					case 2:
						if (this.\u173B == 0)
						{
							num2 = 4;
							continue;
						}
						goto IL_007F;
					case 3:
						this.ᜀ.ᜬ++;
						num2 = 8;
						continue;
					case 4:
						num2 = 13;
						continue;
					case 5:
					{
						if (true)
						{
						}
						int num3 = this.\u173B - (this.\u173B & -16);
						this.ᜅ(num3);
						num2 = 2;
						continue;
					}
					case 6:
						goto IL_007F;
					case 7:
						if ((this.ᜦ & FaxMode.WORDALIGN) == FaxMode.CLASSIC)
						{
							goto IL_007F;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0183;
						default:
							if (false)
							{
							}
							num2 = 5;
							continue;
						}
						break;
					case 8:
						goto IL_007F;
					case 9:
					{
						int num4 = this.\u173B - (this.\u173B & -8);
						this.ᜅ(num4);
						num2 = 6;
						continue;
					}
					case 10:
						if (A_2 <= 0)
						{
							num2 = 14;
							continue;
						}
						this.ᝀ = 0;
						this.ᝁ = 0;
						this.ᝃ = u173F;
						flag = this.ᜀ(PdfNamedAction.b("㥾\ue080ﮂ뚄쎆\uec88\ue88a\ue28c\ueb8e\uf490솒\ud994튖", num));
						num2 = 12;
						continue;
					case 11:
						goto IL_01BE;
					case 12:
						goto IL_0183;
					case 13:
						if (!sprΩ.ᜇ(this.ᜀ.ᜬ))
						{
							num2 = 3;
							continue;
						}
						goto IL_007F;
					case 14:
						return true;
					case 15:
						if ((this.ᜦ & FaxMode.BYTEALIGN) != FaxMode.CLASSIC)
						{
							num2 = 9;
							continue;
						}
						num2 = 7;
						continue;
					}
					break;
					IL_007F:
					A_1 += this.\u1736;
					A_2 -= this.\u1736;
					this.ᝊ++;
					num2 = 11;
					continue;
					IL_0183:
					if (flag)
					{
						num2 = 1;
						continue;
					}
					goto IL_012B;
					IL_01BE:
					num2 = 10;
				}
			}
			IL_012B:
			this.ᜯ(A_0, A_1, this.\u173D, u173F, this.ᝃ, this.\u1737);
			return false;
		}
		}
	}

	// Token: 0x060029B5 RID: 10677 RVA: 0x00209184 File Offset: 0x00208184
	private bool ᜄ()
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
		this.ᜎ();
		this.ᜀ.ᜁ(sprΩ.\u1732, sprΩ.\u1732.Length);
		this.\u1738 = sprΩ.Decoder.useFax4Decoder;
		this.ᝆ = true;
		return this.ᜀ.ᜀ(TiffTag.FAXMODE, new object[] { FaxMode.NORTC });
	}

	// Token: 0x060029B6 RID: 10678 RVA: 0x0020920C File Offset: 0x0020820C
	private new bool ᜁ(byte[] A_0, int A_1, int A_2)
	{
		int num = 0;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00FE;
			case 1:
				num2 = 0;
				continue;
			case 3:
				goto IL_0116;
			case 4:
				this.ᜯ(A_0, A_1, this.\u173D, this.ᝂ, this.ᝃ, this.\u1737);
				this.ᜀ(0);
				sprΩ.ᜀ(ref this.\u173F, ref this.\u173E);
				A_1 += this.\u1736;
				A_2 -= this.\u1736;
				this.ᝊ++;
				num2 = 3;
				continue;
			case 5:
				return true;
			case 6:
			{
				bool flag;
				if (flag)
				{
					num2 = 1;
					continue;
				}
				goto IL_00D2;
			}
			case 7:
				goto IL_00D2;
			case 8:
			{
				if (A_2 <= 0)
				{
					num2 = 5;
					continue;
				}
				this.ᝀ = 0;
				this.ᝁ = 0;
				this.ᝂ = this.\u173F;
				this.ᝃ = this.\u173F;
				this.ᝄ = this.\u173E;
				int num3 = this.\u173D[this.ᝄ];
				this.ᝄ++;
				bool flag = this.ᜀ(PdfNamedAction.b("㡽\ue17f嬨낃슅\ued87\ue989\ue38b\uea8d\uf58f", num), num3);
				if (true)
				{
				}
				num2 = 6;
				continue;
			}
			case 9:
			{
				bool flag;
				if (flag)
				{
					num2 = 4;
					continue;
				}
				goto IL_01CF;
			}
			case 10:
			{
				bool flag = false;
				num2 = 7;
				continue;
			}
			}
			goto IL_0045;
			IL_00D2:
			num2 = 9;
			continue;
			IL_00FE:
			if (this.\u173C != 0)
			{
				num2 = 10;
				continue;
			}
			goto IL_00D2;
			IL_0116:
			num2 = 8;
			continue;
			IL_0045:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00FE;
			default:
				if (false)
				{
				}
				goto IL_0116;
			}
		}
		return true;
		IL_01CF:
		this.ᜁ(13);
		this.ᜅ(13);
		this.ᜯ(A_0, A_1, this.\u173D, this.ᝂ, this.ᝃ, this.\u1737);
		return false;
	}

	// Token: 0x060029B7 RID: 10679 RVA: 0x00209434 File Offset: 0x00208434
	private new bool ᜀ(byte[] A_0, int A_1, int A_2)
	{
		for (;;)
		{
			this.ᝋ = A_0;
			this.ᝌ = A_1;
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (!this.ᜐ())
					{
						num = 4;
						continue;
					}
					Buffer.BlockCopy(this.ᝋ, this.ᝌ, this.ᝇ, 0, this.\u1736);
					this.ᝌ += this.\u1736;
					A_2 -= this.\u1736;
					num = 3;
					continue;
				case 1:
					return true;
				case 2:
					if (A_2 <= 0)
					{
						num = 1;
						continue;
					}
					goto IL_00B0;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B0;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						goto IL_00D0;
					}
					break;
				case 4:
					return false;
				case 5:
					goto IL_00D0;
				}
				break;
				IL_00B0:
				num = 0;
				continue;
				IL_00D0:
				num = 2;
			}
		}
		return false;
	}

	// Token: 0x060029B8 RID: 10680 RVA: 0x00209530 File Offset: 0x00208530
	private bool ᜃ()
	{
		if (true)
		{
		}
		for (;;)
		{
			this.ᜀ(1, 12);
			this.ᜀ(1, 12);
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜊ();
					num = 1;
					continue;
				case 1:
					goto IL_0063;
				case 2:
					IL_0036:
					if (this.\u173B != 8)
					{
						num = 0;
						continue;
					}
					goto IL_0063;
				}
				break;
				IL_0063:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0036;
				default:
					goto IL_0079;
				}
			}
		}
		IL_0079:
		if (false)
		{
		}
		return true;
	}

	// Token: 0x060029B9 RID: 10681 RVA: 0x002095C0 File Offset: 0x002085C0
	// Note: this type is marked as 'beforefieldinit'.
	static sprΩ()
	{
		int num = 13;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		sprΩ.\u171A = new int[]
		{
			12, 7, 0, 3, 1, 0, 5, 3, 1, 3,
			1, 0, 2, 3, 0, 3, 1, 0, 4, 3,
			1, 3, 1, 0, 1, 4, 0, 3, 1, 0,
			5, 3, 1, 3, 1, 0, 2, 3, 0, 3,
			1, 0, 4, 3, 1, 3, 1, 0, 5, 6,
			2, 3, 1, 0, 5, 3, 1, 3, 1, 0,
			2, 3, 0, 3, 1, 0, 4, 3, 1, 3,
			1, 0, 1, 4, 0, 3, 1, 0, 5, 3,
			1, 3, 1, 0, 2, 3, 0, 3, 1, 0,
			4, 3, 1, 3, 1, 0, 5, 7, 3, 3,
			1, 0, 5, 3, 1, 3, 1, 0, 2, 3,
			0, 3, 1, 0, 4, 3, 1, 3, 1, 0,
			1, 4, 0, 3, 1, 0, 5, 3, 1, 3,
			1, 0, 2, 3, 0, 3, 1, 0, 4, 3,
			1, 3, 1, 0, 4, 6, 2, 3, 1, 0,
			5, 3, 1, 3, 1, 0, 2, 3, 0, 3,
			1, 0, 4, 3, 1, 3, 1, 0, 1, 4,
			0, 3, 1, 0, 5, 3, 1, 3, 1, 0,
			2, 3, 0, 3, 1, 0, 4, 3, 1, 3,
			1, 0, 6, 7, 0, 3, 1, 0, 5, 3,
			1, 3, 1, 0, 2, 3, 0, 3, 1, 0,
			4, 3, 1, 3, 1, 0, 1, 4, 0, 3,
			1, 0, 5, 3, 1, 3, 1, 0, 2, 3,
			0, 3, 1, 0, 4, 3, 1, 3, 1, 0,
			5, 6, 2, 3, 1, 0, 5, 3, 1, 3,
			1, 0, 2, 3, 0, 3, 1, 0, 4, 3,
			1, 3, 1, 0, 1, 4, 0, 3, 1, 0,
			5, 3, 1, 3, 1, 0, 2, 3, 0, 3,
			1, 0, 4, 3, 1, 3, 1, 0, 4, 7,
			3, 3, 1, 0, 5, 3, 1, 3, 1, 0,
			2, 3, 0, 3, 1, 0, 4, 3, 1, 3,
			1, 0, 1, 4, 0, 3, 1, 0, 5, 3,
			1, 3, 1, 0, 2, 3, 0, 3, 1, 0,
			4, 3, 1, 3, 1, 0, 4, 6, 2, 3,
			1, 0, 5, 3, 1, 3, 1, 0, 2, 3,
			0, 3, 1, 0, 4, 3, 1, 3, 1, 0,
			1, 4, 0, 3, 1, 0, 5, 3, 1, 3,
			1, 0, 2, 3, 0, 3, 1, 0, 4, 3,
			1, 3, 1, 0
		};
		sprΩ.\u171B = new int[]
		{
			12, 11, 0, 7, 4, 3, 7, 5, 11, 7,
			4, 5, 7, 6, 12, 7, 5, 9, 9, 6,
			1664, 7, 4, 6, 7, 7, 20, 9, 5, 128,
			7, 7, 24, 7, 6, 14, 7, 7, 28, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 7,
			23, 7, 4, 3, 7, 7, 27, 7, 4, 5,
			7, 8, 39, 7, 6, 16, 9, 8, 576, 7,
			4, 6, 7, 7, 19, 7, 5, 8, 7, 8,
			55, 9, 5, 64, 7, 5, 10, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 8, 45, 7,
			4, 3, 7, 5, 11, 7, 4, 5, 7, 8,
			53, 7, 5, 9, 9, 8, 448, 7, 4, 6,
			7, 8, 35, 9, 5, 128, 7, 8, 51, 7,
			6, 15, 7, 8, 63, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 6, 13, 7, 4, 3,
			9, 9, 1472, 7, 4, 5, 7, 8, 43, 7,
			6, 17, 9, 9, 1216, 7, 4, 6, 7, 6,
			1, 7, 5, 8, 9, 6, 192, 9, 5, 64,
			7, 5, 10, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 8, 29, 7, 4, 3, 7, 5,
			11, 7, 4, 5, 7, 6, 12, 7, 5, 9,
			9, 6, 1664, 7, 4, 6, 7, 8, 33, 9,
			5, 128, 7, 8, 49, 7, 6, 14, 7, 8,
			61, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 8, 47, 7, 4, 3, 7, 8, 59, 7,
			4, 5, 7, 8, 41, 7, 6, 16, 9, 9,
			960, 7, 4, 6, 7, 8, 31, 7, 5, 8,
			7, 8, 57, 9, 5, 64, 7, 5, 10, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 7,
			22, 7, 4, 3, 7, 5, 11, 7, 4, 5,
			7, 7, 26, 7, 5, 9, 9, 9, 704, 7,
			4, 6, 7, 8, 37, 9, 5, 128, 7, 7,
			25, 7, 6, 15, 9, 8, 320, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 6, 13, 7,
			4, 3, 7, 7, 18, 7, 4, 5, 7, 7,
			21, 7, 6, 17, 9, 7, 256, 7, 4, 6,
			7, 6, 1, 7, 5, 8, 9, 6, 192, 9,
			5, 64, 7, 5, 10, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 11, 11, 1792, 7, 4, 3,
			7, 5, 11, 7, 4, 5, 7, 6, 12, 7,
			5, 9, 9, 6, 1664, 7, 4, 6, 7, 7,
			20, 9, 5, 128, 7, 7, 24, 7, 6, 14,
			7, 7, 28, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 7, 23, 7, 4, 3, 7, 7,
			27, 7, 4, 5, 7, 8, 40, 7, 6, 16,
			9, 9, 832, 7, 4, 6, 7, 7, 19, 7,
			5, 8, 7, 8, 56, 9, 5, 64, 7, 5,
			10, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 8, 46, 7, 4, 3, 7, 5, 11, 7,
			4, 5, 7, 8, 54, 7, 5, 9, 9, 8,
			512, 7, 4, 6, 7, 8, 36, 9, 5, 128,
			7, 8, 52, 7, 6, 15, 7, 8, 0, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 6,
			13, 7, 4, 3, 9, 9, 1600, 7, 4, 5,
			7, 8, 44, 7, 6, 17, 9, 9, 1344, 7,
			4, 6, 7, 6, 1, 7, 5, 8, 9, 6,
			192, 9, 5, 64, 7, 5, 10, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 8, 30, 7,
			4, 3, 7, 5, 11, 7, 4, 5, 7, 6,
			12, 7, 5, 9, 9, 6, 1664, 7, 4, 6,
			7, 8, 34, 9, 5, 128, 7, 8, 50, 7,
			6, 14, 7, 8, 62, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 8, 48, 7, 4, 3,
			7, 8, 60, 7, 4, 5, 7, 8, 42, 7,
			6, 16, 9, 9, 1088, 7, 4, 6, 7, 8,
			32, 7, 5, 8, 7, 8, 58, 9, 5, 64,
			7, 5, 10, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 7, 22, 7, 4, 3, 7, 5,
			11, 7, 4, 5, 7, 7, 26, 7, 5, 9,
			9, 8, 640, 7, 4, 6, 7, 8, 38, 9,
			5, 128, 7, 7, 25, 7, 6, 15, 9, 8,
			384, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 6, 13, 7, 4, 3, 7, 7, 18, 7,
			4, 5, 7, 7, 21, 7, 6, 17, 9, 7,
			256, 7, 4, 6, 7, 6, 1, 7, 5, 8,
			9, 6, 192, 9, 5, 64, 7, 5, 10, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 0, 0,
			0, 7, 4, 3, 7, 5, 11, 7, 4, 5,
			7, 6, 12, 7, 5, 9, 9, 6, 1664, 7,
			4, 6, 7, 7, 20, 9, 5, 128, 7, 7,
			24, 7, 6, 14, 7, 7, 28, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 7, 23, 7,
			4, 3, 7, 7, 27, 7, 4, 5, 7, 8,
			39, 7, 6, 16, 9, 8, 576, 7, 4, 6,
			7, 7, 19, 7, 5, 8, 7, 8, 55, 9,
			5, 64, 7, 5, 10, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 8, 45, 7, 4, 3,
			7, 5, 11, 7, 4, 5, 7, 8, 53, 7,
			5, 9, 9, 8, 448, 7, 4, 6, 7, 8,
			35, 9, 5, 128, 7, 8, 51, 7, 6, 15,
			7, 8, 63, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 6, 13, 7, 4, 3, 9, 9,
			1536, 7, 4, 5, 7, 8, 43, 7, 6, 17,
			9, 9, 1280, 7, 4, 6, 7, 6, 1, 7,
			5, 8, 9, 6, 192, 9, 5, 64, 7, 5,
			10, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 8, 29, 7, 4, 3, 7, 5, 11, 7,
			4, 5, 7, 6, 12, 7, 5, 9, 9, 6,
			1664, 7, 4, 6, 7, 8, 33, 9, 5, 128,
			7, 8, 49, 7, 6, 14, 7, 8, 61, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 8,
			47, 7, 4, 3, 7, 8, 59, 7, 4, 5,
			7, 8, 41, 7, 6, 16, 9, 9, 1024, 7,
			4, 6, 7, 8, 31, 7, 5, 8, 7, 8,
			57, 9, 5, 64, 7, 5, 10, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 7, 22, 7,
			4, 3, 7, 5, 11, 7, 4, 5, 7, 7,
			26, 7, 5, 9, 9, 9, 768, 7, 4, 6,
			7, 8, 37, 9, 5, 128, 7, 7, 25, 7,
			6, 15, 9, 8, 320, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 6, 13, 7, 4, 3,
			7, 7, 18, 7, 4, 5, 7, 7, 21, 7,
			6, 17, 9, 7, 256, 7, 4, 6, 7, 6,
			1, 7, 5, 8, 9, 6, 192, 9, 5, 64,
			7, 5, 10, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 11, 11, 1856, 7, 4, 3, 7, 5,
			11, 7, 4, 5, 7, 6, 12, 7, 5, 9,
			9, 6, 1664, 7, 4, 6, 7, 7, 20, 9,
			5, 128, 7, 7, 24, 7, 6, 14, 7, 7,
			28, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 7, 23, 7, 4, 3, 7, 7, 27, 7,
			4, 5, 7, 8, 40, 7, 6, 16, 9, 9,
			896, 7, 4, 6, 7, 7, 19, 7, 5, 8,
			7, 8, 56, 9, 5, 64, 7, 5, 10, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 8,
			46, 7, 4, 3, 7, 5, 11, 7, 4, 5,
			7, 8, 54, 7, 5, 9, 9, 8, 512, 7,
			4, 6, 7, 8, 36, 9, 5, 128, 7, 8,
			52, 7, 6, 15, 7, 8, 0, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 6, 13, 7,
			4, 3, 9, 9, 1728, 7, 4, 5, 7, 8,
			44, 7, 6, 17, 9, 9, 1408, 7, 4, 6,
			7, 6, 1, 7, 5, 8, 9, 6, 192, 9,
			5, 64, 7, 5, 10, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 8, 30, 7, 4, 3,
			7, 5, 11, 7, 4, 5, 7, 6, 12, 7,
			5, 9, 9, 6, 1664, 7, 4, 6, 7, 8,
			34, 9, 5, 128, 7, 8, 50, 7, 6, 14,
			7, 8, 62, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 8, 48, 7, 4, 3, 7, 8,
			60, 7, 4, 5, 7, 8, 42, 7, 6, 16,
			9, 9, 1152, 7, 4, 6, 7, 8, 32, 7,
			5, 8, 7, 8, 58, 9, 5, 64, 7, 5,
			10, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 7, 22, 7, 4, 3, 7, 5, 11, 7,
			4, 5, 7, 7, 26, 7, 5, 9, 9, 8,
			640, 7, 4, 6, 7, 8, 38, 9, 5, 128,
			7, 7, 25, 7, 6, 15, 9, 8, 384, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 6,
			13, 7, 4, 3, 7, 7, 18, 7, 4, 5,
			7, 7, 21, 7, 6, 17, 9, 7, 256, 7,
			4, 6, 7, 6, 1, 7, 5, 8, 9, 6,
			192, 9, 5, 64, 7, 5, 10, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 0, 0, 0, 7,
			4, 3, 7, 5, 11, 7, 4, 5, 7, 6,
			12, 7, 5, 9, 9, 6, 1664, 7, 4, 6,
			7, 7, 20, 9, 5, 128, 7, 7, 24, 7,
			6, 14, 7, 7, 28, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 7, 23, 7, 4, 3,
			7, 7, 27, 7, 4, 5, 7, 8, 39, 7,
			6, 16, 9, 8, 576, 7, 4, 6, 7, 7,
			19, 7, 5, 8, 7, 8, 55, 9, 5, 64,
			7, 5, 10, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 8, 45, 7, 4, 3, 7, 5,
			11, 7, 4, 5, 7, 8, 53, 7, 5, 9,
			9, 8, 448, 7, 4, 6, 7, 8, 35, 9,
			5, 128, 7, 8, 51, 7, 6, 15, 7, 8,
			63, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 6, 13, 7, 4, 3, 9, 9, 1472, 7,
			4, 5, 7, 8, 43, 7, 6, 17, 9, 9,
			1216, 7, 4, 6, 7, 6, 1, 7, 5, 8,
			9, 6, 192, 9, 5, 64, 7, 5, 10, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 8,
			29, 7, 4, 3, 7, 5, 11, 7, 4, 5,
			7, 6, 12, 7, 5, 9, 9, 6, 1664, 7,
			4, 6, 7, 8, 33, 9, 5, 128, 7, 8,
			49, 7, 6, 14, 7, 8, 61, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 8, 47, 7,
			4, 3, 7, 8, 59, 7, 4, 5, 7, 8,
			41, 7, 6, 16, 9, 9, 960, 7, 4, 6,
			7, 8, 31, 7, 5, 8, 7, 8, 57, 9,
			5, 64, 7, 5, 10, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 7, 22, 7, 4, 3,
			7, 5, 11, 7, 4, 5, 7, 7, 26, 7,
			5, 9, 9, 9, 704, 7, 4, 6, 7, 8,
			37, 9, 5, 128, 7, 7, 25, 7, 6, 15,
			9, 8, 320, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 6, 13, 7, 4, 3, 7, 7,
			18, 7, 4, 5, 7, 7, 21, 7, 6, 17,
			9, 7, 256, 7, 4, 6, 7, 6, 1, 7,
			5, 8, 9, 6, 192, 9, 5, 64, 7, 5,
			10, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			11, 12, 2112, 7, 4, 3, 7, 5, 11, 7,
			4, 5, 7, 6, 12, 7, 5, 9, 9, 6,
			1664, 7, 4, 6, 7, 7, 20, 9, 5, 128,
			7, 7, 24, 7, 6, 14, 7, 7, 28, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 7,
			23, 7, 4, 3, 7, 7, 27, 7, 4, 5,
			7, 8, 40, 7, 6, 16, 9, 9, 832, 7,
			4, 6, 7, 7, 19, 7, 5, 8, 7, 8,
			56, 9, 5, 64, 7, 5, 10, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 8, 46, 7,
			4, 3, 7, 5, 11, 7, 4, 5, 7, 8,
			54, 7, 5, 9, 9, 8, 512, 7, 4, 6,
			7, 8, 36, 9, 5, 128, 7, 8, 52, 7,
			6, 15, 7, 8, 0, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 6, 13, 7, 4, 3,
			9, 9, 1600, 7, 4, 5, 7, 8, 44, 7,
			6, 17, 9, 9, 1344, 7, 4, 6, 7, 6,
			1, 7, 5, 8, 9, 6, 192, 9, 5, 64,
			7, 5, 10, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 8, 30, 7, 4, 3, 7, 5,
			11, 7, 4, 5, 7, 6, 12, 7, 5, 9,
			9, 6, 1664, 7, 4, 6, 7, 8, 34, 9,
			5, 128, 7, 8, 50, 7, 6, 14, 7, 8,
			62, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 8, 48, 7, 4, 3, 7, 8, 60, 7,
			4, 5, 7, 8, 42, 7, 6, 16, 9, 9,
			1088, 7, 4, 6, 7, 8, 32, 7, 5, 8,
			7, 8, 58, 9, 5, 64, 7, 5, 10, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 7,
			22, 7, 4, 3, 7, 5, 11, 7, 4, 5,
			7, 7, 26, 7, 5, 9, 9, 8, 640, 7,
			4, 6, 7, 8, 38, 9, 5, 128, 7, 7,
			25, 7, 6, 15, 9, 8, 384, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 6, 13, 7,
			4, 3, 7, 7, 18, 7, 4, 5, 7, 7,
			21, 7, 6, 17, 9, 7, 256, 7, 4, 6,
			7, 6, 1, 7, 5, 8, 9, 6, 192, 9,
			5, 64, 7, 5, 10, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 0, 0, 0, 7, 4, 3,
			7, 5, 11, 7, 4, 5, 7, 6, 12, 7,
			5, 9, 9, 6, 1664, 7, 4, 6, 7, 7,
			20, 9, 5, 128, 7, 7, 24, 7, 6, 14,
			7, 7, 28, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 7, 23, 7, 4, 3, 7, 7,
			27, 7, 4, 5, 7, 8, 39, 7, 6, 16,
			9, 8, 576, 7, 4, 6, 7, 7, 19, 7,
			5, 8, 7, 8, 55, 9, 5, 64, 7, 5,
			10, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 8, 45, 7, 4, 3, 7, 5, 11, 7,
			4, 5, 7, 8, 53, 7, 5, 9, 9, 8,
			448, 7, 4, 6, 7, 8, 35, 9, 5, 128,
			7, 8, 51, 7, 6, 15, 7, 8, 63, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 6,
			13, 7, 4, 3, 9, 9, 1536, 7, 4, 5,
			7, 8, 43, 7, 6, 17, 9, 9, 1280, 7,
			4, 6, 7, 6, 1, 7, 5, 8, 9, 6,
			192, 9, 5, 64, 7, 5, 10, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 8, 29, 7,
			4, 3, 7, 5, 11, 7, 4, 5, 7, 6,
			12, 7, 5, 9, 9, 6, 1664, 7, 4, 6,
			7, 8, 33, 9, 5, 128, 7, 8, 49, 7,
			6, 14, 7, 8, 61, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 8, 47, 7, 4, 3,
			7, 8, 59, 7, 4, 5, 7, 8, 41, 7,
			6, 16, 9, 9, 1024, 7, 4, 6, 7, 8,
			31, 7, 5, 8, 7, 8, 57, 9, 5, 64,
			7, 5, 10, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 7, 22, 7, 4, 3, 7, 5,
			11, 7, 4, 5, 7, 7, 26, 7, 5, 9,
			9, 9, 768, 7, 4, 6, 7, 8, 37, 9,
			5, 128, 7, 7, 25, 7, 6, 15, 9, 8,
			320, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 6, 13, 7, 4, 3, 7, 7, 18, 7,
			4, 5, 7, 7, 21, 7, 6, 17, 9, 7,
			256, 7, 4, 6, 7, 6, 1, 7, 5, 8,
			9, 6, 192, 9, 5, 64, 7, 5, 10, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 11, 12,
			2368, 7, 4, 3, 7, 5, 11, 7, 4, 5,
			7, 6, 12, 7, 5, 9, 9, 6, 1664, 7,
			4, 6, 7, 7, 20, 9, 5, 128, 7, 7,
			24, 7, 6, 14, 7, 7, 28, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 7, 23, 7,
			4, 3, 7, 7, 27, 7, 4, 5, 7, 8,
			40, 7, 6, 16, 9, 9, 896, 7, 4, 6,
			7, 7, 19, 7, 5, 8, 7, 8, 56, 9,
			5, 64, 7, 5, 10, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 8, 46, 7, 4, 3,
			7, 5, 11, 7, 4, 5, 7, 8, 54, 7,
			5, 9, 9, 8, 512, 7, 4, 6, 7, 8,
			36, 9, 5, 128, 7, 8, 52, 7, 6, 15,
			7, 8, 0, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 6, 13, 7, 4, 3, 9, 9,
			1728, 7, 4, 5, 7, 8, 44, 7, 6, 17,
			9, 9, 1408, 7, 4, 6, 7, 6, 1, 7,
			5, 8, 9, 6, 192, 9, 5, 64, 7, 5,
			10, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 8, 30, 7, 4, 3, 7, 5, 11, 7,
			4, 5, 7, 6, 12, 7, 5, 9, 9, 6,
			1664, 7, 4, 6, 7, 8, 34, 9, 5, 128,
			7, 8, 50, 7, 6, 14, 7, 8, 62, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 8,
			48, 7, 4, 3, 7, 8, 60, 7, 4, 5,
			7, 8, 42, 7, 6, 16, 9, 9, 1152, 7,
			4, 6, 7, 8, 32, 7, 5, 8, 7, 8,
			58, 9, 5, 64, 7, 5, 10, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 7, 22, 7,
			4, 3, 7, 5, 11, 7, 4, 5, 7, 7,
			26, 7, 5, 9, 9, 8, 640, 7, 4, 6,
			7, 8, 38, 9, 5, 128, 7, 7, 25, 7,
			6, 15, 9, 8, 384, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 6, 13, 7, 4, 3,
			7, 7, 18, 7, 4, 5, 7, 7, 21, 7,
			6, 17, 9, 7, 256, 7, 4, 6, 7, 6,
			1, 7, 5, 8, 9, 6, 192, 9, 5, 64,
			7, 5, 10, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 0, 0, 0, 7, 4, 3, 7, 5,
			11, 7, 4, 5, 7, 6, 12, 7, 5, 9,
			9, 6, 1664, 7, 4, 6, 7, 7, 20, 9,
			5, 128, 7, 7, 24, 7, 6, 14, 7, 7,
			28, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 7, 23, 7, 4, 3, 7, 7, 27, 7,
			4, 5, 7, 8, 39, 7, 6, 16, 9, 8,
			576, 7, 4, 6, 7, 7, 19, 7, 5, 8,
			7, 8, 55, 9, 5, 64, 7, 5, 10, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 8,
			45, 7, 4, 3, 7, 5, 11, 7, 4, 5,
			7, 8, 53, 7, 5, 9, 9, 8, 448, 7,
			4, 6, 7, 8, 35, 9, 5, 128, 7, 8,
			51, 7, 6, 15, 7, 8, 63, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 6, 13, 7,
			4, 3, 9, 9, 1472, 7, 4, 5, 7, 8,
			43, 7, 6, 17, 9, 9, 1216, 7, 4, 6,
			7, 6, 1, 7, 5, 8, 9, 6, 192, 9,
			5, 64, 7, 5, 10, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 8, 29, 7, 4, 3,
			7, 5, 11, 7, 4, 5, 7, 6, 12, 7,
			5, 9, 9, 6, 1664, 7, 4, 6, 7, 8,
			33, 9, 5, 128, 7, 8, 49, 7, 6, 14,
			7, 8, 61, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 8, 47, 7, 4, 3, 7, 8,
			59, 7, 4, 5, 7, 8, 41, 7, 6, 16,
			9, 9, 960, 7, 4, 6, 7, 8, 31, 7,
			5, 8, 7, 8, 57, 9, 5, 64, 7, 5,
			10, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 7, 22, 7, 4, 3, 7, 5, 11, 7,
			4, 5, 7, 7, 26, 7, 5, 9, 9, 9,
			704, 7, 4, 6, 7, 8, 37, 9, 5, 128,
			7, 7, 25, 7, 6, 15, 9, 8, 320, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 6,
			13, 7, 4, 3, 7, 7, 18, 7, 4, 5,
			7, 7, 21, 7, 6, 17, 9, 7, 256, 7,
			4, 6, 7, 6, 1, 7, 5, 8, 9, 6,
			192, 9, 5, 64, 7, 5, 10, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 11, 12, 1984, 7,
			4, 3, 7, 5, 11, 7, 4, 5, 7, 6,
			12, 7, 5, 9, 9, 6, 1664, 7, 4, 6,
			7, 7, 20, 9, 5, 128, 7, 7, 24, 7,
			6, 14, 7, 7, 28, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 7, 23, 7, 4, 3,
			7, 7, 27, 7, 4, 5, 7, 8, 40, 7,
			6, 16, 9, 9, 832, 7, 4, 6, 7, 7,
			19, 7, 5, 8, 7, 8, 56, 9, 5, 64,
			7, 5, 10, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 8, 46, 7, 4, 3, 7, 5,
			11, 7, 4, 5, 7, 8, 54, 7, 5, 9,
			9, 8, 512, 7, 4, 6, 7, 8, 36, 9,
			5, 128, 7, 8, 52, 7, 6, 15, 7, 8,
			0, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 6, 13, 7, 4, 3, 9, 9, 1600, 7,
			4, 5, 7, 8, 44, 7, 6, 17, 9, 9,
			1344, 7, 4, 6, 7, 6, 1, 7, 5, 8,
			9, 6, 192, 9, 5, 64, 7, 5, 10, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 8,
			30, 7, 4, 3, 7, 5, 11, 7, 4, 5,
			7, 6, 12, 7, 5, 9, 9, 6, 1664, 7,
			4, 6, 7, 8, 34, 9, 5, 128, 7, 8,
			50, 7, 6, 14, 7, 8, 62, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 8, 48, 7,
			4, 3, 7, 8, 60, 7, 4, 5, 7, 8,
			42, 7, 6, 16, 9, 9, 1088, 7, 4, 6,
			7, 8, 32, 7, 5, 8, 7, 8, 58, 9,
			5, 64, 7, 5, 10, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 7, 22, 7, 4, 3,
			7, 5, 11, 7, 4, 5, 7, 7, 26, 7,
			5, 9, 9, 8, 640, 7, 4, 6, 7, 8,
			38, 9, 5, 128, 7, 7, 25, 7, 6, 15,
			9, 8, 384, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 6, 13, 7, 4, 3, 7, 7,
			18, 7, 4, 5, 7, 7, 21, 7, 6, 17,
			9, 7, 256, 7, 4, 6, 7, 6, 1, 7,
			5, 8, 9, 6, 192, 9, 5, 64, 7, 5,
			10, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			0, 0, 0, 7, 4, 3, 7, 5, 11, 7,
			4, 5, 7, 6, 12, 7, 5, 9, 9, 6,
			1664, 7, 4, 6, 7, 7, 20, 9, 5, 128,
			7, 7, 24, 7, 6, 14, 7, 7, 28, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 7,
			23, 7, 4, 3, 7, 7, 27, 7, 4, 5,
			7, 8, 39, 7, 6, 16, 9, 8, 576, 7,
			4, 6, 7, 7, 19, 7, 5, 8, 7, 8,
			55, 9, 5, 64, 7, 5, 10, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 8, 45, 7,
			4, 3, 7, 5, 11, 7, 4, 5, 7, 8,
			53, 7, 5, 9, 9, 8, 448, 7, 4, 6,
			7, 8, 35, 9, 5, 128, 7, 8, 51, 7,
			6, 15, 7, 8, 63, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 6, 13, 7, 4, 3,
			9, 9, 1536, 7, 4, 5, 7, 8, 43, 7,
			6, 17, 9, 9, 1280, 7, 4, 6, 7, 6,
			1, 7, 5, 8, 9, 6, 192, 9, 5, 64,
			7, 5, 10, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 8, 29, 7, 4, 3, 7, 5,
			11, 7, 4, 5, 7, 6, 12, 7, 5, 9,
			9, 6, 1664, 7, 4, 6, 7, 8, 33, 9,
			5, 128, 7, 8, 49, 7, 6, 14, 7, 8,
			61, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 8, 47, 7, 4, 3, 7, 8, 59, 7,
			4, 5, 7, 8, 41, 7, 6, 16, 9, 9,
			1024, 7, 4, 6, 7, 8, 31, 7, 5, 8,
			7, 8, 57, 9, 5, 64, 7, 5, 10, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 7,
			22, 7, 4, 3, 7, 5, 11, 7, 4, 5,
			7, 7, 26, 7, 5, 9, 9, 9, 768, 7,
			4, 6, 7, 8, 37, 9, 5, 128, 7, 7,
			25, 7, 6, 15, 9, 8, 320, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 6, 13, 7,
			4, 3, 7, 7, 18, 7, 4, 5, 7, 7,
			21, 7, 6, 17, 9, 7, 256, 7, 4, 6,
			7, 6, 1, 7, 5, 8, 9, 6, 192, 9,
			5, 64, 7, 5, 10, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 11, 11, 1920, 7, 4, 3,
			7, 5, 11, 7, 4, 5, 7, 6, 12, 7,
			5, 9, 9, 6, 1664, 7, 4, 6, 7, 7,
			20, 9, 5, 128, 7, 7, 24, 7, 6, 14,
			7, 7, 28, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 7, 23, 7, 4, 3, 7, 7,
			27, 7, 4, 5, 7, 8, 40, 7, 6, 16,
			9, 9, 896, 7, 4, 6, 7, 7, 19, 7,
			5, 8, 7, 8, 56, 9, 5, 64, 7, 5,
			10, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 8, 46, 7, 4, 3, 7, 5, 11, 7,
			4, 5, 7, 8, 54, 7, 5, 9, 9, 8,
			512, 7, 4, 6, 7, 8, 36, 9, 5, 128,
			7, 8, 52, 7, 6, 15, 7, 8, 0, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 6,
			13, 7, 4, 3, 9, 9, 1728, 7, 4, 5,
			7, 8, 44, 7, 6, 17, 9, 9, 1408, 7,
			4, 6, 7, 6, 1, 7, 5, 8, 9, 6,
			192, 9, 5, 64, 7, 5, 10, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 8, 30, 7,
			4, 3, 7, 5, 11, 7, 4, 5, 7, 6,
			12, 7, 5, 9, 9, 6, 1664, 7, 4, 6,
			7, 8, 34, 9, 5, 128, 7, 8, 50, 7,
			6, 14, 7, 8, 62, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 8, 48, 7, 4, 3,
			7, 8, 60, 7, 4, 5, 7, 8, 42, 7,
			6, 16, 9, 9, 1152, 7, 4, 6, 7, 8,
			32, 7, 5, 8, 7, 8, 58, 9, 5, 64,
			7, 5, 10, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 7, 22, 7, 4, 3, 7, 5,
			11, 7, 4, 5, 7, 7, 26, 7, 5, 9,
			9, 8, 640, 7, 4, 6, 7, 8, 38, 9,
			5, 128, 7, 7, 25, 7, 6, 15, 9, 8,
			384, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 6, 13, 7, 4, 3, 7, 7, 18, 7,
			4, 5, 7, 7, 21, 7, 6, 17, 9, 7,
			256, 7, 4, 6, 7, 6, 1, 7, 5, 8,
			9, 6, 192, 9, 5, 64, 7, 5, 10, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 0, 0,
			0, 7, 4, 3, 7, 5, 11, 7, 4, 5,
			7, 6, 12, 7, 5, 9, 9, 6, 1664, 7,
			4, 6, 7, 7, 20, 9, 5, 128, 7, 7,
			24, 7, 6, 14, 7, 7, 28, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 7, 23, 7,
			4, 3, 7, 7, 27, 7, 4, 5, 7, 8,
			39, 7, 6, 16, 9, 8, 576, 7, 4, 6,
			7, 7, 19, 7, 5, 8, 7, 8, 55, 9,
			5, 64, 7, 5, 10, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 8, 45, 7, 4, 3,
			7, 5, 11, 7, 4, 5, 7, 8, 53, 7,
			5, 9, 9, 8, 448, 7, 4, 6, 7, 8,
			35, 9, 5, 128, 7, 8, 51, 7, 6, 15,
			7, 8, 63, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 6, 13, 7, 4, 3, 9, 9,
			1472, 7, 4, 5, 7, 8, 43, 7, 6, 17,
			9, 9, 1216, 7, 4, 6, 7, 6, 1, 7,
			5, 8, 9, 6, 192, 9, 5, 64, 7, 5,
			10, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 8, 29, 7, 4, 3, 7, 5, 11, 7,
			4, 5, 7, 6, 12, 7, 5, 9, 9, 6,
			1664, 7, 4, 6, 7, 8, 33, 9, 5, 128,
			7, 8, 49, 7, 6, 14, 7, 8, 61, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 8,
			47, 7, 4, 3, 7, 8, 59, 7, 4, 5,
			7, 8, 41, 7, 6, 16, 9, 9, 960, 7,
			4, 6, 7, 8, 31, 7, 5, 8, 7, 8,
			57, 9, 5, 64, 7, 5, 10, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 7, 22, 7,
			4, 3, 7, 5, 11, 7, 4, 5, 7, 7,
			26, 7, 5, 9, 9, 9, 704, 7, 4, 6,
			7, 8, 37, 9, 5, 128, 7, 7, 25, 7,
			6, 15, 9, 8, 320, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 6, 13, 7, 4, 3,
			7, 7, 18, 7, 4, 5, 7, 7, 21, 7,
			6, 17, 9, 7, 256, 7, 4, 6, 7, 6,
			1, 7, 5, 8, 9, 6, 192, 9, 5, 64,
			7, 5, 10, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 11, 12, 2240, 7, 4, 3, 7, 5,
			11, 7, 4, 5, 7, 6, 12, 7, 5, 9,
			9, 6, 1664, 7, 4, 6, 7, 7, 20, 9,
			5, 128, 7, 7, 24, 7, 6, 14, 7, 7,
			28, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 7, 23, 7, 4, 3, 7, 7, 27, 7,
			4, 5, 7, 8, 40, 7, 6, 16, 9, 9,
			832, 7, 4, 6, 7, 7, 19, 7, 5, 8,
			7, 8, 56, 9, 5, 64, 7, 5, 10, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 8,
			46, 7, 4, 3, 7, 5, 11, 7, 4, 5,
			7, 8, 54, 7, 5, 9, 9, 8, 512, 7,
			4, 6, 7, 8, 36, 9, 5, 128, 7, 8,
			52, 7, 6, 15, 7, 8, 0, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 6, 13, 7,
			4, 3, 9, 9, 1600, 7, 4, 5, 7, 8,
			44, 7, 6, 17, 9, 9, 1344, 7, 4, 6,
			7, 6, 1, 7, 5, 8, 9, 6, 192, 9,
			5, 64, 7, 5, 10, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 8, 30, 7, 4, 3,
			7, 5, 11, 7, 4, 5, 7, 6, 12, 7,
			5, 9, 9, 6, 1664, 7, 4, 6, 7, 8,
			34, 9, 5, 128, 7, 8, 50, 7, 6, 14,
			7, 8, 62, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 8, 48, 7, 4, 3, 7, 8,
			60, 7, 4, 5, 7, 8, 42, 7, 6, 16,
			9, 9, 1088, 7, 4, 6, 7, 8, 32, 7,
			5, 8, 7, 8, 58, 9, 5, 64, 7, 5,
			10, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 7, 22, 7, 4, 3, 7, 5, 11, 7,
			4, 5, 7, 7, 26, 7, 5, 9, 9, 8,
			640, 7, 4, 6, 7, 8, 38, 9, 5, 128,
			7, 7, 25, 7, 6, 15, 9, 8, 384, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 6,
			13, 7, 4, 3, 7, 7, 18, 7, 4, 5,
			7, 7, 21, 7, 6, 17, 9, 7, 256, 7,
			4, 6, 7, 6, 1, 7, 5, 8, 9, 6,
			192, 9, 5, 64, 7, 5, 10, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 0, 0, 0, 7,
			4, 3, 7, 5, 11, 7, 4, 5, 7, 6,
			12, 7, 5, 9, 9, 6, 1664, 7, 4, 6,
			7, 7, 20, 9, 5, 128, 7, 7, 24, 7,
			6, 14, 7, 7, 28, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 7, 23, 7, 4, 3,
			7, 7, 27, 7, 4, 5, 7, 8, 39, 7,
			6, 16, 9, 8, 576, 7, 4, 6, 7, 7,
			19, 7, 5, 8, 7, 8, 55, 9, 5, 64,
			7, 5, 10, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 8, 45, 7, 4, 3, 7, 5,
			11, 7, 4, 5, 7, 8, 53, 7, 5, 9,
			9, 8, 448, 7, 4, 6, 7, 8, 35, 9,
			5, 128, 7, 8, 51, 7, 6, 15, 7, 8,
			63, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 6, 13, 7, 4, 3, 9, 9, 1536, 7,
			4, 5, 7, 8, 43, 7, 6, 17, 9, 9,
			1280, 7, 4, 6, 7, 6, 1, 7, 5, 8,
			9, 6, 192, 9, 5, 64, 7, 5, 10, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 8,
			29, 7, 4, 3, 7, 5, 11, 7, 4, 5,
			7, 6, 12, 7, 5, 9, 9, 6, 1664, 7,
			4, 6, 7, 8, 33, 9, 5, 128, 7, 8,
			49, 7, 6, 14, 7, 8, 61, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 8, 47, 7,
			4, 3, 7, 8, 59, 7, 4, 5, 7, 8,
			41, 7, 6, 16, 9, 9, 1024, 7, 4, 6,
			7, 8, 31, 7, 5, 8, 7, 8, 57, 9,
			5, 64, 7, 5, 10, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 7, 22, 7, 4, 3,
			7, 5, 11, 7, 4, 5, 7, 7, 26, 7,
			5, 9, 9, 9, 768, 7, 4, 6, 7, 8,
			37, 9, 5, 128, 7, 7, 25, 7, 6, 15,
			9, 8, 320, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 6, 13, 7, 4, 3, 7, 7,
			18, 7, 4, 5, 7, 7, 21, 7, 6, 17,
			9, 7, 256, 7, 4, 6, 7, 6, 1, 7,
			5, 8, 9, 6, 192, 9, 5, 64, 7, 5,
			10, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			11, 12, 2496, 7, 4, 3, 7, 5, 11, 7,
			4, 5, 7, 6, 12, 7, 5, 9, 9, 6,
			1664, 7, 4, 6, 7, 7, 20, 9, 5, 128,
			7, 7, 24, 7, 6, 14, 7, 7, 28, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 7,
			23, 7, 4, 3, 7, 7, 27, 7, 4, 5,
			7, 8, 40, 7, 6, 16, 9, 9, 896, 7,
			4, 6, 7, 7, 19, 7, 5, 8, 7, 8,
			56, 9, 5, 64, 7, 5, 10, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 8, 46, 7,
			4, 3, 7, 5, 11, 7, 4, 5, 7, 8,
			54, 7, 5, 9, 9, 8, 512, 7, 4, 6,
			7, 8, 36, 9, 5, 128, 7, 8, 52, 7,
			6, 15, 7, 8, 0, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 6, 13, 7, 4, 3,
			9, 9, 1728, 7, 4, 5, 7, 8, 44, 7,
			6, 17, 9, 9, 1408, 7, 4, 6, 7, 6,
			1, 7, 5, 8, 9, 6, 192, 9, 5, 64,
			7, 5, 10, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 8, 30, 7, 4, 3, 7, 5,
			11, 7, 4, 5, 7, 6, 12, 7, 5, 9,
			9, 6, 1664, 7, 4, 6, 7, 8, 34, 9,
			5, 128, 7, 8, 50, 7, 6, 14, 7, 8,
			62, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 8, 48, 7, 4, 3, 7, 8, 60, 7,
			4, 5, 7, 8, 42, 7, 6, 16, 9, 9,
			1152, 7, 4, 6, 7, 8, 32, 7, 5, 8,
			7, 8, 58, 9, 5, 64, 7, 5, 10, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 7,
			22, 7, 4, 3, 7, 5, 11, 7, 4, 5,
			7, 7, 26, 7, 5, 9, 9, 8, 640, 7,
			4, 6, 7, 8, 38, 9, 5, 128, 7, 7,
			25, 7, 6, 15, 9, 8, 384, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 6, 13, 7,
			4, 3, 7, 7, 18, 7, 4, 5, 7, 7,
			21, 7, 6, 17, 9, 7, 256, 7, 4, 6,
			7, 6, 1, 7, 5, 8, 9, 6, 192, 9,
			5, 64, 7, 5, 10, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 12, 11, 0, 7, 4, 3,
			7, 5, 11, 7, 4, 5, 7, 6, 12, 7,
			5, 9, 9, 6, 1664, 7, 4, 6, 7, 7,
			20, 9, 5, 128, 7, 7, 24, 7, 6, 14,
			7, 7, 28, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 7, 23, 7, 4, 3, 7, 7,
			27, 7, 4, 5, 7, 8, 39, 7, 6, 16,
			9, 8, 576, 7, 4, 6, 7, 7, 19, 7,
			5, 8, 7, 8, 55, 9, 5, 64, 7, 5,
			10, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 8, 45, 7, 4, 3, 7, 5, 11, 7,
			4, 5, 7, 8, 53, 7, 5, 9, 9, 8,
			448, 7, 4, 6, 7, 8, 35, 9, 5, 128,
			7, 8, 51, 7, 6, 15, 7, 8, 63, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 6,
			13, 7, 4, 3, 9, 9, 1472, 7, 4, 5,
			7, 8, 43, 7, 6, 17, 9, 9, 1216, 7,
			4, 6, 7, 6, 1, 7, 5, 8, 9, 6,
			192, 9, 5, 64, 7, 5, 10, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 8, 29, 7,
			4, 3, 7, 5, 11, 7, 4, 5, 7, 6,
			12, 7, 5, 9, 9, 6, 1664, 7, 4, 6,
			7, 8, 33, 9, 5, 128, 7, 8, 49, 7,
			6, 14, 7, 8, 61, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 8, 47, 7, 4, 3,
			7, 8, 59, 7, 4, 5, 7, 8, 41, 7,
			6, 16, 9, 9, 960, 7, 4, 6, 7, 8,
			31, 7, 5, 8, 7, 8, 57, 9, 5, 64,
			7, 5, 10, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 7, 22, 7, 4, 3, 7, 5,
			11, 7, 4, 5, 7, 7, 26, 7, 5, 9,
			9, 9, 704, 7, 4, 6, 7, 8, 37, 9,
			5, 128, 7, 7, 25, 7, 6, 15, 9, 8,
			320, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 6, 13, 7, 4, 3, 7, 7, 18, 7,
			4, 5, 7, 7, 21, 7, 6, 17, 9, 7,
			256, 7, 4, 6, 7, 6, 1, 7, 5, 8,
			9, 6, 192, 9, 5, 64, 7, 5, 10, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 11, 11,
			1792, 7, 4, 3, 7, 5, 11, 7, 4, 5,
			7, 6, 12, 7, 5, 9, 9, 6, 1664, 7,
			4, 6, 7, 7, 20, 9, 5, 128, 7, 7,
			24, 7, 6, 14, 7, 7, 28, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 7, 23, 7,
			4, 3, 7, 7, 27, 7, 4, 5, 7, 8,
			40, 7, 6, 16, 9, 9, 832, 7, 4, 6,
			7, 7, 19, 7, 5, 8, 7, 8, 56, 9,
			5, 64, 7, 5, 10, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 8, 46, 7, 4, 3,
			7, 5, 11, 7, 4, 5, 7, 8, 54, 7,
			5, 9, 9, 8, 512, 7, 4, 6, 7, 8,
			36, 9, 5, 128, 7, 8, 52, 7, 6, 15,
			7, 8, 0, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 6, 13, 7, 4, 3, 9, 9,
			1600, 7, 4, 5, 7, 8, 44, 7, 6, 17,
			9, 9, 1344, 7, 4, 6, 7, 6, 1, 7,
			5, 8, 9, 6, 192, 9, 5, 64, 7, 5,
			10, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 8, 30, 7, 4, 3, 7, 5, 11, 7,
			4, 5, 7, 6, 12, 7, 5, 9, 9, 6,
			1664, 7, 4, 6, 7, 8, 34, 9, 5, 128,
			7, 8, 50, 7, 6, 14, 7, 8, 62, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 8,
			48, 7, 4, 3, 7, 8, 60, 7, 4, 5,
			7, 8, 42, 7, 6, 16, 9, 9, 1088, 7,
			4, 6, 7, 8, 32, 7, 5, 8, 7, 8,
			58, 9, 5, 64, 7, 5, 10, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 7, 22, 7,
			4, 3, 7, 5, 11, 7, 4, 5, 7, 7,
			26, 7, 5, 9, 9, 8, 640, 7, 4, 6,
			7, 8, 38, 9, 5, 128, 7, 7, 25, 7,
			6, 15, 9, 8, 384, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 6, 13, 7, 4, 3,
			7, 7, 18, 7, 4, 5, 7, 7, 21, 7,
			6, 17, 9, 7, 256, 7, 4, 6, 7, 6,
			1, 7, 5, 8, 9, 6, 192, 9, 5, 64,
			7, 5, 10, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 0, 0, 0, 7, 4, 3, 7, 5,
			11, 7, 4, 5, 7, 6, 12, 7, 5, 9,
			9, 6, 1664, 7, 4, 6, 7, 7, 20, 9,
			5, 128, 7, 7, 24, 7, 6, 14, 7, 7,
			28, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 7, 23, 7, 4, 3, 7, 7, 27, 7,
			4, 5, 7, 8, 39, 7, 6, 16, 9, 8,
			576, 7, 4, 6, 7, 7, 19, 7, 5, 8,
			7, 8, 55, 9, 5, 64, 7, 5, 10, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 8,
			45, 7, 4, 3, 7, 5, 11, 7, 4, 5,
			7, 8, 53, 7, 5, 9, 9, 8, 448, 7,
			4, 6, 7, 8, 35, 9, 5, 128, 7, 8,
			51, 7, 6, 15, 7, 8, 63, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 6, 13, 7,
			4, 3, 9, 9, 1536, 7, 4, 5, 7, 8,
			43, 7, 6, 17, 9, 9, 1280, 7, 4, 6,
			7, 6, 1, 7, 5, 8, 9, 6, 192, 9,
			5, 64, 7, 5, 10, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 8, 29, 7, 4, 3,
			7, 5, 11, 7, 4, 5, 7, 6, 12, 7,
			5, 9, 9, 6, 1664, 7, 4, 6, 7, 8,
			33, 9, 5, 128, 7, 8, 49, 7, 6, 14,
			7, 8, 61, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 8, 47, 7, 4, 3, 7, 8,
			59, 7, 4, 5, 7, 8, 41, 7, 6, 16,
			9, 9, 1024, 7, 4, 6, 7, 8, 31, 7,
			5, 8, 7, 8, 57, 9, 5, 64, 7, 5,
			10, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 7, 22, 7, 4, 3, 7, 5, 11, 7,
			4, 5, 7, 7, 26, 7, 5, 9, 9, 9,
			768, 7, 4, 6, 7, 8, 37, 9, 5, 128,
			7, 7, 25, 7, 6, 15, 9, 8, 320, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 6,
			13, 7, 4, 3, 7, 7, 18, 7, 4, 5,
			7, 7, 21, 7, 6, 17, 9, 7, 256, 7,
			4, 6, 7, 6, 1, 7, 5, 8, 9, 6,
			192, 9, 5, 64, 7, 5, 10, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 11, 11, 1856, 7,
			4, 3, 7, 5, 11, 7, 4, 5, 7, 6,
			12, 7, 5, 9, 9, 6, 1664, 7, 4, 6,
			7, 7, 20, 9, 5, 128, 7, 7, 24, 7,
			6, 14, 7, 7, 28, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 7, 23, 7, 4, 3,
			7, 7, 27, 7, 4, 5, 7, 8, 40, 7,
			6, 16, 9, 9, 896, 7, 4, 6, 7, 7,
			19, 7, 5, 8, 7, 8, 56, 9, 5, 64,
			7, 5, 10, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 8, 46, 7, 4, 3, 7, 5,
			11, 7, 4, 5, 7, 8, 54, 7, 5, 9,
			9, 8, 512, 7, 4, 6, 7, 8, 36, 9,
			5, 128, 7, 8, 52, 7, 6, 15, 7, 8,
			0, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 6, 13, 7, 4, 3, 9, 9, 1728, 7,
			4, 5, 7, 8, 44, 7, 6, 17, 9, 9,
			1408, 7, 4, 6, 7, 6, 1, 7, 5, 8,
			9, 6, 192, 9, 5, 64, 7, 5, 10, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 8,
			30, 7, 4, 3, 7, 5, 11, 7, 4, 5,
			7, 6, 12, 7, 5, 9, 9, 6, 1664, 7,
			4, 6, 7, 8, 34, 9, 5, 128, 7, 8,
			50, 7, 6, 14, 7, 8, 62, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 8, 48, 7,
			4, 3, 7, 8, 60, 7, 4, 5, 7, 8,
			42, 7, 6, 16, 9, 9, 1152, 7, 4, 6,
			7, 8, 32, 7, 5, 8, 7, 8, 58, 9,
			5, 64, 7, 5, 10, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 7, 22, 7, 4, 3,
			7, 5, 11, 7, 4, 5, 7, 7, 26, 7,
			5, 9, 9, 8, 640, 7, 4, 6, 7, 8,
			38, 9, 5, 128, 7, 7, 25, 7, 6, 15,
			9, 8, 384, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 6, 13, 7, 4, 3, 7, 7,
			18, 7, 4, 5, 7, 7, 21, 7, 6, 17,
			9, 7, 256, 7, 4, 6, 7, 6, 1, 7,
			5, 8, 9, 6, 192, 9, 5, 64, 7, 5,
			10, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			0, 0, 0, 7, 4, 3, 7, 5, 11, 7,
			4, 5, 7, 6, 12, 7, 5, 9, 9, 6,
			1664, 7, 4, 6, 7, 7, 20, 9, 5, 128,
			7, 7, 24, 7, 6, 14, 7, 7, 28, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 7,
			23, 7, 4, 3, 7, 7, 27, 7, 4, 5,
			7, 8, 39, 7, 6, 16, 9, 8, 576, 7,
			4, 6, 7, 7, 19, 7, 5, 8, 7, 8,
			55, 9, 5, 64, 7, 5, 10, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 8, 45, 7,
			4, 3, 7, 5, 11, 7, 4, 5, 7, 8,
			53, 7, 5, 9, 9, 8, 448, 7, 4, 6,
			7, 8, 35, 9, 5, 128, 7, 8, 51, 7,
			6, 15, 7, 8, 63, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 6, 13, 7, 4, 3,
			9, 9, 1472, 7, 4, 5, 7, 8, 43, 7,
			6, 17, 9, 9, 1216, 7, 4, 6, 7, 6,
			1, 7, 5, 8, 9, 6, 192, 9, 5, 64,
			7, 5, 10, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 8, 29, 7, 4, 3, 7, 5,
			11, 7, 4, 5, 7, 6, 12, 7, 5, 9,
			9, 6, 1664, 7, 4, 6, 7, 8, 33, 9,
			5, 128, 7, 8, 49, 7, 6, 14, 7, 8,
			61, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 8, 47, 7, 4, 3, 7, 8, 59, 7,
			4, 5, 7, 8, 41, 7, 6, 16, 9, 9,
			960, 7, 4, 6, 7, 8, 31, 7, 5, 8,
			7, 8, 57, 9, 5, 64, 7, 5, 10, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 7,
			22, 7, 4, 3, 7, 5, 11, 7, 4, 5,
			7, 7, 26, 7, 5, 9, 9, 9, 704, 7,
			4, 6, 7, 8, 37, 9, 5, 128, 7, 7,
			25, 7, 6, 15, 9, 8, 320, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 6, 13, 7,
			4, 3, 7, 7, 18, 7, 4, 5, 7, 7,
			21, 7, 6, 17, 9, 7, 256, 7, 4, 6,
			7, 6, 1, 7, 5, 8, 9, 6, 192, 9,
			5, 64, 7, 5, 10, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 11, 12, 2176, 7, 4, 3,
			7, 5, 11, 7, 4, 5, 7, 6, 12, 7,
			5, 9, 9, 6, 1664, 7, 4, 6, 7, 7,
			20, 9, 5, 128, 7, 7, 24, 7, 6, 14,
			7, 7, 28, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 7, 23, 7, 4, 3, 7, 7,
			27, 7, 4, 5, 7, 8, 40, 7, 6, 16,
			9, 9, 832, 7, 4, 6, 7, 7, 19, 7,
			5, 8, 7, 8, 56, 9, 5, 64, 7, 5,
			10, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 8, 46, 7, 4, 3, 7, 5, 11, 7,
			4, 5, 7, 8, 54, 7, 5, 9, 9, 8,
			512, 7, 4, 6, 7, 8, 36, 9, 5, 128,
			7, 8, 52, 7, 6, 15, 7, 8, 0, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 6,
			13, 7, 4, 3, 9, 9, 1600, 7, 4, 5,
			7, 8, 44, 7, 6, 17, 9, 9, 1344, 7,
			4, 6, 7, 6, 1, 7, 5, 8, 9, 6,
			192, 9, 5, 64, 7, 5, 10, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 8, 30, 7,
			4, 3, 7, 5, 11, 7, 4, 5, 7, 6,
			12, 7, 5, 9, 9, 6, 1664, 7, 4, 6,
			7, 8, 34, 9, 5, 128, 7, 8, 50, 7,
			6, 14, 7, 8, 62, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 8, 48, 7, 4, 3,
			7, 8, 60, 7, 4, 5, 7, 8, 42, 7,
			6, 16, 9, 9, 1088, 7, 4, 6, 7, 8,
			32, 7, 5, 8, 7, 8, 58, 9, 5, 64,
			7, 5, 10, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 7, 22, 7, 4, 3, 7, 5,
			11, 7, 4, 5, 7, 7, 26, 7, 5, 9,
			9, 8, 640, 7, 4, 6, 7, 8, 38, 9,
			5, 128, 7, 7, 25, 7, 6, 15, 9, 8,
			384, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 6, 13, 7, 4, 3, 7, 7, 18, 7,
			4, 5, 7, 7, 21, 7, 6, 17, 9, 7,
			256, 7, 4, 6, 7, 6, 1, 7, 5, 8,
			9, 6, 192, 9, 5, 64, 7, 5, 10, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 0, 0,
			0, 7, 4, 3, 7, 5, 11, 7, 4, 5,
			7, 6, 12, 7, 5, 9, 9, 6, 1664, 7,
			4, 6, 7, 7, 20, 9, 5, 128, 7, 7,
			24, 7, 6, 14, 7, 7, 28, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 7, 23, 7,
			4, 3, 7, 7, 27, 7, 4, 5, 7, 8,
			39, 7, 6, 16, 9, 8, 576, 7, 4, 6,
			7, 7, 19, 7, 5, 8, 7, 8, 55, 9,
			5, 64, 7, 5, 10, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 8, 45, 7, 4, 3,
			7, 5, 11, 7, 4, 5, 7, 8, 53, 7,
			5, 9, 9, 8, 448, 7, 4, 6, 7, 8,
			35, 9, 5, 128, 7, 8, 51, 7, 6, 15,
			7, 8, 63, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 6, 13, 7, 4, 3, 9, 9,
			1536, 7, 4, 5, 7, 8, 43, 7, 6, 17,
			9, 9, 1280, 7, 4, 6, 7, 6, 1, 7,
			5, 8, 9, 6, 192, 9, 5, 64, 7, 5,
			10, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 8, 29, 7, 4, 3, 7, 5, 11, 7,
			4, 5, 7, 6, 12, 7, 5, 9, 9, 6,
			1664, 7, 4, 6, 7, 8, 33, 9, 5, 128,
			7, 8, 49, 7, 6, 14, 7, 8, 61, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 8,
			47, 7, 4, 3, 7, 8, 59, 7, 4, 5,
			7, 8, 41, 7, 6, 16, 9, 9, 1024, 7,
			4, 6, 7, 8, 31, 7, 5, 8, 7, 8,
			57, 9, 5, 64, 7, 5, 10, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 7, 22, 7,
			4, 3, 7, 5, 11, 7, 4, 5, 7, 7,
			26, 7, 5, 9, 9, 9, 768, 7, 4, 6,
			7, 8, 37, 9, 5, 128, 7, 7, 25, 7,
			6, 15, 9, 8, 320, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 6, 13, 7, 4, 3,
			7, 7, 18, 7, 4, 5, 7, 7, 21, 7,
			6, 17, 9, 7, 256, 7, 4, 6, 7, 6,
			1, 7, 5, 8, 9, 6, 192, 9, 5, 64,
			7, 5, 10, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 11, 12, 2432, 7, 4, 3, 7, 5,
			11, 7, 4, 5, 7, 6, 12, 7, 5, 9,
			9, 6, 1664, 7, 4, 6, 7, 7, 20, 9,
			5, 128, 7, 7, 24, 7, 6, 14, 7, 7,
			28, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 7, 23, 7, 4, 3, 7, 7, 27, 7,
			4, 5, 7, 8, 40, 7, 6, 16, 9, 9,
			896, 7, 4, 6, 7, 7, 19, 7, 5, 8,
			7, 8, 56, 9, 5, 64, 7, 5, 10, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 8,
			46, 7, 4, 3, 7, 5, 11, 7, 4, 5,
			7, 8, 54, 7, 5, 9, 9, 8, 512, 7,
			4, 6, 7, 8, 36, 9, 5, 128, 7, 8,
			52, 7, 6, 15, 7, 8, 0, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 6, 13, 7,
			4, 3, 9, 9, 1728, 7, 4, 5, 7, 8,
			44, 7, 6, 17, 9, 9, 1408, 7, 4, 6,
			7, 6, 1, 7, 5, 8, 9, 6, 192, 9,
			5, 64, 7, 5, 10, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 8, 30, 7, 4, 3,
			7, 5, 11, 7, 4, 5, 7, 6, 12, 7,
			5, 9, 9, 6, 1664, 7, 4, 6, 7, 8,
			34, 9, 5, 128, 7, 8, 50, 7, 6, 14,
			7, 8, 62, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 8, 48, 7, 4, 3, 7, 8,
			60, 7, 4, 5, 7, 8, 42, 7, 6, 16,
			9, 9, 1152, 7, 4, 6, 7, 8, 32, 7,
			5, 8, 7, 8, 58, 9, 5, 64, 7, 5,
			10, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 7, 22, 7, 4, 3, 7, 5, 11, 7,
			4, 5, 7, 7, 26, 7, 5, 9, 9, 8,
			640, 7, 4, 6, 7, 8, 38, 9, 5, 128,
			7, 7, 25, 7, 6, 15, 9, 8, 384, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 6,
			13, 7, 4, 3, 7, 7, 18, 7, 4, 5,
			7, 7, 21, 7, 6, 17, 9, 7, 256, 7,
			4, 6, 7, 6, 1, 7, 5, 8, 9, 6,
			192, 9, 5, 64, 7, 5, 10, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 0, 0, 0, 7,
			4, 3, 7, 5, 11, 7, 4, 5, 7, 6,
			12, 7, 5, 9, 9, 6, 1664, 7, 4, 6,
			7, 7, 20, 9, 5, 128, 7, 7, 24, 7,
			6, 14, 7, 7, 28, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 7, 23, 7, 4, 3,
			7, 7, 27, 7, 4, 5, 7, 8, 39, 7,
			6, 16, 9, 8, 576, 7, 4, 6, 7, 7,
			19, 7, 5, 8, 7, 8, 55, 9, 5, 64,
			7, 5, 10, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 8, 45, 7, 4, 3, 7, 5,
			11, 7, 4, 5, 7, 8, 53, 7, 5, 9,
			9, 8, 448, 7, 4, 6, 7, 8, 35, 9,
			5, 128, 7, 8, 51, 7, 6, 15, 7, 8,
			63, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 6, 13, 7, 4, 3, 9, 9, 1472, 7,
			4, 5, 7, 8, 43, 7, 6, 17, 9, 9,
			1216, 7, 4, 6, 7, 6, 1, 7, 5, 8,
			9, 6, 192, 9, 5, 64, 7, 5, 10, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 8,
			29, 7, 4, 3, 7, 5, 11, 7, 4, 5,
			7, 6, 12, 7, 5, 9, 9, 6, 1664, 7,
			4, 6, 7, 8, 33, 9, 5, 128, 7, 8,
			49, 7, 6, 14, 7, 8, 61, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 8, 47, 7,
			4, 3, 7, 8, 59, 7, 4, 5, 7, 8,
			41, 7, 6, 16, 9, 9, 960, 7, 4, 6,
			7, 8, 31, 7, 5, 8, 7, 8, 57, 9,
			5, 64, 7, 5, 10, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 7, 22, 7, 4, 3,
			7, 5, 11, 7, 4, 5, 7, 7, 26, 7,
			5, 9, 9, 9, 704, 7, 4, 6, 7, 8,
			37, 9, 5, 128, 7, 7, 25, 7, 6, 15,
			9, 8, 320, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 6, 13, 7, 4, 3, 7, 7,
			18, 7, 4, 5, 7, 7, 21, 7, 6, 17,
			9, 7, 256, 7, 4, 6, 7, 6, 1, 7,
			5, 8, 9, 6, 192, 9, 5, 64, 7, 5,
			10, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			11, 12, 2048, 7, 4, 3, 7, 5, 11, 7,
			4, 5, 7, 6, 12, 7, 5, 9, 9, 6,
			1664, 7, 4, 6, 7, 7, 20, 9, 5, 128,
			7, 7, 24, 7, 6, 14, 7, 7, 28, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 7,
			23, 7, 4, 3, 7, 7, 27, 7, 4, 5,
			7, 8, 40, 7, 6, 16, 9, 9, 832, 7,
			4, 6, 7, 7, 19, 7, 5, 8, 7, 8,
			56, 9, 5, 64, 7, 5, 10, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 8, 46, 7,
			4, 3, 7, 5, 11, 7, 4, 5, 7, 8,
			54, 7, 5, 9, 9, 8, 512, 7, 4, 6,
			7, 8, 36, 9, 5, 128, 7, 8, 52, 7,
			6, 15, 7, 8, 0, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 7, 6, 13, 7, 4, 3,
			9, 9, 1600, 7, 4, 5, 7, 8, 44, 7,
			6, 17, 9, 9, 1344, 7, 4, 6, 7, 6,
			1, 7, 5, 8, 9, 6, 192, 9, 5, 64,
			7, 5, 10, 7, 4, 4, 7, 4, 2, 7,
			4, 7, 7, 8, 30, 7, 4, 3, 7, 5,
			11, 7, 4, 5, 7, 6, 12, 7, 5, 9,
			9, 6, 1664, 7, 4, 6, 7, 8, 34, 9,
			5, 128, 7, 8, 50, 7, 6, 14, 7, 8,
			62, 7, 4, 4, 7, 4, 2, 7, 4, 7,
			7, 8, 48, 7, 4, 3, 7, 8, 60, 7,
			4, 5, 7, 8, 42, 7, 6, 16, 9, 9,
			1088, 7, 4, 6, 7, 8, 32, 7, 5, 8,
			7, 8, 58, 9, 5, 64, 7, 5, 10, 7,
			4, 4, 7, 4, 2, 7, 4, 7, 7, 7,
			22, 7, 4, 3, 7, 5, 11, 7, 4, 5,
			7, 7, 26, 7, 5, 9, 9, 8, 640, 7,
			4, 6, 7, 8, 38, 9, 5, 128, 7, 7,
			25, 7, 6, 15, 9, 8, 384, 7, 4, 4,
			7, 4, 2, 7, 4, 7, 7, 6, 13, 7,
			4, 3, 7, 7, 18, 7, 4, 5, 7, 7,
			21, 7, 6, 17, 9, 7, 256, 7, 4, 6,
			7, 6, 1, 7, 5, 8, 9, 6, 192, 9,
			5, 64, 7, 5, 10, 7, 4, 4, 7, 4,
			2, 7, 4, 7, 0, 0, 0, 7, 4, 3,
			7, 5, 11, 7, 4, 5, 7, 6, 12, "Not showing all elements because this array is too big (12288 elements)"
		};
		sprΩ.\u171C = new int[]
		{
			12, 11, 0, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 6, 9, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 7,
			10, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 5, 7, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 8, 13, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 6, 8, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 9, 15, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 5,
			7, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 10, 18, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 6, 9, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 7, 11, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 5, 7, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 10,
			17, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 6, 8, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 7, 12, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 5, 7, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 11, 11, 1792, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 6,
			9, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 7, 10, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 5, 7, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 11, 23, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 6, 8, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 11,
			20, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 5, 7, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 11, 25, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 6, 9, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 7, 11, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 5,
			7, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 8, 14, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 6, 8, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 7, 12, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 5, 7, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 0, 0,
			0, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 6, 9, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 7, 10, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 5, 7, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 8, 13, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 6,
			8, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 10, 12, 128, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 5, 7, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 12, 56, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 6, 9, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 7,
			11, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 5, 7, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 12, 30, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 6, 8, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 7, 12, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 5,
			7, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 11, 11, 1856, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 6, 9, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 7, 10, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 5, 7, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 12,
			57, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 6, 8, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 11, 21, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 5, 7, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 12, 54, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 6,
			9, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 7, 11, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 5, 7, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 8, 14, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 6, 8, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 7,
			12, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 5, 7, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 0, 0, 0, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 6, 9, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 7, 10, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 5,
			7, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 8, 13, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 6, 8, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 9, 15, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 5, 7, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 12,
			52, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 6, 9, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 7, 11, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 5, 7, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 12, 48, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 6,
			8, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 7, 12, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 5, 7, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			11, 12, 2112, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 6, 9, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 7,
			10, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 5, 7, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 12, 44, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 6, 8, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 12, 36, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 5,
			7, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 10, 12, 384, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 6, 9, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 7, 11, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 5, 7, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 8,
			14, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 6, 8, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 7, 12, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 5, 7, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 0, 0, 0, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 6,
			9, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 7, 10, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 5, 7, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 8, 13, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 6, 8, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 12,
			28, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 5, 7, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 12, 60, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 6, 9, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 7, 11, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 5,
			7, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 12, 40, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 6, 8, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 7, 12, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 5, 7, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 11, 12,
			2368, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 6, 9, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 7, 10, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 5, 7, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 10, 16, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 6,
			8, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 10, 0, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 5, 7, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			10, 10, 64, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 6, 9, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 7,
			11, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 5, 7, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 8, 14, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 6, 8, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 7, 12, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 5,
			7, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 0, 0, 0, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 6, 9, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 7, 10, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 5, 7, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 8,
			13, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 6, 8, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 9, 15, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 5, 7, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 10, 18, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 6,
			9, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 7, 11, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 5, 7, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 10, 17, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 6, 8, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 7,
			12, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 5, 7, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 11, 12, 1984, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 6, 9, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 7, 10, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 5,
			7, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 12, 50, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 6, 8, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 12, 34, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 5, 7, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 10, 13,
			1664, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 6, 9, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 7, 11, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 5, 7, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 8, 14, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 6,
			8, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 7, 12, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 5, 7, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			0, 0, 0, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 6, 9, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 7,
			10, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 5, 7, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 8, 13, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 6, 8, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 12, 26, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 5,
			7, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 10, 13, 1408, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 6, 9, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 7, 11, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 5, 7, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 12,
			32, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 6, 8, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 7, 12, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 5, 7, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 11, 11, 1920, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 6,
			9, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 7, 10, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 5, 7, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 12, 61, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 6, 8, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 12,
			42, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 5, 7, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 10, 13, 1024, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 6, 9, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 7, 11, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 5,
			7, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 8, 14, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 6, 8, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 7, 12, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 5, 7, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 0, 0,
			0, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 6, 9, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 7, 10, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 5, 7, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 8, 13, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 6,
			8, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 9, 15, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 5, 7, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			10, 13, 768, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 6, 9, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 7,
			11, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 5, 7, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 12, 62, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 6, 8, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 7, 12, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 5,
			7, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 11, 12, 2240, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 6, 9, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 7, 10, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 5, 7, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 12,
			46, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 6, 8, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 12, 38, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 5, 7, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 10, 13, 512, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 6,
			9, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 7, 11, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 5, 7, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 8, 14, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 6, 8, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 7,
			12, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 5, 7, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 0, 0, 0, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 6, 9, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 7, 10, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 5,
			7, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 8, 13, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 6, 8, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 11, 19, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 5, 7, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 11,
			24, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 6, 9, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 7, 11, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 5, 7, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 11, 22, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 6,
			8, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 7, 12, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 5, 7, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			11, 12, 2496, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 6, 9, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 7,
			10, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 5, 7, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 10, 16, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 6, 8, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 10, 0, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 5,
			7, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 10, 10, 64, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 6, 9, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 7, 11, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 5, 7, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 8,
			14, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 6, 8, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 7, 12, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 5, 7, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 12, 11, 0, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 6,
			9, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 7, 10, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 5, 7, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 8, 13, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 6, 8, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 9,
			15, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 5, 7, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 10, 18, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 6, 9, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 7, 11, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 5,
			7, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 10, 17, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 6, 8, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 7, 12, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 5, 7, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 11, 11,
			1792, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 6, 9, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 7, 10, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 5, 7, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 11, 23, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 6,
			8, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 11, 20, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 5, 7, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 11, 25, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 6, 9, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 7,
			11, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 5, 7, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 8, 14, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 6, 8, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 7, 12, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 5,
			7, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 0, 0, 0, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 6, 9, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 7, 10, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 5, 7, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 8,
			13, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 6, 8, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 10, 12, 192, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 5, 7, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 10, 13, 1280, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 6,
			9, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 7, 11, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 5, 7, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 12, 31, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 6, 8, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 7,
			12, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 5, 7, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 11, 11, 1856, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 6, 9, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 7, 10, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 5,
			7, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 12, 58, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 6, 8, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 11, 21, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 5, 7, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 10, 13,
			896, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 6, 9, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 7, 11, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 5, 7, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 8, 14, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 6,
			8, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 7, 12, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 5, 7, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			0, 0, 0, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 6, 9, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 7,
			10, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 5, 7, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 8, 13, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 6, 8, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 9, 15, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 5,
			7, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 10, 13, 640, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 6, 9, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 7, 11, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 5, 7, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 12,
			49, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 6, 8, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 7, 12, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 5, 7, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 11, 12, 2176, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 6,
			9, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 7, 10, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 5, 7, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 12, 45, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 6, 8, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 12,
			37, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 5, 7, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 10, 12, 448, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 6, 9, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 7, 11, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 5,
			7, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 8, 14, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 6, 8, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 7, 12, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 5, 7, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 0, 0,
			0, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 6, 9, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 7, 10, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 5, 7, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 8, 13, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 6,
			8, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 12, 29, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 5, 7, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			10, 13, 1536, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 6, 9, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 7,
			11, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 5, 7, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 12, 41, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 6, 8, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 7, 12, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 5,
			7, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 11, 12, 2432, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 6, 9, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 7, 10, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 5, 7, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 10,
			16, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 6, 8, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 10, 0, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 5, 7, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 10, 10, 64, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 6,
			9, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 7, 11, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 5, 7, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 8, 14, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 6, 8, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 7,
			12, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 5, 7, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 0, 0, 0, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 6, 9, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 7, 10, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 5,
			7, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 8, 13, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 6, 8, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 9, 15, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 5, 7, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 10,
			18, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 6, 9, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 7, 11, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 5, 7, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 10, 17, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 6,
			8, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 7, 12, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 5, 7, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			11, 12, 2048, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 6, 9, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 7,
			10, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 5, 7, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 12, 51, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 6, 8, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 12, 35, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 5,
			7, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 5, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 10, 12, 320, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 6, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 6, 9, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			5, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 7, 11, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 6, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 8, 5, 7, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 5, 8,
			2, 3, 8, 3, 4, 8, 2, 2, 8, 8,
			14, 8, 2, 3, 8, 3, 1, 8, 2, 2,
			8, 4, 6, 8, 2, 3, 8, 3, 4, 8,
			2, 2, 8, 6, 8, 8, 2, 3, 8, 3,
			1, 8, 2, 2, 8, 4, 5, 8, 2, 3,
			8, 3, 4, 8, 2, 2, 8, 7, 12, 8,
			2, 3, 8, 3, 1, 8, 2, 2, 8, 4,
			6, 8, 2, 3, 8, 3, 4, 8, 2, 2,
			8, 5, 7, 8, 2, 3, 8, 3, 1, 8,
			2, 2, 8, 4, 5, 8, 2, 3, 8, 3,
			4, 8, 2, 2, 0, 0, 0, 8, 2, 3,
			8, 3, 1, 8, 2, 2, 8, 4, 6, "Not showing all elements because this array is too big (24576 elements)"
		};
		sprΩ.\u171D = new short[]
		{
			8, 53, 0, 6, 7, 1, 4, 7, 2, 4,
			8, 3, 4, 11, 4, 4, 12, 5, 4, 14,
			6, 4, 15, 7, 5, 19, 8, 5, 20, 9,
			5, 7, 10, 5, 8, 11, 6, 8, 12, 6,
			3, 13, 6, 52, 14, 6, 53, 15, 6, 42,
			16, 6, 43, 17, 7, 39, 18, 7, 12, 19,
			7, 8, 20, 7, 23, 21, 7, 3, 22, 7,
			4, 23, 7, 40, 24, 7, 43, 25, 7, 19,
			26, 7, 36, 27, 7, 24, 28, 8, 2, 29,
			8, 3, 30, 8, 26, 31, 8, 27, 32, 8,
			18, 33, 8, 19, 34, 8, 20, 35, 8, 21,
			36, 8, 22, 37, 8, 23, 38, 8, 40, 39,
			8, 41, 40, 8, 42, 41, 8, 43, 42, 8,
			44, 43, 8, 45, 44, 8, 4, 45, 8, 5,
			46, 8, 10, 47, 8, 11, 48, 8, 82, 49,
			8, 83, 50, 8, 84, 51, 8, 85, 52, 8,
			36, 53, 8, 37, 54, 8, 88, 55, 8, 89,
			56, 8, 90, 57, 8, 91, 58, 8, 74, 59,
			8, 75, 60, 8, 50, 61, 8, 51, 62, 8,
			52, 63, 5, 27, 64, 5, 18, 128, 6, 23,
			192, 7, 55, 256, 8, 54, 320, 8, 55, 384,
			8, 100, 448, 8, 101, 512, 8, 104, 576, 8,
			103, 640, 9, 204, 704, 9, 205, 768, 9, 210,
			832, 9, 211, 896, 9, 212, 960, 9, 213, 1024,
			9, 214, 1088, 9, 215, 1152, 9, 216, 1216, 9,
			217, 1280, 9, 218, 1344, 9, 219, 1408, 9, 152,
			1472, 9, 153, 1536, 9, 154, 1600, 6, 24, 1664,
			9, 155, 1728, 11, 8, 1792, 11, 12, 1856, 11,
			13, 1920, 12, 18, 1984, 12, 19, 2048, 12, 20,
			2112, 12, 21, 2176, 12, 22, 2240, 12, 23, 2304,
			12, 28, 2368, 12, 29, 2432, 12, 30, 2496, 12,
			31, 2560, 12, 1, -1, 9, 1, -2, 10, 1,
			-2, 11, 1, -2, 12, 0, -2
		};
		sprΩ.\u171E = new short[]
		{
			10, 55, 0, 3, 2, 1, 2, 3, 2, 2,
			2, 3, 3, 3, 4, 4, 3, 5, 4, 2,
			6, 5, 3, 7, 6, 5, 8, 6, 4, 9,
			7, 4, 10, 7, 5, 11, 7, 7, 12, 8,
			4, 13, 8, 7, 14, 9, 24, 15, 10, 23,
			16, 10, 24, 17, 10, 8, 18, 11, 103, 19,
			11, 104, 20, 11, 108, 21, 11, 55, 22, 11,
			40, 23, 11, 23, 24, 11, 24, 25, 12, 202,
			26, 12, 203, 27, 12, 204, 28, 12, 205, 29,
			12, 104, 30, 12, 105, 31, 12, 106, 32, 12,
			107, 33, 12, 210, 34, 12, 211, 35, 12, 212,
			36, 12, 213, 37, 12, 214, 38, 12, 215, 39,
			12, 108, 40, 12, 109, 41, 12, 218, 42, 12,
			219, 43, 12, 84, 44, 12, 85, 45, 12, 86,
			46, 12, 87, 47, 12, 100, 48, 12, 101, 49,
			12, 82, 50, 12, 83, 51, 12, 36, 52, 12,
			55, 53, 12, 56, 54, 12, 39, 55, 12, 40,
			56, 12, 88, 57, 12, 89, 58, 12, 43, 59,
			12, 44, 60, 12, 90, 61, 12, 102, 62, 12,
			103, 63, 10, 15, 64, 12, 200, 128, 12, 201,
			192, 12, 91, 256, 12, 51, 320, 12, 52, 384,
			12, 53, 448, 13, 108, 512, 13, 109, 576, 13,
			74, 640, 13, 75, 704, 13, 76, 768, 13, 77,
			832, 13, 114, 896, 13, 115, 960, 13, 116, 1024,
			13, 117, 1088, 13, 118, 1152, 13, 119, 1216, 13,
			82, 1280, 13, 83, 1344, 13, 84, 1408, 13, 85,
			1472, 13, 90, 1536, 13, 91, 1600, 13, 100, 1664,
			13, 101, 1728, 11, 8, 1792, 11, 12, 1856, 11,
			13, 1920, 12, 18, 1984, 12, 19, 2048, 12, 20,
			2112, 12, 21, 2176, 12, 22, 2240, 12, 23, 2304,
			12, 28, 2368, 12, 29, 2432, 12, 30, 2496, 12,
			31, 2560, 12, 1, -1, 9, 1, -2, 10, 1,
			-2, 11, 1, -2, 12, 0, -2
		};
		sprΩ.ᜟ = new sprΩ.ᜁ(3, 1, 0);
		sprΩ.ᜠ = new sprΩ.ᜁ(4, 1, 0);
		sprΩ.ᜡ = new sprΩ.ᜁ[]
		{
			new sprΩ.ᜁ(7, 3, 0),
			new sprΩ.ᜁ(6, 3, 0),
			new sprΩ.ᜁ(3, 3, 0),
			new sprΩ.ᜁ(1, 1, 0),
			new sprΩ.ᜁ(3, 2, 0),
			new sprΩ.ᜁ(6, 2, 0),
			new sprΩ.ᜁ(7, 2, 0)
		};
		sprΩ.ᜢ = new int[] { 0, 1, 3, 7, 15, 31, 63, 127, 255 };
		sprΩ.ᜣ = new byte[]
		{
			8, 7, 6, 6, 5, 5, 5, 5, 4, 4,
			4, 4, 4, 4, 4, 4, 3, 3, 3, 3,
			3, 3, 3, 3, 3, 3, 3, 3, 3, 3,
			3, 3, 2, 2, 2, 2, 2, 2, 2, 2,
			2, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			2, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			2, 2, 2, 2, 1, 1, 1, 1, 1, 1,
			1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
			1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
			1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
			1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
			1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
			1, 1, 1, 1, 1, 1, 1, 1, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0
		};
		sprΩ.ᜤ = new byte[]
		{
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 1, 1,
			1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
			1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
			1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
			1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
			1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
			1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
			1, 1, 2, 2, 2, 2, 2, 2, 2, 2,
			2, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			2, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			2, 2, 2, 2, 3, 3, 3, 3, 3, 3,
			3, 3, 3, 3, 3, 3, 3, 3, 3, 3,
			4, 4, 4, 4, 4, 4, 4, 4, 5, 5,
			5, 5, 6, 6, 7, 8
		};
		sprΩ.ᜥ = new byte[] { 0, 128, 192, 224, 240, 248, 252, 254, byte.MaxValue };
		sprΩ.ᜰ = new sprᜃ[]
		{
			new sprᜃ(TiffTag.FAXMODE, 0, 0, TiffType.NOTYPE, 0, false, false, PdfNamedAction.b("춊\uec8c\uf78e\udc90ﲒ\uf194\uf296", num)),
			new sprᜃ(TiffTag.FAXFILLFUNC, 0, 0, TiffType.NOTYPE, 0, false, false, PdfNamedAction.b("춊\uec8c\uf78e힐朗璉ﮖ\udf98\uee9a\uf39cﲞ", num)),
			new sprᜃ(TiffTag.BADFAXLINES, 1, 1, TiffType.LONG, 66, true, false, PdfNamedAction.b("즊\uec8c\ueb8e힐\uf292\ued94\udb96\uf098\uf59a\uf89c\uec9e", num)),
			new sprᜃ(TiffTag.BADFAXLINES, 1, 1, TiffType.SHORT, 66, true, false, PdfNamedAction.b("즊\uec8c\ueb8e힐\uf292\ued94\udb96\uf098\uf59a\uf89c\uec9e", num)),
			new sprᜃ(TiffTag.CLEANFAXDATA, 1, 1, TiffType.SHORT, 67, true, false, PdfNamedAction.b("좊\ue18c\uea8e\uf090ﶒ펔\uf696\ue198\udf9aﲜ\ueb9e삠", num)),
			new sprᜃ(TiffTag.CONSECUTIVEBADFAXLINES, 1, 1, TiffType.LONG, 68, true, false, PdfNamedAction.b("좊\ue28c\ue18e\ue290\uf692\uf694\ue296\ued98\uf29a\ueb9c爵\ue3a0슢솤\ue1a6좨펪\ue1ac욮\udfb0횲운", num)),
			new sprᜃ(TiffTag.CONSECUTIVEBADFAXLINES, 1, 1, TiffType.SHORT, 68, true, false, PdfNamedAction.b("좊\ue28c\ue18e\ue290\uf692\uf694\ue296\ued98\uf29a\ueb9c爵\ue3a0슢솤\ue1a6좨펪\ue1ac욮\udfb0횲운", num)),
			new sprᜃ(TiffTag.FAXRECVPARAMS, 1, 1, TiffType.LONG, 69, true, false, PdfNamedAction.b("춊\uec8c\uf78e쎐\uf692\uf694\ue196즘漢\uef9cﺞ철킢", num)),
			new sprᜃ(TiffTag.FAXSUBADDRESS, -1, -1, TiffType.ASCII, 70, true, false, PdfNamedAction.b("춊\uec8c\uf78e슐\ue692\uf794횖ﶘﾚ\uef9c爵튠킢", num)),
			new sprᜃ(TiffTag.FAXRECVTIME, 1, 1, TiffType.LONG, 71, true, false, PdfNamedAction.b("춊\uec8c\uf78e쎐\uf692\uf694\ue196춘\uf29a\uf09c爵", num)),
			new sprᜃ(TiffTag.FAXDCS, -1, -1, TiffType.ASCII, 72, true, false, PdfNamedAction.b("춊\uec8c\uf78e햐\uf092\ue694", num))
		};
		sprΩ.ᜱ = new sprᜃ[]
		{
			new sprᜃ(TiffTag.GROUP3OPTIONS, 1, 1, TiffType.LONG, 73, false, false, PdfNamedAction.b("첊ﾌ\ue08e\ue490\ue392Ꚕ\ud896\ue998\uef9a\uf49c\uf09e쾠킢", num))
		};
		sprΩ.\u1732 = new sprᜃ[]
		{
			new sprᜃ(TiffTag.GROUP4OPTIONS, 1, 1, TiffType.LONG, 73, false, false, PdfNamedAction.b("첊ﾌ\ue08e\ue490\ue392ꆔ\ud896\ue998\uef9a\uf49c\uf09e쾠킢", num))
		};
	}

	// Token: 0x040020C1 RID: 8385
	public new const int ᜀ = 66;

	// Token: 0x040020C2 RID: 8386
	public new const int ᜁ = 67;

	// Token: 0x040020C3 RID: 8387
	public new const int ᜂ = 68;

	// Token: 0x040020C4 RID: 8388
	public new const int ᜃ = 69;

	// Token: 0x040020C5 RID: 8389
	public new const int ᜄ = 70;

	// Token: 0x040020C6 RID: 8390
	public new const int ᜅ = 71;

	// Token: 0x040020C7 RID: 8391
	public new const int ᜆ = 72;

	// Token: 0x040020C8 RID: 8392
	public const int ᜇ = 73;

	// Token: 0x040020C9 RID: 8393
	private new const int ᜈ = 1;

	// Token: 0x040020CA RID: 8394
	private new const byte ᜉ = 0;

	// Token: 0x040020CB RID: 8395
	private const byte ᜊ = 1;

	// Token: 0x040020CC RID: 8396
	private new const byte ᜋ = 2;

	// Token: 0x040020CD RID: 8397
	private new const byte ᜌ = 3;

	// Token: 0x040020CE RID: 8398
	private const byte ᜍ = 4;

	// Token: 0x040020CF RID: 8399
	private const byte ᜎ = 5;

	// Token: 0x040020D0 RID: 8400
	private const byte ᜏ = 6;

	// Token: 0x040020D1 RID: 8401
	private const byte ᜐ = 7;

	// Token: 0x040020D2 RID: 8402
	private const byte ᜑ = 8;

	// Token: 0x040020D3 RID: 8403
	private const byte \u1712 = 9;

	// Token: 0x040020D4 RID: 8404
	private const byte \u1713 = 10;

	// Token: 0x040020D5 RID: 8405
	private const byte \u1714 = 11;

	// Token: 0x040020D6 RID: 8406
	private const byte \u1715 = 12;

	// Token: 0x040020D7 RID: 8407
	private const short \u1716 = -1;

	// Token: 0x040020D8 RID: 8408
	private const short \u1717 = -2;

	// Token: 0x040020D9 RID: 8409
	private const short \u1718 = -3;

	// Token: 0x040020DA RID: 8410
	private const short \u1719 = -4;

	// Token: 0x040020DB RID: 8411
	private new static readonly int[] \u171A;

	// Token: 0x040020DC RID: 8412
	private static readonly int[] \u171B;

	// Token: 0x040020DD RID: 8413
	private static readonly int[] \u171C;

	// Token: 0x040020DE RID: 8414
	private static readonly short[] \u171D;

	// Token: 0x040020DF RID: 8415
	private static readonly short[] \u171E;

	// Token: 0x040020E0 RID: 8416
	private static readonly sprΩ.ᜁ ᜟ;

	// Token: 0x040020E1 RID: 8417
	private static readonly sprΩ.ᜁ ᜠ;

	// Token: 0x040020E2 RID: 8418
	private static readonly sprΩ.ᜁ[] ᜡ;

	// Token: 0x040020E3 RID: 8419
	private static readonly int[] ᜢ;

	// Token: 0x040020E4 RID: 8420
	private static readonly byte[] ᜣ;

	// Token: 0x040020E5 RID: 8421
	private static readonly byte[] ᜤ;

	// Token: 0x040020E6 RID: 8422
	private static readonly byte[] ᜥ;

	// Token: 0x040020E7 RID: 8423
	internal FaxMode ᜦ;

	// Token: 0x040020E8 RID: 8424
	internal Group3Opt ᜧ;

	// Token: 0x040020E9 RID: 8425
	internal CleanFaxData ᜨ;

	// Token: 0x040020EA RID: 8426
	internal int ᜩ;

	// Token: 0x040020EB RID: 8427
	internal int ᜪ;

	// Token: 0x040020EC RID: 8428
	internal int ᜫ;

	// Token: 0x040020ED RID: 8429
	internal string ᜬ;

	// Token: 0x040020EE RID: 8430
	internal int ᜭ;

	// Token: 0x040020EF RID: 8431
	internal string ᜮ;

	// Token: 0x040020F0 RID: 8432
	internal sprὋ.ᜀ ᜯ;

	// Token: 0x040020F1 RID: 8433
	private static readonly sprᜃ[] ᜰ;

	// Token: 0x040020F2 RID: 8434
	private static readonly sprᜃ[] ᜱ;

	// Token: 0x040020F3 RID: 8435
	private static readonly sprᜃ[] \u1732;

	// Token: 0x040020F4 RID: 8436
	private spr\u1C31 \u1733;

	// Token: 0x040020F5 RID: 8437
	private spr\u1C31 \u1734;

	// Token: 0x040020F6 RID: 8438
	private int \u1735;

	// Token: 0x040020F7 RID: 8439
	private int \u1736;

	// Token: 0x040020F8 RID: 8440
	private int \u1737;

	// Token: 0x040020F9 RID: 8441
	private sprΩ.Decoder \u1738;

	// Token: 0x040020FA RID: 8442
	private byte[] \u1739;

	// Token: 0x040020FB RID: 8443
	private int \u173A;

	// Token: 0x040020FC RID: 8444
	private int \u173B;

	// Token: 0x040020FD RID: 8445
	private int \u173C;

	// Token: 0x040020FE RID: 8446
	private int[] \u173D;

	// Token: 0x040020FF RID: 8447
	private int \u173E;

	// Token: 0x04002100 RID: 8448
	private int \u173F;

	// Token: 0x04002101 RID: 8449
	private int ᝀ;

	// Token: 0x04002102 RID: 8450
	private int ᝁ;

	// Token: 0x04002103 RID: 8451
	private int ᝂ;

	// Token: 0x04002104 RID: 8452
	private int ᝃ;

	// Token: 0x04002105 RID: 8453
	private int ᝄ;

	// Token: 0x04002106 RID: 8454
	private sprΩ.Fax3Encoder ᝅ;

	// Token: 0x04002107 RID: 8455
	private bool ᝆ;

	// Token: 0x04002108 RID: 8456
	private byte[] ᝇ;

	// Token: 0x04002109 RID: 8457
	private int ᝈ;

	// Token: 0x0400210A RID: 8458
	private int ᝉ;

	// Token: 0x0400210B RID: 8459
	private int ᝊ;

	// Token: 0x0400210C RID: 8460
	private byte[] ᝋ;

	// Token: 0x0400210D RID: 8461
	private int ᝌ;

	// Token: 0x0200059C RID: 1436
	private new struct ᜁ
	{
		// Token: 0x060029BA RID: 10682 RVA: 0x00209980 File Offset: 0x00208980
		public ᜁ(short A_0, short A_1, short A_2)
		{
			this.ᜀ = A_0;
			this.ᜁ = A_1;
			this.ᜂ = A_2;
		}

		// Token: 0x060029BB RID: 10683 RVA: 0x002099A4 File Offset: 0x002089A4
		public static sprΩ.ᜁ ᜀ(short[] A_0, int A_1)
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
			int num = A_1 * 3;
			return new sprΩ.ᜁ(A_0[num], A_0[num + 1], A_0[num + 2]);
		}

		// Token: 0x0400210E RID: 8462
		public short ᜀ;

		// Token: 0x0400210F RID: 8463
		public short ᜁ;

		// Token: 0x04002110 RID: 8464
		public short ᜂ;
	}

	// Token: 0x0200059D RID: 1437
	private new struct ᜀ
	{
		// Token: 0x060029BC RID: 10684 RVA: 0x002099F8 File Offset: 0x002089F8
		public ᜀ(byte A_0, byte A_1, int A_2)
		{
			this.ᜀ = A_0;
			this.ᜁ = A_1;
			this.ᜂ = A_2;
		}

		// Token: 0x060029BD RID: 10685 RVA: 0x00209A1C File Offset: 0x00208A1C
		public static sprΩ.ᜀ ᜀ(int[] A_0, int A_1)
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
			int num = A_1 * 3;
			return new sprΩ.ᜀ((byte)A_0[num], (byte)A_0[num + 1], A_0[num + 2]);
		}

		// Token: 0x04002111 RID: 8465
		public byte ᜀ;

		// Token: 0x04002112 RID: 8466
		public byte ᜁ;

		// Token: 0x04002113 RID: 8467
		public int ᜂ;
	}

	// Token: 0x0200059E RID: 1438
	private enum Decoder
	{
		// Token: 0x04002115 RID: 8469
		useFax3_1DDecoder,
		// Token: 0x04002116 RID: 8470
		useFax3_2DDecoder,
		// Token: 0x04002117 RID: 8471
		useFax4Decoder,
		// Token: 0x04002118 RID: 8472
		useFax3RLEDecoder
	}

	// Token: 0x0200059F RID: 1439
	private enum Fax3Encoder
	{
		// Token: 0x0400211A RID: 8474
		useFax1DEncoder,
		// Token: 0x0400211B RID: 8475
		useFax2DEncoder
	}
}
