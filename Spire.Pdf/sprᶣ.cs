using System;
using System.IO;
using Spire.Pdf.General.Paper.Drawing.Images;

// Token: 0x02000A65 RID: 2661
internal class spr\u1DA3
{
	// Token: 0x060052EB RID: 21227 RVA: 0x00428A10 File Offset: 0x00427A10
	public spr\u1DA3(byte[] A_0)
		: this(new MemoryStream(A_0))
	{
	}

	// Token: 0x060052EC RID: 21228 RVA: 0x00428A2C File Offset: 0x00427A2C
	public spr\u1DA3(Stream A_0)
		: this(new spr\u25CD(A_0))
	{
	}

	// Token: 0x060052ED RID: 21229 RVA: 0x00428A48 File Offset: 0x00427A48
	public spr\u1DA3(spr\u25CD A_0)
	{
		ushort[] array = new ushort[1];
		this.ᜃ = array;
		this.ᜄ = TiffCompressionCore.None;
		this.ᜆ = TiffInkSetCore.Cmyk;
		this.ᜇ = 4;
		this.ᜈ = TiffPhotometricInterpretationCore.Unspecified;
		this.ᜉ = TiffPlanarConfigurationCore.Chunky;
		this.ᜊ = TiffResolutionUnitCore.Inch;
		this.ᜋ = 1;
		base..ctor();
		this.ᜂ = A_0.ᜂ().Position;
		this.ᜀ(A_0);
	}

	// Token: 0x060052EE RID: 21230 RVA: 0x00428AB8 File Offset: 0x00427AB8
	public int ᜈ()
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
			if (this.ᜌ != 0U)
			{
				return (int)this.ᜌ;
			}
			break;
		}
		return 100;
	}

	// Token: 0x060052EF RID: 21231 RVA: 0x00428B08 File Offset: 0x00427B08
	public int ᜇ()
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
			if (this.ᜅ != 0U)
			{
				return (int)this.ᜅ;
			}
			break;
		}
		return 100;
	}

	// Token: 0x060052F0 RID: 21232 RVA: 0x00428B58 File Offset: 0x00427B58
	public double ᜆ()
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
		return this.ᜍ;
	}

	// Token: 0x060052F1 RID: 21233 RVA: 0x00428B9C File Offset: 0x00427B9C
	public double ᜉ()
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
		return this.ᜎ;
	}

	// Token: 0x060052F2 RID: 21234 RVA: 0x00428BE0 File Offset: 0x00427BE0
	public bool ᜊ()
	{
		int num = 5;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (!this.ᜅ())
				{
					num = 1;
					continue;
				}
				return true;
			case 1:
				num = 13;
				continue;
			case 2:
				if (!this.ᜂ())
				{
					num = 3;
					continue;
				}
				return true;
			case 3:
				goto IL_0136;
			case 4:
				num = 2;
				continue;
			case 6:
				if (this.ᜊ != TiffResolutionUnitCore.Centimeter)
				{
					num = 9;
					continue;
				}
				goto IL_0138;
			case 7:
				if (this.ᜊ != TiffResolutionUnitCore.Inch)
				{
					if (true)
					{
					}
					num = 11;
					continue;
				}
				goto IL_0138;
			case 8:
				if (!this.ᜃ())
				{
					num = 4;
					continue;
				}
				return true;
			case 9:
				return false;
			case 10:
				num = 7;
				continue;
			case 11:
				goto IL_00BD;
			case 12:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00BD;
				default:
					if (false)
					{
					}
					num = 8;
					continue;
				}
				break;
			case 13:
				if (!this.ᜄ())
				{
					num = 12;
					continue;
				}
				return true;
			}
			if (this.ᜊ != TiffResolutionUnitCore.None)
			{
				num = 10;
				continue;
			}
			goto IL_0138;
			IL_00BD:
			num = 6;
			continue;
			IL_0138:
			num = 0;
		}
		return false;
		IL_0136:
		return this.ᜁ();
	}

	// Token: 0x060052F3 RID: 21235 RVA: 0x00428D4C File Offset: 0x00427D4C
	private bool ᜅ()
	{
		int num = 12;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.ᜃ[0] == 0)
				{
					num = 11;
					continue;
				}
				return false;
			case 1:
				if (this.ᜄ != TiffCompressionCore.None)
				{
					num = 9;
					continue;
				}
				return true;
			case 2:
				goto IL_00AD;
			case 3:
				num = 4;
				continue;
			case 4:
				if (this.ᜄ != TiffCompressionCore.Lzw)
				{
					num = 15;
					continue;
				}
				return true;
			case 5:
				num = 7;
				continue;
			case 6:
				if (this.ᜄ != TiffCompressionCore.Ccitt4)
				{
					num = 3;
					continue;
				}
				return true;
			case 7:
				if (this.ᜄ != TiffCompressionCore.Ccitt3)
				{
					if (true)
					{
					}
					num = 2;
					continue;
				}
				return true;
			case 8:
				if (this.ᜈ == TiffPhotometricInterpretationCore.BlackIsZero)
				{
					num = 10;
					continue;
				}
				return false;
			case 9:
				num = 13;
				continue;
			case 10:
				goto IL_00B9;
			case 11:
				num = 1;
				continue;
			case 13:
				if (this.ᜄ != TiffCompressionCore.Rle)
				{
					num = 5;
					continue;
				}
				return true;
			case 14:
				num = 8;
				continue;
			case 15:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00AD;
				default:
					goto IL_00F7;
				}
				break;
			}
			if (this.ᜈ != TiffPhotometricInterpretationCore.WhiteIsZero)
			{
				num = 14;
				continue;
			}
			goto IL_00B9;
			IL_00AD:
			num = 6;
			continue;
			IL_00B9:
			num = 0;
		}
		IL_00F7:
		if (false)
		{
		}
		return this.ᜄ == TiffCompressionCore.PackBits;
	}

	// Token: 0x060052F4 RID: 21236 RVA: 0x00428EF4 File Offset: 0x00427EF4
	private bool ᜄ()
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 11;
				continue;
			case 1:
				goto IL_0086;
			case 2:
				if (this.ᜄ != TiffCompressionCore.Rle)
				{
					num = 12;
					continue;
				}
				return true;
			case 4:
				num = 7;
				continue;
			case 5:
				if (this.ᜄ != TiffCompressionCore.None)
				{
					num = 9;
					continue;
				}
				return true;
			case 6:
				if (this.ᜃ[0] == 16)
				{
					num = 1;
					continue;
				}
				return false;
			case 7:
				if (this.ᜈ == TiffPhotometricInterpretationCore.BlackIsZero)
				{
					num = 10;
					continue;
				}
				return false;
			case 8:
				num = 6;
				continue;
			case 9:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00C3;
				default:
					if (false)
					{
					}
					num = 2;
					continue;
				}
				break;
			case 10:
				goto IL_00C3;
			case 11:
				if (this.ᜃ[0] != 8)
				{
					num = 8;
					continue;
				}
				goto IL_0086;
			case 12:
				goto IL_0079;
			case 13:
				if (this.ᜃ[0] != 4)
				{
					num = 0;
					continue;
				}
				goto IL_0086;
			}
			if (this.ᜈ != TiffPhotometricInterpretationCore.WhiteIsZero)
			{
				num = 4;
				continue;
			}
			goto IL_00C3;
			IL_0086:
			num = 5;
			continue;
			IL_00C3:
			num = 13;
		}
		IL_0079:
		if (true)
		{
		}
		return this.ᜄ == TiffCompressionCore.PackBits;
	}

	// Token: 0x060052F5 RID: 21237 RVA: 0x00429070 File Offset: 0x00428070
	private bool ᜃ()
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_013D;
			case 1:
				if (this.ᜄ != TiffCompressionCore.None)
				{
					num = 8;
					continue;
				}
				return true;
			case 2:
				if (this.ᜃ[0] != 4)
				{
					num = 5;
					continue;
				}
				goto IL_0077;
			case 4:
				if (this.ᜄ != TiffCompressionCore.Lzw)
				{
					num = 11;
					continue;
				}
				return true;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_013D;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num = 6;
					continue;
				}
				break;
			case 6:
				if (this.ᜃ[0] == 8)
				{
					num = 0;
					continue;
				}
				return false;
			case 7:
				num = 9;
				continue;
			case 8:
				num = 4;
				continue;
			case 9:
				if (this.ᜃ[0] != 1)
				{
					num = 10;
					continue;
				}
				goto IL_0077;
			case 10:
				num = 2;
				continue;
			case 11:
				goto IL_0072;
			}
			if (this.ᜈ == TiffPhotometricInterpretationCore.RgbPalette)
			{
				num = 7;
				continue;
			}
			return false;
			IL_0077:
			num = 1;
			continue;
			IL_013D:
			goto IL_0077;
		}
		IL_0072:
		return this.ᜄ == TiffCompressionCore.PackBits;
	}

	// Token: 0x060052F6 RID: 21238 RVA: 0x004291C0 File Offset: 0x004281C0
	private bool ᜂ()
	{
		int num = 11;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 10;
				continue;
			case 1:
				num = 3;
				continue;
			case 2:
				goto IL_0085;
			case 3:
				if (this.ᜀ())
				{
					num = 9;
					continue;
				}
				return false;
			case 4:
				goto IL_00C7;
			case 5:
				if (this.ᜃ.Length == (int)this.ᜋ)
				{
					num = 1;
					continue;
				}
				return false;
			case 6:
				num = 7;
				continue;
			case 7:
				if (this.ᜉ == TiffPlanarConfigurationCore.Chunky)
				{
					num = 4;
					continue;
				}
				return false;
			case 8:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00C7;
				default:
					if (false)
					{
					}
					num = 12;
					continue;
				}
				break;
			case 9:
				num = 13;
				continue;
			case 10:
				if (this.ᜄ != TiffCompressionCore.Lzw)
				{
					num = 8;
					continue;
				}
				return true;
			case 12:
				if (this.ᜄ != TiffCompressionCore.Jpeg)
				{
					if (true)
					{
					}
					num = 2;
					continue;
				}
				return true;
			case 13:
				if (this.ᜄ != TiffCompressionCore.None)
				{
					num = 0;
					continue;
				}
				return true;
			}
			if (this.ᜈ == TiffPhotometricInterpretationCore.Rgb)
			{
				num = 6;
				continue;
			}
			return false;
			IL_00C7:
			num = 5;
		}
		IL_0085:
		return this.ᜄ == TiffCompressionCore.PackBits;
	}

	// Token: 0x060052F7 RID: 21239 RVA: 0x00429340 File Offset: 0x00428340
	private bool ᜁ()
	{
		int num = 7;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 12;
				continue;
			case 1:
				num = 15;
				continue;
			case 2:
				num = 4;
				continue;
			case 3:
				if (this.ᜆ == TiffInkSetCore.Cmyk)
				{
					num = 14;
					continue;
				}
				return false;
			case 4:
				if (this.ᜄ != TiffCompressionCore.None)
				{
					num = 0;
					continue;
				}
				return true;
			case 5:
				if (this.ᜄ != TiffCompressionCore.Jpeg)
				{
					goto IL_0085;
				}
				return true;
			case 6:
				goto IL_0090;
			case 8:
				if (this.ᜃ.Length == (int)this.ᜋ)
				{
					num = 1;
					continue;
				}
				return false;
			case 9:
				num = 8;
				continue;
			case 10:
				num = 5;
				continue;
			case 11:
				if (this.ᜇ == 4)
				{
					num = 9;
					continue;
				}
				return false;
			case 12:
				if (this.ᜄ != TiffCompressionCore.Lzw)
				{
					num = 10;
					continue;
				}
				return true;
			case 13:
				if (this.ᜉ == TiffPlanarConfigurationCore.Chunky)
				{
					num = 17;
					continue;
				}
				return false;
			case 14:
				if (true)
				{
				}
				num = 11;
				continue;
			case 15:
				if (this.ᜀ())
				{
					num = 2;
					continue;
				}
				return false;
			case 16:
				num = 13;
				continue;
			case 17:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0085;
				default:
					if (false)
					{
					}
					num = 3;
					continue;
				}
				break;
			}
			if (this.ᜈ == TiffPhotometricInterpretationCore.Cmyk)
			{
				num = 16;
				continue;
			}
			return false;
			IL_0085:
			num = 6;
		}
		IL_0090:
		return this.ᜄ == TiffCompressionCore.PackBits;
	}

	// Token: 0x060052F8 RID: 21240 RVA: 0x00429520 File Offset: 0x00428520
	private bool ᜀ()
	{
		int num = 7;
		bool flag;
		for (;;)
		{
			if (true)
			{
			}
			int num2;
			bool flag2;
			bool flag3;
			switch (num)
			{
			case 0:
				if (num2 >= this.ᜃ.Length)
				{
					num = 1;
					continue;
				}
				num = 4;
				continue;
			case 1:
				return flag;
			case 2:
				flag2 = false;
				goto IL_00D8;
			case 3:
				num = 9;
				continue;
			case 4:
				if (flag)
				{
					num = 10;
					continue;
				}
				num = 2;
				continue;
			case 5:
				goto IL_0092;
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0068;
				default:
					if (false)
					{
					}
					goto IL_0092;
				}
				break;
			case 8:
				flag3 = true;
				goto IL_010B;
			case 9:
				flag3 = this.ᜃ[0] == 16;
				goto IL_010B;
			case 10:
				goto IL_0068;
			case 11:
				flag2 = this.ᜃ[num2] == this.ᜃ[0];
				goto IL_00D8;
			}
			if (this.ᜃ[0] != 8)
			{
				num = 3;
				continue;
			}
			num = 8;
			continue;
			IL_0068:
			num = 11;
			continue;
			IL_0092:
			num = 0;
			continue;
			IL_00D8:
			flag = flag2;
			num2++;
			num = 5;
			continue;
			IL_010B:
			flag = flag3;
			num2 = 0;
			num = 6;
		}
		return flag;
	}

	// Token: 0x060052F9 RID: 21241 RVA: 0x00429668 File Offset: 0x00428668
	private void ᜀ(spr\u25CD A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				short num = A_0.ᜅ();
				bool flag = num == 19789;
				ushort num2 = spr\u1DA3.ᜂ(A_0, flag);
				int num3 = 25;
				for (;;)
				{
					ushort num6;
					int num10;
					ushort num11;
					switch (num3)
					{
					case 0:
						goto IL_04E7;
					case 1:
					{
						ushort num4;
						if (num4 == 5)
						{
							num3 = 17;
							continue;
						}
						goto IL_015B;
					}
					case 2:
						goto IL_0435;
					case 3:
					{
						uint num5;
						if (num5 <= 4U)
						{
							num3 = 22;
							continue;
						}
						goto IL_0619;
					}
					case 4:
					{
						ushort num4;
						if (num4 == 2)
						{
							num3 = 31;
							continue;
						}
						goto IL_0413;
					}
					case 5:
					{
						ushort num4;
						this.ᜌ = ((num4 == 3) ? ((uint)spr\u1DA3.ᜂ(A_0, flag)) : spr\u1DA3.ᜁ(A_0, flag));
						num3 = 47;
						continue;
					}
					case 6:
						if (num6 != 296)
						{
							num3 = 10;
							continue;
						}
						this.ᜊ = (TiffResolutionUnitCore)spr\u1DA3.ᜂ(A_0, flag);
						num3 = 41;
						continue;
					case 7:
						switch (num6)
						{
						case 256:
							num3 = 5;
							continue;
						case 257:
							num3 = 8;
							continue;
						case 258:
						{
							uint num5;
							this.ᜃ = spr\u1DA3.ᜀ(A_0, flag, num5);
							num3 = 46;
							continue;
						}
						case 259:
							this.ᜄ = (TiffCompressionCore)spr\u1DA3.ᜂ(A_0, flag);
							num3 = 35;
							continue;
						case 260:
						case 261:
							goto IL_02AB;
						case 262:
							this.ᜈ = (TiffPhotometricInterpretationCore)spr\u1DA3.ᜂ(A_0, flag);
							num3 = 24;
							continue;
						default:
							num3 = 14;
							continue;
						}
						break;
					case 8:
					{
						ushort num4;
						this.ᜅ = ((num4 == 3) ? ((uint)spr\u1DA3.ᜂ(A_0, flag)) : spr\u1DA3.ᜁ(A_0, flag));
						num3 = 29;
						continue;
					}
					case 9:
						num3 = 26;
						continue;
					case 10:
						num3 = 34;
						continue;
					case 11:
						num3 = 12;
						continue;
					case 12:
						goto IL_02AB;
					case 13:
						num3 = 21;
						continue;
					case 14:
						num3 = 27;
						continue;
					case 15:
						return;
					case 16:
					{
						uint num5;
						if (num5 <= 2U)
						{
							num3 = 2;
							continue;
						}
						goto IL_0619;
					}
					case 17:
						goto IL_0619;
					case 18:
					{
						ushort num4;
						if (num4 == 4)
						{
							num3 = 13;
							continue;
						}
						goto IL_04E7;
					}
					case 19:
						goto IL_015B;
					case 20:
						num3 = 4;
						continue;
					case 21:
					{
						uint num5;
						if (num5 <= 1U)
						{
							num3 = 0;
							continue;
						}
						goto IL_0619;
					}
					case 22:
						goto IL_0413;
					case 23:
						goto IL_048B;
					case 24:
						goto IL_030C;
					case 25:
					{
						if (num2 != 42)
						{
							num3 = 36;
							continue;
						}
						uint num7 = spr\u1DA3.ᜁ(A_0, flag);
						A_0.ᜂ().Position = this.ᜂ + (long)((ulong)num7);
						ushort num8 = spr\u1DA3.ᜂ(A_0, flag);
						long num9 = A_0.ᜂ().Position;
						num10 = 0;
						num3 = 23;
						continue;
					}
					case 26:
						goto IL_02AB;
					case 27:
						if (num6 != 277)
						{
							num3 = 11;
							continue;
						}
						this.ᜋ = spr\u1DA3.ᜂ(A_0, flag);
						num3 = 38;
						continue;
					case 28:
					{
						ushort num4;
						if (num4 == 3)
						{
							num3 = 33;
							continue;
						}
						goto IL_0435;
					}
					case 29:
						goto IL_02AB;
					case 30:
						goto IL_048B;
					case 31:
						goto IL_0199;
					case 32:
						goto IL_02AB;
					case 33:
						num3 = 16;
						continue;
					case 34:
						switch (num6)
						{
						case 332:
							this.ᜆ = (TiffInkSetCore)spr\u1DA3.ᜂ(A_0, flag);
							num3 = 32;
							continue;
						case 333:
							goto IL_02AB;
						case 334:
							this.ᜇ = spr\u1DA3.ᜂ(A_0, flag);
							num3 = 44;
							continue;
						default:
							num3 = 9;
							continue;
						}
						break;
					case 35:
						goto IL_02AB;
					case 36:
						return;
					case 37:
						num3 = 7;
						continue;
					case 38:
						goto IL_02AB;
					case 39:
						goto IL_02AB;
					case 40:
					{
						ushort num8;
						if (num10 >= (int)num8)
						{
							num3 = 15;
							continue;
						}
						long num9;
						A_0.ᜂ().Position = num9;
						num9 += 12L;
						num11 = spr\u1DA3.ᜂ(A_0, flag);
						ushort num4 = spr\u1DA3.ᜂ(A_0, flag);
						uint num5 = spr\u1DA3.ᜁ(A_0, flag);
						num3 = 50;
						continue;
					}
					case 41:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_030C;
						}
						if (false)
						{
						}
						goto IL_02AB;
					case 42:
						goto IL_02AB;
					case 43:
						if (num6 <= 277)
						{
							num3 = 37;
							continue;
						}
						num3 = 45;
						continue;
					case 44:
						goto IL_02AB;
					case 45:
						switch (num6)
						{
						case 282:
							this.ᜍ = spr\u1DA3.ᜀ(A_0, flag);
							num3 = 42;
							continue;
						case 283:
							this.ᜎ = spr\u1DA3.ᜀ(A_0, flag);
							num3 = 48;
							continue;
						case 284:
							this.ᜉ = (TiffPlanarConfigurationCore)spr\u1DA3.ᜂ(A_0, flag);
							num3 = 39;
							continue;
						default:
							num3 = 49;
							continue;
						}
						break;
					case 46:
						goto IL_02AB;
					case 47:
						goto IL_02AB;
					case 48:
						goto IL_02AB;
					case 49:
						num3 = 6;
						continue;
					case 50:
					{
						ushort num4;
						if (num4 != 1)
						{
							num3 = 20;
							continue;
						}
						goto IL_0199;
					}
					}
					break;
					IL_015B:
					num6 = num11;
					num3 = 43;
					continue;
					IL_0199:
					num3 = 3;
					continue;
					IL_02AB:
					if (true)
					{
					}
					num10++;
					num3 = 30;
					continue;
					IL_030C:
					goto IL_02AB;
					IL_0413:
					num3 = 28;
					continue;
					IL_0435:
					num3 = 18;
					continue;
					IL_048B:
					num3 = 40;
					continue;
					IL_04E7:
					num3 = 1;
					continue;
					IL_0619:
					uint num12 = spr\u1DA3.ᜁ(A_0, flag);
					A_0.ᜂ().Position = this.ᜂ + (long)((ulong)num12);
					num3 = 19;
				}
			}
			return;
		}
	}

	// Token: 0x060052FA RID: 21242 RVA: 0x00429CD4 File Offset: 0x00428CD4
	public static bool ᜀ(byte[] A_0)
	{
		bool flag;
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
			MemoryStream memoryStream = new MemoryStream(A_0);
			try
			{
				flag = spr\u1DA3.ᜀ(memoryStream);
			}
			finally
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0077;
					case 2:
						((IDisposable)memoryStream).Dispose();
						num = 0;
						continue;
					}
					if (memoryStream == null)
					{
						break;
					}
					num = 2;
				}
				IL_0077:;
			}
			break;
		}
		}
		return flag;
	}

	// Token: 0x060052FB RID: 21243 RVA: 0x00429D6C File Offset: 0x00428D6C
	public static bool ᜀ(Stream A_0)
	{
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
			BinaryReader binaryReader = new BinaryReader(A_0);
			int num = (int)binaryReader.ReadInt16();
			if (num != 18761)
			{
				return num == 19789;
			}
			break;
		}
		}
		return true;
	}

	// Token: 0x060052FC RID: 21244 RVA: 0x00429DCC File Offset: 0x00428DCC
	private static ushort ᜂ(spr\u25CD A_0, bool A_1)
	{
		ushort num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			for (;;)
			{
				num = A_0.ᜆ();
				if (true)
				{
				}
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (!A_1)
						{
							num2 = 1;
							continue;
						}
						return num;
					case 1:
						num = sprṝ.ᜀ(num);
						num2 = 2;
						continue;
					case 2:
						return num;
					}
					break;
				}
			}
			break;
		}
		return num;
	}

	// Token: 0x060052FD RID: 21245 RVA: 0x00429E4C File Offset: 0x00428E4C
	private static uint ᜁ(spr\u25CD A_0, bool A_1)
	{
		if (true)
		{
		}
		uint num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			for (;;)
			{
				num = A_0.ᜄ();
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return num;
					case 1:
						if (!A_1)
						{
							num2 = 2;
							continue;
						}
						return num;
					case 2:
						num = sprṝ.ᜀ(num);
						num2 = 0;
						continue;
					}
					break;
				}
			}
			break;
		}
		return num;
	}

	// Token: 0x060052FE RID: 21246 RVA: 0x00429ECC File Offset: 0x00428ECC
	private static ushort[] ᜀ(spr\u25CD A_0, bool A_1, uint A_2)
	{
		ushort[] array;
		for (;;)
		{
			IL_0000:
			for (;;)
			{
				array = new ushort[A_2];
				int num = 0;
				int num2 = 1;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					}
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
						if (num >= array.Length)
						{
							num2 = 2;
							continue;
						}
						if (true)
						{
						}
						array[num] = spr\u1DA3.ᜂ(A_0, A_1);
						num++;
						num2 = 3;
						continue;
					case 1:
						goto IL_0051;
					case 2:
						return array;
					case 3:
						goto IL_0051;
					}
					break;
					IL_0051:
					num2 = 0;
				}
			}
		}
		return array;
	}

	// Token: 0x060052FF RID: 21247 RVA: 0x00429F68 File Offset: 0x00428F68
	private static double ᜀ(spr\u25CD A_0, bool A_1)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0078:
			num = 3;
			break;
		default:
			if (false)
			{
			}
			goto IL_0034;
		}
		uint num2;
		for (;;)
		{
			IL_001E:
			switch (num)
			{
			case 0:
				if (num2 == 0U)
				{
					num = 2;
					continue;
				}
				num = 1;
				continue;
			case 1:
				goto IL_0069;
			case 2:
				goto IL_005F;
			case 3:
				goto IL_0080;
			}
			goto IL_0034;
		}
		IL_005F:
		goto IL_0078;
		IL_0069:
		uint num4;
		uint num3 = num4 / num2;
		goto IL_0083;
		IL_0080:
		num3 = 0U;
		IL_0083:
		return num3;
		IL_0034:
		if (true)
		{
		}
		num4 = spr\u1DA3.ᜁ(A_0, A_1);
		num2 = spr\u1DA3.ᜁ(A_0, A_1);
		num = 0;
		goto IL_001E;
	}

	// Token: 0x04003B33 RID: 15155
	private const ushort ᜀ = 1;

	// Token: 0x04003B34 RID: 15156
	private const ushort ᜁ = 4;

	// Token: 0x04003B35 RID: 15157
	private readonly long ᜂ;

	// Token: 0x04003B36 RID: 15158
	private ushort[] ᜃ;

	// Token: 0x04003B37 RID: 15159
	private TiffCompressionCore ᜄ;

	// Token: 0x04003B38 RID: 15160
	private uint ᜅ;

	// Token: 0x04003B39 RID: 15161
	private TiffInkSetCore ᜆ;

	// Token: 0x04003B3A RID: 15162
	private ushort ᜇ;

	// Token: 0x04003B3B RID: 15163
	private TiffPhotometricInterpretationCore ᜈ;

	// Token: 0x04003B3C RID: 15164
	private TiffPlanarConfigurationCore ᜉ;

	// Token: 0x04003B3D RID: 15165
	private TiffResolutionUnitCore ᜊ;

	// Token: 0x04003B3E RID: 15166
	private ushort ᜋ;

	// Token: 0x04003B3F RID: 15167
	private uint ᜌ;

	// Token: 0x04003B40 RID: 15168
	private double ᜍ;

	// Token: 0x04003B41 RID: 15169
	private double ᜎ;
}
