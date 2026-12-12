using System;
using System.IO;
using Spire.Compression;
using Spire.Pdf.Actions;

// Token: 0x020008A0 RID: 2208
internal class spr\u21F6
{
	// Token: 0x06004409 RID: 17417 RVA: 0x00367014 File Offset: 0x00366014
	static spr\u21F6()
	{
		for (;;)
		{
			spr\u21F6.\u1713 = new int[] { 0, 4, 4, 4, 4, 8, 8, 8, 32, 32 };
			spr\u21F6.\u1714 = new int[] { 0, 4, 5, 6, 4, 16, 16, 32, 128, 258 };
			spr\u21F6.\u1715 = new int[] { 0, 8, 16, 32, 16, 32, 128, 128, 258, 258 };
			spr\u21F6.\u1716 = new int[] { 0, 4, 8, 32, 16, 32, 128, 256, 1024, 4096 };
			spr\u21F6.\u1717 = new int[] { 0, 1, 1, 1, 1, 2, 2, 2, 2, 2 };
			spr\u21F6.\u1718 = Math.Min(65535, 65531);
			spr\u21F6.ᜨ = new short[286];
			spr\u21F6.ᜩ = new byte[286];
			int num = 0;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num >= 256)
					{
						num2 = 10;
						continue;
					}
					spr\u21F6.ᜨ[num] = sprᥓ.ᜀ(256 + num << 7);
					spr\u21F6.ᜩ[num++] = 9;
					num2 = 16;
					continue;
				case 1:
					return;
				case 2:
					num2 = 17;
					continue;
				case 3:
					goto IL_01BE;
				case 4:
					goto IL_013D;
				case 5:
					goto IL_01E1;
				case 6:
					goto IL_0204;
				case 7:
					if (true)
					{
					}
					num2 = 5;
					continue;
				case 8:
					if (num >= 280)
					{
						num2 = 7;
						continue;
					}
					spr\u21F6.ᜨ[num] = sprᥓ.ᜀ(-256 + num << 9);
					spr\u21F6.ᜩ[num++] = 7;
					num2 = 15;
					continue;
				case 9:
					if (num >= 286)
					{
						num2 = 14;
						continue;
					}
					spr\u21F6.ᜨ[num] = sprᥓ.ᜀ(-88 + num << 8);
					spr\u21F6.ᜩ[num++] = 8;
					num2 = 19;
					continue;
				case 10:
					num2 = 4;
					continue;
				case 11:
					goto IL_0204;
				case 12:
					goto IL_01BE;
				case 13:
					if (num >= 144)
					{
						num2 = 2;
						continue;
					}
					spr\u21F6.ᜨ[num] = sprᥓ.ᜀ(48 + num << 8);
					spr\u21F6.ᜩ[num++] = 8;
					num2 = 12;
					continue;
				case 14:
					goto IL_0197;
				case 15:
					goto IL_013D;
				case 16:
					goto IL_02CB;
				case 17:
					goto IL_02CB;
				case 18:
					if (num >= 30)
					{
						num2 = 1;
						continue;
					}
					spr\u21F6.ᜪ[num] = sprᥓ.ᜀ(num << 11);
					spr\u21F6.ᜫ[num] = 5;
					num++;
					num2 = 11;
					continue;
				case 19:
					goto IL_01E1;
				}
				break;
				IL_013D:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0197:
					spr\u21F6.ᜪ = new short[30];
					spr\u21F6.ᜫ = new byte[30];
					num = 0;
					num2 = 6;
					continue;
				default:
					if (false)
					{
					}
					num2 = 8;
					continue;
				}
				IL_01BE:
				num2 = 13;
				continue;
				IL_01E1:
				num2 = 9;
				continue;
				IL_0204:
				num2 = 18;
				continue;
				IL_02CB:
				num2 = 0;
			}
		}
	}

	// Token: 0x0600440A RID: 17418 RVA: 0x0036734C File Offset: 0x0036634C
	internal spr\u21F6(Stream A_0, bool A_1, CompressionLevel A_2, bool A_3)
	{
		int num = 11;
		this.\u171A = new byte[65536];
		this.ᜟ = 1L;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\ue688ﺊ歷ﾎ\ue490\ue792요\ue396\ueb98ﺚﲜ\uf29e", num));
		}
		if (!A_0.CanWrite)
		{
			throw new ArgumentException(PdfNamedAction.b("욈ﺊ歷ﾎ\ue490\ue792떔\ue496\ued98\ue99a\uf89cﺞ철莢솤좦첨\ud8aa趬솮\udeb0잲閴쒶첸쮺춼킾돀럂\ue5c4냆믈ꋊ만ꛎ뿐듒ﯔ", num), PdfNamedAction.b("\ue688ﺊ歷ﾎ\ue490\ue792요\ue396\ueb98ﺚﲜ\uf29e", num));
		}
		this.ᜡ = new sprᨔ(this, 286, 257, 15);
		this.ᜢ = new sprᨔ(this, 30, 1, 15);
		this.ᜣ = new sprᨔ(this, 19, 4, 7);
		this.ᜦ = new short[16384];
		this.ᜥ = new byte[16384];
		this.\u1719 = A_0;
		this.ᜠ = A_2;
		this.\u171E = A_1;
		this.ᝀ = A_3;
		this.\u1736 = new byte[65536];
		this.ᜮ = new short[32768];
		this.ᜯ = new short[32768];
		this.\u1733 = (this.\u1734 = 1);
		this.\u173A = spr\u21F6.\u1713[(int)A_2];
		this.\u1738 = spr\u21F6.\u1714[(int)A_2];
		this.\u1739 = spr\u21F6.\u1715[(int)A_2];
		this.\u1737 = spr\u21F6.\u1716[(int)A_2];
		this.\u173B = spr\u21F6.\u1717[(int)A_2];
		if (!A_1)
		{
			this.ᜆ();
		}
	}

	// Token: 0x0600440B RID: 17419 RVA: 0x003674D4 File Offset: 0x003664D4
	public spr\u21F6(Stream A_0, bool A_1, bool A_2)
		: this(A_0, A_1, CompressionLevel.Normal, A_2)
	{
	}

	// Token: 0x0600440C RID: 17420 RVA: 0x003674EC File Offset: 0x003664EC
	internal spr\u21F6(Stream A_0, CompressionLevel A_1, bool A_2)
		: this(A_0, false, A_1, A_2)
	{
	}

	// Token: 0x0600440D RID: 17421 RVA: 0x00367504 File Offset: 0x00366504
	public spr\u21F6(Stream A_0, bool A_1)
		: this(A_0, false, CompressionLevel.Normal, A_1)
	{
	}

	// Token: 0x0600440E RID: 17422 RVA: 0x0036751C File Offset: 0x0036651C
	public void ᜂ(byte[] A_0, int A_1, int A_2, bool A_3)
	{
		int num = 8;
		int num2 = 1;
		for (;;)
		{
			int num3;
			switch (num2)
			{
			case 0:
				num2 = 6;
				continue;
			case 2:
				if (this.ᜋ())
				{
					num2 = 17;
					continue;
				}
				goto IL_0300;
			case 3:
				this.ᜌ();
				this.ᜏ();
				num2 = 23;
				continue;
			case 4:
				if (0 <= A_1)
				{
					num2 = 20;
					continue;
				}
				goto IL_01CB;
			case 5:
				if (this.ᝀ)
				{
					num2 = 15;
					continue;
				}
				goto IL_0194;
			case 6:
				if (A_3)
				{
					num2 = 3;
					continue;
				}
				goto IL_0194;
			case 7:
				if (this.ᜬ)
				{
					num2 = 11;
					continue;
				}
				spr\u20B3.ᜀ(ref this.ᜟ, this.\u173C, this.\u173E, A_2);
				num2 = 25;
				continue;
			case 8:
				num2 = 13;
				continue;
			case 9:
				this.ᜅ((int)(this.ᜟ >> 16));
				this.ᜅ((int)(this.ᜟ & 65535L));
				num2 = 21;
				continue;
			case 10:
				if (A_1 <= num3)
				{
					num2 = 8;
					continue;
				}
				goto IL_01CB;
			case 11:
				goto IL_02C7;
			case 12:
				return;
			case 13:
				if (num3 > A_0.Length)
				{
					num2 = 22;
					continue;
				}
				goto IL_0276;
			case 14:
				if (this.ᜈ())
				{
					num2 = 26;
					continue;
				}
				goto IL_0300;
			case 15:
				this.\u1719.Close();
				if (true)
				{
				}
				num2 = 24;
				continue;
			case 16:
				if (!this.ᜀ(A_3))
				{
					num2 = 0;
					continue;
				}
				goto IL_0194;
			case 17:
				return;
			case 18:
				goto IL_0093;
			case 19:
				if (A_2 == 0)
				{
					num2 = 12;
					continue;
				}
				num2 = 7;
				continue;
			case 20:
				num2 = 10;
				continue;
			case 21:
				goto IL_01DF;
			case 22:
				goto IL_012D;
			case 23:
				if (this.\u171E)
				{
					goto IL_01DF;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0276;
				default:
					if (false)
					{
					}
					num2 = 9;
					continue;
				}
				break;
			case 24:
				goto IL_0194;
			case 25:
				goto IL_0194;
			case 26:
				num2 = 2;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 18;
				continue;
			}
			num3 = A_1 + A_2;
			num2 = 4;
			continue;
			IL_0194:
			num2 = 14;
			continue;
			IL_01DF:
			this.ᜌ();
			this.ᜬ = true;
			num2 = 5;
			continue;
			IL_0276:
			this.\u173C = A_0;
			this.\u173E = A_1;
			this.\u173F = num3;
			num2 = 19;
			continue;
			IL_0300:
			this.ᜌ();
			num2 = 16;
		}
		IL_0093:
		throw new ArgumentNullException(PdfNamedAction.b("\ue285\ue987ﺉ\ued8b", num));
		IL_012D:
		IL_01CB:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("즅\uee87\uec89ﾋ\ueb8d\ue48f늑ﮓ\ue495뢗\uf699鍊\uf09d잟횡첣蚥솧\ud9a9貫잭\udeaf톱\udbb3쒵쪷\udfb9\udfbb쪽\ueebf", num));
		IL_02C7:
		throw new IOException(PdfNamedAction.b("햅ﲇ\uf889\ue98b\uef8dﶏ늑\ue393\uf795\ueb97몙ﾛ\uf29d쾟톡솣슥蚧", num));
	}

	// Token: 0x0600440F RID: 17423 RVA: 0x00367858 File Offset: 0x00366858
	public void ᜉ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				this.ᜬ = true;
				num = 10;
				continue;
			case 2:
				num = 8;
				continue;
			case 3:
				goto IL_0109;
			case 4:
				return;
			case 5:
				this.\u1719.Close();
				num = 11;
				continue;
			case 6:
				this.ᜅ((int)(this.ᜟ >> 16));
				this.ᜅ((int)(this.ᜟ & 65535L));
				if (true)
				{
				}
				num = 14;
				continue;
			case 7:
				this.ᜌ();
				this.ᜏ();
				num = 13;
				continue;
			case 8:
				if (this.ᜋ())
				{
					num = 1;
					continue;
				}
				goto IL_0098;
			case 9:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0109;
				default:
					if (false)
					{
					}
					if (!this.ᜀ(true))
					{
						num = 7;
						continue;
					}
					goto IL_0109;
				}
				break;
			case 10:
				if (this.ᝀ)
				{
					num = 5;
					continue;
				}
				return;
			case 11:
				return;
			case 12:
				if (this.ᜈ())
				{
					num = 2;
					continue;
				}
				goto IL_0098;
			case 13:
				if (!this.\u171E)
				{
					num = 6;
					continue;
				}
				goto IL_0085;
			case 14:
				goto IL_0085;
			}
			if (this.ᜬ)
			{
				num = 4;
				continue;
			}
			goto IL_0098;
			IL_0085:
			this.ᜌ();
			num = 3;
			continue;
			IL_0098:
			this.ᜌ();
			num = 9;
			continue;
			IL_0109:
			num = 12;
		}
	}

	// Token: 0x06004410 RID: 17424 RVA: 0x00367A18 File Offset: 0x00366A18
	public int ᜐ()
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
		return this.\u173D;
	}

	// Token: 0x06004411 RID: 17425 RVA: 0x00367A5C File Offset: 0x00366A5C
	private bool ᜈ()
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
		return this.\u173F == this.\u173E;
	}

	// Token: 0x06004412 RID: 17426 RVA: 0x00367AA8 File Offset: 0x00366AA8
	private bool ᜇ()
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
		return this.ᜤ >= 16384;
	}

	// Token: 0x06004413 RID: 17427 RVA: 0x00367AF4 File Offset: 0x00366AF4
	private void ᜆ()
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
		int num = 30720;
		num |= (int)((int)((this.ᜠ >> 2) & CompressionLevel.BelowNormal) << 6);
		num += 31 - num % 31;
		this.ᜅ(num);
	}

	// Token: 0x06004414 RID: 17428 RVA: 0x00367B58 File Offset: 0x00366B58
	private void ᜅ()
	{
		int num = 7;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				return;
			case 1:
				goto IL_00DC;
			case 2:
				if (this.\u173E >= this.\u173F)
				{
					num = 8;
					continue;
				}
				num2 = 65536 - this.\u1735 - this.\u1734;
				num = 1;
				continue;
			case 3:
				goto IL_0173;
			case 4:
				goto IL_008B;
			case 5:
				num2 = this.\u173F - this.\u173E;
				num = 3;
				continue;
			case 6:
				this.ᜄ();
				num = 4;
				continue;
			case 8:
				goto IL_014F;
			case 9:
				num = 2;
				continue;
			case 10:
				goto IL_008B;
			case 11:
				if (this.\u1735 < 262)
				{
					num = 9;
					continue;
				}
				goto IL_014F;
			case 12:
				if (this.\u1735 >= 3)
				{
					num = 13;
					continue;
				}
				return;
			case 13:
				this.ᜃ();
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00DC;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					num = 0;
					continue;
				}
				break;
			}
			if (this.\u1734 >= 65274)
			{
				num = 6;
				continue;
			}
			IL_008B:
			num = 11;
			continue;
			IL_00DC:
			if (num2 > this.\u173F - this.\u173E)
			{
				num = 5;
				continue;
			}
			goto IL_0173;
			IL_014F:
			num = 12;
			continue;
			IL_0173:
			Array.Copy(this.\u173C, this.\u173E, this.\u1736, this.\u1734 + this.\u1735, num2);
			this.\u173E += num2;
			this.\u173D += num2;
			this.\u1735 += num2;
			num = 10;
		}
	}

	// Token: 0x06004415 RID: 17429 RVA: 0x00367D54 File Offset: 0x00366D54
	private void ᜄ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				Array.Copy(this.\u1736, 32768, this.\u1736, 0, 32768);
				this.ᜰ -= 32768;
				this.\u1734 -= 32768;
				this.\u1733 -= 32768;
				int num = 0;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
					{
						int num3;
						if (num3 >= 32768)
						{
							num2 = 0;
							continue;
						}
						if (true)
						{
						}
						int num4 = (int)this.ᜯ[num3] & 65535;
						num2 = 7;
						continue;
					}
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0146;
						default:
						{
							if (false)
							{
							}
							int num3 = 0;
							num2 = 4;
							continue;
						}
						}
						break;
					case 3:
						goto IL_0146;
					case 4:
						goto IL_0191;
					case 5:
					{
						if (num >= 32768)
						{
							num2 = 2;
							continue;
						}
						int num5 = (int)this.ᜮ[num] & 65535;
						num2 = 6;
						continue;
					}
					case 6:
					{
						int num5;
						this.ᜮ[num] = (short)((num5 >= 32768) ? (num5 - 32768) : 0);
						num++;
						num2 = 8;
						continue;
					}
					case 7:
					{
						int num3;
						int num4;
						this.ᜯ[num3] = (short)((num4 >= 32768) ? (num4 - 32768) : 0);
						num3++;
						num2 = 9;
						continue;
					}
					case 8:
						goto IL_0146;
					case 9:
						goto IL_0191;
					}
					break;
					IL_0146:
					num2 = 5;
					continue;
					IL_0191:
					num2 = 1;
				}
			}
			return;
		}
	}

	// Token: 0x06004416 RID: 17430 RVA: 0x00367F30 File Offset: 0x00366F30
	private void ᜃ()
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
		this.ᜭ = ((int)this.\u1736[this.\u1734] << 5) ^ (int)this.\u1736[this.\u1734 + 1];
	}

	// Token: 0x06004417 RID: 17431 RVA: 0x00367F90 File Offset: 0x00366F90
	private int ᜂ()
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
		int num = ((this.ᜭ << 5) ^ (int)this.\u1736[this.\u1734 + 2]) & 32767;
		short num2 = (this.ᜯ[this.\u1734 & 32767] = this.ᜮ[num]);
		this.ᜮ[num] = (short)this.\u1734;
		this.ᜭ = num;
		return (int)num2 & 65535;
	}

	// Token: 0x06004418 RID: 17432 RVA: 0x00368024 File Offset: 0x00367024
	private bool ᜄ(int A_0)
	{
		switch (0)
		{
		default:
		{
			int num5;
			for (;;)
			{
				int num = this.\u1737;
				int num2 = this.\u1739;
				short[] array = this.ᜯ;
				int num3 = this.\u1734;
				int num4 = this.\u1734 + this.ᜱ;
				num5 = Math.Max(this.ᜱ, 2);
				int num6 = Math.Max(this.\u1734 - 32506, 0);
				int num7 = this.\u1734 + 258 - 1;
				byte b = this.\u1736[num4 - 1];
				byte b2 = this.\u1736[num4];
				int num8 = 18;
				for (;;)
				{
					switch (num8)
					{
					case 0:
						if (this.\u1736[A_0 + 1] == this.\u1736[num3 + 1])
						{
							num8 = 41;
							continue;
						}
						goto IL_0274;
					case 1:
						goto IL_03BA;
					case 2:
					{
						int num9;
						if (this.\u1736[++num3] == this.\u1736[++num9])
						{
							num8 = 31;
							continue;
						}
						goto IL_059E;
					}
					case 3:
						b = this.\u1736[num4 - 1];
						b2 = this.\u1736[num4];
						num8 = 34;
						continue;
					case 4:
					{
						int num9;
						if (this.\u1736[++num3] == this.\u1736[++num9])
						{
							num8 = 42;
							continue;
						}
						goto IL_059E;
					}
					case 5:
						goto IL_0369;
					case 6:
						num8 = 23;
						continue;
					case 7:
						num8 = 8;
						continue;
					case 8:
						if (--num == 0)
						{
							num8 = 19;
							continue;
						}
						goto IL_03BA;
					case 9:
						num8 = 11;
						continue;
					case 10:
						num >>= 2;
						num8 = 33;
						continue;
					case 11:
					{
						int num9;
						if (this.\u1736[++num3] == this.\u1736[++num9])
						{
							num8 = 35;
							continue;
						}
						goto IL_059E;
					}
					case 12:
						if (this.\u1736[A_0 + num5] == b2)
						{
							num8 = 29;
							continue;
						}
						goto IL_0274;
					case 13:
						if (this.\u1736[A_0] == this.\u1736[num3])
						{
							num8 = 14;
							continue;
						}
						goto IL_0274;
					case 14:
						num8 = 0;
						continue;
					case 15:
						this.ᜰ = A_0;
						num4 = num3;
						num5 = num3 - this.\u1734;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_058D;
						default:
							if (false)
							{
							}
							num8 = 26;
							continue;
						}
						break;
					case 16:
						num8 = 30;
						continue;
					case 17:
						num8 = 4;
						continue;
					case 18:
						if (num5 >= this.\u173A)
						{
							num8 = 10;
							continue;
						}
						goto IL_0575;
					case 19:
						goto IL_0364;
					case 20:
						num8 = 13;
						continue;
					case 21:
						if ((A_0 = (int)array[A_0 & 32767] & 65535) > num6)
						{
							if (true)
							{
							}
							num8 = 7;
							continue;
						}
						goto IL_05C3;
					case 22:
					{
						int num9;
						if (this.\u1736[++num3] == this.\u1736[++num9])
						{
							num8 = 17;
							continue;
						}
						goto IL_059E;
					}
					case 23:
					{
						int num9;
						if (this.\u1736[++num3] == this.\u1736[++num9])
						{
							num8 = 16;
							continue;
						}
						goto IL_059E;
					}
					case 24:
						if (num2 > this.\u1735)
						{
							goto IL_058D;
						}
						goto IL_03BA;
					case 25:
					{
						int num9;
						if (this.\u1736[++num3] == this.\u1736[++num9])
						{
							num8 = 27;
							continue;
						}
						goto IL_059E;
					}
					case 26:
						if (num5 < num2)
						{
							num8 = 3;
							continue;
						}
						goto IL_05C3;
					case 27:
						num8 = 22;
						continue;
					case 28:
						goto IL_059E;
					case 29:
						num8 = 38;
						continue;
					case 30:
						if (num3 >= num7)
						{
							num8 = 28;
							continue;
						}
						goto IL_0369;
					case 31:
						num8 = 39;
						continue;
					case 32:
					{
						int num9;
						if (this.\u1736[++num3] == this.\u1736[++num9])
						{
							num8 = 6;
							continue;
						}
						goto IL_059E;
					}
					case 33:
						goto IL_0575;
					case 34:
						goto IL_032A;
					case 35:
						num8 = 32;
						continue;
					case 36:
						if (num3 > num4)
						{
							num8 = 15;
							continue;
						}
						goto IL_032A;
					case 37:
						goto IL_0274;
					case 38:
						if (this.\u1736[A_0 + num5 - 1] == b)
						{
							num8 = 20;
							continue;
						}
						goto IL_0274;
					case 39:
					{
						int num9;
						if (this.\u1736[++num3] == this.\u1736[++num9])
						{
							num8 = 9;
							continue;
						}
						goto IL_059E;
					}
					case 40:
						num2 = this.\u1735;
						num8 = 1;
						continue;
					case 41:
					{
						int num9 = A_0 + 2;
						num3 += 2;
						num8 = 5;
						continue;
					}
					case 42:
						num8 = 2;
						continue;
					}
					break;
					IL_0274:
					num8 = 21;
					continue;
					IL_032A:
					num3 = this.\u1734;
					num8 = 37;
					continue;
					IL_0369:
					num8 = 25;
					continue;
					IL_03BA:
					num8 = 12;
					continue;
					IL_0575:
					num8 = 24;
					continue;
					IL_058D:
					num8 = 40;
					continue;
					IL_059E:
					num8 = 36;
				}
			}
			IL_0364:
			IL_05C3:
			this.ᜱ = Math.Min(num5, this.\u1735);
			return this.ᜱ >= 3;
		}
		}
	}

	// Token: 0x06004419 RID: 17433 RVA: 0x00368614 File Offset: 0x00367614
	private bool ᜂ(bool A_0, bool A_1)
	{
		int num = 5;
		int num2;
		bool flag;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (true)
				{
				}
				num2 = spr\u21F6.\u1718;
				flag = false;
				num = 1;
				continue;
			case 1:
				goto IL_00D4;
			case 2:
				return false;
			case 3:
				goto IL_005C;
			case 4:
				if (num2 > spr\u21F6.\u1718)
				{
					num = 0;
					continue;
				}
				goto IL_0117;
			case 6:
				num = 9;
				continue;
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00AA;
				default:
					if (false)
					{
					}
					num = 14;
					continue;
				}
				break;
			case 8:
				if (A_0)
				{
					num = 3;
					continue;
				}
				return true;
			case 9:
				if (this.\u1733 < 32768)
				{
					num = 7;
					continue;
				}
				goto IL_00F6;
			case 10:
				if (num2 < spr\u21F6.\u1718)
				{
					num = 6;
					continue;
				}
				goto IL_005C;
			case 11:
				goto IL_00F6;
			case 12:
				if (this.\u1735 == 0)
				{
					num = 2;
					continue;
				}
				goto IL_0166;
			case 13:
				num = 12;
				continue;
			case 14:
				goto IL_00AA;
			}
			if (!A_0)
			{
				num = 13;
				continue;
			}
			goto IL_0166;
			IL_005C:
			flag = A_1;
			num = 4;
			continue;
			IL_00AA:
			if (num2 < 32506)
			{
				num = 11;
				continue;
			}
			goto IL_005C;
			IL_00F6:
			num = 8;
			continue;
			IL_0166:
			this.\u1734 += this.\u1735;
			this.\u1735 = 0;
			num2 = this.\u1734 - this.\u1733;
			num = 10;
		}
		IL_00D4:
		IL_0117:
		this.ᜁ(this.\u1736, this.\u1733, num2, flag);
		this.\u1733 += num2;
		return !flag;
	}

	// Token: 0x0600441A RID: 17434 RVA: 0x003687E0 File Offset: 0x003677E0
	private bool ᜁ(bool A_0, bool A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 14;
			for (;;)
			{
				int num3;
				bool flag;
				switch (num)
				{
				case 0:
					return false;
				case 1:
					num = 5;
					continue;
				case 2:
					num = 8;
					continue;
				case 3:
					num = 10;
					continue;
				case 4:
					goto IL_026A;
				case 5:
				{
					int num2;
					if ((num2 = this.ᜂ()) != 0)
					{
						num = 38;
						continue;
					}
					goto IL_037D;
				}
				case 6:
					if (num3 <= 0)
					{
						num = 44;
						continue;
					}
					this.\u1734++;
					this.ᜂ();
					num = 22;
					continue;
				case 7:
					goto IL_0377;
				case 8:
					if (this.\u1735 >= 3)
					{
						num = 39;
						continue;
					}
					goto IL_032F;
				case 9:
					if (A_1)
					{
						num = 23;
						continue;
					}
					num = 7;
					continue;
				case 10:
				{
					int num2;
					if (this.ᜄ(num2))
					{
						num = 30;
						continue;
					}
					goto IL_037D;
				}
				case 11:
					if (!A_0)
					{
						num = 0;
						continue;
					}
					goto IL_055C;
				case 12:
					num = 9;
					continue;
				case 13:
					flag = this.\u1735 == 0;
					goto IL_04F5;
				case 15:
					if (this.\u1735 == 0)
					{
						num = 37;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_026A;
					default:
						if (false)
						{
						}
						num = 20;
						continue;
					}
					break;
				case 16:
					goto IL_03DB;
				case 17:
					num = 11;
					continue;
				case 18:
					if (!A_0)
					{
						num = 31;
						continue;
					}
					goto IL_026F;
				case 19:
					goto IL_05A8;
				case 20:
					if (this.\u1734 > 65274)
					{
						num = 35;
						continue;
					}
					goto IL_03DB;
				case 21:
				{
					int num2;
					if (this.\u1734 - num2 <= 32506)
					{
						num = 3;
						continue;
					}
					goto IL_037D;
				}
				case 22:
					goto IL_05A8;
				case 23:
					num = 25;
					continue;
				case 24:
					if (this.ᜀ(this.\u1734 - this.ᜰ, this.ᜱ))
					{
						num = 33;
						continue;
					}
					goto IL_0447;
				case 25:
					goto IL_015E;
				case 26:
					if (this.ᜇ())
					{
						num = 12;
						continue;
					}
					goto IL_055C;
				case 27:
					num = 18;
					continue;
				case 28:
					goto IL_0447;
				case 29:
					if (this.ᜱ <= this.\u1738)
					{
						num = 2;
						continue;
					}
					goto IL_032F;
				case 30:
					num = 24;
					continue;
				case 31:
					return true;
				case 32:
					if (this.\u1735 >= 2)
					{
						num = 36;
						continue;
					}
					goto IL_024F;
				case 33:
					num = 34;
					continue;
				case 34:
					if (A_1)
					{
						num = 46;
						continue;
					}
					num = 42;
					continue;
				case 35:
					this.ᜄ();
					num = 16;
					continue;
				case 36:
					this.ᜃ();
					num = 45;
					continue;
				case 37:
					goto IL_0292;
				case 38:
					num = 21;
					continue;
				case 39:
					num = 19;
					continue;
				case 40:
					goto IL_024F;
				case 41:
					if (this.\u1735 < 262)
					{
						num = 27;
						continue;
					}
					goto IL_026F;
				case 42:
					flag = false;
					goto IL_04F5;
				case 43:
					if (this.\u1735 >= 3)
					{
						num = 1;
						continue;
					}
					goto IL_037D;
				case 44:
					this.\u1734++;
					num = 40;
					continue;
				case 45:
					goto IL_024F;
				case 46:
					num = 13;
					continue;
				}
				if (this.\u1735 < 262)
				{
					num = 17;
					continue;
				}
				goto IL_055C;
				IL_024F:
				this.ᜱ = 2;
				if (true)
				{
				}
				num = 4;
				continue;
				IL_026F:
				num = 15;
				continue;
				IL_032F:
				this.\u1734 += this.ᜱ;
				num = 32;
				continue;
				IL_037D:
				this.ᜀ((int)(this.\u1736[this.\u1734] & byte.MaxValue));
				this.\u1734++;
				this.\u1735--;
				num = 26;
				continue;
				IL_03DB:
				num = 43;
				continue;
				IL_0447:
				this.\u1735 -= this.ᜱ;
				num = 29;
				continue;
				IL_04F5:
				bool flag2 = flag;
				this.ᜀ(this.\u1736, this.\u1733, this.\u1734 - this.\u1733, flag2);
				this.\u1733 = this.\u1734;
				num = 28;
				continue;
				IL_055C:
				num = 41;
				continue;
				IL_026A:
				goto IL_055C;
				IL_05A8:
				num3 = --this.ᜱ;
				num = 6;
			}
			IL_015E:
			bool flag3 = this.\u1735 == 0;
			IL_01DF:
			bool flag4 = flag3;
			this.ᜀ(this.\u1736, this.\u1733, this.\u1734 - this.\u1733, flag4);
			this.\u1733 = this.\u1734;
			return !flag4;
			IL_0292:
			this.ᜀ(this.\u1736, this.\u1733, this.\u1734 - this.\u1733, A_1);
			this.\u1733 = this.\u1734;
			return false;
			IL_0377:
			flag3 = false;
			goto IL_01DF;
		}
		}
	}

	// Token: 0x0600441B RID: 17435 RVA: 0x00368DCC File Offset: 0x00367DCC
	private bool ᜀ(bool A_0, bool A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 9;
			int num5;
			for (;;)
			{
				int num2;
				int num3;
				switch (num)
				{
				case 0:
					if (!A_0)
					{
						num = 40;
						continue;
					}
					goto IL_04FF;
				case 1:
					this.ᜀ(this.\u1734 - 1 - num2, num3);
					num3 -= 2;
					if (true)
					{
					}
					num = 44;
					continue;
				case 2:
					num = 3;
					continue;
				case 3:
					if (this.\u1735 == 0)
					{
						num = 7;
						continue;
					}
					goto IL_0128;
				case 4:
					goto IL_02FE;
				case 5:
					this.ᜄ();
					num = 37;
					continue;
				case 6:
					if (this.\u1735 >= 3)
					{
						num = 24;
						continue;
					}
					goto IL_052C;
				case 7:
					num = 4;
					continue;
				case 8:
				{
					int num4;
					if (this.ᜄ(num4))
					{
						num = 43;
						continue;
					}
					goto IL_052C;
				}
				case 10:
					if (this.ᜇ())
					{
						num = 25;
						continue;
					}
					goto IL_04FF;
				case 11:
					this.ᜂ();
					num = 54;
					continue;
				case 12:
					num = 50;
					continue;
				case 13:
					if (this.ᜱ <= 5)
					{
						num = 12;
						continue;
					}
					goto IL_052C;
				case 14:
					goto IL_02A5;
				case 15:
					goto IL_0134;
				case 16:
					if (this.ᜱ <= num3)
					{
						num = 1;
						continue;
					}
					goto IL_0570;
				case 17:
					return true;
				case 18:
					if (this.\u1734 >= 65274)
					{
						num = 5;
						continue;
					}
					goto IL_013A;
				case 19:
					goto IL_0285;
				case 20:
					if (!A_0)
					{
						num = 17;
						continue;
					}
					goto IL_01DC;
				case 21:
					if (num3 >= 3)
					{
						num = 47;
						continue;
					}
					goto IL_0570;
				case 22:
					if (this.\u1735 >= 3)
					{
						num = 11;
						continue;
					}
					goto IL_022E;
				case 23:
					this.ᜱ = 2;
					num = 51;
					continue;
				case 24:
				{
					int num4 = this.ᜂ();
					num = 48;
					continue;
				}
				case 25:
					num5 = this.\u1734 - this.\u1733;
					num = 32;
					continue;
				case 26:
					if (this.\u1734 - this.ᜰ > 4096)
					{
						num = 23;
						continue;
					}
					goto IL_052C;
				case 27:
					num = 41;
					continue;
				case 28:
					goto IL_03ED;
				case 29:
					if (A_1)
					{
						num = 2;
						continue;
					}
					goto IL_0128;
				case 30:
					if (this.\u1735 < 262)
					{
						num = 39;
						continue;
					}
					goto IL_01DC;
				case 31:
					if (--num3 <= 0)
					{
						num = 33;
						continue;
					}
					goto IL_0323;
				case 32:
					if (this.\u1732)
					{
						num = 53;
						continue;
					}
					goto IL_0285;
				case 33:
					this.\u1734++;
					this.\u1735--;
					this.\u1732 = false;
					this.ᜱ = 2;
					num = 52;
					continue;
				case 34:
					if (this.\u1732)
					{
						num = 56;
						continue;
					}
					goto IL_03ED;
				case 35:
					num = 55;
					continue;
				case 36:
					num = 26;
					continue;
				case 37:
					goto IL_013A;
				case 38:
					this.ᜀ((int)(this.\u1736[this.\u1734 - 1] & byte.MaxValue));
					num = 45;
					continue;
				case 39:
					num = 20;
					continue;
				case 40:
					return false;
				case 41:
				{
					int num4;
					if (this.\u1734 - num4 <= 32506)
					{
						num = 46;
						continue;
					}
					goto IL_052C;
				}
				case 42:
					if (this.\u1735 == 0)
					{
						num = 35;
						continue;
					}
					num = 18;
					continue;
				case 43:
					num = 13;
					continue;
				case 44:
					goto IL_0323;
				case 45:
					goto IL_03E8;
				case 46:
					num = 8;
					continue;
				case 47:
					num = 16;
					continue;
				case 48:
				{
					int num4;
					if (num4 != 0)
					{
						num = 27;
						continue;
					}
					goto IL_052C;
				}
				case 49:
					num = 0;
					continue;
				case 50:
					if (this.ᜱ == 3)
					{
						num = 36;
						continue;
					}
					goto IL_052C;
				case 51:
					goto IL_052C;
				case 52:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0128;
					default:
						if (false)
						{
						}
						goto IL_02A5;
					}
					break;
				case 53:
					num5--;
					num = 19;
					continue;
				case 54:
					goto IL_022E;
				case 55:
					if (this.\u1732)
					{
						num = 38;
						continue;
					}
					goto IL_0171;
				case 56:
					this.ᜀ((int)(this.\u1736[this.\u1734 - 1] & byte.MaxValue));
					num = 28;
					continue;
				}
				if (this.\u1735 < 262)
				{
					num = 49;
					continue;
				}
				goto IL_04FF;
				IL_0128:
				num = 15;
				continue;
				IL_013A:
				num2 = this.ᜰ;
				num3 = this.ᜱ;
				num = 6;
				continue;
				IL_01DC:
				num = 42;
				continue;
				IL_022E:
				num = 31;
				continue;
				IL_0285:
				num = 29;
				continue;
				IL_02A5:
				num = 10;
				continue;
				IL_0323:
				this.\u1734++;
				this.\u1735--;
				num = 22;
				continue;
				IL_03ED:
				this.\u1732 = true;
				this.\u1734++;
				this.\u1735--;
				num = 14;
				continue;
				IL_04FF:
				num = 30;
				continue;
				IL_052C:
				num = 21;
				continue;
				IL_0570:
				num = 34;
			}
			IL_0134:
			bool flag = false;
			goto IL_0598;
			IL_0171:
			this.\u1732 = false;
			this.ᜀ(this.\u1736, this.\u1733, this.\u1734 - this.\u1733, A_1);
			this.\u1733 = this.\u1734;
			return false;
			IL_02FE:
			flag = !this.\u1732;
			goto IL_0598;
			IL_03E8:
			goto IL_0171;
			IL_0598:
			bool flag2 = flag;
			this.ᜀ(this.\u1736, this.\u1733, num5, flag2);
			this.\u1733 += num5;
			return !flag2;
		}
		}
	}

	// Token: 0x0600441C RID: 17436 RVA: 0x003694A4 File Offset: 0x003684A4
	private bool ᜀ(bool A_0)
	{
		int num = 1;
		bool flag;
		for (;;)
		{
			for (;;)
			{
				if (true)
				{
				}
				this.ᜅ();
				int num2 = 9;
				for (;;)
				{
					bool flag2;
					int u173B;
					bool flag3;
					switch (num2)
					{
					case 0:
						if (this.ᜋ())
						{
							num2 = 13;
							continue;
						}
						return flag;
					case 1:
						flag2 = false;
						goto IL_013A;
					case 2:
						num2 = 8;
						continue;
					case 3:
						if (!flag)
						{
							num2 = 7;
							continue;
						}
						break;
					case 4:
						goto IL_00C0;
					case 5:
						num2 = 6;
						continue;
					case 6:
						flag2 = this.ᜈ();
						goto IL_013A;
					case 7:
						goto IL_0128;
					case 8:
						goto IL_0135;
					case 9:
						if (A_0)
						{
							num2 = 5;
							continue;
						}
						num2 = 1;
						continue;
					case 10:
						goto IL_00C0;
					case 11:
						switch (u173B)
						{
						case 0:
							flag = this.ᜂ(flag3, A_0);
							num2 = 4;
							continue;
						case 1:
							flag = this.ᜁ(flag3, A_0);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num2 = 10;
								continue;
							}
							break;
						case 2:
							flag = this.ᜀ(flag3, A_0);
							num2 = 12;
							continue;
						default:
							num2 = 2;
							continue;
						}
						break;
					case 12:
						goto IL_00C0;
					case 13:
						num2 = 3;
						continue;
					}
					break;
					IL_00C0:
					num2 = 0;
					continue;
					IL_013A:
					flag3 = flag2;
					u173B = this.\u173B;
					num2 = 11;
				}
			}
		}
		IL_0128:
		return flag;
		IL_0135:
		throw new InvalidOperationException(PdfNamedAction.b("\u0a7e\uef80\ue882\ueb84\ue886ﺈ\ue58a권\ue28e캐킒杖殺\ue998\ue99a\uf89c\uec9e튠쪢쪤즦\uefa8\udeaa쎬첮얰\udab2\udab4\ud9b6", num));
	}

	// Token: 0x0600441D RID: 17437 RVA: 0x00369644 File Offset: 0x00368644
	private void ᜁ()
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
		this.ᜤ = 0;
		this.ᜧ = 0;
		this.ᜡ.ᜂ();
		this.ᜢ.ᜂ();
		this.ᜣ.ᜂ();
	}

	// Token: 0x0600441E RID: 17438 RVA: 0x003696B0 File Offset: 0x003686B0
	private int ᜃ(int A_0)
	{
		int num = 3;
		int num2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_00AB;
			case 1:
				if (A_0 < 8)
				{
					num = 0;
					continue;
				}
				num2 += 4;
				A_0 >>= 1;
				num = 5;
				continue;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007F;
				default:
					goto IL_004E;
				}
				break;
			case 4:
				goto IL_007F;
			case 5:
				goto IL_0091;
			}
			if (A_0 == 255)
			{
				num = 2;
				continue;
			}
			num2 = 257;
			num = 4;
			continue;
			IL_0091:
			num = 1;
			continue;
			IL_007F:
			goto IL_0091;
		}
		IL_004E:
		if (true)
		{
		}
		if (false)
		{
		}
		return 285;
		IL_00AB:
		return num2 + A_0;
	}

	// Token: 0x0600441F RID: 17439 RVA: 0x00369770 File Offset: 0x00368770
	private int ᜂ(int A_0)
	{
		int num;
		for (;;)
		{
			IL_0018:
			num = 0;
			for (;;)
			{
				IL_001A:
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0024;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_001A;
						default:
							if (false)
							{
							}
							if (A_0 < 4)
							{
								num2 = 2;
								continue;
							}
							num += 2;
							A_0 >>= 1;
							num2 = 3;
							continue;
						}
						break;
					case 2:
						goto IL_005E;
					case 3:
						goto IL_0024;
					}
					goto IL_0018;
					IL_0024:
					num2 = 1;
				}
			}
		}
		IL_005E:
		if (true)
		{
		}
		return num + A_0;
	}

	// Token: 0x06004420 RID: 17440 RVA: 0x003697FC File Offset: 0x003687FC
	private void ᜁ(int A_0)
	{
		for (;;)
		{
			IL_0018:
			if (true)
			{
			}
			this.ᜣ.ᜅ();
			this.ᜡ.ᜅ();
			this.ᜢ.ᜅ();
			this.ᜁ(this.ᜡ.ᜆ() - 257, 5);
			this.ᜁ(this.ᜢ.ᜆ() - 1, 5);
			this.ᜁ(A_0 - 4, 4);
			int num = 0;
			for (;;)
			{
				IL_0079:
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00C3;
					case 1:
						goto IL_0083;
					case 2:
						goto IL_0083;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0079;
						}
						if (false)
						{
						}
						if (num >= A_0)
						{
							num2 = 0;
							continue;
						}
						this.ᜁ((int)this.ᜣ.ᜃ()[sprᥓ.ᜁ[num]], 3);
						num++;
						num2 = 2;
						continue;
					}
					goto IL_0018;
					IL_0083:
					num2 = 3;
				}
			}
		}
		IL_00C3:
		this.ᜡ.ᜀ(this.ᜣ);
		this.ᜢ.ᜀ(this.ᜣ);
	}

	// Token: 0x06004421 RID: 17441 RVA: 0x0036991C File Offset: 0x0036891C
	private void ᜀ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 0;
				int num2 = 14;
				for (;;)
				{
					int num3;
					int num4;
					int num5;
					switch (num2)
					{
					case 0:
						if (num3-- != 0)
						{
							if (true)
							{
							}
							num2 = 2;
							continue;
						}
						this.ᜡ.ᜀ(num4);
						num2 = 13;
						continue;
					case 1:
						this.ᜁ(num3 & ((1 << num5) - 1), num5);
						num2 = 12;
						continue;
					case 2:
					{
						int num6 = this.ᜃ(num4);
						this.ᜡ.ᜀ(num6);
						num5 = (num6 - 261) / 4;
						num2 = 7;
						continue;
					}
					case 3:
						goto IL_01A4;
					case 4:
						if (num5 <= 5)
						{
							num2 = 5;
							continue;
						}
						goto IL_007D;
					case 5:
						goto IL_020E;
					case 6:
						num2 = 4;
						continue;
					case 7:
						if (num5 > 0)
						{
							num2 = 6;
							continue;
						}
						goto IL_007D;
					case 8:
						if (num >= this.ᜤ)
						{
							num2 = 9;
							continue;
						}
						num4 = (int)(this.ᜥ[num] & byte.MaxValue);
						num3 = (int)this.ᜦ[num];
						num2 = 0;
						continue;
					case 9:
						goto IL_01C8;
					case 10:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_020E;
						default:
							if (false)
							{
							}
							if (num5 > 0)
							{
								num2 = 1;
								continue;
							}
							goto IL_011D;
						}
						break;
					case 11:
						goto IL_007D;
					case 12:
						goto IL_011D;
					case 13:
						goto IL_011D;
					case 14:
						goto IL_01A4;
					}
					break;
					IL_007D:
					int num7 = this.ᜂ(num3);
					this.ᜢ.ᜀ(num7);
					num5 = num7 / 2 - 1;
					num2 = 10;
					continue;
					IL_011D:
					num++;
					num2 = 3;
					continue;
					IL_01A4:
					num2 = 8;
					continue;
					IL_020E:
					this.ᜁ(num4 & ((1 << num5) - 1), num5);
					num2 = 11;
				}
			}
			IL_01C8:
			this.ᜡ.ᜀ(256);
			return;
		}
	}

	// Token: 0x06004422 RID: 17442 RVA: 0x00369B4C File Offset: 0x00368B4C
	private void ᜁ(byte[] A_0, int A_1, int A_2, bool A_3)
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
		this.ᜁ(A_3 ? 1 : 0, 3);
		this.ᜏ();
		this.ᜈ(A_2);
		this.ᜈ(~A_2);
		this.ᜀ(A_0, A_1, A_2);
		this.ᜁ();
	}

	// Token: 0x06004423 RID: 17443 RVA: 0x00369BC0 File Offset: 0x00368BC0
	private void ᜀ(byte[] A_0, int A_1, int A_2, bool A_3)
	{
		switch (0)
		{
		default:
		{
			int num2;
			for (;;)
			{
				short[] array = this.ᜡ.ᜀ();
				int num = 256;
				array[num] += 1;
				this.ᜡ.ᜁ();
				this.ᜢ.ᜁ();
				this.ᜡ.ᜁ(this.ᜣ);
				this.ᜢ.ᜁ(this.ᜣ);
				this.ᜣ.ᜁ();
				num2 = 4;
				int num3 = 18;
				if (true)
				{
				}
				int num4 = 16;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						goto IL_0154;
					case 1:
					{
						int num5 = 14 + num2 * 3 + this.ᜣ.ᜄ() + this.ᜡ.ᜄ() + this.ᜢ.ᜄ() + this.ᜧ;
						int num6 = this.ᜧ;
						int num7 = 0;
						num4 = 24;
						continue;
					}
					case 2:
						if (A_1 >= 0)
						{
							num4 = 6;
							continue;
						}
						goto IL_0302;
					case 3:
						if (num3 <= num2)
						{
							num4 = 1;
							continue;
						}
						num4 = 8;
						continue;
					case 4:
					{
						int num5;
						if (A_2 + 4 < num5 >> 3)
						{
							num4 = 17;
							continue;
						}
						goto IL_0302;
					}
					case 5:
						num4 = 22;
						continue;
					case 6:
						num4 = 4;
						continue;
					case 7:
						goto IL_029A;
					case 8:
						if (this.ᜣ.ᜃ()[sprᥓ.ᜁ[num3]] > 0)
						{
							num4 = 13;
							continue;
						}
						goto IL_0142;
					case 9:
					{
						int num7;
						if (num7 >= 286)
						{
							num4 = 23;
							continue;
						}
						int num6;
						num6 += (int)(this.ᜡ.ᜀ()[num7] * (short)spr\u21F6.ᜩ[num7]);
						num7++;
						num4 = 15;
						continue;
					}
					case 10:
					{
						int num5;
						int num6;
						if (num5 == num6)
						{
							num4 = 5;
							continue;
						}
						num4 = 11;
						continue;
					}
					case 11:
						goto IL_038E;
					case 12:
					{
						int num6;
						int num5 = num6;
						goto IL_028C;
					}
					case 13:
						num2 = num3 + 1;
						num4 = 14;
						continue;
					case 14:
						goto IL_0142;
					case 15:
						goto IL_01EA;
					case 16:
						goto IL_0154;
					case 17:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_028C;
						default:
							goto IL_02EE;
						}
						break;
					case 18:
						goto IL_024C;
					case 19:
					{
						int num5;
						int num6;
						if (num5 >= num6)
						{
							num4 = 12;
							continue;
						}
						goto IL_029A;
					}
					case 20:
						goto IL_024C;
					case 21:
						num4 = 19;
						continue;
					case 22:
						goto IL_032C;
					case 23:
					{
						int num8 = 0;
						num4 = 18;
						continue;
					}
					case 24:
						goto IL_01EA;
					case 25:
					{
						int num8;
						if (num8 >= 30)
						{
							num4 = 21;
							continue;
						}
						int num6;
						num6 += (int)(this.ᜢ.ᜀ()[num8] * (short)spr\u21F6.ᜫ[num8]);
						num8++;
						num4 = 20;
						continue;
					}
					}
					break;
					IL_0142:
					num3--;
					num4 = 0;
					continue;
					IL_0154:
					num4 = 3;
					continue;
					IL_01EA:
					num4 = 9;
					continue;
					IL_024C:
					num4 = 25;
					continue;
					IL_028C:
					num4 = 7;
					continue;
					IL_029A:
					num4 = 2;
					continue;
					IL_0302:
					num4 = 10;
				}
			}
			IL_02EE:
			if (false)
			{
			}
			this.ᜁ(A_0, A_1, A_2, A_3);
			return;
			IL_032C:
			this.ᜁ(2 + (A_3 ? 1 : 0), 3);
			this.ᜡ.ᜀ(spr\u21F6.ᜨ, spr\u21F6.ᜩ);
			this.ᜢ.ᜀ(spr\u21F6.ᜪ, spr\u21F6.ᜫ);
			this.ᜀ();
			this.ᜁ();
			return;
			IL_038E:
			this.ᜁ(4 + (A_3 ? 1 : 0), 3);
			this.ᜁ(num2);
			this.ᜀ();
			this.ᜁ();
			return;
		}
		}
	}

	// Token: 0x06004424 RID: 17444 RVA: 0x00369F84 File Offset: 0x00368F84
	private bool ᜀ(int A_0)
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
		this.ᜦ[this.ᜤ] = 0;
		this.ᜥ[this.ᜤ++] = (byte)A_0;
		short[] array = this.ᜡ.ᜀ();
		array[A_0] += 1;
		return this.ᜇ();
	}

	// Token: 0x06004425 RID: 17445 RVA: 0x0036A00C File Offset: 0x0036900C
	private bool ᜀ(int A_0, int A_1)
	{
		for (;;)
		{
			this.ᜦ[this.ᜤ] = (short)A_0;
			this.ᜥ[this.ᜤ++] = (byte)(A_1 - 3);
			int num = this.ᜃ(A_1 - 3);
			short[] array = this.ᜡ.ᜀ();
			int num2 = num;
			array[num2] += 1;
			int num3 = 7;
			for (;;)
			{
				int num4;
				switch (num3)
				{
				case 0:
					if (num < 285)
					{
						num3 = 6;
						continue;
					}
					goto IL_009F;
				case 1:
					num3 = 0;
					continue;
				case 2:
					this.ᜧ += num4 / 2 - 1;
					num3 = 5;
					continue;
				case 3:
					goto IL_009F;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009F;
					default:
						if (false)
						{
						}
						if (num4 >= 4)
						{
							num3 = 2;
							continue;
						}
						goto IL_0175;
					}
					break;
				case 5:
					goto IL_0173;
				case 6:
					this.ᜧ += (num - 261) / 4;
					num3 = 3;
					continue;
				case 7:
					if (num >= 265)
					{
						num3 = 1;
						continue;
					}
					goto IL_009F;
				}
				break;
				IL_009F:
				num4 = this.ᜂ(A_0 - 1);
				short[] array2 = this.ᜢ.ᜀ();
				int num5 = num4;
				array2[num5] += 1;
				num3 = 4;
			}
		}
		IL_0173:
		IL_0175:
		if (true)
		{
		}
		return this.ᜇ();
	}

	// Token: 0x06004426 RID: 17446 RVA: 0x0036A19C File Offset: 0x0036919C
	internal void ᜇ(int A_0)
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
		this.\u171A[this.\u171B++] = (byte)A_0;
	}

	// Token: 0x06004427 RID: 17447 RVA: 0x0036A1F4 File Offset: 0x003691F4
	internal void ᜈ(int A_0)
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
		this.\u171A[this.\u171B++] = (byte)A_0;
		this.\u171A[this.\u171B++] = (byte)(A_0 >> 8);
	}

	// Token: 0x06004428 RID: 17448 RVA: 0x0036A268 File Offset: 0x00369268
	internal void ᜆ(int A_0)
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
		this.\u171A[this.\u171B++] = (byte)A_0;
		this.\u171A[this.\u171B++] = (byte)(A_0 >> 8);
		this.\u171A[this.\u171B++] = (byte)(A_0 >> 16);
		this.\u171A[this.\u171B++] = (byte)(A_0 >> 24);
	}

	// Token: 0x06004429 RID: 17449 RVA: 0x0036A314 File Offset: 0x00369314
	internal void ᜀ(byte[] A_0, int A_1, int A_2)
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
		Array.Copy(A_0, A_1, this.\u171A, this.\u171B, A_2);
		this.\u171B += A_2;
	}

	// Token: 0x0600442A RID: 17450 RVA: 0x0036A374 File Offset: 0x00369374
	internal int ᜊ()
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
		return this.\u171D;
	}

	// Token: 0x0600442B RID: 17451 RVA: 0x0036A3B8 File Offset: 0x003693B8
	internal void ᜏ()
	{
		int num = 4;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			case 1:
				goto IL_0032;
			default:
				goto IL_0032;
			}
			IL_0052:
			if (this.\u171D > 0)
			{
				num = 0;
				continue;
			}
			break;
			IL_0032:
			if (false)
			{
			}
			switch (num)
			{
			case 0:
				this.\u171A[this.\u171B++] = (byte)this.\u171C;
				num = 3;
				continue;
			case 1:
				this.\u171A[this.\u171B++] = (byte)(this.\u171C >> 8);
				num = 2;
				continue;
			case 2:
				goto IL_008E;
			case 3:
				if (this.\u171D > 8)
				{
					num = 1;
					continue;
				}
				goto IL_00D0;
			case 4:
				if (true)
				{
				}
				break;
			}
			goto IL_0052;
		}
		IL_008E:
		IL_00D0:
		this.\u171C = 0U;
		this.\u171D = 0;
	}

	// Token: 0x0600442C RID: 17452 RVA: 0x0036A4A4 File Offset: 0x003694A4
	internal void ᜁ(int A_0, int A_1)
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
		this.\u171C |= (uint)((uint)A_0 << this.\u171D);
		this.\u171D += A_1;
		this.ᜍ();
	}

	// Token: 0x0600442D RID: 17453 RVA: 0x0036A50C File Offset: 0x0036950C
	internal void ᜅ(int A_0)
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
		this.\u171A[this.\u171B++] = (byte)(A_0 >> 8);
		this.\u171A[this.\u171B++] = (byte)A_0;
	}

	// Token: 0x0600442E RID: 17454 RVA: 0x0036A580 File Offset: 0x00369580
	internal bool ᜋ()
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
		return this.\u171B == 0;
	}

	// Token: 0x0600442F RID: 17455 RVA: 0x0036A5C4 File Offset: 0x003695C4
	internal void ᜌ()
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
		this.ᜍ();
		this.\u1719.Write(this.\u171A, 0, this.\u171B);
		this.\u171B = 0;
		this.\u1719.Flush();
	}

	// Token: 0x06004430 RID: 17456 RVA: 0x0036A630 File Offset: 0x00369630
	internal int ᜍ()
	{
		int num;
		for (;;)
		{
			IL_0020:
			if (true)
			{
			}
			num = 0;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00D6:
				num2 = 4;
				break;
			default:
				if (false)
				{
				}
				num2 = 3;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.\u171D >= 8)
					{
						num2 = 2;
						continue;
					}
					return num;
				case 1:
					if (this.\u171B >= 65536)
					{
						num2 = 5;
						continue;
					}
					goto IL_0097;
				case 2:
					num2 = 1;
					continue;
				case 3:
					goto IL_0079;
				case 4:
					goto IL_0079;
				case 5:
					return num;
				}
				goto IL_0020;
				IL_0079:
				num2 = 0;
			}
			IL_0097:
			this.\u171A[this.\u171B++] = (byte)this.\u171C;
			this.\u171C >>= 8;
			this.\u171D -= 8;
			num++;
			goto IL_00D6;
		}
		return num;
	}

	// Token: 0x06004431 RID: 17457 RVA: 0x0036A724 File Offset: 0x00369724
	internal byte[] ᜎ()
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
		byte[] array = new byte[this.\u171B];
		Array.Copy(this.\u171A, 0, array, 0, array.Length);
		this.\u171B = 0;
		return array;
	}

	// Token: 0x040030ED RID: 12525
	private const int ᜀ = 30720;

	// Token: 0x040030EE RID: 12526
	private const int ᜁ = 8;

	// Token: 0x040030EF RID: 12527
	private const int ᜂ = 65536;

	// Token: 0x040030F0 RID: 12528
	private const int ᜃ = 16384;

	// Token: 0x040030F1 RID: 12529
	private const int ᜄ = 286;

	// Token: 0x040030F2 RID: 12530
	private const int ᜅ = 30;

	// Token: 0x040030F3 RID: 12531
	private const int ᜆ = 19;

	// Token: 0x040030F4 RID: 12532
	private const int ᜇ = 256;

	// Token: 0x040030F5 RID: 12533
	private const int ᜈ = 4096;

	// Token: 0x040030F6 RID: 12534
	private const int ᜉ = 32768;

	// Token: 0x040030F7 RID: 12535
	public const int ᜊ = 32767;

	// Token: 0x040030F8 RID: 12536
	public const int ᜋ = 15;

	// Token: 0x040030F9 RID: 12537
	public const int ᜌ = 32768;

	// Token: 0x040030FA RID: 12538
	public const int ᜍ = 32767;

	// Token: 0x040030FB RID: 12539
	public const int ᜎ = 258;

	// Token: 0x040030FC RID: 12540
	public const int ᜏ = 3;

	// Token: 0x040030FD RID: 12541
	public const int ᜐ = 5;

	// Token: 0x040030FE RID: 12542
	public const int ᜑ = 262;

	// Token: 0x040030FF RID: 12543
	public const int \u1712 = 32506;

	// Token: 0x04003100 RID: 12544
	public static int[] \u1713;

	// Token: 0x04003101 RID: 12545
	public static int[] \u1714;

	// Token: 0x04003102 RID: 12546
	public static int[] \u1715;

	// Token: 0x04003103 RID: 12547
	public static int[] \u1716;

	// Token: 0x04003104 RID: 12548
	public static int[] \u1717;

	// Token: 0x04003105 RID: 12549
	public static int \u1718;

	// Token: 0x04003106 RID: 12550
	private Stream \u1719;

	// Token: 0x04003107 RID: 12551
	private byte[] \u171A;

	// Token: 0x04003108 RID: 12552
	private int \u171B;

	// Token: 0x04003109 RID: 12553
	private uint \u171C;

	// Token: 0x0400310A RID: 12554
	private int \u171D;

	// Token: 0x0400310B RID: 12555
	private bool \u171E;

	// Token: 0x0400310C RID: 12556
	private long ᜟ;

	// Token: 0x0400310D RID: 12557
	private CompressionLevel ᜠ;

	// Token: 0x0400310E RID: 12558
	private sprᨔ ᜡ;

	// Token: 0x0400310F RID: 12559
	private sprᨔ ᜢ;

	// Token: 0x04003110 RID: 12560
	private sprᨔ ᜣ;

	// Token: 0x04003111 RID: 12561
	private int ᜤ;

	// Token: 0x04003112 RID: 12562
	private byte[] ᜥ;

	// Token: 0x04003113 RID: 12563
	private short[] ᜦ;

	// Token: 0x04003114 RID: 12564
	private int ᜧ;

	// Token: 0x04003115 RID: 12565
	private static short[] ᜨ;

	// Token: 0x04003116 RID: 12566
	private static byte[] ᜩ;

	// Token: 0x04003117 RID: 12567
	private static short[] ᜪ;

	// Token: 0x04003118 RID: 12568
	private static byte[] ᜫ;

	// Token: 0x04003119 RID: 12569
	private bool ᜬ;

	// Token: 0x0400311A RID: 12570
	private int ᜭ;

	// Token: 0x0400311B RID: 12571
	private short[] ᜮ;

	// Token: 0x0400311C RID: 12572
	private short[] ᜯ;

	// Token: 0x0400311D RID: 12573
	private int ᜰ;

	// Token: 0x0400311E RID: 12574
	private int ᜱ;

	// Token: 0x0400311F RID: 12575
	private bool \u1732;

	// Token: 0x04003120 RID: 12576
	private int \u1733;

	// Token: 0x04003121 RID: 12577
	private int \u1734;

	// Token: 0x04003122 RID: 12578
	private int \u1735;

	// Token: 0x04003123 RID: 12579
	private byte[] \u1736;

	// Token: 0x04003124 RID: 12580
	private int \u1737;

	// Token: 0x04003125 RID: 12581
	private int \u1738;

	// Token: 0x04003126 RID: 12582
	private int \u1739;

	// Token: 0x04003127 RID: 12583
	private int \u173A;

	// Token: 0x04003128 RID: 12584
	private int \u173B;

	// Token: 0x04003129 RID: 12585
	private byte[] \u173C;

	// Token: 0x0400312A RID: 12586
	private int \u173D;

	// Token: 0x0400312B RID: 12587
	private int \u173E;

	// Token: 0x0400312C RID: 12588
	private int \u173F;

	// Token: 0x0400312D RID: 12589
	private bool ᝀ;

	// Token: 0x020008A1 RID: 2209
	private enum BlockType
	{
		// Token: 0x0400312F RID: 12591
		Stored,
		// Token: 0x04003130 RID: 12592
		FixedHuffmanCodes,
		// Token: 0x04003131 RID: 12593
		DynamicHuffmanCodes
	}
}
