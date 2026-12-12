using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Tiff.Enums;
using Spire.Pdf.General.Render.Decode.Tiff.Internal;

// Token: 0x020003DB RID: 987
internal class sprὋ : IDisposable
{
	// Token: 0x06001769 RID: 5993 RVA: 0x00119964 File Offset: 0x00118964
	private void ᜋ(int A_0)
	{
		for (;;)
		{
			this.\u1737 = sprὋ.\u1713;
			if (A_0 == 19789)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_005B;
			}
		}
		if (true)
		{
		}
		this.\u1736 = sprὋ.\u1714;
		this.ᜡ |= TiffFlags.SWAB;
		return;
		IL_005B:
		if (false)
		{
		}
		this.\u1736 = sprὋ.\u1715;
	}

	// Token: 0x0600176A RID: 5994 RVA: 0x001199E0 File Offset: 0x001189E0
	private static int ᜀ(string A_0, string A_1, out FileMode A_2, out FileAccess A_3)
	{
		int num = 3;
		int num2;
		for (;;)
		{
			A_2 = (FileMode)0;
			A_3 = (FileAccess)0;
			num2 = -1;
			int num3 = 11;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					return num2;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0174;
					default:
						if (false)
						{
						}
						num3 = 14;
						continue;
					}
					break;
				case 2:
					if (A_0[1] == '+')
					{
						num3 = 15;
						continue;
					}
					return num2;
				case 3:
					num3 = 13;
					continue;
				case 4:
					return num2;
				case 5:
					num3 = 7;
					continue;
				case 6:
					return num2;
				case 7:
					goto IL_0174;
				case 8:
					if (A_0.Length > 1)
					{
						num3 = 16;
						continue;
					}
					return num2;
				case 9:
					return num2;
				case 10:
					return num2;
				case 11:
				{
					if (A_0.Length == 0)
					{
						num3 = 9;
						continue;
					}
					char c = A_0[0];
					num3 = 12;
					continue;
				}
				case 12:
				{
					char c;
					if (c != 'a')
					{
						num3 = 3;
						continue;
					}
					A_2 = FileMode.Open;
					A_3 = FileAccess.ReadWrite;
					num2 = 258;
					num3 = 6;
					continue;
				}
				case 13:
				{
					char c;
					if (c != 'r')
					{
						num3 = 1;
						continue;
					}
					A_2 = FileMode.Open;
					A_3 = FileAccess.Read;
					num2 = 0;
					num3 = 8;
					continue;
				}
				case 14:
				{
					char c;
					if (c != 'w')
					{
						num3 = 5;
						continue;
					}
					A_2 = FileMode.Create;
					A_3 = FileAccess.ReadWrite;
					num2 = 770;
					num3 = 0;
					continue;
				}
				case 15:
					A_3 = FileAccess.ReadWrite;
					num2 = 2;
					num3 = 10;
					continue;
				case 16:
					if (true)
					{
					}
					num3 = 2;
					continue;
				}
				break;
				IL_0174:
				sprὋ.ᜁ(null, 0, A_1, PdfNamedAction.b("ꎀ\uf882떄惘ꮈ놊권춎\uf090\uf792떔殺\uf698ﾚ\uf89c", num), new object[] { A_0 });
				num3 = 4;
			}
		}
		return num2;
	}

	// Token: 0x0600176B RID: 5995 RVA: 0x00119BEC File Offset: 0x00118BEC
	private int ᜇ(spr\u242F A_0)
	{
		int num;
		for (;;)
		{
			num = (int)A_0.ᜂ;
			if (this.\u1735.ᜄ == 19789)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0057;
			}
		}
		return (int)((A_0.ᜄ >> this.\u1736[num]) & this.\u1737[num]);
		IL_0057:
		if (true)
		{
		}
		if (false)
		{
		}
		return (int)(A_0.ᜄ & this.\u1737[num]);
	}

	// Token: 0x0600176C RID: 5996 RVA: 0x00119C70 File Offset: 0x00118C70
	private bool ᜂ(spr\u23C0 A_0)
	{
		int num = 8;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 9;
				continue;
			case 1:
				goto IL_0089;
			case 2:
				if (A_0.ᜢ[0] == 0U)
				{
					num = 4;
					continue;
				}
				return true;
			case 3:
				num = 2;
				continue;
			case 4:
				goto IL_00AB;
			case 5:
				num = 10;
				continue;
			case 6:
				goto IL_008B;
			case 7:
				if (this.ᜠ == 0)
				{
					num = 0;
					continue;
				}
				return false;
			case 9:
				if (A_0.ᜊ == Compression.NONE)
				{
					goto IL_0081;
				}
				return false;
			case 10:
				if ((ulong)A_0.ᜣ[0] <= (ulong)(this.ᜇ() - (long)((ulong)A_0.ᜢ[0])))
				{
					num = 6;
					continue;
				}
				return true;
			case 11:
				if (A_0.ᜊ == Compression.NONE)
				{
					num = 5;
					continue;
				}
				goto IL_008B;
			}
			if (A_0.ᜣ[0] != 0U)
			{
				goto IL_00AB;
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
				num = 3;
				continue;
			}
			IL_0081:
			num = 1;
			continue;
			IL_008B:
			num = 7;
			continue;
			IL_00AB:
			num = 11;
		}
		IL_0089:
		if (true)
		{
		}
		return (ulong)A_0.ᜣ[0] < (ulong)((long)(this.ᜮ() * A_0.ᜂ));
	}

	// Token: 0x0600176D RID: 5997 RVA: 0x00119DD0 File Offset: 0x00118DD0
	private static int ᜊ(int A_0)
	{
		while ((A_0 & 7) == 0)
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
				return A_0 >> 3;
			}
		}
		return (A_0 >> 3) + 1;
	}

	// Token: 0x0600176E RID: 5998 RVA: 0x00119E1C File Offset: 0x00118E1C
	private bool ᜁ(spr\u242F[] A_0, short A_1)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			short num6;
			for (;;)
			{
				this.ᜣ.ᜣ = new uint[this.ᜣ.ᜡ];
				int num2 = 20;
				for (;;)
				{
					int num7;
					switch (num2)
					{
					case 0:
					{
						long num4;
						long num3 = num4 - num3;
						num2 = 27;
						continue;
					}
					case 1:
						goto IL_04C1;
					case 2:
					{
						int num5;
						if (num5 == 0)
						{
							num2 = 33;
							continue;
						}
						num5 *= A_0[(int)num6].ᜃ;
						num2 = 18;
						continue;
					}
					case 3:
						goto IL_020E;
					case 4:
					{
						long num4;
						this.ᜣ.ᜣ[num7] = (uint)(num4 - (long)((ulong)this.ᜣ.ᜢ[num7]));
						goto IL_013F;
					}
					case 5:
						goto IL_0363;
					case 6:
						goto IL_01DF;
					case 7:
					{
						long num3 = (long)(10 + A_1 * 12 + 4);
						long num4 = this.ᜇ();
						num6 = 0;
						num2 = 9;
						continue;
					}
					case 8:
					{
						int num8;
						if (num8 >= this.ᜣ.ᜡ)
						{
							num2 = 12;
							continue;
						}
						int num9;
						this.ᜣ.ᜣ[num8] = (uint)num9;
						num8++;
						num2 = 6;
						continue;
					}
					case 9:
						goto IL_0363;
					case 10:
					{
						if (this.ᜧ())
						{
							num2 = 11;
							continue;
						}
						int num10 = this.ᜮ();
						int num11 = this.ᜣ.ᜂ / this.ᜣ.ᜠ;
						int num12 = 0;
						num2 = 25;
						continue;
					}
					case 11:
					{
						int num9 = this.ᜋ();
						int num8 = 0;
						num2 = 32;
						continue;
					}
					case 12:
						num2 = 3;
						continue;
					case 13:
					{
						long num3;
						int num5;
						num3 += (long)num5;
						num2 = 16;
						continue;
					}
					case 14:
						num7--;
						if (true)
						{
						}
						num2 = 23;
						continue;
					case 15:
						goto IL_02AF;
					case 16:
						goto IL_0299;
					case 17:
						this.ᜣ.ᜐ = this.ᜣ.ᜂ;
						num2 = 21;
						continue;
					case 18:
					{
						int num5;
						if (num5 > 4)
						{
							num2 = 13;
							continue;
						}
						goto IL_0299;
					}
					case 19:
					{
						int num12;
						if (num12 < this.ᜣ.ᜡ)
						{
							int num10;
							int num11;
							this.ᜣ.ᜣ[num12] = (uint)(num10 * num11);
							num12++;
							num2 = 15;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_013F;
						default:
							if (false)
							{
							}
							num2 = 22;
							continue;
						}
						break;
					}
					case 20:
						if (this.ᜣ.ᜊ != Compression.NONE)
						{
							num2 = 7;
							continue;
						}
						num2 = 10;
						continue;
					case 21:
						goto IL_031C;
					case 22:
						goto IL_020E;
					case 23:
					{
						long num4;
						if ((ulong)(this.ᜣ.ᜢ[num7] + this.ᜣ.ᜣ[num7]) > (ulong)num4)
						{
							num2 = 4;
							continue;
						}
						goto IL_020E;
					}
					case 24:
					{
						if (num6 >= A_1)
						{
							num2 = 0;
							continue;
						}
						int num5 = sprὋ.ᜁ(A_0[(int)num6].ᜂ);
						num2 = 2;
						continue;
					}
					case 25:
						goto IL_02AF;
					case 26:
						goto IL_045A;
					case 27:
						if (this.ᜣ.\u1718 == PlanarConfig.SEPARATE)
						{
							num2 = 28;
							continue;
						}
						goto IL_045A;
					case 28:
					{
						long num3;
						num3 /= (long)this.ᜣ.ᜏ;
						num2 = 26;
						continue;
					}
					case 29:
						goto IL_020E;
					case 30:
						goto IL_04C1;
					case 31:
					{
						if (num7 >= this.ᜣ.ᜡ)
						{
							num2 = 14;
							continue;
						}
						long num3;
						this.ᜣ.ᜣ[num7] = (uint)num3;
						num7++;
						num2 = 30;
						continue;
					}
					case 32:
						goto IL_01DF;
					case 33:
						goto IL_04BC;
					case 34:
						if (!this.\u1712(17))
						{
							num2 = 17;
							continue;
						}
						return true;
					}
					break;
					IL_013F:
					num2 = 29;
					continue;
					IL_01DF:
					num2 = 8;
					continue;
					IL_020E:
					this.ᜐ(24);
					num2 = 34;
					continue;
					IL_0299:
					num6 += 1;
					num2 = 5;
					continue;
					IL_02AF:
					num2 = 19;
					continue;
					IL_0363:
					num2 = 24;
					continue;
					IL_045A:
					num7 = 0;
					num2 = 1;
					continue;
					IL_04C1:
					num2 = 31;
				}
			}
			IL_031C:
			return true;
			IL_04BC:
			sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("\ue88cﲎ\ue590朗\uf894\uf696\ued98ﺚ캜\ueb9e펠쪢햤\ue5a6킨\udfaa좬\uecae\udeb0욲\udbb4쎶쪸", num), PdfNamedAction.b("\uf68c뾎\uec90ꦒ떔풖\uf898\uf59a\uf39c\uf09e햠莢솤슦\udda8캪\udfac슮\ud8b0\uddb2킴鞶쪸튺잼\udabe\ue1c0곂ꏄ\ue7c6볈ꗊꛌꇎ뻐ꓒ믔\uf7d6귘뫚뫜\uffde闠髢闤苦짨郪\udcec鋮", num), new object[]
			{
				this.ᜟ,
				A_0[(int)num6].ᜂ
			});
			return false;
		}
		}
	}

	// Token: 0x0600176F RID: 5999 RVA: 0x0011A32C File Offset: 0x0011932C
	private void ᜂ(string A_0)
	{
		int num = 13;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("\ue68a\ue48cﲎ\ue290朗ﮔ\uf096쮘ﺚ\uec9c\uea9e좠톢삤쎦", num), PdfNamedAction.b("\uf08a붌\uf28eꮐ뎒솔\ude96\udf98\udd9a붜ﮞ좠톢삤쒦\udda8쒪\udfac횮醰\udab2운鞶풸튺캼첾\ua8c0귂ꋄ\ue7c6믈껊볌뫎룐ꇒ냔돖律栗ꛜ\ueede鳠쇢엤臦胨軪臬诮", num), new object[] { this.ᜟ, A_0 });
	}

	// Token: 0x06001770 RID: 6000 RVA: 0x0011A3B0 File Offset: 0x001193B0
	private int ᜆ(spr\u242F A_0)
	{
		int num = 9;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("슆ﮈ力\ue28cﶎ놐\uf592\uf094\ue396滛\uf39a\uf49c\uf19e욠莢솤욦\udda8쪪趬즮\udeb0솲閴톶킸\udeba톼\udbbe\ue1c0\ue1c2뻄\uf7c6듈\ue9ca", num), new object[] { this.ᜂ(A_0.ᜁ).ᜅ() });
		return 0;
	}

	// Token: 0x06001771 RID: 6001 RVA: 0x0011A434 File Offset: 0x00119434
	private static int ᜀ(spr\u242F[] A_0, short A_1, TiffTag A_2)
	{
		short num;
		for (;;)
		{
			num = 0;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num >= A_1)
					{
						goto IL_008D;
					}
					num2 = 2;
					continue;
				case 1:
					if (true)
					{
					}
					goto IL_007E;
				case 2:
					if (A_0[(int)num].ᜁ == A_2)
					{
						num2 = 3;
						continue;
					}
					num += 1;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008D;
					default:
						if (false)
						{
						}
						num2 = 5;
						continue;
					}
					break;
				case 3:
					return (int)num;
				case 4:
					return -1;
				case 5:
					goto IL_007E;
				}
				break;
				IL_007E:
				num2 = 0;
				continue;
				IL_008D:
				num2 = 4;
			}
		}
		return (int)num;
	}

	// Token: 0x06001772 RID: 6002 RVA: 0x0011A4E8 File Offset: 0x001194E8
	private bool ᜀ(uint A_0)
	{
		int num = 1;
		for (;;)
		{
			short num2;
			switch (num)
			{
			case 0:
			{
				uint[] array = sprὋ.ᜀ(this.\u1732, (int)(this.\u1734 - 1), (int)(2 * this.\u1734));
				this.\u1733 = (int)(2 * this.\u1734);
				this.\u1732 = array;
				num = 7;
				continue;
			}
			case 2:
				return false;
			case 3:
				goto IL_00D0;
			case 4:
				if (this.\u1732 == null)
				{
					num = 9;
					continue;
				}
				if (true)
				{
				}
				num = 5;
				continue;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (this.\u1732[(int)num2] == A_0)
					{
						num = 2;
						continue;
					}
					num2 += 1;
					num = 3;
					continue;
				}
				break;
			case 6:
				if ((int)this.\u1734 > this.\u1733)
				{
					num = 0;
					continue;
				}
				goto IL_017E;
			case 7:
				goto IL_0130;
			case 8:
				num = 4;
				continue;
			case 9:
				goto IL_0096;
			case 10:
				return false;
			case 11:
				goto IL_00D0;
			case 12:
				if (num2 < this.\u1734)
				{
					num = 8;
					continue;
				}
				goto IL_0096;
			}
			if (A_0 == 0U)
			{
				num = 10;
				continue;
			}
			num2 = 0;
			num = 11;
			continue;
			IL_0096:
			this.\u1734 += 1;
			num = 6;
			continue;
			IL_00D0:
			num = 12;
		}
		return false;
		IL_0130:
		IL_017E:
		this.\u1732[(int)(this.\u1734 - 1)] = A_0;
		return true;
	}

	// Token: 0x06001773 RID: 6003 RVA: 0x0011A684 File Offset: 0x00119684
	private short ᜀ(uint A_0, out spr\u242F[] A_1, out uint A_2)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			spr\u242F[] array;
			short num3;
			for (;;)
			{
				this.ᜢ = A_0;
				A_2 = 0U;
				array = null;
				A_1 = null;
				int num2 = 11;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_0088;
					case 1:
						goto IL_01BA;
					case 2:
					{
						if (!this.ᜀ(array, num3))
						{
							num2 = 1;
							continue;
						}
						int num4;
						this.ᜃ(out num4);
						A_2 = (uint)num4;
						num2 = 10;
						continue;
					}
					case 3:
						goto IL_018E;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							sprὋ.ᜀ(ref num3);
							num2 = 3;
							continue;
						}
						break;
					case 5:
						goto IL_01D8;
					case 6:
						if ((this.ᜡ & TiffFlags.SWAB) == TiffFlags.SWAB)
						{
							num2 = 4;
							continue;
						}
						goto IL_018E;
					case 7:
					{
						int num4 = (int)A_2;
						sprὋ.ᜂ(ref num4);
						A_2 = (uint)num4;
						num2 = 5;
						continue;
					}
					case 8:
						goto IL_0108;
					case 9:
						if (!this.ᜁ(out num3))
						{
							num2 = 8;
							continue;
						}
						num2 = 6;
						continue;
					case 10:
						if ((this.ᜡ & TiffFlags.SWAB) == TiffFlags.SWAB)
						{
							num2 = 7;
							continue;
						}
						goto IL_0267;
					case 11:
						if (!this.ᜀ((long)((ulong)this.ᜢ)))
						{
							num2 = 0;
							continue;
						}
						num2 = 9;
						continue;
					}
					break;
					IL_018E:
					array = new spr\u242F[(int)num3];
					num2 = 2;
				}
			}
			IL_0088:
			sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("\ue283\ue385ﲇ\ue989\ue48b쪍憐\ue091\uf193\uf595\uec97\uf599\uee9b\ue79d", num), PdfNamedAction.b("ﾃ뚅\uf587낉겋\udd8d\uf58f\uf791ﾓ뚕ﶗ\ue899\uee9b\uf19d튟芡얣얥쮧쾩\udfab\uddad\ud9af\udcb1펳隵\uecb7\uf3b9請\uf8bd\ue0bfꛁ귃듅귇꧉룋ꇍꋏꯑ", num), new object[] { this.ᜟ });
			return 0;
			IL_0108:
			sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("\ue283\ue385ﲇ\ue989\ue48b쪍憐\ue091\uf193\uf595\uec97\uf599\uee9b\ue79d", num), PdfNamedAction.b("ﾃ뚅\uf587낉겋춍\uf18fﲑ뒓\uf895\uf797\uee99벛\uec9d얟쎡삣蚥ﲧ\ue3a9\ueaab\ue8ad邯횱\uddb3쒵\uddb7\ud9b9좻톽늿믁\ue4c3ꗅꟇ뿉ꋋ뫍", num), new object[] { this.ᜟ });
			return 0;
			IL_01BA:
			sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("\ue283\ue385ﲇ\ue989\ue48b쪍憐\ue091\uf193\uf595\uec97\uf599\uee9b\ue79d", num), PdfNamedAction.b("ﾃ뚅\uf587낉겋춍\uf18fﲑ뒓\uf895\uf797\uee99벛\uec9d얟쎡삣蚥ﲧ\ue3a9\ueaab\ue8ad邯횱\uddb3쒵\uddb7\ud9b9좻톽늿믁", num), new object[] { this.ᜟ });
			return 0;
			IL_01D8:
			IL_0267:
			A_1 = array;
			return num3;
		}
		}
	}

	// Token: 0x06001774 RID: 6004 RVA: 0x0011A8FC File Offset: 0x001198FC
	private bool ᜅ(spr\u242F A_0)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					int num3;
					if (num3 != 0)
					{
						num2 = 3;
						continue;
					}
					bool flag;
					return flag;
				}
				case 2:
				{
					bool flag;
					return flag;
				}
				case 3:
				{
					byte[] array2;
					int[] array = new int[]
					{
						sprὋ.ᜁ(array2, 0),
						sprὋ.ᜁ(array2, 4)
					};
					num2 = 7;
					continue;
				}
				case 4:
				{
					int[] array;
					float num4;
					bool flag = this.ᜀ(A_0.ᜁ, new object[] { (array[0] != -1) ? num4 : (-num4) });
					num2 = 2;
					continue;
				}
				case 5:
					IL_0063:
					num2 = 8;
					continue;
				case 6:
					num2 = 4;
					continue;
				case 7:
				{
					int[] array;
					float num4;
					if (this.ᜀ(A_0, array[0], array[1], out num4))
					{
						num2 = 6;
						continue;
					}
					bool flag;
					return flag;
				}
				case 8:
				{
					if (A_0.ᜂ != TiffType.RATIONAL)
					{
						num2 = 9;
						continue;
					}
					bool flag = false;
					byte[] array2 = new byte[8];
					int num3 = this.ᜁ(A_0, array2);
					num2 = 0;
					continue;
				}
				case 9:
					goto IL_008E;
				}
				if (A_0.ᜃ == 1)
				{
					num2 = 5;
					continue;
				}
				IL_008E:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0063;
				default:
					goto IL_00AC;
				}
			}
			IL_00AC:
			if (false)
			{
			}
			sprὋ.ᜀ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("\ue187\ue489\uef8b\ue18d\ue28f\ue091\uf193\uf595\uec97몙ﾛ\uf19d햟첡킣蚥잧\ud8a9貫\udaad즯슱톳隵\udeb7햹캻麽鎿럁ꛃ곅귇꧉룋諍맏ꇑꃓ럕뛗맙맛\uf2dd샟雡藣臥죧菩诫胭鿯胱釳鋵", num), new object[0]);
			return false;
		}
		}
	}

	// Token: 0x06001775 RID: 6005 RVA: 0x0011AAB4 File Offset: 0x00119AB4
	private bool ᜀ(spr\u242F A_0, int A_1)
	{
		int num = 17;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00B3;
				default:
					goto IL_00D4;
				}
				break;
			case 1:
				goto IL_0042;
			case 2:
				if (A_1 < A_0.ᜃ)
				{
					goto IL_00B3;
				}
				return true;
			}
			if (true)
			{
			}
			if (A_1 > A_0.ᜃ)
			{
				num2 = 1;
				continue;
			}
			num2 = 2;
			continue;
			IL_00B3:
			num2 = 0;
		}
		IL_0042:
		sprὋ.ᜀ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("\ue68eﾐ\uf092杖\ue596\ueb98ﺚﺜ\ueb9e膠삢쪤튦잨\udfaa趬즮\udeb0솲閴톶킸\udeba톼\udbbe\ue1c0\ue1c2뻄\uf7c6듈\ue9ca\uedcc\ue7ce\uaad0\ue2d2꣔ﯖ律뻚ꗜ꿞蓠胢釤軦蟨質췬铮쏰軲\udcf4쳶\ud9f8迺鳼飾℀樂戄椆昈礊栌欎", num), new object[]
		{
			this.ᜂ(A_0.ᜁ).ᜅ(),
			A_0.ᜃ,
			A_1
		});
		return false;
		IL_00D4:
		if (false)
		{
		}
		sprὋ.ᜀ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("\ue68eﾐ\uf092杖\ue596\ueb98ﺚﺜ\ueb9e膠삢쪤튦잨\udfaa趬즮\udeb0솲閴톶킸\udeba톼\udbbe\ue1c0\ue1c2뻄\uf7c6듈\ue9ca\uedcc\ue7ce\uaad0\ue2d2꣔ﯖ律뻚ꗜ꿞蓠胢釤軦蟨質췬铮쏰軲\udcf4쳶\ud9f8迺鳼飾℀眂眄渆搈昊栌欎", num), new object[]
		{
			this.ᜂ(A_0.ᜁ).ᜅ(),
			A_0.ᜃ,
			A_1
		});
		return true;
	}

	// Token: 0x06001776 RID: 6006 RVA: 0x0011AC00 File Offset: 0x00119C00
	private int ᜁ(spr\u242F A_0, byte[] A_1)
	{
		switch (0)
		{
		default:
		{
			int num2;
			for (;;)
			{
				int num = sprὋ.ᜁ(A_0.ᜂ);
				num2 = A_0.ᜃ * num;
				int num3 = 19;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						num3 = 9;
						continue;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0196;
						default:
							if (false)
							{
							}
							if (!this.ᜀ((long)((ulong)A_0.ᜄ)))
							{
								num3 = 12;
								continue;
							}
							goto IL_02EF;
						}
						break;
					case 2:
						num3 = 15;
						continue;
					case 3:
						return num2;
					case 4:
						return num2;
					case 5:
						return num2;
					case 6:
						this.ᜆ(A_0);
						num3 = 18;
						continue;
					case 7:
						goto IL_02EF;
					case 8:
					{
						TiffType tiffType;
						switch (tiffType)
						{
						case TiffType.SHORT:
						case TiffType.SSHORT:
						{
							short[] array = sprὋ.ᜂ(A_1, 0, num2);
							sprὋ.ᜀ(array, A_0.ᜃ);
							sprὋ.ᜀ(array, 0, A_0.ᜃ, A_1, 0);
							goto IL_0196;
						}
						case TiffType.LONG:
						case TiffType.SLONG:
						case TiffType.FLOAT:
						{
							int[] array2 = sprὋ.ᜃ(A_1, 0, num2);
							sprὋ.ᜀ(array2, A_0.ᜃ);
							sprὋ.ᜀ(array2, 0, A_0.ᜃ, A_1, 0);
							if (true)
							{
							}
							num3 = 13;
							continue;
						}
						case TiffType.RATIONAL:
						case TiffType.SRATIONAL:
						{
							int[] array3 = sprὋ.ᜃ(A_1, 0, num2);
							sprὋ.ᜀ(array3, 2 * A_0.ᜃ);
							sprὋ.ᜀ(array3, 0, 2 * A_0.ᜃ, A_1, 0);
							num3 = 10;
							continue;
						}
						case TiffType.SBYTE:
						case TiffType.UNDEFINED:
							return num2;
						case TiffType.DOUBLE:
							sprὋ.ᜆ(A_1, 0, num2);
							num3 = 4;
							continue;
						default:
							num3 = 16;
							continue;
						}
						break;
					}
					case 9:
						if (num != 0)
						{
							num3 = 2;
							continue;
						}
						goto IL_00EA;
					case 10:
						return num2;
					case 11:
					{
						TiffType tiffType = A_0.ᜂ;
						num3 = 8;
						continue;
					}
					case 12:
						this.ᜆ(A_0);
						num3 = 7;
						continue;
					case 13:
						return num2;
					case 14:
						goto IL_00EA;
					case 15:
						if (num2 / num != A_0.ᜃ)
						{
							num3 = 14;
							continue;
						}
						goto IL_01D9;
					case 16:
						num3 = 5;
						continue;
					case 17:
						if (!this.ᜅ(A_1, num2))
						{
							num3 = 6;
							continue;
						}
						goto IL_00B7;
					case 18:
						goto IL_00B7;
					case 19:
						if (A_0.ᜃ != 0)
						{
							num3 = 0;
							continue;
						}
						goto IL_00EA;
					case 20:
						if ((this.ᜡ & TiffFlags.SWAB) == TiffFlags.SWAB)
						{
							num3 = 11;
							continue;
						}
						return num2;
					case 21:
						goto IL_01D9;
					}
					break;
					IL_00B7:
					num3 = 20;
					continue;
					IL_00EA:
					this.ᜆ(A_0);
					num3 = 21;
					continue;
					IL_0196:
					num3 = 3;
					continue;
					IL_01D9:
					num3 = 1;
					continue;
					IL_02EF:
					num3 = 17;
				}
			}
			return num2;
		}
		}
	}

	// Token: 0x06001777 RID: 6007 RVA: 0x0011AF28 File Offset: 0x00119F28
	private int ᜀ(spr\u242F A_0, out string A_1)
	{
		int num2;
		for (;;)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if ((this.ᜡ & TiffFlags.SWAB) == TiffFlags.SWAB)
					{
						num = 1;
						continue;
					}
					goto IL_0046;
				case 1:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0046;
					default:
						if (false)
						{
						}
						sprὋ.ᜂ(ref num2);
						num = 3;
						continue;
					}
					break;
				case 2:
					if (A_0.ᜃ <= 4)
					{
						num = 4;
						continue;
					}
					goto IL_00D8;
				case 3:
					goto IL_00A1;
				case 4:
					num2 = (int)A_0.ᜄ;
					num = 0;
					continue;
				}
				break;
			}
		}
		IL_0046:
		byte[] array = new byte[4];
		sprὋ.ᜀ(num2, array, 0);
		A_1 = sprὋ.\u171E.GetString(array, 0, A_0.ᜃ);
		return 1;
		IL_00A1:
		goto IL_0046;
		IL_00D8:
		array = new byte[A_0.ᜃ];
		int num3 = this.ᜁ(A_0, array);
		A_1 = sprὋ.\u171E.GetString(array, 0, A_0.ᜃ);
		return num3;
	}

	// Token: 0x06001778 RID: 6008 RVA: 0x0011B038 File Offset: 0x0011A038
	private bool ᜀ(spr\u242F A_0, int A_1, int A_2, out float A_3)
	{
		int num = 14;
		if (true)
		{
		}
		if (A_2 != 0)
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
				A_3 = (float)A_1 / (float)A_2;
				return true;
			}
		}
		sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("\uf78b뺍\ued8fꢑ뒓쒕聯\uee99\uf59b\uf19d캟쎡좣蚥\udfa7쎩\ud8ab욭邯좱톳쒵ힷ骹\ud8bb\udbbd꺿귁꧃꿅ꛇꯉ룋ꇍꋏ\uf2d1ﳓ룕귗럙ﳛ\ue3dd샟駡헣鯥쇧", num), new object[]
		{
			this.ᜂ(A_0.ᜁ).ᜅ(),
			A_1
		});
		A_3 = float.NaN;
		return false;
	}

	// Token: 0x06001779 RID: 6009 RVA: 0x0011B0DC File Offset: 0x0011A0DC
	private float ᜄ(spr\u242F A_0)
	{
		switch (0)
		{
		default:
		{
			int num;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_005C:
				if (num == 0)
				{
					goto IL_00C5;
				}
				num2 = 1;
				break;
			default:
				if (false)
				{
				}
				goto IL_0043;
			}
			byte[] array2;
			float num3;
			for (;;)
			{
				IL_002C:
				switch (num2)
				{
				case 0:
				{
					if (true)
					{
					}
					bool flag;
					if (flag)
					{
						num2 = 3;
						continue;
					}
					goto IL_00C5;
				}
				case 1:
				{
					int[] array = new int[]
					{
						sprὋ.ᜁ(array2, 0),
						sprὋ.ᜁ(array2, 4)
					};
					bool flag = this.ᜀ(A_0, array[0], array[1], out num3);
					num2 = 0;
					continue;
				}
				case 2:
					goto IL_005C;
				case 3:
					return num3;
				}
				goto IL_0043;
			}
			return num3;
			IL_0043:
			array2 = new byte[8];
			num = this.ᜁ(A_0, array2);
			num2 = 2;
			goto IL_002C;
			IL_00C5:
			return 1f;
		}
		}
	}

	// Token: 0x0600177A RID: 6010 RVA: 0x0011B1B4 File Offset: 0x0011A1B4
	private float ᜃ(spr\u242F A_0)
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
		int num = this.ᜇ(A_0);
		return BitConverter.ToSingle(BitConverter.GetBytes(num), 0);
	}

	// Token: 0x0600177B RID: 6011 RVA: 0x0011B204 File Offset: 0x0011A204
	private bool ᜀ(spr\u242F A_0, byte[] A_1)
	{
		int num = 16;
		for (;;)
		{
			switch (num)
			{
			case 0:
			{
				int num2;
				if (num2 >= 1)
				{
					num = 23;
					continue;
				}
				return true;
			}
			case 1:
			{
				int num2;
				if (num2 == 4)
				{
					num = 25;
					continue;
				}
				goto IL_013E;
			}
			case 2:
				A_1[1] = (byte)((A_0.ᜄ >> 16) & 255U);
				num = 20;
				continue;
			case 3:
				goto IL_0261;
			case 4:
			{
				int num2;
				if (num2 >= 3)
				{
					num = 8;
					continue;
				}
				goto IL_0261;
			}
			case 5:
				return true;
			case 6:
				return true;
			case 7:
				goto IL_0100;
			case 8:
				A_1[2] = (byte)((A_0.ᜄ >> 8) & 255U);
				num = 3;
				continue;
			case 9:
				A_1[0] = (byte)(A_0.ᜄ >> 24);
				num = 5;
				continue;
			case 10:
				num = 22;
				continue;
			case 11:
			{
				int num2;
				if (num2 >= 2)
				{
					num = 2;
					continue;
				}
				goto IL_0280;
			}
			case 12:
				A_1[1] = (byte)((A_0.ᜄ >> 8) & 255U);
				num = 7;
				continue;
			case 13:
				A_1[2] = (byte)((A_0.ᜄ >> 16) & 255U);
				num = 18;
				continue;
			case 14:
			{
				int num2;
				if (num2 >= 3)
				{
					num = 13;
					continue;
				}
				goto IL_02A2;
			}
			case 15:
				goto IL_00DE;
			case 17:
				goto IL_0139;
			case 18:
				goto IL_02A2;
			case 19:
			{
				int num2;
				if (num2 >= 1)
				{
					num = 9;
					continue;
				}
				return true;
			}
			case 20:
				goto IL_0280;
			case 21:
				if (true)
				{
				}
				goto IL_013E;
			case 22:
			{
				int num2;
				if (num2 == 4)
				{
					num = 17;
					continue;
				}
				goto IL_00DE;
			}
			case 23:
				A_1[0] = (byte)(A_0.ᜄ & 255U);
				num = 6;
				continue;
			case 24:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0139;
				default:
				{
					if (false)
					{
					}
					int num2;
					if (num2 >= 2)
					{
						num = 12;
						continue;
					}
					goto IL_0100;
				}
				}
				break;
			case 25:
				A_1[3] = (byte)(A_0.ᜄ >> 24);
				num = 21;
				continue;
			case 26:
				if (this.\u1735.ᜄ == 19789)
				{
					num = 10;
					continue;
				}
				num = 1;
				continue;
			case 27:
			{
				int num2 = A_0.ᜃ;
				num = 26;
				continue;
			}
			}
			if (A_0.ᜃ <= 4)
			{
				num = 27;
				continue;
			}
			goto IL_0305;
			IL_00DE:
			num = 4;
			continue;
			IL_0100:
			num = 0;
			continue;
			IL_0139:
			A_1[3] = (byte)(A_0.ᜄ & 255U);
			num = 15;
			continue;
			IL_013E:
			num = 14;
			continue;
			IL_0261:
			num = 11;
			continue;
			IL_0280:
			num = 19;
			continue;
			IL_02A2:
			num = 24;
		}
		return true;
		IL_0305:
		return this.ᜁ(A_0, A_1) != 0;
	}

	// Token: 0x0600177C RID: 6012 RVA: 0x0011B524 File Offset: 0x0011A524
	private bool ᜀ(spr\u242F A_0, short[] A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 3;
			int num3;
			for (;;)
			{
				byte[] array;
				switch (num)
				{
				case 0:
					return true;
				case 1:
				{
					int num2;
					if (num2 != 2)
					{
						goto IL_0226;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0215;
					default:
						if (false)
						{
						}
						num = 16;
						continue;
					}
					break;
				}
				case 2:
					num = 1;
					continue;
				case 4:
				{
					int num2;
					if (num2 >= 1)
					{
						num = 7;
						continue;
					}
					return true;
				}
				case 5:
					A_1[1] = (short)(A_0.ᜄ >> 16);
					num = 18;
					continue;
				case 6:
					if (num3 != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0247;
				case 7:
					if (true)
					{
					}
					A_1[0] = (short)(A_0.ᜄ & 65535U);
					num = 9;
					continue;
				case 8:
				{
					int num2;
					if (num2 == 2)
					{
						goto IL_0215;
					}
					goto IL_0164;
				}
				case 9:
					goto IL_00A7;
				case 10:
					A_1[0] = (short)(A_0.ᜄ >> 16);
					num = 0;
					continue;
				case 11:
					goto IL_01AA;
				case 12:
				{
					int num2;
					if (num2 >= 1)
					{
						num = 10;
						continue;
					}
					return true;
				}
				case 13:
				{
					int num2 = A_0.ᜃ;
					num = 15;
					continue;
				}
				case 14:
					Buffer.BlockCopy(array, 0, A_1, 0, array.Length);
					num = 11;
					continue;
				case 15:
					if (this.\u1735.ᜄ == 19789)
					{
						num = 2;
						continue;
					}
					num = 8;
					continue;
				case 16:
					A_1[1] = (short)(A_0.ᜄ & 65535U);
					num = 17;
					continue;
				case 17:
					goto IL_0226;
				case 18:
					goto IL_0164;
				}
				if (A_0.ᜃ <= 2)
				{
					num = 13;
					continue;
				}
				int num4 = A_0.ᜃ * 2;
				array = new byte[num4];
				num3 = this.ᜁ(A_0, array);
				num = 6;
				continue;
				IL_0164:
				num = 4;
				continue;
				IL_0215:
				num = 5;
				continue;
				IL_0226:
				num = 12;
			}
			IL_00A7:
			return true;
			IL_01AA:
			IL_0247:
			return num3 != 0;
		}
		}
	}

	// Token: 0x0600177D RID: 6013 RVA: 0x0011B780 File Offset: 0x0011A780
	private bool ᜂ(spr\u242F A_0)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			int num2 = 6;
			short[] array;
			byte[] array2;
			for (;;)
			{
				TiffType tiffType;
				switch (num2)
				{
				case 0:
					if (this.ᜀ(A_0, array))
					{
						num2 = 8;
						continue;
					}
					return false;
				case 1:
					switch (tiffType)
					{
					case TiffType.BYTE:
						goto IL_01E3;
					case TiffType.ASCII:
						return false;
					case TiffType.SHORT:
						goto IL_008B;
					default:
						num2 = 7;
						continue;
					}
					break;
				case 2:
					num2 = 9;
					continue;
				case 3:
					if (this.ᜀ(A_0, array2))
					{
						num2 = 10;
						continue;
					}
					goto IL_0198;
				case 4:
					switch (tiffType)
					{
					case TiffType.SBYTE:
						goto IL_01E3;
					case TiffType.UNDEFINED:
						return false;
					case TiffType.SSHORT:
						goto IL_008B;
					default:
						num2 = 2;
						continue;
					}
					break;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01E3;
					default:
						goto IL_0080;
					}
					break;
				case 7:
					num2 = 4;
					continue;
				case 8:
					goto IL_00B4;
				case 9:
					goto IL_01B0;
				case 10:
					goto IL_0216;
				}
				if (A_0.ᜃ > 2)
				{
					num2 = 5;
					continue;
				}
				tiffType = A_0.ᜂ;
				num2 = 1;
				continue;
				IL_008B:
				array = new short[2];
				num2 = 0;
				continue;
				IL_01E3:
				array2 = new byte[4];
				num2 = 3;
			}
			IL_0080:
			if (false)
			{
			}
			sprὋ.ᜀ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("\uf682\ueb84\ue286\uf188ﮊ\ue88c\uec8e\ue590\uf692\uf194랖滛\uf49a\ue89c\uf19e햠莢쎤좦\udba8讪쮬욮풰\udfb2톴鞶鮸삺趼슾\ue3c0\uefc2\ue5c4볆\uf8c8뛊\ue1cc\uefce듐ꯒꗔ닖뫘꿚룜믞쇠퇢\udee4쟦胨質菬胮菰雲釴", num), new object[]
			{
				this.ᜂ(A_0.ᜁ).ᜅ(),
				A_0.ᜃ
			});
			return false;
			IL_00B4:
			return this.ᜀ(A_0.ᜁ, new object[]
			{
				array[0],
				array[1]
			});
			IL_0198:
			if (true)
			{
			}
			return false;
			IL_01B0:
			return false;
			IL_0216:
			return this.ᜀ(A_0.ᜁ, new object[]
			{
				array2[0],
				array2[1]
			});
		}
		}
	}

	// Token: 0x0600177E RID: 6014 RVA: 0x0011B9AC File Offset: 0x0011A9AC
	private bool ᜀ(spr\u242F A_0, int[] A_1)
	{
		int num = 1;
		int num3;
		for (;;)
		{
			byte[] array;
			switch (num)
			{
			case 0:
				goto IL_0067;
			case 2:
				goto IL_0035;
			case 3:
				goto IL_008A;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_008A;
				default:
					if (false)
					{
					}
					Buffer.BlockCopy(array, 0, A_1, 0, array.Length);
					num = 0;
					continue;
				}
				break;
			}
			if (A_0.ᜃ == 1)
			{
				num = 2;
				continue;
			}
			int num2 = A_0.ᜃ * 4;
			array = new byte[num2];
			num3 = this.ᜁ(A_0, array);
			num = 3;
			continue;
			IL_008A:
			if (num3 == 0)
			{
				goto IL_00B7;
			}
			if (true)
			{
			}
			num = 4;
		}
		IL_0035:
		A_1[0] = (int)A_0.ᜄ;
		return true;
		IL_0067:
		IL_00B7:
		return num3 != 0;
	}

	// Token: 0x0600177F RID: 6015 RVA: 0x0011BA78 File Offset: 0x0011AA78
	private bool ᜁ(spr\u242F A_0, float[] A_1)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			bool flag;
			for (;;)
			{
				IL_005B:
				flag = false;
				byte[] array = new byte[A_0.ᜃ * sprὋ.ᜁ(A_0.ᜂ)];
				int num = 1;
				for (;;)
				{
					int num3;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						switch (num)
						{
						case 0:
						{
							int num2 = 0;
							int[] array2 = new int[2];
							num3 = 0;
							num = 5;
							continue;
						}
						case 1:
							if (this.ᜁ(A_0, array) != 0)
							{
								num = 0;
								continue;
							}
							return flag;
						case 2:
							goto IL_0101;
						case 3:
							return flag;
						case 4:
							if (flag)
							{
								num = 2;
								continue;
							}
							return flag;
						case 5:
							goto IL_011D;
						case 6:
						{
							if (num3 >= A_0.ᜃ)
							{
								num = 3;
								continue;
							}
							int num2;
							int[] array2;
							array2[0] = sprὋ.ᜁ(array, num2);
							num2 += 4;
							array2[1] = sprὋ.ᜁ(array, num2);
							num2 += 4;
							flag = this.ᜀ(A_0, array2[0], array2[1], out A_1[num3]);
							num = 4;
							continue;
						}
						case 7:
							goto IL_011D;
						}
						goto IL_005B;
						IL_011D:
						num = 6;
						continue;
					}
					IL_0101:
					num3++;
					num = 7;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x06001780 RID: 6016 RVA: 0x0011BBCC File Offset: 0x0011ABCC
	private bool ᜀ(spr\u242F A_0, float[] A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 7;
			int num4;
			for (;;)
			{
				int num2;
				int num3;
				switch (num)
				{
				case 0:
					goto IL_00E6;
				case 1:
					goto IL_00D3;
				case 2:
					goto IL_00C7;
				case 3:
					goto IL_00C7;
				case 4:
					num2 = 0;
					num3 = 0;
					num = 2;
					continue;
				case 5:
					goto IL_0071;
				case 6:
					if (num4 != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0135;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D3;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				}
				if (A_0.ᜃ == 1)
				{
					num = 5;
					continue;
				}
				int num5 = sprὋ.ᜁ(A_0.ᜂ);
				int num6 = A_0.ᜃ * num5;
				byte[] array = new byte[num6];
				num4 = this.ᜁ(A_0, array);
				num = 6;
				continue;
				IL_00D3:
				if (num3 >= num4 / 4)
				{
					num = 0;
					continue;
				}
				A_1[num3] = BitConverter.ToSingle(array, num2);
				num2 += 4;
				num3++;
				num = 3;
				continue;
				IL_00C7:
				num = 1;
			}
			IL_0071:
			A_1[0] = BitConverter.ToSingle(BitConverter.GetBytes(A_0.ᜄ), 0);
			return true;
			IL_00E6:
			if (true)
			{
			}
			IL_0135:
			return num4 != 0;
		}
		}
	}

	// Token: 0x06001781 RID: 6017 RVA: 0x0011BD18 File Offset: 0x0011AD18
	private bool ᜁ(spr\u242F A_0, double[] A_1)
	{
		switch (0)
		{
		default:
		{
			int num3;
			for (;;)
			{
				int num = sprὋ.ᜁ(A_0.ᜂ);
				int num2 = A_0.ᜃ * num;
				byte[] array = new byte[num2];
				num3 = this.ᜁ(A_0, array);
				int num4 = 3;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_007E;
						default:
							if (false)
							{
							}
							goto IL_006E;
						}
						break;
					case 1:
					{
						int num5;
						if (num5 >= num3 / 8)
						{
							goto IL_007E;
						}
						int num6;
						A_1[num5] = BitConverter.ToDouble(array, num6);
						num6 += 8;
						num5++;
						num4 = 5;
						continue;
					}
					case 2:
					{
						int num6 = 0;
						int num5 = 0;
						num4 = 0;
						continue;
					}
					case 3:
						if (num3 != 0)
						{
							num4 = 2;
							continue;
						}
						goto IL_00E9;
					case 4:
						goto IL_0087;
					case 5:
						goto IL_006E;
					}
					break;
					IL_006E:
					num4 = 1;
					continue;
					IL_007E:
					num4 = 4;
				}
			}
			IL_0087:
			IL_00E9:
			if (true)
			{
			}
			return num3 != 0;
		}
		}
	}

	// Token: 0x06001782 RID: 6018 RVA: 0x0011BE20 File Offset: 0x0011AE20
	private bool ᜀ(spr\u242F A_0, double[] A_1)
	{
		int num = 1;
		switch (0)
		{
		default:
			for (;;)
			{
				int num2 = 0;
				bool flag = false;
				TiffType tiffType = A_0.ᜂ;
				int num3 = 12;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_04EF;
					case 1:
						if (flag)
						{
							num3 = 16;
							continue;
						}
						goto IL_01B1;
					case 2:
						num2 = A_0.ᜃ - 1;
						num3 = 6;
						continue;
					case 3:
						goto IL_01EB;
					case 4:
						return false;
					case 5:
						return false;
					case 6:
						goto IL_039A;
					case 7:
						num2 = A_0.ᜃ - 1;
						num3 = 31;
						continue;
					case 8:
						if (flag)
						{
							num3 = 38;
							continue;
						}
						goto IL_031E;
					case 9:
						goto IL_04EF;
					case 10:
						goto IL_01EB;
					case 11:
						goto IL_02AA;
					case 12:
						switch (tiffType)
						{
						case TiffType.BYTE:
						case TiffType.SBYTE:
						{
							byte[] array = new byte[A_0.ᜃ];
							flag = this.ᜀ(A_0, array);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0330;
							default:
								if (false)
								{
								}
								num3 = 28;
								continue;
							}
							break;
						}
						case TiffType.ASCII:
						case TiffType.UNDEFINED:
							goto IL_020F;
						case TiffType.SHORT:
						case TiffType.SSHORT:
						{
							short[] array2 = new short[A_0.ᜃ];
							flag = this.ᜀ(A_0, array2);
							num3 = 37;
							continue;
						}
						case TiffType.LONG:
						case TiffType.SLONG:
						{
							int[] array3 = new int[A_0.ᜃ];
							flag = this.ᜀ(A_0, array3);
							num3 = 1;
							continue;
						}
						case TiffType.RATIONAL:
						case TiffType.SRATIONAL:
						{
							float[] array4 = new float[A_0.ᜃ];
							flag = this.ᜁ(A_0, array4);
							if (true)
							{
							}
							num3 = 30;
							continue;
						}
						case TiffType.FLOAT:
						{
							float[] array5 = new float[A_0.ᜃ];
							flag = this.ᜀ(A_0, array5);
							num3 = 8;
							continue;
						}
						case TiffType.DOUBLE:
							goto IL_0513;
						default:
							num3 = 25;
							continue;
						}
						break;
					case 13:
						if (!flag)
						{
							num3 = 5;
							continue;
						}
						return true;
					case 14:
						goto IL_0131;
					case 15:
						goto IL_031E;
					case 16:
						num2 = A_0.ᜃ - 1;
						num3 = 9;
						continue;
					case 17:
						if (!flag)
						{
							num3 = 23;
							continue;
						}
						return true;
					case 18:
					{
						if (num2 < 0)
						{
							num3 = 11;
							continue;
						}
						byte[] array;
						A_1[num2] = (double)array[num2];
						num2--;
						num3 = 21;
						continue;
					}
					case 19:
					{
						if (num2 < 0)
						{
							num3 = 35;
							continue;
						}
						int[] array3;
						A_1[num2] = (double)array3[num2];
						num2--;
						num3 = 0;
						continue;
					}
					case 20:
						goto IL_018E;
					case 21:
						goto IL_039A;
					case 22:
						goto IL_02A5;
					case 23:
						return false;
					case 24:
						num2 = A_0.ᜃ - 1;
						num3 = 32;
						continue;
					case 25:
						num3 = 22;
						continue;
					case 26:
						return false;
					case 27:
					{
						if (num2 < 0)
						{
							num3 = 15;
							continue;
						}
						float[] array5;
						A_1[num2] = (double)array5[num2];
						num2--;
						num3 = 10;
						continue;
					}
					case 28:
						if (flag)
						{
							num3 = 2;
							continue;
						}
						goto IL_02AA;
					case 29:
						if (!flag)
						{
							goto IL_0330;
						}
						return true;
					case 30:
						if (flag)
						{
							num3 = 24;
							continue;
						}
						goto IL_0131;
					case 31:
						goto IL_0379;
					case 32:
						goto IL_018E;
					case 33:
						if (!flag)
						{
							num3 = 4;
							continue;
						}
						return true;
					case 34:
						if (!flag)
						{
							num3 = 36;
							continue;
						}
						return true;
					case 35:
						goto IL_01B1;
					case 36:
						return false;
					case 37:
						if (flag)
						{
							num3 = 7;
							continue;
						}
						goto IL_03D8;
					case 38:
						num2 = A_0.ᜃ - 1;
						num3 = 3;
						continue;
					case 39:
					{
						if (num2 < 0)
						{
							num3 = 14;
							continue;
						}
						float[] array4;
						A_1[num2] = (double)array4[num2];
						num2--;
						num3 = 20;
						continue;
					}
					case 40:
					{
						if (num2 < 0)
						{
							num3 = 41;
							continue;
						}
						short[] array2;
						A_1[num2] = (double)array2[num2];
						num2--;
						num3 = 42;
						continue;
					}
					case 41:
						goto IL_03D8;
					case 42:
						goto IL_0379;
					}
					break;
					IL_0131:
					num3 = 17;
					continue;
					IL_018E:
					num3 = 39;
					continue;
					IL_01B1:
					num3 = 13;
					continue;
					IL_01EB:
					num3 = 27;
					continue;
					IL_02AA:
					num3 = 34;
					continue;
					IL_031E:
					num3 = 29;
					continue;
					IL_0330:
					num3 = 26;
					continue;
					IL_0379:
					num3 = 40;
					continue;
					IL_039A:
					num3 = 18;
					continue;
					IL_03D8:
					num3 = 33;
					continue;
					IL_04EF:
					num3 = 19;
				}
			}
			return false;
			IL_020F:
			sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("᱾\ue080\ued82\ueb84\ue886ﶈꮊﾌ\uea8e\uf090\uf792떔쎖킘\udd9a\udb9c삞\ue0a0\ueda2ﲤ螦\udda8튪\uddac쪮醰좲薴쪶馸\uddba튼춾\ue1c0ꗂ계ꋆꗈ꿊\uedcc\uedce\uaad0\ue2d2꣔\uf5d6", num), new object[]
			{
				A_0.ᜂ,
				this.ᜂ(A_0.ᜁ).ᜅ()
			});
			return false;
			IL_02A5:
			goto IL_020F;
			IL_0513:
			return this.ᜁ(A_0, A_1);
		}
	}

	// Token: 0x06001783 RID: 6019 RVA: 0x0011C384 File Offset: 0x0011B384
	private bool ᜁ(spr\u242F A_0)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				flag = false;
				sprᜃ sprᜃ = this.ᜂ(A_0.ᜁ);
				int num = 52;
				for (;;)
				{
					float num2;
					int num4;
					float num5;
					switch (num)
					{
					case 0:
						return flag;
					case 1:
					{
						double[] array;
						flag = this.ᜀ(A_0.ᜁ, new object[] { 1, array });
						num = 0;
						continue;
					}
					case 2:
						return flag;
					case 3:
						num = 60;
						continue;
					case 4:
						return flag;
					case 5:
					{
						if (sprᜃ.ᜁ())
						{
							num = 36;
							continue;
						}
						byte[] array2;
						flag = this.ᜀ(A_0.ᜁ, new object[] { array2 });
						num = 46;
						continue;
					}
					case 6:
						return flag;
					case 7:
						return flag;
					case 8:
						if (flag)
						{
							num = 45;
							continue;
						}
						return flag;
					case 9:
					{
						float[] array3 = new float[] { num2 };
						flag = this.ᜀ(A_0.ᜁ, new object[] { 1, array3 });
						num = 23;
						continue;
					}
					case 10:
						return flag;
					case 11:
					{
						short num3;
						short[] array4 = new short[] { num3 };
						flag = this.ᜀ(A_0.ᜁ, new object[] { 1, array4 });
						num = 61;
						continue;
					}
					case 12:
						if (flag)
						{
							num = 81;
							continue;
						}
						return flag;
					case 13:
					{
						int[] array5 = new int[] { num4 };
						flag = this.ᜀ(A_0.ᜁ, new object[] { 1, array5 });
						num = 82;
						continue;
					}
					case 14:
						return flag;
					case 15:
					{
						if (sprᜃ.ᜁ())
						{
							num = 51;
							continue;
						}
						string text;
						flag = this.ᜀ(A_0.ᜁ, new object[] { text });
						num = 18;
						continue;
					}
					case 16:
						num = 5;
						continue;
					case 17:
					{
						short[] array6;
						flag = this.ᜀ(A_0.ᜁ, new object[] { A_0.ᜃ, array6 });
						num = 44;
						continue;
					}
					case 18:
						return flag;
					case 19:
						return flag;
					case 20:
					{
						if (sprᜃ.ᜁ())
						{
							num = 49;
							continue;
						}
						string text2;
						flag = this.ᜀ(A_0.ᜁ, new object[] { text2 });
						num = 10;
						continue;
					}
					case 21:
					{
						if (sprᜃ.ᜁ())
						{
							num = 79;
							continue;
						}
						double[] array7;
						flag = this.ᜀ(A_0.ᜁ, new object[] { array7 });
						num = 6;
						continue;
					}
					case 22:
						if (flag)
						{
							num = 74;
							continue;
						}
						return flag;
					case 23:
						return flag;
					case 24:
						num5 = this.ᜃ(A_0);
						goto IL_0923;
					case 25:
						if (flag)
						{
							num = 29;
							continue;
						}
						return flag;
					case 26:
						if (flag)
						{
							num = 67;
							continue;
						}
						return flag;
					case 27:
						if (A_0.ᜂ != TiffType.FLOAT)
						{
							num = 62;
							continue;
						}
						num = 24;
						continue;
					case 28:
						return flag;
					case 29:
						num = 20;
						continue;
					case 30:
						return flag;
					case 31:
						num = 7;
						continue;
					case 32:
						return flag;
					case 33:
						return flag;
					case 34:
					{
						float[] array8;
						flag = this.ᜀ(A_0.ᜁ, new object[] { A_0.ᜃ, array8 });
						num = 57;
						continue;
					}
					case 35:
						num = 47;
						continue;
					case 36:
					{
						byte[] array2;
						flag = this.ᜀ(A_0.ᜁ, new object[] { A_0.ᜃ, array2 });
						num = 40;
						continue;
					}
					case 37:
					{
						TiffType tiffType;
						switch (tiffType)
						{
						case TiffType.BYTE:
						case TiffType.SBYTE:
						{
							byte[] array2 = new byte[A_0.ᜃ];
							flag = this.ᜀ(A_0, array2);
							num = 53;
							continue;
						}
						case TiffType.ASCII:
						case TiffType.UNDEFINED:
						{
							string text2;
							flag = this.ᜀ(A_0, out text2) != 0;
							num = 25;
							continue;
						}
						case TiffType.SHORT:
						case TiffType.SSHORT:
						{
							short[] array6 = new short[A_0.ᜃ];
							flag = this.ᜀ(A_0, array6);
							num = 66;
							continue;
						}
						case TiffType.LONG:
						case TiffType.SLONG:
						{
							int[] array9 = new int[A_0.ᜃ];
							flag = this.ᜀ(A_0, array9);
							num = 8;
							continue;
						}
						case TiffType.RATIONAL:
						case TiffType.SRATIONAL:
						{
							float[] array8 = new float[A_0.ᜃ];
							flag = this.ᜁ(A_0, array8);
							num = 56;
							continue;
						}
						case TiffType.FLOAT:
						{
							float[] array10 = new float[A_0.ᜃ];
							flag = this.ᜀ(A_0, array10);
							num = 12;
							continue;
						}
						case TiffType.DOUBLE:
						{
							double[] array7 = new double[A_0.ᜃ];
							flag = this.ᜁ(A_0, array7);
							num = 26;
							continue;
						}
						default:
							num = 31;
							continue;
						}
						break;
					}
					case 38:
						if (this.ᜀ(A_0, 1))
						{
							num = 64;
							continue;
						}
						return flag;
					case 39:
						if (flag)
						{
							num = 48;
							continue;
						}
						return flag;
					case 40:
						return flag;
					case 41:
						num5 = this.ᜄ(A_0);
						goto IL_0923;
					case 42:
						return flag;
					case 43:
					{
						int[] array11 = new int[] { num4 };
						flag = this.ᜀ(A_0.ᜁ, new object[] { 1, array11 });
						num = 42;
						continue;
					}
					case 44:
						return flag;
					case 45:
						num = 86;
						continue;
					case 46:
						return flag;
					case 47:
					{
						TiffType tiffType2;
						if (tiffType2 != TiffType.SLONG)
						{
							num = 77;
							continue;
						}
						goto IL_09C6;
					}
					case 48:
						num = 15;
						continue;
					case 49:
					{
						string text2;
						flag = this.ᜀ(A_0.ᜁ, new object[] { A_0.ᜃ, text2 });
						num = 28;
						continue;
					}
					case 50:
						if (sprᜃ.ᜁ())
						{
							num = 13;
							continue;
						}
						flag = this.ᜀ(A_0.ᜁ, new object[] { num4 });
						num = 14;
						continue;
					case 51:
					{
						string text;
						flag = this.ᜀ(A_0.ᜁ, new object[] { 1, text });
						num = 70;
						continue;
					}
					case 52:
						if (A_0.ᜃ > 1)
						{
							num = 80;
							continue;
						}
						num = 38;
						continue;
					case 53:
						if (flag)
						{
							num = 16;
							continue;
						}
						return flag;
					case 54:
					{
						if (sprᜃ.ᜁ())
						{
							num = 59;
							continue;
						}
						float[] array10;
						flag = this.ᜀ(A_0.ᜁ, new object[] { array10 });
						num = 58;
						continue;
					}
					case 55:
						if (sprᜃ.ᜁ())
						{
							num = 9;
							continue;
						}
						flag = this.ᜀ(A_0.ᜁ, new object[] { num2 });
						num = 83;
						continue;
					case 56:
						if (flag)
						{
							num = 84;
							continue;
						}
						return flag;
					case 57:
						return flag;
					case 58:
						return flag;
					case 59:
					{
						float[] array10;
						flag = this.ᜀ(A_0.ᜁ, new object[] { A_0.ᜃ, array10 });
						num = 2;
						continue;
					}
					case 60:
					{
						if (sprᜃ.ᜁ())
						{
							num = 17;
							continue;
						}
						short[] array6;
						flag = this.ᜀ(A_0.ᜁ, new object[] { array6 });
						num = 33;
						continue;
					}
					case 61:
						return flag;
					case 62:
						num = 41;
						continue;
					case 63:
					{
						if (sprᜃ.ᜁ())
						{
							num = 34;
							continue;
						}
						float[] array8;
						flag = this.ᜀ(A_0.ᜁ, new object[] { array8 });
						num = 65;
						continue;
					}
					case 64:
					{
						num4 = 0;
						TiffType tiffType3 = A_0.ᜂ;
						num = 87;
						continue;
					}
					case 65:
						return flag;
					case 66:
						if (flag)
						{
							num = 3;
							continue;
						}
						return flag;
					case 67:
						num = 21;
						continue;
					case 68:
						return flag;
					case 69:
					{
						int[] array9;
						flag = this.ᜀ(A_0.ᜁ, new object[] { A_0.ᜃ, array9 });
						num = 19;
						continue;
					}
					case 70:
						return flag;
					case 71:
						if (sprᜃ.ᜁ())
						{
							num = 43;
							continue;
						}
						flag = this.ᜀ(A_0.ᜁ, new object[] { num4 });
						num = 68;
						continue;
					case 72:
						return flag;
					case 73:
						return flag;
					case 74:
						num = 85;
						continue;
					case 75:
					{
						TiffType tiffType2;
						if (tiffType2 != TiffType.LONG)
						{
							num = 35;
							continue;
						}
						goto IL_09C6;
					}
					case 76:
					{
						if (sprᜃ.ᜁ())
						{
							num = 11;
							continue;
						}
						short num3;
						flag = this.ᜀ(A_0.ᜁ, new object[] { num3 });
						if (true)
						{
						}
						num = 72;
						continue;
					}
					case 77:
					{
						short num3 = (short)this.ᜇ(A_0);
						num = 76;
						continue;
					}
					case 78:
						num = 4;
						continue;
					case 79:
					{
						double[] array7;
						flag = this.ᜀ(A_0.ᜁ, new object[] { A_0.ᜃ, array7 });
						num = 30;
						continue;
					}
					case 80:
					{
						TiffType tiffType = A_0.ᜂ;
						num = 37;
						continue;
					}
					case 81:
						num = 54;
						continue;
					case 82:
						return flag;
					case 83:
						return flag;
					case 84:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return flag;
						default:
							if (false)
							{
							}
							num = 63;
							continue;
						}
						break;
					case 85:
					{
						if (sprᜃ.ᜁ())
						{
							num = 1;
							continue;
						}
						double[] array;
						flag = this.ᜀ(A_0.ᜁ, new object[] { array[0] });
						num = 32;
						continue;
					}
					case 86:
					{
						if (sprᜃ.ᜁ())
						{
							num = 69;
							continue;
						}
						int[] array9;
						flag = this.ᜀ(A_0.ᜁ, new object[] { array9 });
						num = 73;
						continue;
					}
					case 87:
					{
						TiffType tiffType3;
						switch (tiffType3)
						{
						case TiffType.BYTE:
						case TiffType.SHORT:
						case TiffType.SBYTE:
						case TiffType.SSHORT:
						{
							TiffType tiffType2 = sprᜃ.ᜆ();
							num = 75;
							continue;
						}
						case TiffType.ASCII:
						case TiffType.UNDEFINED:
						{
							string text;
							flag = this.ᜀ(A_0, out text) != 0;
							num = 39;
							continue;
						}
						case TiffType.LONG:
						case TiffType.SLONG:
							num4 = this.ᜇ(A_0);
							num = 50;
							continue;
						case TiffType.RATIONAL:
						case TiffType.SRATIONAL:
						case TiffType.FLOAT:
							num = 27;
							continue;
						case TiffType.DOUBLE:
						{
							double[] array = new double[1];
							flag = this.ᜁ(A_0, array);
							num = 22;
							continue;
						}
						default:
							num = 78;
							continue;
						}
						break;
					}
					}
					break;
					IL_0923:
					num2 = num5;
					num = 55;
					continue;
					IL_09C6:
					num4 = this.ᜇ(A_0);
					num = 71;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x06001784 RID: 6020 RVA: 0x0011D0E0 File Offset: 0x0011C0E0
	private bool ᜀ(spr\u242F A_0, out short A_1)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				A_1 = 0;
				short num2 = this.ᜣ.ᜏ;
				flag = false;
				int num3 = 16;
				for (;;)
				{
					ushort num5;
					bool flag2;
					switch (num3)
					{
					case 0:
					{
						short[] array = new short[A_0.ᜃ];
						num3 = 10;
						continue;
					}
					case 1:
					{
						int num4;
						if ((int)num2 < num4)
						{
							num3 = 15;
							continue;
						}
						goto IL_01DB;
					}
					case 2:
					{
						short[] array;
						if (array[(int)num5] != array[0])
						{
							num3 = 6;
							continue;
						}
						num5 += 1;
						goto IL_0191;
					}
					case 3:
					{
						if (true)
						{
						}
						short[] array;
						A_1 = array[0];
						flag = true;
						num3 = 11;
						continue;
					}
					case 4:
					{
						int num4 = A_0.ᜃ;
						num3 = 1;
						continue;
					}
					case 5:
						if (!flag2)
						{
							num3 = 3;
							continue;
						}
						return flag;
					case 6:
						sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("썿\ue381\uea83\ue885\ue787ﺉ겋\ue68d\uf18fﲑ\uf093歹ﶗ몙\uf89b\uf79d욟쒡솣풥춧쒩\ud8ab躭삯ힱ욳鮵쮷\udbb9톻캽겿ꟁ\ue4c3냅꧇ꛉ맋ꯍꏏ\uf2d1닓맕\uaad7龎뫛럝藟軡胣웥쫧釩\udceb鏭틯", num), new object[] { this.ᜂ(A_0.ᜁ).ᜅ() });
						flag2 = true;
						num3 = 12;
						continue;
					case 7:
						goto IL_01DB;
					case 8:
						goto IL_0136;
					case 9:
					{
						int num4;
						if ((int)num5 >= num4)
						{
							num3 = 8;
							continue;
						}
						num3 = 2;
						continue;
					}
					case 10:
					{
						short[] array;
						if (this.ᜀ(A_0, array))
						{
							num3 = 4;
							continue;
						}
						return flag;
					}
					case 11:
						return flag;
					case 12:
						goto IL_0136;
					case 13:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0191;
						default:
							if (false)
							{
							}
							goto IL_0099;
						}
						break;
					case 14:
						goto IL_0099;
					case 15:
					{
						int num4 = (int)num2;
						num3 = 7;
						continue;
					}
					case 16:
						if (this.ᜀ(A_0, (int)num2))
						{
							num3 = 0;
							continue;
						}
						return flag;
					}
					break;
					IL_0099:
					num3 = 9;
					continue;
					IL_0136:
					num3 = 5;
					continue;
					IL_0191:
					num3 = 13;
					continue;
					IL_01DB:
					flag2 = false;
					num5 = 1;
					num3 = 14;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x06001785 RID: 6021 RVA: 0x0011D324 File Offset: 0x0011C324
	private bool ᜀ(spr\u242F A_0, out int A_1)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				A_1 = 0;
				short num2 = this.ᜣ.ᜏ;
				flag = false;
				int num3 = 9;
				for (;;)
				{
					ushort num4;
					bool flag2;
					switch (num3)
					{
					case 0:
						return flag;
					case 1:
					{
						int[] array;
						if (this.ᜀ(A_0, array))
						{
							num3 = 12;
							continue;
						}
						return flag;
					}
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0191;
						default:
							if (false)
							{
							}
							goto IL_0099;
						}
						break;
					case 3:
						goto IL_01D3;
					case 4:
						goto IL_0136;
					case 5:
					{
						int[] array = new int[A_0.ᜃ];
						num3 = 1;
						continue;
					}
					case 6:
						if (true)
						{
						}
						goto IL_0099;
					case 7:
					{
						int[] array;
						if (array[(int)num4] != array[0])
						{
							num3 = 11;
							continue;
						}
						num4 += 1;
						goto IL_0191;
					}
					case 8:
					{
						int[] array;
						A_1 = array[0];
						flag = true;
						num3 = 0;
						continue;
					}
					case 9:
						if (this.ᜀ(A_0, (int)num2))
						{
							num3 = 5;
							continue;
						}
						return flag;
					case 10:
					{
						int num5 = (int)num2;
						num3 = 3;
						continue;
					}
					case 11:
						sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("쾋\uef8dﺏﲑﮓ\ue295뢗\uf299ﶛ\uf09d쒟캡솣蚥첧쎩쪫좭햯삱톳\ud8b5첷骹첻\udbbd늿\uefc1럃Ʂꗇ뫉ꃋꯍ\uf0cfꓑ뗓뫕귗뿙꿛ﻝ蛟跡難웥軧菩觫苭铯틱훳践죷蟹\udefb", num), new object[] { this.ᜂ(A_0.ᜁ).ᜅ() });
						flag2 = true;
						num3 = 4;
						continue;
					case 12:
					{
						int num5 = A_0.ᜃ;
						num3 = 13;
						continue;
					}
					case 13:
					{
						int num5;
						if ((int)num2 < num5)
						{
							num3 = 10;
							continue;
						}
						goto IL_01D3;
					}
					case 14:
						goto IL_0136;
					case 15:
					{
						int num5;
						if ((int)num4 >= num5)
						{
							num3 = 14;
							continue;
						}
						num3 = 7;
						continue;
					}
					case 16:
						if (!flag2)
						{
							num3 = 8;
							continue;
						}
						return flag;
					}
					break;
					IL_0099:
					num3 = 15;
					continue;
					IL_0136:
					num3 = 16;
					continue;
					IL_0191:
					num3 = 2;
					continue;
					IL_01D3:
					flag2 = false;
					num4 = 1;
					num3 = 6;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x06001786 RID: 6022 RVA: 0x0011D568 File Offset: 0x0011C568
	private bool ᜀ(spr\u242F A_0, out double A_1)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				IL_0064:
				A_1 = 0.0;
				short num2 = this.ᜣ.ᜏ;
				flag = false;
				for (;;)
				{
					IL_007D:
					int num3 = 11;
					for (;;)
					{
						ushort num5;
						bool flag2;
						switch (num3)
						{
						case 0:
						{
							double[] array;
							if (this.ᜀ(A_0, array))
							{
								num3 = 14;
								continue;
							}
							return flag;
						}
						case 1:
						{
							int num4 = (int)num2;
							num3 = 10;
							continue;
						}
						case 2:
						{
							int num4;
							if ((int)num5 >= num4)
							{
								num3 = 13;
								continue;
							}
							num3 = 16;
							continue;
						}
						case 3:
						{
							double[] array;
							A_1 = array[0];
							flag = true;
							num3 = 8;
							continue;
						}
						case 4:
							if (!flag2)
							{
								num3 = 3;
								continue;
							}
							return flag;
						case 5:
							sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("첎\uf090ﶒﮔ\uf896\ued98뮚\uf59cﺞ쾠잢즤슦覨쾪쒬즮ힰ횲잴튶ힸ쾺鶼쾾꓀뇂\ue8c4듆\ua8c8ꛊ뷌ꏎ듐\uf3d2ꏔ뛖뗘껚룜곞쇠藢諤闦짨跪蓬諮鷰韲헴헶苸쯺胼\uddfe", num), new object[] { this.ᜂ(A_0.ᜁ).ᜅ() });
							flag2 = true;
							num3 = 7;
							continue;
						case 6:
							goto IL_00AC;
						case 7:
							goto IL_0149;
						case 8:
							return flag;
						case 9:
						{
							int num4;
							if ((int)num2 < num4)
							{
								num3 = 1;
								continue;
							}
							goto IL_01E9;
						}
						case 10:
							goto IL_01E9;
						case 11:
							if (this.ᜀ(A_0, (int)num2))
							{
								num3 = 15;
								continue;
							}
							return flag;
						case 12:
							goto IL_00AC;
						case 13:
							goto IL_0149;
						case 14:
						{
							int num4 = A_0.ᜃ;
							num3 = 9;
							continue;
						}
						case 15:
						{
							if (true)
							{
							}
							double[] array = new double[A_0.ᜃ];
							num3 = 0;
							continue;
						}
						case 16:
						{
							double[] array;
							if (array[(int)num5] != array[0])
							{
								num3 = 5;
								continue;
							}
							num5 += 1;
							num3 = 12;
							continue;
						}
						}
						goto IL_0064;
						IL_00AC:
						num3 = 2;
						continue;
						IL_0149:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_007D;
						default:
							if (false)
							{
							}
							num3 = 4;
							continue;
						}
						IL_01E9:
						flag2 = false;
						num5 = 1;
						num3 = 6;
					}
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x06001787 RID: 6023 RVA: 0x0011D7B8 File Offset: 0x0011C7B8
	private bool ᜀ(spr\u242F A_0, int A_1, ref int[] A_2)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				if (true)
				{
				}
				this.ᜀ(A_0, A_1);
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (flag)
						{
							num = 14;
							continue;
						}
						return flag;
					case 1:
						A_2 = new int[A_1];
						num = 13;
						continue;
					case 2:
						return flag;
					case 3:
					{
						int num2;
						if (num2 < A_1)
						{
							num = 25;
							continue;
						}
						return flag;
					}
					case 4:
						if (A_2 == null)
						{
							goto IL_00A7;
						}
						Array.Clear(A_2, 0, A_2.Length);
						num = 24;
						continue;
					case 5:
						num = 19;
						continue;
					case 6:
						return flag;
					case 7:
					{
						int num3;
						if (num3 >= A_0.ᜃ)
						{
							num = 22;
							continue;
						}
						short[] array;
						A_2[num3] = (int)array[num3];
						num3++;
						num = 8;
						continue;
					}
					case 8:
						goto IL_0295;
					case 9:
						if (A_1 != A_0.ᜃ)
						{
							num = 26;
							continue;
						}
						flag = this.ᜀ(A_0, A_2);
						num = 6;
						continue;
					case 10:
					{
						int num3 = 0;
						num = 16;
						continue;
					}
					case 11:
						goto IL_01FB;
					case 12:
						if (A_0.ᜂ == TiffType.SHORT)
						{
							num = 23;
							continue;
						}
						num = 9;
						continue;
					case 13:
						goto IL_026A;
					case 14:
					{
						int num2 = 0;
						num = 18;
						continue;
					}
					case 15:
					{
						int num2;
						if (num2 >= A_0.ᜃ)
						{
							num = 5;
							continue;
						}
						int[] array2;
						A_2[num2] = array2[num2];
						num2++;
						num = 11;
						continue;
					}
					case 16:
						goto IL_0295;
					case 17:
						num = 7;
						continue;
					case 18:
						goto IL_01FB;
					case 19:
						return flag;
					case 20:
						if (!flag)
						{
							return flag;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A7;
						default:
							if (false)
							{
							}
							num = 10;
							continue;
						}
						break;
					case 21:
					{
						int num3;
						if (num3 < A_1)
						{
							num = 17;
							continue;
						}
						return flag;
					}
					case 22:
						num = 2;
						continue;
					case 23:
					{
						short[] array = new short[A_0.ᜃ];
						flag = this.ᜀ(A_0, array);
						num = 20;
						continue;
					}
					case 24:
						goto IL_026A;
					case 25:
						num = 15;
						continue;
					case 26:
					{
						int[] array2 = new int[A_0.ᜃ];
						flag = this.ᜀ(A_0, array2);
						num = 0;
						continue;
					}
					}
					break;
					IL_00A7:
					num = 1;
					continue;
					IL_01FB:
					num = 3;
					continue;
					IL_026A:
					flag = false;
					num = 12;
					continue;
					IL_0295:
					num = 21;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x06001788 RID: 6024 RVA: 0x0011DAC0 File Offset: 0x0011CAC0
	private bool ᜀ(spr\u242F A_0, int A_1, ref uint[] A_2)
	{
		bool flag;
		for (;;)
		{
			int[] array = null;
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (!flag)
					{
						return flag;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0060;
					default:
						if (false)
						{
						}
						num = 7;
						continue;
					}
					break;
				case 1:
					return flag;
				case 2:
					array = new int[A_2.Length];
					num = 6;
					continue;
				case 3:
					goto IL_0082;
				case 4:
					if (A_2 != null)
					{
						num = 2;
						continue;
					}
					goto IL_00A6;
				case 5:
					goto IL_0060;
				case 6:
					goto IL_00A6;
				case 7:
					num = 5;
					continue;
				case 8:
					A_2 = new uint[array.Length];
					num = 3;
					continue;
				}
				break;
				IL_0060:
				if (A_2 == null)
				{
					num = 8;
					continue;
				}
				IL_0082:
				Buffer.BlockCopy(array, 0, A_2, 0, array.Length * 4);
				if (true)
				{
				}
				num = 1;
				continue;
				IL_00A6:
				flag = this.ᜀ(A_0, A_1, ref array);
				num = 0;
			}
		}
		return flag;
	}

	// Token: 0x06001789 RID: 6025 RVA: 0x0011DBC4 File Offset: 0x0011CBC4
	private bool ᜀ(spr\u242F A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 9;
			bool flag;
			for (;;)
			{
				int[] array2;
				switch (num)
				{
				case 0:
					goto IL_01DB;
				case 1:
					return true;
				case 2:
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
						float[] array;
						flag = this.ᜀ(A_0.ᜁ, new object[] { array });
						num = 4;
						continue;
					}
					}
					break;
				case 3:
					goto IL_0099;
				case 4:
					goto IL_0193;
				case 5:
				{
					float[] array = new float[A_0.ᜃ];
					int num2 = 0;
					num = 10;
					continue;
				}
				case 6:
				{
					bool flag2 = this.ᜁ(A_0);
					num = 7;
					continue;
				}
				case 7:
				{
					bool flag2;
					if (flag2)
					{
						num = 12;
						continue;
					}
					goto IL_01DB;
				}
				case 8:
				{
					int num2;
					if (num2 >= A_0.ᜃ)
					{
						num = 2;
						continue;
					}
					float[] array;
					array[num2] = (float)array2[num2];
					num2++;
					num = 13;
					continue;
				}
				case 10:
					goto IL_00E1;
				case 11:
					goto IL_0099;
				case 12:
				{
					int num3 = 0;
					num = 11;
					continue;
				}
				case 13:
					goto IL_00E1;
				case 14:
					if (flag)
					{
						num = 5;
						continue;
					}
					return flag;
				case 15:
				{
					int num3;
					if (num3 >= this.ᜣ.ᜩ.Length)
					{
						if (true)
						{
						}
						num = 0;
						continue;
					}
					num = 16;
					continue;
				}
				case 16:
				{
					int num3;
					if (this.ᜣ.ᜩ[num3] > 1f)
					{
						num = 1;
						continue;
					}
					num3++;
					num = 3;
					continue;
				}
				}
				if (A_0.ᜂ == TiffType.RATIONAL)
				{
					num = 6;
					continue;
				}
				goto IL_01DB;
				IL_0099:
				num = 15;
				continue;
				IL_00E1:
				num = 8;
				continue;
				IL_01DB:
				A_0.ᜂ = TiffType.LONG;
				array2 = new int[A_0.ᜃ];
				flag = this.ᜀ(A_0, array2);
				A_0.ᜂ = TiffType.RATIONAL;
				num = 14;
			}
			IL_0193:
			return flag;
		}
		}
	}

	// Token: 0x0600178A RID: 6026 RVA: 0x0011DDFC File Offset: 0x0011CDFC
	private void ᜈ()
	{
		switch (0)
		{
		default:
		{
			int num5;
			uint num6;
			uint[] array;
			uint[] array2;
			for (;;)
			{
				uint num = this.ᜣ.ᜣ[0];
				uint num2 = this.ᜣ.ᜢ[0];
				int num3 = this.ᜑ(1);
				int num4 = 0;
				for (;;)
				{
					uint num7;
					int num8;
					switch (num4)
					{
					case 0:
						if (num3 > 8192)
						{
							num4 = 6;
							continue;
						}
						num4 = 13;
						continue;
					case 1:
						goto IL_0111;
					case 2:
						goto IL_01AD;
					case 3:
						goto IL_01D0;
					case 4:
						if (num5 >= this.ᜣ.ᜐ)
						{
							num4 = 16;
							continue;
						}
						num6 = sprὋ.ᜀ(num, num7);
						num4 = 8;
						continue;
					case 5:
						if (num7 > num)
						{
							num4 = 14;
							continue;
						}
						goto IL_0111;
					case 6:
						goto IL_01E8;
					case 7:
						goto IL_01FB;
					case 8:
						if (num6 == 0U)
						{
							num4 = 15;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01E8;
						default:
							if (false)
							{
							}
							array = new uint[num6];
							array2 = new uint[num6];
							num8 = 0;
							num4 = 10;
							continue;
						}
						break;
					case 9:
						if ((long)num8 >= (long)((ulong)num6))
						{
							num4 = 3;
							continue;
						}
						num4 = 5;
						continue;
					case 10:
						goto IL_01AD;
					case 11:
						num5 = 8192 / num3;
						num7 = (uint)(num3 * num5);
						num4 = 7;
						continue;
					case 12:
						goto IL_01FB;
					case 13:
						if (num3 > 0)
						{
							if (true)
							{
							}
							num4 = 11;
							continue;
						}
						return;
					case 14:
						num7 = num;
						num4 = 1;
						continue;
					case 15:
						return;
					case 16:
						return;
					}
					break;
					IL_0111:
					array[num8] = num7;
					array2[num8] = num2;
					num2 += num7;
					num -= num7;
					num8++;
					num4 = 2;
					continue;
					IL_01AD:
					num4 = 9;
					continue;
					IL_01E8:
					num7 = (uint)num3;
					num5 = 1;
					num4 = 12;
					continue;
					IL_01FB:
					num4 = 4;
				}
			}
			return;
			IL_01D0:
			this.ᜣ.ᜡ = (int)num6;
			this.ᜣ.ᜠ = (int)num6;
			this.ᜀ(TiffTag.ROWSPERSTRIP, new object[] { num5 });
			this.ᜣ.ᜣ = array;
			this.ᜣ.ᜢ = array2;
			this.ᜣ.ᜤ = true;
			return;
		}
		}
	}

	// Token: 0x0600178B RID: 6027 RVA: 0x0011E094 File Offset: 0x0011D094
	internal static int ᜁ(int A_0, int A_1)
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
		return sprὋ.ᜀ(A_0, A_1) * A_1;
	}

	// Token: 0x0600178C RID: 6028 RVA: 0x0011E0D8 File Offset: 0x0011D0D8
	internal static int ᜀ(int A_0, int A_1)
	{
		long num = ((long)A_0 + ((long)A_1 - 1L)) / (long)A_1;
		if (num > 2147483647L)
		{
			for (;;)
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
					goto IL_0035;
				}
			}
			IL_0035:
			if (false)
			{
			}
			return 0;
		}
		return (int)num;
	}

	// Token: 0x0600178D RID: 6029 RVA: 0x0011E130 File Offset: 0x0011D130
	internal static uint ᜀ(uint A_0, uint A_1)
	{
		long num = (long)(((ulong)A_0 + ((ulong)A_1 - 1UL)) / (ulong)A_1);
		if (num <= (long)((ulong)(-1)))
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
				return (uint)num;
			}
		}
		return 0U;
	}

	// Token: 0x0600178E RID: 6030 RVA: 0x0011E184 File Offset: 0x0011D184
	private int ᜊ(byte[] A_0, int A_1, int A_2)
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
		return this.ᝈ.ᜀ(this.ᜮ, A_0, A_1, A_2);
	}

	// Token: 0x0600178F RID: 6031 RVA: 0x0011E1D4 File Offset: 0x0011D1D4
	private long ᜀ(long A_0, SeekOrigin A_1)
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
		return this.ᝈ.ᜀ(this.ᜮ, A_0, A_1);
	}

	// Token: 0x06001790 RID: 6032 RVA: 0x0011E224 File Offset: 0x0011D224
	private long ᜇ()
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
		return this.ᝈ.ᜁ(this.ᜮ);
	}

	// Token: 0x06001791 RID: 6033 RVA: 0x0011E270 File Offset: 0x0011D270
	private bool ᜅ(byte[] A_0, int A_1)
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
		return this.ᜊ(A_0, 0, A_1) == A_1;
	}

	// Token: 0x06001792 RID: 6034 RVA: 0x0011E2B8 File Offset: 0x0011D2B8
	private bool ᜁ(out short A_0)
	{
		bool flag;
		for (;;)
		{
			byte[] array = new byte[2];
			flag = this.ᜅ(array, 2);
			A_0 = 0;
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					A_0 = (short)(array[0] & byte.MaxValue);
					A_0 += (short)((array[1] & byte.MaxValue) << 8);
					num = 1;
					continue;
				case 1:
					return flag;
				case 2:
					if (!flag)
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
						num = 0;
						continue;
					}
					break;
				}
				break;
			}
		}
		return flag;
	}

	// Token: 0x06001793 RID: 6035 RVA: 0x0011E35C File Offset: 0x0011D35C
	private bool ᜁ(out uint A_0)
	{
		bool flag;
		for (;;)
		{
			IL_0018:
			int num;
			flag = this.ᜃ(out num);
			for (;;)
			{
				IL_0021:
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0021;
						}
						if (false)
						{
						}
						if (true)
						{
						}
						A_0 = (uint)num;
						num2 = 2;
						continue;
					case 1:
						return flag;
					case 2:
						return flag;
					case 3:
						if (flag)
						{
							num2 = 0;
							continue;
						}
						A_0 = 0U;
						num2 = 1;
						continue;
					}
					goto IL_0018;
				}
			}
		}
		return flag;
	}

	// Token: 0x06001794 RID: 6036 RVA: 0x0011E3E8 File Offset: 0x0011D3E8
	private bool ᜃ(out int A_0)
	{
		bool flag;
		for (;;)
		{
			byte[] array = new byte[4];
			flag = this.ᜅ(array, 4);
			A_0 = 0;
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return flag;
				case 1:
					A_0 = (int)(array[0] & byte.MaxValue);
					A_0 += (int)(array[1] & byte.MaxValue) << 8;
					A_0 += (int)(array[2] & byte.MaxValue) << 16;
					A_0 += (int)array[3] << 24;
					num = 0;
					continue;
				case 2:
					if (!flag)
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
						num = 1;
						continue;
					}
					break;
				}
				break;
			}
		}
		return flag;
	}

	// Token: 0x06001795 RID: 6037 RVA: 0x0011E4A4 File Offset: 0x0011D4A4
	private bool ᜀ(spr\u242F[] A_0, short A_1)
	{
		int num = 0;
		switch (num)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				int num2 = 12;
				int num3 = num2 * (int)A_1;
				byte[] array = new byte[num3];
				flag = this.ᜅ(array, num3);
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
					num = 1;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						return flag;
					case 1:
						if (flag)
						{
							num = 2;
							continue;
						}
						return flag;
					case 2:
						sprὋ.ᜀ(A_0, A_1, array, 0);
						num = 0;
						continue;
					}
					break;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x06001796 RID: 6038 RVA: 0x0011E548 File Offset: 0x0011D548
	private static void ᜀ(spr\u242F[] A_0, short A_1, byte[] A_2, int A_3)
	{
		for (;;)
		{
			int num = A_3;
			int num2 = 0;
			int num3 = 3;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					IL_00C8:
					goto IL_0026;
				case 1:
				{
					if (num2 >= (int)A_1)
					{
						num3 = 2;
						continue;
					}
					spr\u242F spr_u242F = new spr\u242F();
					spr_u242F.ᜁ = (TiffTag)((ushort)sprὋ.ᜀ(A_2, num));
					num += 2;
					spr_u242F.ᜂ = (TiffType)sprὋ.ᜀ(A_2, num);
					num += 2;
					spr_u242F.ᜃ = sprὋ.ᜁ(A_2, num);
					num += 4;
					spr_u242F.ᜄ = (uint)sprὋ.ᜁ(A_2, num);
					num += 4;
					A_0[num2] = spr_u242F;
					num2++;
					num3 = 0;
					continue;
				}
				case 2:
					return;
				case 3:
					goto IL_0026;
				}
				break;
				IL_0026:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00C8;
				default:
					if (false)
					{
					}
					num3 = 1;
					break;
				}
			}
		}
	}

	// Token: 0x06001797 RID: 6039 RVA: 0x0011E624 File Offset: 0x0011D624
	private bool ᜀ(ref sprℰ A_0)
	{
		bool flag;
		for (;;)
		{
			flag = this.ᜁ(out A_0.ᜄ);
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 1;
						continue;
					}
					goto IL_007D;
				case 1:
					goto IL_0098;
				case 2:
					goto IL_007D;
				case 3:
					if (flag)
					{
						num = 5;
						continue;
					}
					return flag;
				case 4:
					return flag;
				case 5:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0098;
					default:
						if (false)
						{
						}
						flag = this.ᜁ(out A_0.ᜆ);
						num = 4;
						continue;
					}
					break;
				}
				break;
				IL_007D:
				num = 3;
				continue;
				IL_0098:
				flag = this.ᜁ(out A_0.ᜅ);
				num = 2;
			}
		}
		return flag;
	}

	// Token: 0x06001798 RID: 6040 RVA: 0x0011E6F0 File Offset: 0x0011D6F0
	private bool ᜀ(long A_0)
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
		return this.ᜀ(A_0, SeekOrigin.Begin) == A_0;
	}

	// Token: 0x06001799 RID: 6041 RVA: 0x0011E738 File Offset: 0x0011D738
	private bool ᜀ(int A_0, short A_1)
	{
		int num = 11;
		int num2 = 25;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00CA;
			case 1:
				num2 = 12;
				continue;
			case 2:
				if (!this.ᜨ.ᜄ(A_0 - this.ᜤ))
				{
					num2 = 16;
					continue;
				}
				this.ᜤ = A_0;
				num2 = 5;
				continue;
			case 3:
				goto IL_01FB;
			case 4:
			{
				int num3 = A_0 / this.ᜣ.ᜐ;
				num2 = 0;
				continue;
			}
			case 5:
				goto IL_025B;
			case 6:
			{
				int num3 = (int)A_1 * this.ᜣ.ᜠ + A_0 / this.ᜣ.ᜐ;
				num2 = 24;
				continue;
			}
			case 7:
				if (true)
				{
				}
				if (A_0 < this.ᜤ)
				{
					num2 = 1;
					continue;
				}
				goto IL_0137;
			case 8:
				goto IL_00A1;
			case 9:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01FB;
				default:
					if (false)
					{
					}
					num2 = 2;
					continue;
				}
				break;
			case 10:
			{
				if (this.ᜣ.ᜐ != -1)
				{
					num2 = 4;
					continue;
				}
				int num3 = 0;
				num2 = 22;
				continue;
			}
			case 11:
				num2 = 26;
				continue;
			case 12:
			{
				int num3;
				if (!this.ᜉ(num3))
				{
					num2 = 23;
					continue;
				}
				goto IL_0137;
			}
			case 13:
				if (this.ᜣ.\u1718 == PlanarConfig.SEPARATE)
				{
					num2 = 21;
					continue;
				}
				num2 = 10;
				continue;
			case 14:
				goto IL_00CA;
			case 15:
				if (A_1 >= this.ᜣ.ᜏ)
				{
					num2 = 19;
					continue;
				}
				num2 = 3;
				continue;
			case 16:
				return false;
			case 17:
				if (A_0 != this.ᜤ)
				{
					num2 = 9;
					continue;
				}
				return true;
			case 18:
				return false;
			case 19:
				goto IL_019E;
			case 20:
			{
				int num3;
				if (num3 != this.ᜥ)
				{
					num2 = 11;
					continue;
				}
				num2 = 7;
				continue;
			}
			case 21:
				num2 = 15;
				continue;
			case 22:
				goto IL_00CA;
			case 23:
				return false;
			case 24:
				goto IL_00CA;
			case 26:
			{
				int num3;
				if (!this.\u1715(num3))
				{
					num2 = 18;
					continue;
				}
				goto IL_0137;
			}
			}
			if (A_0 >= this.ᜣ.ᜂ)
			{
				num2 = 8;
				continue;
			}
			num2 = 13;
			continue;
			IL_00CA:
			num2 = 20;
			continue;
			IL_0137:
			num2 = 17;
			continue;
			IL_01FB:
			if (this.ᜣ.ᜐ != -1)
			{
				num2 = 6;
			}
			else
			{
				int num3 = 0;
				num2 = 14;
			}
		}
		IL_00A1:
		sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("\uf288뮊\uf08c떎놐솒杖\ue096릘\uf49a\ue89c\ueb9e膠첢쎤螦\udba8쪪쎬좮풰龲閴\udab6\ud8b8쎺鶼쒾\uf0c0뻂", num), new object[]
		{
			A_0,
			this.ᜣ.ᜂ
		});
		return false;
		IL_019E:
		sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("\uf288뮊\uf08c떎놐삒\uf494殺\ue998\uf79a\uf89c뾞캠횢톤螦욨춪趬\uddae킰\uddb2튴튶閸鮺킼\udebe맀\ue3c2뻄\uf6c6듈", num), new object[]
		{
			A_1,
			this.ᜣ.ᜏ
		});
		return false;
		IL_025B:
		return true;
	}

	// Token: 0x0600179A RID: 6042 RVA: 0x0011EAC8 File Offset: 0x0011DAC8
	private int ᜁ(int A_0, byte[] A_1, int A_2, int A_3, string A_4)
	{
		int num = 1;
		int num2 = 2;
		int num3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (num3 != A_3)
				{
					if (true)
					{
					}
					num2 = 1;
					continue;
				}
				return A_3;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0029;
				}
				goto Block_2;
			case 3:
				goto IL_004A;
			}
			IL_0029:
			if (!this.ᜀ((long)((ulong)this.ᜣ.ᜢ[A_0])))
			{
				num2 = 3;
			}
			else
			{
				num3 = this.ᜊ(A_1, A_2, A_3);
				num2 = 0;
			}
		}
		IL_004A:
		sprὋ.ᜁ(this, this.ᜮ, A_4, PdfNamedAction.b("Ѿ놀ﺂ뾄Ꞇ\uda88\uee8a\ue88c\ue48e놐\uf692\ue794\ue596\uf698\ue99a붜ﺞ햠莢횤쒦좨얪솬욮\udfb0횲閴첶袸욺醼龾닀럂럄껆마\uebca뛌\ufdce곐", num), new object[] { this.ᜟ, this.ᜤ, A_0 });
		return -1;
		Block_2:
		if (false)
		{
		}
		sprὋ.ᜁ(this, this.ᜮ, A_4, PdfNamedAction.b("Ѿ놀ﺂ뾄Ꞇ\udb88\uee8a\uec8c\ueb8e놐\uf692\ue794\ue596\uf698\ue99a붜ﺞ햠莢횤쒦좨얪솬욮\udfb0횲閴첶袸욺蚼龾ꛀ곂뇄\ue7c6니流냌\uefce돐\uaad2ꇔ닖\uaad8\uf7da\ufddc뫞駠鏢胤蓦鷨軪觬쿮諰샲裴", num), new object[] { this.ᜟ, this.ᜤ, num3, A_3 });
		return -1;
	}

	// Token: 0x0600179B RID: 6043 RVA: 0x0011EC18 File Offset: 0x0011DC18
	private int ᜀ(int A_0, byte[] A_1, int A_2, int A_3, string A_4)
	{
		int num = 17;
		int num2 = 2;
		int num3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0029;
				}
				goto Block_2;
			case 1:
				goto IL_004A;
			case 3:
				if (num3 != A_3)
				{
					num2 = 0;
					continue;
				}
				return A_3;
			}
			IL_0029:
			if (!this.ᜀ((long)((ulong)this.ᜣ.ᜢ[A_0])))
			{
				num2 = 1;
			}
			else
			{
				num3 = this.ᜊ(A_1, A_2, A_3);
				num2 = 3;
			}
		}
		IL_004A:
		sprὋ.ᜁ(this, this.ᜮ, A_4, PdfNamedAction.b("\uf48eꆐ\uee92꾔랖쪘ﺚ\uf89c\uf49e膠욢\ud7a4햦욨\ud9aa趬캮얰鎲잴\ud8b6캸鮺욼躾변\uefc2\ue5c4꓆ꛈꟊ\uedcc듎\ue3d0껒倫\uf7d6귘닚뇜뫞쇠飢훤髦", num), new object[] { this.ᜟ, this.ᜤ, this.\u173D, A_0 });
		return -1;
		Block_2:
		if (false)
		{
		}
		sprὋ.ᜁ(this, this.ᜮ, A_4, PdfNamedAction.b("\uf48eꆐ\uee92꾔랖쮘ﺚﲜﮞ膠욢\ud7a4햦욨\ud9aa趬캮얰鎲잴\ud8b6캸鮺욼躾변\uefc2\ue5c4꓆ꛈꟊ\uedcc듎\ue3d0껒\ueed4\uf7d6뻘듚\ua9dc\uffde髠탢飤쟦诨鋪駬諮苰\udff2헴鋶臸诺飼鳾甀昂愄✆爈㼊瀌", num), new object[] { this.ᜟ, this.ᜤ, this.\u173D, num3, A_3 });
		return -1;
	}

	// Token: 0x0600179C RID: 6044 RVA: 0x0011ED84 File Offset: 0x0011DD84
	private bool ᜉ(int A_0)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return false;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					goto IL_00F0;
				}
				break;
			case 1:
				this.ᜭ = 0;
				num = 2;
				continue;
			case 2:
				goto IL_005D;
			case 4:
				if (!this.ᜨ.ᜌ())
				{
					num = 6;
					continue;
				}
				this.ᜡ |= TiffFlags.CODERSETUP;
				num = 0;
				continue;
			case 5:
				goto IL_00EC;
			case 6:
				return false;
			case 7:
				if ((this.ᜡ & TiffFlags.NOREADRAW) == TiffFlags.NOREADRAW)
				{
					num = 1;
					continue;
				}
				this.ᜭ = (int)this.ᜣ.ᜣ[A_0];
				num = 5;
				continue;
			case 8:
				num = 4;
				continue;
			}
			if ((this.ᜡ & TiffFlags.CODERSETUP) != TiffFlags.CODERSETUP)
			{
				num = 8;
				continue;
			}
			IL_00F0:
			this.ᜥ = A_0;
			this.ᜤ = A_0 % this.ᜣ.ᜠ * this.ᜣ.ᜐ;
			this.ᜬ = 0;
			num = 7;
		}
		IL_005D:
		IL_00EC:
		return this.ᜨ.ᜁ((short)(A_0 / this.ᜣ.ᜠ));
	}

	// Token: 0x0600179D RID: 6045 RVA: 0x0011EEF8 File Offset: 0x0011DEF8
	private bool ᜈ(int A_0)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if ((this.ᜡ & TiffFlags.NOREADRAW) == TiffFlags.NOREADRAW)
				{
					num = 4;
					continue;
				}
				this.ᜭ = (int)this.ᜣ.ᜣ[A_0];
				num = 7;
				continue;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return false;
				default:
					if (false)
					{
					}
					goto IL_00F3;
				}
				break;
			case 2:
				goto IL_0065;
			case 4:
				this.ᜭ = 0;
				num = 2;
				continue;
			case 5:
				num = 8;
				continue;
			case 6:
				return false;
			case 7:
				goto IL_00EC;
			case 8:
				if (!this.ᜨ.ᜌ())
				{
					num = 6;
					continue;
				}
				this.ᜡ |= TiffFlags.CODERSETUP;
				num = 1;
				continue;
			}
			if ((this.ᜡ & TiffFlags.CODERSETUP) != TiffFlags.CODERSETUP)
			{
				if (true)
				{
				}
				num = 5;
				continue;
			}
			IL_00F3:
			this.ᜦ = A_0;
			this.ᜤ = A_0 % sprὋ.ᜀ(this.ᜣ.ᜁ, this.ᜣ.ᜄ) * this.ᜣ.ᜅ;
			this.\u173D = A_0 % sprὋ.ᜀ(this.ᜣ.ᜂ, this.ᜣ.ᜅ) * this.ᜣ.ᜄ;
			this.ᜬ = 0;
			num = 0;
		}
		IL_0065:
		IL_00EC:
		return this.ᜨ.ᜁ((short)(A_0 / this.ᜣ.ᜠ));
	}

	// Token: 0x0600179E RID: 6046 RVA: 0x0011F0B0 File Offset: 0x0011E0B0
	private bool ᜃ(bool A_0)
	{
		int num = 2;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, A_0 ? PdfNamedAction.b("썿\ue381\uea83ꚅ\ue687\ue589\uf88b꺍\ue28f\uf791\uf593\uf295뢗\uee99\uf59b\uf29d얟톡蒣삥\udaa7얩솫躭톯銱잳습쪷펹첻캽ꖿꛁ\ue4c3꿅ꗇꯉꯋꯍ", num) : PdfNamedAction.b("썿\ue381\uea83ꚅ\ue687\ue589\uf88b꺍\ue28f\uf791\uf593\uf295뢗\ue999ﾛﾝ캟캡춣좥춧\ud9a9貫좭슯\uddb1\ud9b3隵\ud9b7骹좻ힽ겿ꟁꃃ\ue6c5ꇇꟉ귋꧍뗏", num), new object[0]);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0076;
				default:
					if (false)
					{
					}
					num2 = 2;
					continue;
				}
				break;
			case 1:
				if (A_0 ^ this.ᜧ())
				{
					num2 = 3;
					continue;
				}
				goto IL_0103;
			case 2:
				return false;
			case 3:
				num2 = 0;
				continue;
			case 4:
				goto IL_004C;
			}
			if (this.ᜠ == 1)
			{
				num2 = 4;
				continue;
			}
			IL_0076:
			num2 = 1;
		}
		IL_004C:
		sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("왿\ueb81\ue883\ue385ꢇ\ue489\ue38b揄낏\ufd91\ue493\uf395\uf697몙瀞\uf19d튟芡횣쎥즧캩얫삭\ud7af", num), new object[0]);
		return false;
		IL_0103:
		if (true)
		{
		}
		return true;
	}

	// Token: 0x0600179F RID: 6047 RVA: 0x0011F1CC File Offset: 0x0011E1CC
	private static void ᜉ(byte[] A_0, int A_1, int A_2)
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
		short[] array = sprὋ.ᜂ(A_0, A_1, A_2);
		sprὋ.ᜀ(array, A_2 / 2);
		sprὋ.ᜀ(array, 0, A_2 / 2, A_0, A_1);
	}

	// Token: 0x060017A0 RID: 6048 RVA: 0x0011F228 File Offset: 0x0011E228
	private static void ᜈ(byte[] A_0, int A_1, int A_2)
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
		sprὋ.ᜅ(A_0, A_1, A_2 / 3);
	}

	// Token: 0x060017A1 RID: 6049 RVA: 0x0011F270 File Offset: 0x0011E270
	private static void ᜇ(byte[] A_0, int A_1, int A_2)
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
		int[] array = sprὋ.ᜃ(A_0, A_1, A_2);
		sprὋ.ᜀ(array, A_2 / 4);
		sprὋ.ᜀ(array, 0, A_2 / 4, A_0, A_1);
	}

	// Token: 0x060017A2 RID: 6050 RVA: 0x0011F2CC File Offset: 0x0011E2CC
	private static void ᜆ(byte[] A_0, int A_1, int A_2)
	{
		switch (0)
		{
		default:
			if (true)
			{
			}
			for (;;)
			{
				int num = A_2 / 8;
				double[] array = new double[num];
				int num2 = A_1;
				int num3 = 0;
				int num4 = 2;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						return;
					case 1:
						goto IL_0102;
					case 2:
						goto IL_0102;
					case 3:
						if (num3 >= num)
						{
							num4 = 7;
							continue;
						}
						array[num3] = BitConverter.ToDouble(A_0, num2);
						num2 += 8;
						num3++;
						num4 = 1;
						continue;
					case 4:
						goto IL_00C7;
					case 5:
						goto IL_00C7;
					case 6:
					{
						int num5;
						if (num5 >= num)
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
								num4 = 0;
								continue;
							}
						}
						else
						{
							byte[] bytes = BitConverter.GetBytes(array[num5]);
							Buffer.BlockCopy(bytes, 0, A_0, num2, bytes.Length);
							num2 += bytes.Length;
							num5++;
						}
						num4 = 5;
						continue;
					}
					case 7:
					{
						sprὋ.ᜀ(array, num);
						num2 = A_1;
						int num5 = 0;
						num4 = 4;
						continue;
					}
					}
					break;
					IL_00C7:
					num4 = 6;
					continue;
					IL_0102:
					num4 = 3;
				}
			}
			return;
		}
	}

	// Token: 0x060017A3 RID: 6051 RVA: 0x0011F408 File Offset: 0x0011E408
	internal bool \u1715(int A_0)
	{
		int num = 18;
		int num2 = 5;
		int num3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (num3 > this.ᜫ)
				{
					num2 = 2;
					continue;
				}
				goto IL_0212;
			case 1:
				goto IL_0151;
			case 2:
				if (true)
				{
				}
				this.ᜥ = -1;
				num2 = 14;
				continue;
			case 3:
				return false;
			case 4:
				sprὋ.ᜂ(this.ᜪ, num3);
				num2 = 6;
				continue;
			case 6:
				goto IL_019E;
			case 7:
				num2 = 9;
				continue;
			case 8:
				if (this.ᜁ(A_0, this.ᜪ, 0, num3, PdfNamedAction.b("\uf68fﮑ\uf893歹쮗\uee99\uee9b\uf79d킟", num)) != num3)
				{
					num2 = 3;
					continue;
				}
				num2 = 10;
				continue;
			case 9:
				if ((this.ᜡ & TiffFlags.NOBITREV) != TiffFlags.NOBITREV)
				{
					num2 = 4;
					continue;
				}
				goto IL_0290;
			case 10:
				if (!this.ᜀ(this.ᜣ.ᜍ))
				{
					num2 = 7;
					continue;
				}
				goto IL_0290;
			case 11:
				if (num3 <= 0)
				{
					num2 = 1;
					continue;
				}
				num2 = 0;
				continue;
			case 12:
				num3 = (int)this.ᜣ.ᜣ[A_0];
				num2 = 11;
				continue;
			case 13:
				goto IL_028B;
			case 14:
				if ((this.ᜡ & TiffFlags.MYBUFFER) != TiffFlags.MYBUFFER)
				{
					num2 = 13;
					continue;
				}
				this.ᜆ(null, sprὋ.ᜁ(num3, 1024));
				num2 = 15;
				continue;
			case 15:
				goto IL_0212;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00BC;
			default:
				if (false)
				{
				}
				if ((this.ᜡ & TiffFlags.NOREADRAW) != TiffFlags.NOREADRAW)
				{
					num2 = 12;
					continue;
				}
				goto IL_0290;
			}
			IL_0212:
			num2 = 8;
		}
		IL_00BC:
		sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("\ueb8fꊑ\ue993겕뢗펙\uf29b\ue89d솟캡춣슥袧\ud9a9\ud8ab\udcad\ud9af슱钳풵솷캹\ud9bb麽ꎿ귁뇃\ua8c5볇\ue6c9\ueccb뷍\ua4cfꃑ뷓ꛕ\uf8d7ꇙ\ueddbꏝ", num), new object[] { num3, A_0 });
		return false;
		IL_0151:
		goto IL_00BC;
		IL_019E:
		goto IL_0290;
		IL_028B:
		sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("\uf68fﮑ\uf893歹쮗\uee99\uee9b\uf79d킟", num), PdfNamedAction.b("\ueb8fꊑ\ue993겕뢗\ude99ﶛ\uea9d솟芡욣펥캧첩즫\udcad邯욱\udbb3\ud9b5颷즹톻\udfbd겿껁\ue4c3닅Ꟈ\ueac9\ua4cbꇍ볏뛑\uf4d3ꗕ곗꣙뗛껝샟駡헣鯥", num), new object[] { this.ᜟ, A_0 });
		return false;
		IL_0290:
		return this.ᜉ(A_0);
	}

	// Token: 0x060017A4 RID: 6052 RVA: 0x0011F6AC File Offset: 0x0011E6AC
	internal bool \u1717(int A_0)
	{
		int num = 9;
		int num2 = 13;
		int num3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return false;
			case 1:
				if (num3 <= 0)
				{
					num2 = 2;
					continue;
				}
				num2 = 12;
				continue;
			case 2:
				goto IL_0151;
			case 3:
				goto IL_0212;
			case 4:
				if ((this.ᜡ & TiffFlags.MYBUFFER) != TiffFlags.MYBUFFER)
				{
					num2 = 9;
					continue;
				}
				this.ᜆ(null, sprὋ.ᜁ(num3, 1024));
				num2 = 3;
				continue;
			case 5:
				goto IL_019E;
			case 6:
				if ((this.ᜡ & TiffFlags.NOBITREV) != TiffFlags.NOBITREV)
				{
					num2 = 8;
					continue;
				}
				goto IL_0290;
			case 7:
				num3 = (int)this.ᜣ.ᜣ[A_0];
				num2 = 1;
				continue;
			case 8:
				sprὋ.ᜂ(this.ᜪ, num3);
				num2 = 5;
				continue;
			case 9:
				goto IL_028B;
			case 10:
				this.ᜦ = -1;
				num2 = 4;
				continue;
			case 11:
				if (!this.ᜀ(this.ᜣ.ᜍ))
				{
					num2 = 15;
					continue;
				}
				goto IL_0290;
			case 12:
				if (num3 > this.ᜫ)
				{
					num2 = 10;
					continue;
				}
				goto IL_0212;
			case 14:
				if (true)
				{
				}
				if (this.ᜀ(A_0, this.ᜪ, 0, num3, PdfNamedAction.b("\ue186\ue088\ue78a\ue18c\udb8e\uf890ﾒ\uf094", num)) != num3)
				{
					num2 = 0;
					continue;
				}
				num2 = 11;
				continue;
			case 15:
				num2 = 6;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00BC;
			default:
				if (false)
				{
				}
				if ((this.ᜡ & TiffFlags.NOREADRAW) != TiffFlags.NOREADRAW)
				{
					num2 = 7;
					continue;
				}
				goto IL_0290;
			}
			IL_0212:
			num2 = 14;
		}
		IL_00BC:
		sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("ﲆ릈\uf68a람꾎\ud890ﶒ\ue394\uf696\uf598\uf29a列뾞햠쪢즤슦覨즪풬\udbae풰鎲횴\ud8b6첸햺즼鎾\ue1c0럂계ꯆ곈\uebca뛌ﻎ곐", num), new object[] { num3, A_0 });
		return false;
		IL_0151:
		goto IL_00BC;
		IL_019E:
		goto IL_0290;
		IL_028B:
		sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("\ue186\ue088\ue78a\ue18c\udb8e\uf890ﾒ\uf094", num), PdfNamedAction.b("ﲆ릈\uf68a람꾎햐\uf292\ue194\uf696릘連\ue89c咽잠욢\ud7a4螦\udda8쒪슬辮슰\udeb2풴\udbb6햸鮺즼킾\ue1c0ꯂ\uaac4ꯆ귈\uebca만ꛎ뷐뛒\uf5d4곖\ue8d8ꛚ", num), new object[] { this.ᜟ, A_0 });
		return false;
		IL_0290:
		return this.ᜈ(A_0);
	}

	// Token: 0x060017A5 RID: 6053 RVA: 0x0011F950 File Offset: 0x0011E950
	private static void ᜀ(Stream A_0, sprᜃ A_1, int A_2, object A_3)
	{
		int num = 15;
		switch (0)
		{
		default:
			for (;;)
			{
				sprὋ.ᜀ(A_0, PdfNamedAction.b("권꾎\uea90ꎒ\ue894궖릘", num), new object[] { A_1.ᜅ() });
				byte[] array = A_3 as byte[];
				sbyte[] array2 = A_3 as sbyte[];
				short[] array3 = A_3 as short[];
				ushort[] array4 = A_3 as ushort[];
				int[] array5 = A_3 as int[];
				uint[] array6 = A_3 as uint[];
				float[] array7 = A_3 as float[];
				double[] array8 = A_3 as double[];
				string text = A_3 as string;
				int num2 = 0;
				int num3 = 39;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("\uf68c뾎\uec90", num), new object[] { array[num2] });
						num3 = 41;
						continue;
					case 1:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("\uf68c뾎\uec90", num), new object[] { array6[num2] });
						num3 = 17;
						continue;
					case 2:
						if (A_1.ᜆ() != TiffType.LONG)
						{
							num3 = 31;
							continue;
						}
						goto IL_054B;
					case 3:
						goto IL_0846;
					case 4:
						if (array6 != null)
						{
							num3 = 1;
							continue;
						}
						goto IL_0319;
					case 5:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("\uf68c뾎\uec90", num), new object[] { array7[num2] });
						num3 = 60;
						continue;
					case 6:
						if (A_1.ᜆ() != TiffType.SHORT)
						{
							num3 = 62;
							continue;
						}
						goto IL_0625;
					case 7:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("\uf68c뾎\uec90", num), new object[] { array5[num2] });
						goto IL_041B;
					case 8:
						if (A_1.ᜆ() != TiffType.RATIONAL)
						{
							num3 = 38;
							continue;
						}
						goto IL_0340;
					case 9:
						goto IL_051C;
					case 10:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("\uf68c뾎\uec90", num), new object[] { array8[num2] });
						num3 = 54;
						continue;
					case 11:
						if (A_1.ᜆ() == TiffType.IFD)
						{
							num3 = 64;
							continue;
						}
						num3 = 46;
						continue;
					case 12:
						goto IL_054B;
					case 13:
						if (array5 != null)
						{
							num3 = 7;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_041B;
						default:
							if (false)
							{
							}
							num3 = 4;
							continue;
						}
						break;
					case 14:
						goto IL_03CA;
					case 15:
						if (array2 != null)
						{
							num3 = 50;
							continue;
						}
						goto IL_0319;
					case 16:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("\uf68c뾎\uec90", num), new object[] { array7[num2] });
						num3 = 72;
						continue;
					case 17:
						goto IL_0319;
					case 18:
						num3 = 37;
						continue;
					case 19:
						num3 = 30;
						continue;
					case 20:
						goto IL_0319;
					case 21:
						if (array != null)
						{
							num3 = 0;
							continue;
						}
						num3 = 15;
						continue;
					case 22:
						if (A_1.ᜆ() == TiffType.SSHORT)
						{
							num3 = 48;
							continue;
						}
						num3 = 2;
						continue;
					case 23:
						goto IL_0319;
					case 24:
						if (array3 != null)
						{
							num3 = 34;
							continue;
						}
						num3 = 73;
						continue;
					case 25:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("붌\uf78e\uea90ꎒ꾔\uef96\ue498", num), new object[] { array5[num2] });
						num3 = 27;
						continue;
					case 26:
						if (array != null)
						{
							num3 = 63;
							continue;
						}
						goto IL_0319;
					case 27:
						goto IL_0319;
					case 28:
						if (A_1.ᜆ() == TiffType.UNDEFINED)
						{
							num3 = 71;
							continue;
						}
						num3 = 6;
						continue;
					case 29:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꆌ", num), new object[0]);
						num3 = 49;
						continue;
					case 30:
						if (A_1.ᜆ() == TiffType.FLOAT)
						{
							num3 = 57;
							continue;
						}
						num3 = 11;
						continue;
					case 31:
						num3 = 35;
						continue;
					case 32:
						goto IL_0319;
					case 33:
						if (array5 != null)
						{
							num3 = 25;
							continue;
						}
						num3 = 36;
						continue;
					case 34:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("\uf68c뾎\uec90", num), new object[] { array3[num2] });
						num3 = 20;
						continue;
					case 35:
						if (A_1.ᜆ() == TiffType.SLONG)
						{
							num3 = 12;
							continue;
						}
						num3 = 8;
						continue;
					case 36:
						if (array6 != null)
						{
							num3 = 45;
							continue;
						}
						goto IL_0319;
					case 37:
						if (A_1.ᜆ() == TiffType.FLOAT)
						{
							num3 = 61;
							continue;
						}
						sprὋ.ᜀ(A_0, PdfNamedAction.b("놌搜ﾐ\ue092\ue094\ue796\ue998\uf49a\uef9c\ueb9e쒠잢薤쎦좨\udfaa첬辮얰쪲어튶馸튺펼龾뇀뇂계꧆뷈跊\ua4cc\uaace뷐럒\uebd4", num), new object[0]);
						num3 = 9;
						continue;
					case 38:
						num3 = 58;
						continue;
					case 39:
						goto IL_03CA;
					case 40:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("\uf68c뾎\uec90", num), new object[] { array4[num2] });
						num3 = 68;
						continue;
					case 41:
						goto IL_0319;
					case 42:
						if (A_1.ᜆ() != TiffType.BYTE)
						{
							num3 = 43;
							continue;
						}
						goto IL_0846;
					case 43:
						num3 = 53;
						continue;
					case 44:
						goto IL_0319;
					case 45:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("붌\uf78e\uea90ꎒ꾔\uef96\ue498", num), new object[] { array6[num2] });
						num3 = 32;
						continue;
					case 46:
						if (true)
						{
						}
						if (A_1.ᜆ() == TiffType.ASCII)
						{
							num3 = 51;
							continue;
						}
						num3 = 59;
						continue;
					case 47:
						if (array7 != null)
						{
							num3 = 16;
							continue;
						}
						goto IL_0319;
					case 48:
						goto IL_0625;
					case 49:
						goto IL_0866;
					case 50:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("\uf68c뾎\uec90", num), new object[] { array2[num2] });
						num3 = 23;
						continue;
					case 51:
						num3 = 66;
						continue;
					case 52:
						goto IL_03EA;
					case 53:
						if (A_1.ᜆ() == TiffType.SBYTE)
						{
							num3 = 3;
							continue;
						}
						num3 = 28;
						continue;
					case 54:
						goto IL_0319;
					case 55:
						goto IL_090B;
					case 56:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("\uf68c뾎\uec90", num), new object[] { text });
						num3 = 55;
						continue;
					case 57:
						goto IL_0340;
					case 58:
						if (A_1.ᜆ() != TiffType.SRATIONAL)
						{
							num3 = 19;
							continue;
						}
						goto IL_0340;
					case 59:
						if (A_1.ᜆ() != TiffType.DOUBLE)
						{
							num3 = 18;
							continue;
						}
						goto IL_0645;
					case 60:
						goto IL_0319;
					case 61:
						goto IL_0645;
					case 62:
						num3 = 22;
						continue;
					case 63:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("붌\uf78e\uea90ꎒ꾔\uef96\ue498", num), new object[] { array[num2] });
						num3 = 44;
						continue;
					case 64:
						num3 = 33;
						continue;
					case 65:
						if (num2 >= A_2)
						{
							num3 = 52;
							continue;
						}
						num3 = 42;
						continue;
					case 66:
						if (text != null)
						{
							num3 = 56;
							continue;
						}
						goto IL_09C0;
					case 67:
						if (array7 != null)
						{
							num3 = 5;
							continue;
						}
						num3 = 69;
						continue;
					case 68:
						goto IL_0319;
					case 69:
						if (array8 != null)
						{
							num3 = 10;
							continue;
						}
						goto IL_0319;
					case 70:
						goto IL_0319;
					case 71:
						num3 = 26;
						continue;
					case 72:
						goto IL_0319;
					case 73:
						if (array4 != null)
						{
							num3 = 40;
							continue;
						}
						goto IL_0319;
					case 74:
						if (num2 < A_2 - 1)
						{
							num3 = 29;
							continue;
						}
						goto IL_0866;
					}
					break;
					IL_0319:
					num3 = 74;
					continue;
					IL_0340:
					num3 = 47;
					continue;
					IL_03CA:
					num3 = 65;
					continue;
					IL_041B:
					num3 = 70;
					continue;
					IL_054B:
					num3 = 13;
					continue;
					IL_0625:
					num3 = 24;
					continue;
					IL_0645:
					num3 = 67;
					continue;
					IL_0846:
					num3 = 21;
					continue;
					IL_0866:
					num2++;
					num3 = 14;
				}
			}
			IL_03EA:
			IL_051C:
			IL_090B:
			IL_09C0:
			sprὋ.ᜀ(A_0, PdfNamedAction.b("肌薎", num), new object[0]);
			return;
		}
	}

	// Token: 0x060017A6 RID: 6054 RVA: 0x00120338 File Offset: 0x0011F338
	private bool ᜀ(Stream A_0, TiffTag A_1, int A_2, object A_3)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			short[] array;
			float[] array2;
			double[] array3;
			string text;
			for (;;)
			{
				sprᨌ sprᨌ = new sprᨌ(A_3);
				array = sprᨌ.ᜀ();
				array2 = sprᨌ.ᜈ();
				array3 = sprᨌ.ᜏ();
				int num2 = 16;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("쮇잉햋얍骏", num), new object[0]);
						num2 = 37;
						continue;
					case 1:
						goto IL_06E8;
					case 2:
						if (array != null)
						{
							num2 = 3;
							continue;
						}
						return false;
					case 3:
						goto IL_05DD;
					case 4:
						goto IL_03AB;
					case 5:
						if (A_1 != TiffTag.PHOTOSHOP)
						{
							num2 = 9;
							continue;
						}
						goto IL_03D9;
					case 6:
						if (A_1 <= TiffTag.INKSET)
						{
							num2 = 34;
							continue;
						}
						num2 = 22;
						continue;
					case 7:
						if (A_1 != TiffTag.RICHTIFFIPTC)
						{
							num2 = 8;
							continue;
						}
						goto IL_02F7;
					case 8:
						goto IL_04D9;
					case 9:
						num2 = 45;
						continue;
					case 10:
						if (array2 != null)
						{
							num2 = 30;
							continue;
						}
						return false;
					case 11:
						goto IL_0606;
					case 12:
						num2 = 44;
						continue;
					case 13:
						goto IL_0488;
					case 14:
						goto IL_06E8;
					case 15:
						num2 = 26;
						continue;
					case 16:
						if (A_1 <= TiffTag.REFERENCEBLACKWHITE)
						{
							num2 = 25;
							continue;
						}
						num2 = 33;
						continue;
					case 17:
						goto IL_02F2;
					case 18:
						if (text != null)
						{
							num2 = 31;
							continue;
						}
						return false;
					case 19:
						return true;
					case 20:
						num2 = 27;
						continue;
					case 21:
						num2 = 4;
						continue;
					case 22:
						if (A_1 != TiffTag.DOTRANGE)
						{
							num2 = 15;
							continue;
						}
						num2 = 2;
						continue;
					case 23:
						if (array2 != null)
						{
							num2 = 46;
							continue;
						}
						return false;
					case 24:
					{
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꢇꪉ얋\ue08dﮏ늑잓\uf395\uec97ꂙ벛", num), new object[0]);
						InkSet inkSet = (InkSet)array[0];
						num2 = 42;
						continue;
					}
					case 25:
						num2 = 6;
						continue;
					case 26:
						if (A_1 != TiffTag.REFERENCEBLACKWHITE)
						{
							num2 = 21;
							continue;
						}
						num2 = 23;
						continue;
					case 27:
						goto IL_0614;
					case 28:
						num2 = 43;
						continue;
					case 29:
						if (A_1 != TiffTag.STONITS)
						{
							num2 = 28;
							continue;
						}
						num2 = 39;
						continue;
					case 30:
						goto IL_0594;
					case 31:
						goto IL_050E;
					case 32:
						num2 = 7;
						continue;
					case 33:
						if (A_1 <= TiffTag.RICHTIFFIPTC)
						{
							num2 = 12;
							continue;
						}
						num2 = 5;
						continue;
					case 34:
						num2 = 47;
						continue;
					case 35:
						if (A_1 != TiffTag.INKSET)
						{
							num2 = 20;
							continue;
						}
						num2 = 40;
						continue;
					case 36:
						num2 = 35;
						continue;
					case 37:
						goto IL_034B;
					case 38:
					{
						short num3;
						if (num3 >= 3)
						{
							num2 = 19;
							continue;
						}
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꢇꪉ겋꺍\ueb8fꊑ뢓꒕ꊗ\ude99\ue19b꒝肟\ud9a1閣誥鶧邩\uebab펭邯즱蚳骵趷肹\ufbbb쎽쪿", num), new object[]
						{
							num3,
							array2[(int)(2 * num3)],
							array2[(int)(2 * num3 + 1)]
						});
						num3 += 1;
						num2 = 1;
						continue;
					}
					case 39:
						if (array3 != null)
						{
							num2 = 11;
							continue;
						}
						return false;
					case 40:
						if (array != null)
						{
							num2 = 24;
							continue;
						}
						return false;
					case 41:
						num2 = 29;
						continue;
					case 42:
					{
						InkSet inkSet;
						if (inkSet == InkSet.CMYK)
						{
							num2 = 0;
							continue;
						}
						sprὋ.ᜀ(A_0, PdfNamedAction.b("\uf387몉\uf18b꺍뢏ꊑ\uec93\ued95ꦗꂙ\ue49b\ue39d覟ꢡ", num), new object[]
						{
							array[0],
							array[0]
						});
						num2 = 13;
						continue;
					}
					case 43:
						goto IL_051F;
					case 44:
						if (A_1 == TiffTag.XMLPACKET)
						{
							if (true)
							{
							}
							text = A_3 as string;
							num2 = 18;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_04D9;
						default:
							if (false)
							{
							}
							num2 = 32;
							continue;
						}
						break;
					case 45:
						if (A_1 != TiffTag.ICCPROFILE)
						{
							num2 = 41;
							continue;
						}
						goto IL_0284;
					case 46:
					{
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꢇꪉ\ude8b\ueb8d\uf68f\uf791\ue693\uf395\uf697蓮鍊뺝\ue29f캡얣얥쎧薩ﮫ욭\ud9af욱톳貵늷", num), new object[0]);
						short num3 = 0;
						num2 = 14;
						continue;
					}
					case 47:
						if (A_1 != TiffTag.WHITEPOINT)
						{
							num2 = 36;
							continue;
						}
						num2 = 10;
						continue;
					}
					break;
					IL_04D9:
					num2 = 17;
					continue;
					IL_06E8:
					num2 = 38;
				}
			}
			return false;
			IL_0284:
			sprὋ.ᜀ(A_0, PdfNamedAction.b("ꢇꪉ얋춍펏늑쒓\ue495\uf797ﲙ\uf59b\uf29d얟颡蒣骥\ud8a7\ud8a9즫\uddad햯\udcb1삳袵钷骹잻躽붿\ue2c1ꛃ뿅볇꿉뿋쓍", num), new object[] { A_2 });
			return true;
			IL_02F2:
			return false;
			IL_02F7:
			sprὋ.ᜀ(A_0, PdfNamedAction.b("ꢇꪉ\ude8b\ue78d\uf38f晴삓\udf95\ude97\udc99햛캝\uf49f\ue1a1蒣\ue2a5즧\udea9춫钭邯躱쒳쒵\uddb7즹\ud9bb킽뒿ﳁ\ue8c3\ue6c5돇韛뇋\ueecd닏ꯑꃓ돕ꯗ탙", num), new object[] { A_2 * 4 });
			return true;
			IL_034B:
			return true;
			IL_03AB:
			return false;
			IL_03D9:
			sprὋ.ᜀ(A_0, PdfNamedAction.b("ꢇꪉ\udc8b\ue68dﾏ\ue691ﮓ\ue595\uf097\uf599\uec9b뺝\ue49f쎡킣장銧誩邫\udead슯ힱ잳펵횷캹芻銽\ue0bf링\uf4c3믅\ue8c7\ua8c9뗋뫍뗏ꇑ\uded3", num), new object[] { A_2 });
			return true;
			IL_0488:
			return true;
			IL_050E:
			sprὋ.ᜀ(A_0, PdfNamedAction.b("ꢇꪉ풋쎍\udc8f슑\uf593\uf595\uf397ﾙ\ue89b뺝袟瑱\ue9a3\uf6a5袧\ue7a9즫\udaad톯횱햳습\ud9b7鎹蚻뒽", num), new object[0]);
			sprὋ.ᜀ(A_0, text.Substring(0, A_2), new object[0]);
			sprὋ.ᜀ(A_0, PdfNamedAction.b("芇", num), new object[0]);
			return true;
			IL_051F:
			return false;
			IL_0594:
			sprὋ.ᜀ(A_0, PdfNamedAction.b("ꢇꪉ\udb8b\ue68d憐\ue691\uf193뚕좗\uf599\uf59b\uf09d풟颡蒣\udda5颧邩\uebab펭鶯즱薳貵ﾷ잹뚻", num), new object[]
			{
				array2[0],
				array2[1]
			});
			return true;
			IL_05DD:
			sprὋ.ᜀ(A_0, PdfNamedAction.b("ꢇꪉ좋\ue18d\ue48f늑욓\uf795\uf697ﶙ鍊꒝肟\ud9a1钣\udba5薧톩鶫펭몯", num), new object[]
			{
				array[0],
				array[1]
			});
			return true;
			IL_0606:
			sprὋ.ᜀ(A_0, PdfNamedAction.b("ꢇꪉ\udf8b\uef8dﶏ\ue291\uf893\uf395뢗\uee99\uf39b뺝\uee9f쮡킣향袧즩쎫삭욯ힱ욳억톷햹튻麽ꚿꏁꟃ닅Ꟈ룉\uf6cb\ueecdꯏ\ue2d1\ueed3돕\uecd7ꟙ훛", num), new object[] { array3[0] });
			return true;
			IL_0614:
			return false;
		}
		}
	}

	// Token: 0x060017A7 RID: 6055 RVA: 0x00120A50 File Offset: 0x0011FA50
	private static void ᜁ(Stream A_0, string A_1)
	{
		int num = 15;
		switch (0)
		{
		default:
			for (;;)
			{
				IL_0080:
				int num2 = 0;
				int num3 = 5;
				for (;;)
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
						switch (num3)
						{
						case 0:
						{
							string text;
							int num4;
							if (text[num4] != '\0')
							{
								num3 = 13;
								continue;
							}
							sprὋ.ᜀ(A_0, PdfNamedAction.b("톌\uf48eꆐ\uee92", num), new object[] { sprὋ.ᜀ((byte)(A_1[num2] & 'ÿ')) });
							num3 = 7;
							continue;
						}
						case 1:
							goto IL_01B1;
						case 2:
							sprὋ.ᜀ(A_0, PdfNamedAction.b("\uf68c뾎\uec90", num), new object[] { A_1[num2] });
							num3 = 6;
							continue;
						case 3:
							goto IL_0223;
						case 4:
						{
							string text;
							int num4;
							if (text[num4++] != A_1[num2])
							{
								num3 = 16;
								continue;
							}
							goto IL_0223;
						}
						case 5:
							goto IL_01B1;
						case 6:
							goto IL_0131;
						case 7:
							goto IL_0131;
						case 8:
							goto IL_0131;
						case 9:
							if (A_1[num2] == '\0')
							{
								num3 = 15;
								continue;
							}
							num3 = 11;
							continue;
						case 10:
						{
							string text;
							int num4;
							if (text[num4] == '\0')
							{
								num3 = 3;
								continue;
							}
							goto IL_024C;
						}
						case 11:
						{
							if (!char.IsControl(A_1[num2]))
							{
								num3 = 2;
								continue;
							}
							string text = PdfNamedAction.b("蒌ﮎ馐\uf192颔\ue596鎘\uf59a障\ue99e", num);
							int num4 = 0;
							if (true)
							{
							}
							num3 = 14;
							continue;
						}
						case 12:
							goto IL_00CC;
						case 13:
						{
							string text;
							int num4;
							sprὋ.ᜀ(A_0, PdfNamedAction.b("톌\uf48eꆐ\uee92", num), new object[] { text[num4] });
							num3 = 8;
							continue;
						}
						case 14:
							goto IL_00CC;
						case 15:
							return;
						case 16:
						{
							int num4;
							num4++;
							num3 = 12;
							continue;
						}
						}
						goto IL_0080;
						IL_00CC:
						num3 = 10;
						continue;
						IL_0131:
						num2++;
						num3 = 1;
						continue;
						IL_01B1:
						num3 = 9;
						continue;
						IL_0223:
						num3 = 0;
						continue;
					}
					IL_024C:
					num3 = 4;
				}
			}
			return;
		}
	}

	// Token: 0x060017A8 RID: 6056 RVA: 0x00120CDC File Offset: 0x0011FCDC
	private void ᜆ()
	{
		int num = 1;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		spr\u22FB[] array = new spr\u22FB[19];
		array[0] = new spr\u22FB(this, (Compression)(-1), PdfNamedAction.b("ㅾ\uee80\uf782ꖄ\ue486\ue688\ue58a\ueb8c\ue68e\uf690\ue692\ue794\uf296ﶘ", num));
		array[1] = new spr\u21D4(this, Compression.NONE, PdfNamedAction.b("ㅾ\uee80\ued82\ue084", num));
		array[2] = new spr\u1C25(this, Compression.LZW, PdfNamedAction.b("㍾\udb80풂", num));
		array[3] = new spr\u21F3(this, Compression.PACKBITS, PdfNamedAction.b("⽾\ue080\ue082\uee84얆\ue088ﾊﺌ", num));
		array[4] = new spr\u22FB(this, Compression.THUNDERSCAN, PdfNamedAction.b("⭾\ue980\uf682\ueb84\ue386\uec88力\ude8c\uec8e\uf090ﶒ", num));
		array[5] = new spr\u22FB(this, Compression.NEXT, PdfNamedAction.b("ㅾ\ue480\udb82톄", num));
		array[6] = new spr\u1D67(this, Compression.JPEG, PdfNamedAction.b("㕾톀욂슄", num));
		array[7] = new spr\u22B6(this, Compression.OJPEG, PdfNamedAction.b("ま\ued80\ue782ꢄ\uf486ﶈ\uf28a\ue18c\uea8e놐\ud992얔튖\ude98", num));
		array[8] = new sprΩ(this, Compression.CCITTRLE, PdfNamedAction.b("㱾슀쪂톄펆ꦈ\ud98a소쪎", num));
		array[9] = new sprΩ(this, Compression.CCITTRLEW, PdfNamedAction.b("㱾슀쪂톄펆ꦈ\ud98a소쪎뺐쒒", num));
		array[10] = new sprΩ(this, Compression.CCITTFAX3, PdfNamedAction.b("㱾슀쪂톄펆ꦈ첊ﾌ\ue08e\ue490\ue392떔꒖", num));
		array[11] = new sprΩ(this, Compression.CCITTFAX4, PdfNamedAction.b("㱾슀쪂톄펆ꦈ첊ﾌ\ue08e\ue490\ue392떔ꎖ", num));
		array[12] = new spr\u22FB(this, Compression.JBIG, PdfNamedAction.b("㙾튀첂ꖄ춆쮈슊쪌", num));
		array[13] = new spr\u1FB5(this, Compression.DEFLATE, PdfNamedAction.b("㭾\ue480\ue582\ue984\ue686ﶈ\uee8a", num));
		array[14] = new spr\u1FB5(this, Compression.ADOBE_DEFLATE, PdfNamedAction.b("㹾\ue580\uec82\ue784\ue286춈\uee8a\ueb8c\ue38e\uf090\ue792\uf094", num));
		array[15] = new spr\u22FB(this, Compression.PIXARLOG, PdfNamedAction.b("⽾\ue880ﮂ\ue484\uf586얈\ue48a\uea8c", num));
		array[16] = new spr\u22FB(this, Compression.SGILOG, PdfNamedAction.b("Ȿ욀쪂즄\ue886\uee88", num));
		array[17] = new spr\u22FB(this, Compression.SGILOG24, PdfNamedAction.b("Ȿ욀쪂즄\ue886\uee88릊릌", num));
		this.ᝃ = array;
	}

	// Token: 0x060017A9 RID: 6057 RVA: 0x00120F0C File Offset: 0x0011FF0C
	private static sprὋ ᜀ(string A_0, string A_1, spr\u2325 A_2)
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
		return sprὋ.ᜀ(A_0, A_1, A_2, null);
	}

	// Token: 0x060017AA RID: 6058 RVA: 0x00120F50 File Offset: 0x0011FF50
	private static sprὋ ᜀ(string A_0, string A_1, spr\u2325 A_2, sprὋ.ᜂ A_3)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			sprὋ sprὋ;
			for (;;)
			{
				FileMode fileMode;
				FileAccess fileAccess;
				sprὋ.ᜀ(A_1, PdfNamedAction.b("콿\uf281\ue183\ue885", num), out fileMode, out fileAccess);
				FileStream fileStream = null;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (sprὋ == null)
						{
							goto IL_00A3;
						}
						sprὋ.ᝇ = fileStream;
						num2 = 3;
						continue;
					case 1:
						goto IL_0191;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A3;
						default:
							if (false)
							{
							}
							fileStream.Dispose();
							num2 = 1;
							continue;
						}
						break;
					case 3:
						return sprὋ;
					case 4:
						try
						{
							num2 = 0;
							for (;;)
							{
								switch (num2)
								{
								case 1:
									goto IL_0112;
								case 2:
									goto IL_0112;
								case 3:
									fileStream = File.Open(A_0, fileMode, fileAccess, FileShare.Read);
									num2 = 2;
									continue;
								case 4:
									goto IL_011B;
								}
								if (fileAccess == FileAccess.Read)
								{
									num2 = 3;
									continue;
								}
								fileStream = File.Open(A_0, fileMode, fileAccess);
								num2 = 1;
								continue;
								IL_0112:
								num2 = 4;
							}
							IL_011B:
							goto IL_0070;
						}
						catch (Exception ex)
						{
							sprὋ.ᜁ(PdfNamedAction.b("콿\uf281\ue183\ue885", num), PdfNamedAction.b("왿\ue381\ued83\uea85\ued87\uee89겋揄ﾏ늑ﮓ\ue695ﶗ\uf499벛릝\udb9f銡\ud9a3膥蚧誩\ud7ab龭춯", num), new object[] { A_0, ex.Message });
							return null;
						}
						return sprὋ;
						IL_0070:
						if (true)
						{
						}
						sprὋ = sprὋ.ᜀ(A_0, A_1, fileStream, new sprᯍ(), A_2, A_3);
						num2 = 0;
						continue;
					}
					break;
					IL_00A3:
					num2 = 2;
				}
			}
			return sprὋ;
			IL_0191:
			return sprὋ;
		}
		}
	}

	// Token: 0x060017AB RID: 6059 RVA: 0x00121104 File Offset: 0x00120104
	private static sprὋ ᜀ(Stream A_0, string A_1, spr\u2325 A_2, sprὋ.ᜂ A_3)
	{
		int num = 10;
		sprὋ sprὋ;
		for (;;)
		{
			sprὋ = sprὋ.ᜀ(PdfNamedAction.b("\uec87\uef89\uea8b\uef8d\ue58fﺑ\ue093뢕\uec97\uf399瀞\uf89d", num), A_1, A_0, new sprᯍ(), A_2, A_3);
			int num2 = 2;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_0059;
				case 1:
					return sprὋ;
				case 2:
					if (sprὋ == null)
					{
						num2 = 0;
						continue;
					}
					sprὋ.ᝇ = A_0;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0059;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				case 3:
					return sprὋ;
				}
				break;
				IL_0059:
				A_0.Dispose();
				num2 = 3;
			}
		}
		return sprὋ;
	}

	// Token: 0x060017AC RID: 6060 RVA: 0x001211BC File Offset: 0x001201BC
	private static sprὋ ᜀ(string A_0, string A_1, object A_2, sprᯍ A_3, spr\u2325 A_4)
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
		return sprὋ.ᜀ(A_0, A_1, A_2, A_3, A_4, null);
	}

	// Token: 0x060017AD RID: 6061 RVA: 0x00121204 File Offset: 0x00120204
	private static sprὋ ᜀ(string A_0, string A_1, object A_2, sprᯍ A_3, spr\u2325 A_4, sprὋ.ᜂ A_5)
	{
		int num = 2;
		sprὋ sprὋ;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0214:
			if (sprὋ.\u1735.ᜅ == 43)
			{
				num2 = 55;
			}
			else
			{
				num2 = 33;
			}
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				num2 = 7;
				break;
			}
			break;
		}
		for (;;)
		{
			int num4;
			int length;
			switch (num2)
			{
			case 0:
				if ((sprὋ.ᜡ & TiffFlags.SWAB) == TiffFlags.SWAB)
				{
					num2 = 15;
					continue;
				}
				goto IL_0915;
			case 1:
			{
				int num3;
				if (num3 != 0)
				{
					num2 = 64;
					continue;
				}
				goto IL_074D;
			}
			case 2:
				goto IL_0959;
			case 3:
			{
				char c;
				if (c != 'a')
				{
					num2 = 4;
					continue;
				}
				goto IL_0B91;
			}
			case 4:
				num2 = 67;
				continue;
			case 5:
				goto IL_0A81;
			case 6:
				return sprὋ;
			case 8:
			{
				int num3;
				if ((num3 & 256) != 0)
				{
					num2 = 48;
					continue;
				}
				goto IL_0959;
			}
			case 9:
				goto IL_09A2;
			case 10:
				if (sprὋ.\u1735.ᜄ != 18761)
				{
					num2 = 42;
					continue;
				}
				goto IL_0490;
			case 11:
				if (sprὋ.ᜐ())
				{
					num2 = 73;
					continue;
				}
				goto IL_0B99;
			case 12:
				if ((sprὋ.ᜡ & TiffFlags.SWAB) == TiffFlags.SWAB)
				{
					num2 = 51;
					continue;
				}
				sprὋ.\u1735.ᜄ = 18761;
				num2 = 31;
				continue;
			case 13:
				if (sprὋ.\u1735.ᜄ != 20549)
				{
					num2 = 79;
					continue;
				}
				goto IL_0490;
			case 14:
				sprὋ.ᜱ = sprὋ.\u1735.ᜆ;
				num2 = 11;
				continue;
			case 15:
				sprὋ.ᜀ(ref sprὋ.\u1735.ᜅ);
				num2 = 66;
				continue;
			case 16:
				goto IL_0A81;
			case 17:
				goto IL_0214;
			case 18:
				if (!sprὋ.ᜀ(sprὋ.\u1735))
				{
					num2 = 38;
					continue;
				}
				goto IL_019F;
			case 19:
			{
				char c2;
				if (c2 != 'h')
				{
					num2 = 22;
					continue;
				}
				sprὋ.ᜡ |= TiffFlags.HEADERONLY;
				num2 = 54;
				continue;
			}
			case 20:
				num2 = 68;
				continue;
			case 21:
				goto IL_0959;
			case 22:
				num2 = 32;
				continue;
			case 23:
				num2 = 56;
				continue;
			case 24:
				goto IL_0517;
			case 25:
				if (sprὋ.\u1735.ᜄ != 19789)
				{
					num2 = 69;
					continue;
				}
				goto IL_0490;
			case 26:
			{
				char c2;
				switch (c2)
				{
				case 'B':
					sprὋ.ᜡ = (sprὋ.ᜡ & ~(TiffFlags.MSB2LSB | TiffFlags.LSB2MSB)) | TiffFlags.MSB2LSB;
					num2 = 35;
					continue;
				case 'C':
					num2 = 78;
					continue;
				default:
					num2 = 20;
					continue;
				}
				break;
			}
			case 27:
				goto IL_0959;
			case 28:
				if (sprὋ.ᜠ == 0)
				{
					num2 = 40;
					continue;
				}
				num2 = 12;
				continue;
			case 29:
				goto IL_0959;
			case 30:
				if ((sprὋ.ᜡ & TiffFlags.SWAB) == TiffFlags.SWAB)
				{
					num2 = 63;
					continue;
				}
				goto IL_0208;
			case 31:
				goto IL_0517;
			case 32:
			{
				char c2;
				if (c2 != 'l')
				{
					num2 = 34;
					continue;
				}
				goto IL_0959;
			}
			case 33:
				if (sprὋ.\u1735.ᜅ != 42)
				{
					num2 = 9;
					continue;
				}
				sprὋ.ᜡ |= TiffFlags.MYBUFFER;
				sprὋ.ᜬ = 0;
				sprὋ.ᜪ = null;
				sprὋ.ᜫ = 0;
				num2 = 44;
				continue;
			case 34:
				num2 = 21;
				continue;
			case 35:
				goto IL_0959;
			case 36:
				sprὋ.ᜡ &= ~TiffFlags.STRIPCHOP;
				num2 = 72;
				continue;
			case 37:
				goto IL_0959;
			case 38:
				goto IL_0954;
			case 39:
				if (A_3 == null)
				{
					num2 = 59;
					continue;
				}
				sprὋ.ᝈ = A_3;
				sprὋ.ᜨ = sprὋ.ᝃ[0];
				sprὋ.ᜡ = TiffFlags.MSB2LSB;
				num2 = 1;
				continue;
			case 40:
				goto IL_0B69;
			case 41:
				num2 = 19;
				continue;
			case 42:
				num2 = 13;
				continue;
			case 43:
				num2 = 29;
				continue;
			case 44:
			{
				if ((sprὋ.ᜡ & TiffFlags.HEADERONLY) == TiffFlags.HEADERONLY)
				{
					num2 = 6;
					continue;
				}
				char c = A_1[0];
				num2 = 3;
				continue;
			}
			case 45:
				num2 = 60;
				continue;
			case 46:
				num2 = 26;
				continue;
			case 47:
				goto IL_03B9;
			case 48:
				sprὋ.ᜡ |= TiffFlags.SWAB;
				num2 = 57;
				continue;
			case 49:
				goto IL_0B46;
			case 50:
			{
				if (A_1.Length == 0)
				{
					num2 = 47;
					continue;
				}
				FileMode fileMode;
				FileAccess fileAccess;
				int num3 = sprὋ.ᜀ(A_1, PdfNamedAction.b("썿\uee81\ued83\ue385\ue687ﺉ쎋ﺍ\uf58fﲑ", num), out fileMode, out fileAccess);
				sprὋ = new sprὋ();
				sprὋ.ᜟ = A_0;
				sprὋ.ᜠ = num3 & -769;
				sprὋ.\u1738 = -1;
				sprὋ.\u1739 = 0U;
				sprὋ.ᜥ = -1;
				sprὋ.ᜤ = -1;
				sprὋ.ᜮ = A_2;
				num2 = 39;
				continue;
			}
			case 51:
				sprὋ.\u1735.ᜄ = 19789;
				num2 = 24;
				continue;
			case 52:
				goto IL_0208;
			case 53:
				num2 = 50;
				continue;
			case 54:
				goto IL_0959;
			case 55:
				goto IL_0232;
			case 56:
				if ((sprὋ.ᜠ & 512) == 0)
				{
					num2 = 70;
					continue;
				}
				goto IL_0B46;
			case 57:
				goto IL_0959;
			case 58:
				if (!sprὋ.ᜀ(ref sprὋ.\u1735))
				{
					num2 = 49;
					continue;
				}
				num2 = 25;
				continue;
			case 59:
				goto IL_07E4;
			case 60:
			{
				char c2;
				if (c2 != 'L')
				{
					num2 = 43;
					continue;
				}
				sprὋ.ᜡ = (sprὋ.ᜡ & ~(TiffFlags.MSB2LSB | TiffFlags.LSB2MSB)) | TiffFlags.LSB2MSB;
				num2 = 2;
				continue;
			}
			case 61:
				goto IL_0237;
			case 62:
				goto IL_074D;
			case 63:
				sprὋ.ᜀ(ref sprὋ.\u1735.ᜅ);
				sprὋ.ᜀ(ref sprὋ.\u1735.ᜆ);
				num2 = 52;
				continue;
			case 64:
				num2 = 77;
				continue;
			case 65:
			{
				char c2;
				switch (c2)
				{
				case 'b':
					num2 = 8;
					continue;
				case 'c':
					num2 = 76;
					continue;
				default:
					num2 = 41;
					continue;
				}
				break;
			}
			case 66:
				goto IL_0915;
			case 67:
			{
				char c;
				if (c == 'r')
				{
					num2 = 14;
					continue;
				}
				goto IL_0B99;
			}
			case 68:
			{
				char c2;
				if (c2 != 'H')
				{
					num2 = 45;
					continue;
				}
				sprὋ.ᜡ = (sprὋ.ᜡ & ~(TiffFlags.MSB2LSB | TiffFlags.LSB2MSB)) | TiffFlags.LSB2MSB;
				num2 = 27;
				continue;
			}
			case 69:
				num2 = 10;
				continue;
			case 70:
				num2 = 58;
				continue;
			case 71:
			{
				char c2;
				if (c2 <= 'L')
				{
					num2 = 46;
					continue;
				}
				num2 = 65;
				continue;
			}
			case 72:
				goto IL_0959;
			case 73:
				goto IL_0A37;
			case 74:
			{
				if (num4 >= length)
				{
					num2 = 23;
					continue;
				}
				char c2 = A_1[num4];
				num2 = 71;
				continue;
			}
			case 75:
				sprὋ.ᜡ |= TiffFlags.STRIPCHOP;
				num2 = 37;
				continue;
			case 76:
			{
				int num3;
				if (num3 == 0)
				{
					num2 = 36;
					continue;
				}
				goto IL_0959;
			}
			case 77:
			{
				int num3;
				if (num3 == 2)
				{
					num2 = 62;
					continue;
				}
				goto IL_0237;
			}
			case 78:
			{
				int num3;
				if (num3 == 0)
				{
					num2 = 75;
					continue;
				}
				goto IL_0959;
			}
			case 79:
				goto IL_0723;
			}
			if (A_1 != null)
			{
				num2 = 53;
				continue;
			}
			goto IL_0672;
			IL_0208:
			num2 = 17;
			continue;
			IL_0237:
			length = A_1.Length;
			num4 = 0;
			num2 = 5;
			continue;
			IL_0490:
			sprὋ.ᜋ((int)sprὋ.\u1735.ᜄ);
			num2 = 30;
			continue;
			IL_0517:
			sprὋ.\u1735.ᜅ = 42;
			num2 = 0;
			continue;
			IL_074D:
			sprὋ.ᜡ |= TiffFlags.STRIPCHOP;
			num2 = 61;
			continue;
			IL_0915:
			sprὋ.\u1735.ᜆ = 0U;
			sprὋ.ᜀ(0L, SeekOrigin.Begin);
			num2 = 18;
			continue;
			IL_0959:
			num4++;
			if (true)
			{
			}
			num2 = 16;
			continue;
			IL_0A81:
			num2 = 74;
			continue;
			IL_0B46:
			num2 = 28;
		}
		IL_019F:
		sprὋ.ᜋ((int)sprὋ.\u1735.ᜄ);
		sprὋ.ᜃ();
		sprὋ.ᜢ = 0U;
		sprὋ.\u1732 = null;
		sprὋ.\u1733 = 0;
		sprὋ.\u1734 = 0;
		return sprὋ;
		IL_0232:
		sprὋ.ᜁ(sprὋ, sprὋ.ᜮ, A_0, PdfNamedAction.b("푿\uea81\ued83\uf585ꢇ\ue389ﾋ꺍\uf18f늑횓ﾕﾗ캙햛\ud89d\ue69f芡슣쾥쒧쾩芫躭\ue4af\udab1\uddb3억颷\udcb9펻첽궿ꏁ냃\ue6c5ꛇꗉ룋\ueecdꏏꟑꓓꛕ럗꣙\ua8db믝蓟\ue8e1蛣鿥죧黩蓫蟭華틱苳鏵諷觹闻釽滿∁欃怅⠇䘉攋氍䐏笑爓瀕㘗吙礛樝ฟ", num), new object[0]);
		sprὋ.ᜠ = 0;
		return null;
		IL_03B9:
		IL_0672:
		sprὋ.ᜁ(null, A_2, PdfNamedAction.b("썿\uee81\ued83\ue385\ue687ﺉ쎋ﺍ\uf58fﲑ", num), PdfNamedAction.b("ﭿ늁旅벅ꢇ\ue789\ue38b\uea8d\uf58f늑\ue793\ue295\uea97\uf399\uf29b劣肟톡첣즥\udda7용좫躭펯\uddb1\udab3습\ud9b7펹튻麽ꆿ뛁\ue4c3\uaac5귇ꯉ뿋뫍\uf0cf뷑뫓돕\uf8d7맙듛뿝鋟", num), new object[] { A_0 });
		return null;
		IL_0723:
		sprὋ.ᜁ(sprὋ, sprὋ.ᜮ, A_0, PdfNamedAction.b("칿\ued81\uf083ꚅ\ue987ꪉ\ud88b잍횏풑뒓秊\uea97몙톛\uda9d\ue99f芡슣쾥쒧쾩肫躭튯펱킳隵햷\udbb9\udbbbힽꎿ\ue2c1\uaac3독ꗇ\ua8c9꧋볍\uf0cf꧑\ue4d3ꯕ\uf8d7\uf2d9\uecdbꛝ鯟폡\udee3黥闧쏩", num), new object[]
		{
			sprὋ.\u1735.ᜄ,
			sprὋ.\u1735.ᜄ
		});
		sprὋ.ᜠ = 0;
		return null;
		IL_07E4:
		sprὋ.ᜁ(sprὋ, A_2, PdfNamedAction.b("썿\uee81\ued83\ue385\ue687ﺉ쎋ﺍ\uf58fﲑ", num), PdfNamedAction.b("푿\ueb81\ue283\ue085\udb87ﺉﺋ\ueb8d\uf18fﾑ뒓ﾕ\ueb97몙\uf29b\ueb9d첟캡蒣횥잧쎩슫\udaad햯삱骳", num), new object[0]);
		return null;
		IL_0954:
		sprὋ.ᜁ(sprὋ, sprὋ.ᜮ, A_0, PdfNamedAction.b("앿\uf081\uf683\ue985慎ꪉﮋﲍ憐\ue691ﶓ\uf895ﾗ몙좛힝\ue69f\ue4a1蒣캥춧쮩좫쮭슯", num), new object[0]);
		sprὋ.ᜠ = 0;
		return null;
		IL_09A2:
		sprὋ.ᜁ(sprὋ, sprὋ.ᜮ, A_0, PdfNamedAction.b("칿\ued81\uf083ꚅ\ue987ꪉ\ud88b잍횏풑뒓\uf095\uf197\uf699鍊늝肟삡얣슥袧\udca9즫\udcad쎯\udbb1\udbb3\ud8b5颷풹즻펽ꊿꟁ뛃\ue6c5돇韛뇋\ueecd\uf8cf\ue2d1곓귕\ue9d7\ue0d9ꓛꏝ짟", num), new object[]
		{
			sprὋ.\u1735.ᜅ,
			sprὋ.\u1735.ᜅ
		});
		sprὋ.ᜠ = 0;
		return null;
		IL_0A37:
		sprὋ.ᜭ = -1;
		sprὋ.ᜡ |= TiffFlags.BUFFERSETUP;
		return sprὋ;
		IL_0B69:
		sprὋ.ᜁ(sprὋ, sprὋ.ᜮ, A_0, PdfNamedAction.b("썿\ue381\uea83\ue885\ue787ﺉ겋ﲍ\uf58f\uf391\uf093뚕첗펙\uda9b\ud89d肟쪡솣장첧쾩\udeab", num), new object[0]);
		return null;
		IL_0B91:
		sprὋ.ᜃ();
		return sprὋ;
		IL_0B99:
		sprὋ.ᜠ = 0;
		return null;
	}

	// Token: 0x060017AE RID: 6062 RVA: 0x00121DB4 File Offset: 0x00120DB4
	private static spr\u2325 ᜁ(spr\u2325 A_0)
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
		spr\u2325 u = sprὋ.\u1718;
		sprὋ.\u1718 = A_0;
		return u;
	}

	// Token: 0x060017AF RID: 6063 RVA: 0x00121DFC File Offset: 0x00120DFC
	private static sprὋ.ᜂ ᜁ(sprὋ.ᜂ A_0)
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
		sprὋ.ᜂ u = sprὋ.\u1719;
		sprὋ.\u1719 = A_0;
		return u;
	}

	// Token: 0x060017B0 RID: 6064 RVA: 0x00121E44 File Offset: 0x00120E44
	private static spr\u2325 ᜀ(sprὋ A_0)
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
		return sprὋ.\u1718;
	}

	// Token: 0x060017B1 RID: 6065 RVA: 0x00121E88 File Offset: 0x00120E88
	public static string ᜅ()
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
		return string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("슍憐\uf091삓ﾕﺗﲙ늛킝얟횡袣蚥ﺧ쾩\udeab\uddad\ud9af\uddb1\udab3隵쎷誹솻뒽莿귁듃뿅뫇ꏉꯋꛍ\ua4cf\uf2d1ﳓ闕\uf1d7龎\ueedb\ueedd탟\udae1짣퓥\ud8e7\udbe9\uddeb십탯냱鷳苵\ud8f7럹闻賽懿愁栃挅☇", num), new object[] { sprὋ.ᜄ() });
	}

	// Token: 0x060017B2 RID: 6066 RVA: 0x00121EF4 File Offset: 0x00120EF4
	public static string ᜄ()
	{
		int num = 8;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		Version version = Assembly.GetExecutingAssembly().GetName().Version;
		string text = version.Major.ToString(CultureInfo.InvariantCulture) + PdfNamedAction.b("ꢅ", num) + version.Minor.ToString(CultureInfo.InvariantCulture);
		text = text + PdfNamedAction.b("ꢅ", num) + version.Build.ToString(CultureInfo.InvariantCulture);
		return text + PdfNamedAction.b("ꢅ", num) + version.Revision.ToString(CultureInfo.InvariantCulture);
	}

	// Token: 0x060017B3 RID: 6067 RVA: 0x00121FD8 File Offset: 0x00120FD8
	public static int ᜇ(int A_0)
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
		return A_0 & 255;
	}

	// Token: 0x060017B4 RID: 6068 RVA: 0x0012201C File Offset: 0x0012101C
	public static int ᜆ(int A_0)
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
		return (A_0 >> 8) & 255;
	}

	// Token: 0x060017B5 RID: 6069 RVA: 0x00122060 File Offset: 0x00121060
	public static int ᜅ(int A_0)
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
		return (A_0 >> 16) & 255;
	}

	// Token: 0x060017B6 RID: 6070 RVA: 0x001220A8 File Offset: 0x001210A8
	public static int ᜄ(int A_0)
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
		return (A_0 >> 24) & 255;
	}

	// Token: 0x060017B7 RID: 6071 RVA: 0x001220F0 File Offset: 0x001210F0
	public spr\u22FB ᜂ(Compression A_0)
	{
		sprὋ.ᜁ ᜁ;
		for (;;)
		{
			ᜁ = this.ᝄ;
			int num = 6;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (ᜁ.ᜁ.ᜁ == A_0)
					{
						num = 8;
						continue;
					}
					ᜁ = ᜁ.ᜀ;
					num = 5;
					continue;
				case 1:
					goto IL_00F6;
				case 2:
					goto IL_00F6;
				case 3:
				{
					int num2 = 0;
					num = 1;
					continue;
				}
				case 4:
					goto IL_0116;
				case 5:
					goto IL_0118;
				case 6:
					goto IL_0118;
				case 7:
					goto IL_00D5;
				case 8:
					goto IL_00AB;
				case 9:
					if (ᜁ == null)
					{
						num = 3;
						continue;
					}
					num = 0;
					continue;
				case 10:
				{
					spr\u22FB spr_u22FB;
					if (spr_u22FB.ᜁ == A_0)
					{
						num = 7;
						continue;
					}
					int num2;
					num2++;
					num = 2;
					continue;
				}
				case 11:
				{
					int num2;
					if (this.ᝃ[num2] == null)
					{
						num = 4;
						continue;
					}
					spr\u22FB spr_u22FB = this.ᝃ[num2];
					num = 10;
					continue;
				}
				}
				break;
				IL_00F6:
				num = 11;
				continue;
				IL_0118:
				num = 9;
			}
		}
		IL_00AB:
		if (true)
		{
		}
		return ᜁ.ᜁ;
		IL_00D5:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0116:
			return null;
		default:
		{
			if (false)
			{
			}
			spr\u22FB spr_u22FB;
			return spr_u22FB;
		}
		}
	}

	// Token: 0x060017B8 RID: 6072 RVA: 0x0012224C File Offset: 0x0012124C
	public void ᜀ(spr\u22FB A_0)
	{
		int num = 8;
		while (A_0 == null)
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
				throw new ArgumentNullException(PdfNamedAction.b("\ue585\ue787\uee89\ue98b\ued8d", num));
			}
		}
		this.ᝄ = new sprὋ.ᜁ
		{
			ᜁ = A_0,
			ᜀ = this.ᝄ
		};
	}

	// Token: 0x060017B9 RID: 6073 RVA: 0x001222CC File Offset: 0x001212CC
	public void ᜁ(spr\u22FB A_0)
	{
		int num = 5;
		int num2 = 3;
		sprὋ.ᜁ ᜁ;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00FD;
			case 1:
				if (ᜁ.ᜀ.ᜁ == A_0)
				{
					num2 = 0;
					continue;
				}
				goto IL_00BC;
			case 2:
				goto IL_013A;
			case 4:
				goto IL_0102;
			case 5:
				goto IL_0102;
			case 6:
				goto IL_0059;
			case 7:
				if (ᜁ.ᜀ != null)
				{
					num2 = 8;
					continue;
				}
				goto IL_00BC;
			case 8:
				num2 = 1;
				continue;
			case 9:
				goto IL_00B7;
			case 10:
				if (this.ᝄ.ᜁ == A_0)
				{
					num2 = 9;
					continue;
				}
				ᜁ = this.ᝄ;
				num2 = 4;
				continue;
			case 11:
				if (ᜁ != null)
				{
					num2 = 7;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					num2 = 2;
					continue;
				}
				break;
			}
			if (this.ᝄ == null)
			{
				num2 = 6;
				continue;
			}
			num2 = 10;
			continue;
			IL_00BC:
			ᜁ = ᜁ.ᜀ;
			if (true)
			{
			}
			num2 = 5;
			continue;
			IL_0102:
			num2 = 11;
		}
		IL_0059:
		return;
		IL_00B7:
		sprὋ.ᜁ ᜁ2 = this.ᝄ.ᜀ;
		this.ᝄ = ᜁ2;
		return;
		IL_00FD:
		ᜁ2 = ᜁ.ᜀ.ᜀ;
		ᜁ.ᜀ = ᜁ2;
		return;
		IL_013A:
		sprὋ.ᜁ(this, 0, PdfNamedAction.b("횂\ueb84햆\uec88\uec8a\ue48cﲎ\ue590\uf692\ue794풖\uf698ﾚ\uf89cﲞ", num), PdfNamedAction.b("삂\ue484\ue986\ue788\ue48a歷꾎\ue390\uf692\uf894\uf896\uef98ﺚ붜ﲞ캠캢햤햦첨\ud8aa\udeac욮\udeb0\uddb2閴쒶\udab8펺\ud8bc튾꓀\ue3c2뻄\uf7c6듈\uf0ca\uedccꇎ뻐\ua7d2\uf5d4ꗖ볘볚드곞闠蛢韤苦跨", num), new object[] { A_0.ᜂ });
	}

	// Token: 0x060017BA RID: 6074 RVA: 0x00122478 File Offset: 0x00121478
	public bool ᜁ(Compression A_0)
	{
		for (;;)
		{
			if (true)
			{
			}
			spr\u22FB spr_u22FB;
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
				spr_u22FB = this.ᜂ(A_0);
				num = 5;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					return true;
				case 1:
					if (!spr_u22FB.ᜂ())
					{
						num = 4;
						continue;
					}
					return true;
				case 2:
					if (spr_u22FB.ᜁ())
					{
						num = 0;
						continue;
					}
					return false;
				case 3:
					return false;
				case 4:
					num = 2;
					continue;
				case 5:
					if (spr_u22FB == null)
					{
						num = 3;
						continue;
					}
					num = 1;
					continue;
				}
				break;
			}
		}
		return false;
	}

	// Token: 0x060017BB RID: 6075 RVA: 0x00122534 File Offset: 0x00121534
	public spr\u22FB[] ᜪ()
	{
		switch (0)
		{
		default:
		{
			spr\u22FB[] array;
			for (;;)
			{
				int num = 0;
				int num2 = 0;
				int num3 = 17;
				for (;;)
				{
					int num4;
					int num5;
					sprὋ.ᜁ ᜁ2;
					switch (num3)
					{
					case 0:
						goto IL_01F4;
					case 1:
						num3 = 11;
						continue;
					case 2:
						goto IL_02D8;
					case 3:
					{
						sprὋ.ᜁ ᜁ;
						if (ᜁ == null)
						{
							num3 = 5;
							continue;
						}
						num++;
						ᜁ = ᜁ.ᜀ;
						num3 = 4;
						continue;
					}
					case 4:
						goto IL_0177;
					case 5:
						goto IL_02B8;
					case 6:
						goto IL_019A;
					case 7:
						if (this.ᝃ[num4] == null)
						{
							num3 = 25;
							continue;
						}
						if (true)
						{
						}
						num3 = 21;
						continue;
					case 8:
						goto IL_00CF;
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02B8;
						default:
							if (false)
							{
							}
							num3 = 24;
							continue;
						}
						break;
					case 10:
						array[num5++] = this.ᝃ[num4];
						num3 = 15;
						continue;
					case 11:
						if (this.ᜁ(this.ᝃ[num4].ᜁ))
						{
							num3 = 10;
							continue;
						}
						goto IL_0163;
					case 12:
						goto IL_02D8;
					case 13:
						goto IL_0177;
					case 14:
					{
						sprὋ.ᜁ ᜁ = this.ᝄ;
						num3 = 13;
						continue;
					}
					case 15:
						goto IL_0163;
					case 16:
						if (this.ᝃ[num2] == null)
						{
							num3 = 14;
							continue;
						}
						num3 = 22;
						continue;
					case 17:
						goto IL_019A;
					case 18:
						num++;
						num3 = 8;
						continue;
					case 19:
						num4 = 0;
						num3 = 23;
						continue;
					case 20:
						if (ᜁ2 == null)
						{
							num3 = 19;
							continue;
						}
						array[num5++] = ᜁ2.ᜁ;
						ᜁ2 = ᜁ2.ᜀ;
						num3 = 2;
						continue;
					case 21:
						if (this.ᝃ[num4] != null)
						{
							num3 = 1;
							continue;
						}
						goto IL_0163;
					case 22:
						if (this.ᝃ[num2] != null)
						{
							num3 = 9;
							continue;
						}
						goto IL_00CF;
					case 23:
						goto IL_01F4;
					case 24:
						if (this.ᜁ(this.ᝃ[num2].ᜁ))
						{
							num3 = 18;
							continue;
						}
						goto IL_00CF;
					case 25:
						return array;
					}
					break;
					IL_00CF:
					num2++;
					num3 = 6;
					continue;
					IL_0163:
					num4++;
					num3 = 0;
					continue;
					IL_0177:
					num3 = 3;
					continue;
					IL_019A:
					num3 = 16;
					continue;
					IL_01F4:
					num3 = 7;
					continue;
					IL_02B8:
					array = new spr\u22FB[num];
					num5 = 0;
					ᜁ2 = this.ᝄ;
					num3 = 12;
					continue;
					IL_02D8:
					num3 = 20;
				}
			}
			return array;
		}
		}
	}

	// Token: 0x060017BC RID: 6076 RVA: 0x00122840 File Offset: 0x00121840
	public static byte[] ᜄ(byte[] A_0, int A_1)
	{
		if (true)
		{
		}
		byte[] array;
		for (;;)
		{
			array = new byte[A_1];
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return array;
				case 1:
					if (A_0 != null)
					{
						goto IL_0038;
					}
					return array;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0038;
					default:
					{
						if (false)
						{
						}
						int num2 = Math.Min(A_0.Length, A_1);
						Buffer.BlockCopy(A_0, 0, array, 0, num2);
						num = 0;
						continue;
					}
					}
					break;
				}
				break;
				IL_0038:
				num = 2;
			}
		}
		return array;
	}

	// Token: 0x060017BD RID: 6077 RVA: 0x001228CC File Offset: 0x001218CC
	public static int[] ᜁ(int[] A_0, int A_1)
	{
		int[] array;
		for (;;)
		{
			array = new int[A_1];
			if (true)
			{
			}
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_0 != null)
					{
						goto IL_0038;
					}
					return array;
				case 1:
					return array;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0038;
					default:
					{
						if (false)
						{
						}
						int num2 = Math.Min(A_0.Length, A_1);
						Buffer.BlockCopy(A_0, 0, array, 0, num2 * 4);
						num = 1;
						continue;
					}
					}
					break;
				}
				break;
				IL_0038:
				num = 2;
			}
		}
		return array;
	}

	// Token: 0x060017BE RID: 6078 RVA: 0x00122958 File Offset: 0x00121958
	public static int ᜀ(short[] A_0, short[] A_1, int A_2)
	{
		int num;
		for (;;)
		{
			num = 0;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_008D;
				case 1:
					return 0;
				case 2:
					goto IL_0098;
				case 3:
					if (true)
					{
					}
					if (A_0[num] == A_1[num])
					{
						num++;
						num2 = 5;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0098;
					default:
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				case 4:
					goto IL_008B;
				case 5:
					goto IL_008D;
				}
				break;
				IL_0098:
				if (num >= A_2)
				{
					num2 = 1;
					continue;
				}
				num2 = 3;
				continue;
				IL_008D:
				num2 = 2;
			}
		}
		IL_008B:
		return (int)(A_0[num] - A_1[num]);
	}

	// Token: 0x060017BF RID: 6079 RVA: 0x00122A10 File Offset: 0x00121A10
	public static sprὋ ᜀ(string A_0, string A_1)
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
		return sprὋ.ᜀ(A_0, A_1, null, null);
	}

	// Token: 0x060017C0 RID: 6080 RVA: 0x00122A54 File Offset: 0x00121A54
	public static sprὋ ᜀ(Stream A_0, string A_1)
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
		return sprὋ.ᜀ(A_0, A_1, null, null);
	}

	// Token: 0x060017C1 RID: 6081 RVA: 0x00122A98 File Offset: 0x00121A98
	public static sprὋ ᜀ(string A_0, string A_1, object A_2, sprᯍ A_3)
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
		return sprὋ.ᜀ(A_0, A_1, A_2, A_3, null, null);
	}

	// Token: 0x060017C2 RID: 6082 RVA: 0x00122AE0 File Offset: 0x00121AE0
	public void ᜭ()
	{
		for (;;)
		{
			this.\u171C();
			this.ᝈ.ᜀ(this.ᜮ);
			int num = 1;
			for (;;)
			{
				if (true)
				{
				}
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
						this.ᝇ.Close();
						num = 2;
						continue;
					}
					break;
				case 1:
					if (this.ᝇ != null)
					{
						num = 0;
						continue;
					}
					return;
				case 2:
					return;
				}
				break;
			}
		}
	}

	// Token: 0x060017C3 RID: 6083 RVA: 0x00122B7C File Offset: 0x00121B7C
	public void \u1713()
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
		this.ᜀ(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060017C4 RID: 6084 RVA: 0x00122BC4 File Offset: 0x00121BC4
	public int \u1719()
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
		return this.ᜣ.ᜭ;
	}

	// Token: 0x060017C5 RID: 6085 RVA: 0x00122C0C File Offset: 0x00121C0C
	public int ᜎ(int A_0)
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
				goto IL_0038;
			case 2:
				goto IL_007C;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0038;
				default:
					if (false)
					{
					}
					if (A_0 >= this.ᜣ.ᜭ)
					{
						num = 2;
						continue;
					}
					goto IL_007E;
				}
				break;
			}
			if (A_0 >= 0)
			{
				num = 1;
				continue;
			}
			break;
			IL_0038:
			num = 3;
		}
		return -1;
		IL_007C:
		return -1;
		IL_007E:
		return (int)this.ᜣ.ᜮ[A_0].ᜀ.ᜇ();
	}

	// Token: 0x060017C6 RID: 6086 RVA: 0x00122CB4 File Offset: 0x00121CB4
	public void ᜁ(sprᜃ[] A_0, int A_1)
	{
		for (;;)
		{
			this.ᝁ = null;
			int num = 8;
			for (;;)
			{
				int num2;
				sprᜃ sprᜃ;
				switch (num)
				{
				case 0:
					goto IL_00DF;
				case 1:
					goto IL_014B;
				case 2:
					goto IL_015C;
				case 3:
					if (num2 >= A_1)
					{
						num = 10;
						continue;
					}
					sprᜃ = this.ᜁ(A_0[num2].ᜇ(), A_0[num2].ᜆ());
					num = 9;
					continue;
				case 4:
					this.\u173F = sprὋ.ᜀ(this.\u173F, this.ᝀ, this.ᝀ + A_1);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B3;
					default:
						if (false)
						{
						}
						num = 7;
						continue;
					}
					break;
				case 5:
					goto IL_00DF;
				case 6:
					this.\u173F[this.ᝀ] = A_0[num2];
					this.ᝀ++;
					num = 1;
					continue;
				case 7:
					goto IL_015C;
				case 8:
					if (this.ᝀ > 0)
					{
						num = 4;
						continue;
					}
					this.\u173F = new sprᜃ[A_1];
					num = 2;
					continue;
				case 9:
					goto IL_00B3;
				case 10:
					goto IL_0101;
				}
				break;
				IL_00B3:
				if (sprᜃ == null)
				{
					num = 6;
					continue;
				}
				goto IL_014B;
				IL_00DF:
				if (true)
				{
				}
				num = 3;
				continue;
				IL_014B:
				num2++;
				num = 0;
				continue;
				IL_015C:
				num2 = 0;
				num = 5;
			}
		}
		IL_0101:
		IComparer comparer = new spr\u1DDD();
		Array.Sort(this.\u173F, 0, this.ᝀ, comparer);
	}

	// Token: 0x060017C7 RID: 6087 RVA: 0x00122E48 File Offset: 0x00121E48
	public sprᜃ ᜁ(TiffTag A_0, TiffType A_1)
	{
		int num = 15;
		for (;;)
		{
			sprᜃ sprᜃ;
			int num2;
			switch (num)
			{
			case 0:
				num = 1;
				continue;
			case 1:
				if (A_1 == sprᜃ.ᜆ())
				{
					num = 13;
					continue;
				}
				goto IL_0198;
			case 2:
				if (A_1 != TiffType.NOTYPE)
				{
					num = 0;
					continue;
				}
				goto IL_00FD;
			case 3:
				if (this.ᝁ.ᜇ() == A_0)
				{
					goto IL_022A;
				}
				goto IL_01CD;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_022A;
				default:
					goto IL_0201;
				}
				break;
			case 5:
				goto IL_016F;
			case 6:
			{
				sprᜃ[] u173F;
				if (num2 >= u173F.Length)
				{
					num = 5;
					continue;
				}
				sprᜃ = u173F[num2];
				num = 12;
				continue;
			}
			case 7:
			{
				if (this.\u173F == null)
				{
					num = 4;
					continue;
				}
				this.ᝁ = null;
				sprᜃ[] u173F = this.\u173F;
				num2 = 0;
				num = 14;
				continue;
			}
			case 8:
				num = 20;
				continue;
			case 9:
				goto IL_00F8;
			case 10:
				goto IL_0150;
			case 11:
				num = 2;
				continue;
			case 12:
				if (sprᜃ != null)
				{
					num = 18;
					continue;
				}
				goto IL_0198;
			case 13:
				goto IL_00FD;
			case 14:
				goto IL_0150;
			case 16:
				num = 19;
				continue;
			case 17:
				num = 3;
				continue;
			case 18:
				num = 22;
				continue;
			case 19:
				if (A_1 == this.ᝁ.ᜆ())
				{
					num = 9;
					continue;
				}
				goto IL_01CD;
			case 20:
				if (A_1 != TiffType.NOTYPE)
				{
					num = 16;
					continue;
				}
				goto IL_0191;
			case 21:
				goto IL_010F;
			case 22:
				if (sprᜃ.ᜇ() == A_0)
				{
					num = 11;
					continue;
				}
				goto IL_0198;
			}
			if (this.ᝁ != null)
			{
				num = 17;
				continue;
			}
			goto IL_01CD;
			IL_00FD:
			this.ᝁ = sprᜃ;
			num = 21;
			continue;
			IL_0150:
			num = 6;
			continue;
			IL_0198:
			num2++;
			num = 10;
			continue;
			IL_01CD:
			num = 7;
			continue;
			IL_022A:
			num = 8;
		}
		IL_00F8:
		goto IL_0191;
		IL_010F:
		IL_016F:
		goto IL_023C;
		IL_0191:
		return this.ᝁ;
		IL_0201:
		if (true)
		{
		}
		if (false)
		{
		}
		return null;
		IL_023C:
		return this.ᝁ;
	}

	// Token: 0x060017C8 RID: 6088 RVA: 0x00123098 File Offset: 0x00122098
	public sprᜃ ᜀ(string A_0, TiffType A_1)
	{
		int num = 3;
		for (;;)
		{
			int num2;
			sprᜃ sprᜃ;
			switch (num)
			{
			case 0:
				num = 8;
				continue;
			case 1:
				num = 21;
				continue;
			case 2:
				num = 11;
				continue;
			case 4:
				goto IL_00F8;
			case 5:
				goto IL_016F;
			case 6:
			{
				if (this.\u173F == null)
				{
					num = 14;
					continue;
				}
				this.ᝁ = null;
				sprᜃ[] u173F = this.\u173F;
				num2 = 0;
				num = 22;
				continue;
			}
			case 7:
				if (sprᜃ != null)
				{
					num = 2;
					continue;
				}
				goto IL_01A0;
			case 8:
				if (A_1 != TiffType.NOTYPE)
				{
					num = 1;
					continue;
				}
				goto IL_0199;
			case 9:
				if (A_1 != TiffType.NOTYPE)
				{
					num = 13;
					continue;
				}
				goto IL_00FD;
			case 10:
				if (A_1 == sprᜃ.ᜆ())
				{
					num = 12;
					continue;
				}
				goto IL_01A0;
			case 11:
				if (sprᜃ.ᜅ() == A_0)
				{
					num = 20;
					continue;
				}
				goto IL_01A0;
			case 12:
				goto IL_00FD;
			case 13:
				num = 10;
				continue;
			case 14:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0234;
				default:
					goto IL_020E;
				}
				break;
			case 15:
				goto IL_0150;
			case 16:
				goto IL_010F;
			case 17:
				if (this.ᝁ.ᜅ() == A_0)
				{
					goto IL_0234;
				}
				goto IL_01DA;
			case 18:
				num = 17;
				continue;
			case 19:
			{
				sprᜃ[] u173F;
				if (num2 >= u173F.Length)
				{
					num = 5;
					continue;
				}
				sprᜃ = u173F[num2];
				num = 7;
				continue;
			}
			case 20:
				num = 9;
				continue;
			case 21:
				if (A_1 == this.ᝁ.ᜆ())
				{
					num = 4;
					continue;
				}
				goto IL_01DA;
			case 22:
				goto IL_0150;
			}
			if (this.ᝁ != null)
			{
				num = 18;
				continue;
			}
			goto IL_01DA;
			IL_00FD:
			this.ᝁ = sprᜃ;
			num = 16;
			continue;
			IL_0150:
			num = 19;
			continue;
			IL_01A0:
			num2++;
			num = 15;
			continue;
			IL_01DA:
			num = 6;
			continue;
			IL_0234:
			num = 0;
		}
		IL_00F8:
		goto IL_0199;
		IL_010F:
		goto IL_0246;
		IL_016F:
		if (true)
		{
		}
		goto IL_0246;
		IL_0199:
		return this.ᝁ;
		IL_020E:
		if (false)
		{
		}
		return null;
		IL_0246:
		return this.ᝁ;
	}

	// Token: 0x060017C9 RID: 6089 RVA: 0x001232F4 File Offset: 0x001222F4
	public sprᜃ ᜂ(TiffTag A_0)
	{
		int num = 3;
		sprᜃ sprᜃ = this.ᜁ(A_0, TiffType.NOTYPE);
		if (sprᜃ != null)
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
				break;
			}
			if (true)
			{
			}
			return sprᜃ;
		}
		sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("잀\uea82\ue084\ueb86\ued88\udc8a\ue48cﮎ戀잒\uf494\uf096", num), PdfNamedAction.b("좀\ued82\uf184\ue286ﮈ\ue58a\uec8c\ue38e놐\uf692\ue794\ue596\uf698\ue99a놜뾞풠춢캤즦욨\udcaa쎬辮얰튲튴鞶覸쎺욼达\ufbc0믂룄", num), new object[] { A_0 });
		return null;
	}

	// Token: 0x060017CA RID: 6090 RVA: 0x00123384 File Offset: 0x00122384
	public sprᜃ ᜃ(string A_0)
	{
		int num = 11;
		sprᜃ sprᜃ = this.ᜀ(A_0, TiffType.NOTYPE);
		if (sprᜃ != null)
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
			return sprᜃ;
		}
		sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("쾈\ue28a\ue88c\ue38e\uf590쒒ﲔ\ue396\uf198햚ﲜ\uf29e쒠", num), PdfNamedAction.b("삈\ue58a歷\uea8e\ue390ﶒ\uf494ﮖ릘ﺚ\uef9c\ued9e캠톢覤螦\udca8얪욬솮\udeb0쒲\udbb4鞶춸\udaba\udabc龾뫀\uf3c2룄", num), new object[] { A_0 });
		return null;
	}

	// Token: 0x060017CB RID: 6091 RVA: 0x00123410 File Offset: 0x00122410
	public spr\u1C31 ᜢ()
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
		return this.ᜰ;
	}

	// Token: 0x060017CC RID: 6092 RVA: 0x00123454 File Offset: 0x00122454
	public spr\u1C31 ᜀ(spr\u1C31 A_0)
	{
		spr\u1C31 spr_u1C;
		for (;;)
		{
			spr_u1C = this.ᜰ;
			int num = 0;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					if (A_0 != null)
					{
						num = 2;
						continue;
					}
					return spr_u1C;
				case 1:
					return spr_u1C;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						this.ᜰ = A_0;
						num = 1;
						continue;
					}
					break;
				}
				break;
			}
		}
		return spr_u1C;
	}

	// Token: 0x060017CD RID: 6093 RVA: 0x001234D4 File Offset: 0x001224D4
	public object ᜅ(string A_0)
	{
		sprὋ.ᜃ ᜃ;
		for (;;)
		{
			ᜃ = this.ᝂ;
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
						goto IL_00B6;
					default:
						if (false)
						{
						}
						goto IL_00BD;
					}
					break;
				case 1:
					num = 7;
					continue;
				case 2:
					goto IL_0055;
				case 3:
					goto IL_0070;
				case 4:
					goto IL_00BD;
				case 5:
					if (ᜃ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0055;
				case 6:
					if (ᜃ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00D8;
				case 7:
					if (!(ᜃ.ᜂ != A_0))
					{
						num = 2;
						continue;
					}
					ᜃ = ᜃ.ᜀ;
					num = 4;
					continue;
				}
				break;
				IL_0055:
				if (true)
				{
				}
				num = 6;
				continue;
				IL_00BD:
				num = 5;
			}
		}
		IL_0070:
		IL_00B6:
		return ᜃ.ᜁ;
		IL_00D8:
		return null;
	}

	// Token: 0x060017CE RID: 6094 RVA: 0x001235BC File Offset: 0x001225BC
	public void ᜀ(object A_0, string A_1)
	{
		sprὋ.ᜃ ᜃ;
		for (;;)
		{
			ᜃ = this.ᝂ;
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
						goto IL_00B3;
					default:
						if (false)
						{
						}
						goto IL_00BB;
					}
					break;
				case 1:
					goto IL_0068;
				case 2:
					goto IL_00BB;
				case 3:
					if (true)
					{
					}
					goto IL_0055;
				case 4:
					num = 5;
					continue;
				case 5:
					if (!(ᜃ.ᜂ != A_1))
					{
						num = 3;
						continue;
					}
					ᜃ = ᜃ.ᜀ;
					num = 2;
					continue;
				case 6:
					if (ᜃ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0055;
				case 7:
					if (ᜃ != null)
					{
						num = 1;
						continue;
					}
					goto IL_00D6;
				}
				break;
				IL_0055:
				num = 7;
				continue;
				IL_00BB:
				num = 6;
			}
		}
		IL_0068:
		IL_00B3:
		ᜃ.ᜁ = A_0;
		return;
		IL_00D6:
		this.ᝂ = new sprὋ.ᜃ
		{
			ᜀ = this.ᝂ,
			ᜂ = A_1,
			ᜁ = A_0
		};
	}

	// Token: 0x060017CF RID: 6095 RVA: 0x001236C8 File Offset: 0x001226C8
	public bool \u171C()
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 4;
				continue;
			case 1:
				if ((this.ᜡ & TiffFlags.DIRTYDIRECT) == TiffFlags.DIRTYDIRECT)
				{
					num = 0;
					continue;
				}
				return true;
			case 2:
				return false;
			case 4:
				if (!this.ᜩ())
				{
					num = 6;
					continue;
				}
				return true;
			case 5:
				num = 7;
				continue;
			case 6:
				goto IL_005D;
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_003B;
				default:
					if (false)
					{
					}
					if (!this.\u1712())
					{
						num = 2;
						continue;
					}
					num = 1;
					continue;
				}
				break;
			}
			goto IL_0030;
			IL_003B:
			num = 5;
			continue;
			IL_0030:
			if (this.ᜠ != 0)
			{
				goto IL_003B;
			}
			return true;
		}
		IL_005D:
		if (true)
		{
		}
		return false;
	}

	// Token: 0x060017D0 RID: 6096 RVA: 0x001237A4 File Offset: 0x001227A4
	public bool \u1712()
	{
		int num = 4;
		for (;;)
		{
			if (true)
			{
			}
			switch (num)
			{
			case 0:
				goto IL_00C7;
			case 1:
				if ((this.ᜡ & TiffFlags.POSTENCODE) == TiffFlags.POSTENCODE)
				{
					num = 0;
					continue;
				}
				goto IL_00CD;
			case 2:
				return false;
			case 3:
				if (!this.ᜨ.ᜈ())
				{
					num = 5;
					continue;
				}
				goto IL_00CD;
			case 5:
				return false;
			}
			if ((this.ᜡ & TiffFlags.BEENWRITING) != TiffFlags.BEENWRITING)
			{
				num = 2;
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
				num = 1;
				continue;
			}
			IL_00C7:
			this.ᜡ &= ~TiffFlags.POSTENCODE;
			num = 3;
		}
		return false;
		IL_00CD:
		return this.ᜥ();
	}

	// Token: 0x060017D1 RID: 6097 RVA: 0x00123884 File Offset: 0x00122884
	public sprᨌ[] ᜃ(TiffTag A_0)
	{
		for (;;)
		{
			IL_0020:
			sprᜃ sprᜃ = this.ᜁ(A_0, TiffType.NOTYPE);
			if (true)
			{
			}
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0086:
				num = 5;
				break;
			default:
				if (false)
				{
				}
				num = 0;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (sprᜃ != null)
					{
						num = 1;
						continue;
					}
					goto IL_00BD;
				case 1:
					num = 2;
					continue;
				case 2:
					if (!sprὋ.ᜁ(A_0))
					{
						num = 3;
						continue;
					}
					goto IL_0062;
				case 3:
					num = 4;
					continue;
				case 4:
					goto IL_0078;
				case 5:
					goto IL_0091;
				}
				goto IL_0020;
			}
			IL_0078:
			if (this.\u1712((int)sprᜃ.ᜄ()))
			{
				goto IL_0086;
			}
			goto IL_00BD;
		}
		IL_0062:
		return this.ᜰ.ᜀ(this, A_0);
		IL_0091:
		goto IL_0062;
		IL_00BD:
		return null;
	}

	// Token: 0x060017D2 RID: 6098 RVA: 0x00123950 File Offset: 0x00122950
	public sprᨌ[] ᜄ(TiffTag A_0)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			sprᨌ[] array;
			for (;;)
			{
				spr\u23C0 spr_u23C = this.ᜣ;
				array = this.ᜃ(A_0);
				int num2 = 24;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0248;
					case 1:
						goto IL_01A8;
					case 2:
						num2 = 49;
						continue;
					case 3:
						return array;
					case 4:
						return array;
					case 5:
						if (A_0 != TiffTag.RESOLUTIONUNIT)
						{
							num2 = 57;
							continue;
						}
						array = new sprᨌ[1];
						array[0].ᜀ(spr_u23C.\u1717);
						num2 = 12;
						continue;
					case 6:
						num2 = 35;
						continue;
					case 7:
						return array;
					case 8:
						num2 = 10;
						continue;
					case 9:
						return array;
					case 10:
						goto IL_0259;
					case 11:
						goto IL_01D7;
					case 12:
						goto IL_0304;
					case 13:
						num2 = 5;
						continue;
					case 14:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_08F2;
						default:
							if (false)
							{
							}
							if (spr_u23C.ᜪ[0] == null)
							{
								num2 = 30;
								continue;
							}
							goto IL_0AAD;
						}
						break;
					case 15:
						return array;
					case 16:
						array[1].ᜀ(spr_u23C.ᜪ[1]);
						array[2].ᜀ(spr_u23C.ᜪ[2]);
						num2 = 46;
						continue;
					case 17:
						if (!sprὋ.ᜁ(spr_u23C))
						{
							num2 = 36;
							continue;
						}
						goto IL_0AAD;
					case 18:
						switch (A_0)
						{
						case TiffTag.PREDICTOR:
						{
							spr\u21FD spr_u21FD = this.ᜨ as spr\u21FD;
							num2 = 51;
							continue;
						}
						case TiffTag.WHITEPOINT:
						{
							float[] array2 = new float[] { 0.34574193f, 0.35856044f };
							array = new sprᨌ[1];
							array[0].ᜀ(array2);
							num2 = 47;
							continue;
						}
						default:
							num2 = 58;
							continue;
						}
						break;
					case 19:
						num2 = 23;
						continue;
					case 20:
						num2 = 37;
						continue;
					case 21:
						return array;
					case 22:
						if (spr_u23C.ᜩ == null)
						{
							goto IL_08F2;
						}
						goto IL_01A8;
					case 23:
						switch (A_0)
						{
						case TiffTag.YCBCRCOEFFICIENTS:
						{
							float[] array3 = new float[] { 0.299f, 0.587f, 0.114f };
							array = new sprᨌ[1];
							array[0].ᜀ(array3);
							num2 = 63;
							continue;
						}
						case TiffTag.YCBCRSUBSAMPLING:
							array = new sprᨌ[2];
							array[0].ᜀ(spr_u23C.ᜧ[0]);
							array[1].ᜀ(spr_u23C.ᜧ[1]);
							num2 = 40;
							continue;
						case TiffTag.YCBCRPOSITIONING:
							array = new sprᨌ[1];
							array[0].ᜀ(spr_u23C.ᜨ);
							num2 = 44;
							continue;
						case TiffTag.REFERENCEBLACKWHITE:
							num2 = 22;
							continue;
						default:
							num2 = 33;
							continue;
						}
						break;
					case 24:
						if (array != null)
						{
							num2 = 60;
							continue;
						}
						num2 = 41;
						continue;
					case 25:
						return array;
					case 26:
						goto IL_020E;
					case 27:
						if (A_0 != TiffTag.THRESHHOLDING)
						{
							num2 = 20;
							continue;
						}
						array = new sprᨌ[1];
						array[0].ᜀ(spr_u23C.ᜌ);
						num2 = 52;
						continue;
					case 28:
						if (spr_u23C.ᜏ - spr_u23C.\u171E > 1)
						{
							num2 = 16;
							continue;
						}
						return array;
					case 29:
						if (A_0 != TiffTag.TRANSFERFUNCTION)
						{
							num2 = 72;
							continue;
						}
						num2 = 14;
						continue;
					case 30:
						num2 = 17;
						continue;
					case 31:
						return array;
					case 32:
						return array;
					case 33:
						num2 = 67;
						continue;
					case 34:
						goto IL_038A;
					case 35:
						if (A_0 <= TiffTag.BITSPERSAMPLE)
						{
							num2 = 69;
							continue;
						}
						num2 = 27;
						continue;
					case 36:
						goto IL_04FC;
					case 37:
						if (A_0 != TiffTag.FILLORDER)
						{
							num2 = 53;
							continue;
						}
						array = new sprᨌ[1];
						array[0].ᜀ(spr_u23C.ᜍ);
						num2 = 56;
						continue;
					case 38:
						num2 = 0;
						continue;
					case 39:
						array[0].ᜀ(spr_u23C.\u171E == 1 && spr_u23C.ᜟ[0] == ExtraSample.ASSOCALPHA);
						num2 = 25;
						continue;
					case 40:
						return array;
					case 41:
						if (A_0 <= TiffTag.PLANARCONFIG)
						{
							num2 = 6;
							continue;
						}
						num2 = 45;
						continue;
					case 42:
						switch (A_0)
						{
						case TiffTag.ORIENTATION:
							array = new sprᨌ[1];
							array[0].ᜀ(spr_u23C.ᜎ);
							num2 = 54;
							continue;
						case (TiffTag)275:
						case (TiffTag)276:
						case TiffTag.STRIPBYTECOUNTS:
						case TiffTag.XRESOLUTION:
						case TiffTag.YRESOLUTION:
							return array;
						case TiffTag.SAMPLESPERPIXEL:
							array = new sprᨌ[1];
							array[0].ᜀ(spr_u23C.ᜏ);
							num2 = 64;
							continue;
						case TiffTag.ROWSPERSTRIP:
							array = new sprᨌ[1];
							array[0].ᜀ(spr_u23C.ᜐ);
							num2 = 31;
							continue;
						case TiffTag.MINSAMPLEVALUE:
							array = new sprᨌ[1];
							array[0].ᜀ(spr_u23C.ᜑ);
							num2 = 26;
							continue;
						case TiffTag.MAXSAMPLEVALUE:
							array = new sprᨌ[1];
							array[0].ᜀ(spr_u23C.\u1712);
							num2 = 34;
							continue;
						case TiffTag.PLANARCONFIG:
							array = new sprᨌ[1];
							array[0].ᜀ(spr_u23C.\u1718);
							num2 = 4;
							continue;
						default:
							num2 = 8;
							continue;
						}
						break;
					case 43:
						num2 = 15;
						continue;
					case 44:
						goto IL_03B9;
					case 45:
						if (A_0 <= TiffTag.WHITEPOINT)
						{
							num2 = 13;
							continue;
						}
						num2 = 68;
						continue;
					case 46:
						goto IL_03F2;
					case 47:
						return array;
					case 48:
						goto IL_0421;
					case 49:
						if (A_0 != TiffTag.BITSPERSAMPLE)
						{
							num2 = 38;
							continue;
						}
						array = new sprᨌ[1];
						array[0].ᜀ(spr_u23C.ᜈ);
						num2 = 3;
						continue;
					case 50:
						return array;
					case 51:
					{
						spr\u21FD spr_u21FD;
						if (spr_u21FD != null)
						{
							num2 = 66;
							continue;
						}
						return array;
					}
					case 52:
						goto IL_01A3;
					case 53:
						num2 = 42;
						continue;
					case 54:
						return array;
					case 55:
						goto IL_035B;
					case 56:
						return array;
					case 57:
						num2 = 29;
						continue;
					case 58:
						num2 = 55;
						continue;
					case 59:
						return array;
					case 60:
						return array;
					case 61:
						return array;
					case 62:
						if (A_0 != TiffTag.SUBFILETYPE)
						{
							num2 = 2;
							continue;
						}
						array = new sprᨌ[1];
						array[0].ᜀ(spr_u23C.ᜇ);
						num2 = 48;
						continue;
					case 63:
						goto IL_02C5;
					case 64:
						return array;
					case 65:
						return array;
					case 66:
					{
						array = new sprᨌ[1];
						spr\u21FD spr_u21FD;
						array[0].ᜀ(spr_u21FD.ᜐ());
						num2 = 9;
						continue;
					}
					case 67:
						switch (A_0)
						{
						case TiffTag.MATTEING:
							array = new sprᨌ[1];
							num2 = 39;
							continue;
						case TiffTag.DATATYPE:
							array = new sprᨌ[1];
							array[0].ᜀ(spr_u23C.ᜉ - 1);
							num2 = 65;
							continue;
						case TiffTag.IMAGEDEPTH:
							array = new sprᨌ[1];
							array[0].ᜀ(spr_u23C.ᜃ);
							num2 = 59;
							continue;
						case TiffTag.TILEDEPTH:
							array = new sprᨌ[1];
							array[0].ᜀ(spr_u23C.ᜆ);
							num2 = 32;
							continue;
						default:
							num2 = 43;
							continue;
						}
						break;
					case 68:
						switch (A_0)
						{
						case TiffTag.INKSET:
							array = new sprᨌ[1];
							array[0].ᜀ(InkSet.CMYK);
							num2 = 61;
							continue;
						case TiffTag.INKNAMES:
						case (TiffTag)335:
						case TiffTag.TARGETPRINTER:
							return array;
						case TiffTag.NUMBEROFINKS:
							array = new sprᨌ[1];
							array[0].ᜀ(4);
							num2 = 7;
							continue;
						case TiffTag.DOTRANGE:
							array = new sprᨌ[2];
							array[0].ᜀ(0);
							array[1].ᜀ((1 << (int)spr_u23C.ᜈ) - 1);
							num2 = 50;
							continue;
						case TiffTag.EXTRASAMPLES:
							array = new sprᨌ[2];
							array[0].ᜀ(spr_u23C.\u171E);
							array[1].ᜀ(spr_u23C.ᜟ);
							num2 = 71;
							continue;
						case TiffTag.SAMPLEFORMAT:
							array = new sprᨌ[1];
							array[0].ᜀ(spr_u23C.ᜉ);
							num2 = 21;
							continue;
						default:
							num2 = 19;
							continue;
						}
						break;
					case 69:
						num2 = 62;
						continue;
					case 70:
						sprὋ.ᜀ(spr_u23C);
						num2 = 1;
						continue;
					case 71:
						goto IL_04AC;
					case 72:
						num2 = 18;
						continue;
					}
					break;
					IL_01A8:
					array = new sprᨌ[1];
					array[0].ᜀ(spr_u23C.ᜩ);
					num2 = 11;
					continue;
					IL_08F2:
					num2 = 70;
					continue;
					IL_0AAD:
					array = new sprᨌ[3];
					array[0].ᜀ(spr_u23C.ᜪ[0]);
					num2 = 28;
				}
			}
			return array;
			IL_01A3:
			return array;
			IL_01D7:
			if (true)
			{
			}
			IL_020E:
			IL_0248:
			IL_0259:
			IL_02C5:
			IL_0304:
			IL_035B:
			IL_038A:
			IL_03B9:
			IL_03F2:
			IL_0421:
			IL_04AC:
			return array;
			IL_04FC:
			sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("종\ue787ꪉﾋﺍ\uf18f\uf191\uf193뚕ﺗ\uf599\uee9b뺝芟\uf6a1횣장욧\ud9a9쪫쮭슯\uf4b1솳\ud8b5\udbb7캹햻톽꺿\ue0c1\ue4c3닅꧇귉", num), new object[0]);
			return null;
		}
		}
	}

	// Token: 0x060017D3 RID: 6099 RVA: 0x001244B8 File Offset: 0x001234B8
	public bool ᜐ()
	{
		int num = 3;
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜢ = this.ᜱ;
				int num2 = 197;
				for (;;)
				{
					TiffTag tiffTag;
					spr\u242F[] array;
					int num4;
					int num6;
					sprᜃ sprᜃ;
					sprᜃ sprᜃ2;
					bool flag2;
					int num8;
					bool flag3;
					int num10;
					byte[] array2;
					int num17;
					int num20;
					switch (num2)
					{
					case 0:
						if (tiffTag != TiffTag.EXTRASAMPLES)
						{
							num2 = 204;
							continue;
						}
						goto IL_290D;
					case 1:
						if (this.ᜣ.ᜡ == 1)
						{
							num2 = 135;
							continue;
						}
						goto IL_2B07;
					case 2:
					{
						this.ᜣ.ᜤ = true;
						int num3 = 1;
						num2 = 24;
						continue;
					}
					case 3:
					{
						short num5;
						if (this.ᜀ(array[num4], out num5))
						{
							num2 = 257;
							continue;
						}
						return false;
					}
					case 4:
					{
						TiffTag tiffTag2;
						if (tiffTag2 <= TiffTag.TILEBYTECOUNTS)
						{
							num2 = 306;
							continue;
						}
						num2 = 354;
						continue;
					}
					case 5:
						num2 = 89;
						continue;
					case 6:
						if (num6 < this.ᝀ)
						{
							num2 = 352;
							continue;
						}
						goto IL_0F13;
					case 7:
						goto IL_19EE;
					case 8:
						return false;
					case 9:
					{
						int num7 = (int)sprᜃ.ᜀ();
						num2 = 191;
						continue;
					}
					case 10:
					{
						sprὋ.ᜀ(this, this.ᜮ, PdfNamedAction.b("펀\ue682\ue484\ue386춈\ue28aﾌ\uea8e\uf290\ue792杖\ue596\ue098", num), PdfNamedAction.b("婢뎂\uf884붆ꦈ\ue28a\ue38c年\uf090ﾒﲔ\uf396릘쾚풜\ud99e\ue7a0莢솤캦\udba8캪캬\udbae\udeb0솲체貶馸쾺\udcbc\ud8be닀\ue3c2꓄뗆곈\uebcaꏌꃎꗐ\uf3d2ꛔ룖ꯘ꿚룜믞쇠諢诤쟦裨飪軬諮鿰韲鳴駶黸\udbfa鋼跾攀昂眄", num), new object[] { this.ᜟ });
						bool flag = true;
						num2 = 158;
						continue;
					}
					case 11:
						if (num6 >= this.ᝀ)
						{
							num2 = 277;
							continue;
						}
						num2 = 130;
						continue;
					case 12:
						if (sprᜃ2.ᜆ() != TiffType.NOTYPE)
						{
							num2 = 67;
							continue;
						}
						goto IL_1517;
					case 13:
						if (num6 < this.ᝀ)
						{
							num2 = 88;
							continue;
						}
						goto IL_19EE;
					case 14:
						goto IL_20FF;
					case 15:
						goto IL_18E0;
					case 16:
						if (this.ᜂ(this.ᜣ))
						{
							num2 = 188;
							continue;
						}
						goto IL_1682;
					case 17:
						this.ᜣ.ᜋ = Photometric.YCBCR;
						sprὋ.ᜀ(this, this.ᜮ, PdfNamedAction.b("펀\ue682\ue484\ue386춈\ue28aﾌ\uea8e\uf290\ue792杖\ue596\ue098", num), PdfNamedAction.b("톀\ueb82\uea84\uf386\ue688\ue68a\ue88cﮎ\ue390朗\uf694랖\ued98漢煮뾞힠슢즤튦첨讪첬\udcae슰욲\ud8b4튶\uddb8鮺풼톾ꋀ곂럄뗆곈\ua8ca만\ue3ce\uf1d0닒ꛔꓖ곘뛚드뇞蛠쏢臤蛦鷨諪췬蛮苰폲곴듶鯸룺迼\udffe栀洂瘄猆氈樊椌⼎縐甒㔔䔖帘多", num), new object[0]);
						num2 = 166;
						continue;
					case 18:
						num2 = 260;
						continue;
					case 19:
						num2 = 287;
						continue;
					case 20:
						if (this.\u173F[num6].ᜄ() == 0)
						{
							num2 = 141;
							continue;
						}
						if (true)
						{
						}
						sprᜃ = this.\u173F[num6];
						flag2 = false;
						num2 = 215;
						continue;
					case 21:
						goto IL_2BE8;
					case 22:
						goto IL_1231;
					case 23:
						num2 = 275;
						continue;
					case 24:
						goto IL_0B6B;
					case 25:
						num2 = 232;
						continue;
					case 26:
						if (sprᜃ.ᜀ() != -1)
						{
							num2 = 94;
							continue;
						}
						goto IL_226C;
					case 27:
						if (this.ᜣ.ᜡ <= 1)
						{
							num2 = 337;
							continue;
						}
						goto IL_0633;
					case 28:
						if (array[num8].ᜁ == TiffTag.BITSPERSAMPLE)
						{
							num2 = 19;
							continue;
						}
						goto IL_0A53;
					case 29:
					{
						short num9;
						if (!this.ᜀ(array[num8].ᜁ, new object[] { num9 }))
						{
							num2 = 358;
							continue;
						}
						goto IL_0A3C;
					}
					case 30:
						if (this.\u173F[num6].ᜇ() != array[num4].ᜁ)
						{
							num2 = 177;
							continue;
						}
						num2 = 20;
						continue;
					case 31:
						goto IL_21CB;
					case 32:
						if (flag3)
						{
							num2 = 361;
							continue;
						}
						goto IL_14A7;
					case 33:
						if (!this.ᜀ(TiffTag.SAMPLESPERPIXEL, new object[] { 3 }))
						{
							num2 = 155;
							continue;
						}
						goto IL_0B3D;
					case 34:
						num2 = 97;
						continue;
					case 35:
					{
						TiffTag tiffTag2;
						switch (tiffTag2)
						{
						case TiffTag.STRIPBYTECOUNTS:
							goto IL_1D4D;
						case TiffTag.MINSAMPLEVALUE:
						case TiffTag.MAXSAMPLEVALUE:
							goto IL_0984;
						default:
							num2 = 301;
							continue;
						}
						break;
					}
					case 36:
						goto IL_14A7;
					case 37:
						goto IL_0A3C;
					case 38:
						sprὋ.ᜀ(this, this.ᜮ, PdfNamedAction.b("펀\ue682\ue484\ue386춈\ue28aﾌ\uea8e\uf290\ue792杖\ue596\ue098", num), PdfNamedAction.b("톀\ueb82\uea84\uf386\ue688\ue68a\ue88cﮎ\ue390朗\uf694랖\ued98漢煮뾞좠킢薤쪦삨\ud8aa\udeac욮\udfb0풲馴鞶\ud8b8좺캼쪾곀ꫂꯄꃆ\ue9c8꿊곌믎냐\uf3d2볔ꓖ律苚黜뷞ꋠ釢", num), new object[0]);
						num2 = 43;
						continue;
					case 39:
						if (this.ᜣ.\u1718 == PlanarConfig.CONTIG)
						{
							num2 = 343;
							continue;
						}
						goto IL_1847;
					case 40:
						goto IL_06B6;
					case 41:
						num2 = 27;
						continue;
					case 42:
						if (!this.ᜀ(TiffTag.SAMPLESPERPIXEL, new object[] { 1 }))
						{
							num2 = 212;
							continue;
						}
						goto IL_0B3D;
					case 43:
						if (!this.ᜀ(TiffTag.PHOTOMETRIC, new object[] { Photometric.YCBCR }))
						{
							num2 = 185;
							continue;
						}
						goto IL_0711;
					case 44:
						if (this.ᜣ.ᜊ == Compression.NONE)
						{
							num2 = 81;
							continue;
						}
						goto IL_1847;
					case 45:
						num2 = 326;
						continue;
					case 46:
						num2 = 342;
						continue;
					case 47:
						num2 = 82;
						continue;
					case 48:
						goto IL_2B8C;
					case 49:
						goto IL_10E5;
					case 50:
						num2 = 322;
						continue;
					case 51:
						goto IL_2B07;
					case 52:
						num2 = 289;
						continue;
					case 53:
						if (!this.ᜀ(TiffTag.BITSPERSAMPLE, new object[] { 8 }))
						{
							num2 = 269;
							continue;
						}
						goto IL_2A3E;
					case 54:
						switch (tiffTag)
						{
						case TiffTag.IMAGEDEPTH:
						case TiffTag.TILEDEPTH:
							goto IL_290D;
						default:
							num2 = 261;
							continue;
						}
						break;
					case 55:
						this.ᜀ(TiffTag.COMPRESSION, new object[] { Compression.NONE });
						num2 = 48;
						continue;
					case 56:
						if (this.ᜣ.ᜋ != Photometric.MINISWHITE)
						{
							num2 = 202;
							continue;
						}
						goto IL_21CB;
					case 57:
						return false;
					case 58:
						num2 = 282;
						continue;
					case 59:
						goto IL_2536;
					case 60:
					{
						TiffTag tiffTag2 = array[num8].ᜁ;
						num2 = 256;
						continue;
					}
					case 61:
						goto IL_09D8;
					case 62:
						goto IL_0A3C;
					case 63:
						goto IL_2908;
					case 64:
						num2 = 123;
						continue;
					case 65:
						if (this.ᜧ())
						{
							num2 = 254;
							continue;
						}
						num2 = 102;
						continue;
					case 66:
						if (this.\u173F[num6].ᜇ() >= array[num10].ᜁ)
						{
							num2 = 49;
							continue;
						}
						num6++;
						num2 = 348;
						continue;
					case 67:
						sprᜃ2 = this.\u173F[++num6];
						num2 = 150;
						continue;
					case 68:
						num2 = 176;
						continue;
					case 69:
						num2 = 265;
						continue;
					case 70:
						if (this.ᜣ.ᜊ == Compression.OJPEG)
						{
							num2 = 69;
							continue;
						}
						goto IL_201F;
					case 71:
						if (this.ᜣ.ᜡ == 0)
						{
							num2 = 248;
							continue;
						}
						this.ᜣ.ᜠ = this.ᜣ.ᜡ;
						num2 = 196;
						continue;
					case 72:
					{
						int num11 = this.ᜇ(array[num4]);
						num2 = 128;
						continue;
					}
					case 73:
						goto IL_0B6B;
					case 74:
						goto IL_1F8A;
					case 75:
						if (array[num4].ᜃ == 1)
						{
							num2 = 72;
							continue;
						}
						num2 = 83;
						continue;
					case 76:
						goto IL_2BBA;
					case 77:
						if (!this.\u1712(7))
						{
							num2 = 55;
							continue;
						}
						goto IL_2B8C;
					case 78:
						if (this.ᜣ.ᜣ[0] != this.ᜣ.ᜣ[1])
						{
							num2 = 153;
							continue;
						}
						goto IL_1847;
					case 79:
						if (this.ᜣ.ᜢ[0] != 0U)
						{
							num2 = 167;
							continue;
						}
						goto IL_1682;
					case 80:
						goto IL_1DAA;
					case 81:
						num2 = 78;
						continue;
					case 82:
						if (tiffTag != TiffTag.STRIPOFFSETS)
						{
							num2 = 132;
							continue;
						}
						goto IL_07D3;
					case 83:
						if (array[num4].ᜂ == TiffType.LONG)
						{
							num2 = 231;
							continue;
						}
						num2 = 3;
						continue;
					case 84:
						goto IL_0C2B;
					case 85:
					{
						short num12;
						if (num4 >= (int)num12)
						{
							num2 = 119;
							continue;
						}
						num2 = 160;
						continue;
					}
					case 86:
						goto IL_2CE4;
					case 87:
						if (sprᜃ.ᜀ() != -3)
						{
							num2 = 9;
							continue;
						}
						goto IL_226C;
					case 88:
						num2 = 296;
						continue;
					case 89:
						if (sprᜃ.ᜇ() != array[num4].ᜁ)
						{
							num2 = 199;
							continue;
						}
						goto IL_223A;
					case 90:
						num2 = 194;
						continue;
					case 91:
						num2 = 103;
						continue;
					case 92:
						return false;
					case 93:
						if (!this.\u1712(1))
						{
							num2 = 338;
							continue;
						}
						num2 = 190;
						continue;
					case 94:
						num2 = 87;
						continue;
					case 95:
						goto IL_1C62;
					case 96:
						goto IL_09D8;
					case 97:
					{
						bool flag;
						if (!flag)
						{
							num2 = 10;
							continue;
						}
						goto IL_2F69;
					}
					case 98:
						goto IL_2EAD;
					case 99:
					{
						int num7;
						if (!this.ᜀ(array[num4], num7))
						{
							num2 = 140;
							continue;
						}
						goto IL_226C;
					}
					case 100:
						goto IL_18E0;
					case 101:
						goto IL_0A3C;
					case 102:
						if (this.\u171B() == 0)
						{
							num2 = 300;
							continue;
						}
						return true;
					case 103:
					{
						double num13;
						if (!this.ᜀ(array[num8].ᜁ, new object[] { num13 }))
						{
							num2 = 184;
							continue;
						}
						goto IL_0A3C;
					}
					case 104:
						if (this.ᜣ.ᜋ == Photometric.MINISBLACK)
						{
							num2 = 31;
							continue;
						}
						goto IL_0B3D;
					case 105:
						goto IL_0A3C;
					case 106:
					{
						TiffTag tiffTag2;
						if (tiffTag2 != TiffTag.STRIPOFFSETS)
						{
							num2 = 249;
							continue;
						}
						goto IL_14D5;
					}
					case 107:
					{
						short num12;
						if (num8 >= (int)num12)
						{
							num2 = 50;
							continue;
						}
						num2 = 234;
						continue;
					}
					case 108:
						goto IL_0A3C;
					case 109:
						if (this.ᜣ.ᜋ == Photometric.YCBCR)
						{
							num2 = 84;
							continue;
						}
						num2 = 56;
						continue;
					case 110:
						goto IL_0E81;
					case 111:
						if (this.ᜣ.ᜡ != (int)this.ᜣ.ᜏ)
						{
							num2 = 246;
							continue;
						}
						goto IL_1575;
					case 112:
						if (this.ᜣ.\u1718 == PlanarConfig.SEPARATE)
						{
							num2 = 164;
							continue;
						}
						goto IL_1575;
					case 113:
						goto IL_18E0;
					case 114:
						return false;
					case 115:
						goto IL_2EAD;
					case 116:
						switch (tiffTag)
						{
						case TiffTag.ROWSPERSTRIP:
							goto IL_290D;
						case TiffTag.STRIPBYTECOUNTS:
							goto IL_07D3;
						default:
							num2 = 335;
							continue;
						}
						break;
					case 117:
						if (!this.\u1712(26))
						{
							num2 = 268;
							continue;
						}
						goto IL_1A92;
					case 118:
						num2 = 317;
						continue;
					case 119:
						num2 = 32;
						continue;
					case 120:
						if (!flag2)
						{
							num2 = 230;
							continue;
						}
						goto IL_18E0;
					case 121:
						goto IL_18E0;
					case 122:
						num2 = 217;
						continue;
					case 123:
					{
						TiffTag tiffTag2;
						if (tiffTag2 != TiffTag.BITSPERSAMPLE)
						{
							num2 = 274;
							continue;
						}
						goto IL_0984;
					}
					case 124:
						sprᜃ = this.\u173F[++num6];
						num2 = 355;
						continue;
					case 125:
						switch (tiffTag)
						{
						case TiffTag.TILEWIDTH:
						case TiffTag.TILELENGTH:
							goto IL_290D;
						case TiffTag.TILEOFFSETS:
						case TiffTag.TILEBYTECOUNTS:
							goto IL_07D3;
						default:
							num2 = 139;
							continue;
						}
						break;
					case 126:
					{
						int num14;
						if (this.ᜀ(array[num4], out num14))
						{
							num2 = 203;
							continue;
						}
						return false;
					}
					case 127:
						return false;
					case 128:
					{
						int num11;
						if (!this.ᜀ(array[num4].ᜁ, new object[] { num11 }))
						{
							num2 = 92;
							continue;
						}
						goto IL_18E0;
					}
					case 129:
						if ((this.ᜡ & TiffFlags.SWAB) == TiffFlags.SWAB)
						{
							num2 = 244;
							continue;
						}
						goto IL_110F;
					case 130:
						if (sprᜃ.ᜆ() != TiffType.NOTYPE)
						{
							num2 = 124;
							continue;
						}
						goto IL_165E;
					case 131:
					{
						double num13;
						if (this.ᜀ(array[num8], out num13))
						{
							num2 = 91;
							continue;
						}
						return false;
					}
					case 132:
						num2 = 116;
						continue;
					case 133:
						return false;
					case 134:
					{
						int num15;
						if (this.ᜀ(array[num8], out num15))
						{
							num2 = 286;
							continue;
						}
						return false;
					}
					case 135:
						num2 = 243;
						continue;
					case 136:
					{
						spr\u242F spr_u242F;
						if (spr_u242F.ᜁ == TiffTag.SAMPLESPERPIXEL)
						{
							num2 = 46;
							continue;
						}
						goto IL_0E81;
					}
					case 137:
						if (num6 >= this.ᝀ)
						{
							num2 = 189;
							continue;
						}
						num2 = 12;
						continue;
					case 138:
						goto IL_18E0;
					case 139:
						num2 = 113;
						continue;
					case 140:
						array[num4].ᜁ = TiffTag.IGNORE;
						num2 = 310;
						continue;
					case 141:
						array[num4].ᜁ = TiffTag.IGNORE;
						num2 = 100;
						continue;
					case 142:
						return false;
					case 143:
						goto IL_06B6;
					case 144:
						num2 = 211;
						continue;
					case 145:
					{
						if (!this.ᜀ(this.ᜱ))
						{
							num2 = 327;
							continue;
						}
						this.ᜨ.ᜉ();
						this.\u1738 += 1;
						short num12 = this.ᜀ(this.ᜱ, out array, out this.ᜱ);
						num2 = 350;
						continue;
					}
					case 146:
						num2 = 134;
						continue;
					case 147:
						if (this.ᜁ(array[num8], array2) != 0)
						{
							num2 = 186;
							continue;
						}
						goto IL_0A3C;
					case 148:
						goto IL_084E;
					case 149:
						goto IL_13BD;
					case 150:
						if (num6 < this.ᝀ)
						{
							num2 = 122;
							continue;
						}
						goto IL_1DAA;
					case 151:
					{
						int num15;
						if (!this.ᜀ(array[num8].ᜁ, new object[] { num15 }))
						{
							num2 = 193;
							continue;
						}
						goto IL_0A3C;
					}
					case 152:
						goto IL_18E0;
					case 153:
						sprὋ.ᜀ(this, this.ᜮ, PdfNamedAction.b("펀\ue682\ue484\ue386춈\ue28aﾌ\uea8e\uf290\ue792杖\ue596\ue098", num), PdfNamedAction.b("婢뎂\uf884붆ꦈ\udc8aﾌ\ue08eﾐ\uf492떔떖\ue298ꪚ\ue09c붞膠얢첤슦얨쾪膬辮\ud8b0풲\udbb4\ud8b6쮸튺펼\ud8be\ue1c0ꋂꯄꏆ\ue9c8\ua8ca곌ꏎ닐ꛒ맔뛖귘닚돜룞쇠藢韤裦蓨쯪蓬苮郰铲郴鯶鳸闺髼课椀", num), new object[]
						{
							this.ᜟ,
							this.ᜂ(TiffTag.STRIPBYTECOUNTS).ᜅ()
						});
						num2 = 349;
						continue;
					case 154:
					{
						short num9;
						if (this.ᜀ(array[num8], out num9))
						{
							num2 = 325;
							continue;
						}
						return false;
					}
					case 155:
						return false;
					case 156:
						switch (tiffTag)
						{
						case TiffTag.IMAGEWIDTH:
						case TiffTag.IMAGELENGTH:
							goto IL_290D;
						case TiffTag.BITSPERSAMPLE:
							goto IL_18E0;
						case TiffTag.COMPRESSION:
							num2 = 75;
							continue;
						default:
							num2 = 47;
							continue;
						}
						break;
					case 157:
						if (!this.ᜁ(array[num4]))
						{
							num2 = 227;
							continue;
						}
						array[num4].ᜁ = TiffTag.IGNORE;
						num2 = 121;
						continue;
					case 158:
						goto IL_2F69;
					case 159:
					{
						FileType fileType;
						this.ᜀ(TiffTag.SUBFILETYPE, new object[] { fileType });
						num2 = 101;
						continue;
					}
					case 160:
						if (array[num4].ᜁ != TiffTag.IGNORE)
						{
							num2 = 240;
							continue;
						}
						goto IL_18E0;
					case 161:
						goto IL_084E;
					case 162:
						num2 = 222;
						continue;
					case 163:
						if (!this.\u1712(24))
						{
							num2 = 45;
							continue;
						}
						num2 = 238;
						continue;
					case 164:
						num2 = 111;
						continue;
					case 165:
					{
						int num16;
						if (num16 != -1)
						{
							num2 = 23;
							continue;
						}
						goto IL_201F;
					}
					case 166:
						goto IL_0711;
					case 167:
						num2 = 16;
						continue;
					case 168:
						if (!this.ᜀ(array[num8], this.ᜣ.ᜡ, ref this.ᜣ.ᜢ))
						{
							num2 = 210;
							continue;
						}
						goto IL_0A3C;
					case 169:
						if (array[num8].ᜃ != num17)
						{
							num2 = 170;
							continue;
						}
						goto IL_0DC5;
					case 170:
						goto IL_0A0C;
					case 171:
						goto IL_0D44;
					case 172:
						goto IL_0D55;
					case 173:
						if (this.ᜣ.ᜡ == 1)
						{
							num2 = 226;
							continue;
						}
						goto IL_0D38;
					case 174:
						if (!this.\u1712(8))
						{
							num2 = 38;
							continue;
						}
						num2 = 263;
						continue;
					case 175:
						this.ᜣ.\u1718 = PlanarConfig.CONTIG;
						sprὋ.ᜀ(this, this.ᜮ, PdfNamedAction.b("펀\ue682\ue484\ue386춈\ue28aﾌ\uea8e\uf290\ue792杖\ue596\ue098", num), PdfNamedAction.b("톀\uef82\ue484\ue986\ue888力\uee8c\ue08eﾐ\uf592ﲔ\uf096릘\uef9aﲜ\uf89e膠햢쒤쮦\udca8캪趬캮슰삲살\udab6\udcb8\udfba鶼횾꿀ꃂ\uaac4뗆믈껊껌믎\ufdd0\uf3d2듔ꓖ\uaad8껚냜뛞迠蓢엤菦裨鿪賬쿮飰胲헴银雸闺觼雾昀⌂氄椆稈缊栌渎甐㌒稔焖㤘砚甜樞传䠢尤", num), new object[0]);
						num2 = 242;
						continue;
					case 176:
						if (this.\u173F[num6].ᜇ() >= array[num10].ᜁ)
						{
							num2 = 22;
							continue;
						}
						num6++;
						num2 = 329;
						continue;
					case 177:
						goto IL_1378;
					case 178:
						num2 = 156;
						continue;
					case 179:
						if (num6 < this.ᝀ)
						{
							num2 = 68;
							continue;
						}
						goto IL_1231;
					case 180:
						num2 = 125;
						continue;
					case 181:
					{
						TiffTag tiffTag2;
						if (tiffTag2 != TiffTag.PAGENUMBER)
						{
							num2 = 237;
							continue;
						}
						goto IL_0873;
					}
					case 182:
						num2 = 173;
						continue;
					case 183:
						goto IL_165E;
					case 184:
						goto IL_10E0;
					case 185:
						return false;
					case 186:
					{
						int num18 = 1 << (int)this.ᜣ.ᜈ;
						goto IL_1C05;
					}
					case 187:
					{
						short num12;
						int num16 = sprὋ.ᜀ(array, num12, TiffTag.STRIPOFFSETS);
						num2 = 291;
						continue;
					}
					case 188:
						sprὋ.ᜀ(this, this.ᜮ, PdfNamedAction.b("펀\ue682\ue484\ue386춈\ue28aﾌ\uea8e\uf290\ue792杖\ue596\ue098", num), PdfNamedAction.b("婢뎂\uf884붆ꦈ즊\ue28c\ue88e\ue490\ue092떔떖\ue298ꪚ\ue09c붞膠얢첤슦얨쾪膬辮\ud8b0풲\udbb4\ud8b6쮸튺펼\ud8be\ue1c0ꋂꯄꏆ\ue9c8\ua8ca곌ꏎ닐ꛒ맔뛖귘닚돜룞쇠藢韤裦蓨쯪蓬苮郰铲郴鯶鳸闺髼课椀", num), new object[]
						{
							this.ᜟ,
							this.ᜂ(TiffTag.STRIPBYTECOUNTS).ᜅ()
						});
						num2 = 359;
						continue;
					case 189:
						goto IL_1517;
					case 190:
						if (!this.\u1712(2))
						{
							num2 = 272;
							continue;
						}
						this.ᜣ.ᜡ = this.ᜍ();
						this.ᜡ |= TiffFlags.ISTILED;
						num2 = 143;
						continue;
					case 191:
						if (sprᜃ.ᜀ() == -2)
						{
							num2 = 334;
							continue;
						}
						goto IL_2BBA;
					case 192:
						if (num6 < this.ᝀ)
						{
							num2 = 331;
							continue;
						}
						goto IL_20FF;
					case 193:
						goto IL_280D;
					case 194:
					{
						TiffTag tiffTag2;
						switch (tiffTag2)
						{
						case TiffTag.YCBCRSUBSAMPLING:
							goto IL_0873;
						case TiffTag.YCBCRPOSITIONING:
							goto IL_2F7D;
						case TiffTag.REFERENCEBLACKWHITE:
							this.ᜀ(array[num8]);
							num2 = 62;
							continue;
						default:
							num2 = 25;
							continue;
						}
						break;
					}
					case 195:
						goto IL_18E0;
					case 196:
						if (this.ᜣ.\u1718 == PlanarConfig.SEPARATE)
						{
							num2 = 353;
							continue;
						}
						goto IL_2ADD;
					case 197:
						if (this.ᜢ == 0U)
						{
							num2 = 267;
							continue;
						}
						num2 = 145;
						continue;
					case 198:
						this.ᜣ.\u1712 = (short)((1 << (int)this.ᜣ.ᜈ) - 1);
						num2 = 172;
						continue;
					case 199:
						goto IL_2D7B;
					case 200:
						num2 = 357;
						continue;
					case 201:
						num2 = 109;
						continue;
					case 202:
						num2 = 104;
						continue;
					case 203:
						num2 = 220;
						continue;
					case 204:
						num2 = 54;
						continue;
					case 205:
						num2 = 264;
						continue;
					case 206:
						if (array[num10].ᜂ != sprᜃ2.ᜆ())
						{
							num2 = 323;
							continue;
						}
						goto IL_1517;
					case 207:
						num2 = 163;
						continue;
					case 208:
						goto IL_0984;
					case 209:
					{
						int num19 = this.ᜇ(array[num8]);
						num2 = 218;
						continue;
					}
					case 210:
						return false;
					case 211:
						if ((this.ᜡ & TiffFlags.STRIPCHOP) == TiffFlags.STRIPCHOP)
						{
							num2 = 314;
							continue;
						}
						goto IL_2B07;
					case 212:
						return false;
					case 213:
						goto IL_247D;
					case 214:
					{
						int num18;
						if (array[num8].ᜃ == num18)
						{
							num2 = 245;
							continue;
						}
						num17 *= 2;
						short[] array3 = sprὋ.ᜂ(array2, 0, num17);
						short[] array4 = sprὋ.ᜂ(array2, num17, num17);
						short[] array5 = sprὋ.ᜂ(array2, 2 * num17, num17);
						this.ᜀ(array[num8].ᜁ, new object[] { array3, array4, array5 });
						num2 = 37;
						continue;
					}
					case 215:
						goto IL_223A;
					case 216:
						if (this.ᜣ.ᜋ == Photometric.PALETTE)
						{
							num2 = 333;
							continue;
						}
						goto IL_1A92;
					case 217:
						if (sprᜃ2.ᜇ() != array[num10].ᜁ)
						{
							num2 = 80;
							continue;
						}
						goto IL_2504;
					case 218:
					{
						int num19;
						if (!this.ᜀ(array[num8].ᜁ, new object[] { num19 }))
						{
							num2 = 114;
							continue;
						}
						goto IL_0A3C;
					}
					case 219:
						if (this.ᜧ == 0)
						{
							num2 = 297;
							continue;
						}
						return true;
					case 220:
					{
						int num14;
						if (!this.ᜀ(array[num4].ᜁ, new object[] { num14 }))
						{
							num2 = 74;
							continue;
						}
						goto IL_0D1D;
					}
					case 221:
					{
						short num12;
						if (num20 >= (int)num12)
						{
							num2 = 308;
							continue;
						}
						spr\u242F spr_u242F = array[num20];
						num2 = 129;
						continue;
					}
					case 222:
						if (this.ᜣ.ᜋ != Photometric.RGB)
						{
							num2 = 201;
							continue;
						}
						goto IL_0C2B;
					case 223:
						num6 = 0;
						num2 = 95;
						continue;
					case 224:
						if (!this.\u1712(16))
						{
							num2 = 162;
							continue;
						}
						goto IL_0B3D;
					case 225:
						num2 = 44;
						continue;
					case 226:
						this.ᜐ(25);
						num2 = 149;
						continue;
					case 227:
						return false;
					case 228:
						if (!this.\u1712(25))
						{
							num2 = 318;
							continue;
						}
						goto IL_13BD;
					case 229:
					{
						int num3;
						if (num3 >= this.ᜣ.ᜡ)
						{
							num2 = 213;
							continue;
						}
						num2 = 341;
						continue;
					}
					case 230:
						num2 = 26;
						continue;
					case 231:
						num2 = 126;
						continue;
					case 232:
					{
						TiffTag tiffTag2;
						if (tiffTag2 == TiffTag.DATATYPE)
						{
							num2 = 208;
							continue;
						}
						goto IL_2F7D;
					}
					case 233:
						goto IL_244A;
					case 234:
						if (array[num8].ᜁ != TiffTag.IGNORE)
						{
							num2 = 60;
							continue;
						}
						goto IL_0A3C;
					case 235:
						if (array[num8].ᜁ != TiffTag.COLORMAP)
						{
							num2 = 290;
							continue;
						}
						goto IL_0A0C;
					case 236:
						goto IL_0A3C;
					case 237:
						num2 = 251;
						continue;
					case 238:
						if (this.ᜣ.ᜡ == 1)
						{
							num2 = 316;
							continue;
						}
						goto IL_1682;
					case 239:
						goto IL_247D;
					case 240:
						num2 = 356;
						continue;
					case 241:
						if (!this.ᜧ())
						{
							num2 = 182;
							continue;
						}
						goto IL_0D38;
					case 242:
						goto IL_201F;
					case 243:
						if (this.ᜣ.ᜊ == Compression.NONE)
						{
							num2 = 144;
							continue;
						}
						goto IL_2B07;
					case 244:
					{
						spr\u242F spr_u242F;
						short num21 = (short)spr_u242F.ᜁ;
						sprὋ.ᜀ(ref num21);
						spr_u242F.ᜁ = (TiffTag)((ushort)num21);
						num21 = (short)spr_u242F.ᜂ;
						sprὋ.ᜀ(ref num21);
						spr_u242F.ᜂ = (TiffType)num21;
						sprὋ.ᜂ(ref spr_u242F.ᜃ);
						sprὋ.ᜀ(ref spr_u242F.ᜄ);
						num2 = 255;
						continue;
					}
					case 245:
					{
						short[] array6 = sprὋ.ᜂ(array2, 0, array[num8].ᜃ * 2);
						this.ᜀ(array[num8].ᜁ, new object[] { array6, array6, array6 });
						num2 = 108;
						continue;
					}
					case 246:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_1C05;
						default:
							goto IL_0962;
						}
						break;
					case 247:
						if (array[num4].ᜂ != sprᜃ.ᜆ())
						{
							num2 = 351;
							continue;
						}
						goto IL_165E;
					case 248:
						num2 = 311;
						continue;
					case 249:
						num2 = 35;
						continue;
					case 250:
						if (tiffTag <= TiffTag.TILEBYTECOUNTS)
						{
							num2 = 58;
							continue;
						}
						num2 = 0;
						continue;
					case 251:
						goto IL_2F7D;
					case 252:
					{
						TiffTag tiffTag2;
						if (tiffTag2 != TiffTag.TRANSFERFUNCTION)
						{
							num2 = 205;
							continue;
						}
						goto IL_0F66;
					}
					case 253:
						if (this.ᜩ == 0)
						{
							num2 = 344;
							continue;
						}
						num2 = 65;
						continue;
					case 254:
						this.ᜧ = this.ᜋ();
						num2 = 219;
						continue;
					case 255:
						goto IL_110F;
					case 256:
					{
						TiffTag tiffTag2;
						if (tiffTag2 <= TiffTag.PAGENUMBER)
						{
							num2 = 118;
							continue;
						}
						num2 = 4;
						continue;
					}
					case 257:
						num2 = 332;
						continue;
					case 258:
						if (num6 < this.ᝀ)
						{
							num2 = 259;
							continue;
						}
						goto IL_10E5;
					case 259:
						num2 = 66;
						continue;
					case 260:
						goto IL_2F7D;
					case 261:
						num2 = 15;
						continue;
					case 262:
						goto IL_2CE4;
					case 263:
						if (this.ᜣ.ᜋ == Photometric.RGB)
						{
							num2 = 17;
							continue;
						}
						goto IL_0711;
					case 264:
					{
						TiffTag tiffTag2;
						switch (tiffTag2)
						{
						case TiffTag.COLORMAP:
							goto IL_0F66;
						case TiffTag.HALFTONEHINTS:
							goto IL_0873;
						case TiffTag.TILEWIDTH:
						case TiffTag.TILELENGTH:
							goto IL_2F7D;
						case TiffTag.TILEOFFSETS:
							goto IL_14D5;
						case TiffTag.TILEBYTECOUNTS:
							goto IL_1D4D;
						default:
							num2 = 18;
							continue;
						}
						break;
					}
					case 265:
						if (this.ᜣ.\u1718 == PlanarConfig.SEPARATE)
						{
							num2 = 187;
							continue;
						}
						goto IL_201F;
					case 266:
						if (!this.\u1712(19))
						{
							num2 = 198;
							continue;
						}
						goto IL_0D55;
					case 267:
						return false;
					case 268:
						goto IL_239F;
					case 269:
						return false;
					case 270:
						if (this.\u173F[num6].ᜇ() >= array[num4].ᜁ)
						{
							num2 = 288;
							continue;
						}
						num6++;
						num2 = 320;
						continue;
					case 271:
						num2 = 241;
						continue;
					case 272:
						this.ᜣ.ᜡ = this.ᜎ();
						this.ᜣ.ᜄ = this.ᜣ.ᜁ;
						this.ᜣ.ᜅ = this.ᜣ.ᜐ;
						this.ᜣ.ᜆ = this.ᜣ.ᜃ;
						this.ᜡ &= ~TiffFlags.ISTILED;
						num2 = 40;
						continue;
					case 273:
						num2 = 30;
						continue;
					case 274:
						num2 = 305;
						continue;
					case 275:
					{
						int num16;
						if (array[num16].ᜃ == 1)
						{
							num2 = 175;
							continue;
						}
						goto IL_201F;
					}
					case 276:
						if (array[num10].ᜁ != TiffTag.IGNORE)
						{
							num2 = 312;
							continue;
						}
						goto IL_1517;
					case 277:
						goto IL_165E;
					case 278:
						num2 = 174;
						continue;
					case 279:
						sprὋ.ᜀ(this, this.ᜮ, PdfNamedAction.b("펀\ue682\ue484\ue386춈\ue28aﾌ\uea8e\uf290\ue792杖\ue596\ue098", num), PdfNamedAction.b("쎀\uea82\uf184\uf486\ud988\uee8aﾌ\udc8e\uf090ﺒ\ue594ﮖﲘ뮚\ue99cﺞ욠莢첤풦覨욪쒬\udcae슰\udab2\udbb4킶閸鮺\udcbc첾닀뛂\ua8c4껆ꟈ곊\uedcc\uf7ce\uf1d0뇒볔ꏖ\uaad8ﯚ규뫞鏠쏢雤蛦蓨鯪臬諮", num), new object[0]);
						num2 = 53;
						continue;
					case 280:
						if (array[num4].ᜁ < this.\u173F[num6].ᜇ())
						{
							num2 = 34;
							continue;
						}
						goto IL_2BE8;
					case 281:
						goto IL_2D08;
					case 282:
						if (tiffTag != TiffTag.PLANARCONFIG)
						{
							num2 = 180;
							continue;
						}
						goto IL_290D;
					case 283:
						this.ᜈ();
						num2 = 51;
						continue;
					case 284:
						goto IL_2ADD;
					case 285:
						num2 = 61;
						continue;
					case 286:
						num2 = 151;
						continue;
					case 287:
						if (array[num8].ᜂ == TiffType.LONG)
						{
							num2 = 146;
							continue;
						}
						goto IL_0A53;
					case 288:
						goto IL_0F13;
					case 289:
					{
						int num16;
						if (array[num16].ᜃ == 1)
						{
							num2 = 293;
							continue;
						}
						goto IL_201F;
					}
					case 290:
						num2 = 169;
						continue;
					case 291:
					{
						int num16;
						if (num16 != -1)
						{
							num2 = 52;
							continue;
						}
						goto IL_201F;
					}
					case 292:
						goto IL_1517;
					case 293:
					{
						short num12;
						int num16 = sprὋ.ᜀ(array, num12, TiffTag.STRIPBYTECOUNTS);
						num2 = 165;
						continue;
					}
					case 294:
						if (array[num10].ᜁ < this.\u173F[num6].ᜇ())
						{
							num2 = 14;
							continue;
						}
						goto IL_2536;
					case 295:
						if (!this.\u1712(6))
						{
							num2 = 279;
							continue;
						}
						goto IL_2A3E;
					case 296:
						if (this.\u173F[num6].ᜇ() != array[num10].ᜁ)
						{
							num2 = 7;
							continue;
						}
						goto IL_1231;
					case 297:
						goto IL_0849;
					case 298:
						goto IL_1FC6;
					case 299:
						if ((this.ᜡ & TiffFlags.ISTILED) != TiffFlags.ISTILED)
						{
							num2 = 283;
							continue;
						}
						goto IL_2B07;
					case 300:
						goto IL_2644;
					case 301:
						num2 = 181;
						continue;
					case 302:
					{
						short num12;
						if (num10 >= (int)num12)
						{
							num2 = 36;
							continue;
						}
						num2 = 276;
						continue;
					}
					case 303:
					{
						FileType fileType;
						if (fileType != (FileType)0)
						{
							num2 = 159;
							continue;
						}
						goto IL_0A3C;
					}
					case 304:
						if (this.ᜣ.ᜊ != Compression.OJPEG)
						{
							num2 = 207;
							continue;
						}
						goto IL_1847;
					case 305:
						goto IL_2F7D;
					case 306:
						num2 = 252;
						continue;
					case 307:
						if (array[num8].ᜃ == 1)
						{
							num2 = 209;
							continue;
						}
						num2 = 28;
						continue;
					case 308:
					{
						num6 = 0;
						bool flag = false;
						flag3 = false;
						num4 = 0;
						num2 = 298;
						continue;
					}
					case 309:
						if (!this.ᜀ(array[num8], this.ᜣ.ᜡ, ref this.ᜣ.ᜣ))
						{
							num2 = 127;
							continue;
						}
						goto IL_0A3C;
					case 310:
						goto IL_18E0;
					case 311:
						goto IL_08D1;
					case 312:
						num2 = 192;
						continue;
					case 313:
						goto IL_09D8;
					case 314:
						num2 = 299;
						continue;
					case 315:
						this.ᜣ.ᜤ = false;
						num2 = 239;
						continue;
					case 316:
						num2 = 79;
						continue;
					case 317:
					{
						TiffTag tiffTag2;
						if (tiffTag2 <= TiffTag.BITSPERSAMPLE)
						{
							num2 = 200;
							continue;
						}
						num2 = 106;
						continue;
					}
					case 318:
						num2 = 336;
						continue;
					case 319:
					{
						OFileType ofileType;
						switch (ofileType)
						{
						case OFileType.REDUCEDIMAGE:
						{
							FileType fileType = FileType.REDUCEDIMAGE;
							num2 = 313;
							continue;
						}
						case OFileType.PAGE:
						{
							FileType fileType = FileType.PAGE;
							num2 = 96;
							continue;
						}
						default:
							num2 = 285;
							continue;
						}
						break;
					}
					case 320:
						goto IL_2BE8;
					case 321:
					{
						short num12;
						if (!this.ᜁ(array, num12))
						{
							num2 = 142;
							continue;
						}
						goto IL_1847;
					}
					case 322:
						if (this.ᜣ.ᜊ == Compression.OJPEG)
						{
							num2 = 278;
							continue;
						}
						goto IL_0B3D;
					case 323:
						num2 = 137;
						continue;
					case 324:
						if (this.ᜀ(array[num8], 3 * num17))
						{
							num2 = 340;
							continue;
						}
						goto IL_0A3C;
					case 325:
						num2 = 29;
						continue;
					case 326:
						if (this.ᜣ.\u1718 == PlanarConfig.CONTIG)
						{
							num2 = 41;
							continue;
						}
						goto IL_124D;
					case 327:
						return false;
					case 328:
						goto IL_2504;
					case 329:
						goto IL_2D08;
					case 330:
						if (this.ᜣ.ᜡ > 1)
						{
							num2 = 2;
							continue;
						}
						goto IL_247D;
					case 331:
						num2 = 294;
						continue;
					case 332:
					{
						short num5;
						if (!this.ᜀ(array[num4].ᜁ, new object[] { num5 }))
						{
							num2 = 63;
							continue;
						}
						goto IL_0D1D;
					}
					case 333:
						num2 = 117;
						continue;
					case 334:
					{
						int num7 = (int)this.ᜣ.ᜏ;
						num2 = 76;
						continue;
					}
					case 335:
						num2 = 339;
						continue;
					case 336:
						if (this.ᜣ.ᜊ == Compression.OJPEG)
						{
							num2 = 271;
							continue;
						}
						goto IL_0D38;
					case 337:
						goto IL_124D;
					case 338:
						goto IL_2043;
					case 339:
						goto IL_18E0;
					case 340:
						goto IL_0DC5;
					case 341:
					{
						int num3;
						if (this.ᜣ.ᜢ[num3 - 1] > this.ᜣ.ᜢ[num3])
						{
							num2 = 315;
							continue;
						}
						num3++;
						num2 = 73;
						continue;
					}
					case 342:
					{
						if (!this.ᜁ(array[num20]))
						{
							num2 = 8;
							continue;
						}
						spr\u242F spr_u242F;
						spr_u242F.ᜁ = TiffTag.IGNORE;
						num2 = 110;
						continue;
					}
					case 343:
						num2 = 347;
						continue;
					case 344:
						goto IL_2B59;
					case 345:
						if (num6 < this.ᝀ)
						{
							num2 = 273;
							continue;
						}
						goto IL_1378;
					case 346:
						goto IL_1FC6;
					case 347:
						if (this.ᜣ.ᜡ > 2)
						{
							num2 = 225;
							continue;
						}
						goto IL_1847;
					case 348:
						goto IL_2536;
					case 349:
					{
						short num12;
						if (!this.ᜁ(array, num12))
						{
							num2 = 57;
							continue;
						}
						goto IL_1847;
					}
					case 350:
					{
						short num12;
						if (num12 == 0)
						{
							num2 = 233;
							continue;
						}
						this.ᜡ &= ~TiffFlags.BEENWRITING;
						this.ᜑ();
						this.ᜃ();
						this.ᜀ(TiffTag.PLANARCONFIG, new object[] { PlanarConfig.CONTIG });
						num20 = 0;
						num2 = 86;
						continue;
					}
					case 351:
						num2 = 11;
						continue;
					case 352:
						num2 = 270;
						continue;
					case 353:
						this.ᜣ.ᜠ /= (int)this.ᜣ.ᜏ;
						num2 = 284;
						continue;
					case 354:
					{
						TiffTag tiffTag2;
						switch (tiffTag2)
						{
						case TiffTag.DOTRANGE:
							goto IL_0873;
						case TiffTag.TARGETPRINTER:
						case TiffTag.EXTRASAMPLES:
							goto IL_2F7D;
						case TiffTag.SAMPLEFORMAT:
							goto IL_0984;
						case TiffTag.SMINSAMPLEVALUE:
						case TiffTag.SMAXSAMPLEVALUE:
							num2 = 131;
							continue;
						default:
							num2 = 90;
							continue;
						}
						break;
					}
					case 355:
						if (num6 < this.ᝀ)
						{
							num2 = 5;
							continue;
						}
						goto IL_2D7B;
					case 356:
						if (num6 >= this.ᝀ)
						{
							num2 = 223;
							continue;
						}
						goto IL_1C62;
					case 357:
					{
						TiffTag tiffTag2;
						if (tiffTag2 != TiffTag.OSUBFILETYPE)
						{
							num2 = 64;
							continue;
						}
						FileType fileType = (FileType)0;
						OFileType ofileType = (OFileType)this.ᜇ(array[num8]);
						num2 = 319;
						continue;
					}
					case 358:
						goto IL_12BC;
					case 359:
					{
						short num12;
						if (!this.ᜁ(array, num12))
						{
							num2 = 133;
							continue;
						}
						goto IL_1847;
					}
					case 360:
						if (tiffTag <= TiffTag.STRIPBYTECOUNTS)
						{
							num2 = 178;
							continue;
						}
						num2 = 250;
						continue;
					case 361:
						num6 = 0;
						num10 = 0;
						num2 = 148;
						continue;
					}
					break;
					IL_06B6:
					num2 = 71;
					continue;
					IL_0711:
					num2 = 295;
					continue;
					IL_07D3:
					this.ᜐ((int)sprᜃ.ᜄ());
					num2 = 138;
					continue;
					IL_084E:
					num2 = 302;
					continue;
					IL_0873:
					this.ᜂ(array[num8]);
					num2 = 236;
					continue;
					IL_0984:
					num2 = 307;
					continue;
					IL_09D8:
					num2 = 303;
					continue;
					IL_0A0C:
					num2 = 324;
					continue;
					IL_0A3C:
					num8++;
					num2 = 115;
					continue;
					IL_0A53:
					num2 = 154;
					continue;
					IL_0B3D:
					num2 = 216;
					continue;
					IL_0B6B:
					num2 = 229;
					continue;
					IL_0C2B:
					sprὋ.ᜀ(this, this.ᜮ, PdfNamedAction.b("펀\ue682\ue484\ue386춈\ue28aﾌ\uea8e\uf290\ue792杖\ue596\ue098", num), PdfNamedAction.b("튀\ue282\ue884\uf786\ue588\uee8aﺌ\udf8e\uf490\ue192얔ﺖ\ue198ﺚ\uf19c뾞햠슢스螦삨\ud8aa趬슮\ud8b0삲운\udeb6ힸ\udcba醼龾ꃀ냂뛄닆\ua4c8ꋊꏌ꣎\uf1d0냒뫔ꗖꯘ뻚뻜ꯞ쇠냢蓤諦駨蟪裬鳮ꇰ雲蟴ꟶ郸菺飼鏾℀甂搄欆簈渊ⴌ明成㌒☔", num), new object[0]);
					num2 = 33;
					continue;
					IL_0D1D:
					array[num4].ᜁ = TiffTag.IGNORE;
					num2 = 152;
					continue;
					IL_0D38:
					num2 = 171;
					continue;
					IL_0D55:
					num2 = 330;
					continue;
					IL_0DC5:
					array2 = new byte[array[num8].ᜃ * 2];
					num2 = 147;
					continue;
					IL_0E81:
					num20++;
					num2 = 262;
					continue;
					IL_0F13:
					num2 = 345;
					continue;
					IL_0F66:
					num17 = 1 << (int)this.ᜣ.ᜈ;
					num2 = 235;
					continue;
					IL_10E5:
					num2 = 13;
					continue;
					IL_110F:
					num2 = 136;
					continue;
					IL_1231:
					sprᜃ2 = this.\u173F[num6];
					num2 = 328;
					continue;
					IL_124D:
					num2 = 112;
					continue;
					IL_1378:
					flag3 = true;
					num2 = 195;
					continue;
					IL_13BD:
					num8 = 0;
					num2 = 98;
					continue;
					IL_14A7:
					num2 = 70;
					continue;
					IL_14D5:
					num2 = 168;
					continue;
					IL_1517:
					num10++;
					num2 = 161;
					continue;
					IL_1575:
					sprὋ.ᜀ(this, this.ᜮ, PdfNamedAction.b("펀\ue682\ue484\ue386춈\ue28aﾌ\uea8e\uf290\ue792杖\ue596\ue098", num), PdfNamedAction.b("婢뎂\uf884붆ꦈ\udf8a쒌즎힐뎒\uf194ﺖ\ueb98ﺚﺜ\ueb9e캠톢\udca4螦삨\ud8aa趬슮\ud8b0삲운\udeb6ힸ\udcba鶼춾꓀닂냄껆믈껊꧌\uefce\uf3d0꣒\ue4d4\uaad6ﯘﯚ믜뛞蓠迢臤쯦짨裪賬菮鋰蛲駴零跸鋺鏼飾℀攂眄栆搈⬊搌戎瀐琒瀔笖簘甚稜欞䤠", num), new object[]
					{
						this.ᜟ,
						this.ᜂ(TiffTag.STRIPBYTECOUNTS).ᜅ()
					});
					num2 = 321;
					continue;
					IL_165E:
					num2 = 120;
					continue;
					IL_1682:
					num2 = 39;
					continue;
					IL_1847:
					array = null;
					num2 = 266;
					continue;
					IL_18E0:
					num4++;
					num2 = 346;
					continue;
					IL_19EE:
					sprὋ.ᜀ(this, this.ᜮ, PdfNamedAction.b("펀\ue682\ue484\ue386춈\ue28aﾌ\uea8e\uf290\ue792杖\ue596\ue098", num), PdfNamedAction.b("婢뎂\uf884붆ꦈﺊ\ue38c\ue48eﾐﲒ\ue294練릘ﶚ\uf49c爵춠잢薤킦삨\udfaa얬辮얰튲튴鞶슸誺삼龾\ue9c0\uf3c2뷄볆\ufbc8\uf1ca뗌닎\uf8d0\uf3d2냔맖뫘듚\ua8dc뇞闠蛢韤苦跨", num), new object[]
					{
						this.ᜟ,
						(ushort)array[num10].ᜁ,
						(ushort)array[num10].ᜁ
					});
					this.ᜁ(new sprᜃ[] { sprὋ.ᜀ(array[num10].ᜁ, array[num10].ᜂ) }, 1);
					num6 = 0;
					num2 = 281;
					continue;
					IL_1A92:
					num2 = 304;
					continue;
					IL_1C05:
					num2 = 214;
					continue;
					IL_1C62:
					num2 = 280;
					continue;
					IL_1D4D:
					num2 = 309;
					continue;
					IL_1DAA:
					sprὋ.ᜀ(this, this.ᜮ, PdfNamedAction.b("펀\ue682\ue484\ue386춈\ue28aﾌ\uea8e\uf290\ue792杖\ue596\ue098", num), PdfNamedAction.b("婢뎂\uf884붆ꦈﲊﾌ\ue08eﾐ\uf492떔\uf396\uf898\uef9aﲜ뾞햠\udaa2햤슦覨킪鲬튮醰햲\udab4얶馸馺욼趾변\ue1c2ﻄ\ue7c6뷈\uaaca\uaacc\uefce룐듒믔룖ꯘ뻚맜", num), new object[]
					{
						this.ᜟ,
						array[num10].ᜂ,
						this.\u173F[num6 - 1].ᜅ()
					});
					array[num10].ᜁ = TiffTag.IGNORE;
					num2 = 292;
					continue;
					IL_1FC6:
					num2 = 85;
					continue;
					IL_201F:
					num2 = 93;
					continue;
					IL_20FF:
					num6 = 0;
					num2 = 59;
					continue;
					IL_21CB:
					sprὋ.ᜀ(this, this.ᜮ, PdfNamedAction.b("펀\ue682\ue484\ue386춈\ue28aﾌ\uea8e\uf290\ue792杖\ue596\ue098", num), PdfNamedAction.b("튀\ue282\ue884\uf786\ue588\uee8aﺌ\udf8e\uf490\ue192얔ﺖ\ue198ﺚ\uf19c뾞햠슢스螦삨\ud8aa趬슮\ud8b0삲운\udeb6ힸ\udcba醼龾ꃀ냂뛄닆\ua4c8ꋊꏌ꣎\uf1d0냒뫔ꗖꯘ뻚뻜ꯞ쇠냢蓤諦駨蟪裬鳮ꇰ雲蟴ꟶ郸菺飼鏾℀甂搄欆簈渊ⴌ明成㌒␔", num), new object[0]);
					num2 = 42;
					continue;
					IL_223A:
					num2 = 247;
					continue;
					IL_226C:
					tiffTag = array[num4].ᜁ;
					num2 = 360;
					continue;
					IL_247D:
					num2 = 77;
					continue;
					IL_2504:
					num2 = 206;
					continue;
					IL_2536:
					num2 = 258;
					continue;
					IL_290D:
					num2 = 157;
					continue;
					IL_2A3E:
					num2 = 224;
					continue;
					IL_2ADD:
					num2 = 228;
					continue;
					IL_2B07:
					this.ᜤ = -1;
					this.ᜥ = -1;
					this.\u173D = -1;
					this.ᜦ = -1;
					this.ᜧ = -1;
					this.ᜩ = this.ᜮ();
					num2 = 253;
					continue;
					IL_2B8C:
					num2 = 1;
					continue;
					IL_2BBA:
					num2 = 99;
					continue;
					IL_2BE8:
					num2 = 6;
					continue;
					IL_2CE4:
					num2 = 221;
					continue;
					IL_2D08:
					num2 = 179;
					continue;
					IL_2D7B:
					sprὋ.ᜀ(this, this.ᜮ, PdfNamedAction.b("펀\ue682\ue484\ue386춈\ue28aﾌ\uea8e\uf290\ue792杖\ue596\ue098", num), PdfNamedAction.b("婢뎂\uf884붆ꦈﲊﾌ\ue08eﾐ\uf492떔\uf396\uf898\uef9aﲜ뾞햠\udaa2햤슦覨킪鲬튮醰햲\udab4얶馸馺욼趾변\ue1c2ﻄ\ue7c6뷈\uaaca\uaacc\uefce룐듒믔룖ꯘ뻚맜", num), new object[]
					{
						this.ᜟ,
						array[num4].ᜂ,
						this.\u173F[num6 - 1].ᜅ()
					});
					array[num4].ᜁ = TiffTag.IGNORE;
					flag2 = true;
					num2 = 183;
					continue;
					IL_2EAD:
					num2 = 107;
					continue;
					IL_2F69:
					num6 = 0;
					num2 = 21;
					continue;
					IL_2F7D:
					this.ᜁ(array[num8]);
					num2 = 105;
				}
			}
			return false;
			IL_0633:
			this.ᜂ(PdfNamedAction.b("튀\uf782\uf784\uee86麗즊\uf48cﮎ\uf490킒杖\ue296\uf798\uef9a\uee9c", num));
			return false;
			IL_0849:
			sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("펀\ue682\ue484\ue386춈\ue28aﾌ\uea8e\uf290\ue792杖\ue596\ue098", num), PdfNamedAction.b("婢뎂\uf884붆ꦈ\ue88a\uec8c\ue18eﾐﲒ\ue194랖\uf198漢\uf39cﮞ춠욢薤\udda6첨\ud9aa슬辮얰\udab2\ud9b4튶馸좺풼얾꓀", num), new object[] { this.ᜟ });
			return false;
			IL_08D1:
			sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("펀\ue682\ue484\ue386춈\ue28aﾌ\uea8e\uf290\ue792杖\ue596\ue098", num), PdfNamedAction.b("婢뎂\uf884붆ꦈ\ue88a\uec8c\ue18eﾐﲒ\ue194랖\uf198漢\uf39cﮞ춠욢薤\udda6첨\ud9aa슬辮\udfb0욲\ud8b4햶\udcb8즺鶼킾Ꟁ\ue3c2뻄\uf6c6듈", num), new object[]
			{
				this.ᜟ,
				this.ᜧ() ? PdfNamedAction.b("\uf580\uea82\ue984\ue286愈", num) : PdfNamedAction.b("\uf280\uf782\uf784\uee86麗\uf88a", num)
			});
			return false;
			IL_0962:
			if (false)
			{
			}
			goto IL_0633;
			IL_0D44:
			this.ᜂ(this.ᜧ() ? PdfNamedAction.b("햀\uea82\ue984\ue286욈\ued8a\ueb8cﲎ\uf490\ue792\ue694", num) : PdfNamedAction.b("튀\uf782\uf784\uee86麗쒊\ueb8c\ue98e\ue290\uf692\ue194\ue496", num));
			return false;
			IL_10E0:
			return false;
			IL_12BC:
			return false;
			IL_1F8A:
			return false;
			IL_2043:
			this.ᜂ(PdfNamedAction.b("좀\uee82\ue484\ue086\uec88잊\ue88c\ue18e\uf690\ue792ﶔ", num));
			return false;
			IL_239F:
			this.ᜂ(PdfNamedAction.b("슀\uec82\ue984\ue886ﮈ\ue68a\uec8cﾎ", num));
			return false;
			IL_244A:
			sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("펀\ue682\ue484\ue386춈\ue28aﾌ\uea8e\uf290\ue792杖\ue596\ue098", num), PdfNamedAction.b("婢뎂\uf884붆ꦈ춊\uec8c\ue68e\ufd90\uf692\uf194랖\ued98\uf49a붜\ued9e쒠슢솤螦춨슪\udfac쪮튰잲\udab4얶삸鮺\udcbc쮾\ue1c0곂ꏄꇆ뫈껊만\uefce\uaad0\ue2d2꣔", num), new object[] { this.ᜟ, this.ᜱ });
			return false;
			IL_2644:
			sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("펀\ue682\ue484\ue386춈\ue28aﾌ\uea8e\uf290\ue792杖\ue596\ue098", num), PdfNamedAction.b("婢뎂\uf884붆ꦈ\ue88a\uec8c\ue18eﾐﲒ\ue194랖\uf198漢\uf39cﮞ춠욢薤\udda6첨\ud9aa슬辮슰잲잴\udeb6즸鮺캼횾므ꛂ", num), new object[] { this.ᜟ });
			return false;
			IL_280D:
			return false;
			IL_2908:
			return false;
			IL_2B59:
			sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("펀\ue682\ue484\ue386춈\ue28aﾌ\uea8e\uf290\ue792杖\ue596\ue098", num), PdfNamedAction.b("婢뎂\uf884붆ꦈ\ue88a\uec8c\ue18eﾐﲒ\ue194랖\uf198漢\uf39cﮞ춠욢薤\udda6첨\ud9aa슬辮슰킲풴\ud9b6햸튺펼\udabe\ue1c0냂계뷆곈", num), new object[] { this.ᜟ });
			return false;
		}
	}

	// Token: 0x060017D4 RID: 6100 RVA: 0x001274C8 File Offset: 0x001264C8
	public bool ᜀ(long A_0, sprᜃ[] A_1, int A_2)
	{
		int num = 17;
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜀ(A_1, A_2);
				spr\u242F[] array;
				uint num3;
				short num2 = this.ᜀ((uint)A_0, out array, out num3);
				int num4 = 54;
				for (;;)
				{
					short num5;
					int num7;
					TiffTag tiffTag;
					switch (num4)
					{
					case 0:
						this.ᜅ(array[(int)num5]);
						num4 = 37;
						continue;
					case 1:
					{
						sprᜃ sprᜃ;
						int num6 = (int)sprᜃ.ᜀ();
						num4 = 16;
						continue;
					}
					case 2:
					{
						int num6 = (int)this.ᜣ.ᜏ;
						num4 = 20;
						continue;
					}
					case 3:
						goto IL_01EF;
					case 4:
						goto IL_07B1;
					case 5:
						if (this.\u173F[num7].ᜇ() >= array[(int)num5].ᜁ)
						{
							num4 = 28;
							continue;
						}
						num7++;
						num4 = 57;
						continue;
					case 6:
						if (num7 < this.ᝀ)
						{
							num4 = 38;
							continue;
						}
						goto IL_05A1;
					case 7:
						goto IL_07B1;
					case 8:
					{
						sprᜃ sprᜃ;
						if (sprᜃ.ᜀ() != -3)
						{
							num4 = 1;
							continue;
						}
						goto IL_02AF;
					}
					case 9:
						num4 = 5;
						continue;
					case 10:
					{
						sprᜃ sprᜃ;
						if (sprᜃ.ᜆ() != TiffType.NOTYPE)
						{
							num4 = 51;
							continue;
						}
						goto IL_0143;
					}
					case 11:
						goto IL_0143;
					case 12:
						return true;
					case 13:
						if (num7 >= this.ᝀ)
						{
							num4 = 11;
							continue;
						}
						num4 = 10;
						continue;
					case 14:
					{
						sprᜃ sprᜃ;
						if (array[(int)num5].ᜂ != sprᜃ.ᜆ())
						{
							num4 = 45;
							continue;
						}
						goto IL_0143;
					}
					case 15:
						num4 = 18;
						continue;
					case 16:
					{
						sprᜃ sprᜃ;
						if (sprᜃ.ᜀ() == -2)
						{
							num4 = 2;
							continue;
						}
						goto IL_01C1;
					}
					case 17:
						num4 = 34;
						continue;
					case 18:
						if (array[(int)num5].ᜁ != TiffTag.IGNORE)
						{
							goto IL_0286;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0794;
						default:
							if (false)
							{
							}
							num4 = 17;
							continue;
						}
						break;
					case 19:
						if (num7 < this.ᝀ)
						{
							num4 = 15;
							continue;
						}
						goto IL_07B1;
					case 20:
						goto IL_01C1;
					case 21:
						if ((this.ᜡ & TiffFlags.SWAB) == TiffFlags.SWAB)
						{
							num4 = 30;
							continue;
						}
						goto IL_01EF;
					case 22:
						goto IL_07B1;
					case 23:
					{
						int num6;
						if (!this.ᜀ(array[(int)num5], num6))
						{
							num4 = 24;
							continue;
						}
						goto IL_02AF;
					}
					case 24:
						array[(int)num5].ᜁ = TiffTag.IGNORE;
						num4 = 22;
						continue;
					case 25:
						goto IL_02E3;
					case 26:
						goto IL_0730;
					case 27:
					{
						if (this.\u173F[num7].ᜄ() == 0)
						{
							num4 = 55;
							continue;
						}
						sprᜃ sprᜃ = this.\u173F[num7];
						num4 = 26;
						continue;
					}
					case 28:
						goto IL_06AB;
					case 29:
						num4 = 36;
						continue;
					case 30:
					{
						short num8 = (short)array[(int)num5].ᜁ;
						sprὋ.ᜀ(ref num8);
						array[(int)num5].ᜁ = (TiffTag)((ushort)num8);
						num8 = (short)array[(int)num5].ᜂ;
						sprὋ.ᜀ(ref num8);
						array[(int)num5].ᜂ = (TiffType)num8;
						sprὋ.ᜂ(ref array[(int)num5].ᜃ);
						sprὋ.ᜀ(ref array[(int)num5].ᜄ);
						num4 = 3;
						continue;
					}
					case 31:
						if (this.\u173F[num7].ᜇ() >= array[(int)num5].ᜁ)
						{
							num4 = 32;
							continue;
						}
						num7++;
						num4 = 44;
						continue;
					case 32:
						goto IL_03CE;
					case 33:
						goto IL_05A1;
					case 34:
						goto IL_07B1;
					case 35:
						goto IL_013E;
					case 36:
					{
						sprᜃ sprᜃ;
						if (sprᜃ.ᜇ() != array[(int)num5].ᜁ)
						{
							num4 = 46;
							continue;
						}
						goto IL_0730;
					}
					case 37:
						goto IL_0794;
					case 38:
						num4 = 47;
						continue;
					case 39:
						if (num7 < this.ᝀ)
						{
							num4 = 29;
							continue;
						}
						goto IL_0490;
					case 40:
						if (tiffTag == TiffTag.EXIF_SUBJECTDISTANCE)
						{
							num4 = 0;
							continue;
						}
						this.ᜁ(array[(int)num5]);
						num4 = 7;
						continue;
					case 41:
						num4 = 31;
						continue;
					case 42:
						goto IL_02E3;
					case 43:
						if (num7 < this.ᝀ)
						{
							num4 = 9;
							continue;
						}
						goto IL_06AB;
					case 44:
						goto IL_0286;
					case 45:
						num4 = 13;
						continue;
					case 46:
						goto IL_0490;
					case 47:
						if (this.\u173F[num7].ᜇ() != array[(int)num5].ᜁ)
						{
							num4 = 33;
							continue;
						}
						goto IL_06AB;
					case 48:
						if (num5 >= num2)
						{
							num4 = 12;
							continue;
						}
						num4 = 21;
						continue;
					case 49:
						goto IL_0730;
					case 50:
						num4 = 8;
						continue;
					case 51:
					{
						sprᜃ sprᜃ = this.\u173F[++num7];
						if (true)
						{
						}
						num4 = 39;
						continue;
					}
					case 52:
						if (num7 < this.ᝀ)
						{
							num4 = 41;
							continue;
						}
						goto IL_03CE;
					case 53:
						goto IL_0308;
					case 54:
						if (num2 == 0)
						{
							num4 = 35;
							continue;
						}
						this.ᜑ();
						this.ᜣ = new spr\u23C0();
						num7 = 0;
						num5 = 0;
						num4 = 25;
						continue;
					case 55:
						array[(int)num5].ᜁ = TiffTag.IGNORE;
						num4 = 4;
						continue;
					case 56:
					{
						sprᜃ sprᜃ;
						if (sprᜃ.ᜀ() != -1)
						{
							num4 = 50;
							continue;
						}
						goto IL_02AF;
					}
					case 57:
						goto IL_0308;
					}
					break;
					IL_0143:
					num4 = 56;
					continue;
					IL_01C1:
					num4 = 23;
					continue;
					IL_01EF:
					num4 = 19;
					continue;
					IL_0286:
					num4 = 52;
					continue;
					IL_02AF:
					tiffTag = array[(int)num5].ᜁ;
					num4 = 40;
					continue;
					IL_02E3:
					num4 = 48;
					continue;
					IL_0308:
					num4 = 43;
					continue;
					IL_03CE:
					num4 = 6;
					continue;
					IL_0490:
					sprὋ.ᜀ(this, this.ᜮ, PdfNamedAction.b("\udd8e\uf490\uf292\uf194풖\uec98\ue89a\ue99c\uf09e철\ue7a2첤햦첨좪\ud9ac삮쎰쪲", num), PdfNamedAction.b("\uf48eꆐ\uee92꾔랖\uee98\ue99a\uf29c\uf19e욠莢솤욦\udda8쪪趬\udbae좰쎲킴鞶슸誺삼龾Ꟁ곂럄\ue7c6\uebc8냊ￌ닎\uf3d0\ue8d2\uf5d4ꏖ룘볚\ufddc뛞蛠跢諤闦賨迪", num), new object[]
					{
						this.ᜟ,
						array[(int)num5].ᜂ,
						this.\u173F[num7 - 1].ᜅ()
					});
					array[(int)num5].ᜁ = TiffTag.IGNORE;
					num4 = 49;
					continue;
					IL_05A1:
					sprὋ.ᜀ(this, this.ᜮ, PdfNamedAction.b("\udd8e\uf490\uf292\uf194풖\uec98\ue89a\ue99c\uf09e철\ue7a2첤햦첨좪\ud9ac삮쎰쪲", num), PdfNamedAction.b("\uf48eꆐ\uee92꾔랖\uec98\uf59a\uf69c\uf19e캠풢쮤螦쾨슪좬쎮햰鎲슴\udeb6춸펺鶼쮾ꃀ꓂\ue5c4볆\uf8c8뛊\uedcc\ue7ce\ue1d0ꯒ껔\ue5d6\ue3d8ꏚꃜ\uf6de쇠蛢诤蓦蛨黪菬鯮铰臲郴鏶", num), new object[]
					{
						this.ᜟ,
						(ushort)array[(int)num5].ᜁ,
						(ushort)array[(int)num5].ᜁ
					});
					this.ᜁ(new sprᜃ[] { sprὋ.ᜀ(array[(int)num5].ᜁ, array[(int)num5].ᜂ) }, 1);
					num7 = 0;
					num4 = 53;
					continue;
					IL_06AB:
					num4 = 27;
					continue;
					IL_0730:
					num4 = 14;
					continue;
					IL_07B1:
					num5 += 1;
					num4 = 42;
					continue;
					IL_0794:
					goto IL_07B1;
				}
			}
			IL_013E:
			sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("\udd8e\uf490\uf292\uf194풖\uec98\ue89a\ue99c\uf09e철\ue7a2첤햦첨좪\ud9ac삮쎰쪲", num), PdfNamedAction.b("\uf48eꆐ\uee92꾔랖\udf98漢\uf49c\uf39e쒠잢薤펦욨讪\udfac쪮킰ힲ閴풶첸좺즼킾곀\ue3c2ꇄ껆믈껊껌믎뻐ꇒ곔\uf7d6룘꿚\ufddc냞蟠藢雤苦鷨쯪雬\udeee賰", num), new object[] { this.ᜟ, A_0 });
			return false;
		}
	}

	// Token: 0x060017D5 RID: 6101 RVA: 0x00127D00 File Offset: 0x00126D00
	public bool ᜁ(long A_0)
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
		int num;
		sprᜃ[] array = sprὋ.ᜀ(out num);
		return this.ᜀ(A_0, array, num);
	}

	// Token: 0x060017D6 RID: 6102 RVA: 0x00127D4C File Offset: 0x00126D4C
	public int ᜮ()
	{
		int num = 2;
		int num2 = 4;
		short num3;
		int num4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (num3 == 0)
				{
					goto IL_01EB;
				}
				goto IL_005F;
			case 1:
				goto IL_01BF;
			case 2:
			{
				sprᨌ[] array = this.ᜄ(TiffTag.YCBCRSUBSAMPLING);
				num3 = array[0].ᜄ();
				num2 = 0;
				continue;
			}
			case 3:
				goto IL_012A;
			case 5:
				if (!this.\u1717())
				{
					num2 = 2;
					continue;
				}
				goto IL_0189;
			case 6:
				if (this.ᜣ.ᜋ == Photometric.YCBCR)
				{
					num2 = 7;
					continue;
				}
				goto IL_0189;
			case 7:
				num2 = 5;
				continue;
			case 8:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01EB;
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
				break;
			case 9:
				goto IL_01F6;
			}
			if (this.ᜣ.\u1718 == PlanarConfig.CONTIG)
			{
				num2 = 8;
				continue;
			}
			num4 = this.ᜣ.ᜁ;
			num2 = 3;
			continue;
			IL_0189:
			num4 = this.ᜀ(this.ᜣ.ᜁ, (int)this.ᜣ.ᜏ, PdfNamedAction.b("퍿\ue181\ue583\ue885\ue487\ue389\ue28b\ueb8d쎏ﮑ\uee93\uf395", num));
			num2 = 1;
			continue;
			IL_01EB:
			num2 = 9;
		}
		IL_005F:
		num4 = sprὋ.ᜁ(this.ᜣ.ᜁ, (int)num3);
		num4 = sprὋ.ᜊ(this.ᜀ(num4, (int)this.ᜣ.ᜈ, PdfNamedAction.b("퍿\ue181\ue583\ue885\ue487\ue389\ue28b\ueb8d쎏ﮑ\uee93\uf395", num)));
		return this.ᜁ(num4, this.ᜀ(2, num4 / (int)num3, PdfNamedAction.b("홿톁\uf083\uf485\ue187憎\udf8b\ue78d\uea8f\uf791", num)), PdfNamedAction.b("홿톁\uf083\uf485\ue187憎\udf8b\ue78d\uea8f\uf791", num));
		IL_012A:
		IL_01BF:
		goto IL_01FB;
		IL_01F6:
		sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("쥿\uec81\uf283\ue785\ue487\ue389\ue88b꺍즏톑\uf693햕\uea97몙\uef9b\ueb9d슟톡얣쮥\ud8a7용얫삭\ud7af", num), new object[0]);
		return 0;
		IL_01FB:
		return sprὋ.ᜊ(this.ᜀ(num4, (int)this.ᜣ.ᜈ, PdfNamedAction.b("퍿\ue181\ue583\ue885\ue487\ue389\ue28b\ueb8d쎏ﮑ\uee93\uf395", num)));
	}

	// Token: 0x060017D7 RID: 6103 RVA: 0x00127F7C File Offset: 0x00126F7C
	public int ᜡ()
	{
		int num = 14;
		int num2 = this.ᜀ((int)this.ᜣ.ᜈ, this.ᜣ.ᜁ, PdfNamedAction.b("\ude8b\uef8d\ue38f\ue691\uf193\ue495쮗蓮ﶛ\uf09d첟쮡쪣쎥ﮧ쎩횫쮭", num));
		if (this.ᜣ.\u1718 == PlanarConfig.CONTIG)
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
				num2 = this.ᜀ(num2, (int)this.ᜣ.ᜏ, PdfNamedAction.b("\ude8b\uef8d\ue38f\ue691\uf193\ue495쮗蓮ﶛ\uf09d첟쮡쪣쎥ﮧ쎩횫쮭", num));
				return sprὋ.ᜊ(num2);
			}
		}
		return this.ᜀ(sprὋ.ᜊ(num2), (int)this.ᜣ.ᜏ, PdfNamedAction.b("\ude8b\uef8d\ue38f\ue691\uf193\ue495쮗蓮ﶛ\uf09d첟쮡쪣쎥ﮧ쎩횫쮭", num));
	}

	// Token: 0x060017D8 RID: 6104 RVA: 0x00128048 File Offset: 0x00127048
	public int ᜌ(int A_0)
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
		return this.ᜨ.ᜃ(A_0);
	}

	// Token: 0x060017D9 RID: 6105 RVA: 0x00128090 File Offset: 0x00127090
	public int \u171B()
	{
		int num;
		for (;;)
		{
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				num = this.ᜣ.ᜐ;
				num2 = 0;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num > this.ᜣ.ᜂ)
					{
						num2 = 2;
						continue;
					}
					goto IL_0084;
				case 1:
					goto IL_0082;
				case 2:
					if (true)
					{
					}
					num = this.ᜣ.ᜂ;
					num2 = 1;
					continue;
				}
				break;
			}
		}
		IL_0082:
		IL_0084:
		return this.\u1716(num);
	}

	// Token: 0x060017DA RID: 6106 RVA: 0x00128128 File Offset: 0x00127128
	public int \u1716(int A_0)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			short num3;
			short num4;
			int num5;
			for (;;)
			{
				IL_0017:
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 9;
						continue;
					case 1:
						if (this.ᜣ.\u1718 == PlanarConfig.CONTIG)
						{
							num2 = 0;
							continue;
						}
						goto IL_0239;
					case 3:
						if (!this.\u1717())
						{
							num2 = 4;
							continue;
						}
						goto IL_0239;
					case 4:
					{
						sprᨌ[] array = this.ᜄ(TiffTag.YCBCRSUBSAMPLING);
						num3 = array[0].ᜄ();
						num4 = array[1].ᜄ();
						num5 = (int)(num3 * num4);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0017;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num2 = 7;
							continue;
						}
						break;
					}
					case 5:
						num2 = 3;
						continue;
					case 6:
						goto IL_00D3;
					case 7:
						if (num5 == 0)
						{
							num2 = 6;
							continue;
						}
						goto IL_0138;
					case 8:
						goto IL_010A;
					case 9:
						if (this.ᜣ.ᜋ == Photometric.YCBCR)
						{
							num2 = 5;
							continue;
						}
						goto IL_0239;
					case 10:
						A_0 = this.ᜣ.ᜂ;
						num2 = 8;
						continue;
					}
					if (A_0 == -1)
					{
						num2 = 10;
						continue;
					}
					IL_010A:
					num2 = 1;
				}
			}
			IL_00D3:
			sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("솇\ue489懲\uef8dﲏﮑ\uf093뚕솗\ud999ﺛ\udd9d튟芡힣펥쪧\ud9a9춫쎭삯\udeb1\uddb3\ud8b5\udfb7", num), new object[0]);
			return 0;
			IL_0138:
			int num6 = sprὋ.ᜁ(this.ᜣ.ᜁ, (int)num3);
			int num7 = sprὋ.ᜊ(this.ᜀ(num6, (int)this.ᜣ.ᜈ, PdfNamedAction.b("\ude87\ud989\uf88bﲍ憐\ue291잓ﾕ\ue297ﾙ", num)));
			A_0 = sprὋ.ᜁ(A_0, (int)num4);
			num7 = this.ᜀ(A_0, num7, PdfNamedAction.b("\ude87\ud989\uf88bﲍ憐\ue291잓ﾕ\ue297ﾙ", num));
			return this.ᜁ(num7, this.ᜀ(2, num7 / num5, PdfNamedAction.b("\ude87\ud989\uf88bﲍ憐\ue291잓ﾕ\ue297ﾙ", num)), PdfNamedAction.b("\ude87\ud989\uf88bﲍ憐\ue291잓ﾕ\ue297ﾙ", num));
			IL_0239:
			return this.ᜀ(A_0, this.ᜮ(), PdfNamedAction.b("\ude87\ud989\uf88bﲍ憐\ue291잓ﾕ\ue297ﾙ", num));
		}
		}
	}

	// Token: 0x060017DB RID: 6107 RVA: 0x0012838C File Offset: 0x0012738C
	public long ᜍ(int A_0)
	{
		int num = 4;
		long num2;
		for (;;)
		{
			int num3;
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
				num2 = (long)((ulong)this.ᜣ.ᜣ[A_0]);
				num3 = 2;
				break;
			}
			for (;;)
			{
				switch (num3)
				{
				case 0:
					return num2;
				case 1:
					sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("女뒃ﮅ늇ꪉ얋\ue08d\ue68f\uf391\uf893ﾕﲗ몙\uef9b\uea9d튟쮡풣蚥쪧펩\ud8ab쮭邯톱\udbb3쎵횷캹邻麽뎿뛁뛃꿅룇\ueac9럋ￍ귏", num), new object[] { num2, A_0 });
					num2 = -1L;
					num3 = 0;
					continue;
				case 2:
					if (num2 <= 0L)
					{
						num3 = 1;
						continue;
					}
					return num2;
				}
				break;
			}
		}
		return num2;
	}

	// Token: 0x060017DC RID: 6108 RVA: 0x00128458 File Offset: 0x00127458
	public int ᜁ(int A_0, short A_1)
	{
		int num = 18;
		for (;;)
		{
			int num2 = 0;
			int num3 = 0;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					if (this.ᜣ.ᜐ == -1)
					{
						goto IL_0120;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DC;
					default:
						if (false)
						{
						}
						num3 = 5;
						continue;
					}
					break;
				case 1:
					if (A_1 >= this.ᜣ.ᜏ)
					{
						num3 = 2;
						continue;
					}
					num2 += (int)A_1 * this.ᜣ.ᜠ;
					num3 = 6;
					continue;
				case 2:
					goto IL_00DC;
				case 3:
					if (true)
					{
					}
					num3 = 1;
					continue;
				case 4:
					goto IL_0120;
				case 5:
					num2 = A_0 / this.ᜣ.ᜐ;
					num3 = 4;
					continue;
				case 6:
					return num2;
				case 7:
					if (this.ᜣ.\u1718 == PlanarConfig.SEPARATE)
					{
						num3 = 3;
						continue;
					}
					return num2;
				}
				break;
				IL_0120:
				num3 = 7;
			}
		}
		IL_00DC:
		sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("\ueb8fꊑ\ue993겕뢗즙ﶛ\uf39d킟캡솣蚥잧\udfa9\ud8ab躭\udfaf풱钳쒵\ud9b7풹\udbbb\udbbd\uecbf\ue2c1꧃Ʂ냇\ueac9럋ￍ귏", num), new object[]
		{
			A_1,
			this.ᜣ.ᜏ
		});
		return 0;
	}

	// Token: 0x060017DD RID: 6109 RVA: 0x001285B8 File Offset: 0x001275B8
	public int ᜎ()
	{
		int num = 19;
		int num2 = 3;
		int num4;
		for (;;)
		{
			if (true)
			{
			}
			int num3;
			switch (num2)
			{
			case 0:
				num3 = sprὋ.ᜀ(this.ᜣ.ᜂ, this.ᜣ.ᜐ);
				goto IL_00D1;
			case 1:
				num2 = 0;
				continue;
			case 2:
				if (this.ᜣ.\u1718 == PlanarConfig.SEPARATE)
				{
					num2 = 4;
					continue;
				}
				return num4;
			case 3:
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
				break;
			case 4:
				num4 = this.ᜀ(num4, (int)this.ᜣ.ᜏ, PdfNamedAction.b("\udf90\ue692\uf894\uf596ﲘ\ue99a튜咽\uf2a0힢\ud7a4캦\ud9a8\ud8aa", num));
				num2 = 6;
				continue;
			case 5:
				num3 = 1;
				goto IL_00D1;
			case 6:
				return num4;
			}
			if (this.ᜣ.ᜐ != -1)
			{
				num2 = 1;
				continue;
			}
			num2 = 5;
			continue;
			IL_00D1:
			num4 = num3;
			num2 = 2;
		}
		return num4;
	}

	// Token: 0x060017DE RID: 6110 RVA: 0x001286CC File Offset: 0x001276CC
	public void ᜀ(ref int A_0, ref int A_1)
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
		this.ᜨ.ᜁ(ref A_0, ref A_1);
	}

	// Token: 0x060017DF RID: 6111 RVA: 0x00128714 File Offset: 0x00127714
	public int ᜋ()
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
		return this.ᜑ(this.ᜣ.ᜅ);
	}

	// Token: 0x060017E0 RID: 6112 RVA: 0x00128760 File Offset: 0x00127760
	public int ᜑ(int A_0)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num2 = 15;
			int num4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					int num3;
					if (num3 == 0)
					{
						num2 = 7;
						continue;
					}
					A_0 = sprὋ.ᜁ(A_0, (int)this.ᜣ.ᜧ[1]);
					int num5;
					num4 = this.ᜀ(A_0, num5, PdfNamedAction.b("톆\udd88\ue28a\ue18c\uea8e슐朗\uef94\uf296", num));
					num4 = this.ᜁ(num4, this.ᜀ(2, num4 / num3, PdfNamedAction.b("톆\udd88\ue28a\ue18c\uea8e슐朗\uef94\uf296", num)), PdfNamedAction.b("톆\udd88\ue28a\ue18c\uea8e슐朗\uef94\uf296", num));
					num2 = 8;
					continue;
				}
				case 1:
					goto IL_0275;
				case 2:
					num2 = 10;
					continue;
				case 3:
					if (true)
					{
					}
					num2 = 11;
					continue;
				case 4:
					if (this.ᜣ.ᜆ == 0)
					{
						num2 = 12;
						continue;
					}
					num2 = 5;
					continue;
				case 5:
					if (this.ᜣ.\u1718 == PlanarConfig.CONTIG)
					{
						goto IL_0294;
					}
					goto IL_024D;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0294;
					default:
						if (false)
						{
						}
						num2 = 13;
						continue;
					}
					break;
				case 7:
					goto IL_0248;
				case 8:
					goto IL_017C;
				case 9:
				{
					int num6 = sprὋ.ᜁ(this.ᜣ.ᜄ, (int)this.ᜣ.ᜧ[0]);
					int num5 = sprὋ.ᜊ(this.ᜀ(num6, (int)this.ᜣ.ᜈ, PdfNamedAction.b("톆\udd88\ue28a\ue18c\uea8e슐朗\uef94\uf296", num)));
					int num3 = (int)(this.ᜣ.ᜧ[0] * this.ᜣ.ᜧ[1]);
					num2 = 0;
					continue;
				}
				case 10:
					if (this.ᜣ.ᜋ == Photometric.YCBCR)
					{
						num2 = 3;
						continue;
					}
					goto IL_024D;
				case 11:
					if (!this.\u1717())
					{
						num2 = 9;
						continue;
					}
					goto IL_024D;
				case 12:
					goto IL_0111;
				case 13:
					if (this.ᜣ.ᜄ != 0)
					{
						num2 = 14;
						continue;
					}
					return 0;
				case 14:
					num2 = 4;
					continue;
				}
				if (this.ᜣ.ᜅ != 0)
				{
					num2 = 6;
					continue;
				}
				break;
				IL_024D:
				num4 = this.ᜀ(A_0, this.\u171D(), PdfNamedAction.b("톆\udd88\ue28a\ue18c\uea8e슐朗\uef94\uf296", num));
				num2 = 1;
				continue;
				IL_0294:
				num2 = 2;
			}
			IL_0111:
			return 0;
			IL_017C:
			goto IL_02D2;
			IL_0248:
			sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("캆\ue788ﶊ\uec8c\ue38e\uf890\uf792떔캖\uda98連\ude9c\ued9e膠킢키얦\udaa8쪪사\udfae\uddb0\udab2\udbb4킶", num), new object[0]);
			return 0;
			IL_0275:
			IL_02D2:
			return this.ᜀ(num4, this.ᜣ.ᜆ, PdfNamedAction.b("톆\udd88\ue28a\ue18c\uea8e슐朗\uef94\uf296", num));
		}
		}
	}

	// Token: 0x060017E1 RID: 6113 RVA: 0x00128A60 File Offset: 0x00127A60
	public long \u1714(int A_0)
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
		return this.ᜍ(A_0);
	}

	// Token: 0x060017E2 RID: 6114 RVA: 0x00128AA4 File Offset: 0x00127AA4
	public int \u171D()
	{
		int num = 11;
		int num2 = 4;
		int num3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_011E;
			case 1:
				goto IL_00F0;
			case 2:
				num3 = this.ᜀ(num3, (int)this.ᜣ.ᜏ, PdfNamedAction.b("\udd88\ue28a\ue18c\uea8e쎐ﲒ\ue294쒖\uf098\ue19a\uf89c", num));
				num2 = 0;
				continue;
			case 3:
				if (this.ᜣ.ᜄ != 0)
				{
					num3 = this.ᜀ((int)this.ᜣ.ᜈ, this.ᜣ.ᜄ, PdfNamedAction.b("\udd88\ue28a\ue18c\uea8e쎐ﲒ\ue294쒖\uf098\ue19a\uf89c", num));
					num2 = 6;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007F;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					num2 = 1;
					continue;
				}
				break;
			case 5:
				num2 = 3;
				continue;
			case 6:
				goto IL_007F;
			}
			if (this.ᜣ.ᜅ != 0)
			{
				num2 = 5;
				continue;
			}
			break;
			IL_007F:
			if (this.ᜣ.\u1718 != PlanarConfig.CONTIG)
			{
				goto IL_0120;
			}
			num2 = 2;
		}
		return 0;
		IL_00F0:
		return 0;
		IL_011E:
		IL_0120:
		return sprὋ.ᜊ(num3);
	}

	// Token: 0x060017E3 RID: 6115 RVA: 0x00128BD8 File Offset: 0x00127BD8
	public int ᜁ(int A_0, int A_1, int A_2, short A_3)
	{
		switch (0)
		{
		default:
		{
			int num = 12;
			int num2;
			for (;;)
			{
				int num3;
				int num5;
				int num7;
				switch (num)
				{
				case 0:
					return num2;
				case 1:
					num3 = this.ᜣ.ᜃ;
					num = 17;
					continue;
				case 2:
				{
					int num4 = sprὋ.ᜀ(this.ᜣ.ᜁ, num5);
					int num6 = sprὋ.ᜀ(this.ᜣ.ᜂ, num7);
					int num8 = sprὋ.ᜀ(this.ᜣ.ᜃ, num3);
					num = 19;
					continue;
				}
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0092;
					default:
					{
						if (false)
						{
						}
						int num4;
						int num6;
						int num8;
						num2 = num4 * num6 * num8 * (int)A_3 + num4 * num6 * (A_2 / num3) + num4 * (A_1 / num7) + A_0 / num5;
						num = 4;
						continue;
					}
					}
					break;
				case 4:
					return num2;
				case 5:
					num7 = this.ᜣ.ᜂ;
					num = 21;
					continue;
				case 6:
					num = 14;
					continue;
				case 7:
					goto IL_0126;
				case 8:
					if (num5 != 0)
					{
						num = 16;
						continue;
					}
					return num2;
				case 9:
					goto IL_0092;
				case 10:
					if (num7 != 0)
					{
						num = 6;
						continue;
					}
					return num2;
				case 11:
					num5 = this.ᜣ.ᜁ;
					num = 18;
					continue;
				case 13:
					if (num7 == -1)
					{
						num = 5;
						continue;
					}
					goto IL_019C;
				case 14:
					if (num3 != 0)
					{
						num = 2;
						continue;
					}
					return num2;
				case 15:
					if (num5 == -1)
					{
						num = 11;
						continue;
					}
					goto IL_01CC;
				case 16:
					num = 10;
					continue;
				case 17:
					goto IL_027C;
				case 18:
					goto IL_01CC;
				case 19:
				{
					if (this.ᜣ.\u1718 == PlanarConfig.SEPARATE)
					{
						num = 3;
						continue;
					}
					int num4;
					int num6;
					num2 = num4 * num6 * (A_2 / num3) + num4 * (A_1 / num7) + A_0 / num5;
					num = 0;
					continue;
				}
				case 20:
					if (num3 == -1)
					{
						num = 1;
						continue;
					}
					goto IL_027C;
				case 21:
					goto IL_019C;
				}
				if (this.ᜣ.ᜃ == 1)
				{
					num = 9;
					continue;
				}
				IL_0126:
				num5 = this.ᜣ.ᜄ;
				num = 15;
				continue;
				IL_019C:
				num3 = this.ᜣ.ᜆ;
				num = 20;
				continue;
				IL_01CC:
				num7 = this.ᜣ.ᜅ;
				num = 13;
				continue;
				IL_027C:
				num2 = 1;
				num = 8;
				continue;
				IL_0092:
				if (true)
				{
				}
				A_2 = 0;
				num = 7;
			}
			return num2;
		}
		}
	}

	// Token: 0x060017E4 RID: 6116 RVA: 0x00128ECC File Offset: 0x00127ECC
	public bool ᜀ(int A_0, int A_1, int A_2, short A_3)
	{
		int num = 14;
		int num2 = 0;
		switch (num2)
		{
		default:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				num2 = 5;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_3 >= this.ᜣ.ᜏ)
					{
						num2 = 9;
						continue;
					}
					return true;
				case 1:
					num2 = 0;
					continue;
				case 2:
					goto IL_0225;
				case 3:
					if (A_1 >= this.ᜣ.ᜂ)
					{
						num2 = 6;
						continue;
					}
					num2 = 7;
					continue;
				case 4:
					goto IL_0087;
				case 6:
					goto IL_012F;
				case 7:
					if (A_2 >= this.ᜣ.ᜃ)
					{
						num2 = 2;
						continue;
					}
					num2 = 8;
					continue;
				case 8:
					if (this.ᜣ.\u1718 == PlanarConfig.SEPARATE)
					{
						num2 = 1;
						continue;
					}
					return true;
				case 9:
					goto IL_01F7;
				}
				if (A_0 >= this.ᜣ.ᜁ)
				{
					num2 = 4;
				}
				else
				{
					num2 = 3;
				}
			}
			IL_0087:
			if (true)
			{
			}
			sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("\uf78b뺍\ued8fꢑ뒓햕\uf797\uf699벛\uf19d햟횡蒣즥캧誩\udeab쾭\udeaf햱톳骵颷ힹ\uddbb욽\ue0bf링\uf5c3믅", num), new object[]
			{
				A_0,
				this.ᜣ.ᜁ - 1
			});
			return false;
			IL_012F:
			sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("\uf78b뺍\ued8fꢑ뒓쒕\uf797\ued99벛\uf19d햟횡蒣즥캧誩\udeab쾭\udeaf햱톳骵颷ힹ\uddbb욽\ue0bf링\uf5c3믅", num), new object[]
			{
				A_1,
				this.ᜣ.ᜂ - 1
			});
			return false;
			IL_01F7:
			sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("\uf78b뺍\ued8fꢑ뒓얕聯\uf799\uec9b\uf29d얟芡쮣펥\udca7誩쎫좭邯삱햳\ud8b5\udfb7\udfb9邻麽궿ꏁ볃\ue6c5돇\ufbc9뇋", num), new object[]
			{
				A_3,
				(int)(this.ᜣ.ᜏ - 1)
			});
			return false;
			IL_0225:
			sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("\uf78b뺍\ued8fꢑ뒓튕ﶗ\uea99\ue89b\uf69d肟춡톣튥袧얩쪫躭슯펱\udab3통\uddb7隹鲻펽ꆿ뫁\ue4c3뷅劉량", num), new object[]
			{
				A_2,
				this.ᜣ.ᜃ - 1
			});
			return false;
		}
	}

	// Token: 0x060017E5 RID: 6117 RVA: 0x0012914C File Offset: 0x0012814C
	public int ᜍ()
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			int num5;
			for (;;)
			{
				int num2 = this.ᜣ.ᜄ;
				int num3 = 3;
				for (;;)
				{
					int num4;
					int num6;
					switch (num3)
					{
					case 0:
						if (num4 != 0)
						{
							num3 = 17;
							continue;
						}
						goto IL_009A;
					case 1:
						num2 = this.ᜣ.ᜁ;
						num3 = 4;
						continue;
					case 2:
						goto IL_0263;
					case 3:
						if (num2 == -1)
						{
							num3 = 1;
							continue;
						}
						goto IL_0121;
					case 4:
						goto IL_0121;
					case 5:
						goto IL_00AA;
					case 6:
						goto IL_0286;
					case 7:
						goto IL_00EE;
					case 8:
						if (num2 != 0)
						{
							num3 = 5;
							continue;
						}
						goto IL_009A;
					case 9:
						return num5;
					case 10:
						if (num6 == 0)
						{
							num3 = 15;
							continue;
						}
						num5 = this.ᜀ(this.ᜀ(sprὋ.ᜀ(this.ᜣ.ᜁ, num2), sprὋ.ᜀ(this.ᜣ.ᜂ, num4), PdfNamedAction.b("\ude8f\ue791煉\uf495ﶗ\ue899펛\uf89d\uf49f쮡좣쎥\udba7", num)), sprὋ.ᜀ(this.ᜣ.ᜃ, num6), PdfNamedAction.b("\ude8f\ue791煉\uf495ﶗ\ue899펛\uf89d\uf49f쮡좣쎥\udba7", num));
						num3 = 7;
						continue;
					case 11:
						if (num6 == -1)
						{
							num3 = 19;
							continue;
						}
						goto IL_0263;
					case 12:
						if (this.ᜣ.\u1718 == PlanarConfig.SEPARATE)
						{
							num3 = 16;
							continue;
						}
						return num5;
					case 13:
						num4 = this.ᜣ.ᜂ;
						num3 = 6;
						continue;
					case 14:
						goto IL_00EE;
					case 15:
						goto IL_009A;
					case 16:
						num5 = this.ᜀ(num5, (int)this.ᜣ.ᜏ, PdfNamedAction.b("\ude8f\ue791煉\uf495ﶗ\ue899펛\uf89d\uf49f쮡좣쎥\udba7", num));
						num3 = 9;
						continue;
					case 17:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AA;
						default:
							if (false)
							{
							}
							num3 = 10;
							continue;
						}
						break;
					case 18:
						if (num4 == -1)
						{
							num3 = 13;
							continue;
						}
						goto IL_0286;
					case 19:
						num6 = this.ᜣ.ᜃ;
						num3 = 2;
						continue;
					}
					break;
					IL_009A:
					num5 = 0;
					num3 = 14;
					continue;
					IL_00AA:
					num3 = 0;
					continue;
					IL_00EE:
					if (true)
					{
					}
					num3 = 12;
					continue;
					IL_0121:
					num4 = this.ᜣ.ᜅ;
					num3 = 18;
					continue;
					IL_0263:
					num3 = 8;
					continue;
					IL_0286:
					num6 = this.ᜣ.ᜆ;
					num3 = 11;
				}
			}
			return num5;
		}
		}
	}

	// Token: 0x060017E6 RID: 6118 RVA: 0x00129410 File Offset: 0x00128410
	public object ᜉ()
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
		return this.ᜮ;
	}

	// Token: 0x060017E7 RID: 6119 RVA: 0x00129454 File Offset: 0x00128454
	public object ᜀ(object A_0)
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
		object obj = this.ᜮ;
		this.ᜮ = A_0;
		return obj;
	}

	// Token: 0x060017E8 RID: 6120 RVA: 0x001294A0 File Offset: 0x001284A0
	public int \u1715()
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
		return this.ᜠ;
	}

	// Token: 0x060017E9 RID: 6121 RVA: 0x001294E4 File Offset: 0x001284E4
	public int ᜏ(int A_0)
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
		int num = this.ᜠ;
		this.ᜠ = A_0;
		return num;
	}

	// Token: 0x060017EA RID: 6122 RVA: 0x00129530 File Offset: 0x00128530
	public bool ᜧ()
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
		return (this.ᜡ & TiffFlags.ISTILED) == TiffFlags.ISTILED;
	}

	// Token: 0x060017EB RID: 6123 RVA: 0x00129580 File Offset: 0x00128580
	public bool \u1718()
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
		return (this.ᜡ & TiffFlags.SWAB) == TiffFlags.SWAB;
	}

	// Token: 0x060017EC RID: 6124 RVA: 0x001295D0 File Offset: 0x001285D0
	public bool \u1717()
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
		return (this.ᜡ & TiffFlags.UPSAMPLED) == TiffFlags.UPSAMPLED;
	}

	// Token: 0x060017ED RID: 6125 RVA: 0x00129620 File Offset: 0x00128620
	public bool \u171A()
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
		return this.ᜀ(FillOrder.MSB2LSB);
	}

	// Token: 0x060017EE RID: 6126 RVA: 0x00129664 File Offset: 0x00128664
	public bool ᜌ()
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
		return this.\u1735.ᜄ == 19789;
	}

	// Token: 0x060017EF RID: 6127 RVA: 0x001296B4 File Offset: 0x001286B4
	public sprᯍ ᜣ()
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
		return this.ᝈ;
	}

	// Token: 0x060017F0 RID: 6128 RVA: 0x001296F8 File Offset: 0x001286F8
	public int ᜊ()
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
		return this.ᜤ;
	}

	// Token: 0x060017F1 RID: 6129 RVA: 0x0012973C File Offset: 0x0012873C
	public short \u1716()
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
		return this.\u1738;
	}

	// Token: 0x060017F2 RID: 6130 RVA: 0x00129780 File Offset: 0x00128780
	public short ᜦ()
	{
		short num2;
		for (;;)
		{
			uint num = this.\u1735.ᜆ;
			num2 = 0;
			if (true)
			{
			}
			int num3 = 4;
			for (;;)
			{
				switch (num3)
				{
				case 0:
				{
					long num4;
					if (!this.ᜀ(ref num, out num4))
					{
						num3 = 2;
						continue;
					}
					num2 += 1;
					num3 = 5;
					continue;
				}
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_003E;
					default:
						if (false)
						{
						}
						num3 = 0;
						continue;
					}
					break;
				case 2:
					return num2;
				case 3:
					if (num != 0U)
					{
						num3 = 1;
						continue;
					}
					return num2;
				case 4:
					goto IL_003E;
				case 5:
					goto IL_005E;
				}
				break;
				IL_005E:
				num3 = 3;
				continue;
				IL_003E:
				goto IL_005E;
			}
		}
		return num2;
	}

	// Token: 0x060017F3 RID: 6131 RVA: 0x0012983C File Offset: 0x0012883C
	public long ᜬ()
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
		return (long)((ulong)this.ᜢ);
	}

	// Token: 0x060017F4 RID: 6132 RVA: 0x00129880 File Offset: 0x00128880
	public int ᜟ()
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
		return this.ᜥ;
	}

	// Token: 0x060017F5 RID: 6133 RVA: 0x001298C4 File Offset: 0x001288C4
	public int ᜨ()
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
		return this.ᜦ;
	}

	// Token: 0x060017F6 RID: 6134 RVA: 0x00129908 File Offset: 0x00128908
	public void ᜆ(byte[] A_0, int A_1)
	{
		int num = 1;
		for (;;)
		{
			this.ᜪ = null;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0140;
				case 1:
					if (A_0 != null)
					{
						num2 = 3;
						continue;
					}
					this.ᜫ = sprὋ.ᜁ(A_1, 1024);
					num2 = 5;
					continue;
				case 2:
					goto IL_0069;
				case 3:
					goto IL_0043;
				case 4:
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
						this.ᜪ = new byte[this.ᜫ];
						break;
					}
					num2 = 2;
					continue;
				case 5:
					if (this.ᜫ > 0)
					{
						num2 = 4;
						continue;
					}
					sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("\u2d7e\ue480\ue282\ue184얆ﲈ\ued8a\ueb8c\uea8e\ue390삒\uf094\ue396\uec98\ueb9a", num), PdfNamedAction.b("Ѿ놀ﺂ뾄Ꞇ있\ue48a권ﲎ\ue190\uf292\uf694\uf296릘ﶚ\uf29c\ued9e膠잢쒤펦좨讪쾬\udaaeힰ햲킴얶馸\udaba즼龾닀ꃂ꓄꧆ꗈꋊꏌ\uaace\uf1d0꣒\ue4d4\uaad6", num), new object[] { this.ᜟ, this.ᜤ });
					this.ᜫ = 0;
					num2 = 0;
					continue;
				}
				break;
			}
		}
		IL_0043:
		this.ᜫ = A_1;
		this.ᜪ = A_0;
		this.ᜡ &= ~TiffFlags.MYBUFFER;
		return;
		IL_0069:
		IL_0140:
		this.ᜡ |= TiffFlags.MYBUFFER;
	}

	// Token: 0x060017F7 RID: 6135 RVA: 0x00129A6C File Offset: 0x00128A6C
	public void ᜇ(byte[] A_0, int A_1)
	{
		int num = 12;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				goto IL_00E2;
			case 1:
				goto IL_0078;
			case 2:
				num = 18;
				continue;
			case 3:
				if (true)
				{
				}
				A_0 = new byte[A_1];
				this.ᜡ |= TiffFlags.MYBUFFER;
				num = 0;
				continue;
			case 4:
				if (A_1 < 8192)
				{
					num = 19;
					continue;
				}
				goto IL_0078;
			case 5:
				goto IL_009E;
			case 6:
				goto IL_018D;
			case 7:
				num2 = this.ᜧ;
				goto IL_01AB;
			case 8:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0088;
				default:
					if (false)
					{
					}
					num2 = this.\u171B();
					goto IL_01AB;
				}
				break;
			case 9:
				this.ᜡ &= ~TiffFlags.MYBUFFER;
				num = 5;
				continue;
			case 10:
				if (A_0 == null)
				{
					num = 3;
					continue;
				}
				this.ᜡ &= ~TiffFlags.MYBUFFER;
				num = 15;
				continue;
			case 11:
				if (A_1 == -1)
				{
					num = 13;
					continue;
				}
				goto IL_018D;
			case 13:
				num = 16;
				continue;
			case 14:
				goto IL_016E;
			case 15:
				goto IL_013A;
			case 16:
				if (!this.ᜧ())
				{
					num = 17;
					continue;
				}
				goto IL_0088;
			case 17:
				num = 8;
				continue;
			case 18:
				if ((this.ᜡ & TiffFlags.MYBUFFER) == TiffFlags.MYBUFFER)
				{
					num = 9;
					continue;
				}
				goto IL_009E;
			case 19:
				A_1 = 8192;
				num = 1;
				continue;
			}
			if (this.ᜪ != null)
			{
				num = 2;
				continue;
			}
			goto IL_016E;
			IL_0078:
			A_0 = null;
			num = 6;
			continue;
			IL_0088:
			num = 7;
			continue;
			IL_009E:
			this.ᜪ = null;
			num = 14;
			continue;
			IL_016E:
			num = 11;
			continue;
			IL_018D:
			num = 10;
			continue;
			IL_01AB:
			A_1 = num2;
			num = 4;
		}
		IL_00E2:
		IL_013A:
		this.ᜪ = A_0;
		this.ᜫ = A_1;
		this.ᜭ = 0;
		this.ᜬ = 0;
		this.ᜡ |= TiffFlags.BUFFERSETUP;
	}

	// Token: 0x060017F8 RID: 6136 RVA: 0x00129CD8 File Offset: 0x00128CD8
	public bool ᜤ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (true)
				{
				}
				this.ᜣ.ᜠ = (this.ᜁ(17) ? ((int)this.ᜣ.ᜏ) : this.ᜎ());
				num = 6;
				continue;
			case 1:
				this.ᜣ.ᜠ /= (int)this.ᜣ.ᜏ;
				goto IL_0063;
			case 3:
				if (this.ᜣ.\u1718 != PlanarConfig.SEPARATE)
				{
					goto IL_0167;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0063;
				default:
					if (false)
					{
					}
					num = 1;
					continue;
				}
				break;
			case 4:
				num = 7;
				continue;
			case 5:
				goto IL_006B;
			case 6:
				goto IL_00CE;
			case 7:
				this.ᜣ.ᜠ = (this.ᜁ(2) ? ((int)this.ᜣ.ᜏ) : this.ᜍ());
				num = 8;
				continue;
			case 8:
				goto IL_00CE;
			}
			if (this.ᜧ())
			{
				num = 4;
				continue;
			}
			num = 0;
			continue;
			IL_0063:
			num = 5;
			continue;
			IL_00CE:
			this.ᜣ.ᜡ = this.ᜣ.ᜠ;
			num = 3;
		}
		IL_006B:
		IL_0167:
		this.ᜣ.ᜢ = new uint[this.ᜣ.ᜡ];
		this.ᜣ.ᜣ = new uint[this.ᜣ.ᜡ];
		this.ᜐ(25);
		this.ᜐ(24);
		return true;
	}

	// Token: 0x060017F9 RID: 6137 RVA: 0x00129E94 File Offset: 0x00128E94
	public bool ᜀ(bool A_0, string A_1)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			int num2 = 8;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.ᜣ.ᜏ == 1)
					{
						num2 = 16;
						continue;
					}
					num2 = 13;
					continue;
				case 1:
					this.ᜣ.ᜡ = 0;
					num2 = 14;
					continue;
				case 2:
					if (!this.\u1712(1))
					{
						num2 = 6;
						continue;
					}
					num2 = 0;
					continue;
				case 3:
					if (A_0 ^ this.ᜧ())
					{
						num2 = 4;
						continue;
					}
					num2 = 2;
					continue;
				case 4:
					num2 = 18;
					continue;
				case 5:
					goto IL_032E;
				case 6:
					goto IL_014A;
				case 7:
					num2 = 9;
					continue;
				case 9:
					if (!this.ᜤ())
					{
						num2 = 1;
						continue;
					}
					goto IL_031A;
				case 10:
					this.ᜣ.\u1718 = PlanarConfig.CONTIG;
					num2 = 11;
					continue;
				case 11:
					goto IL_024E;
				case 12:
					goto IL_008A;
				case 13:
					if (!this.\u1712(20))
					{
						num2 = 15;
						continue;
					}
					goto IL_024E;
				case 14:
					goto IL_02B5;
				case 15:
					goto IL_021E;
				case 16:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02B5;
					default:
						if (false)
						{
						}
						num2 = 19;
						continue;
					}
					break;
				case 17:
					if (this.ᜣ.ᜢ == null)
					{
						num2 = 7;
						continue;
					}
					goto IL_031A;
				case 18:
					goto IL_00EA;
				case 19:
					if (!this.\u1712(20))
					{
						num2 = 10;
						continue;
					}
					goto IL_024E;
				}
				if (this.ᜠ == 0)
				{
					num2 = 12;
					continue;
				}
				num2 = 3;
				continue;
				IL_024E:
				num2 = 17;
				continue;
				IL_031A:
				if (true)
				{
				}
				num2 = 5;
			}
			IL_008A:
			sprὋ.ᜁ(this, this.ᜮ, A_1, PdfNamedAction.b("\uf08a붌\uf28eꮐ뎒펔ﺖ\uf598ﺚ붜\uf19e캠힢薤좦\ud9a8캪쎬辮ힰ\udcb2잴鞶캸즺풼쮾\ua8c0귂ꋄ", num), new object[] { this.ᜟ });
			return false;
			IL_00EA:
			sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, A_0 ? PdfNamedAction.b("좊\uec8c\ue18e놐ﶒ杖\ue396릘\uec9a\uef9c\uf69e햠욢薤펦삨잪좬\udcae醰잲\udab4鞶\ud8b8鮺캼쮾돀ꫂ뗄럆곈꿊\uedccꛎ볐닒닔닖", num) : PdfNamedAction.b("좊\uec8c\ue18e놐ﶒ杖\ue396릘\uec9a\uef9c\uf69e햠욢薤풦쪨쪪쎬쎮\ud8b0\uddb2킴쒶馸쾺튼龾ꃀ\ue3c2뇄껆ꗈ껊꧌\uefce룐뻒듔냖볘", num), new object[0]);
			return false;
			IL_014A:
			sprὋ.ᜁ(this, this.ᜮ, A_1, PdfNamedAction.b("\uf08a붌\uf28eꮐ뎒\ud894\ue296\uea98\uef9a붜\uec9e쒠힢薤薦\ue0a8욪첬좮풰\ue4b2\udcb4펶춸펺龼龾ꏀꛂꏄ\ua8c6믈껊\uedcc룎ꏐ뫒ꇔ뻖럘볚\ufddc믞胠韢蓤", num), new object[] { this.ᜟ });
			return false;
			IL_021E:
			sprὋ.ᜁ(this, this.ᜮ, A_1, PdfNamedAction.b("\uf08a붌\uf28eꮐ뎒\ud894\ue296\uea98\uef9a붜\uec9e쒠힢薤薦令잪첬솮킰솲\uf6b4\ud8b6ힸ\uddba풼\ud8be듀뇂꓄돆ꃈ\ua4caꏌ\uedce\uf1d0뇒냔뇖뛘\ua9da룜\uffde雠釢賤鏦胨藪諬쿮闰鋲致零", num), new object[] { this.ᜟ });
			return false;
			IL_02B5:
			sprὋ.ᜁ(this, this.ᜮ, A_1, PdfNamedAction.b("\uf08a붌\uf28eꮐ뎒\udb94\uf896릘\ue89a\ued9cﺞ슠욢薤솦욨\ud9aa趬풮肰캲閴횶쮸즺\udcbc욾닀", num), new object[]
			{
				this.ᜟ,
				this.ᜧ() ? PdfNamedAction.b("ﾊ\ue48c\ue38e\uf490", num) : PdfNamedAction.b("\uf88a歷ﶎ\uf890\ue392", num)
			});
			return false;
			IL_032E:
			this.ᜧ = (this.ᜧ() ? this.ᜋ() : (-1));
			this.ᜩ = this.ᜮ();
			this.ᜡ |= TiffFlags.BEENWRITING;
			return true;
		}
		}
	}

	// Token: 0x060017FA RID: 6138 RVA: 0x0012A208 File Offset: 0x00129208
	public void ᜑ()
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
					break;
				default:
					if (false)
					{
					}
					this.\u1713(39);
					this.\u1713(40);
					this.ᜣ = null;
					break;
				}
				num = 2;
				continue;
			case 2:
				return;
			}
			if (this.ᜣ == null)
			{
				break;
			}
			num = 1;
		}
	}

	// Token: 0x060017FB RID: 6139 RVA: 0x0012A294 File Offset: 0x00129294
	public void \u171E()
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
		this.ᜃ();
		this.ᜢ = 0U;
		this.ᜱ = 0U;
		this.\u1739 = 0U;
		this.ᜤ = -1;
		this.ᜥ = -1;
	}

	// Token: 0x060017FC RID: 6140 RVA: 0x0012A2F8 File Offset: 0x001292F8
	public bool ᜠ()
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
		return this.ᜱ == 0U;
	}

	// Token: 0x060017FD RID: 6141 RVA: 0x0012A33C File Offset: 0x0012933C
	public bool ᜂ(short A_0)
	{
		uint num;
		short num2;
		for (;;)
		{
			num = this.\u1735.ᜆ;
			num2 = A_0;
			if (true)
			{
			}
			int num3;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_008C:
				num3 = 2;
				break;
			default:
				if (false)
				{
				}
				num3 = 3;
				break;
			}
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_00D3;
				case 1:
					goto IL_0064;
				case 2:
				{
					long num4;
					if (!this.ᜀ(ref num, out num4))
					{
						num3 = 5;
						continue;
					}
					num2 -= 1;
					num3 = 1;
					continue;
				}
				case 3:
					goto IL_0064;
				case 4:
					if (num2 > 0)
					{
						num3 = 7;
						continue;
					}
					goto IL_00D7;
				case 5:
					return false;
				case 6:
					if (num == 0U)
					{
						num3 = 0;
						continue;
					}
					goto IL_008C;
				case 7:
					num3 = 6;
					continue;
				}
				break;
				IL_0064:
				num3 = 4;
			}
		}
		return false;
		IL_00D3:
		IL_00D7:
		this.ᜱ = num;
		this.\u1738 = A_0 - num2 - 1;
		this.\u1734 = 0;
		return this.ᜐ();
	}

	// Token: 0x060017FE RID: 6142 RVA: 0x0012A440 File Offset: 0x00129440
	public bool ᜂ(long A_0)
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
		this.ᜱ = (uint)A_0;
		this.\u1734 = 0;
		return this.ᜐ();
	}

	// Token: 0x060017FF RID: 6143 RVA: 0x0012A490 File Offset: 0x00129490
	public bool ᜁ(short A_0)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			int num2 = 8;
			for (;;)
			{
				uint num3;
				long num4;
				int num5;
				switch (num2)
				{
				case 0:
					if ((this.ᜡ & TiffFlags.SWAB) == TiffFlags.SWAB)
					{
						num2 = 5;
						continue;
					}
					goto IL_014E;
				case 1:
					if (!this.ᜀ(ref num3, out num4))
					{
						num2 = 16;
						continue;
					}
					num5--;
					goto IL_02B9;
				case 2:
					if ((this.ᜡ & TiffFlags.MYBUFFER) == TiffFlags.MYBUFFER)
					{
						num2 = 12;
						continue;
					}
					goto IL_032F;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02B9;
					default:
						if (false)
						{
						}
						if (num3 == 0U)
						{
							num2 = 6;
							continue;
						}
						num2 = 1;
						continue;
					}
					break;
				case 4:
					if (this.ᜪ != null)
					{
						num2 = 11;
						continue;
					}
					goto IL_032F;
				case 5:
					sprὋ.ᜀ(ref num3);
					num2 = 20;
					continue;
				case 6:
					goto IL_02A6;
				case 7:
					goto IL_0235;
				case 9:
					goto IL_019E;
				case 10:
					goto IL_019E;
				case 11:
					this.ᜪ = null;
					this.ᜭ = 0;
					num2 = 7;
					continue;
				case 12:
					num2 = 4;
					continue;
				case 13:
					goto IL_0095;
				case 14:
					if (!this.ᜂ((int)num3))
					{
						if (true)
						{
						}
						num2 = 17;
						continue;
					}
					this.ᜨ.ᜉ();
					num2 = 2;
					continue;
				case 15:
					return false;
				case 16:
					return false;
				case 17:
					goto IL_0177;
				case 18:
				{
					long num6;
					if (!this.ᜀ(ref num3, out num6))
					{
						num2 = 15;
						continue;
					}
					this.ᜀ(num4, SeekOrigin.Begin);
					num2 = 0;
					continue;
				}
				case 19:
					if (num5 <= 0)
					{
						num2 = 21;
						continue;
					}
					num2 = 3;
					continue;
				case 20:
					goto IL_014E;
				case 21:
					num2 = 18;
					continue;
				}
				if (this.ᜠ == 0)
				{
					num2 = 13;
					continue;
				}
				num3 = this.\u1735.ᜆ;
				num4 = 4L;
				num5 = (int)(A_0 - 1);
				num2 = 9;
				continue;
				IL_014E:
				num2 = 14;
				continue;
				IL_019E:
				num2 = 19;
				continue;
				IL_02B9:
				num2 = 10;
			}
			IL_0095:
			sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("풀\ued82\ue984\uee86\ue788\ue08a즌\ue68e\ue390\uf692\uf694\ue396\uf698\ue99a\ue49c", num), PdfNamedAction.b("슀\ue282\ueb84Ꞇ\ue788\ue48a歷꾎\ue490ﶒ璉ﺖ\uf798\uf09a붜ﮞ좠톢삤쒦\udda8쒪\udfac횮醰\udab2\udbb4鞶쮸\udeba\udcbc\udbbe\uecc0곂ꯄꯆ냈\uebcaꯌꛎ뷐뛒", num), new object[0]);
			return false;
			IL_0177:
			sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("풀\ued82\ue984\uee86\ue788\ue08a즌\ue68e\ue390\uf692\uf694\ue396\uf698\ue99a\ue49c", num), PdfNamedAction.b("쒀\uf182\uf784\ue886ﮈꮊ戴ﶎ\uf890\ue792ﲔ練ﺘ뮚列\uf69e펠욢욤펦욨\ud9aa풬辮\uddb0\udab2\udbb4\udcb6", num), new object[0]);
			return false;
			IL_0235:
			goto IL_032F;
			IL_02A6:
			sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("풀\ued82\ue984\uee86\ue788\ue08a즌\ue68e\ue390\uf692\uf694\ue396\uf698\ue99a\ue49c", num), PdfNamedAction.b("얀\uea82\uf784\ue286\uea88ﾊ\ue28cﶎ\ue890뎒\uee94Ꞗ\ue498뮚列\uf09e쒠킢薤즦욨\udfaa趬쪮즰\udab2운쎶", num), new object[] { A_0 });
			return false;
			IL_032F:
			this.ᜡ &= ~(TiffFlags.BUFFERSETUP | TiffFlags.BEENWRITING | TiffFlags.POSTENCODE);
			this.ᜑ();
			this.ᜃ();
			this.ᜢ = 0U;
			this.ᜱ = 0U;
			this.\u1739 = 0U;
			this.ᜤ = -1;
			this.ᜥ = -1;
			return true;
		}
		}
	}

	// Token: 0x06001800 RID: 6144 RVA: 0x0012A810 File Offset: 0x00129810
	public bool ᜀ(TiffTag A_0, params object[] A_1)
	{
		for (;;)
		{
			if (true)
			{
			}
			if (!this.ᜀ(A_0))
			{
				return false;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0033;
			}
		}
		IL_0033:
		if (false)
		{
		}
		return this.ᜰ.ᜀ(this, A_0, sprᨌ.ᜀ(A_1));
	}

	// Token: 0x06001801 RID: 6145 RVA: 0x0012A86C File Offset: 0x0012986C
	public bool ᜩ()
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
		return this.ᜁ(true);
	}

	// Token: 0x06001802 RID: 6146 RVA: 0x0012A8B0 File Offset: 0x001298B0
	public bool ᜫ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_0070;
			case 2:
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
					this.ᜤ();
					break;
				}
				num = 1;
				continue;
			}
			if (this.ᜣ.ᜢ != null)
			{
				break;
			}
			num = 2;
		}
		IL_0070:
		bool flag = this.ᜁ(false);
		this.ᜃ(this.ᜀ(0L, SeekOrigin.End));
		return flag;
	}

	// Token: 0x06001803 RID: 6147 RVA: 0x0012A948 File Offset: 0x00129948
	public bool ᜯ()
	{
		int num = 9;
		int num2 = 7;
		for (;;)
		{
			short num4;
			switch (num2)
			{
			case 0:
				num2 = 6;
				continue;
			case 1:
			{
				uint num3;
				if (!this.ᜁ(out num3))
				{
					num2 = 13;
					continue;
				}
				num2 = 4;
				continue;
			}
			case 2:
				goto IL_01D0;
			case 3:
			{
				uint num3;
				if (!this.ᜀ((long)((ulong)num3)))
				{
					goto IL_033E;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_018C;
				default:
					if (false)
					{
					}
					num2 = 0;
					continue;
				}
				break;
			}
			case 4:
				if (true)
				{
				}
				if ((this.ᜡ & TiffFlags.SWAB) == TiffFlags.SWAB)
				{
					num2 = 20;
					continue;
				}
				goto IL_021F;
			case 5:
				num2 = 14;
				continue;
			case 6:
				if (!this.ᜁ(out num4))
				{
					num2 = 22;
					continue;
				}
				num2 = 24;
				continue;
			case 8:
				if (!this.ᜂ((int)this.\u1735.ᜆ))
				{
					num2 = 21;
					continue;
				}
				goto IL_03BA;
			case 9:
				goto IL_0385;
			case 10:
			{
				uint num3;
				if (num3 != this.ᜢ)
				{
					num2 = 5;
					continue;
				}
				goto IL_018C;
			}
			case 11:
				goto IL_021F;
			case 12:
			{
				if (this.\u1735.ᜆ == this.ᜢ)
				{
					num2 = 16;
					continue;
				}
				uint num3 = this.\u1735.ᜆ;
				num2 = 15;
				continue;
			}
			case 13:
				goto IL_03B5;
			case 14:
			{
				uint num3;
				if (num3 == 0U)
				{
					num2 = 19;
					continue;
				}
				goto IL_02FD;
			}
			case 15:
				goto IL_02FD;
			case 16:
				this.\u1735.ᜆ = 0U;
				this.ᜢ = 0U;
				this.ᜀ(4L, SeekOrigin.Begin);
				num2 = 8;
				continue;
			case 17:
				goto IL_0090;
			case 18:
				if (!this.ᜂ((int)this.ᜢ))
				{
					num2 = 2;
					continue;
				}
				goto IL_03BA;
			case 19:
				goto IL_018C;
			case 20:
			{
				uint num3;
				sprὋ.ᜀ(ref num3);
				num2 = 11;
				continue;
			}
			case 21:
				goto IL_02F8;
			case 22:
				goto IL_0299;
			case 23:
				sprὋ.ᜀ(ref num4);
				num2 = 9;
				continue;
			case 24:
				if ((this.ᜡ & TiffFlags.SWAB) == TiffFlags.SWAB)
				{
					num2 = 23;
					continue;
				}
				goto IL_0385;
			}
			if (this.ᜢ == 0U)
			{
				num2 = 17;
				continue;
			}
			num2 = 12;
			continue;
			IL_018C:
			long num5 = this.ᜀ(0L, SeekOrigin.Current);
			this.ᜀ(num5 - 4L, SeekOrigin.Begin);
			this.ᜢ = 0U;
			num2 = 18;
			continue;
			IL_021F:
			num2 = 10;
			continue;
			IL_02FD:
			num2 = 3;
			continue;
			IL_0385:
			this.ᜀ((long)(num4 * 12), SeekOrigin.Current);
			num2 = 1;
		}
		IL_0090:
		return this.ᜩ();
		IL_01D0:
		sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("햆\uec88ﲊﾌ\ue68e\ue590\uf692톔ﺖ\ueb98ﺚﺜ\ueb9e캠톢\udca4", num), PdfNamedAction.b("슆ﮈ力\ue28cﶎ놐\ue492\ue794ﺖ\ued98\uf29a\uf39c\uf89e膠잢첤햦첨좪\ud9ac삮쎰쪲閴\udbb6킸햺횼", num), new object[0]);
		return false;
		IL_0299:
		goto IL_033E;
		IL_02F8:
		sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("슆ﮈ力\ue28cﶎ놐\ue692\ue594\uf396\uf898\uef9a\uf49c\uf19e욠莢\uf1a4\ueea6\uefa8\uedaa趬잮풰튲톴튶쮸", num), new object[0]);
		return false;
		IL_033E:
		sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("햆\uec88ﲊﾌ\ue68e\ue590\uf692톔ﺖ\ueb98ﺚﺜ\ueb9e캠톢\udca4", num), PdfNamedAction.b("슆ﮈ力\ue28cﶎ놐\uf592\uf094\ue396滛\uf39a\uf49c\uf19e욠莢솤캦\udba8캪캬\udbae\udeb0솲체鞶\udab8풺좼톾뗀", num), new object[0]);
		return false;
		IL_03B5:
		sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("햆\uec88ﲊﾌ\ue68e\ue590\uf692톔ﺖ\ueb98ﺚﺜ\ueb9e캠톢\udca4", num), PdfNamedAction.b("슆ﮈ力\ue28cﶎ놐\uf592\uf094\ue396滛\uf39a\uf49c\uf19e욠莢솤캦\udba8캪캬\udbae\udeb0솲체鞶햸튺펼풾", num), new object[0]);
		return false;
		IL_03BA:
		return this.ᜩ();
	}

	// Token: 0x06001804 RID: 6148 RVA: 0x0012AD18 File Offset: 0x00129D18
	public void ᜀ(Stream A_0)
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
		this.ᜀ(A_0, TiffPrintFlags.NONE);
	}

	// Token: 0x06001805 RID: 6149 RVA: 0x0012AD5C File Offset: 0x00129D5C
	public void ᜀ(Stream A_0, TiffPrintFlags A_1)
	{
		int num = 6;
		switch (0)
		{
		default:
			for (;;)
			{
				sprὋ.ᜀ(A_0, PdfNamedAction.b("킃쾅캇첉겋쪍憐\ue091\uf193\uf595\uec97\uf599\uee9b\ue79d肟쎡킣蚥잧첩쪫\uddad햯욱钳蚵삷솹費蒽뢿뿁\ue4c3\ueec5돇\ufbc9뇋\ue7cd\uddcf\ud8d1", num), new object[] { this.ᜢ, this.ᜢ });
				int num2 = 162;
				for (;;)
				{
					sprᜃ sprᜃ;
					int num7;
					byte[] array2;
					TiffTag tiffTag;
					sprᨌ[] array6;
					string text2;
					short num14;
					int num15;
					int num16;
					switch (num2)
					{
					case 0:
					{
						Photometric photometric;
						switch (photometric)
						{
						case Photometric.LOGL:
							sprὋ.ᜀ(A_0, PdfNamedAction.b("잃쾅춇ꪉ삋\ue18d\uf78fꂑ벓\uda95놗鞙際", num), new object[0]);
							num2 = 22;
							continue;
						case Photometric.LOGLUV:
							sprὋ.ᜀ(A_0, PdfNamedAction.b("잃쾅춇ꪉ삋\ue18d\uf78fꂑ벓\uda95놗몙뒛\ueb9d螟躡튣膥膧ꞩꚫ", num), new object[0]);
							num2 = 123;
							continue;
						default:
							num2 = 244;
							continue;
						}
						break;
					}
					case 1:
					{
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃꚅ\ud887\ue689\ued8b\ue08d\uf18f\ue091뒓햕\uf797\uf499瀞\uf79d잟힡횣장\udca7쎩쎫삭誯銱", num), new object[0]);
						PlanarConfig u = this.ᜣ.\u1718;
						num2 = 148;
						continue;
					}
					case 2:
						goto IL_1A7C;
					case 3:
					{
						sprὋ.ᜀ(A_0, PdfNamedAction.b("覃貅", num), new object[0]);
						int num3 = 1 << (int)this.ᜣ.ᜈ;
						int num4 = 0;
						num2 = 192;
						continue;
					}
					case 4:
						goto IL_1FD1;
					case 5:
						if (sprᜃ.ᜀ() != -1)
						{
							num2 = 140;
							continue;
						}
						goto IL_1CD6;
					case 6:
					{
						string text;
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ﾃ뚅\uf587\uf889\ue98b\uea8d\ue58f\uf191\uf193\uf295떗\ue899鍊\ued9d쾟캡톣튥솧얩슫躭\ud9af\udfb1햳통\uddb7", num), new object[] { text });
						text = PdfNamedAction.b("ꮃ", num);
						num2 = 170;
						continue;
					}
					case 7:
						if (this.\u1712(33))
						{
							num2 = 246;
							continue;
						}
						goto IL_0F2B;
					case 8:
						if (this.\u1712(15))
						{
							num2 = 43;
							continue;
						}
						goto IL_07F0;
					case 9:
					{
						short num5;
						if (num5 >= this.ᜣ.ᜏ)
						{
							num2 = 33;
							continue;
						}
						int num4;
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃﶅ뢇ꚉ릋\uf38d", num), new object[] { this.ᜣ.ᜪ[(int)num5][num4] });
						num5 += 1;
						num2 = 92;
						continue;
					}
					case 10:
						goto IL_1234;
					case 11:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃꚅ쪇\ue389\uf88bﶍ뾏솑\uf593ﮕ\ue897\uf699鍊꒝肟\ud9a1钣\udba5ꖧꂩ", num), new object[] { this.ᜣ.ᜈ });
						num2 = 122;
						continue;
					case 12:
					{
						short num6;
						if (num6 >= this.ᜣ.ᜥ)
						{
							num2 = 210;
							continue;
						}
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃﶅ뢇ꚉ릋\uf38d", num), new object[] { this.ᜣ.ᜦ[(int)num6] });
						num6 += 1;
						num2 = 45;
						continue;
					}
					case 13:
					{
						sprᨌ[] array;
						num7 = array[0].ᜋ();
						array2 = array[1].ᜉ();
						num2 = 59;
						continue;
					}
					case 14:
						if (this.\u1712(39))
						{
							num2 = 86;
							continue;
						}
						goto IL_1A7C;
					case 15:
						num2 = 42;
						continue;
					case 16:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃꚅ얇\ueb89\uf48b꺍쎏\uf391煉\ue695\uf497ﾙ벛좝솟캡톣쎥銧誩\ud7ab麭춯뾱뺳", num), new object[] { this.ᜣ.\u1712 });
						num2 = 20;
						continue;
					case 17:
						goto IL_1CD6;
					case 18:
						goto IL_260F;
					case 19:
						if (this.ᜣ.ᜦ != null)
						{
							num2 = 132;
							continue;
						}
						goto IL_2534;
					case 20:
						goto IL_1762;
					case 21:
						goto IL_1C29;
					case 22:
						goto IL_125D;
					case 23:
						if (this.\u1712(36))
						{
							num2 = 25;
							continue;
						}
						goto IL_1656;
					case 24:
						if (!this.ᜀ(A_0, tiffTag, num7, array2))
						{
							num2 = 57;
							continue;
						}
						goto IL_157E;
					case 25:
						if (true)
						{
						}
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃ튅\ue187\ue689\ue98b꺍풏\uf791\ue493\ue295\uf097ꂙ벛\ue59d邟\udfa1", num), new object[] { this.ᜣ.ᜆ });
						num2 = 191;
						continue;
					case 26:
						if (sprᜃ.ᜀ() != -3)
						{
							num2 = 248;
							continue;
						}
						goto IL_0F7D;
					case 27:
						if (this.\u1712(23))
						{
							num2 = 242;
							continue;
						}
						goto IL_120A;
					case 28:
						if (this.\u1712(6))
						{
							num2 = 11;
							continue;
						}
						goto IL_24DB;
					case 29:
						num2 = 204;
						continue;
					case 30:
					{
						FillOrder fillOrder;
						switch (fillOrder)
						{
						case FillOrder.MSB2LSB:
							sprὋ.ᜀ(A_0, PdfNamedAction.b("\ue983\uf585\uea87\ua789\uf88b\ue18d붏ﺑ\ue793\uf495閗邙", num), new object[0]);
							num2 = 138;
							continue;
						case FillOrder.LSB2MSB:
							sprὋ.ᜀ(A_0, PdfNamedAction.b("\ue883\uf585\uea87\ua789\uf88b\ue18d붏ﾑ\ue793\uf495閗邙", num), new object[0]);
							num2 = 80;
							continue;
						default:
							num2 = 214;
							continue;
						}
						break;
					}
					case 31:
						num2 = 26;
						continue;
					case 32:
						if (sprᜃ.ᜇ() != TiffTag.PAGENUMBER)
						{
							num2 = 60;
							continue;
						}
						goto IL_18B3;
					case 33:
					{
						sprὋ.ᜀ(A_0, PdfNamedAction.b("覃貅", num), new object[0]);
						int num4;
						num4++;
						num2 = 166;
						continue;
					}
					case 34:
						goto IL_0BEA;
					case 35:
						num2 = 223;
						continue;
					case 36:
						goto IL_0E0A;
					case 37:
						if (sprᜃ.ᜇ() != TiffTag.YCBCRSUBSAMPLING)
						{
							num2 = 55;
							continue;
						}
						goto IL_1962;
					case 38:
						goto IL_1234;
					case 39:
						num2 = 61;
						continue;
					case 40:
						num2 = 215;
						continue;
					case 41:
						num2 = 260;
						continue;
					case 42:
						if (this.ᜣ.\u171E != 0)
						{
							num2 = 172;
							continue;
						}
						goto IL_1A52;
					case 43:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃꚅ잇\uf889\ue58b\ueb8dﺏ\ue691\uf593\ue295\uf197\uf599\uf29b꒝肟", num), new object[0]);
						num2 = 229;
						continue;
					case 44:
					{
						array2 = new byte[sprὋ.ᜀ(sprᜃ.ᜆ()) * num7];
						sprᨌ[] array3 = this.ᜃ(tiffTag);
						num2 = 91;
						continue;
					}
					case 45:
						goto IL_2505;
					case 46:
						if ((A_1 & TiffPrintFlags.CURVES) != TiffPrintFlags.NONE)
						{
							num2 = 3;
							continue;
						}
						sprὋ.ᜀ(A_0, PdfNamedAction.b("것\uf685慎\uef89ﾋ\ueb8dﺏ\ue691붓鮕銗", num), new object[0]);
						num2 = 65;
						continue;
					case 47:
						goto IL_16D7;
					case 48:
						goto IL_114C;
					case 49:
						goto IL_2162;
					case 50:
						num2 = 249;
						continue;
					case 51:
					{
						sprᨌ[] array4 = this.ᜃ(tiffTag);
						num2 = 182;
						continue;
					}
					case 52:
						goto IL_17BB;
					case 53:
					{
						byte[] array5 = array6[0].ᜉ();
						byte[] array7 = array6[1].ᜉ();
						Buffer.BlockCopy(array5, 0, array2, 0, array5.Length);
						Buffer.BlockCopy(array7, 0, array2, sprὋ.ᜀ(sprᜃ.ᜆ()), array7.Length);
						num2 = 154;
						continue;
					}
					case 54:
					{
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃꚅ캇\ue389\ue08b\ue28d\udf8f\ue091\uf093\uf395\uea97ꂙ벛", num), new object[0]);
						FillOrder fillOrder = this.ᜣ.ᜍ;
						num2 = 30;
						continue;
					}
					case 55:
						num2 = 206;
						continue;
					case 56:
						if (this.\u1712(31))
						{
							num2 = 15;
							continue;
						}
						goto IL_1A52;
					case 57:
						sprὋ.ᜀ(A_0, sprᜃ, num7, array2);
						num2 = 158;
						continue;
					case 58:
						if (this.\u1712(46))
						{
							num2 = 165;
							continue;
						}
						goto IL_18E1;
					case 59:
						goto IL_260F;
					case 60:
						num2 = 254;
						continue;
					case 61:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ﾃ뚅\uf587ꪉꒋ뺍\ue88f\ue991ꖓ겕\ue097\ue799떛鎝ꪟ", num), new object[]
						{
							this.ᜣ.\u1718,
							this.ᜣ.\u1718
						});
						num2 = 88;
						continue;
					case 62:
						num2 = 37;
						continue;
					case 63:
						goto IL_1234;
					case 64:
					{
						string text;
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ﾃ뚅\uf587\ue789曆\ue28d\ue48fﮑ릓\ue695聯ﶙ鍊뺝쒟춡잣펥얧쾩슫\udaad", num), new object[] { text });
						text = PdfNamedAction.b("ꮃ", num);
						num2 = 225;
						continue;
					}
					case 65:
						goto IL_28BD;
					case 66:
						if ((this.ᜣ.ᜇ & FileType.REDUCEDIMAGE) != (FileType)0)
						{
							num2 = 6;
							continue;
						}
						goto IL_1BFA;
					case 67:
						if (this.\u1712(18))
						{
							num2 = 111;
							continue;
						}
						goto IL_19A6;
					case 68:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃꚅ\uda87\ue589ﮋﶍ뾏솑\ue093\ue495\uf197\uea99ꚛ뺝", num), new object[0]);
						num2 = 235;
						continue;
					case 69:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃꚅ\udc87\uf889\ued8b\ue08d\ue38f\uf491\uf193\ue495뢗\udc99\ue99b\uf09d쎟횡춣즥욧邩貫", num), new object[0]);
						num2 = 46;
						continue;
					case 70:
						if (sprᜃ.ᜆ() != TiffType.ASCII)
						{
							num2 = 35;
							continue;
						}
						goto IL_0F7D;
					case 71:
						goto IL_19D0;
					case 72:
						num2 = 184;
						continue;
					case 73:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("覃貅", num), new object[0]);
						num2 = 261;
						continue;
					case 74:
					{
						string text;
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ﾃ뚅\uf587ﺉﺋ\uef8dﺏ\ue191\ue493\uf795\uea97ﾙ\uf29bﶝ\ud99f芡즣장\udba7솩", num), new object[] { text });
						num2 = 47;
						continue;
					}
					case 75:
					{
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃꚅ\uf387몉\uf18b꺍\ueb8fꎑ\ue993겕閗邙", num), new object[]
						{
							this.ᜣ.ᜡ,
							this.ᜧ() ? PdfNamedAction.b("킃\uef85\ue487\uef89ﾋ", num) : PdfNamedAction.b("힃\uf285慎\ue389ﲋﶍ", num)
						});
						int num8 = 0;
						num2 = 112;
						continue;
					}
					case 76:
						if (this.\u1712(49))
						{
							num2 = 147;
							continue;
						}
						goto IL_2534;
					case 77:
						goto IL_2728;
					case 78:
						if (this.\u1712(35))
						{
							num2 = 213;
							continue;
						}
						goto IL_069C;
					case 79:
						goto IL_07F0;
					case 80:
						goto IL_2728;
					case 81:
					{
						int num3;
						int num4;
						if (num4 >= num3)
						{
							num2 = 72;
							continue;
						}
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃꚅꢇꪉ\uf78b뺍벏ꂑ\ue993겕뢗\ue199겛늝閟\udfa1", num), new object[]
						{
							num4,
							this.ᜣ.ᜪ[0][num4]
						});
						short num5 = 1;
						num2 = 52;
						continue;
					}
					case 82:
						if (this.\u1712(34))
						{
							num2 = 226;
							continue;
						}
						goto IL_23CD;
					case 83:
						goto IL_19D0;
					case 84:
						goto IL_08C7;
					case 85:
						num2 = 200;
						continue;
					case 86:
					{
						sprᨌ[] array8 = this.ᜃ(TiffTag.YCBCRSUBSAMPLING);
						short num9 = array8[0].ᜄ();
						short num10 = array8[1].ᜄ();
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃꚅ톇즉\uee8b춍\ue28f늑잓\ue395流\ue999ﶛ\uf39d킟캡춣좥쾧邩貫햭肯쾱颳隵쎷讹솻뎽쪿", num), new object[] { num9, num10 });
						num2 = 2;
						continue;
					}
					case 87:
						if (this.\u1712(40))
						{
							num2 = 164;
							continue;
						}
						goto IL_11E0;
					case 88:
						goto IL_08F1;
					case 89:
						if (sprᜃ != null)
						{
							num2 = 108;
							continue;
						}
						goto IL_157E;
					case 90:
						goto IL_19D0;
					case 91:
					{
						sprᨌ[] array3;
						if (array3 != null)
						{
							num2 = 224;
							continue;
						}
						goto IL_157E;
					}
					case 92:
						goto IL_17BB;
					case 93:
						num2 = 171;
						continue;
					case 94:
					{
						ResUnit u2 = this.ᜣ.\u1717;
						num2 = 181;
						continue;
					}
					case 95:
						if (sprᜃ.ᜀ() == -3)
						{
							num2 = 17;
							continue;
						}
						num2 = 146;
						continue;
					case 96:
					{
						sprὋ.ᜀ(A_0, PdfNamedAction.b("覃貅", num), new object[0]);
						int num11 = 1 << (int)this.ᜣ.ᜈ;
						int num12 = 0;
						num2 = 253;
						continue;
					}
					case 97:
					{
						sprᨌ[] array;
						if (array != null)
						{
							num2 = 13;
							continue;
						}
						goto IL_157E;
					}
					case 98:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ﾃ뚅\uf587螉蚋", num), new object[] { sprὋ.\u1716[(int)this.ᜣ.ᜋ] });
						num2 = 255;
						continue;
					case 99:
						goto IL_081A;
					case 100:
					{
						ExtraSample extraSample;
						switch (extraSample)
						{
						case ExtraSample.UNSPECIFIED:
							sprὋ.ᜀ(A_0, PdfNamedAction.b("ﾃ뚅\uf587ﾉ\ue28bﶍ\ue08f\uf791\uf793ﾕﺗ\uf399鍊瞧", num), new object[] { text2 });
							num2 = 155;
							continue;
						case ExtraSample.ASSOCALPHA:
							sprὋ.ᜀ(A_0, PdfNamedAction.b("ﾃ뚅\uf587\ueb89ﾋﶍﾏ\uf191릓\uf795\uf497\uea99\uf49bﾝ", num), new object[] { text2 });
							num2 = 196;
							continue;
						case ExtraSample.UNASSALPHA:
							sprὋ.ᜀ(A_0, PdfNamedAction.b("ﾃ뚅\uf587ﾉ\ue28b\uef8d\ue38f\ue191ﮓ\uf595떗ﮙ\uf09b\uee9d좟쎡", num), new object[] { text2 });
							num2 = 156;
							continue;
						default:
							num2 = 185;
							continue;
						}
						break;
					}
					case 101:
					{
						int num13;
						string[] array9;
						if (num13 >= array9.Length)
						{
							num2 = 73;
							continue;
						}
						sprὋ.ᜁ(A_0, array9[num13]);
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꢃꚅ", num), new object[0]);
						num13++;
						num2 = 201;
						continue;
					}
					case 102:
						if (this.\u1712(4))
						{
							num2 = 176;
							continue;
						}
						goto IL_24B5;
					case 103:
						goto IL_120A;
					case 104:
						if (sprᜃ.ᜀ() != -2)
						{
							num2 = 93;
							continue;
						}
						goto IL_0F7D;
					case 105:
						goto IL_0843;
					case 106:
						goto IL_260F;
					case 107:
						goto IL_1234;
					case 108:
						array2 = null;
						num2 = 205;
						continue;
					case 109:
						goto IL_11E0;
					case 110:
						goto IL_12F5;
					case 111:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃꚅ얇\ue389\ue28b꺍쎏\uf391煉\ue695\uf497ﾙ벛좝솟캡톣쎥銧誩\ud7ab麭춯뾱뺳", num), new object[] { this.ᜣ.ᜑ });
						num2 = 197;
						continue;
					case 112:
						goto IL_0BEA;
					case 113:
						if (this.\u1712(22))
						{
							num2 = 94;
							continue;
						}
						goto IL_19D0;
					case 114:
						num7 = (int)this.ᜣ.ᜏ;
						num2 = 49;
						continue;
					case 115:
						if (this.\u1712(37))
						{
							num2 = 231;
							continue;
						}
						goto IL_15C9;
					case 116:
					{
						spr\u22FB spr_u22FB = this.ᜂ(this.ᜣ.ᜊ);
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃꚅ쮇\ue589\ue18bﺍ\ue28f\uf791\ue793\ue595\uf197\uf599\uf29b뺝\uf39f송첣쎥얧쾩隫躭", num), new object[0]);
						num2 = 152;
						continue;
					}
					case 117:
						goto IL_1234;
					case 118:
					{
						sprᨌ[] array = this.ᜃ(tiffTag);
						num2 = 97;
						continue;
					}
					case 119:
					{
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃꚅ\udc87\ue289ﺋ\ueb8d\ue38f晴ﮓ歹ﲗ\uf399\uf29b劣骟芡", num), new object[0]);
						Threshold threshold = this.ᜣ.ᜌ;
						num2 = 145;
						continue;
					}
					case 120:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ﾃ뚅\uf587\uf189붋\uf38d낏몑꒓\uee95\ue397ꢙꚛ\ue69d\udd9f计", num), new object[]
						{
							text2,
							this.ᜣ.ᜟ[(int)num14],
							this.ᜣ.ᜟ[(int)num14]
						});
						num2 = 105;
						continue;
					case 121:
						goto IL_081A;
					case 122:
						goto IL_24DB;
					case 123:
						goto IL_125D;
					case 124:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃꚅ\udb87\ueb89\ue18bﺍﲏ\uf791\ue793릕좗\uf399\ue49bﮝ첟颡蒣\udda5颧\ud7a9ꆫ꒭", num), new object[] { this.ᜣ.ᜏ });
						num2 = 256;
						continue;
					case 125:
						if ((A_1 & TiffPrintFlags.COLORMAP) != TiffPrintFlags.NONE)
						{
							num2 = 96;
							continue;
						}
						sprὋ.ᜀ(A_0, PdfNamedAction.b("것\uf685慎\uef89ﾋ\ueb8dﺏ\ue691붓鮕銗", num), new object[0]);
						num2 = 178;
						continue;
					case 126:
						goto IL_15C9;
					case 127:
						if ((A_1 & TiffPrintFlags.STRIPS) != TiffPrintFlags.NONE)
						{
							num2 = 40;
							continue;
						}
						return;
					case 128:
						this.ᜰ.ᜀ(this, A_0, A_1);
						num2 = 127;
						continue;
					case 129:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("것\uef85\ue687\uec89\ue58b\ue08d憐\ue691\uf193뾕閗邙", num), new object[0]);
						num2 = 21;
						continue;
					case 130:
						if (this.\u1712(1))
						{
							num2 = 221;
							continue;
						}
						goto IL_1FD1;
					case 131:
						if (sprᜃ.ᜇ() != TiffTag.HALFTONEHINTS)
						{
							num2 = 62;
							continue;
						}
						goto IL_1962;
					case 132:
					{
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃꚅ\udb87ﾉ\uee8b잍횏횑뒓\ud995ﺗﲙ\uef9bﮝ풟톡麣", num), new object[0]);
						short num6 = 0;
						num2 = 144;
						continue;
					}
					case 133:
						if (this.\u1712(2))
						{
							num2 = 161;
							continue;
						}
						goto IL_114C;
					case 134:
						goto IL_07F0;
					case 135:
						goto IL_24B5;
					case 136:
						goto IL_11E0;
					case 137:
						if (this.\u1712(8))
						{
							num2 = 199;
							continue;
						}
						goto IL_125D;
					case 138:
						goto IL_2728;
					case 139:
					{
						int num8;
						if (num8 >= this.ᜣ.ᜡ)
						{
							num2 = 250;
							continue;
						}
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃꚅꢇꪉ\uf78b뺍벏ꆑ\ue993겕뢗솙\ue79b꺝貟骡\ud9a3誥袧톩鲫芭袯쾱\ue9b3뮵늷", num), new object[]
						{
							num8,
							this.ᜣ.ᜢ[num8],
							this.ᜣ.ᜣ[num8]
						});
						num8++;
						num2 = 34;
						continue;
					}
					case 140:
						num2 = 95;
						continue;
					case 141:
						if (sprᜃ.ᜇ() != TiffTag.PAGENUMBER)
						{
							num2 = 175;
							continue;
						}
						goto IL_1962;
					case 142:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃ꺅ﶇ\ue489\ue58b揄낏\ue991꒓\ueb95뢗ꞙ벛꺝\ud89f\ud9a1閣鲥킧\ud7a9薫", num), new object[]
						{
							this.ᜣ.\u1717,
							this.ᜣ.\u1717
						});
						num2 = 177;
						continue;
					case 143:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ﾃ뚅\uf587螉蚋", num), new object[] { sprὋ.\u1717[(int)this.ᜣ.ᜎ] });
						num2 = 79;
						continue;
					case 144:
						goto IL_2505;
					case 145:
					{
						Threshold threshold;
						switch (threshold)
						{
						case Threshold.BILEVEL:
							sprὋ.ᜀ(A_0, PdfNamedAction.b("\ue683\uef85\ue487\uef89懲\ueb8dﲏ늑\uf593\ue495\uec97몙\uef9bﶝ솟첡ꦣ겥", num), new object[0]);
							num2 = 160;
							continue;
						case Threshold.HALFTONE:
							sprὋ.ᜀ(A_0, PdfNamedAction.b("\uec83\ue785\ue487\uec89\uf88b\ue18dﺏ\uf791뒓秊\uea97몙\uf89b\uf79d풟쪡솣풥춧캩貫\uddad펯펱\udab3뮵늷", num), new object[0]);
							num2 = 168;
							continue;
						case Threshold.ERRORDIFFUSE:
							sprὋ.ᜀ(A_0, PdfNamedAction.b("\ue183\uf485慎\ue589ﺋ꺍\uf48fﮑ\uf293\uf095\ued97\ue999鍊瞧궟ꢡ", num), new object[0]);
							num2 = 202;
							continue;
						default:
							num2 = 238;
							continue;
						}
						break;
					}
					case 146:
						if (sprᜃ.ᜀ() == -2)
						{
							num2 = 114;
							continue;
						}
						num7 = (int)sprᜃ.ᜀ();
						num2 = 190;
						continue;
					case 147:
						num2 = 19;
						continue;
					case 148:
					{
						PlanarConfig u;
						switch (u)
						{
						case PlanarConfig.CONTIG:
							sprὋ.ᜀ(A_0, PdfNamedAction.b("\uf783\uef85\ue687\ued89\ue08b\ueb8d낏ﮑ煉\uf795ﾗﾙ벛\uee9d첟쎡쪣쎥ꖧꂩ", num), new object[0]);
							num2 = 149;
							continue;
						case PlanarConfig.SEPARATE:
							sprὋ.ᜀ(A_0, PdfNamedAction.b("\uf783\ue385\uf887\ueb89ﺋ\uef8d\ue48f\uf791뒓ﾕ\uf597ﮙﮛﮝ肟튡좣장욧쾩\udfabꎭ몯", num), new object[0]);
							num2 = 179;
							continue;
						default:
							num2 = 39;
							continue;
						}
						break;
					}
					case 149:
						goto IL_08F1;
					case 150:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ﾃ뚅\uf587ꪉꒋ뺍\ue88f\ue991ꖓ겕\ue097\ue799떛鎝ꪟ", num), new object[]
						{
							this.ᜣ.ᜌ,
							this.ᜣ.ᜌ
						});
						num2 = 84;
						continue;
					case 151:
						goto IL_0AED;
					case 152:
					{
						spr\u22FB spr_u22FB;
						if (spr_u22FB != null)
						{
							num2 = 208;
							continue;
						}
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ﾃ뚅\uf587ꪉꒋ뺍\ue88f\ue991ꖓ겕\ue097\ue799떛鎝ꪟ", num), new object[]
						{
							this.ᜣ.ᜊ,
							this.ᜣ.ᜊ
						});
						num2 = 99;
						continue;
					}
					case 153:
						goto IL_04A4;
					case 154:
						goto IL_260F;
					case 155:
						goto IL_0843;
					case 156:
						goto IL_0843;
					case 157:
						if (this.\u1712(17))
						{
							num2 = 68;
							continue;
						}
						goto IL_1C29;
					case 158:
						goto IL_157E;
					case 159:
						num2 = 75;
						continue;
					case 160:
						goto IL_08C7;
					case 161:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃꚅ\udc87\ue389\ue08b\ueb8d낏양ﶓ\uf295\uec97\uf299ꚛ뺝\udb9f銡\ud9a3蚥ﲧ쎩삫쮭邯ﺱ톳\ud8b5\udfb7캹풻蒽\ue0bf링\uf5c3믅", num), new object[]
						{
							this.ᜣ.ᜄ,
							this.ᜣ.ᜅ
						});
						num2 = 23;
						continue;
					case 162:
						if (this.\u1712(5))
						{
							num2 = 216;
							continue;
						}
						goto IL_0AED;
					case 163:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃꚅ쮇\ue589\ue08b\ue18d\ue28f늑\ud993\uf795\ue897ꂙ벛", num), new object[0]);
						num2 = 125;
						continue;
					case 164:
					{
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃꚅ톇즉\uee8b춍\ue28f늑쒓秊\ueb97\uf399\ue89b\uf79d쾟첡춣좥쾧邩貫", num), new object[0]);
						YCbCrPosition ycbCrPosition = this.ᜣ.ᜨ;
						num2 = 228;
						continue;
					}
					case 165:
					{
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃꚅ솇\ue489\ue78b꺍\ude8f\uf391煉\uf395\ueb97ꂙ벛", num), new object[0]);
						string text3 = this.ᜣ.ᜬ;
						char[] array10 = new char[1];
						string[] array9 = text3.Split(array10);
						int num13 = 0;
						num2 = 258;
						continue;
					}
					case 166:
						goto IL_1F03;
					case 167:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ﾃ뚅\uf587ꪉꒋ뺍\ue88f\ue991ꖓ겕\ue097\ue799떛鎝ꪟ", num), new object[]
						{
							this.ᜣ.ᜍ,
							this.ᜣ.ᜍ
						});
						num2 = 77;
						continue;
					case 168:
						goto IL_08C7;
					case 169:
						if (this.\u1712(3))
						{
							num2 = 240;
							continue;
						}
						goto IL_0E0A;
					case 170:
						goto IL_1BFA;
					case 171:
						if (num7 > 1)
						{
							num2 = 234;
							continue;
						}
						goto IL_18B3;
					case 172:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_19BF;
						default:
							if (false)
							{
							}
							sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃꚅ춇\uf289\uf88bﲍ\uf18f늑잓\uf795\uf597\uea99\uf09bﮝ펟颡蒣\udda5颧\ud7a9邫", num), new object[] { this.ᜣ.\u171E });
							text2 = "";
							num14 = 0;
							num2 = 110;
							continue;
						}
						break;
					case 173:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("몃讅芇", num), new object[0]);
						num2 = 209;
						continue;
					case 174:
						if (this.\u1712(44))
						{
							num2 = 69;
							continue;
						}
						goto IL_28BD;
					case 175:
						num2 = 131;
						continue;
					case 176:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃꚅ\ud887\ue589ﾋ\ue78d\ue48fﮑﮓ\uf895ꊗ몙\ue79b꺝骟\ue5a1\ud9a3誥袧톩鶫钭\uf7af쾱릳벵", num), new object[]
						{
							this.ᜣ.\u1719,
							this.ᜣ.\u171A
						});
						num2 = 135;
						continue;
					case 177:
						goto IL_19D0;
					case 178:
						goto IL_152A;
					case 179:
						goto IL_08F1;
					case 180:
						if (num15 >= num16)
						{
							num2 = 128;
							continue;
						}
						tiffTag = (TiffTag)this.ᜎ(num15);
						sprᜃ = this.ᜂ(tiffTag);
						num2 = 89;
						continue;
					case 181:
					{
						ResUnit u2;
						switch (u2)
						{
						case ResUnit.NONE:
							sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃ꺅ﶇ\ue489\ue58b揄ﲏ\uf791\ue793\ue595놗", num), new object[0]);
							num2 = 83;
							continue;
						case ResUnit.INCH:
							sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃ\uf685\ue187\uf289\ue98b\ue28d\ue38f붑ﶓ\uf895ﮗ\uf299", num), new object[0]);
							num2 = 71;
							continue;
						case ResUnit.CENTIMETER:
							sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃ\uf685\ue187\uf289\ue98b\ue28d\ue38f붑\uf793ﮕ", num), new object[0]);
							num2 = 90;
							continue;
						default:
							num2 = 247;
							continue;
						}
						break;
					}
					case 182:
					{
						sprᨌ[] array4;
						if (array4 != null)
						{
							num2 = 219;
							continue;
						}
						goto IL_157E;
					}
					case 183:
						if ((this.ᜣ.ᜇ & FileType.MASK) != (FileType)0)
						{
							num2 = 74;
							continue;
						}
						goto IL_16D7;
					case 184:
						goto IL_28BD;
					case 185:
						num2 = 120;
						continue;
					case 186:
						goto IL_2534;
					case 187:
						goto IL_1234;
					case 188:
						goto IL_2162;
					case 189:
						if (this.\u1712(20))
						{
							num2 = 1;
							continue;
						}
						goto IL_08F1;
					case 190:
						goto IL_2162;
					case 191:
						goto IL_1656;
					case 192:
						goto IL_1F03;
					case 193:
						if (this.\u1712(10))
						{
							num2 = 54;
							continue;
						}
						goto IL_2728;
					case 194:
					{
						SampleFormat sampleFormat;
						switch (sampleFormat)
						{
						case SampleFormat.UINT:
							sprὋ.ᜀ(A_0, PdfNamedAction.b("\uf183\ue885ﮇ\ue389\ueb8b\ue08d\uf58f\uf691뒓ﾕ\uf697\uee99鍊劣얟킡ꦣ겥", num), new object[0]);
							num2 = 207;
							continue;
						case SampleFormat.INT:
							sprὋ.ᜀ(A_0, PdfNamedAction.b("\uf783\uef85\uef87\ue489\ue98b\uea8d낏ﮑ望\ue295ﶗﶙ鍊\uec9d궟ꢡ", num), new object[0]);
							num2 = 187;
							continue;
						case SampleFormat.IEEEFP:
							sprὋ.ᜀ(A_0, PdfNamedAction.b("춃쎅춇쾉겋\ue88dﲏ\ufd91\uf593\ue295\uf197\uf499ﮛ뺝킟춡춣좥\udca7ꞩꚫ", num), new object[0]);
							num2 = 117;
							continue;
						case SampleFormat.VOID:
							sprὋ.ᜀ(A_0, PdfNamedAction.b("\uf283\ue985\ue187\uee89膋蒍", num), new object[0]);
							num2 = 63;
							continue;
						case SampleFormat.COMPLEXINT:
							sprὋ.ᜀ(A_0, PdfNamedAction.b("\ue783\ue985\ue587憎\ue08b\ueb8d\ue88f늑\ue793ﾕﾗ\uf499鍊瞧肟쮡쪣튥춧충즫\udcad붯뢱", num), new object[0]);
							num2 = 107;
							continue;
						case SampleFormat.COMPLEXIEEEFP:
							sprὋ.ᜀ(A_0, PdfNamedAction.b("\ue783\ue985\ue587憎\ue08b\ueb8d\ue88f늑\udd93펕\udd97\udf99벛\uf89d첟춡얣튥솧쒩쮫躭삯\uddb1\uddb3\ud8b5첷랹뚻", num), new object[0]);
							num2 = 38;
							continue;
						default:
							num2 = 50;
							continue;
						}
						break;
					}
					case 195:
						if (this.\u1712(7))
						{
							num2 = 116;
							continue;
						}
						goto IL_081A;
					case 196:
						goto IL_0843;
					case 197:
						goto IL_19A6;
					case 198:
						if (this.\u1712(16))
						{
							num2 = 124;
							continue;
						}
						goto IL_2A61;
					case 199:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃꚅ\ud887\ue289\ue38b揄ﾏﾑ\uf193\ue295\uea97\uf399ﾛ뺝\ue99f첡킣쎥\udaa7\udaa9\udeab쮭쒯펱삳\udfb5ힷ풹蚻麽", num), new object[0]);
						num2 = 239;
						continue;
					case 200:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ﾃ뚅\uf587ꪉꒋ뺍\ue88f\ue991ꖓ겕\ue097\ue799떛鎝ꪟ", num), new object[]
						{
							this.ᜣ.ᜨ,
							this.ᜣ.ᜨ
						});
						num2 = 136;
						continue;
					case 201:
						goto IL_1681;
					case 202:
						goto IL_08C7;
					case 203:
						goto IL_23CD;
					case 204:
						goto IL_152A;
					case 205:
						if (sprᜃ.ᜁ())
						{
							num2 = 118;
							continue;
						}
						num2 = 5;
						continue;
					case 206:
						if (sprᜃ.ᜇ() != TiffTag.DOTRANGE)
						{
							num2 = 44;
							continue;
						}
						goto IL_1962;
					case 207:
						goto IL_1234;
					case 208:
					{
						spr\u22FB spr_u22FB;
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ﾃ뚅\uf587螉蚋", num), new object[] { spr_u22FB.ᜂ });
						num2 = 121;
						continue;
					}
					case 209:
						goto IL_1A52;
					case 210:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("覃貅", num), new object[0]);
						num2 = 186;
						continue;
					case 211:
						if (this.\u1712(9))
						{
							num2 = 119;
							continue;
						}
						goto IL_08C7;
					case 212:
					{
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃꚅ\udb87\ueb89\ue18bﺍﲏ\uf791뒓킕\uf797\ue899\uf19bﾝ풟颡蒣", num), new object[0]);
						SampleFormat sampleFormat = this.ᜣ.ᜉ;
						num2 = 194;
						continue;
					}
					case 213:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃ쾅\ue587\ueb89\ueb8b\ueb8d낏횑\uf193\ue695\uec97\uf299ꚛ뺝\udb9f銡\ud9a3", num), new object[] { this.ᜣ.ᜃ });
						num2 = 217;
						continue;
					case 214:
						num2 = 167;
						continue;
					case 215:
						if (this.\u1712(25))
						{
							num2 = 159;
							continue;
						}
						return;
					case 216:
					{
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃꚅ\udb87ﾉ\uee8b\ue88d憐ﺑ\uf193뚕첗\ue399\uec9bﮝ骟", num), new object[0]);
						string text = PdfNamedAction.b("ꒃ", num);
						num2 = 66;
						continue;
					}
					case 217:
						goto IL_069C;
					case 218:
						goto IL_11E0;
					case 219:
					{
						sprᨌ[] array4;
						array2 = array4[0].ᜉ();
						num2 = 106;
						continue;
					}
					case 220:
						goto IL_0F2B;
					case 221:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃꚅ솇\ue789\ued8b\ue98d\uf58f늑쎓ﾕﲗ\uee99\uf49b꒝肟\ud9a1钣\udba5袧\ue3a9솫쾭\ud7afힱ钳蝹\uddb7풹\udbbb쪽\ua8bf\uf8c1\ue4c3뷅劉량", num), new object[]
						{
							this.ᜣ.ᜁ,
							this.ᜣ.ᜂ
						});
						num2 = 78;
						continue;
					case 222:
						if (this.\u1712(19))
						{
							goto IL_19BF;
						}
						goto IL_1762;
					case 223:
						if (sprᜃ.ᜀ() != -1)
						{
							num2 = 31;
							continue;
						}
						goto IL_0F7D;
					case 224:
					{
						sprᨌ[] array3;
						array2 = array3[0].ᜉ();
						num2 = 18;
						continue;
					}
					case 225:
						goto IL_178C;
					case 226:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃꚅ\udb87잉\ued8b\uf68d낏솑\uf593ﮕ\ue897\uf699鍊뺝\uf69f쎡좣펥춧邩貫햭肯袱\uf3b3쮵떷낹", num), new object[] { this.ᜣ.\u1714 });
						num2 = 203;
						continue;
					case 227:
						goto IL_125D;
					case 228:
					{
						YCbCrPosition ycbCrPosition;
						switch (ycbCrPosition)
						{
						case YCbCrPosition.CENTERED:
							sprὋ.ᜀ(A_0, PdfNamedAction.b("\ue783\ue385\ue687ﺉ\ue98bﲍ\uf58f\uf691馓鲕", num), new object[0]);
							num2 = 218;
							continue;
						case YCbCrPosition.COSITED:
							sprὋ.ᜀ(A_0, PdfNamedAction.b("\ue783\ue985ﮇ\ue389\uf88b\ueb8d\uf48f龑麓", num), new object[0]);
							num2 = 109;
							continue;
						default:
							num2 = 85;
							continue;
						}
						break;
					}
					case 229:
						if (this.ᜣ.ᜎ < (Orientation)sprὋ.\u1717.Length)
						{
							num2 = 143;
							continue;
						}
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ﾃ뚅\uf587ꪉꒋ뺍\ue88f\ue991ꖓ겕\ue097\ue799떛鎝ꪟ", num), new object[]
						{
							this.ᜣ.ᜎ,
							this.ᜣ.ᜎ
						});
						num2 = 134;
						continue;
					case 230:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ﾃ뚅\uf587ꪉꒋ뺍\ue88f\ue991ꖓ겕\ue097\ue799떛鎝ꪟ", num), new object[]
						{
							this.ᜣ.ᜋ,
							this.ᜣ.ᜋ
						});
						num2 = 227;
						continue;
					case 231:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃꚅ삇\ueb89\ue08b\ue88d\ue48f\ufd91望\uf395뢗튙\uf59b\uf09d풟톡麣蚥쒧쎩쮫욭쒯銱쾳蚵얷骹\ud8bb\udfbd늿꧁\ue4c3뷅劉량쇋쓍", num), new object[]
						{
							this.ᜣ.\u171D[0],
							this.ᜣ.\u171D[1]
						});
						num2 = 126;
						continue;
					case 232:
						if (sprᜃ.ᜇ() != TiffTag.DOTRANGE)
						{
							num2 = 51;
							continue;
						}
						goto IL_18B3;
					case 233:
						goto IL_12F5;
					case 234:
						goto IL_0F7D;
					case 235:
						if (this.ᜣ.ᜐ == -1)
						{
							num2 = 129;
							continue;
						}
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ﾃ뚅\uf587螉蚋", num), new object[] { this.ᜣ.ᜐ });
						num2 = 262;
						continue;
					case 236:
						num2 = 232;
						continue;
					case 237:
					{
						if (num14 >= this.ᜣ.\u171E)
						{
							num2 = 173;
							continue;
						}
						ExtraSample extraSample = this.ᜣ.ᜟ[(int)num14];
						num2 = 100;
						continue;
					}
					case 238:
						num2 = 150;
						continue;
					case 239:
					{
						if (this.ᜣ.ᜋ < (Photometric)sprὋ.\u1716.Length)
						{
							num2 = 98;
							continue;
						}
						Photometric photometric = this.ᜣ.ᜋ;
						num2 = 0;
						continue;
					}
					case 240:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃꚅ\uda87\uef89ﾋ\ue18dﲏ\ue791\ue093ﾕ\uf797\uf499ꚛ뺝\udb9f銡麣\ue1a5햧蚩貫햭膯袱\uf3b3쮵", num), new object[]
						{
							this.ᜣ.\u1715,
							this.ᜣ.\u1716
						});
						num2 = 113;
						continue;
					case 241:
					{
						int num11;
						int num12;
						if (num12 >= num11)
						{
							num2 = 29;
							continue;
						}
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃꚅꢇ\uf189벋ꊍꖏ\uef91꺓뚕\ue397ꮙ낛ꮝ\udd9f芡\udfa3钥蒧龩톫躭쮯膱颳莵얷랹뚻", num), new object[]
						{
							num12,
							this.ᜣ.\u171C[0][num12],
							this.ᜣ.\u171C[1][num12],
							this.ᜣ.\u171C[2][num12]
						});
						num12++;
						num2 = 153;
						continue;
					}
					case 242:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃꚅ\ud887\ueb89\ueb8b\ueb8d낏\udc91\ue193ﮕ流ﾙ\uee9b꒝肟\ud9a1钣\udba5薧톩鶫펭붯뢱", num), new object[]
						{
							this.ᜣ.\u171B[0],
							this.ᜣ.\u171B[1]
						});
						num2 = 103;
						continue;
					case 243:
						if (this.\u1712(32))
						{
							num2 = 212;
							continue;
						}
						goto IL_1234;
					case 244:
						num2 = 230;
						continue;
					case 245:
						goto IL_0DE4;
					case 246:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃꚅ\udb87잉\ue58b\ue08d낏솑\uf593ﮕ\ue897\uf699鍊뺝\uf69f쎡좣펥춧邩貫햭肯袱\uf3b3쮵떷낹", num), new object[] { this.ᜣ.\u1713 });
						num2 = 220;
						continue;
					case 247:
						num2 = 142;
						continue;
					case 248:
						num2 = 104;
						continue;
					case 249:
						sprὋ.ᜀ(A_0, PdfNamedAction.b("ﾃ뚅\uf587ꪉꒋ뺍\ue88f\ue991ꖓ겕\ue097\ue799떛鎝ꪟ", num), new object[]
						{
							this.ᜣ.ᜉ,
							this.ᜣ.ᜉ
						});
						num2 = 10;
						continue;
					case 250:
						return;
					case 251:
						if ((this.ᜣ.ᜇ & FileType.PAGE) != (FileType)0)
						{
							num2 = 64;
							continue;
						}
						goto IL_178C;
					case 252:
						if (this.\u1712(26))
						{
							num2 = 163;
							continue;
						}
						goto IL_152A;
					case 253:
						goto IL_04A4;
					case 254:
						if (sprᜃ.ᜇ() != TiffTag.HALFTONEHINTS)
						{
							num2 = 41;
							continue;
						}
						goto IL_18B3;
					case 255:
						goto IL_125D;
					case 256:
						goto IL_2A61;
					case 257:
						if (array6 != null)
						{
							num2 = 53;
							continue;
						}
						goto IL_157E;
					case 258:
						goto IL_1681;
					case 259:
						goto IL_0DE4;
					case 260:
						if (sprᜃ.ᜇ() != TiffTag.YCBCRSUBSAMPLING)
						{
							num2 = 236;
							continue;
						}
						goto IL_18B3;
					case 261:
						goto IL_18E1;
					case 262:
						goto IL_1C29;
					}
					break;
					IL_04A4:
					num2 = 241;
					continue;
					IL_069C:
					sprὋ.ᜀ(A_0, PdfNamedAction.b("覃貅", num), new object[0]);
					num2 = 4;
					continue;
					IL_07F0:
					num2 = 198;
					continue;
					IL_081A:
					num2 = 137;
					continue;
					IL_0843:
					text2 = PdfNamedAction.b("ꢃꚅ", num);
					num14 += 1;
					num2 = 233;
					continue;
					IL_08C7:
					num2 = 193;
					continue;
					IL_08F1:
					num2 = 27;
					continue;
					IL_0AED:
					num2 = 130;
					continue;
					IL_0BEA:
					num2 = 139;
					continue;
					IL_0DE4:
					num2 = 180;
					continue;
					IL_0E0A:
					num2 = 102;
					continue;
					IL_0F2B:
					num2 = 82;
					continue;
					IL_0F7D:
					num2 = 32;
					continue;
					IL_114C:
					num2 = 169;
					continue;
					IL_11E0:
					num2 = 115;
					continue;
					IL_120A:
					num2 = 252;
					continue;
					IL_1234:
					num2 = 195;
					continue;
					IL_125D:
					num2 = 56;
					continue;
					IL_12F5:
					num2 = 237;
					continue;
					IL_152A:
					num2 = 174;
					continue;
					IL_157E:
					num15++;
					num2 = 245;
					continue;
					IL_15C9:
					num2 = 8;
					continue;
					IL_1656:
					sprὋ.ᜀ(A_0, PdfNamedAction.b("覃貅", num), new object[0]);
					num2 = 48;
					continue;
					IL_1681:
					num2 = 101;
					continue;
					IL_16D7:
					sprὋ.ᜀ(A_0, PdfNamedAction.b("ꒃ꺅\uf387몉\uf18b꺍궏늑꒓\uee95\ue397ꮙꚛ\ue69d\udd9f计ꦣ겥", num), new object[]
					{
						this.ᜣ.ᜇ,
						this.ᜣ.ᜇ
					});
					num2 = 151;
					continue;
					IL_1762:
					num2 = 7;
					continue;
					IL_178C:
					num2 = 183;
					continue;
					IL_17BB:
					num2 = 9;
					continue;
					IL_18B3:
					num2 = 141;
					continue;
					IL_18E1:
					num2 = 211;
					continue;
					IL_1962:
					array2 = new byte[sprὋ.ᜀ(sprᜃ.ᜆ()) * num7];
					array6 = this.ᜃ(tiffTag);
					num2 = 257;
					continue;
					IL_19A6:
					num2 = 222;
					continue;
					IL_19BF:
					num2 = 16;
					continue;
					IL_19D0:
					sprὋ.ᜀ(A_0, PdfNamedAction.b("覃貅", num), new object[0]);
					num2 = 36;
					continue;
					IL_1A52:
					num2 = 58;
					continue;
					IL_1A7C:
					num2 = 87;
					continue;
					IL_1BFA:
					num2 = 251;
					continue;
					IL_1C29:
					num2 = 67;
					continue;
					IL_1CD6:
					num7 = 1;
					num2 = 188;
					continue;
					IL_1F03:
					num2 = 81;
					continue;
					IL_1FD1:
					num2 = 133;
					continue;
					IL_2162:
					num2 = 70;
					continue;
					IL_23CD:
					num2 = 189;
					continue;
					IL_24B5:
					num2 = 28;
					continue;
					IL_24DB:
					num2 = 243;
					continue;
					IL_2505:
					num2 = 12;
					continue;
					IL_2534:
					num16 = this.\u1719();
					num15 = 0;
					num2 = 259;
					continue;
					IL_260F:
					num2 = 24;
					continue;
					IL_2728:
					num2 = 14;
					continue;
					IL_28BD:
					num2 = 76;
					continue;
					IL_2A61:
					num2 = 157;
				}
			}
			return;
		}
	}

	// Token: 0x06001806 RID: 6150 RVA: 0x0012D7F4 File Offset: 0x0012C7F4
	public bool ᜈ(byte[] A_0, int A_1)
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
		return this.ᜀ(A_0, 0, A_1, 0);
	}

	// Token: 0x06001807 RID: 6151 RVA: 0x0012D83C File Offset: 0x0012C83C
	public bool ᜀ(byte[] A_0, int A_1, short A_2)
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
		return this.ᜀ(A_0, 0, A_1, A_2);
	}

	// Token: 0x06001808 RID: 6152 RVA: 0x0012D884 File Offset: 0x0012C884
	public bool ᜀ(byte[] A_0, int A_1, int A_2, short A_3)
	{
		int num = 4;
		for (;;)
		{
			if (true)
			{
			}
			switch (num)
			{
			case 0:
				return false;
			case 1:
			{
				bool flag;
				if (flag)
				{
					num = 6;
					continue;
				}
				return flag;
			}
			case 2:
			{
				bool flag;
				return flag;
			}
			case 3:
			{
				bool flag;
				if (flag)
				{
					num = 5;
					continue;
				}
				return flag;
			}
			case 5:
				this.ᜁ(A_0, A_1, this.ᜩ);
				goto IL_00D9;
			case 6:
			{
				bool flag = this.ᜨ.ᜄ(A_0, A_1, this.ᜩ, A_3);
				this.ᜤ = A_2 + 1;
				num = 3;
				continue;
			}
			}
			if (this.ᜃ(false))
			{
				bool flag = this.ᜀ(A_2, A_3);
				num = 1;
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
				num = 0;
				continue;
			}
			IL_00D9:
			num = 2;
		}
		return false;
	}

	// Token: 0x06001809 RID: 6153 RVA: 0x0012D978 File Offset: 0x0012C978
	public bool ᜉ(byte[] A_0, int A_1)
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
		return this.ᜁ(A_0, 0, A_1, 0);
	}

	// Token: 0x0600180A RID: 6154 RVA: 0x0012D9C0 File Offset: 0x0012C9C0
	public bool ᜁ(byte[] A_0, int A_1, short A_2)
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
		return this.ᜁ(A_0, 0, A_1, A_2);
	}

	// Token: 0x0600180B RID: 6155 RVA: 0x0012DA08 File Offset: 0x0012CA08
	public bool ᜁ(byte[] A_0, int A_1, int A_2, short A_3)
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			int num2 = 10;
			for (;;)
			{
				int num3;
				bool flag;
				switch (num2)
				{
				case 0:
					num2 = 23;
					continue;
				case 1:
					if (!this.ᜨ.ᜄ(A_2 - this.ᜤ))
					{
						num2 = 31;
						continue;
					}
					this.ᜤ = A_2;
					num2 = 11;
					continue;
				case 2:
					num2 = 17;
					continue;
				case 3:
					num3 = (int)A_3 * this.ᜣ.ᜠ + A_2 / this.ᜣ.ᜐ;
					num2 = 50;
					continue;
				case 4:
					num2 = 45;
					continue;
				case 5:
					if (A_2 != this.ᜤ)
					{
						num2 = 0;
						continue;
					}
					goto IL_06C6;
				case 6:
					goto IL_068B;
				case 7:
					if (!this.ᜨ.ᜀ(A_3))
					{
						num2 = 21;
						continue;
					}
					this.ᜡ |= TiffFlags.POSTENCODE;
					num2 = 12;
					continue;
				case 8:
					if (num3 != this.ᜥ)
					{
						num2 = 47;
						continue;
					}
					goto IL_0387;
				case 9:
					if (flag)
					{
						num2 = 32;
						continue;
					}
					goto IL_0406;
				case 11:
					goto IL_02D2;
				case 12:
					goto IL_0387;
				case 13:
					return false;
				case 14:
					goto IL_0382;
				case 15:
					if (this.ᜣ.\u1718 == PlanarConfig.SEPARATE)
					{
						num2 = 18;
						continue;
					}
					num2 = 33;
					continue;
				case 16:
					goto IL_032C;
				case 17:
					if (!this.ᜀ(1))
					{
						num2 = 38;
						continue;
					}
					goto IL_0633;
				case 18:
					num2 = 49;
					continue;
				case 19:
					goto IL_062E;
				case 20:
					if (A_2 >= this.ᜣ.ᜂ)
					{
						num2 = 4;
						continue;
					}
					goto IL_0331;
				case 21:
					return false;
				case 22:
					this.ᜣ.ᜣ[num3] = 0U;
					this.\u1739 = 0U;
					num2 = 36;
					continue;
				case 23:
					if (A_2 < this.ᜤ)
					{
						num2 = 41;
						continue;
					}
					goto IL_05C7;
				case 24:
					if ((this.ᜡ & TiffFlags.CODERSETUP) != TiffFlags.CODERSETUP)
					{
						num2 = 40;
						continue;
					}
					goto IL_068B;
				case 25:
					if (!this.\u1712())
					{
						num2 = 13;
						continue;
					}
					this.ᜥ = num3;
					num2 = 46;
					continue;
				case 26:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0382;
					default:
						goto IL_0597;
					}
					break;
				case 27:
					if (!this.ᜨ.ᜋ())
					{
						num2 = 26;
						continue;
					}
					this.ᜡ |= TiffFlags.CODERSETUP;
					num2 = 6;
					continue;
				case 28:
					num2 = 9;
					continue;
				case 29:
					goto IL_0331;
				case 30:
					goto IL_05C7;
				case 31:
					goto IL_05F7;
				case 32:
					this.ᜣ.ᜠ = sprὋ.ᜀ(this.ᜣ.ᜂ, this.ᜣ.ᜐ);
					num2 = 37;
					continue;
				case 33:
					if (this.ᜣ.ᜐ != -1)
					{
						num2 = 14;
						continue;
					}
					num3 = 0;
					num2 = 35;
					continue;
				case 34:
					goto IL_03D6;
				case 35:
					goto IL_03D6;
				case 36:
					goto IL_065C;
				case 37:
					goto IL_0406;
				case 38:
					return false;
				case 39:
					if (this.ᜣ.ᜣ[num3] > 0U)
					{
						num2 = 22;
						continue;
					}
					goto IL_065C;
				case 40:
					num2 = 27;
					continue;
				case 41:
					this.ᜤ = num3 % this.ᜣ.ᜠ * this.ᜣ.ᜐ;
					this.ᜬ = 0;
					num2 = 30;
					continue;
				case 42:
					if (this.ᜣ.ᜐ != -1)
					{
						num2 = 3;
						continue;
					}
					num3 = 0;
					num2 = 34;
					continue;
				case 43:
					goto IL_03D6;
				case 44:
					if (num3 >= this.ᜣ.ᜡ)
					{
						num2 = 2;
						continue;
					}
					goto IL_0633;
				case 45:
					if (this.ᜣ.\u1718 == PlanarConfig.SEPARATE)
					{
						num2 = 19;
						continue;
					}
					this.ᜣ.ᜂ = A_2 + 1;
					flag = true;
					num2 = 29;
					continue;
				case 46:
					if (num3 >= this.ᜣ.ᜠ)
					{
						num2 = 28;
						continue;
					}
					goto IL_0406;
				case 47:
					num2 = 25;
					continue;
				case 48:
					return false;
				case 49:
					if (A_3 >= this.ᜣ.ᜏ)
					{
						num2 = 16;
						continue;
					}
					num2 = 42;
					continue;
				case 50:
					goto IL_03D6;
				}
				if (!this.ᜁ(PdfNamedAction.b("욐\ue192ﲔ\ue396ﲘ좚ﺜﺞ쾠쾢첤즦첨", num)))
				{
					num2 = 48;
					continue;
				}
				this.ᜀ();
				flag = false;
				num2 = 20;
				continue;
				IL_0331:
				num2 = 15;
				continue;
				IL_0382:
				num3 = A_2 / this.ᜣ.ᜐ;
				num2 = 43;
				continue;
				IL_0387:
				num2 = 5;
				continue;
				IL_03D6:
				num2 = 44;
				continue;
				IL_0406:
				this.ᜤ = num3 % this.ᜣ.ᜠ * this.ᜣ.ᜐ;
				num2 = 24;
				continue;
				IL_05C7:
				num2 = 1;
				continue;
				IL_0633:
				num2 = 8;
				continue;
				IL_065C:
				num2 = 7;
				continue;
				IL_068B:
				this.ᜭ = 0;
				this.ᜬ = 0;
				num2 = 39;
			}
			return false;
			IL_02D2:
			goto IL_06C6;
			IL_032C:
			sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("\uea90ꎒ\ue894궖릘좚ﲜ\uf29e토쾢삤螦욨\udeaa\ud9ac辮\udeb0햲閴얶\ud8b8햺\udabc\udabe\uedc0\ue3c2\ua8c4ꛆ뇈\uebca뛌ﻎ곐", num), new object[]
			{
				A_3,
				this.ᜣ.ᜏ
			});
			return false;
			IL_0597:
			if (false)
			{
			}
			return false;
			IL_05F7:
			if (true)
			{
			}
			return false;
			IL_062E:
			sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("튐\uf292ﮔ랖\uf798\uf49a\ue99c뾞슠쮢쒤즦캨캪趬趮\uf8b0\udeb2풴킶\udcb8\uf7ba\ud8bc톾ꛀ럂귄\ue5c6\ue9c8볊ꗌ\uaace뿐\uf3d2ꃔꓖ냘뗚뫜\uffde鋠蛢闤蛦鯨諪駬諮퇰菲駴零韸黺軼", num), new object[0]);
			return false;
			IL_06C6:
			this.ᜁ(A_0, A_1, this.ᜩ);
			bool flag2 = this.ᜨ.ᜁ(A_0, A_1, this.ᜩ, A_3);
			this.ᜤ = A_2 + 1;
			return flag2;
		}
		}
	}

	// Token: 0x0600180C RID: 6156 RVA: 0x0012E10C File Offset: 0x0012D10C
	public bool ᜀ(int A_0, int A_1, int[] A_2)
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
		return this.ᜀ(A_0, A_1, A_2, false);
	}

	// Token: 0x0600180D RID: 6157 RVA: 0x0012E154 File Offset: 0x0012D154
	public bool ᜀ(int A_0, int A_1, int[] A_2, bool A_3)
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
		return this.ᜀ(A_0, A_1, A_2, Orientation.BOTLEFT, A_3);
	}

	// Token: 0x0600180E RID: 6158 RVA: 0x0012E19C File Offset: 0x0012D19C
	public bool ᜀ(int A_0, int A_1, int[] A_2, Orientation A_3)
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
		return this.ᜀ(A_0, A_1, A_2, A_3, false);
	}

	// Token: 0x0600180F RID: 6159 RVA: 0x0012E1E4 File Offset: 0x0012D1E4
	public bool ᜀ(int A_0, int A_1, int[] A_2, Orientation A_3, bool A_4)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				if (true)
				{
				}
				sprᲕ sprᲕ;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					IL_0084:
					string text;
					sprᲕ = sprᲕ.ᜀ(this, A_4, out text);
					num2 = 1;
					break;
				}
				default:
					if (false)
					{
					}
					flag = false;
					num2 = 0;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						string text;
						if (this.ᜀ(out text))
						{
							num2 = 3;
							continue;
						}
						sprὋ.ᜁ(this, this.ᜮ, this.ᜏ(), PdfNamedAction.b("女뒃ﮅ", num), new object[] { text });
						flag = false;
						num2 = 5;
						continue;
					}
					case 1:
						if (sprᲕ != null)
						{
							num2 = 4;
							continue;
						}
						return flag;
					case 2:
						return flag;
					case 3:
						goto IL_0084;
					case 4:
						sprᲕ.ᜀ(A_3);
						flag = sprᲕ.ᜀ(A_2, (A_1 - sprᲕ.ᜎ()) * A_0, A_0, sprᲕ.ᜎ());
						num2 = 2;
						continue;
					case 5:
						return flag;
					}
					break;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x06001810 RID: 6160 RVA: 0x0012E30C File Offset: 0x0012D30C
	public bool ᜀ(int A_0, int[] A_1)
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			sprᲕ sprᲕ;
			string text;
			int num4;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					goto IL_00F0;
				case 1:
					if (sprᲕ != null)
					{
						num2 = 8;
						continue;
					}
					return true;
				case 2:
					goto IL_0070;
				case 4:
					if (A_0 + num3 > sprᲕ.ᜎ())
					{
						num2 = 10;
						continue;
					}
					goto IL_00F5;
				case 5:
					if (this.ᜀ(out text))
					{
						num2 = 6;
						continue;
					}
					goto IL_01E3;
				case 6:
					sprᲕ = sprᲕ.ᜀ(this, false, out text);
					num2 = 1;
					continue;
				case 7:
					goto IL_0089;
				case 8:
					sprᲕ.\u171B = A_0;
					sprᲕ.\u171C = 0;
					num4 = num3;
					goto IL_014D;
				case 9:
					if (A_0 % num3 != 0)
					{
						num2 = 0;
						continue;
					}
					num2 = 5;
					continue;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_014D;
					default:
						if (false)
						{
						}
						num4 = sprᲕ.ᜎ() - A_0;
						num2 = 7;
						continue;
					}
					break;
				}
				if (this.ᜧ())
				{
					num2 = 2;
					continue;
				}
				sprᨌ[] array = this.ᜄ(TiffTag.ROWSPERSTRIP);
				num3 = array[0].ᜋ();
				num2 = 9;
				continue;
				IL_014D:
				num2 = 4;
			}
			IL_0070:
			sprὋ.ᜁ(this, this.ᜮ, this.ᜏ(), PdfNamedAction.b("튐\uf292ﮔ낖\ued98뮚\ue89c\uec9e쒠莢\uf7a4슦좨쾪ﾬ\ue8ae\uf3b0\uf2b2\ue6b4쎶쮸튺춼鞾\ue8c0\ue3c2닄껆뷈ꏊ\uedcc믎룐뿒냔돖律뷚드돞蓠췢", num), new object[0]);
			return false;
			IL_0089:
			goto IL_00F5;
			IL_00F0:
			sprὋ.ᜁ(this, this.ᜮ, this.ᜏ(), PdfNamedAction.b("쎐ﲒ\ue294랖\ue998漢\uee9c\uec9e쒠잢薤펦욨讪ﾬ쪮킰ힲ\ue7b4\uf0b6\ufbb8諸\ueebc쮾돀ꫂ뗄\uefc6\ue0c8\uebcaꃌ뫎ꋐ\ua7d2\uf5d4뗖볘ﯚ믜뛞鏠郢釤쟦胨藪췬軮퇰胲致藶郸诺폼", num), new object[0]);
			return false;
			IL_00F5:
			if (true)
			{
			}
			return sprᲕ.ᜀ(A_1, 0, sprᲕ.\u1714(), num4);
			IL_01E3:
			sprὋ.ᜁ(this, this.ᜮ, this.ᜏ(), PdfNamedAction.b("\uea90ꎒ\ue894", num), new object[] { text });
			return false;
		}
		}
	}

	// Token: 0x06001811 RID: 6161 RVA: 0x0012E52C File Offset: 0x0012D52C
	public bool ᜁ(int A_0, int A_1, int[] A_2)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			string text;
			for (;;)
			{
				int num3;
				int num4;
				sprᲕ sprᲕ;
				int num5;
				int num6;
				bool flag;
				int num8;
				switch (num2)
				{
				case 0:
					num2 = 28;
					continue;
				case 1:
					goto IL_0225;
				case 2:
					if (this.ᜀ(out text))
					{
						num2 = 22;
						continue;
					}
					goto IL_02B6;
				case 3:
					goto IL_0114;
				case 4:
					goto IL_03A8;
				case 5:
					IL_0020:
					break;
				case 6:
					if (A_0 % num3 == 0)
					{
						num2 = 27;
						continue;
					}
					goto IL_028E;
				case 7:
					if (A_1 + num4 > sprᲕ.ᜎ())
					{
						num2 = 17;
						continue;
					}
					num5 = num4;
					num2 = 21;
					continue;
				case 8:
					if (A_0 + num3 > sprᲕ.\u1714())
					{
						num2 = 29;
						continue;
					}
					if (true)
					{
					}
					num6 = num3;
					num2 = 24;
					continue;
				case 9:
					return flag;
				case 10:
				{
					int num7 = num5;
					num2 = 1;
					continue;
				}
				case 11:
					if (num8 >= num5)
					{
						num2 = 10;
						continue;
					}
					Buffer.BlockCopy(A_2, (num5 - num8 - 1) * num6 * 4, A_2, (num4 - num8 - 1) * num3 * 4, num6 * 4);
					Array.Clear(A_2, (num4 - num8 - 1) * num3 + num6, num3 - num6);
					num8++;
					num2 = 16;
					continue;
				case 12:
					if (A_1 % num4 != 0)
					{
						num2 = 18;
						continue;
					}
					sprᲕ = sprᲕ.ᜀ(this, false, out text);
					num2 = 2;
					continue;
				case 13:
					if (sprᲕ == null)
					{
						num2 = 19;
						continue;
					}
					num2 = 7;
					continue;
				case 14:
					goto IL_00BB;
				case 15:
					return flag;
				case 16:
					goto IL_0114;
				case 17:
					num5 = sprᲕ.ᜎ() - A_1;
					num2 = 26;
					continue;
				case 18:
					goto IL_0157;
				case 19:
					goto IL_020E;
				case 20:
					goto IL_0225;
				case 21:
					goto IL_01A7;
				case 22:
					num2 = 13;
					continue;
				case 23:
				{
					int num7;
					if (num7 >= num4)
					{
						num2 = 15;
						continue;
					}
					Array.Clear(A_2, (num4 - num7 - 1) * num3, num3);
					num7++;
					num2 = 20;
					continue;
				}
				case 24:
					goto IL_03A8;
				case 25:
					if (num6 == num3)
					{
						num2 = 0;
						continue;
					}
					goto IL_035D;
				case 26:
					goto IL_01A7;
				case 27:
					num2 = 12;
					continue;
				case 28:
					if (num5 == num4)
					{
						num2 = 9;
						continue;
					}
					goto IL_035D;
				case 29:
					num6 = sprᲕ.\u1714() - A_0;
					num2 = 4;
					continue;
				}
				if (!this.ᜧ())
				{
					num2 = 14;
					continue;
				}
				sprᨌ[] array = this.ᜄ(TiffTag.TILEWIDTH);
				num3 = array[0].ᜋ();
				array = this.ᜄ(TiffTag.TILELENGTH);
				num4 = array[0].ᜋ();
				num2 = 6;
				continue;
				IL_01A7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0020;
				default:
					if (false)
					{
					}
					num2 = 8;
					continue;
				}
				IL_0114:
				num2 = 11;
				continue;
				IL_0225:
				num2 = 23;
				continue;
				IL_035D:
				num8 = 0;
				num2 = 3;
				continue;
				IL_03A8:
				sprᲕ.\u171B = A_1;
				sprᲕ.\u171C = A_0;
				flag = sprᲕ.ᜀ(A_2, 0, num6, num5);
				num2 = 25;
			}
			IL_00BB:
			sprὋ.ᜁ(this, this.ᜮ, this.ᜏ(), PdfNamedAction.b("얅\ue987\ue489ꮋ揄낏\ue791\ue793\uf395뢗좙鍊ﾝ쒟\uf0a1\ue3a3\ue4a5\ue9a7ﺩ얫슭햯骱鶳隵쾷펹좻횽\ue0bf뇁냃듅ꇇ뫉볋ꯍ듏\uf2d1닓뿕듗뿙\uf2db", num), new object[0]);
			return false;
			IL_0157:
			goto IL_028E;
			IL_020E:
			goto IL_02B6;
			IL_028E:
			sprὋ.ᜁ(this, this.ᜮ, this.ᜏ(), PdfNamedAction.b("풅\ue787ﶉꎋ\ued8dﾏﺑ뒓\ue695聯\ue999\uef9bﮝ쒟芡킣즥袧\uf8a9즫쾭풯\ue0b1\uf3b3\uf4b5醴\ueeb9햻튽ꖿ\ueac1\uedc3\ue6c5ꗇ뿉뿋뫍\uf0cf냑뇓\uf6d5곗뗙곛닝藟蓡郣웥诧藩黫胭闯胱퓳駵黷\udaf9鷻\udefd瓿欁栃挅☇", num), new object[0]);
			return false;
			IL_02B6:
			sprὋ.ᜁ(this, this.ᜮ, this.ᜏ(), PdfNamedAction.b("ﶅ뢇\uf789", num), new object[] { text });
			return false;
		}
		}
	}

	// Token: 0x06001812 RID: 6162 RVA: 0x0012E97C File Offset: 0x0012D97C
	public bool ᜀ(out string A_0)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			Photometric photometric;
			int num5;
			InkSet inkSet;
			for (;;)
			{
				for (;;)
				{
					A_0 = null;
					int num2 = 34;
					for (;;)
					{
						Photometric photometric2;
						sprᨌ[] array;
						switch (num2)
						{
						case 0:
						{
							int num3;
							switch (num3)
							{
							case 1:
								photometric = Photometric.MINISBLACK;
								num2 = 1;
								continue;
							case 2:
								goto IL_0542;
							case 3:
								photometric = Photometric.RGB;
								num2 = 16;
								continue;
							default:
								num2 = 10;
								continue;
							}
							break;
						}
						case 1:
							goto IL_04A4;
						case 2:
							goto IL_0291;
						case 3:
							if (this.ᜣ.ᜏ != 1)
							{
								num2 = 33;
								continue;
							}
							return true;
						case 4:
						{
							short num4;
							switch (num4)
							{
							case 1:
							case 2:
							case 4:
								goto IL_038F;
							case 3:
								goto IL_057A;
							default:
								num2 = 11;
								continue;
							}
							break;
						}
						case 5:
							if (num5 < 3)
							{
								num2 = 6;
								continue;
							}
							return true;
						case 6:
							goto IL_0735;
						case 7:
						{
							int num3 = num5;
							num2 = 0;
							continue;
						}
						case 8:
							goto IL_0221;
						case 9:
							goto IL_04FB;
						case 10:
							num2 = 37;
							continue;
						case 11:
							num2 = 25;
							continue;
						case 12:
							switch (photometric2)
							{
							case Photometric.MINISWHITE:
							case Photometric.MINISBLACK:
							case Photometric.PALETTE:
								num2 = 27;
								continue;
							case Photometric.RGB:
								num2 = 5;
								continue;
							case Photometric.MASK:
							case (Photometric)7:
								goto IL_0309;
							case Photometric.SEPARATED:
								array = this.ᜄ(TiffTag.INKSET);
								inkSet = (InkSet)array[0].ᜂ();
								num2 = 21;
								continue;
							case Photometric.YCBCR:
							case Photometric.CIELAB:
								return true;
							default:
								num2 = 13;
								continue;
							}
							break;
						case 13:
							num2 = 28;
							continue;
						case 14:
							if (this.ᜣ.ᜊ != Compression.SGILOG)
							{
								num2 = 35;
								continue;
							}
							goto IL_0268;
						case 15:
							goto IL_0304;
						case 16:
							goto IL_04A4;
						case 17:
							goto IL_00ED;
						case 18:
							if (array == null)
							{
								if (true)
								{
								}
								num2 = 7;
								continue;
							}
							photometric = (Photometric)array[0].ᜍ();
							num2 = 22;
							continue;
						case 19:
							num2 = 40;
							continue;
						case 20:
							if (this.ᜣ.ᜊ != Compression.SGILOG24)
							{
								num2 = 15;
								continue;
							}
							goto IL_0268;
						case 21:
							if (inkSet != InkSet.CMYK)
							{
								num2 = 29;
								continue;
							}
							num2 = 26;
							continue;
						case 22:
							goto IL_04A4;
						case 23:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num2 = 3;
								continue;
							}
							break;
						case 24:
							if (this.ᜣ.\u1718 != PlanarConfig.CONTIG)
							{
								num2 = 2;
								continue;
							}
							return true;
						case 25:
						{
							short num4;
							if (num4 != 8)
							{
								num2 = 19;
								continue;
							}
							goto IL_038F;
						}
						case 26:
							if (this.ᜣ.ᜏ < 4)
							{
								num2 = 36;
								continue;
							}
							return true;
						case 27:
							if (this.ᜣ.\u1718 == PlanarConfig.CONTIG)
							{
								num2 = 23;
								continue;
							}
							return true;
						case 28:
							switch (photometric2)
							{
							case Photometric.LOGL:
								num2 = 30;
								continue;
							case Photometric.LOGLUV:
								num2 = 14;
								continue;
							default:
								num2 = 39;
								continue;
							}
							break;
						case 29:
							goto IL_06CE;
						case 30:
							if (this.ᜣ.ᜊ != Compression.SGILOG)
							{
								num2 = 31;
								continue;
							}
							return true;
						case 31:
							goto IL_07E1;
						case 32:
							goto IL_02BF;
						case 33:
							num2 = 38;
							continue;
						case 34:
						{
							if (!this.\u173E)
							{
								num2 = 17;
								continue;
							}
							short num4 = this.ᜣ.ᜈ;
							num2 = 4;
							continue;
						}
						case 35:
							num2 = 20;
							continue;
						case 36:
							goto IL_011B;
						case 37:
							goto IL_03EC;
						case 38:
							if (this.ᜣ.ᜈ < 8)
							{
								num2 = 32;
								continue;
							}
							return true;
						case 39:
							num2 = 9;
							continue;
						case 40:
						{
							short num4;
							if (num4 != 16)
							{
								num2 = 8;
								continue;
							}
							goto IL_038F;
						}
						}
						break;
						IL_0268:
						num2 = 24;
						continue;
						IL_038F:
						num5 = (int)(this.ᜣ.ᜏ - this.ᜣ.\u171E);
						photometric = Photometric.RGB;
						array = this.ᜃ(TiffTag.PHOTOMETRIC);
						num2 = 18;
						continue;
						IL_04A4:
						photometric2 = photometric;
						num2 = 12;
					}
				}
			}
			IL_00ED:
			A_0 = PdfNamedAction.b("퍿\ued81\uf683\uf485\uf187ꚉ겋ﲍ\uf58f\ue391\ue193\uf395\ueb97\uee99鍊瞧肟송쮣쮥\ud8a7\ud8a9즫\uddad쎯\udbb1\udbb3\ud8b5颷ힹ\ud9bb쪽\ua8bf귁ꃃ\ue6c5ꇇ막\ueccbꃍ뿏ꛑ\uf4d3뗕럗듙뫛럝蟟韡難菥賧", num);
			return false;
			IL_011B:
			A_0 = string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("퍿\ued81\uf683\uf485\uf187ꚉ겋\ued8d\uf18fﲑ뒓\uf895\uf797\uee99벛\uf69d솟첡삣쪥춧誩\udfab쮭삯펱욳ힵ첷\udfb9\ud8bb麽\ua9bf꿁ꗃꇅ귇\ueac9믋ꟍ\ua4cf뫑\uf4d3귕\ue8d7ꟙ\ue1dbꗝ퇟鿡", num), new object[]
			{
				PdfNamedAction.b("퍿\ue381\ue983\uf685\ue487\uef89ﾋꆍ\ue08fﮑ\uec93\uf395\uf497", num),
				this.ᜣ.ᜏ
			});
			return false;
			IL_0221:
			goto IL_057A;
			IL_0291:
			A_0 = string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("퍿\ued81\uf683\uf485\uf187ꚉ겋\ued8d\uf18fﲑ뒓\uf895\uf797\uee99벛\uf69d솟첡삣쪥춧誩\ue0ab솭\ud7afﺱ솳삵颷펹톻\udfbdꞿꟁ럃\ue6c5뿇ꏉ룋ꛍ\uf0cf꧑\ue4d3ꯕ\ue5d7ꇙ\ueddbꏝ", num), new object[]
			{
				PdfNamedAction.b("큿\uee81\ue583\ue885\ue987\uf889\uef8b\ue18dﺏ\uf491ﶓ\uf195\ued97\ue899ﶛ\uea9d즟춡쪣", num),
				this.ᜣ.\u1718
			});
			return false;
			IL_02BF:
			A_0 = string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("퍿\ued81\uf683\uf485\uf187ꚉ겋\ued8d\uf18fﲑ뒓\uf895\uf797\uee99벛\uf69d솟첡삣쪥춧誩쾫솭\udeaf욱\uddb3통춷햹즻춽\ue0bfꛁꗃ닅꧇\ueac9믋ꟍ\ua4cf뫑\uf4d3귕\ue8d7ꟙ\ue1dbꗝ퇟鿡죣웥觧蓩裫컭误샱觳쯵菷짹臻\udefd懿氁怃★䨇按砋納㼏䄑甓笕栗瘙礛⌝嬟ᘡ夣", num), new object[]
			{
				PdfNamedAction.b("큿\uea81\ueb83\uf285\ue787\ue789\ue98b揄\ue28fﮑ\uf793\udf95\uf697\uee99鍊\uec9d킟킡솣튥즧\udea9얫솭\udeaf", num),
				photometric,
				PdfNamedAction.b("퍿\ue381\ue983\uf685\ue487\uef89ﾋꆍ\ue08fﮑ\uec93\uf395\uf497", num),
				this.ᜣ.ᜏ,
				this.ᜣ.ᜈ
			});
			return false;
			IL_0304:
			A_0 = string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("퍿\ued81\uf683\uf485\uf187ꚉ겋슍ﾏ\uf591\ud893\ue395\uee97몙\uf89bﾝ풟쎡蒣쮥\udda7\ud9a9\ud8ab躭\ud8af펱슳펵颷솹費쎽ﶿ링\uf5c3믅\ue8c7ꗉ뻋\ueecdꯏ\ue0d1꧓", num), new object[]
			{
				PdfNamedAction.b("썿\ued81\ue983\uf685慎\uef89ﾋﶍ憐\ufd91望", num),
				Compression.SGILOG,
				Compression.SGILOG24
			});
			return false;
			IL_0309:
			A_0 = string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("퍿\ued81\uf683\uf485\uf187ꚉ겋\ued8d\uf18fﲑ뒓\uf895\uf797\uee99벛\uf69d솟첡삣쪥춧誩얫쎭톯햱톳隵쾷펹좻횽\ue0bf링\uf4c3믅\uf5c7뇉\ufdcb돍", num), new object[]
			{
				PdfNamedAction.b("큿\uea81\ueb83\uf285\ue787\ue789\ue98b揄\ue28fﮑ\uf793\udf95\uf697\uee99鍊\uec9d킟킡솣튥즧\udea9얫솭\udeaf", num),
				photometric
			});
			return false;
			IL_03EC:
			goto IL_0542;
			IL_04FB:
			goto IL_0309;
			IL_0542:
			A_0 = string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("쵿\ueb81\uf783\uf585\ue187\ue489\ueb8b꺍ﺏ\uf791\uf193\uf295ﶗﺙ벛\ue59d邟\udfa1蒣튥즧충", num), new object[] { PdfNamedAction.b("큿\uea81\ueb83\uf285\ue787\ue789\ue98b揄\ue28fﮑ\uf793\udf95\uf697\uee99鍊\uec9d킟킡솣튥즧\udea9얫솭\udeaf", num) });
			return false;
			IL_057A:
			A_0 = string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("퍿\ued81\uf683\uf485\uf187ꚉ겋\ued8d\uf18fﲑ뒓\uf895\uf797\uee99벛\uf69d솟첡삣쪥춧誩얫쎭톯햱톳억颷춹햻쪽\ua8bf\ue2c1뿃\uf6c5뗇\ue7c9껋ꟍ\ua4cf\uf2d1ꟓ럕뗗\uaad9냛믝鏟", num), new object[] { this.ᜣ.ᜈ });
			return false;
			IL_06CE:
			A_0 = string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("퍿\ued81\uf683\uf485\uf187ꚉ겋\ued8d\uf18fﲑ뒓\uf895\uf797\uee99벛\uf69d솟첡삣쪥춧誩\udfab쮭삯펱욳ힵ첷\udfb9\ud8bb麽\ua9bf꿁ꗃꇅ귇\ueac9믋ꟍ\ua4cf뫑\uf4d3귕\ue8d7ꟙ\ue1dbꗝ퇟鿡", num), new object[]
			{
				PdfNamedAction.b("쥿\uec81\uef83햅\ued87ﺉ", num),
				inkSet
			});
			return false;
			IL_0735:
			A_0 = string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("퍿\ued81\uf683\uf485\uf187ꚉ겋\ued8d\uf18fﲑ뒓\uf895\uf797\uee99벛\uf69d솟첡삣쪥춧誩ﺫ\ue9ad\uf2af銱\uddb3\udbb5\ud9b7\uddb9\ud9bb麽랿ꯁ냃껅\ue8c7뇉ﳋ돍\uedcf꧑\ue5d3ꯕ", num), new object[]
			{
				PdfNamedAction.b("썿\ued81\ue883\ue985慎ꪉ\uef8b\ue68d\uf18fﲑ望\uf395\uf497\ue999", num),
				num5
			});
			return false;
			IL_07E1:
			A_0 = string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("퍿\ued81\uf683\uf485\uf187ꚉ겋슍ﾏ\uf591\ud893뚕ﲗﮙ\ue89bﾝ肟쾡톣향\udca7誩쒫쾭욯ힱ钳춵袷잹膻얽\uf1bf뿁", num), new object[]
			{
				PdfNamedAction.b("썿\ued81\ue983\uf685慎\uef89ﾋﶍ憐\ufd91望", num),
				Compression.SGILOG
			});
			return false;
		}
		}
	}

	// Token: 0x06001813 RID: 6163 RVA: 0x0012F170 File Offset: 0x0012E170
	public string ᜏ()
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
		return this.ᜟ;
	}

	// Token: 0x06001814 RID: 6164 RVA: 0x0012F1B4 File Offset: 0x0012E1B4
	public string ᜄ(string A_0)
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
		string text = this.ᜟ;
		this.ᜟ = A_0;
		return text;
	}

	// Token: 0x06001815 RID: 6165 RVA: 0x0012F200 File Offset: 0x0012E200
	public static void ᜁ(sprὋ A_0, string A_1, string A_2, params object[] A_3)
	{
		spr\u2325 spr_u;
		for (;;)
		{
			spr_u = sprὋ.ᜀ(A_0);
			if (spr_u != null)
			{
				goto IL_0033;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0020;
			}
		}
		IL_0020:
		if (false)
		{
		}
		return;
		IL_0033:
		if (true)
		{
		}
		spr_u.ᜁ(A_0, A_1, A_2, A_3);
		spr_u.ᜁ(A_0, null, A_1, A_2, A_3);
	}

	// Token: 0x06001816 RID: 6166 RVA: 0x0012F260 File Offset: 0x0012E260
	public static void ᜁ(string A_0, string A_1, params object[] A_2)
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
		sprὋ.ᜁ(null, A_0, A_1, A_2);
	}

	// Token: 0x06001817 RID: 6167 RVA: 0x0012F2A4 File Offset: 0x0012E2A4
	public static void ᜁ(sprὋ A_0, object A_1, string A_2, string A_3, params object[] A_4)
	{
		spr\u2325 spr_u;
		for (;;)
		{
			spr_u = sprὋ.ᜀ(A_0);
			if (spr_u == null)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				break;
			}
			goto IL_003B;
		}
		if (false)
		{
		}
		return;
		IL_003B:
		spr_u.ᜁ(A_0, A_2, A_3, A_4);
		spr_u.ᜁ(A_0, A_1, A_2, A_3, A_4);
	}

	// Token: 0x06001818 RID: 6168 RVA: 0x0012F304 File Offset: 0x0012E304
	public static void ᜁ(object A_0, string A_1, string A_2, params object[] A_3)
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
		sprὋ.ᜁ(null, A_0, A_1, A_2, A_3);
	}

	// Token: 0x06001819 RID: 6169 RVA: 0x0012F34C File Offset: 0x0012E34C
	public static void ᜀ(sprὋ A_0, string A_1, string A_2, params object[] A_3)
	{
		spr\u2325 spr_u;
		for (;;)
		{
			spr_u = sprὋ.ᜀ(A_0);
			if (spr_u != null)
			{
				goto IL_003B;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0020;
			}
		}
		IL_0020:
		if (true)
		{
		}
		if (false)
		{
		}
		return;
		IL_003B:
		spr_u.ᜀ(A_0, A_1, A_2, A_3);
		spr_u.ᜀ(A_0, null, A_1, A_2, A_3);
	}

	// Token: 0x0600181A RID: 6170 RVA: 0x0012F3AC File Offset: 0x0012E3AC
	public static void ᜀ(string A_0, string A_1, params object[] A_2)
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
		sprὋ.ᜀ(null, A_0, A_1, A_2);
	}

	// Token: 0x0600181B RID: 6171 RVA: 0x0012F3F0 File Offset: 0x0012E3F0
	public static void ᜀ(sprὋ A_0, object A_1, string A_2, string A_3, params object[] A_4)
	{
		spr\u2325 spr_u;
		for (;;)
		{
			spr_u = sprὋ.ᜀ(A_0);
			if (spr_u != null)
			{
				goto IL_003B;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0020;
			}
		}
		IL_0020:
		if (false)
		{
		}
		if (true)
		{
		}
		return;
		IL_003B:
		spr_u.ᜀ(A_0, A_2, A_3, A_4);
		spr_u.ᜀ(A_0, A_1, A_2, A_3, A_4);
	}

	// Token: 0x0600181C RID: 6172 RVA: 0x0012F450 File Offset: 0x0012E450
	public static void ᜀ(object A_0, string A_1, string A_2, params object[] A_3)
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
		sprὋ.ᜀ(null, A_0, A_1, A_2, A_3);
	}

	// Token: 0x0600181D RID: 6173 RVA: 0x0012F498 File Offset: 0x0012E498
	public static spr\u2325 ᜀ(spr\u2325 A_0)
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
		return sprὋ.ᜁ(A_0);
	}

	// Token: 0x0600181E RID: 6174 RVA: 0x0012F4DC File Offset: 0x0012E4DC
	public static sprὋ.ᜂ ᜀ(sprὋ.ᜂ A_0)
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
		return sprὋ.ᜁ(A_0);
	}

	// Token: 0x0600181F RID: 6175 RVA: 0x0012F520 File Offset: 0x0012E520
	public int ᜁ(byte[] A_0, int A_1, int A_2, int A_3, int A_4, short A_5)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 2;
				continue;
			case 1:
				goto IL_0082;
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
					if (this.ᜀ(A_2, A_3, A_4, A_5))
					{
						goto IL_0084;
					}
					break;
				}
				num = 1;
				continue;
			}
			if (true)
			{
			}
			if (!this.ᜃ(true))
			{
				break;
			}
			num = 0;
		}
		return -1;
		IL_0082:
		return -1;
		IL_0084:
		return this.ᜈ(this.ᜁ(A_2, A_3, A_4, A_5), A_0, A_1, -1);
	}

	// Token: 0x06001820 RID: 6176 RVA: 0x0012F5C8 File Offset: 0x0012E5C8
	public int ᜈ(int A_0, byte[] A_1, int A_2, int A_3)
	{
		int num = 5;
		int num2 = 12;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_3 > this.ᜧ)
				{
					if (true)
					{
					}
					num2 = 5;
					continue;
				}
				goto IL_0067;
			case 1:
				goto IL_00E0;
			case 2:
				goto IL_0067;
			case 3:
				A_3 = this.ᜧ;
				num2 = 2;
				continue;
			case 4:
				if (A_0 >= this.ᜣ.ᜡ)
				{
					num2 = 1;
					continue;
				}
				num2 = 13;
				continue;
			case 5:
				A_3 = this.ᜧ;
				num2 = 6;
				continue;
			case 6:
				goto IL_0067;
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0139;
				default:
					if (false)
					{
					}
					if (this.ᜨ.ᜃ(A_1, A_2, A_3, (short)(A_0 / this.ᜣ.ᜠ)))
					{
						num2 = 10;
						continue;
					}
					return -1;
				}
				break;
			case 8:
				return -1;
			case 9:
				num2 = 7;
				continue;
			case 10:
				goto IL_0139;
			case 11:
				if (this.\u1717(A_0))
				{
					num2 = 9;
					continue;
				}
				return -1;
			case 13:
				if (A_3 == -1)
				{
					num2 = 3;
					continue;
				}
				num2 = 0;
				continue;
			}
			if (!this.ᜃ(true))
			{
				num2 = 8;
				continue;
			}
			num2 = 4;
			continue;
			IL_0067:
			num2 = 11;
		}
		return -1;
		IL_00E0:
		sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("\uf882떄惘뎈ꮊ\ud98c\ue68e\ufd90\uf692떔\uf896\uec98\uef9a붜\uf09e잠莢\ud7a4욦잨첪좬莮醰\udeb2풴쾶馸삺貼슾", num), new object[]
		{
			A_0,
			this.ᜣ.ᜡ
		});
		return -1;
		IL_0139:
		this.ᜁ(A_1, A_2, A_3);
		return A_3;
	}

	// Token: 0x06001821 RID: 6177 RVA: 0x0012F7B8 File Offset: 0x0012E7B8
	public int ᜅ(int A_0, byte[] A_1, int A_2, int A_3)
	{
		int num = 16;
		uint num2;
		int num3;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_011E:
			if (A_3 >= (int)num2)
			{
				goto IL_01AA;
			}
			num3 = 8;
			break;
		case 1:
			goto IL_0029;
		default:
			goto IL_0029;
		}
		for (;;)
		{
			IL_0041:
			switch (num3)
			{
			case 0:
				goto IL_015F;
			case 1:
				goto IL_00FC;
			case 3:
				return -1;
			case 4:
				num3 = 10;
				continue;
			case 5:
				if ((this.ᜡ & TiffFlags.NOREADRAW) == TiffFlags.NOREADRAW)
				{
					num3 = 0;
					continue;
				}
				num2 = this.ᜣ.ᜣ[A_0];
				num3 = 6;
				continue;
			case 6:
				if (A_3 != -1)
				{
					num3 = 4;
					continue;
				}
				goto IL_01AA;
			case 7:
				goto IL_010C;
			case 8:
				num2 = (uint)A_3;
				num3 = 7;
				continue;
			case 9:
				if (A_0 >= this.ᜣ.ᜡ)
				{
					num3 = 1;
					continue;
				}
				num3 = 5;
				continue;
			case 10:
				goto IL_011E;
			}
			if (!this.ᜃ(true))
			{
				num3 = 3;
			}
			else
			{
				num3 = 9;
			}
		}
		return -1;
		IL_00FC:
		sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("\uf58dꂏ\uef91꺓뚕첗\uf399\uf09bﮝ肟춡톣튥袧얩쪫躭슯펱\udab3통\uddb7隹鲻펽ꆿ뫁\ue4c3뷅劉량", num), new object[]
		{
			A_0,
			this.ᜣ.ᜡ
		});
		return -1;
		IL_010C:
		goto IL_01AA;
		IL_015F:
		sprὋ.ᜁ(this.ᜮ, this.ᜟ, PdfNamedAction.b("춍ﾏﾑ\ue493\ue495ﶗ\ue999\uef9b\uf79d쾟첡蒣향쮧슩즫쎭햯銱킳\ud9b5\uddb7즹鲻킽꾿뛁\ue4c3뗅뷇뫉볋ꇍꋏꛑ\uf4d3럕믗맙맛귝鏟싡郣觥죧飩跫駭탯蟱髳闵韷韹賻賽旿焁眃挅氇⨉栋漍搏猑", num), new object[0]);
		return -1;
		IL_0029:
		if (true)
		{
		}
		if (false)
		{
		}
		num3 = 2;
		goto IL_0041;
		IL_01AA:
		return this.ᜀ(A_0, A_1, A_2, (int)num2, PdfNamedAction.b("\udc8d\uf58f\uf391\uf093쒕聯\ued99좛\uf79d첟잡", num));
	}

	// Token: 0x06001822 RID: 6178 RVA: 0x0012F988 File Offset: 0x0012E988
	public int ᜀ(byte[] A_0, int A_1, int A_2, int A_3, short A_4)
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
		return this.ᜀ(A_0, 0, A_1, A_2, A_3, A_4);
	}

	// Token: 0x06001823 RID: 6179 RVA: 0x0012F9D4 File Offset: 0x0012E9D4
	public int ᜀ(byte[] A_0, int A_1, int A_2, int A_3, int A_4, short A_5)
	{
		for (;;)
		{
			if (true)
			{
			}
			if (this.ᜀ(A_2, A_3, A_4, A_5))
			{
				goto IL_0041;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_002F;
			}
		}
		IL_002F:
		if (false)
		{
		}
		return -1;
		IL_0041:
		return this.ᜁ(this.ᜁ(A_2, A_3, A_4, A_5), A_0, A_1, -1);
	}

	// Token: 0x06001824 RID: 6180 RVA: 0x0012FA38 File Offset: 0x0012EA38
	public int ᜃ(int A_0, byte[] A_1, int A_2, int A_3)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			int num2 = 6;
			for (;;)
			{
				int num3;
				int num4;
				int num5;
				int num6;
				switch (num2)
				{
				case 0:
					if (this.ᜣ.ᜐ >= this.ᜣ.ᜂ)
					{
						num2 = 9;
						continue;
					}
					num3 = (this.ᜣ.ᜂ + this.ᜣ.ᜐ - 1) / this.ᜣ.ᜐ;
					num2 = 16;
					continue;
				case 1:
					return -1;
				case 2:
					A_3 = num4;
					num2 = 7;
					continue;
				case 3:
					if (A_3 == -1)
					{
						num2 = 19;
						continue;
					}
					num2 = 21;
					continue;
				case 4:
					goto IL_0116;
				case 5:
					num2 = 11;
					continue;
				case 7:
					goto IL_0116;
				case 8:
					goto IL_02F9;
				case 9:
					num3 = 1;
					num2 = 14;
					continue;
				case 10:
					if (num5 == num3 - 1)
					{
						num2 = 5;
						continue;
					}
					goto IL_00C1;
				case 11:
					if (num6 == 0)
					{
						num2 = 18;
						continue;
					}
					goto IL_02F9;
				case 12:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (A_0 >= this.ᜣ.ᜡ)
						{
							num2 = 13;
							continue;
						}
						num2 = 0;
						continue;
					}
					break;
				case 13:
					goto IL_0184;
				case 14:
					goto IL_02B7;
				case 15:
					num2 = 22;
					continue;
				case 16:
					goto IL_02B7;
				case 17:
					goto IL_0258;
				case 18:
					goto IL_00C1;
				case 19:
					A_3 = num4;
					num2 = 4;
					continue;
				case 20:
					if (this.\u1715(A_0))
					{
						num2 = 15;
						continue;
					}
					goto IL_0326;
				case 21:
					if (A_3 > num4)
					{
						num2 = 2;
						continue;
					}
					goto IL_0116;
				case 22:
					if (this.ᜨ.ᜂ(A_1, A_2, A_3, (short)(A_0 / this.ᜣ.ᜠ)))
					{
						num2 = 17;
						continue;
					}
					goto IL_0326;
				}
				IL_0085:
				if (!this.ᜃ(false))
				{
					num2 = 1;
					continue;
				}
				num2 = 12;
				continue;
				goto IL_0085;
				IL_00C1:
				num6 = this.ᜣ.ᜐ;
				num2 = 8;
				continue;
				IL_0116:
				num2 = 20;
				continue;
				IL_02B7:
				num5 = A_0 % num3;
				num6 = this.ᜣ.ᜂ % this.ᜣ.ᜐ;
				num2 = 10;
				continue;
				IL_02F9:
				num4 = this.\u1716(num6);
				num2 = 3;
			}
			return -1;
			IL_0184:
			sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("ﺄ랆\uf488놊권\udc8e\ue590\ue192ﲔ\ue796릘\uf49a\ue89c\ueb9e膠첢쎤螦\udba8쪪쎬좮풰龲閴\udab6\ud8b8쎺鶼쒾\uf0c0뻂", num), new object[]
			{
				A_0,
				this.ᜣ.ᜡ
			});
			return -1;
			IL_0258:
			this.ᜁ(A_1, A_2, A_3);
			return A_3;
			IL_0326:
			if (true)
			{
			}
			return -1;
		}
		}
	}

	// Token: 0x06001825 RID: 6181 RVA: 0x0012FD74 File Offset: 0x0012ED74
	public int ᜄ(int A_0, byte[] A_1, int A_2, int A_3)
	{
		int num = 2;
		int num2 = 9;
		uint num3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num3 = (uint)A_3;
				num2 = 8;
				continue;
			case 1:
				if (A_3 < (int)num3)
				{
					num2 = 0;
					continue;
				}
				goto IL_020E;
			case 2:
				if ((this.ᜡ & TiffFlags.NOREADRAW) == TiffFlags.NOREADRAW)
				{
					num2 = 10;
					continue;
				}
				goto IL_0085;
			case 3:
				return -1;
			case 4:
				num2 = 1;
				continue;
			case 5:
				if (A_0 >= this.ᜣ.ᜡ)
				{
					num2 = 7;
					continue;
				}
				num2 = 2;
				continue;
			case 6:
				if (num3 <= 0U)
				{
					num2 = 12;
					continue;
				}
				num2 = 11;
				continue;
			case 7:
				goto IL_00E0;
			case 8:
				goto IL_0151;
			case 10:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0085;
				default:
					goto IL_01E0;
				}
				break;
			case 11:
				if (A_3 != -1)
				{
					num2 = 4;
					continue;
				}
				goto IL_020E;
			case 12:
				goto IL_00AD;
			}
			if (true)
			{
			}
			if (!this.ᜃ(false))
			{
				num2 = 3;
				continue;
			}
			num2 = 5;
			continue;
			IL_0085:
			num3 = this.ᜣ.ᜣ[A_0];
			num2 = 6;
		}
		return -1;
		IL_00AD:
		sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("ﭿ늁旅벅ꢇ쎉\ue28b\uf88d\uf18fﺑﶓ\uf295뢗\ue999\ue89b\uec9d즟튡蒣쒥톧\udea9즫躭펯\uddb1솳\ud8b5첷隹鲻춽뒿냁귃뛅\ue8c7뇉\ufdcb돍", num), new object[] { num3, A_0 });
		return -1;
		IL_00E0:
		sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("ﭿ늁旅벅ꢇ\ud989\uf88bﲍ憐\ue291뒓秊\ued97\uee99벛\uf19d욟芡횣장욧충즫芭邯\udfb1햳캵颷솹趻쎽", num), new object[]
		{
			A_0,
			this.ᜣ.ᜡ
		});
		return -1;
		IL_0151:
		goto IL_020E;
		IL_01E0:
		if (false)
		{
		}
		sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("썿\ued81\ue983\uf685慎\uef89ﾋﶍ憐\ufd91望뚕\ueb97蓮\uf49bﮝ춟잡蒣슥잧쾩\udfab躭\udeaf\uddb1삳隵쮷쾹첻캽꾿냁냃\ue6c5꧇꧉꿋ꯍꏏꇑ\uf4d3ꋕ럗龎껛뿝韟싡釣裥诧藩臫黭苯韱蟳藵鷷黹\udcfb髽懿瘁攃", num), new object[0]);
		return -1;
		IL_020E:
		return this.ᜁ(A_0, A_1, A_2, (int)num3, PdfNamedAction.b("퉿\ue781\ue583\ue285\uda87\ueb89ﮋ\udd8d\ue48f\ue091ﶓ\ue695", num));
	}

	// Token: 0x06001826 RID: 6182 RVA: 0x0012FFA8 File Offset: 0x0012EFA8
	public int ᜁ(int A_0, byte[] A_1, int A_2)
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
		return this.ᜇ(A_0, A_1, 0, A_2);
	}

	// Token: 0x06001827 RID: 6183 RVA: 0x0012FFF0 File Offset: 0x0012EFF0
	public int ᜇ(int A_0, byte[] A_1, int A_2, int A_3)
	{
		int num = 15;
		int num2 = 13;
		for (;;)
		{
			short num3;
			switch (num2)
			{
			case 0:
				if (!this.ᜨ.ᜀ(num3))
				{
					num2 = 25;
					continue;
				}
				this.ᜁ(A_1, A_2, A_3);
				num2 = 20;
				continue;
			case 1:
				goto IL_02B9;
			case 2:
				if (!this.ᜀ(1))
				{
					num2 = 10;
					continue;
				}
				goto IL_0210;
			case 3:
				this.\u1739 = 0U;
				num2 = 29;
				continue;
			case 4:
				goto IL_01C1;
			case 5:
				if ((this.ᜡ & TiffFlags.NOBITREV) != TiffFlags.NOBITREV)
				{
					num2 = 16;
					continue;
				}
				goto IL_02B9;
			case 6:
				return -1;
			case 7:
				return -1;
			case 8:
				if (!this.ᜨ.ᜈ())
				{
					num2 = 21;
					continue;
				}
				num2 = 12;
				continue;
			case 9:
				num2 = 31;
				continue;
			case 10:
				return -1;
			case 11:
				goto IL_0390;
			case 12:
				if (!this.ᜀ(this.ᜣ.ᜍ))
				{
					num2 = 18;
					continue;
				}
				goto IL_02B9;
			case 14:
				if ((this.ᜡ & TiffFlags.CODERSETUP) != TiffFlags.CODERSETUP)
				{
					num2 = 26;
					continue;
				}
				goto IL_031A;
			case 15:
				return 0;
			case 16:
				sprὋ.ᜂ(this.ᜪ, this.ᜭ);
				num2 = 1;
				continue;
			case 17:
				return -1;
			case 18:
				num2 = 5;
				continue;
			case 19:
				if (A_0 >= this.ᜣ.ᜡ)
				{
					num2 = 9;
					continue;
				}
				goto IL_0390;
			case 20:
				if (!this.ᜨ.ᜆ(A_1, A_2, A_3, num3))
				{
					num2 = 15;
					continue;
				}
				num2 = 8;
				continue;
			case 21:
				return -1;
			case 22:
				if (!this.ᜨ.ᜋ())
				{
					num2 = 17;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0210;
				default:
					if (false)
					{
					}
					this.ᜡ |= TiffFlags.CODERSETUP;
					num2 = 24;
					continue;
				}
				break;
			case 23:
				num2 = 30;
				continue;
			case 24:
				goto IL_031A;
			case 25:
				return -1;
			case 26:
				num2 = 22;
				continue;
			case 27:
				if (this.ᜭ > 0)
				{
					num2 = 23;
					continue;
				}
				goto IL_044D;
			case 28:
				if (this.ᜣ.ᜣ[A_0] > 0U)
				{
					num2 = 3;
					continue;
				}
				goto IL_00F0;
			case 29:
				goto IL_00F0;
			case 30:
				if (!this.ᜀ(A_0, this.ᜪ, 0, this.ᜭ))
				{
					num2 = 6;
					continue;
				}
				goto IL_044D;
			case 31:
				if (this.ᜣ.\u1718 == PlanarConfig.SEPARATE)
				{
					num2 = 4;
					continue;
				}
				num2 = 2;
				continue;
			}
			if (!this.ᜁ(PdfNamedAction.b("\uda8cﶎ\uf890\ue792\uf094튖\uf798\uf89a\uf29cﮞ쒠잢\uf6a4펦\udba8슪\uddac", num)))
			{
				num2 = 7;
				continue;
			}
			num2 = 19;
			continue;
			IL_00F0:
			this.ᜡ &= ~TiffFlags.POSTENCODE;
			num3 = (short)(A_0 / this.ᜣ.ᜠ);
			if (true)
			{
			}
			num2 = 0;
			continue;
			IL_0210:
			this.ᜣ.ᜠ = sprὋ.ᜀ(this.ᜣ.ᜂ, this.ᜣ.ᜐ);
			num2 = 11;
			continue;
			IL_02B9:
			num2 = 27;
			continue;
			IL_031A:
			this.ᜭ = 0;
			this.ᜬ = 0;
			num2 = 28;
			continue;
			IL_0390:
			this.ᜀ();
			this.ᜥ = A_0;
			this.ᜤ = A_0 % this.ᜣ.ᜠ * this.ᜣ.ᜐ;
			num2 = 14;
		}
		return -1;
		IL_01C1:
		sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("캌\uee8eﾐ뎒ﮔ\uf896\ued98뮚煮\ued9e캠풢薤캦쒨쪪쪬쪮醰톲체鞶쪸쾺쾼횾뇀냂\ue5c4냆ꇈ껊ꏌ\uefceꓐꃒ볔맖뻘ﯚ껜뫞釠苢韤蛦鷨軪췬鿮鷰鋲鯴鋶諸", num), new object[0]);
		return -1;
		IL_044D:
		this.ᜭ = 0;
		this.ᜬ = 0;
		return A_3;
	}

	// Token: 0x06001828 RID: 6184 RVA: 0x0013045C File Offset: 0x0012F45C
	public int ᜂ(int A_0, byte[] A_1, int A_2)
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
		return this.ᜆ(A_0, A_1, 0, A_2);
	}

	// Token: 0x06001829 RID: 6185 RVA: 0x001304A4 File Offset: 0x0012F4A4
	public int ᜆ(int A_0, byte[] A_1, int A_2, int A_3)
	{
		int num = 18;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 9;
				continue;
			case 2:
				if (A_0 >= this.ᜣ.ᜡ)
				{
					num2 = 0;
					continue;
				}
				goto IL_00D1;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A8;
				default:
					if (false)
					{
					}
					this.ᜣ.ᜠ = sprὋ.ᜀ(this.ᜣ.ᜂ, this.ᜣ.ᜐ);
					num2 = 5;
					continue;
				}
				break;
			case 4:
				goto IL_01A5;
			case 5:
				goto IL_0133;
			case 6:
				if (true)
				{
				}
				if (!this.ᜀ(A_0, A_1, A_2, A_3))
				{
					num2 = 10;
					continue;
				}
				return A_3;
			case 7:
				if (A_0 >= this.ᜣ.ᜠ)
				{
					num2 = 3;
					continue;
				}
				goto IL_0133;
			case 8:
				return -1;
			case 9:
				if (this.ᜣ.\u1718 == PlanarConfig.SEPARATE)
				{
					num2 = 4;
					continue;
				}
				num2 = 7;
				continue;
			case 10:
				return -1;
			case 11:
				return -1;
			case 12:
				if (!this.ᜀ(1))
				{
					num2 = 8;
					continue;
				}
				goto IL_00D1;
			}
			if (!this.ᜁ(PdfNamedAction.b("잏\ue091ﶓ\ue295ﶗ좙ﶛ\ue99d\uf39f횡횣쾥\ud8a7", num)))
			{
				num2 = 11;
				continue;
			}
			IL_00A8:
			num2 = 2;
			continue;
			IL_00D1:
			this.ᜥ = A_0;
			this.ᜤ = A_0 % this.ᜣ.ᜠ * this.ᜣ.ᜐ;
			num2 = 6;
			continue;
			IL_0133:
			num2 = 12;
		}
		return -1;
		IL_01A5:
		sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("펏\uf391望뚕\uf697\uf599\ue89b뺝잟킡쮣톥袧쎩솫쾭\ud7afힱ钳풵솷骹쾻쪽늿ꯁ듃뗅\ue8c7뷉\ua4cbꯍ뻏\uf2d1ꇓꗕ뇗듙믛ﻝ鏟蟡铣蟥髧诩飫语탯英飳韵雷鿹迻", num), new object[0]);
		return -1;
	}

	// Token: 0x0600182A RID: 6186 RVA: 0x001306A4 File Offset: 0x0012F6A4
	public int ᜄ(int A_0, byte[] A_1, int A_2)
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
		return this.ᜁ(A_0, A_1, 0, A_2);
	}

	// Token: 0x0600182B RID: 6187 RVA: 0x001306EC File Offset: 0x0012F6EC
	public int ᜁ(int A_0, byte[] A_1, int A_2, int A_3)
	{
		int num = 2;
		int num2 = 7;
		for (;;)
		{
			short num3;
			switch (num2)
			{
			case 0:
				goto IL_0440;
			case 1:
				goto IL_0297;
			case 2:
				if (A_0 >= this.ᜣ.ᜡ)
				{
					num2 = 0;
					continue;
				}
				this.ᜀ();
				this.ᜦ = A_0;
				this.ᜭ = 0;
				this.ᜬ = 0;
				num2 = 12;
				continue;
			case 3:
				if (!this.ᜀ(A_0, this.ᜪ, 0, this.ᜭ))
				{
					num2 = 4;
					continue;
				}
				goto IL_0499;
			case 4:
				return -1;
			case 5:
				goto IL_00DC;
			case 6:
				goto IL_0211;
			case 8:
				num2 = 17;
				continue;
			case 9:
				if (A_3 > this.ᜧ)
				{
					num2 = 22;
					continue;
				}
				goto IL_03D7;
			case 10:
				if (!this.ᜨ.ᜅ(A_1, A_2, A_3, num3))
				{
					num2 = 29;
					continue;
				}
				num2 = 20;
				continue;
			case 11:
				goto IL_03D7;
			case 12:
				if (this.ᜣ.ᜣ[A_0] > 0U)
				{
					num2 = 13;
					continue;
				}
				goto IL_0211;
			case 13:
				this.\u1739 = 0U;
				num2 = 6;
				continue;
			case 14:
				return -1;
			case 15:
				num2 = 3;
				continue;
			case 16:
				if ((this.ᜡ & TiffFlags.NOBITREV) != TiffFlags.NOBITREV)
				{
					num2 = 24;
					continue;
				}
				goto IL_0297;
			case 17:
				if (!this.ᜨ.ᜋ())
				{
					num2 = 26;
					continue;
				}
				this.ᜡ |= TiffFlags.CODERSETUP;
				num2 = 23;
				continue;
			case 18:
				if (!this.ᜨ.ᜀ(num3))
				{
					num2 = 31;
					continue;
				}
				num2 = 25;
				continue;
			case 19:
				if (this.ᜭ > 0)
				{
					num2 = 15;
					continue;
				}
				goto IL_0499;
			case 20:
				if (!this.ᜨ.ᜈ())
				{
					num2 = 14;
					continue;
				}
				num2 = 27;
				continue;
			case 21:
				num2 = 9;
				continue;
			case 22:
				goto IL_010C;
			case 23:
				goto IL_0390;
			case 24:
				sprὋ.ᜂ(this.ᜪ, this.ᜭ);
				num2 = 1;
				continue;
			case 25:
				if (A_3 >= 1)
				{
					num2 = 21;
					continue;
				}
				goto IL_010C;
			case 26:
				return -1;
			case 27:
				if (!this.ᜀ(this.ᜣ.ᜍ))
				{
					num2 = 28;
					continue;
				}
				goto IL_0297;
			case 28:
				num2 = 16;
				continue;
			case 29:
				return 0;
			case 30:
				if ((this.ᜡ & TiffFlags.CODERSETUP) != TiffFlags.CODERSETUP)
				{
					num2 = 8;
					continue;
				}
				goto IL_0390;
			case 31:
				return -1;
			}
			if (this.ᜀ(PdfNamedAction.b("흿\uf081\ued83\uf285\ued87쾉\ue28b\ued8dﾏ\uf691\uf193\uf295첗\uf399\uf09bﮝ", num)))
			{
				num2 = 2;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return -1;
			default:
				if (false)
				{
				}
				num2 = 5;
				continue;
			}
			IL_010C:
			A_3 = this.ᜧ;
			num2 = 11;
			continue;
			IL_0211:
			this.ᜤ = A_0 % sprὋ.ᜀ(this.ᜣ.ᜂ, this.ᜣ.ᜅ) * this.ᜣ.ᜅ;
			this.\u173D = A_0 % sprὋ.ᜀ(this.ᜣ.ᜁ, this.ᜣ.ᜄ) * this.ᜣ.ᜄ;
			num2 = 30;
			continue;
			IL_0297:
			num2 = 19;
			continue;
			IL_0390:
			this.ᜡ &= ~TiffFlags.POSTENCODE;
			num3 = (short)(A_0 / this.ᜣ.ᜠ);
			num2 = 18;
			continue;
			IL_03D7:
			this.ᜁ(A_1, A_2, A_3);
			if (true)
			{
			}
			num2 = 10;
		}
		IL_00DC:
		return -1;
		IL_0440:
		sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("흿\uf081\ued83\uf285\ued87쾉\ue28b\ued8dﾏ\uf691\uf193\uf295첗\uf399\uf09bﮝ", num), PdfNamedAction.b("ﭿ늁旅벅ꢇ\ude89\ue58b\ue28d\uf58f늑\uef93ꞕ\ue597몙\uf39b\ueb9d풟芡쮣삥袧\ud8a9춫삭\ud7afힱ颳隵햷\udbb9쒻麽뮿\uf0c1맃", num), new object[]
		{
			this.ᜟ,
			A_0,
			this.ᜣ.ᜡ
		});
		return -1;
		IL_0499:
		this.ᜭ = 0;
		this.ᜬ = 0;
		return A_3;
	}

	// Token: 0x0600182C RID: 6188 RVA: 0x00130BA4 File Offset: 0x0012FBA4
	public int ᜃ(int A_0, byte[] A_1, int A_2)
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
		return this.ᜂ(A_0, A_1, 0, A_2);
	}

	// Token: 0x0600182D RID: 6189 RVA: 0x00130BEC File Offset: 0x0012FBEC
	public int ᜂ(int A_0, byte[] A_1, int A_2, int A_3)
	{
		int num = 1;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return -1;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					if (!this.ᜀ(A_0, A_1, A_2, A_3))
					{
						num2 = 2;
						continue;
					}
					return A_3;
				}
				break;
			case 1:
				goto IL_012C;
			case 2:
				return -1;
			case 4:
				return -1;
			case 5:
				if (A_0 >= this.ᜣ.ᜡ)
				{
					num2 = 1;
					continue;
				}
				num2 = 0;
				continue;
			}
			if (!this.ᜀ(PdfNamedAction.b("⡾\uf380\uea82\uf184\ue286\udb88\uea8a戴\udb8e\uf890ﾒ\uf094", num)))
			{
				num2 = 4;
			}
			else
			{
				num2 = 5;
			}
		}
		return -1;
		IL_012C:
		sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("⡾\uf380\uea82\uf184\ue286\udb88\uea8a戴\udb8e\uf890ﾒ\uf094", num), PdfNamedAction.b("Ѿ놀ﺂ뾄Ꞇ\udd88\ue28a\ue18c\uea8e놐\ue892꒔\uea96릘\uf49a\ue89c\ueb9e膠첢쎤螦\udba8쪪쎬좮풰龲閴\udab6\ud8b8쎺鶼쒾\uf3c0뻂", num), new object[]
		{
			this.ᜟ,
			A_0,
			this.ᜣ.ᜡ
		});
		return -1;
	}

	// Token: 0x0600182E RID: 6190 RVA: 0x00130D2C File Offset: 0x0012FD2C
	public void ᜃ(long A_0)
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
		this.\u1739 = (uint)A_0;
	}

	// Token: 0x0600182F RID: 6191 RVA: 0x00130D70 File Offset: 0x0012FD70
	public static int ᜁ(TiffType A_0)
	{
		for (;;)
		{
			if (true)
			{
			}
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0026;
					default:
						goto IL_00A3;
					}
					break;
				case 2:
					goto IL_0026;
				}
				break;
				IL_0026:
				switch (A_0)
				{
				case TiffType.NOTYPE:
				case TiffType.BYTE:
				case TiffType.ASCII:
				case TiffType.SBYTE:
				case TiffType.UNDEFINED:
					return 1;
				case TiffType.SHORT:
				case TiffType.SSHORT:
					return 2;
				case TiffType.LONG:
				case TiffType.SLONG:
				case TiffType.FLOAT:
				case TiffType.IFD:
					return 4;
				case TiffType.RATIONAL:
				case TiffType.SRATIONAL:
				case TiffType.DOUBLE:
					return 8;
				default:
					num = 0;
					break;
				}
			}
		}
		return 4;
		IL_00A3:
		if (false)
		{
		}
		return 0;
	}

	// Token: 0x06001830 RID: 6192 RVA: 0x00130E28 File Offset: 0x0012FE28
	public static void ᜀ(ref short A_0)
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
		byte[] array = new byte[]
		{
			(byte)A_0,
			(byte)(A_0 >> 8)
		};
		byte b = array[1];
		array[1] = array[0];
		array[0] = b;
		A_0 = (short)(array[0] & byte.MaxValue);
		A_0 += (short)((array[1] & byte.MaxValue) << 8);
	}

	// Token: 0x06001831 RID: 6193 RVA: 0x00130EA4 File Offset: 0x0012FEA4
	public static void ᜂ(ref int A_0)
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
		byte[] array = new byte[]
		{
			(byte)A_0,
			(byte)(A_0 >> 8),
			(byte)(A_0 >> 16),
			(byte)(A_0 >> 24)
		};
		byte b = array[3];
		array[3] = array[0];
		array[0] = b;
		b = array[2];
		array[2] = array[1];
		array[1] = b;
		A_0 = (int)(array[0] & byte.MaxValue);
		A_0 += (int)(array[1] & byte.MaxValue) << 8;
		A_0 += (int)(array[2] & byte.MaxValue) << 16;
		A_0 += (int)array[3] << 24;
	}

	// Token: 0x06001832 RID: 6194 RVA: 0x00130F5C File Offset: 0x0012FF5C
	public static void ᜀ(ref double A_0)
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
		byte[] bytes = BitConverter.GetBytes(A_0);
		int[] array = new int[2];
		array[0] = BitConverter.ToInt32(bytes, 0);
		array[0] = BitConverter.ToInt32(bytes, 4);
		sprὋ.ᜀ(array, 2);
		int num = array[0];
		array[0] = array[1];
		array[1] = num;
		Buffer.BlockCopy(BitConverter.GetBytes(array[0]), 0, bytes, 0, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(array[1]), 0, bytes, 4, 4);
		A_0 = BitConverter.ToDouble(bytes, 0);
	}

	// Token: 0x06001833 RID: 6195 RVA: 0x00130FFC File Offset: 0x0012FFFC
	public static void ᜀ(short[] A_0, int A_1)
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
		sprὋ.ᜀ(A_0, 0, A_1);
	}

	// Token: 0x06001834 RID: 6196 RVA: 0x00131040 File Offset: 0x00130040
	public static void ᜀ(short[] A_0, int A_1, int A_2)
	{
		for (;;)
		{
			byte[] array = new byte[2];
			int num = 0;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					if (num >= A_2)
					{
						goto IL_0037;
					}
					array[0] = (byte)A_0[A_1];
					array[1] = (byte)(A_0[A_1] >> 8);
					byte b = array[1];
					array[1] = array[0];
					array[0] = b;
					A_0[A_1] = (short)(array[0] & byte.MaxValue);
					int num3 = A_1;
					A_0[num3] += (short)((array[1] & byte.MaxValue) << 8);
					num++;
					A_1++;
					num2 = 1;
					continue;
				}
				case 1:
					if (true)
					{
					}
					goto IL_002B;
				case 2:
					goto IL_002B;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0037;
					default:
						goto IL_00C0;
					}
					break;
				}
				break;
				IL_002B:
				num2 = 0;
				continue;
				IL_0037:
				num2 = 3;
			}
		}
		IL_00C0:
		if (false)
		{
		}
	}

	// Token: 0x06001835 RID: 6197 RVA: 0x00131120 File Offset: 0x00130120
	public static void ᜃ(byte[] A_0, int A_1)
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
		sprὋ.ᜅ(A_0, 0, A_1);
	}

	// Token: 0x06001836 RID: 6198 RVA: 0x00131164 File Offset: 0x00130164
	public static void ᜅ(byte[] A_0, int A_1, int A_2)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
			{
				if (true)
				{
				}
				if (A_2-- <= 0)
				{
					goto IL_003B;
				}
				byte b = A_0[A_1 + 2];
				A_0[A_1 + 2] = A_0[A_1];
				A_0[A_1] = b;
				A_1 += 3;
				num = 3;
				continue;
			}
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_003B;
				default:
					goto IL_0086;
				}
				break;
			}
			IL_0022:
			num = 1;
			continue;
			goto IL_0022;
			IL_003B:
			num = 2;
		}
		IL_0086:
		if (false)
		{
		}
	}

	// Token: 0x06001837 RID: 6199 RVA: 0x00131200 File Offset: 0x00130200
	public static void ᜀ(int[] A_0, int A_1)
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
		sprὋ.ᜀ(A_0, 0, A_1);
	}

	// Token: 0x06001838 RID: 6200 RVA: 0x00131244 File Offset: 0x00130244
	public static void ᜀ(int[] A_0, int A_1, int A_2)
	{
		for (;;)
		{
			byte[] array = new byte[4];
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_0036;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0045;
					default:
						goto IL_0123;
					}
					break;
				case 2:
					goto IL_0036;
				case 3:
				{
					if (num >= A_2)
					{
						goto IL_0045;
					}
					array[0] = (byte)A_0[A_1];
					array[1] = (byte)(A_0[A_1] >> 8);
					array[2] = (byte)(A_0[A_1] >> 16);
					array[3] = (byte)(A_0[A_1] >> 24);
					byte b = array[3];
					array[3] = array[0];
					array[0] = b;
					b = array[2];
					array[2] = array[1];
					array[1] = b;
					A_0[A_1] = (int)(array[0] & byte.MaxValue);
					A_0[A_1] += (int)(array[1] & byte.MaxValue) << 8;
					A_0[A_1] += (int)(array[2] & byte.MaxValue) << 16;
					A_0[A_1] += (int)array[3] << 24;
					num++;
					A_1++;
					num2 = 2;
					continue;
				}
				}
				break;
				IL_0036:
				num2 = 3;
				continue;
				IL_0045:
				num2 = 1;
			}
		}
		IL_0123:
		if (false)
		{
		}
	}

	// Token: 0x06001839 RID: 6201 RVA: 0x00131384 File Offset: 0x00130384
	public static void ᜀ(double[] A_0, int A_1)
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
		sprὋ.ᜀ(A_0, 0, A_1);
	}

	// Token: 0x0600183A RID: 6202 RVA: 0x001313C8 File Offset: 0x001303C8
	public static void ᜀ(double[] A_0, int A_1, int A_2)
	{
		int[] array;
		for (;;)
		{
			array = new int[A_2 * 8 / 4];
			Buffer.BlockCopy(A_0, A_1 * 8, array, 0, array.Length * 4);
			sprὋ.ᜀ(array, array.Length);
			int num = 0;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0048;
				case 1:
					goto IL_0048;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0059;
					default:
						goto IL_00A4;
					}
					break;
				case 3:
				{
					if (A_2-- <= 0)
					{
						goto IL_0059;
					}
					int num3 = array[num];
					array[num] = array[num + 1];
					array[num + 1] = num3;
					num += 2;
					num2 = 0;
					continue;
				}
				}
				break;
				IL_0048:
				num2 = 3;
				continue;
				IL_0059:
				if (true)
				{
				}
				num2 = 2;
			}
		}
		IL_00A4:
		if (false)
		{
		}
		Buffer.BlockCopy(array, 0, A_0, A_1 * 8, array.Length * 4);
	}

	// Token: 0x0600183B RID: 6203 RVA: 0x0013149C File Offset: 0x0013049C
	public static void ᜂ(byte[] A_0, int A_1)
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
		sprὋ.ᜄ(A_0, 0, A_1);
	}

	// Token: 0x0600183C RID: 6204 RVA: 0x001314E0 File Offset: 0x001304E0
	public static void ᜄ(byte[] A_0, int A_1, int A_2)
	{
		int num = 5;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 1:
				goto IL_0129;
			case 2:
				goto IL_00FB;
			case 3:
				goto IL_00FB;
			case 4:
				if (A_2-- <= 0)
				{
					num = 0;
					continue;
				}
				A_0[A_1] = sprὋ.\u171A[(int)A_0[A_1]];
				A_1++;
				num = 2;
				continue;
			case 6:
				if (A_2 <= 8)
				{
					num = 7;
					continue;
				}
				A_0[A_1] = sprὋ.\u171A[(int)A_0[A_1]];
				A_0[A_1 + 1] = sprὋ.\u171A[(int)A_0[A_1 + 1]];
				A_0[A_1 + 2] = sprὋ.\u171A[(int)A_0[A_1 + 2]];
				A_0[A_1 + 3] = sprὋ.\u171A[(int)A_0[A_1 + 3]];
				A_0[A_1 + 4] = sprὋ.\u171A[(int)A_0[A_1 + 4]];
				A_0[A_1 + 5] = sprὋ.\u171A[(int)A_0[A_1 + 5]];
				A_0[A_1 + 6] = sprὋ.\u171A[(int)A_0[A_1 + 6]];
				A_0[A_1 + 7] = sprὋ.\u171A[(int)A_0[A_1 + 7]];
				A_1 += 8;
				A_2 -= 8;
				num = 1;
				continue;
			case 7:
				goto IL_005B;
			}
			goto IL_0030;
			IL_005B:
			num = 3;
			continue;
			IL_0129:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_005B;
			default:
				if (false)
				{
				}
				num = 6;
				continue;
			}
			IL_0030:
			if (true)
			{
			}
			goto IL_0129;
			IL_00FB:
			num = 4;
		}
	}

	// Token: 0x0600183D RID: 6205 RVA: 0x00131654 File Offset: 0x00130654
	public static byte[] ᜂ(bool A_0)
	{
		if (!A_0)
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
				break;
			}
			return sprὋ.\u171B;
		}
		if (true)
		{
		}
		return sprὋ.\u171A;
	}

	// Token: 0x0600183E RID: 6206 RVA: 0x001316A0 File Offset: 0x001306A0
	public static int[] ᜃ(byte[] A_0, int A_1, int A_2)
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
		int num = A_2 / 4;
		int[] array = new int[num];
		Buffer.BlockCopy(A_0, A_1, array, 0, num * 4);
		return array;
	}

	// Token: 0x0600183F RID: 6207 RVA: 0x001316F4 File Offset: 0x001306F4
	public static void ᜀ(int[] A_0, int A_1, int A_2, byte[] A_3, int A_4)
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
		Buffer.BlockCopy(A_0, A_1 * 4, A_3, A_4, A_2 * 4);
	}

	// Token: 0x06001840 RID: 6208 RVA: 0x00131740 File Offset: 0x00130740
	public static short[] ᜂ(byte[] A_0, int A_1, int A_2)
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
		int num = A_2 / 2;
		short[] array = new short[num];
		Buffer.BlockCopy(A_0, A_1, array, 0, num * 2);
		return array;
	}

	// Token: 0x06001841 RID: 6209 RVA: 0x00131794 File Offset: 0x00130794
	public static void ᜀ(short[] A_0, int A_1, int A_2, byte[] A_3, int A_4)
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
		Buffer.BlockCopy(A_0, A_1 * 2, A_3, A_4, A_2 * 2);
	}

	// Token: 0x06001842 RID: 6210 RVA: 0x001317E0 File Offset: 0x001307E0
	internal static bool ᜁ(TiffTag A_0)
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
		return A_0 > TiffTag.DCSHUESHIFTVALUES;
	}

	// Token: 0x06001843 RID: 6211 RVA: 0x00131824 File Offset: 0x00130824
	private bool ᜀ(FillOrder A_0)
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
		return (this.ᜡ & (TiffFlags)A_0) == (TiffFlags)A_0;
	}

	// Token: 0x06001844 RID: 6212 RVA: 0x0013186C File Offset: 0x0013086C
	private static int ᜃ(int A_0)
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
		return 1 << A_0;
	}

	// Token: 0x06001845 RID: 6213 RVA: 0x001318B0 File Offset: 0x001308B0
	private bool ᜀ(TiffTag A_0)
	{
		int num = 3;
		sprᜃ sprᜃ;
		for (;;)
		{
			sprᜃ = this.ᜁ(A_0, TiffType.NOTYPE);
			int num2 = 8;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0107;
				case 1:
					goto IL_008F;
				case 2:
					if ((this.ᜡ & TiffFlags.BEENWRITING) == TiffFlags.BEENWRITING)
					{
						num2 = 0;
						continue;
					}
					return true;
				case 3:
					if (!sprᜃ.ᜂ())
					{
						num2 = 4;
						continue;
					}
					return true;
				case 4:
					goto IL_017D;
				case 5:
					num2 = 2;
					continue;
				case 6:
					if (A_0 != TiffTag.IMAGELENGTH)
					{
						num2 = 5;
						continue;
					}
					return true;
				case 7:
					if (true)
					{
					}
					num2 = 1;
					continue;
				case 8:
					if (sprᜃ != null)
					{
						num2 = 6;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0107;
					default:
						if (false)
						{
						}
						num2 = 7;
						continue;
					}
					break;
				}
				break;
				IL_0107:
				num2 = 3;
			}
		}
		IL_008F:
		sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("튀\ue682\uf184솆\ue088\uee8a\ue18c\ueb8e", num), PdfNamedAction.b("婢뎂\uf884붆ꦈ\ude8a\ue38c\ue48eﾐﲒ\ue294練릘\ue09a겜\ue29e햠슢스螦튨馪킬", num), new object[]
		{
			this.ᜟ,
			sprὋ.ᜁ(A_0) ? PdfNamedAction.b("\uf180\uf082\ue084\uf286\ued88\ue48aꂌ", num) : "",
			A_0
		});
		return false;
		IL_017D:
		sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("튀\ue682\uf184솆\ue088\uee8a\ue18c\ueb8e", num), PdfNamedAction.b("婢뎂\uf884붆ꦈ좊\uec8c\ue18eﾐﲒ\ue194랖\uf498\uf49a列\uf69e잠\udaa2薤펦좨첪趬趮쪰芲좴閶馸첺햼횾귀ꛂ\ue5c4냆믈ꋊ만ꛎ뿐듒", num), new object[]
		{
			this.ᜟ,
			sprᜃ.ᜅ()
		});
		return false;
	}

	// Token: 0x06001846 RID: 6214 RVA: 0x00131A6C File Offset: 0x00130A6C
	private void ᜃ()
	{
		for (;;)
		{
			if (true)
			{
			}
			int num;
			sprᜃ[] array = sprὋ.ᜁ(out num);
			this.ᜀ(array, num);
			this.ᜣ = new spr\u23C0();
			this.ᜯ = sprὋ.PostDecodeMethodType.pdmNone;
			this.ᝁ = null;
			this.ᜰ = this.ᝅ;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0091;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0091;
					default:
						if (false)
						{
						}
						if (sprὋ.\u1719 != null)
						{
							num2 = 0;
							continue;
						}
						goto IL_00AB;
					}
					break;
				case 2:
					goto IL_00A9;
				}
				break;
				IL_0091:
				sprὋ.\u1719(this);
				num2 = 2;
			}
		}
		IL_00A9:
		IL_00AB:
		this.ᜀ(TiffTag.COMPRESSION, new object[] { Compression.NONE });
		this.ᜡ &= ~TiffFlags.DIRTYDIRECT;
		this.ᜡ &= ~TiffFlags.ISTILED;
		this.ᜧ = -1;
		this.ᜩ = -1;
	}

	// Token: 0x06001847 RID: 6215 RVA: 0x00131B70 File Offset: 0x00130B70
	private bool ᜀ(ref uint A_0, out long A_1)
	{
		int num = 16;
		for (;;)
		{
			A_1 = 0L;
			int num2 = 7;
			for (;;)
			{
				short num3;
				switch (num2)
				{
				case 0:
					goto IL_0152;
				case 1:
					goto IL_00A3;
				case 2:
					if ((this.ᜡ & TiffFlags.SWAB) == TiffFlags.SWAB)
					{
						num2 = 5;
						continue;
					}
					return true;
				case 3:
					goto IL_00EF;
				case 4:
					num2 = 10;
					continue;
				case 5:
					sprὋ.ᜀ(ref A_0);
					num2 = 0;
					continue;
				case 6:
					if (!this.ᜁ(out A_0))
					{
						goto IL_00E4;
					}
					num2 = 2;
					continue;
				case 7:
					if (this.ᜀ((long)((ulong)A_0)))
					{
						num2 = 4;
						continue;
					}
					goto IL_00F4;
				case 8:
					goto IL_0177;
				case 9:
					sprὋ.ᜀ(ref num3);
					num2 = 1;
					continue;
				case 10:
					if (!this.ᜁ(out num3))
					{
						num2 = 8;
						continue;
					}
					num2 = 11;
					continue;
				case 11:
					if ((this.ᜡ & TiffFlags.SWAB) == TiffFlags.SWAB)
					{
						num2 = 9;
						continue;
					}
					goto IL_00A3;
				}
				break;
				IL_00A3:
				A_1 = this.ᜀ((long)(num3 * 12), SeekOrigin.Current);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00E4:
					num2 = 3;
					break;
				default:
					if (false)
					{
					}
					num2 = 6;
					break;
				}
			}
		}
		IL_00EF:
		sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("\uef8d\uf48f\ue491\uf593\uf895ﮗﾙ\ud89b\uf79d튟잡잣튥잧\ud8a9햫", num), PdfNamedAction.b("\uf58dꂏ\uef91꺓뚕\udd97\ue899\uee9b\uf19d튟芡슣쎥\udca7즩쒫잭\udeaf햱钳튵톷좹\ud9bb\uddbd뒿귁뛃뿅\ue8c7ꛉꗋꃍ믏", num), new object[] { this.ᜟ });
		return false;
		IL_00F4:
		if (true)
		{
		}
		sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("\uef8d\uf48f\ue491\uf593\uf895ﮗﾙ\ud89b\uf79d튟잡잣튥잧\ud8a9햫", num), PdfNamedAction.b("\uf58dꂏ\uef91꺓뚕\udd97\ue899\uee9b\uf19d튟芡슣쎥\udca7즩쒫잭\udeaf햱钳튵톷좹\ud9bb\uddbd뒿귁뛃뿅\ue8c7꧉ꏋ믍뻏ꛑ", num), new object[] { this.ᜟ });
		return false;
		IL_0152:
		return true;
		IL_0177:
		goto IL_00F4;
	}

	// Token: 0x06001848 RID: 6216 RVA: 0x00131D6C File Offset: 0x00130D6C
	internal static void ᜀ(out string A_0, string A_1)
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
		A_0 = A_1;
	}

	// Token: 0x06001849 RID: 6217 RVA: 0x00131DAC File Offset: 0x00130DAC
	internal static void ᜀ(out short[] A_0, short[] A_1, int A_2)
	{
		for (;;)
		{
			A_0 = new short[A_2];
			int i = 0;
			int num = 2;
			for (;;)
			{
				IL_0002:
				switch (num)
				{
				case 0:
					while (i < A_2)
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
							A_0[i] = A_1[i];
							i++;
							num = 1;
							goto IL_0002;
						}
					}
					num = 3;
					continue;
				case 1:
					goto IL_0034;
				case 2:
					if (true)
					{
					}
					goto IL_0034;
				case 3:
					return;
				}
				break;
				IL_0034:
				num = 0;
			}
		}
	}

	// Token: 0x0600184A RID: 6218 RVA: 0x00131E40 File Offset: 0x00130E40
	internal static void ᜀ(out int[] A_0, int[] A_1, int A_2)
	{
		for (;;)
		{
			A_0 = new int[A_2];
			int i = 0;
			int num = 3;
			for (;;)
			{
				IL_0002:
				switch (num)
				{
				case 0:
					while (i < A_2)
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
							A_0[i] = A_1[i];
							i++;
							num = 1;
							goto IL_0002;
						}
					}
					num = 2;
					continue;
				case 1:
					goto IL_0034;
				case 2:
					return;
				case 3:
					if (true)
					{
					}
					goto IL_0034;
				}
				break;
				IL_0034:
				num = 0;
			}
		}
	}

	// Token: 0x0600184B RID: 6219 RVA: 0x00131ED4 File Offset: 0x00130ED4
	internal static void ᜀ(out float[] A_0, float[] A_1, int A_2)
	{
		for (;;)
		{
			A_0 = new float[A_2];
			int i = 0;
			int num = 1;
			for (;;)
			{
				IL_0002:
				switch (num)
				{
				case 0:
					while (i < A_2)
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
							A_0[i] = A_1[i];
							i++;
							num = 2;
							goto IL_0002;
						}
					}
					num = 3;
					continue;
				case 1:
					goto IL_002C;
				case 2:
					goto IL_002C;
				case 3:
					goto IL_0040;
				}
				break;
				IL_002C:
				num = 0;
			}
		}
		IL_0040:
		if (true)
		{
		}
	}

	// Token: 0x0600184C RID: 6220 RVA: 0x00131F68 File Offset: 0x00130F68
	internal bool \u1712(int A_0)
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
		return (this.ᜣ.ᜀ[A_0 / 32] & sprὋ.ᜃ(A_0)) != 0;
	}

	// Token: 0x0600184D RID: 6221 RVA: 0x00131FC0 File Offset: 0x00130FC0
	internal void ᜐ(int A_0)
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
		this.ᜣ.ᜀ[A_0 / 32] |= sprὋ.ᜃ(A_0);
	}

	// Token: 0x0600184E RID: 6222 RVA: 0x00132024 File Offset: 0x00131024
	internal void \u1713(int A_0)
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
		this.ᜣ.ᜀ[A_0 / 32] &= ~sprὋ.ᜃ(A_0);
	}

	// Token: 0x0600184F RID: 6223 RVA: 0x00132088 File Offset: 0x00131088
	private uint ᜀ(TiffType A_0, int A_1)
	{
		for (;;)
		{
			if (true)
			{
			}
			if (this.\u1735.ᜄ == 19789)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				break;
			}
			goto IL_005B;
		}
		if (false)
		{
		}
		return (uint)((uint)(A_1 & (int)this.\u1737[(int)A_0]) << this.\u1736[(int)A_0]);
		IL_005B:
		return (uint)(A_1 & (int)this.\u1737[(int)A_0]);
	}

	// Token: 0x06001850 RID: 6224 RVA: 0x001320FC File Offset: 0x001310FC
	private static void ᜁ(int[] A_0, short A_1)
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
		A_0[(int)(A_1 / 32)] &= ~sprὋ.ᜃ((int)A_1);
	}

	// Token: 0x06001851 RID: 6225 RVA: 0x00132154 File Offset: 0x00131154
	private static bool ᜀ(int[] A_0, short A_1)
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
		return (A_0[(int)(A_1 / 32)] & sprὋ.ᜃ((int)A_1)) != 0;
	}

	// Token: 0x06001852 RID: 6226 RVA: 0x001321A4 File Offset: 0x001311A4
	private bool ᜀ(TiffType A_0, TiffTag A_1, ref spr\u242F A_2, float A_3)
	{
		for (;;)
		{
			A_2.ᜁ = A_1;
			A_2.ᜂ = A_0;
			A_2.ᜃ = 1;
			if (this.ᜁ(ref A_2, new float[] { A_3 }))
			{
				return true;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0044;
			}
		}
		IL_0044:
		if (true)
		{
		}
		if (false)
		{
		}
		return false;
	}

	// Token: 0x06001853 RID: 6227 RVA: 0x00132214 File Offset: 0x00131214
	private bool ᜀ(spr\u242F[] A_0, int A_1, TiffType A_2, TiffTag A_3, float A_4, TiffTag A_5, float A_6)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.ᜀ(A_2, A_5, ref A_0[A_1 + 1], A_6))
				{
					return true;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return false;
				default:
					if (false)
					{
					}
					num = 2;
					continue;
				}
				break;
			case 1:
				return false;
			case 2:
				goto IL_008A;
			}
			if (true)
			{
			}
			if (!this.ᜀ(A_2, A_3, ref A_0[A_1], A_4))
			{
				num = 1;
			}
			else
			{
				num = 0;
			}
		}
		return false;
		IL_008A:
		return false;
	}

	// Token: 0x06001854 RID: 6228 RVA: 0x001322BC File Offset: 0x001312BC
	private bool ᜁ(bool A_0)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 134;
			for (;;)
			{
				int num3;
				int num4;
				int num6;
				sprᜃ sprᜃ;
				int num7;
				int num10;
				int num11;
				int[] array2;
				TiffTag tiffTag;
				short num13;
				TiffTag tiffTag2;
				TiffTag tiffTag3;
				switch (num2)
				{
				case 0:
					return false;
				case 1:
				{
					num3 += this.ᜣ.ᜭ;
					num4 = num3 * 12;
					spr\u242F[] array = new spr\u242F[num3];
					int num5 = 0;
					num2 = 75;
					continue;
				}
				case 2:
					if (this.\u1712(num6))
					{
						num2 = 29;
						continue;
					}
					goto IL_0946;
				case 3:
					return false;
				case 4:
					return false;
				case 5:
					if ((this.ᜡ & TiffFlags.MYBUFFER) == TiffFlags.MYBUFFER)
					{
						num2 = 131;
						continue;
					}
					goto IL_0864;
				case 6:
					goto IL_13A7;
				case 7:
					if (!this.ᜧ())
					{
						num2 = 20;
						continue;
					}
					num2 = 126;
					continue;
				case 8:
				{
					spr\u242F[] array;
					if (!this.ᜀ(this.ᜁ(), sprᜃ.ᜇ(), ref array[num7]))
					{
						num2 = 119;
						continue;
					}
					goto IL_1376;
				}
				case 9:
				{
					spr\u242F[] array;
					if (!this.ᜀ(array, num4 / 12))
					{
						num2 = 68;
						continue;
					}
					num2 = 13;
					continue;
				}
				case 10:
					if (this.ᜣ.\u171E == 0)
					{
						num2 = 113;
						continue;
					}
					goto IL_0FB0;
				case 11:
				{
					short num8;
					if (!this.ᜀ(num8))
					{
						num2 = 50;
						continue;
					}
					num2 = 9;
					continue;
				}
				case 12:
					return false;
				case 13:
				{
					uint num9;
					if (!this.ᜂ((int)num9))
					{
						num2 = 139;
						continue;
					}
					num2 = 71;
					continue;
				}
				case 14:
					goto IL_04D2;
				case 15:
					return false;
				case 16:
				{
					int num5;
					if (num5 >= num3)
					{
						num2 = 41;
						continue;
					}
					spr\u242F[] array;
					array[num5] = new spr\u242F();
					num5++;
					num2 = 6;
					continue;
				}
				case 17:
					goto IL_1376;
				case 18:
					goto IL_095B;
				case 19:
					if (num6 > 127)
					{
						num2 = 1;
						continue;
					}
					num2 = 2;
					continue;
				case 20:
					num2 = 60;
					continue;
				case 21:
				{
					spr\u242F[] array;
					if (!this.ᜀ(sprᜃ.ᜇ(), ref array[num7]))
					{
						num2 = 122;
						continue;
					}
					goto IL_1376;
				}
				case 22:
					num2 = 140;
					continue;
				case 23:
				{
					spr\u242F[] array;
					this.\u173C = array[num7].ᜄ;
					num2 = 44;
					continue;
				}
				case 24:
				{
					spr\u242F[] array;
					if (!this.ᜀ(array, num7, TiffType.RATIONAL, TiffTag.XRESOLUTION, this.ᜣ.\u1715, TiffTag.YRESOLUTION, this.ᜣ.\u1716))
					{
						num2 = 64;
						continue;
					}
					num7++;
					num2 = 94;
					continue;
				}
				case 25:
					if (num10 <= 0)
					{
						num2 = 82;
						continue;
					}
					sprᜃ = this.\u173F[num11];
					num2 = 89;
					continue;
				case 26:
					return false;
				case 27:
				{
					spr\u242F[] array;
					if (!this.ᜁ(ref array[num7]))
					{
						num2 = 3;
						continue;
					}
					goto IL_1376;
				}
				case 28:
				{
					spr\u242F[] array;
					if (array[num7].ᜃ > 0)
					{
						num2 = 37;
						continue;
					}
					goto IL_1376;
				}
				case 29:
					num2 = 91;
					continue;
				case 30:
				{
					spr\u242F[] array;
					if (!this.ᜀ(array, num7, TiffType.RATIONAL, TiffTag.XPOSITION, this.ᜣ.\u1719, TiffTag.YPOSITION, this.ᜣ.\u171A))
					{
						num2 = 111;
						continue;
					}
					num7++;
					num2 = 121;
					continue;
				}
				case 31:
					num2 = 76;
					continue;
				case 32:
				{
					spr\u242F[] array;
					if (!this.ᜀ(ref array[num7], this.ᜣ.ᜦ))
					{
						num2 = 26;
						continue;
					}
					num2 = 28;
					continue;
				}
				case 33:
				{
					short num8;
					if (num8 == 0)
					{
						num2 = 104;
						continue;
					}
					spr\u242F[] array;
					short num12 = (short)array[num7].ᜁ;
					sprὋ.ᜀ(ref num12);
					array[num7].ᜁ = (TiffTag)((ushort)num12);
					num12 = (short)array[num7].ᜂ;
					sprὋ.ᜀ(ref num12);
					array[num7].ᜂ = (TiffType)num12;
					sprὋ.ᜂ(ref array[num7].ᜃ);
					sprὋ.ᜀ(ref array[num7].ᜄ);
					num7++;
					num8 -= 1;
					num2 = 108;
					continue;
				}
				case 34:
					sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("쮍\ue28f\ue091ﮓ\ue495뢗\uea99\uf39b\ued9d풟辡솣좥쮧얩좫잭\udeaf햱钳풵\uddb7\udcb9펻첽ꖿ\ue2c1ꃃ꿅뫇꿉꿋뫍뿏ꃑ귓\uf6d5꿗꣙뗛ꫝ藟", num), new object[0]);
					if (true)
					{
					}
					num2 = 4;
					continue;
				case 35:
					num2 = 77;
					continue;
				case 36:
					num2 = 80;
					continue;
				case 37:
				{
					this.ᜡ |= TiffFlags.INSUBIFD;
					spr\u242F[] array;
					this.\u173B = (short)array[num7].ᜃ;
					num2 = 95;
					continue;
				}
				case 38:
					if (sprὋ.ᜀ(array2, 31))
					{
						num2 = 46;
						continue;
					}
					goto IL_0FB0;
				case 39:
					goto IL_0864;
				case 40:
					tiffTag = TiffTag.STRIPBYTECOUNTS;
					goto IL_0ABF;
				case 41:
					num2 = 90;
					continue;
				case 42:
					return false;
				case 43:
					if ((this.ᜡ & TiffFlags.SWAB) == TiffFlags.SWAB)
					{
						num2 = 70;
						continue;
					}
					goto IL_119B;
				case 44:
					goto IL_1376;
				case 45:
					num2 = 65;
					continue;
				case 46:
					num2 = 10;
					continue;
				case 47:
					if (sprᜃ.ᜇ() == TiffTag.DOTRANGE)
					{
						num2 = 141;
						continue;
					}
					num2 = 117;
					continue;
				case 48:
					switch (num13)
					{
					case 1:
					{
						spr\u242F[] array;
						this.ᜀ(TiffTag.IMAGEWIDTH, ref array[num7++], this.ᜣ.ᜁ);
						this.ᜀ(TiffTag.IMAGELENGTH, ref array[num7], this.ᜣ.ᜂ);
						num2 = 103;
						continue;
					}
					case 2:
					{
						spr\u242F[] array;
						this.ᜀ(TiffTag.TILEWIDTH, ref array[num7++], this.ᜣ.ᜄ);
						this.ᜀ(TiffTag.TILELENGTH, ref array[num7], this.ᜣ.ᜅ);
						num2 = 17;
						continue;
					}
					case 3:
						num2 = 24;
						continue;
					case 4:
						num2 = 30;
						continue;
					case 5:
					case 9:
					case 10:
					case 11:
					case 12:
					case 13:
					case 14:
					case 15:
					case 16:
					case 20:
					case 21:
					case 22:
						goto IL_0C4C;
					case 6:
					case 18:
					case 19:
						goto IL_0437;
					case 7:
					{
						spr\u242F[] array;
						this.ᜀ(TiffTag.COMPRESSION, ref array[num7], (short)this.ᜣ.ᜊ);
						num2 = 55;
						continue;
					}
					case 8:
					{
						spr\u242F[] array;
						this.ᜀ(TiffTag.PHOTOMETRIC, ref array[num7], (short)this.ᜣ.ᜋ);
						num2 = 133;
						continue;
					}
					case 17:
					{
						spr\u242F[] array;
						this.ᜀ(TiffTag.ROWSPERSTRIP, ref array[num7], this.ᜣ.ᜐ);
						num2 = 61;
						continue;
					}
					case 23:
						goto IL_0A88;
					case 24:
						num2 = 106;
						continue;
					case 25:
						num2 = 7;
						continue;
					case 26:
						num2 = 63;
						continue;
					default:
						num2 = 31;
						continue;
					}
					break;
				case 49:
					num2 = 98;
					continue;
				case 50:
					goto IL_11CF;
				case 51:
					return true;
				case 52:
					if (tiffTag2 == sprᜃ.ᜇ())
					{
						num2 = 142;
						continue;
					}
					goto IL_04D2;
				case 53:
				{
					bool flag = false;
					int num14 = 0;
					num2 = 92;
					continue;
				}
				case 54:
					num2 = 48;
					continue;
				case 55:
					goto IL_1376;
				case 56:
					goto IL_105A;
				case 57:
				{
					bool flag;
					if (!flag)
					{
						num2 = 72;
						continue;
					}
					goto IL_11D4;
				}
				case 58:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02E8;
					default:
						goto IL_134E;
					}
					break;
				case 59:
					goto IL_0FB0;
				case 60:
					tiffTag3 = TiffTag.STRIPOFFSETS;
					goto IL_0EE6;
				case 61:
					goto IL_1376;
				case 62:
					if ((this.ᜡ & TiffFlags.BEENWRITING) == TiffFlags.BEENWRITING)
					{
						num2 = 45;
						continue;
					}
					goto IL_03B4;
				case 63:
				{
					spr\u242F[] array;
					if (!this.ᜀ(TiffTag.COLORMAP, ref array[num7], 3, this.ᜣ.\u171C))
					{
						num2 = 0;
						continue;
					}
					goto IL_1376;
				}
				case 64:
					return false;
				case 65:
					if (!this.ᜥ())
					{
						num2 = 120;
						continue;
					}
					goto IL_03B4;
				case 66:
					switch (num13)
					{
					case 44:
						num2 = 27;
						continue;
					case 45:
						goto IL_0C4C;
					case 46:
						num2 = 144;
						continue;
					default:
						num2 = 36;
						continue;
					}
					break;
				case 67:
					this.\u173A += 1U;
					num2 = 85;
					continue;
				case 68:
					goto IL_051D;
				case 69:
					tiffTag = TiffTag.TILEBYTECOUNTS;
					goto IL_0ABF;
				case 70:
					num7 = 0;
					num2 = 138;
					continue;
				case 71:
					if (A_0)
					{
						num2 = 136;
						continue;
					}
					return true;
				case 72:
					num2 = 124;
					continue;
				case 73:
					num2 = 97;
					continue;
				case 74:
					goto IL_1252;
				case 75:
					goto IL_13A7;
				case 76:
					switch (num13)
					{
					case 32:
						goto IL_0437;
					case 33:
					case 34:
						num2 = 8;
						continue;
					case 35:
					case 36:
					case 38:
						goto IL_0C4C;
					case 37:
					case 39:
						goto IL_0A88;
					default:
						num2 = 22;
						continue;
					}
					break;
				case 77:
					if (!this.ᜂ())
					{
						num2 = 115;
						continue;
					}
					goto IL_0AEC;
				case 78:
					num2 = 130;
					continue;
				case 79:
					goto IL_0946;
				case 80:
				{
					if (num13 != 49)
					{
						num2 = 78;
						continue;
					}
					spr\u242F[] array;
					array[num7].ᜁ = sprᜃ.ᜇ();
					array[num7].ᜂ = TiffType.LONG;
					array[num7].ᜃ = (int)this.ᜣ.ᜥ;
					num2 = 32;
					continue;
				}
				case 81:
					if (A_0)
					{
						num2 = 73;
						continue;
					}
					goto IL_105A;
				case 82:
				{
					short num8 = (short)num3;
					uint num9 = this.ᜱ;
					num2 = 43;
					continue;
				}
				case 83:
					return false;
				case 84:
					if ((this.\u173A & 1U) != 0U)
					{
						num2 = 67;
						continue;
					}
					goto IL_0552;
				case 85:
					goto IL_0552;
				case 86:
					sprὋ.ᜁ(array2, sprᜃ.ᜄ());
					num2 = 14;
					continue;
				case 87:
					this.ᜪ = null;
					this.ᜭ = 0;
					this.ᜫ = 0;
					num2 = 39;
					continue;
				case 88:
					if (tiffTag2 == sprᜃ.ᜇ())
					{
						num2 = 114;
						continue;
					}
					goto IL_04D2;
				case 89:
					if (sprᜃ.ᜄ() == 65)
					{
						num2 = 53;
						continue;
					}
					num2 = 145;
					continue;
				case 90:
					if (this.ᜢ == 0U)
					{
						num2 = 35;
						continue;
					}
					goto IL_0AEC;
				case 91:
					if (num6 != 65)
					{
						num2 = 49;
						continue;
					}
					goto IL_0946;
				case 92:
					goto IL_13F8;
				case 93:
					num2 = 62;
					continue;
				case 94:
					goto IL_1376;
				case 95:
				{
					spr\u242F[] array;
					if (array[num7].ᜃ > 1)
					{
						num2 = 23;
						continue;
					}
					this.\u173C = this.ᜢ + 2U + (uint)(num7 * 12) + 4U + 4U;
					num2 = 128;
					continue;
				}
				case 96:
				{
					spr\u242F[] array;
					if (!this.ᜀ(ref array[num7], this.ᜣ.ᜣ))
					{
						num2 = 15;
						continue;
					}
					goto IL_1376;
				}
				case 97:
					if ((this.ᜡ & TiffFlags.POSTENCODE) == TiffFlags.POSTENCODE)
					{
						num2 = 112;
						continue;
					}
					goto IL_0383;
				case 98:
					num3 += ((num6 < 5) ? 2 : 1);
					num2 = 79;
					continue;
				case 99:
					goto IL_1252;
				case 100:
					goto IL_119B;
				case 101:
					if (num13 <= 39)
					{
						num2 = 54;
						continue;
					}
					num2 = 66;
					continue;
				case 102:
					goto IL_11D4;
				case 103:
					goto IL_1376;
				case 104:
				{
					short num8 = (short)num3;
					sprὋ.ᜀ(ref num8);
					uint num9;
					sprὋ.ᜀ(ref num9);
					num2 = 100;
					continue;
				}
				case 105:
					num2 = 40;
					continue;
				case 106:
					if (!this.ᜧ())
					{
						num2 = 105;
						continue;
					}
					num2 = 69;
					continue;
				case 107:
					if (sprᜃ.ᜄ() != 65)
					{
						num2 = 86;
						continue;
					}
					goto IL_04D2;
				case 108:
					goto IL_0CC2;
				case 109:
					goto IL_095B;
				case 110:
				{
					int num14;
					if (num14 >= this.ᜣ.ᜭ)
					{
						num2 = 143;
						continue;
					}
					bool flag;
					flag |= this.ᜣ.ᜮ[num14].ᜀ == sprᜃ;
					num14++;
					num2 = 125;
					continue;
				}
				case 111:
					return false;
				case 112:
					this.ᜡ &= ~TiffFlags.POSTENCODE;
					num2 = 116;
					continue;
				case 113:
					sprὋ.ᜁ(array2, 31);
					num3--;
					num4 -= 12;
					num2 = 59;
					continue;
				case 114:
				{
					spr\u242F[] array;
					array[num7].ᜁ = tiffTag2;
					array[num7].ᜂ = TiffType.LONG;
					array[num7].ᜃ = this.ᜣ.ᜡ;
					num2 = 96;
					continue;
				}
				case 115:
					return false;
				case 116:
					if (!this.ᜨ.ᜈ())
					{
						num2 = 34;
						continue;
					}
					goto IL_0383;
				case 117:
				{
					spr\u242F[] array;
					if (!this.ᜀ(ref array[num7], sprᜃ))
					{
						num2 = 58;
						continue;
					}
					goto IL_1376;
				}
				case 118:
					return false;
				case 119:
					return false;
				case 120:
					goto IL_13F3;
				case 121:
					goto IL_1376;
				case 122:
					return false;
				case 123:
				{
					spr\u242F[] array;
					if (!this.ᜀ(ref array[num7], this.ᜣ.ᜢ))
					{
						num2 = 42;
						continue;
					}
					goto IL_1376;
				}
				case 124:
					goto IL_04D2;
				case 125:
					goto IL_13F8;
				case 126:
					tiffTag3 = TiffTag.TILEOFFSETS;
					goto IL_0EE6;
				case 127:
					if (this.ᜪ != null)
					{
						num2 = 87;
						continue;
					}
					goto IL_0864;
				case 128:
					goto IL_1376;
				case 129:
					goto IL_031A;
				case 130:
					goto IL_0C4C;
				case 131:
					num2 = 127;
					continue;
				case 132:
				{
					spr\u242F[] array;
					if (!this.ᜀ(sprᜃ.ᜇ(), ref array[num7]))
					{
						num2 = 118;
						continue;
					}
					goto IL_1376;
				}
				case 133:
					goto IL_1376;
				case 135:
					if (this.ᜭ > 0)
					{
						num2 = 93;
						continue;
					}
					goto IL_03B4;
				case 136:
					goto IL_02E8;
				case 137:
				{
					spr\u242F[] array;
					if (!this.ᜁ(sprᜃ.ᜇ(), ref array[num7]))
					{
						num2 = 12;
						continue;
					}
					goto IL_1376;
				}
				case 138:
					goto IL_0CC2;
				case 139:
					goto IL_0E39;
				case 140:
					goto IL_0C4C;
				case 141:
					num2 = 21;
					continue;
				case 142:
				{
					spr\u242F[] array;
					array[num7].ᜁ = tiffTag2;
					array[num7].ᜂ = TiffType.LONG;
					array[num7].ᜃ = this.ᜣ.ᜡ;
					num2 = 123;
					continue;
				}
				case 143:
					num2 = 57;
					continue;
				case 144:
				{
					spr\u242F[] array;
					if (!this.ᜀ(ref array[num7]))
					{
						num2 = 83;
						continue;
					}
					goto IL_1376;
				}
				case 145:
					if (sprὋ.ᜀ(array2, sprᜃ.ᜄ()))
					{
						num2 = 102;
						continue;
					}
					goto IL_04D2;
				}
				if (this.ᜠ == 0)
				{
					num2 = 51;
					continue;
				}
				num2 = 81;
				continue;
				IL_02E8:
				this.ᜑ();
				this.ᜡ &= ~TiffFlags.DIRTYDIRECT;
				this.ᜨ.ᜉ();
				this.\u171E();
				num2 = 129;
				continue;
				IL_0383:
				this.ᜨ.\u171A();
				num2 = 135;
				continue;
				IL_03B4:
				num2 = 5;
				continue;
				IL_0437:
				num2 = 137;
				continue;
				IL_04D2:
				num10--;
				num11++;
				num2 = 18;
				continue;
				IL_0552:
				this.ᜀ((long)((ulong)this.\u173A), SeekOrigin.Begin);
				this.\u1738 += 1;
				num7 = 0;
				array2 = new int[4];
				Buffer.BlockCopy(this.ᜣ.ᜀ, 0, array2, 0, 16);
				num2 = 38;
				continue;
				IL_0864:
				this.ᜡ &= ~(TiffFlags.BUFFERSETUP | TiffFlags.BEENWRITING);
				num2 = 56;
				continue;
				IL_0946:
				num6++;
				num2 = 99;
				continue;
				IL_095B:
				num2 = 25;
				continue;
				IL_0A88:
				num2 = 132;
				continue;
				IL_0ABF:
				tiffTag2 = tiffTag;
				num2 = 88;
				continue;
				IL_0AEC:
				this.\u173A = this.ᜢ + 2U + (uint)num4 + 4U;
				num2 = 84;
				continue;
				IL_0C4C:
				num2 = 47;
				continue;
				IL_0CC2:
				num2 = 33;
				continue;
				IL_0EE6:
				tiffTag2 = tiffTag3;
				num2 = 52;
				continue;
				IL_0FB0:
				num11 = 0;
				num10 = this.ᝀ;
				num2 = 109;
				continue;
				IL_105A:
				num3 = 0;
				num6 = 0;
				num2 = 74;
				continue;
				IL_119B:
				this.ᜀ((long)((ulong)this.ᜢ), SeekOrigin.Begin);
				num2 = 11;
				continue;
				IL_11D4:
				tiffTag2 = TiffTag.IGNORE;
				num13 = sprᜃ.ᜄ();
				num2 = 101;
				continue;
				IL_1252:
				num2 = 19;
				continue;
				IL_1376:
				num7++;
				num2 = 107;
				continue;
				IL_13A7:
				num2 = 16;
				continue;
				IL_13F8:
				num2 = 110;
			}
			return true;
			IL_031A:
			return true;
			IL_051D:
			sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("쮍\ue28f\ue091ﮓ\ue495뢗\ued99\uee9b\uf79d풟쮡쪣솥袧캩얫\udcad햯톱삳\ud9b5쪷쎹鲻\uddbd꾿곁냃ꏅꛇ뻉뿋", num), new object[0]);
			return false;
			IL_0E39:
			sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("쮍\ue28f\ue091ﮓ\ue495뢗\ued99\uee9b\uf79d풟쮡쪣솥袧캩얫\udcad햯톱삳\ud9b5쪷쎹鲻튽\ua9bf곁꿃", num), new object[0]);
			return false;
			IL_11CF:
			sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("쮍\ue28f\ue091ﮓ\ue495뢗\ued99\uee9b\uf79d풟쮡쪣솥袧캩얫\udcad햯톱삳\ud9b5쪷쎹鲻\uddbd꾿럁\uaac3닅", num), new object[0]);
			return false;
			IL_134E:
			if (false)
			{
			}
			return false;
			IL_13F3:
			sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("쮍\ue28f\ue091ﮓ\ue495뢗ﲙ\uf09b\ueb9d펟쪡춣좥쾧誩좫쾭쒯펱钳풵\uddb7\udcb9펻첽ꖿ\ue2c1ꃃ꿅뫇꿉꿋뫍뿏ꃑ귓\uf6d5꿗꣙뗛ꫝ藟", num), new object[0]);
			return false;
		}
		}
	}

	// Token: 0x06001855 RID: 6229 RVA: 0x001336F4 File Offset: 0x001326F4
	private bool ᜀ(ref spr\u242F A_0, sprᜃ A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				short num = A_1.ᜈ();
				A_0.ᜁ = A_1.ᜇ();
				A_0.ᜂ = A_1.ᜆ();
				A_0.ᜃ = (int)num;
				TiffType tiffType = A_1.ᜆ();
				int num2 = 82;
				for (;;)
				{
					string text;
					byte[] array20;
					switch (num2)
					{
					case 0:
						return false;
					case 1:
						if (num == -1)
						{
							num2 = 57;
							continue;
						}
						num2 = 67;
						continue;
					case 2:
					{
						if (num == 1)
						{
							num2 = 16;
							continue;
						}
						sprᨌ[] array = this.ᜃ(A_1.ᜇ());
						float[] array2 = array[0].ᜈ();
						num2 = 39;
						continue;
					}
					case 3:
						goto IL_08E5;
					case 4:
						if (A_1.ᜁ())
						{
							num2 = 47;
							continue;
						}
						num2 = 64;
						continue;
					case 5:
					{
						sprᨌ[] array3;
						text = array3[1].ToString();
						num2 = 79;
						continue;
					}
					case 6:
					{
						sprᨌ[] array4 = this.ᜃ(A_1.ᜇ());
						short num3 = array4[0].ᜄ();
						A_0.ᜄ = this.ᜀ(A_0.ᜂ, (int)num3);
						num2 = 21;
						continue;
					}
					case 7:
					{
						sprᨌ[] array5 = this.ᜃ(A_1.ᜇ());
						int num4 = array5[0].ᜋ();
						double[] array6 = array5[1].ᜏ();
						A_0.ᜃ = num4;
						num2 = 71;
						continue;
					}
					case 8:
						goto IL_0ADA;
					case 9:
						if (A_1.ᜁ())
						{
							num2 = 63;
							continue;
						}
						num2 = 61;
						continue;
					case 10:
					{
						float[] array7;
						if (!this.ᜀ(ref A_0, array7))
						{
							num2 = 43;
							continue;
						}
						return true;
					}
					case 11:
						num2 = 35;
						continue;
					case 12:
					{
						sprᨌ[] array8 = this.ᜃ(A_1.ᜇ());
						int num5 = array8[0].ᜋ();
						float[] array9 = array8[1].ᜈ();
						A_0.ᜃ = num5;
						num2 = 68;
						continue;
					}
					case 13:
					{
						if (num == -3)
						{
							num2 = 55;
							continue;
						}
						sprᨌ[] array10 = this.ᜃ(A_1.ᜇ());
						num = array10[0].ᜄ();
						byte[] array11 = array10[1].ᜉ();
						A_0.ᜃ = (int)num;
						num2 = 17;
						continue;
					}
					case 14:
						return false;
					case 15:
					{
						if (num == 1)
						{
							num2 = 19;
							continue;
						}
						sprᨌ[] array12 = this.ᜃ(A_1.ᜇ());
						float[] array13 = array12[0].ᜈ();
						num2 = 33;
						continue;
					}
					case 16:
					{
						float[] array7 = new float[1];
						sprᨌ[] array14 = this.ᜃ(A_1.ᜇ());
						array7[0] = array14[0].ᜇ();
						num2 = 10;
						continue;
					}
					case 17:
						goto IL_0297;
					case 18:
						if (A_1.ᜁ())
						{
							num2 = 11;
							continue;
						}
						num2 = 94;
						continue;
					case 19:
					{
						float[] array15 = new float[1];
						sprᨌ[] array16 = this.ᜃ(A_1.ᜇ());
						array15[0] = array16[0].ᜇ();
						num2 = 36;
						continue;
					}
					case 20:
					{
						double[] array17 = new double[1];
						sprᨌ[] array18 = this.ᜃ(A_1.ᜇ());
						array17[0] = array18[0].ᜁ();
						num2 = 45;
						continue;
					}
					case 21:
						goto IL_0D5A;
					case 22:
					{
						byte[] array19;
						if (!this.ᜀ(ref A_0, array19))
						{
							num2 = 70;
							continue;
						}
						return true;
					}
					case 23:
						if (!this.ᜀ(ref A_0, array20))
						{
							num2 = 49;
							continue;
						}
						return true;
					case 24:
						if (A_1.ᜁ())
						{
							num2 = 50;
							continue;
						}
						num2 = 2;
						continue;
					case 25:
					{
						sprᨌ[] array21 = this.ᜃ(A_1.ᜇ());
						int num6 = array21[0].ᜋ();
						float[] array22 = array21[1].ᜈ();
						A_0.ᜃ = num6;
						num2 = 97;
						continue;
					}
					case 26:
					{
						int[] array23;
						if (!this.ᜀ(ref A_0, array23))
						{
							num2 = 41;
							continue;
						}
						return true;
					}
					case 27:
					{
						double[] array6;
						if (!this.ᜀ(ref A_0, array6))
						{
							num2 = 96;
							continue;
						}
						return true;
					}
					case 28:
						if (A_1.ᜁ())
						{
							num2 = 90;
							continue;
						}
						num2 = 15;
						continue;
					case 29:
						return false;
					case 30:
					{
						if (num == -3)
						{
							num2 = 12;
							continue;
						}
						sprᨌ[] array24 = this.ᜃ(A_1.ᜇ());
						num = array24[0].ᜄ();
						float[] array9 = array24[1].ᜈ();
						A_0.ᜃ = (int)num;
						num2 = 89;
						continue;
					}
					case 31:
						goto IL_03D8;
					case 32:
					{
						if (num == -3)
						{
							num2 = 25;
							continue;
						}
						sprᨌ[] array25 = this.ᜃ(A_1.ᜇ());
						num = array25[0].ᜄ();
						float[] array22 = array25[1].ᜈ();
						A_0.ᜃ = (int)num;
						num2 = 77;
						continue;
					}
					case 33:
					{
						float[] array13;
						if (!this.ᜁ(ref A_0, array13))
						{
							num2 = 29;
							continue;
						}
						return true;
					}
					case 34:
						goto IL_0297;
					case 35:
					{
						if (num == -3)
						{
							num2 = 53;
							continue;
						}
						sprᨌ[] array26 = this.ᜃ(A_1.ᜇ());
						num = array26[0].ᜄ();
						int[] array23 = array26[1].ᜊ();
						A_0.ᜃ = (int)num;
						num2 = 93;
						continue;
					}
					case 36:
					{
						float[] array15;
						if (!this.ᜁ(ref A_0, array15))
						{
							num2 = 0;
							continue;
						}
						return true;
					}
					case 37:
						goto IL_0434;
					case 38:
						goto IL_03D1;
					case 39:
					{
						float[] array2;
						if (!this.ᜀ(ref A_0, array2))
						{
							num2 = 80;
							continue;
						}
						return true;
					}
					case 40:
					{
						sprᨌ[] array27 = this.ᜃ(A_1.ᜇ());
						int num7 = array27[0].ᜋ();
						byte[] array19 = array27[1].ᜉ();
						A_0.ᜃ = num7;
						num2 = 83;
						continue;
					}
					case 41:
						return false;
					case 42:
						num2 = 37;
						continue;
					case 43:
						return false;
					case 44:
					{
						float[] array22;
						if (!this.ᜁ(ref A_0, array22))
						{
							num2 = 91;
							continue;
						}
						return true;
					}
					case 45:
					{
						double[] array17;
						if (!this.ᜀ(ref A_0, array17))
						{
							num2 = 92;
							continue;
						}
						return true;
					}
					case 46:
						if (A_1.ᜁ())
						{
							num2 = 95;
							continue;
						}
						num2 = 86;
						continue;
					case 47:
						if (true)
						{
						}
						num2 = 85;
						continue;
					case 48:
						return false;
					case 49:
						return false;
					case 50:
						num2 = 30;
						continue;
					case 51:
					{
						byte[] array11;
						if (!this.ᜀ(ref A_0, array11))
						{
							num2 = 65;
							continue;
						}
						return true;
					}
					case 52:
					{
						short[] array28;
						if (!this.ᜀ(ref A_0, array28))
						{
							num2 = 78;
							continue;
						}
						return true;
					}
					case 53:
					{
						sprᨌ[] array29 = this.ᜃ(A_1.ᜇ());
						int num8 = array29[0].ᜋ();
						int[] array23 = array29[1].ᜊ();
						A_0.ᜃ = num8;
						num2 = 73;
						continue;
					}
					case 54:
					{
						int[] array30;
						if (!this.ᜀ(ref A_0, array30))
						{
							num2 = 75;
							continue;
						}
						return true;
					}
					case 55:
					{
						sprᨌ[] array31 = this.ᜃ(A_1.ᜇ());
						int num9 = array31[0].ᜋ();
						byte[] array11 = array31[1].ᜉ();
						A_0.ᜃ = num9;
						num2 = 34;
						continue;
					}
					case 56:
						return false;
					case 57:
					{
						sprᨌ[] array32 = this.ᜃ(A_1.ᜇ());
						num = array32[0].ᜄ();
						byte[] array19 = array32[1].ᜉ();
						A_0.ᜃ = (int)num;
						num2 = 98;
						continue;
					}
					case 58:
					{
						double[] array33;
						if (!this.ᜀ(ref A_0, array33))
						{
							num2 = 14;
							continue;
						}
						return true;
					}
					case 59:
					{
						float[] array9;
						if (!this.ᜀ(ref A_0, array9))
						{
							num2 = 99;
							continue;
						}
						return true;
					}
					case 60:
						goto IL_08E5;
					case 61:
					{
						if (num == 1)
						{
							num2 = 6;
							continue;
						}
						sprᨌ[] array34 = this.ᜃ(A_1.ᜇ());
						short[] array35 = array34[0].ᜀ();
						num2 = 74;
						continue;
					}
					case 62:
						goto IL_074E;
					case 63:
						num2 = 72;
						continue;
					case 64:
					{
						if (num == 1)
						{
							num2 = 20;
							continue;
						}
						sprᨌ[] array36 = this.ᜃ(A_1.ᜇ());
						double[] array33 = array36[0].ᜏ();
						num2 = 58;
						continue;
					}
					case 65:
						return false;
					case 66:
						return false;
					case 67:
					{
						if (num == -3)
						{
							num2 = 40;
							continue;
						}
						sprᨌ[] array37 = this.ᜃ(A_1.ᜇ());
						byte[] array19 = array37[0].ᜉ();
						num2 = 31;
						continue;
					}
					case 68:
						goto IL_0B05;
					case 69:
					{
						if (A_1.ᜁ())
						{
							num2 = 5;
							continue;
						}
						sprᨌ[] array3;
						text = array3[0].ToString();
						num2 = 62;
						continue;
					}
					case 70:
						return false;
					case 71:
						goto IL_0ADA;
					case 72:
					{
						if (num == -3)
						{
							num2 = 84;
							continue;
						}
						sprᨌ[] array38 = this.ᜃ(A_1.ᜇ());
						num = array38[0].ᜄ();
						short[] array28 = array38[1].ᜀ();
						A_0.ᜃ = (int)num;
						num2 = 60;
						continue;
					}
					case 73:
						goto IL_0603;
					case 74:
					{
						short[] array35;
						if (!this.ᜀ(ref A_0, array35))
						{
							num2 = 48;
							continue;
						}
						return true;
					}
					case 75:
						return false;
					case 76:
					{
						sprᨌ[] array39 = this.ᜃ(A_1.ᜇ());
						A_0.ᜄ = array39[0].ᜆ();
						num2 = 38;
						continue;
					}
					case 77:
						goto IL_0E69;
					case 78:
						return false;
					case 79:
						goto IL_074E;
					case 80:
						return false;
					case 81:
					{
						byte[] array40;
						if (!this.ᜀ(ref A_0, array40))
						{
							num2 = 66;
							continue;
						}
						return true;
					}
					case 82:
						switch (tiffType)
						{
						case TiffType.NOTYPE:
							return true;
						case TiffType.BYTE:
						case TiffType.SBYTE:
							num2 = 46;
							continue;
						case TiffType.ASCII:
						{
							sprᨌ[] array3 = this.ᜃ(A_1.ᜇ());
							num2 = 69;
							continue;
						}
						case TiffType.SHORT:
						case TiffType.SSHORT:
							num2 = 9;
							continue;
						case TiffType.LONG:
						case TiffType.SLONG:
						case TiffType.IFD:
							num2 = 18;
							continue;
						case TiffType.RATIONAL:
						case TiffType.SRATIONAL:
							num2 = 28;
							continue;
						case TiffType.UNDEFINED:
							num2 = 1;
							continue;
						case TiffType.FLOAT:
							num2 = 24;
							continue;
						case TiffType.DOUBLE:
							num2 = 4;
							continue;
						default:
							num2 = 42;
							continue;
						}
						break;
					case 83:
						goto IL_03D8;
					case 84:
					{
						sprᨌ[] array41 = this.ᜃ(A_1.ᜇ());
						int num10 = array41[0].ᜋ();
						short[] array28 = array41[1].ᜀ();
						A_0.ᜃ = num10;
						num2 = 3;
						continue;
					}
					case 85:
					{
						if (num == -3)
						{
							num2 = 7;
							continue;
						}
						sprᨌ[] array42 = this.ᜃ(A_1.ᜇ());
						num = array42[0].ᜄ();
						double[] array6 = array42[1].ᜏ();
						A_0.ᜃ = (int)num;
						num2 = 8;
						continue;
					}
					case 86:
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
							if (num == 1)
							{
								num2 = 87;
								continue;
							}
							sprᨌ[] array43 = this.ᜃ(A_1.ᜇ());
							byte[] array44 = array43[0].ᜉ();
							num2 = 88;
							continue;
						}
						}
						break;
					case 87:
					{
						byte[] array40 = new byte[1];
						sprᨌ[] array45 = this.ᜃ(A_1.ᜇ());
						array40[0] = array45[0].ᜂ();
						num2 = 81;
						continue;
					}
					case 88:
					{
						byte[] array44;
						if (!this.ᜀ(ref A_0, array44))
						{
							num2 = 56;
							continue;
						}
						return true;
					}
					case 89:
						goto IL_0B05;
					case 90:
						num2 = 32;
						continue;
					case 91:
						return false;
					case 92:
						return false;
					case 93:
						goto IL_0603;
					case 94:
					{
						if (num == 1)
						{
							num2 = 76;
							continue;
						}
						sprᨌ[] array46 = this.ᜃ(A_1.ᜇ());
						int[] array30 = array46[0].ᜊ();
						num2 = 54;
						continue;
					}
					case 95:
						num2 = 13;
						continue;
					case 96:
						return false;
					case 97:
						goto IL_0E69;
					case 98:
						goto IL_03D8;
					case 99:
						return false;
					}
					break;
					IL_0297:
					num2 = 51;
					continue;
					IL_03D8:
					num2 = 22;
					continue;
					IL_0603:
					num2 = 26;
					continue;
					IL_074E:
					byte[] bytes = sprὋ.\u171E.GetBytes(text);
					array20 = new byte[bytes.Length + 1];
					Buffer.BlockCopy(bytes, 0, array20, 0, bytes.Length);
					A_0.ᜃ = array20.Length;
					num2 = 23;
					continue;
					IL_08E5:
					num2 = 52;
					continue;
					IL_0ADA:
					num2 = 27;
					continue;
					IL_0B05:
					num2 = 59;
					continue;
					IL_0E69:
					num2 = 44;
				}
			}
			return false;
			IL_03D1:
			return true;
			IL_0434:
			return true;
			IL_0D5A:
			return true;
		}
	}

	// Token: 0x06001856 RID: 6230 RVA: 0x001345E0 File Offset: 0x001335E0
	private void ᜀ(TiffTag A_0, ref spr\u242F A_1, int A_2)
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
			A_1.ᜁ = A_0;
			A_1.ᜃ = 1;
			if ((long)A_2 > 65535L)
			{
				if (true)
				{
				}
				A_1.ᜂ = TiffType.LONG;
				A_1.ᜄ = (uint)A_2;
				return;
			}
			break;
		}
		A_1.ᜂ = TiffType.SHORT;
		A_1.ᜄ = this.ᜀ(TiffType.SHORT, A_2);
	}

	// Token: 0x06001857 RID: 6231 RVA: 0x00134660 File Offset: 0x00133660
	private void ᜀ(TiffTag A_0, ref spr\u242F A_1, short A_2)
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
		A_1.ᜁ = A_0;
		A_1.ᜃ = 1;
		A_1.ᜂ = TiffType.SHORT;
		A_1.ᜄ = this.ᜀ(TiffType.SHORT, (int)A_2);
	}

	// Token: 0x06001858 RID: 6232 RVA: 0x001346C4 File Offset: 0x001336C4
	private bool ᜁ(TiffTag A_0, ref spr\u242F A_1)
	{
		switch (0)
		{
		default:
		{
			short[] array;
			for (;;)
			{
				array = new short[(int)this.ᜣ.ᜏ];
				sprᨌ[] array2 = this.ᜃ(A_0);
				short num = array2[0].ᜄ();
				short num2 = 0;
				int num3 = 0;
				for (;;)
				{
					switch (num3)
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
							goto IL_0076;
						}
						break;
					case 1:
						goto IL_00A1;
					case 2:
						if (true)
						{
						}
						if (num2 >= this.ᜣ.ᜏ)
						{
							num3 = 1;
							continue;
						}
						array[(int)num2] = num;
						num2 += 1;
						num3 = 3;
						continue;
					case 3:
						goto IL_0076;
					}
					break;
					IL_0076:
					num3 = 2;
				}
			}
			IL_00A1:
			A_1.ᜁ = A_0;
			A_1.ᜂ = TiffType.SHORT;
			A_1.ᜃ = (int)this.ᜣ.ᜏ;
			return this.ᜀ(ref A_1, array);
		}
		}
	}

	// Token: 0x06001859 RID: 6233 RVA: 0x001347C4 File Offset: 0x001337C4
	private bool ᜀ(TiffType A_0, TiffTag A_1, ref spr\u242F A_2)
	{
		switch (0)
		{
		default:
		{
			double[] array;
			for (;;)
			{
				if (true)
				{
				}
				array = new double[(int)this.ᜣ.ᜏ];
				sprᨌ[] array2 = this.ᜃ(A_1);
				double num = array2[0].ᜁ();
				short num2 = 0;
				int num3 = 2;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_00A1;
					case 1:
						goto IL_007E;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							goto IL_007E;
						}
						break;
					case 3:
						if (num2 >= this.ᜣ.ᜏ)
						{
							num3 = 0;
							continue;
						}
						array[(int)num2] = num;
						num2 += 1;
						num3 = 1;
						continue;
					}
					break;
					IL_007E:
					num3 = 3;
				}
			}
			IL_00A1:
			return this.ᜀ(A_0, A_1, ref A_2, (int)this.ᜣ.ᜏ, array);
		}
		}
	}

	// Token: 0x0600185A RID: 6234 RVA: 0x001348B0 File Offset: 0x001338B0
	private bool ᜀ(TiffTag A_0, ref spr\u242F A_1)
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
		short[] array = new short[2];
		sprᨌ[] array2 = this.ᜃ(A_0);
		array[0] = array2[0].ᜄ();
		array[1] = array2[1].ᜄ();
		A_1.ᜁ = A_0;
		A_1.ᜂ = TiffType.SHORT;
		A_1.ᜃ = 2;
		return this.ᜀ(ref A_1, array);
	}

	// Token: 0x0600185B RID: 6235 RVA: 0x00134938 File Offset: 0x00133938
	private bool ᜀ(TiffTag A_0, ref spr\u242F A_1, int A_2, short[][] A_3)
	{
		uint u173A;
		for (;;)
		{
			A_1.ᜁ = A_0;
			A_1.ᜂ = TiffType.SHORT;
			A_1.ᜃ = 1 << (int)this.ᜣ.ᜈ;
			u173A = this.\u173A;
			int num = 0;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_009B;
				case 1:
					if (num >= A_2)
					{
						goto IL_00AA;
					}
					num2 = 2;
					continue;
				case 2:
					if (true)
					{
					}
					if (!this.ᜀ(ref A_1, A_3[num], A_1.ᜃ))
					{
						num2 = 5;
						continue;
					}
					num++;
					num2 = 0;
					continue;
				case 3:
					goto IL_009B;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00AA;
					}
					goto Block_2;
				case 5:
					return false;
				}
				break;
				IL_009B:
				num2 = 1;
				continue;
				IL_00AA:
				num2 = 4;
			}
		}
		return false;
		Block_2:
		if (false)
		{
		}
		A_1.ᜃ *= A_2;
		A_1.ᜄ = u173A;
		return true;
	}

	// Token: 0x0600185C RID: 6236 RVA: 0x00134A3C File Offset: 0x00133A3C
	private bool ᜀ(ref spr\u242F A_0, byte[] A_1)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (A_0.ᜃ >= 3)
				{
					num = 18;
					continue;
				}
				goto IL_00F7;
			case 1:
				A_0.ᜄ |= (uint)((uint)A_1[2] << 8);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_010C;
				default:
					if (false)
					{
					}
					num = 10;
					continue;
				}
				break;
			case 2:
				A_0.ᜄ = (uint)((uint)A_1[0] << 24);
				num = 7;
				continue;
			case 4:
				A_0.ᜄ |= (uint)((uint)A_1[1] << 16);
				num = 20;
				continue;
			case 5:
				if (this.\u1735.ᜄ == 19789)
				{
					num = 2;
					continue;
				}
				A_0.ᜄ = (uint)A_1[0];
				num = 9;
				continue;
			case 6:
				A_0.ᜄ |= (uint)((uint)A_1[1] << 8);
				num = 13;
				continue;
			case 7:
				if (A_0.ᜃ >= 2)
				{
					num = 4;
					continue;
				}
				goto IL_0194;
			case 8:
				goto IL_0192;
			case 9:
				if (A_0.ᜃ >= 2)
				{
					num = 6;
					continue;
				}
				goto IL_0082;
			case 10:
				goto IL_0273;
			case 11:
				if (A_0.ᜃ == 4)
				{
					goto IL_010C;
				}
				return true;
			case 12:
				if (A_0.ᜃ == 4)
				{
					num = 17;
					continue;
				}
				return true;
			case 13:
				goto IL_0082;
			case 14:
				if (A_0.ᜃ >= 3)
				{
					num = 1;
					continue;
				}
				goto IL_0273;
			case 15:
				goto IL_00F7;
			case 16:
				A_0.ᜄ |= (uint)((uint)A_1[3] << 24);
				num = 21;
				continue;
			case 17:
				A_0.ᜄ |= (uint)A_1[3];
				if (true)
				{
				}
				num = 8;
				continue;
			case 18:
				A_0.ᜄ |= (uint)((uint)A_1[2] << 16);
				num = 15;
				continue;
			case 19:
				num = 5;
				continue;
			case 20:
				goto IL_0194;
			case 21:
				goto IL_01D8;
			}
			if (A_0.ᜃ <= 4)
			{
				num = 19;
				continue;
			}
			goto IL_029B;
			IL_0082:
			num = 0;
			continue;
			IL_00F7:
			num = 11;
			continue;
			IL_010C:
			num = 16;
			continue;
			IL_0194:
			num = 14;
			continue;
			IL_0273:
			num = 12;
		}
		return true;
		IL_0192:
		IL_01D8:
		return true;
		IL_029B:
		return this.ᜀ(ref A_0, A_1, A_0.ᜃ);
	}

	// Token: 0x0600185D RID: 6237 RVA: 0x00134CF4 File Offset: 0x00133CF4
	private bool ᜀ(ref spr\u242F A_0, short[] A_1)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.\u1735.ᜄ == 19789)
				{
					num = 1;
					continue;
				}
				A_0.ᜄ = (uint)A_1[0] & 65535U;
				num = 8;
				continue;
			case 1:
				A_0.ᜄ = (uint)((uint)A_1[0] << 16);
				num = 5;
				continue;
			case 2:
				if (true)
				{
				}
				num = 0;
				continue;
			case 4:
				return true;
			case 5:
				if (A_0.ᜃ == 2)
				{
					num = 6;
					continue;
				}
				return true;
			case 6:
				A_0.ᜄ |= (uint)A_1[1] & 65535U;
				num = 9;
				continue;
			case 7:
				A_0.ᜄ |= (uint)((uint)A_1[1] << 16);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0155;
				default:
					if (false)
					{
					}
					num = 4;
					continue;
				}
				break;
			case 8:
				if (A_0.ᜃ == 2)
				{
					num = 7;
					continue;
				}
				return true;
			case 9:
				return true;
			}
			if (A_0.ᜃ > 2)
			{
				goto IL_0155;
			}
			num = 2;
		}
		return true;
		IL_0155:
		return this.ᜀ(ref A_0, A_1, A_0.ᜃ);
	}

	// Token: 0x0600185E RID: 6238 RVA: 0x00134E68 File Offset: 0x00133E68
	private bool ᜀ(ref spr\u242F A_0, int[] A_1)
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
			if (A_0.ᜃ == 1)
			{
				A_0.ᜄ = (uint)A_1[0];
				return true;
			}
			break;
		}
		return this.ᜀ(ref A_0, A_1, A_0.ᜃ);
	}

	// Token: 0x0600185F RID: 6239 RVA: 0x00134ECC File Offset: 0x00133ECC
	private bool ᜀ(ref spr\u242F A_0, uint[] A_1)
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
		int[] array = new int[A_1.Length];
		Buffer.BlockCopy(A_1, 0, array, 0, A_1.Length * 4);
		return this.ᜀ(ref A_0, array);
	}

	// Token: 0x06001860 RID: 6240 RVA: 0x00134F28 File Offset: 0x00133F28
	private bool ᜁ(ref spr\u242F A_0, float[] A_1)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			int[] array;
			for (;;)
			{
				array = new int[2 * A_0.ᜃ];
				int num2 = 0;
				int num3 = 12;
				for (;;)
				{
					float num4;
					int num5;
					int num6;
					switch (num3)
					{
					case 0:
						if (num4 > 0f)
						{
							num3 = 7;
							continue;
						}
						goto IL_00EE;
					case 1:
						goto IL_01BD;
					case 2:
						goto IL_01BD;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num3 = 10;
							continue;
						}
						break;
					case 4:
						sprὋ.ᜀ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("ꚃﶅ뢇\uf789꺋뒍낏\udb91望\uf095\uf797\ue899\uf19bﾝ풟쮡쮣좥袧용쎫\uddad쒯銱쎳쒵톷캹햻킽ꞿ\ue2c1닃Ʂ\ua4c7뿉꧋\ueecd\uf8cf꧑\ue5d3\uecd5鿗ꟙ\uf5dbﻝ臟釡쓣컥鷧蓩鿫蟭韯鳱釳鋵퇷\udaf9껻뿽哿䬁䬃䠅䤇䘉", num), new object[]
						{
							this.ᜂ(A_0.ᜁ).ᜅ(),
							num4
						});
						num4 = 0f;
						num3 = 1;
						continue;
					case 5:
						if (A_0.ᜂ == TiffType.RATIONAL)
						{
							num3 = 4;
							continue;
						}
						num4 = -num4;
						num5 = -1;
						num3 = 2;
						continue;
					case 6:
						goto IL_0193;
					case 7:
						num3 = 17;
						continue;
					case 8:
						goto IL_01B8;
					case 9:
						goto IL_00EE;
					case 10:
						if ((long)num6 >= 268435456L)
						{
							num3 = 9;
							continue;
						}
						num4 *= 8f;
						num6 *= 8;
						if (true)
						{
						}
						num3 = 15;
						continue;
					case 11:
						if (num4 < 268435460f)
						{
							num3 = 3;
							continue;
						}
						goto IL_00EE;
					case 12:
						goto IL_0193;
					case 13:
						num3 = 5;
						continue;
					case 14:
						if (num2 >= A_0.ᜃ)
						{
							num3 = 8;
							continue;
						}
						num5 = 1;
						num4 = A_1[num2];
						num3 = 16;
						continue;
					case 15:
						goto IL_0091;
					case 16:
						if (num4 < 0f)
						{
							num3 = 13;
							continue;
						}
						goto IL_01BD;
					case 17:
						goto IL_0091;
					}
					break;
					IL_0091:
					num3 = 11;
					continue;
					IL_00EE:
					array[2 * num2] = (int)((double)num5 * ((double)num4 + 0.5));
					array[2 * num2 + 1] = num6;
					num2++;
					num3 = 6;
					continue;
					IL_0193:
					num3 = 14;
					continue;
					IL_01BD:
					num6 = 1;
					num3 = 0;
				}
			}
			IL_01B8:
			return this.ᜀ(ref A_0, array, 2 * A_0.ᜃ);
		}
		}
	}

	// Token: 0x06001861 RID: 6241 RVA: 0x001351CC File Offset: 0x001341CC
	private bool ᜀ(ref spr\u242F A_0, float[] A_1)
	{
		if (true)
		{
		}
		if (A_0.ᜃ == 1)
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
				A_0.ᜄ = BitConverter.ToUInt32(BitConverter.GetBytes(A_1[0]), 0);
				return true;
			}
		}
		return this.ᜀ(ref A_0, A_1, A_0.ᜃ);
	}

	// Token: 0x06001862 RID: 6242 RVA: 0x0013523C File Offset: 0x0013423C
	private bool ᜀ(ref spr\u242F A_0, double[] A_1)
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
		return this.ᜀ(ref A_0, A_1, A_0.ᜃ);
	}

	// Token: 0x06001863 RID: 6243 RVA: 0x00135288 File Offset: 0x00134288
	private bool ᜀ(TiffType A_0, TiffTag A_1, ref spr\u242F A_2, int A_3, double[] A_4)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				A_2.ᜁ = A_1;
				A_2.ᜂ = A_0;
				A_2.ᜃ = A_3;
				flag = false;
				int num = 25;
				for (;;)
				{
					float[] array;
					int num5;
					switch (num)
					{
					case 0:
						goto IL_0280;
					case 1:
						if (!this.ᜀ(ref A_2, A_4))
						{
							num = 32;
							continue;
						}
						goto IL_0418;
					case 2:
						goto IL_027B;
					case 3:
						if (!this.ᜀ(ref A_2, array))
						{
							num = 17;
							continue;
						}
						goto IL_0418;
					case 4:
						goto IL_0369;
					case 5:
						goto IL_026D;
					case 6:
						goto IL_02CD;
					case 7:
						goto IL_03F2;
					case 8:
						num = 18;
						continue;
					case 9:
						num = 5;
						continue;
					case 10:
						goto IL_0137;
					case 11:
						goto IL_03F2;
					case 12:
					{
						int num2;
						if (num2 >= A_3)
						{
							num = 15;
							continue;
						}
						byte[] array2;
						array2[num2] = (byte)A_4[num2];
						num2++;
						num = 19;
						continue;
					}
					case 13:
						num = 20;
						continue;
					case 14:
						goto IL_0356;
					case 15:
						num = 23;
						continue;
					case 16:
					{
						int num3;
						if (num3 < A_3)
						{
							int[] array3;
							array3[num3] = (int)A_4[num3];
							num3++;
							num = 10;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_011A;
						default:
							if (false)
							{
							}
							num = 13;
							continue;
						}
						break;
					}
					case 17:
						if (true)
						{
						}
						flag = true;
						num = 30;
						continue;
					case 18:
					{
						short[] array4;
						if (!this.ᜀ(ref A_2, array4))
						{
							num = 26;
							continue;
						}
						goto IL_0418;
					}
					case 19:
						goto IL_02CD;
					case 20:
					{
						int[] array3;
						if (!this.ᜀ(ref A_2, array3))
						{
							num = 24;
							continue;
						}
						goto IL_0418;
					}
					case 21:
						goto IL_0280;
					case 22:
						num = 3;
						continue;
					case 23:
					{
						byte[] array2;
						if (!this.ᜀ(ref A_2, array2))
						{
							num = 28;
							continue;
						}
						goto IL_0418;
					}
					case 24:
						flag = true;
						num = 14;
						continue;
					case 25:
						switch (A_0)
						{
						case TiffType.BYTE:
						case TiffType.SBYTE:
						{
							byte[] array2 = new byte[A_3];
							int num2 = 0;
							num = 6;
							continue;
						}
						case TiffType.ASCII:
						case TiffType.RATIONAL:
						case TiffType.UNDEFINED:
						case TiffType.SRATIONAL:
							goto IL_026D;
						case TiffType.SHORT:
						case TiffType.SSHORT:
						{
							short[] array4 = new short[A_3];
							int num4 = 0;
							num = 21;
							continue;
						}
						case TiffType.LONG:
						case TiffType.SLONG:
						{
							int[] array3 = new int[A_3];
							int num3 = 0;
							num = 31;
							continue;
						}
						case TiffType.FLOAT:
							goto IL_011A;
						case TiffType.DOUBLE:
							num = 1;
							continue;
						default:
							num = 9;
							continue;
						}
						break;
					case 26:
						flag = true;
						num = 4;
						continue;
					case 27:
					{
						int num4;
						if (num4 >= A_3)
						{
							num = 8;
							continue;
						}
						short[] array4;
						array4[num4] = (short)A_4[num4];
						num4++;
						num = 0;
						continue;
					}
					case 28:
						flag = true;
						num = 34;
						continue;
					case 29:
						goto IL_020B;
					case 30:
						goto IL_01B9;
					case 31:
						goto IL_0137;
					case 32:
						flag = true;
						num = 29;
						continue;
					case 33:
						if (num5 >= A_3)
						{
							num = 22;
							continue;
						}
						array[num5] = (float)A_4[num5];
						num5++;
						num = 11;
						continue;
					case 34:
						goto IL_0240;
					}
					break;
					IL_011A:
					array = new float[A_3];
					num5 = 0;
					num = 7;
					continue;
					IL_0137:
					num = 16;
					continue;
					IL_026D:
					flag = true;
					num = 2;
					continue;
					IL_0280:
					num = 27;
					continue;
					IL_02CD:
					num = 12;
					continue;
					IL_03F2:
					num = 33;
				}
			}
			IL_01B9:
			IL_020B:
			IL_0240:
			IL_027B:
			IL_0356:
			IL_0369:
			IL_0418:
			return !flag;
		}
		}
	}

	// Token: 0x06001864 RID: 6244 RVA: 0x001356B4 File Offset: 0x001346B4
	private bool ᜁ(ref spr\u242F A_0)
	{
		switch (0)
		{
		default:
		{
			int num2;
			for (;;)
			{
				int num = (int)(this.ᜣ.ᜏ - this.ᜣ.\u171E);
				num2 = 1;
				bool flag = false;
				int num3 = 1 << (int)this.ᜣ.ᜈ;
				int num4 = 1;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						if (sprὋ.ᜀ(this.ᜣ.ᜪ[0], this.ᜣ.ᜪ[1], num3) != 0)
						{
							num4 = 12;
							continue;
						}
						goto IL_01E6;
					case 1:
						if (num >= 0)
						{
							num4 = 4;
							continue;
						}
						goto IL_00EC;
					case 2:
						goto IL_0158;
					case 3:
						if (num > 2)
						{
							num4 = 11;
							continue;
						}
						goto IL_00CB;
					case 4:
						num4 = 3;
						continue;
					case 5:
						num2 = 3;
						num4 = 10;
						continue;
					case 6:
						if (sprὋ.ᜀ(this.ᜣ.ᜪ[0], this.ᜣ.ᜪ[2], num3) != 0)
						{
							goto IL_011D;
						}
						flag = true;
						num4 = 9;
						continue;
					case 7:
						if (num != 2)
						{
							num4 = 14;
							continue;
						}
						goto IL_0181;
					case 8:
						if (flag)
						{
							num4 = 13;
							continue;
						}
						goto IL_01E6;
					case 9:
						goto IL_00CB;
					case 10:
						goto IL_00CB;
					case 11:
						goto IL_00EC;
					case 12:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_011D;
						default:
							if (false)
							{
							}
							num2 = 3;
							num4 = 2;
							continue;
						}
						break;
					case 13:
						goto IL_0181;
					case 14:
						num4 = 8;
						continue;
					}
					break;
					IL_00CB:
					num4 = 7;
					continue;
					IL_00EC:
					num4 = 6;
					continue;
					IL_011D:
					num4 = 5;
					continue;
					IL_0181:
					num4 = 0;
				}
			}
			IL_0158:
			IL_01E6:
			if (true)
			{
			}
			return this.ᜀ(TiffTag.TRANSFERFUNCTION, ref A_0, num2, this.ᜣ.ᜪ);
		}
		}
	}

	// Token: 0x06001865 RID: 6245 RVA: 0x001358C8 File Offset: 0x001348C8
	private bool ᜀ(ref spr\u242F A_0)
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
		A_0.ᜁ = TiffTag.INKNAMES;
		A_0.ᜂ = TiffType.ASCII;
		byte[] bytes = sprὋ.\u171E.GetBytes(this.ᜣ.ᜬ);
		A_0.ᜃ = bytes.Length;
		return this.ᜀ(ref A_0, bytes);
	}

	// Token: 0x06001866 RID: 6246 RVA: 0x00135940 File Offset: 0x00134940
	private bool ᜀ(ref spr\u242F A_0, byte[] A_1, int A_2)
	{
		int num = 16;
		for (;;)
		{
			IL_002B:
			A_0.ᜄ = this.\u173A;
			A_2 = A_0.ᜃ * sprὋ.ᜁ(A_0.ᜂ);
			for (;;)
			{
				IL_004E:
				if (true)
				{
				}
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00CA;
					case 1:
						if (!this.ᜀ((long)((ulong)A_0.ᜄ)))
						{
							goto IL_00CC;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_004E;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					case 2:
						if (this.ᜀ(A_1, 0, A_2))
						{
							num2 = 0;
							continue;
						}
						goto IL_00CC;
					case 3:
						num2 = 2;
						continue;
					}
					goto IL_002B;
				}
			}
		}
		IL_00CA:
		this.\u173A += (uint)((A_2 + 1) & -2);
		return true;
		IL_00CC:
		sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("쮍\ue28f\ue091ﮓ\ue495뢗\ued99\uee9b\uf79d풟쮡쪣솥袧캩춫\udaad톯銱튳\ud9b5쪷骹\udabbힽꖿ껁ꃃ\ue6c5\ueac7뇉ﳋ돍\uf2cf", num), new object[] { this.ᜂ(A_0.ᜁ).ᜅ() });
		return false;
	}

	// Token: 0x06001867 RID: 6247 RVA: 0x00135A58 File Offset: 0x00134A58
	private bool ᜀ(ref spr\u242F A_0, short[] A_1, int A_2)
	{
		if (true)
		{
		}
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0037;
				default:
					goto IL_0066;
				}
				break;
			case 2:
				sprὋ.ᜀ(A_1, A_2);
				num = 1;
				continue;
			}
			goto IL_0024;
			IL_0037:
			num = 2;
			continue;
			IL_0024:
			if ((this.ᜡ & TiffFlags.SWAB) == TiffFlags.SWAB)
			{
				goto IL_0037;
			}
			goto IL_006E;
		}
		IL_0066:
		if (false)
		{
		}
		IL_006E:
		int num2 = A_2 * 2;
		byte[] array = new byte[num2];
		sprὋ.ᜀ(A_1, 0, A_2, array, 0);
		return this.ᜀ(ref A_0, array, num2);
	}

	// Token: 0x06001868 RID: 6248 RVA: 0x00135AFC File Offset: 0x00134AFC
	private bool ᜀ(ref spr\u242F A_0, int[] A_1, int A_2)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_002F;
				default:
					goto IL_005E;
				}
				break;
			case 1:
				sprὋ.ᜀ(A_1, A_2);
				num = 0;
				continue;
			}
			goto IL_001C;
			IL_002F:
			num = 1;
			continue;
			IL_001C:
			if ((this.ᜡ & TiffFlags.SWAB) == TiffFlags.SWAB)
			{
				goto IL_002F;
			}
			goto IL_006E;
		}
		IL_005E:
		if (true)
		{
		}
		if (false)
		{
		}
		IL_006E:
		int num2 = A_2 * 4;
		byte[] array = new byte[num2];
		sprὋ.ᜀ(A_1, 0, A_2, array, 0);
		return this.ᜀ(ref A_0, array, num2);
	}

	// Token: 0x06001869 RID: 6249 RVA: 0x00135BA4 File Offset: 0x00134BA4
	private bool ᜀ(ref spr\u242F A_0, float[] A_1, int A_2)
	{
		int[] array;
		for (;;)
		{
			IL_0022:
			array = new int[A_2];
			int num = 0;
			for (;;)
			{
				IL_002B:
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0035;
					case 1:
						goto IL_0035;
					case 2:
					{
						if (true)
						{
						}
						if (num >= A_2)
						{
							num2 = 3;
							continue;
						}
						byte[] bytes = BitConverter.GetBytes(A_1[num]);
						array[num] = BitConverter.ToInt32(bytes, 0);
						num++;
						num2 = 1;
						continue;
					}
					case 3:
						goto IL_006D;
					}
					goto IL_0022;
					IL_0035:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_002B;
					default:
						if (false)
						{
						}
						num2 = 2;
						break;
					}
				}
			}
		}
		IL_006D:
		return this.ᜀ(ref A_0, array, A_2);
	}

	// Token: 0x0600186A RID: 6250 RVA: 0x00135C50 File Offset: 0x00134C50
	private bool ᜀ(ref spr\u242F A_0, double[] A_1, int A_2)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0037;
				default:
					goto IL_0066;
				}
				break;
			case 2:
				sprὋ.ᜀ(A_1, A_2);
				num = 1;
				continue;
			}
			goto IL_001C;
			IL_0037:
			num = 2;
			continue;
			IL_001C:
			if (true)
			{
			}
			if ((this.ᜡ & TiffFlags.SWAB) == TiffFlags.SWAB)
			{
				goto IL_0037;
			}
			goto IL_006E;
		}
		IL_0066:
		if (false)
		{
		}
		IL_006E:
		byte[] array = new byte[A_2 * 8];
		Buffer.BlockCopy(A_1, 0, array, 0, array.Length);
		return this.ᜀ(ref A_0, array, A_2 * 8);
	}

	// Token: 0x0600186B RID: 6251 RVA: 0x00135CF8 File Offset: 0x00134CF8
	private bool ᜂ()
	{
		int num = 3;
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜢ = (uint)((this.ᜀ(0L, SeekOrigin.End) + 1L) & -2L);
				uint num2 = this.ᜢ;
				int num3 = 24;
				for (;;)
				{
					short num6;
					switch (num3)
					{
					case 0:
						goto IL_0521;
					case 1:
						goto IL_0438;
					case 2:
						if ((this.ᜡ & TiffFlags.INSUBIFD) == TiffFlags.INSUBIFD)
						{
							num3 = 6;
							continue;
						}
						num3 = 13;
						continue;
					case 3:
						goto IL_01EF;
					case 4:
						if (true)
						{
						}
						if ((this.ᜡ & TiffFlags.SWAB) == TiffFlags.SWAB)
						{
							num3 = 29;
							continue;
						}
						goto IL_0406;
					case 5:
						goto IL_0499;
					case 6:
						this.ᜀ((long)((ulong)this.\u173C), SeekOrigin.Begin);
						num3 = 26;
						continue;
					case 7:
						goto IL_033C;
					case 8:
						if (this.\u173B != 0)
						{
							num3 = 20;
							continue;
						}
						this.ᜡ &= ~TiffFlags.INSUBIFD;
						num3 = 18;
						continue;
					case 9:
					{
						long num4 = this.ᜀ(0L, SeekOrigin.Current);
						this.ᜀ(num4 - 4L, SeekOrigin.Begin);
						num3 = 25;
						continue;
					}
					case 10:
						goto IL_0269;
					case 11:
						this.\u1735.ᜆ = this.ᜢ;
						this.ᜀ(4L, SeekOrigin.Begin);
						num3 = 12;
						continue;
					case 12:
						if (!this.ᜂ((int)num2))
						{
							num3 = 7;
							continue;
						}
						return true;
					case 13:
					{
						if (this.\u1735.ᜆ == 0U)
						{
							num3 = 11;
							continue;
						}
						uint num5 = this.\u1735.ᜆ;
						num3 = 27;
						continue;
					}
					case 14:
					{
						uint num5;
						sprὋ.ᜀ(ref num5);
						num3 = 21;
						continue;
					}
					case 15:
						sprὋ.ᜀ(ref num2);
						num3 = 5;
						continue;
					case 16:
						if (!this.ᜁ(out num6))
						{
							num3 = 0;
							continue;
						}
						num3 = 4;
						continue;
					case 17:
					{
						uint num5;
						if (num5 == 0U)
						{
							num3 = 9;
							continue;
						}
						goto IL_010C;
					}
					case 18:
						goto IL_02A6;
					case 19:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0152;
						default:
						{
							if (false)
							{
							}
							uint num5;
							if (this.ᜀ((long)((ulong)num5)))
							{
								num3 = 31;
								continue;
							}
							goto IL_0467;
						}
						}
						break;
					case 20:
						this.\u173C += 4U;
						num3 = 23;
						continue;
					case 21:
						goto IL_03E3;
					case 22:
					{
						uint num5;
						if (!this.ᜁ(out num5))
						{
							num3 = 1;
							continue;
						}
						num3 = 30;
						continue;
					}
					case 23:
						goto IL_0373;
					case 24:
						if ((this.ᜡ & TiffFlags.SWAB) == TiffFlags.SWAB)
						{
							num3 = 15;
							continue;
						}
						goto IL_0499;
					case 25:
						if (!this.ᜂ((int)num2))
						{
							num3 = 10;
							continue;
						}
						return true;
					case 26:
						if (!this.ᜂ((int)num2))
						{
							num3 = 3;
							continue;
						}
						goto IL_0152;
					case 27:
						goto IL_010C;
					case 28:
						goto IL_0406;
					case 29:
						sprὋ.ᜀ(ref num6);
						num3 = 28;
						continue;
					case 30:
						if ((this.ᜡ & TiffFlags.SWAB) == TiffFlags.SWAB)
						{
							num3 = 14;
							continue;
						}
						goto IL_03E3;
					case 31:
						num3 = 16;
						continue;
					}
					break;
					IL_010C:
					num3 = 19;
					continue;
					IL_0152:
					this.\u173B -= 1;
					num3 = 8;
					continue;
					IL_03E3:
					num3 = 17;
					continue;
					IL_0406:
					this.ᜀ((long)(num6 * 12), SeekOrigin.Current);
					num3 = 22;
					continue;
					IL_0499:
					num3 = 2;
				}
			}
			IL_01EF:
			sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("\ued80\uea82\ueb84\uec86춈\ue28aﾌ\uea8e\uf290\ue792杖\ue596\ue098", num), PdfNamedAction.b("婢뎂\uf884붆ꦈ캊ﾌﶎﺐ\ue192떔\ue096\ueb98\uf29a\ue99c\uf69e쾠쒢薤\uf4a6\udca8즪\ue4ac\ue9ae\uf5b0鎲톴\udeb6쮸\udeba\udebc쮾껀뇂별\ue7c6ꗈꋊꏌ\ua4ce", num), new object[] { this.ᜟ });
			return false;
			IL_0269:
			sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("\ued80\uea82\ueb84\uec86춈\ue28aﾌ\uea8e\uf290\ue792杖\ue596\ue098", num), PdfNamedAction.b("쒀\uf182\uf784\ue886ﮈꮊ戴ﶎ\uf890\ue792ﲔ練ﺘ뮚列\uf69e펠욢욤펦욨\ud9aa풬辮\uddb0\udab2\udbb4\udcb6", num), new object[0]);
			return false;
			IL_02A6:
			return true;
			IL_033C:
			sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("쒀\uf182\uf784\ue886ﮈꮊ戴ﶎ\uf890\ue792ﲔ練ﺘ뮚즜횞\ue7a0\ue5a2薤쾦첨쪪즬쪮쎰", num), new object[0]);
			return false;
			IL_0373:
			return true;
			IL_0438:
			sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("\ued80\uea82\ueb84\uec86춈\ue28aﾌ\uea8e\uf290\ue792杖\ue596\ue098", num), PdfNamedAction.b("쒀\uf182\uf784\ue886ﮈꮊ\ueb8c\uea8e\ue590\uf092ﶔﺖ\uf798ﲚ붜ﮞ좠톢삤쒦\udda8쒪\udfac횮醰\udfb2\udcb4\ud9b6트", num), new object[0]);
			return false;
			IL_0467:
			sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("\ued80\uea82\ueb84\uec86춈\ue28aﾌ\uea8e\uf290\ue792杖\ue596\ue098", num), PdfNamedAction.b("쒀\uf182\uf784\ue886ﮈꮊ\ueb8c\uea8e\ue590\uf092ﶔﺖ\uf798ﲚ붜ﮞ좠톢삤쒦\udda8쒪\udfac횮醰킲\udab4슶ힸ쾺", num), new object[0]);
			return false;
			IL_0521:
			goto IL_0467;
		}
	}

	// Token: 0x0600186C RID: 6252 RVA: 0x0013622C File Offset: 0x0013522C
	private int ᜁ(int A_0, int A_1, string A_2)
	{
		int num = 1;
		int num2;
		for (;;)
		{
			IL_001D:
			num2 = A_0 + A_1;
			for (;;)
			{
				if (true)
				{
				}
				int num3 = 0;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (num2 - A_0 != A_1)
						{
							num3 = 2;
							continue;
						}
						return num2;
					case 1:
						goto IL_0077;
					case 2:
						sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("㙾\uef80\uf782\ue084\ue086\uec88力권\ue08e\ue790\uf692\ue794\uf196\uf598\uf49a\uea9c뾞좠춢薤\udca6馨횪", num), new object[] { A_2 });
						num2 = 0;
						num3 = 1;
						continue;
					}
					goto IL_001D;
				}
				IL_0077:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_008D;
				}
			}
		}
		IL_008D:
		if (false)
		{
		}
		return num2;
	}

	// Token: 0x0600186D RID: 6253 RVA: 0x001362DC File Offset: 0x001352DC
	private int ᜀ(int A_0, int A_1, string A_2)
	{
		int num = 15;
		int num2;
		for (;;)
		{
			num2 = A_0 * A_1;
			int num3 = 4;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					return num2;
				case 1:
					goto IL_003F;
				case 2:
					if (num2 / A_1 == A_0)
					{
						return num2;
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
						num3 = 3;
						continue;
					}
					break;
				case 3:
					sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("쒌\ue18e\ue590\uf692\uf294\uf296\ueb98뮚\uf29c\ue99e쒠톢쎤쮦욨\udcaa趬욮\udfb0鎲캴螶쒸", num), new object[] { A_2 });
					num2 = 0;
					num3 = 0;
					continue;
				case 4:
					if (A_1 != 0)
					{
						num3 = 1;
						continue;
					}
					return num2;
				}
				break;
				IL_003F:
				num3 = 2;
			}
		}
		return num2;
	}

	// Token: 0x0600186E RID: 6254 RVA: 0x001363B0 File Offset: 0x001353B0
	internal int \u1714()
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			ushort num3;
			ushort num4;
			int num5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (!this.\u1717())
					{
						num2 = 8;
						continue;
					}
					goto IL_0158;
				case 1:
					num2 = 0;
					continue;
				case 2:
					if (this.ᜣ.ᜋ == Photometric.YCBCR)
					{
						num2 = 1;
						continue;
					}
					goto IL_0158;
				case 3:
					goto IL_01DF;
				case 4:
					goto IL_018F;
				case 6:
					goto IL_011E;
				case 7:
					num2 = 2;
					continue;
				case 8:
				{
					sprᨌ[] array = this.ᜃ(TiffTag.YCBCRSUBSAMPLING);
					num3 = array[0].ᜅ();
					num4 = array[1].ᜅ();
					if (true)
					{
					}
					num2 = 9;
					continue;
				}
				case 9:
					if (num3 * num4 == 0)
					{
						num2 = 3;
						continue;
					}
					goto IL_0070;
				}
				if (this.ᜣ.\u1718 == PlanarConfig.CONTIG)
				{
					num2 = 7;
					continue;
				}
				num5 = this.ᜣ.ᜁ;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_009A;
				default:
					if (false)
					{
					}
					num2 = 6;
					continue;
				}
				IL_0158:
				num5 = this.ᜀ(this.ᜣ.ᜁ, (int)this.ᜣ.ᜏ, PdfNamedAction.b("쒏\udb91튓킕쮗蓮ﶛ\uf09d첟쮡쪣쎥ﮧ쎩횫쮭", num));
				num2 = 4;
			}
			IL_0070:
			return ((this.ᜣ.ᜁ + (int)num3 - 1) / (int)num3 * (int)(num3 * num4 + 2) * (int)this.ᜣ.ᜈ + 7) / 8 / (int)num4;
			IL_009A:
			sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("\ud98fﲑ\ue293\uf795\uf497\uf399\uf89b뺝烈\ue1a1욣\ue5a5\udaa7誩\udfab\udbad튯솱햳\udbb5좷횹햻킽ꞿ", num), new object[0]);
			return 0;
			IL_011E:
			IL_018F:
			goto IL_01E4;
			IL_01DF:
			goto IL_009A;
			IL_01E4:
			return sprὋ.ᜊ(this.ᜀ(num5, (int)this.ᜣ.ᜈ, PdfNamedAction.b("쒏\udb91튓킕쮗蓮ﶛ\uf09d첟쮡쪣쎥ﮧ쎩횫쮭", num)));
		}
		}
	}

	// Token: 0x0600186F RID: 6255 RVA: 0x001365C8 File Offset: 0x001355C8
	internal int ᜰ()
	{
		int num = 16;
		int num2;
		for (;;)
		{
			IL_001D:
			num2 = this.ᜀ((int)this.ᜣ.ᜈ, this.ᜣ.ᜁ, PdfNamedAction.b("\uda8d\ud98f풑튓얕ﮗﮙ\uf29b\uf29d즟첡솣\uf5a5솧킩즫", num));
			for (;;)
			{
				if (true)
				{
				}
				int num3 = 1;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						num2 = this.ᜀ(num2, (int)this.ᜣ.ᜏ, PdfNamedAction.b("\uda8d\ud98f풑튓얕ﮗﮙ\uf29b\uf29d즟첡솣\uf5a5솧킩즫", num));
						num3 = 2;
						continue;
					case 1:
						if (this.ᜣ.\u1718 == PlanarConfig.CONTIG)
						{
							num3 = 0;
							continue;
						}
						goto IL_00C4;
					case 2:
						goto IL_009C;
					}
					goto IL_001D;
				}
				IL_009C:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_00B2;
				}
			}
		}
		IL_00B2:
		if (false)
		{
		}
		IL_00C4:
		return sprὋ.ᜊ(num2);
	}

	// Token: 0x06001870 RID: 6256 RVA: 0x001366A0 File Offset: 0x001356A0
	private static sprᜃ[] ᜁ(out int A_0)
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
		A_0 = sprὋ.\u171C.Length;
		return sprὋ.\u171C;
	}

	// Token: 0x06001871 RID: 6257 RVA: 0x001366EC File Offset: 0x001356EC
	private static sprᜃ[] ᜀ(out int A_0)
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
		A_0 = sprὋ.\u171D.Length;
		return sprὋ.\u171D;
	}

	// Token: 0x06001872 RID: 6258 RVA: 0x00136738 File Offset: 0x00135738
	private void ᜀ(sprᜃ[] A_0, int A_1)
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
		this.ᝀ = 0;
		this.ᜁ(A_0, A_1);
	}

	// Token: 0x06001873 RID: 6259 RVA: 0x00136784 File Offset: 0x00135784
	private TiffType ᜁ()
	{
		for (;;)
		{
			int num = sprὋ.ᜊ((int)this.ᜣ.ᜈ);
			SampleFormat sampleFormat = this.ᜣ.ᜉ;
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num != 4)
					{
						num2 = 4;
						continue;
					}
					return TiffType.FLOAT;
				case 1:
					if (num > 2)
					{
						num2 = 11;
						continue;
					}
					return TiffType.SHORT;
				case 2:
					return TiffType.SLONG;
				case 3:
					return TiffType.UNDEFINED;
				case 4:
					return TiffType.DOUBLE;
				case 5:
					if (num > 1)
					{
						num2 = 12;
						continue;
					}
					return TiffType.BYTE;
				case 6:
					num2 = 3;
					continue;
				case 7:
					switch (sampleFormat)
					{
					case SampleFormat.UINT:
						num2 = 5;
						continue;
					case SampleFormat.INT:
						num2 = 10;
						continue;
					case SampleFormat.IEEEFP:
						num2 = 0;
						continue;
					case SampleFormat.VOID:
						return TiffType.UNDEFINED;
					default:
						num2 = 6;
						continue;
					}
					break;
				case 8:
					num2 = 9;
					continue;
				case 9:
					if (num <= 2)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_015A;
						}
					}
					num2 = 2;
					continue;
				case 10:
					if (num > 1)
					{
						if (true)
						{
						}
						num2 = 8;
						continue;
					}
					return TiffType.SBYTE;
				case 11:
					return TiffType.LONG;
				case 12:
					num2 = 1;
					continue;
				}
				break;
			}
		}
		return TiffType.LONG;
		IL_015A:
		if (false)
		{
		}
		return TiffType.SSHORT;
	}

	// Token: 0x06001874 RID: 6260 RVA: 0x001368F4 File Offset: 0x001358F4
	private static sprᜃ ᜀ(TiffTag A_0, TiffType A_1)
	{
		int num = 12;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		sprᜃ sprᜃ = new sprᜃ(A_0, -3, -3, A_1, 65, true, true, null);
		sprᜃ.ᜀ(string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("\ude89\ued8b\ue98d낏\ue991꒓\ueb95", num), new object[] { A_0 }));
		return sprᜃ;
	}

	// Token: 0x06001875 RID: 6261 RVA: 0x0013697C File Offset: 0x0013597C
	internal static int ᜀ(TiffType A_0)
	{
		for (;;)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_001E;
					}
					if (false)
					{
					}
					num = 1;
					continue;
				case 1:
					return 0;
				case 2:
					goto IL_001E;
				}
				break;
				IL_001E:
				switch (A_0)
				{
				case TiffType.BYTE:
				case TiffType.ASCII:
				case TiffType.SBYTE:
				case TiffType.UNDEFINED:
					return 1;
				case TiffType.SHORT:
				case TiffType.SSHORT:
					return 2;
				case TiffType.LONG:
				case TiffType.RATIONAL:
				case TiffType.SLONG:
				case TiffType.SRATIONAL:
				case TiffType.FLOAT:
				case TiffType.IFD:
					return 4;
				case TiffType.DOUBLE:
					return 8;
				default:
					if (true)
					{
					}
					num = 0;
					break;
				}
			}
		}
		return 4;
	}

	// Token: 0x06001876 RID: 6262 RVA: 0x00136A34 File Offset: 0x00135A34
	private sprὋ()
	{
		this.ᜮ = 0;
		this.ᜯ = sprὋ.PostDecodeMethodType.pdmNone;
		this.ᜆ();
		this.ᝅ = new spr\u1C31();
		if (sprὋ.\u1718 == null)
		{
			sprὋ.\u1718 = new spr\u2325();
		}
	}

	// Token: 0x06001877 RID: 6263 RVA: 0x00136A80 File Offset: 0x00135A80
	private void ᜀ(bool A_0)
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜭ();
				num = 5;
				continue;
			case 1:
				if (true)
				{
				}
				this.ᝇ.Dispose();
				num = 3;
				continue;
			case 2:
				return;
			case 3:
				goto IL_0086;
			case 5:
				if (this.ᝇ != null)
				{
					num = 1;
					continue;
				}
				goto IL_00C9;
			case 6:
				num = 7;
				continue;
			case 7:
				if (A_0)
				{
					num = 0;
					continue;
				}
				goto IL_00C9;
			}
			if (this.ᝆ)
			{
				break;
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
				num = 6;
				continue;
			}
			IL_00C9:
			this.ᝆ = true;
			num = 2;
			continue;
			IL_0086:
			goto IL_00C9;
		}
	}

	// Token: 0x06001878 RID: 6264 RVA: 0x00136B6C File Offset: 0x00135B6C
	private bool ᜀ(out long A_0)
	{
		int num = 7;
		switch (0)
		{
		default:
			for (;;)
			{
				A_0 = -1L;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0184:
					num2 = 40;
					break;
				default:
					if (false)
					{
					}
					num2 = 1;
					break;
				}
				for (;;)
				{
					int num5;
					int num8;
					int num9;
					int[] array;
					switch (num2)
					{
					case 0:
					{
						bool flag = false;
						int num3 = 0;
						num2 = 5;
						continue;
					}
					case 1:
					{
						if (this.ᜠ == 0)
						{
							num2 = 29;
							continue;
						}
						int num4 = 0;
						num5 = 0;
						num2 = 37;
						continue;
					}
					case 2:
					{
						short num6;
						if (!this.ᜀ(num6))
						{
							num2 = 24;
							continue;
						}
						num2 = 25;
						continue;
					}
					case 3:
					{
						int num4;
						short num6 = (short)num4;
						sprὋ.ᜀ(ref num6);
						int num7 = (int)A_0;
						sprὋ.ᜂ(ref num7);
						A_0 = (long)num7;
						num2 = 28;
						continue;
					}
					case 4:
						if ((this.\u173A & 1U) != 0U)
						{
							num2 = 21;
							continue;
						}
						goto IL_0250;
					case 5:
						goto IL_02C1;
					case 6:
						goto IL_0127;
					case 7:
					{
						sprᜃ sprᜃ;
						if (sprᜃ.ᜄ() != 65)
						{
							num2 = 43;
							continue;
						}
						goto IL_0127;
					}
					case 8:
						goto IL_04D6;
					case 9:
					{
						int num4;
						short num6 = (short)num4;
						A_0 = (long)((ulong)this.ᜱ);
						num2 = 42;
						continue;
					}
					case 10:
						goto IL_04D6;
					case 11:
						goto IL_0329;
					case 12:
						goto IL_0127;
					case 13:
					{
						sprᜃ sprᜃ;
						if (sprᜃ.ᜄ() == 65)
						{
							num2 = 0;
							continue;
						}
						num2 = 18;
						continue;
					}
					case 14:
					{
						if (num8 <= 0)
						{
							num2 = 9;
							continue;
						}
						sprᜃ sprᜃ = this.\u173F[num9];
						num2 = 13;
						continue;
					}
					case 15:
						goto IL_03DD;
					case 16:
						goto IL_0677;
					case 17:
						return false;
					case 18:
					{
						sprᜃ sprᜃ;
						if (sprὋ.ᜀ(array, sprᜃ.ᜄ()))
						{
							num2 = 16;
							continue;
						}
						goto IL_0127;
					}
					case 19:
					{
						int num3;
						if (num3 >= this.ᜣ.ᜭ)
						{
							num2 = 34;
							continue;
						}
						bool flag;
						sprᜃ sprᜃ;
						flag |= this.ᜣ.ᜮ[num3].ᜀ == sprᜃ;
						num3++;
						num2 = 31;
						continue;
					}
					case 20:
						if (!this.ᜂ((int)A_0))
						{
							num2 = 35;
							continue;
						}
						return true;
					case 21:
						this.\u173A += 1U;
						num2 = 44;
						continue;
					case 22:
						num2 = 32;
						continue;
					case 23:
						if (this.\u1712(num5))
						{
							num2 = 22;
							continue;
						}
						goto IL_03DD;
					case 24:
						goto IL_045D;
					case 25:
					{
						spr\u242F[] array2;
						int num10;
						if (!this.ᜀ(array2, num10 / 12))
						{
							num2 = 26;
							continue;
						}
						num2 = 20;
						continue;
					}
					case 26:
						sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("삄\uf586ﮈ\ue48aﾌ꾎\ue690\ue192ﲔ\ue396\uf098\uf59a煮뾞얠쪢\ud7a4슦쪨\udfaa슬\uddae좰鎲횴\ud8b6ힸ쾺\ud8bc톾뗀냂", num), new object[0]);
						num2 = 17;
						continue;
					case 27:
						goto IL_048D;
					case 28:
						goto IL_0429;
					case 29:
						return true;
					case 30:
					{
						short num6;
						int num11;
						if (num11 >= (int)num6)
						{
							num2 = 3;
							continue;
						}
						spr\u242F[] array2;
						spr\u242F spr_u242F = array2[num11];
						short num12 = (short)spr_u242F.ᜁ;
						sprὋ.ᜀ(ref num12);
						spr_u242F.ᜁ = (TiffTag)((ushort)num12);
						num12 = (short)spr_u242F.ᜂ;
						sprὋ.ᜀ(ref num12);
						spr_u242F.ᜂ = (TiffType)num12;
						sprὋ.ᜂ(ref spr_u242F.ᜃ);
						sprὋ.ᜀ(ref spr_u242F.ᜄ);
						num11++;
						num2 = 8;
						continue;
					}
					case 31:
						goto IL_02C1;
					case 32:
						if (num5 != 65)
						{
							num2 = 39;
							continue;
						}
						goto IL_03DD;
					case 33:
					{
						if (true)
						{
						}
						int num4;
						num4 += ((num5 < 5) ? 2 : 1);
						num2 = 15;
						continue;
					}
					case 34:
						num2 = 41;
						continue;
					case 35:
						goto IL_0488;
					case 36:
					{
						int num11 = 0;
						num2 = 10;
						continue;
					}
					case 37:
						goto IL_048D;
					case 38:
						if (num5 > 127)
						{
							num2 = 45;
							continue;
						}
						num2 = 23;
						continue;
					case 39:
						num2 = 33;
						continue;
					case 40:
						num2 = 12;
						continue;
					case 41:
					{
						bool flag;
						if (!flag)
						{
							goto IL_0184;
						}
						goto IL_0677;
					}
					case 42:
						if ((this.ᜡ & TiffFlags.SWAB) == TiffFlags.SWAB)
						{
							num2 = 36;
							continue;
						}
						goto IL_0429;
					case 43:
					{
						sprᜃ sprᜃ;
						sprὋ.ᜁ(array, sprᜃ.ᜄ());
						num2 = 6;
						continue;
					}
					case 44:
						goto IL_0250;
					case 45:
					{
						int num4;
						num4 += this.ᜣ.ᜭ;
						int num10 = num4 * 12;
						spr\u242F[] array2 = new spr\u242F[num4];
						this.ᜢ = (uint)((this.ᜀ(0L, SeekOrigin.End) + 1L) & -2L);
						this.\u173A = this.ᜢ + 2U + (uint)num10 + 4U;
						num2 = 4;
						continue;
					}
					case 46:
						goto IL_0329;
					}
					break;
					IL_0127:
					num8--;
					num9++;
					num2 = 11;
					continue;
					IL_0250:
					this.ᜀ((long)((ulong)this.\u173A), SeekOrigin.Begin);
					array = new int[4];
					Buffer.BlockCopy(this.ᜣ.ᜀ, 0, array, 0, 16);
					num9 = 0;
					num8 = this.ᝀ;
					num2 = 46;
					continue;
					IL_02C1:
					num2 = 19;
					continue;
					IL_0329:
					num2 = 14;
					continue;
					IL_03DD:
					num5++;
					num2 = 27;
					continue;
					IL_0429:
					this.ᜀ((long)((ulong)this.ᜢ), SeekOrigin.Begin);
					num2 = 2;
					continue;
					IL_048D:
					num2 = 38;
					continue;
					IL_04D6:
					num2 = 30;
					continue;
					IL_0677:
					num2 = 7;
				}
			}
			return true;
			IL_045D:
			sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("삄\uf586ﮈ\ue48aﾌ꾎\ue690\ue192ﲔ\ue396\uf098\uf59a煮뾞얠쪢\ud7a4슦쪨\udfaa슬\uddae좰鎲횴\ud8b6첸햺즼", num), new object[0]);
			return false;
			IL_0488:
			sprὋ.ᜁ(this, this.ᜮ, this.ᜟ, PdfNamedAction.b("삄\uf586ﮈ\ue48aﾌ꾎\ue690\ue192ﲔ\ue396\uf098\uf59a煮뾞얠쪢\ud7a4슦쪨\udfaa슬\uddae좰鎲\ud9b4\udeb6ힸ킺", num), new object[0]);
			return false;
		}
	}

	// Token: 0x06001879 RID: 6265 RVA: 0x0013721C File Offset: 0x0013621C
	internal static void ᜀ(ref uint A_0)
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
		byte[] array = new byte[]
		{
			(byte)A_0,
			(byte)(A_0 >> 8),
			(byte)(A_0 >> 16),
			(byte)(A_0 >> 24)
		};
		byte b = array[3];
		array[3] = array[0];
		array[0] = b;
		b = array[2];
		array[2] = array[1];
		array[1] = b;
		A_0 = (uint)(array[0] & byte.MaxValue);
		A_0 += (uint)((uint)(array[1] & byte.MaxValue) << 8);
		A_0 += (uint)((uint)(array[2] & byte.MaxValue) << 16);
		A_0 += (uint)((uint)array[3] << 24);
	}

	// Token: 0x0600187A RID: 6266 RVA: 0x001372D4 File Offset: 0x001362D4
	internal static uint[] ᜀ(uint[] A_0, int A_1, int A_2)
	{
		uint[] array;
		for (;;)
		{
			for (;;)
			{
				array = new uint[A_2];
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return array;
					case 1:
						if (A_0 != null)
						{
							num = 2;
							continue;
						}
						return array;
					case 2:
					{
						int num2 = Math.Min(A_1, A_2);
						Buffer.BlockCopy(A_0, 0, array, 0, num2 * 4);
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
							continue;
						}
						break;
					}
					}
					break;
				}
			}
		}
		return array;
	}

	// Token: 0x0600187B RID: 6267 RVA: 0x00137360 File Offset: 0x00136360
	internal static sprᜃ[] ᜀ(sprᜃ[] A_0, int A_1, int A_2)
	{
		sprᜃ[] array;
		for (;;)
		{
			for (;;)
			{
				array = new sprᜃ[A_2];
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_006E;
					case 1:
						if (A_0 != null)
						{
							num = 2;
							continue;
						}
						return array;
					case 2:
					{
						int num2 = Math.Min(A_1, A_2);
						Array.Copy(A_0, array, num2);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					}
					}
					break;
				}
			}
		}
		IL_006E:
		if (true)
		{
		}
		return array;
	}

	// Token: 0x0600187C RID: 6268 RVA: 0x001373E8 File Offset: 0x001363E8
	internal static spr៥[] ᜀ(spr៥[] A_0, int A_1, int A_2)
	{
		spr៥[] array;
		for (;;)
		{
			for (;;)
			{
				array = new spr៥[A_2];
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return array;
					case 1:
					{
						if (true)
						{
						}
						int num2 = Math.Min(A_1, A_2);
						Array.Copy(A_0, array, num2);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					}
					case 2:
						if (A_0 != null)
						{
							num = 1;
							continue;
						}
						return array;
					}
					break;
				}
			}
		}
		return array;
	}

	// Token: 0x0600187D RID: 6269 RVA: 0x00137470 File Offset: 0x00136470
	internal bool ᜀ(Compression A_0)
	{
		spr\u22FB spr_u22FB;
		for (;;)
		{
			for (;;)
			{
				spr_u22FB = this.ᜂ(A_0);
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0070;
					case 1:
						spr_u22FB = this.ᝃ[0];
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					case 2:
						if (true)
						{
						}
						if (spr_u22FB == null)
						{
							num = 1;
							continue;
						}
						goto IL_0072;
					}
					break;
				}
			}
		}
		IL_0070:
		IL_0072:
		this.\u173E = spr_u22FB.ᜁ();
		this.ᜡ &= ~(TiffFlags.NOBITREV | TiffFlags.NOREADRAW);
		this.ᜨ = spr_u22FB;
		return spr_u22FB.ᜀ();
	}

	// Token: 0x0600187E RID: 6270 RVA: 0x0013751C File Offset: 0x0013651C
	private void ᜁ(byte[] A_0, int A_1, int A_2)
	{
		switch (this.ᜯ)
		{
		case sprὋ.PostDecodeMethodType.pdmSwab16Bit:
			sprὋ.ᜉ(A_0, A_1, A_2);
			return;
		case sprὋ.PostDecodeMethodType.pdmSwab24Bit:
			sprὋ.ᜈ(A_0, A_1, A_2);
			return;
		case sprὋ.PostDecodeMethodType.pdmSwab32Bit:
			sprὋ.ᜇ(A_0, A_1, A_2);
			return;
		case sprὋ.PostDecodeMethodType.pdmSwab64Bit:
			sprὋ.ᜆ(A_0, A_1, A_2);
			return;
		default:
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0049;
				}
			}
			IL_0049:
			if (true)
			{
			}
			if (false)
			{
			}
			return;
		}
	}

	// Token: 0x0600187F RID: 6271 RVA: 0x0013759C File Offset: 0x0013659C
	private bool ᜁ(string A_0)
	{
		while ((this.ᜡ & TiffFlags.BEENWRITING) != TiffFlags.BEENWRITING)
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
				return this.ᜀ(false, A_0);
			}
		}
		if (true)
		{
		}
		return true;
	}

	// Token: 0x06001880 RID: 6272 RVA: 0x001375F0 File Offset: 0x001365F0
	private bool ᜀ(string A_0)
	{
		while ((this.ᜡ & TiffFlags.BEENWRITING) != TiffFlags.BEENWRITING)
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
				return this.ᜀ(true, A_0);
			}
		}
		if (true)
		{
		}
		return true;
	}

	// Token: 0x06001881 RID: 6273 RVA: 0x00137644 File Offset: 0x00136644
	private void ᜀ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.ᜪ != null)
				{
					return;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					num = 2;
					continue;
				}
				break;
			case 2:
				goto IL_004D;
			case 3:
				num = 0;
				continue;
			case 4:
				return;
			}
			if ((this.ᜡ & TiffFlags.BUFFERSETUP) == TiffFlags.BUFFERSETUP)
			{
				if (true)
				{
				}
				num = 3;
				continue;
			}
			IL_004D:
			this.ᜇ(null, -1);
			num = 4;
		}
	}

	// Token: 0x06001882 RID: 6274 RVA: 0x001376EC File Offset: 0x001366EC
	private bool ᜀ(byte[] A_0, int A_1, int A_2)
	{
		int num = 8;
		bool flag;
		try
		{
			this.ᝈ.ᜁ(this.ᜮ, A_0, A_1, A_2);
		}
		catch (Exception)
		{
			sprὋ.ᜀ(this, PdfNamedAction.b("\uf185慎\ue389\uf88b\ueb8d\udf8f\ud991", num), PdfNamedAction.b("삅\ue987\ue389\ue08b\ueb8d\uf48f늑\ue093秊뢗\ued99\uee9b\uf79d풟잡蒣\udda5颧\ud7a9貫청즯욱톳억", num), new object[] { A_2 });
			flag = false;
			goto IL_0061;
		}
		IL_0057:
		if (true)
		{
		}
		return true;
		IL_0061:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0057;
		}
		if (false)
		{
		}
		return flag;
	}

	// Token: 0x06001883 RID: 6275 RVA: 0x00137794 File Offset: 0x00136794
	private bool ᜀ(sprℰ A_0)
	{
		bool flag;
		for (;;)
		{
			IL_0020:
			flag = this.ᜀ(A_0.ᜄ);
			for (;;)
			{
				IL_002E:
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (flag)
						{
							num = 1;
							continue;
						}
						return flag;
					case 1:
						flag = this.ᜂ((int)A_0.ᜆ);
						num = 4;
						continue;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_002E;
						default:
							if (false)
							{
							}
							if (flag)
							{
								num = 5;
								continue;
							}
							goto IL_0077;
						}
						break;
					case 3:
						goto IL_0077;
					case 4:
						return flag;
					case 5:
						flag = this.ᜀ(A_0.ᜅ);
						num = 3;
						continue;
					}
					goto IL_0020;
					IL_0077:
					if (true)
					{
					}
					num = 0;
				}
			}
		}
		return flag;
	}

	// Token: 0x06001884 RID: 6276 RVA: 0x00137864 File Offset: 0x00136864
	private bool ᜀ(spr\u242F[] A_0, int A_1)
	{
		bool flag;
		for (;;)
		{
			flag = true;
			int num = 0;
			int num2 = 13;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0130;
				case 1:
					flag = this.ᜂ(A_0[num].ᜃ);
					num2 = 11;
					continue;
				case 2:
					goto IL_0055;
				case 3:
					if (num >= A_1)
					{
						num2 = 10;
						continue;
					}
					flag = this.ᜀ((short)A_0[num].ᜁ);
					num2 = 12;
					continue;
				case 4:
					if (flag)
					{
						if (true)
						{
						}
						num2 = 8;
						continue;
					}
					return flag;
				case 5:
					flag = this.ᜂ((int)A_0[num].ᜄ);
					num2 = 2;
					continue;
				case 6:
					if (flag)
					{
						num2 = 1;
						continue;
					}
					goto IL_0075;
				case 7:
					goto IL_016B;
				case 8:
					goto IL_0073;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0073;
					default:
						if (false)
						{
						}
						flag = this.ᜀ((short)A_0[num].ᜂ);
						num2 = 7;
						continue;
					}
					break;
				case 10:
					return flag;
				case 11:
					goto IL_0075;
				case 12:
					if (flag)
					{
						num2 = 9;
						continue;
					}
					goto IL_016B;
				case 13:
					goto IL_0130;
				case 14:
					if (flag)
					{
						num2 = 5;
						continue;
					}
					goto IL_0055;
				}
				break;
				IL_0055:
				num2 = 4;
				continue;
				IL_0073:
				num++;
				num2 = 0;
				continue;
				IL_0075:
				num2 = 14;
				continue;
				IL_0130:
				num2 = 3;
				continue;
				IL_016B:
				num2 = 6;
			}
		}
		return flag;
	}

	// Token: 0x06001885 RID: 6277 RVA: 0x001379FC File Offset: 0x001369FC
	private bool ᜀ(short A_0)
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
		return this.ᜀ(new byte[]
		{
			(byte)A_0,
			(byte)(A_0 >> 8)
		}, 0, 2);
	}

	// Token: 0x06001886 RID: 6278 RVA: 0x00137A54 File Offset: 0x00136A54
	private bool ᜂ(int A_0)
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
		return this.ᜀ(new byte[]
		{
			(byte)A_0,
			(byte)(A_0 >> 8),
			(byte)(A_0 >> 16),
			(byte)(A_0 >> 24)
		}, 0, 4);
	}

	// Token: 0x06001887 RID: 6279 RVA: 0x00137ABC File Offset: 0x00136ABC
	private bool ᜁ(int A_0)
	{
		for (;;)
		{
			if (true)
			{
			}
			if (!this.\u1712(A_0))
			{
				return false;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0029;
			}
		}
		IL_0029:
		if (false)
		{
		}
		return this.ᜣ.ᜂ == 0;
	}

	// Token: 0x06001888 RID: 6280 RVA: 0x00137B14 File Offset: 0x00136B14
	private bool ᜀ(int A_0)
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
		uint[] array = sprὋ.ᜀ(this.ᜣ.ᜢ, this.ᜣ.ᜡ, this.ᜣ.ᜡ + A_0);
		uint[] array2 = sprὋ.ᜀ(this.ᜣ.ᜣ, this.ᜣ.ᜡ, this.ᜣ.ᜡ + A_0);
		this.ᜣ.ᜢ = array;
		this.ᜣ.ᜣ = array2;
		Array.Clear(this.ᜣ.ᜢ, this.ᜣ.ᜡ, A_0);
		Array.Clear(this.ᜣ.ᜣ, this.ᜣ.ᜡ, A_0);
		this.ᜣ.ᜡ += A_0;
		return true;
	}

	// Token: 0x06001889 RID: 6281 RVA: 0x00137C08 File Offset: 0x00136C08
	private bool ᜀ(int A_0, byte[] A_1, int A_2, int A_3)
	{
		int num = 4;
		int num2 = 10;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (this.ᜣ.ᜢ[A_0] != 0U)
				{
					num2 = 15;
					continue;
				}
				goto IL_018E;
			case 1:
				if (this.\u1739 == 0U)
				{
					num2 = 6;
					continue;
				}
				goto IL_0141;
			case 2:
				if (this.ᜣ.ᜣ[A_0] != 0U)
				{
					num2 = 5;
					continue;
				}
				goto IL_018E;
			case 3:
				goto IL_008A;
			case 4:
				goto IL_0166;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00B6;
				default:
					if (false)
					{
					}
					num2 = 0;
					continue;
				}
				break;
			case 6:
				goto IL_00FB;
			case 7:
				num2 = 9;
				continue;
			case 8:
				num2 = 1;
				continue;
			case 9:
				if (!this.ᜀ((long)((ulong)this.ᜣ.ᜢ[A_0])))
				{
					num2 = 11;
					continue;
				}
				goto IL_008A;
			case 11:
				goto IL_027C;
			case 12:
				goto IL_00B6;
			case 13:
				if ((ulong)this.ᜣ.ᜣ[A_0] >= (ulong)((long)A_3))
				{
					num2 = 7;
					continue;
				}
				goto IL_018E;
			case 14:
				if (!this.ᜀ(A_1, A_2, A_3))
				{
					num2 = 4;
					continue;
				}
				goto IL_0281;
			case 15:
				num2 = 13;
				continue;
			}
			if (this.ᜣ.ᜢ[A_0] != 0U)
			{
				if (true)
				{
				}
				num2 = 8;
				continue;
			}
			goto IL_00FB;
			IL_008A:
			this.\u1739 = this.ᜣ.ᜢ[A_0];
			this.ᜣ.ᜣ[A_0] = 0U;
			num2 = 12;
			continue;
			IL_00FB:
			num2 = 2;
			continue;
			IL_0141:
			num2 = 14;
			continue;
			IL_00B6:
			goto IL_0141;
			IL_018E:
			this.ᜣ.ᜢ[A_0] = (uint)this.ᜀ(0L, SeekOrigin.End);
			num2 = 3;
		}
		IL_0166:
		sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("\ue381\uf483\uf685\ued87\ue489\ue88b\uda8dﾏ솑\ue093\ue495\uf197\uea99", num), PdfNamedAction.b("햁\uf683\uef85ﲇ\uef89겋\ueb8d\ue28f\ue091ﮓ\ue495뢗ﮙ\ue89b뺝펟송얣좥쒧쎩슫쮭邯즱蒳쮵", num), new object[] { this.ᜤ });
		return false;
		IL_027C:
		sprὋ.ᜁ(this, this.ᜮ, PdfNamedAction.b("\ue381\uf483\uf685\ued87\ue489\ue88b\uda8dﾏ솑\ue093\ue495\uf197\uea99", num), PdfNamedAction.b("톁\ue183\ue385\ue387ꪉ\ue98bﲍ\ue28f\ufd91\ue693뚕聯\uee99벛\ued9d쎟쎡쪣쪥솧쒩즫躭쮯花즳", num), new object[] { this.ᜤ });
		return false;
		IL_0281:
		this.\u1739 += (uint)A_3;
		this.ᜣ.ᜣ[A_0] += (uint)A_3;
		return true;
	}

	// Token: 0x0600188A RID: 6282 RVA: 0x00137EC8 File Offset: 0x00136EC8
	internal bool ᜥ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 9;
				continue;
			case 1:
				if (!this.ᜀ(this.ᜣ.ᜍ))
				{
					num = 0;
					continue;
				}
				goto IL_006B;
			case 2:
				IL_0008:
				break;
			case 3:
				goto IL_0066;
			case 4:
				sprὋ.ᜂ(this.ᜪ, this.ᜭ);
				num = 8;
				continue;
			case 5:
				return false;
			case 6:
				num = 1;
				continue;
			case 7:
				if (!this.ᜀ(this.ᜧ() ? this.ᜦ : this.ᜥ, this.ᜪ, 0, this.ᜭ))
				{
					num = 5;
					continue;
				}
				this.ᜭ = 0;
				this.ᜬ = 0;
				num = 3;
				continue;
			case 8:
				goto IL_006B;
			case 9:
				if ((this.ᜡ & TiffFlags.NOBITREV) != TiffFlags.NOBITREV)
				{
					num = 4;
					continue;
				}
				goto IL_006B;
			}
			if (this.ᜭ > 0)
			{
				num = 6;
				continue;
			}
			break;
			IL_006B:
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0008;
			default:
				if (false)
				{
				}
				num = 7;
				break;
			}
		}
		IL_0066:
		return true;
	}

	// Token: 0x0600188B RID: 6283 RVA: 0x0013803C File Offset: 0x0013703C
	private static bool ᜁ(spr\u23C0 A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				short[][] array = A_0.ᜪ;
				array[0] = null;
				array[1] = null;
				array[2] = null;
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						if (true)
						{
						}
						int num2;
						array[1] = new short[num2];
						Buffer.BlockCopy(array[0], 0, array[1], 0, array[0].Length * 2);
						array[2] = new short[num2];
						Buffer.BlockCopy(array[0], 0, array[2], 0, array[0].Length * 2);
						num = 5;
						continue;
					}
					case 1:
						if (A_0.ᜏ - A_0.\u171E > 1)
						{
							num = 0;
							continue;
						}
						goto IL_0197;
					case 2:
						goto IL_0169;
					case 3:
						num = 1;
						continue;
					case 4:
					{
						if (A_0.ᜈ >= 30)
						{
							num = 7;
							continue;
						}
						int num2 = 1 << (int)A_0.ᜈ;
						array[0] = new short[num2];
						array[0][0] = 0;
						int num3 = 1;
						num = 8;
						continue;
					}
					case 5:
						goto IL_013C;
					case 6:
					{
						int num2;
						int num3;
						if (num3 >= num2)
						{
							num = 3;
							continue;
						}
						double num4 = (double)num3 / ((double)num2 - 1.0);
						array[0][num3] = (short)Math.Floor(65535.0 * Math.Pow(num4, 2.2) + 0.5);
						num3++;
						num = 2;
						continue;
					}
					case 7:
						return false;
					case 8:
						goto IL_0169;
					}
					break;
					IL_0169:
					num = 6;
				}
			}
			return false;
			IL_013C:
			IL_0197:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_013C;
			default:
				if (false)
				{
				}
				return true;
			}
			break;
		}
	}

	// Token: 0x0600188C RID: 6284 RVA: 0x00138200 File Offset: 0x00137200
	private static void ᜀ(spr\u23C0 A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				A_0.ᜩ = new float[6];
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_010F;
					case 1:
						goto IL_010F;
					case 2:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_010F;
						default:
							goto IL_00C0;
						}
						break;
					case 3:
					{
						if (A_0.ᜋ == Photometric.YCBCR)
						{
							num = 2;
							continue;
						}
						int num2 = 0;
						num = 0;
						continue;
					}
					case 4:
						return;
					case 5:
					{
						int num2;
						if (num2 >= 3)
						{
							num = 4;
							continue;
						}
						A_0.ᜩ[2 * num2] = 0f;
						A_0.ᜩ[2 * num2 + 1] = (float)((1L << (int)A_0.ᜈ) - 1L);
						num2++;
						num = 1;
						continue;
					}
					}
					break;
					IL_010F:
					num = 5;
				}
			}
			IL_00C0:
			if (false)
			{
			}
			A_0.ᜩ[0] = 0f;
			A_0.ᜩ[1] = (A_0.ᜩ[3] = (A_0.ᜩ[5] = 255f));
			A_0.ᜩ[2] = (A_0.ᜩ[4] = 128f);
			return;
		}
	}

	// Token: 0x0600188D RID: 6285 RVA: 0x00138348 File Offset: 0x00137348
	internal static int ᜁ(byte[] A_0, int A_1)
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
		int num = (int)(A_0[A_1++] & byte.MaxValue);
		num += (int)(A_0[A_1++] & byte.MaxValue) << 8;
		num += (int)(A_0[A_1++] & byte.MaxValue) << 16;
		return num + ((int)A_0[A_1++] << 24);
	}

	// Token: 0x0600188E RID: 6286 RVA: 0x001383C8 File Offset: 0x001373C8
	internal static void ᜀ(int A_0, byte[] A_1, int A_2)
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
		A_1[A_2++] = (byte)A_0;
		A_1[A_2++] = (byte)(A_0 >> 8);
		A_1[A_2++] = (byte)(A_0 >> 16);
		A_1[A_2++] = (byte)(A_0 >> 24);
	}

	// Token: 0x0600188F RID: 6287 RVA: 0x00138434 File Offset: 0x00137434
	internal static short ᜀ(byte[] A_0, int A_1)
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
		short num = (short)(A_0[A_1] & byte.MaxValue);
		return num + (short)((A_0[A_1 + 1] & byte.MaxValue) << 8);
	}

	// Token: 0x06001890 RID: 6288 RVA: 0x00138490 File Offset: 0x00137490
	internal static void ᜀ(Stream A_0, string A_1, params object[] A_2)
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
		string text = string.Format(CultureInfo.InvariantCulture, A_1, A_2);
		byte[] bytes = sprὋ.\u171E.GetBytes(text);
		A_0.Write(bytes, 0, bytes.Length);
	}

	// Token: 0x06001891 RID: 6289 RVA: 0x001384F0 File Offset: 0x001374F0
	private static string ᜀ(byte A_0)
	{
		int num = 1;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("⍾婢뎂\uf884ﲆ뢈\uf68a\uf68c붎\uec90", num), new object[]
		{
			(A_0 >> 6) & 7,
			(A_0 >> 3) & 7,
			(int)(A_0 & 7)
		});
	}

	// Token: 0x06001892 RID: 6290 RVA: 0x0013857C File Offset: 0x0013757C
	// Note: this type is marked as 'beforefieldinit'.
	static sprὋ()
	{
		int num = 12;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		sprὋ.\u1713 = new uint[]
		{
			0U, 255U, uint.MaxValue, 65535U, uint.MaxValue, uint.MaxValue, 255U, 255U, 65535U, uint.MaxValue,
			uint.MaxValue, uint.MaxValue, uint.MaxValue
		};
		sprὋ.\u1714 = new int[]
		{
			0, 24, 0, 16, 0, 0, 24, 24, 16, 0,
			0, 0, 0
		};
		int[] array = new int[13];
		sprὋ.\u1715 = array;
		sprὋ.\u1716 = new string[]
		{
			PdfNamedAction.b("\ue789\ue58b\ue08d붏ﮑ\ue793뮕\uef97\uf299\uf59b\uea9d얟", num),
			PdfNamedAction.b("\ue789\ue58b\ue08d붏ﮑ\ue793뮕流\uf699ﶛﶝ쮟", num),
			PdfNamedAction.b("\ud889쮋첍낏\uf191ﮓ歹\uf797\ue899", num),
			PdfNamedAction.b("憎\ued8b\ue28d\uf58f\ue691\ue093\uf395뢗蓮\uf39b\uf29d쾟킡蒣躥盛\ueda9\ueeab躭횯삱\udbb3\udbb5颷\ud9b9펻튽꾿냁꧃Ʂ룇\ue3c9", num),
			PdfNamedAction.b("ﺉﺋ\uef8dﺏ\ue191\ue493\uf795\uea97ﾙ\uf29bﶝ\ud99f芡즣장\udba7솩", num),
			PdfNamedAction.b("黎\ue98bﺍ\uf18f\ue091\uf593\ue295ﶗﺙ", num),
			PdfNamedAction.b("펉쾋\uec8d펏\ue091", num),
			PdfNamedAction.b("붉겋ꚍꂏ\uea91ꎓ뾕", num),
			PdfNamedAction.b("즉얋쮍낏\ude91뺓\uf795늗\uf899뚛", num)
		};
		sprὋ.\u1717 = new string[]
		{
			PdfNamedAction.b("몉겋ꚍꂏ\uea91꒓뾕", num),
			PdfNamedAction.b("\uf889\ue38b轢낏ꊑ뒓\ue295\uf797\uea99낛뺝쎟춡좣蚥颧誩삫욭쎯", num),
			PdfNamedAction.b("\uf889\ue38b轢낏ꊑ뒓\ue295\uf797\uea99낛뺝쎟춡좣蚥颧誩\udeab욭쎯", num),
			PdfNamedAction.b("\uf889\ue38b轢낏ꊑ뒓\uf495\uf797\uee99\ue89b\uf19d춟躡蒣얥잧용貫麭邯삱\udcb3억", num),
			PdfNamedAction.b("\uf889\ue38b轢낏ꊑ뒓\uf495\uf797\uee99\ue89b\uf19d춟躡蒣얥잧용貫麭邯\udeb1\udcb3억", num),
			PdfNamedAction.b("\uf889\ue38b轢낏ꊑ뒓歹\uf097\ue999낛뺝쎟춡좣蚥颧誩\ud8ab솭삯", num),
			PdfNamedAction.b("\uf889\ue38b轢낏ꊑ뒓\ue495\uf097\ue999낛뺝쎟춡좣蚥颧誩\ud8ab솭삯", num),
			PdfNamedAction.b("\uf889\ue38b轢낏ꊑ뒓\ue495\uf097\ue999낛뺝쎟춡좣蚥颧誩캫솭쒯욱\udbb3\udbb5", num),
			PdfNamedAction.b("\uf889\ue38b轢낏ꊑ뒓歹\uf097\ue999낛뺝쎟춡좣蚥颧誩캫솭쒯욱\udbb3\udbb5", num)
		};
		sprὋ.\u171A = new byte[]
		{
			0, 128, 64, 192, 32, 160, 96, 224, 16, 144,
			80, 208, 48, 176, 112, 240, 8, 136, 72, 200,
			40, 168, 104, 232, 24, 152, 88, 216, 56, 184,
			120, 248, 4, 132, 68, 196, 36, 164, 100, 228,
			20, 148, 84, 212, 52, 180, 116, 244, 12, 140,
			76, 204, 44, 172, 108, 236, 28, 156, 92, 220,
			60, 188, 124, 252, 2, 130, 66, 194, 34, 162,
			98, 226, 18, 146, 82, 210, 50, 178, 114, 242,
			10, 138, 74, 202, 42, 170, 106, 234, 26, 154,
			90, 218, 58, 186, 122, 250, 6, 134, 70, 198,
			38, 166, 102, 230, 22, 150, 86, 214, 54, 182,
			118, 246, 14, 142, 78, 206, 46, 174, 110, 238,
			30, 158, 94, 222, 62, 190, 126, 254, 1, 129,
			65, 193, 33, 161, 97, 225, 17, 145, 81, 209,
			49, 177, 113, 241, 9, 137, 73, 201, 41, 169,
			105, 233, 25, 153, 89, 217, 57, 185, 121, 249,
			5, 133, 69, 197, 37, 165, 101, 229, 21, 149,
			85, 213, 53, 181, 117, 245, 13, 141, 77, 205,
			45, 173, 109, 237, 29, 157, 93, 221, 61, 189,
			125, 253, 3, 131, 67, 195, 35, 163, 99, 227,
			19, 147, 83, 211, 51, 179, 115, 243, 11, 139,
			75, 203, 43, 171, 107, 235, 27, 155, 91, 219,
			59, 187, 123, 251, 7, 135, 71, 199, 39, 167,
			103, 231, 23, 151, 87, 215, 55, 183, 119, 247,
			15, 143, 79, 207, 47, 175, 111, 239, 31, 159,
			95, 223, 63, 191, 127, byte.MaxValue
		};
		sprὋ.\u171B = new byte[]
		{
			0, 1, 2, 3, 4, 5, 6, 7, 8, 9,
			10, 11, 12, 13, 14, 15, 16, 17, 18, 19,
			20, 21, 22, 23, 24, 25, 26, 27, 28, 29,
			30, 31, 32, 33, 34, 35, 36, 37, 38, 39,
			40, 41, 42, 43, 44, 45, 46, 47, 48, 49,
			50, 51, 52, 53, 54, 55, 56, 57, 58, 59,
			60, 61, 62, 63, 64, 65, 66, 67, 68, 69,
			70, 71, 72, 73, 74, 75, 76, 77, 78, 79,
			80, 81, 82, 83, 84, 85, 86, 87, 88, 89,
			90, 91, 92, 93, 94, 95, 96, 97, 98, 99,
			100, 101, 102, 103, 104, 105, 106, 107, 108, 109,
			110, 111, 112, 113, 114, 115, 116, 117, 118, 119,
			120, 121, 122, 123, 124, 125, 126, 127, 128, 129,
			130, 131, 132, 133, 134, 135, 136, 137, 138, 139,
			140, 141, 142, 143, 144, 145, 146, 147, 148, 149,
			150, 151, 152, 153, 154, 155, 156, 157, 158, 159,
			160, 161, 162, 163, 164, 165, 166, 167, 168, 169,
			170, 171, 172, 173, 174, 175, 176, 177, 178, 179,
			180, 181, 182, 183, 184, 185, 186, 187, 188, 189,
			190, 191, 192, 193, 194, 195, 196, 197, 198, 199,
			200, 201, 202, 203, 204, 205, 206, 207, 208, 209,
			210, 211, 212, 213, 214, 215, 216, 217, 218, 219,
			220, 221, 222, 223, 224, 225, 226, 227, 228, 229,
			230, 231, 232, 233, 234, 235, 236, 237, 238, 239,
			240, 241, 242, 243, 244, 245, 246, 247, 248, 249,
			250, 251, 252, 253, 254, byte.MaxValue
		};
		sprὋ.\u171C = new sprᜃ[]
		{
			new sprᜃ(TiffTag.SUBFILETYPE, 1, 1, TiffType.LONG, 5, true, false, PdfNamedAction.b("\ud989曆\uec8d\uf68fﮑ\uf893\uf395첗\ue399\uec9bﮝ", num)),
			new sprᜃ(TiffTag.SUBFILETYPE, 1, 1, TiffType.SHORT, 5, true, false, PdfNamedAction.b("\ud989曆\uec8d\uf68fﮑ\uf893\uf395첗\ue399\uec9bﮝ", num)),
			new sprᜃ(TiffTag.OSUBFILETYPE, 1, 1, TiffType.SHORT, 5, true, false, PdfNamedAction.b("얉\ue08b\uea8d쎏\ue791\uf693\uf095\uf197\uf699鍊쪝\ud99f튡솣", num)),
			new sprᜃ(TiffTag.IMAGEWIDTH, 1, 1, TiffType.LONG, 1, false, false, PdfNamedAction.b("쎉\ue18b\uef8d\uf78f\uf791쎓ﾕﲗ\uee99\uf49b", num)),
			new sprᜃ(TiffTag.IMAGEWIDTH, 1, 1, TiffType.SHORT, 1, false, false, PdfNamedAction.b("쎉\ue18b\uef8d\uf78f\uf791쎓ﾕﲗ\uee99\uf49b", num)),
			new sprᜃ(TiffTag.IMAGELENGTH, 1, 1, TiffType.LONG, 1, true, false, PdfNamedAction.b("쎉\ue18b\uef8d\uf78f\uf791\ud893\uf395\uf697ﶙ\ue89b\uf69d", num)),
			new sprᜃ(TiffTag.IMAGELENGTH, 1, 1, TiffType.SHORT, 1, true, false, PdfNamedAction.b("쎉\ue18b\uef8d\uf78f\uf791\ud893\uf395\uf697ﶙ\ue89b\uf69d", num)),
			new sprᜃ(TiffTag.BITSPERSAMPLE, -1, -1, TiffType.SHORT, 6, false, false, PdfNamedAction.b("좉\ue58b揄\ue38f슑\uf193\ue495쮗ﮙ\uf19b\uee9d첟잡", num)),
			new sprᜃ(TiffTag.BITSPERSAMPLE, -1, -1, TiffType.LONG, 6, false, false, PdfNamedAction.b("좉\ue58b揄\ue38f슑\uf193\ue495쮗ﮙ\uf19b\uee9d첟잡", num)),
			new sprᜃ(TiffTag.COMPRESSION, -1, 1, TiffType.SHORT, 7, false, false, PdfNamedAction.b("즉\ue38b\ue38d\ue08f\ue091\uf193\ue595\ueb97\uf399\uf39b\uf09d", num)),
			new sprᜃ(TiffTag.COMPRESSION, -1, 1, TiffType.LONG, 7, false, false, PdfNamedAction.b("즉\ue38b\ue38d\ue08f\ue091\uf193\ue595\ueb97\uf399\uf39b\uf09d", num)),
			new sprᜃ(TiffTag.PHOTOMETRIC, 1, 1, TiffType.SHORT, 8, false, false, PdfNamedAction.b("\uda89\ue48b\ue18d\ue48f\ufd91煉\uf395\uec97\ue899\uf59bﶝ\ue99f첡킣쎥\udaa7\udaa9\udeab쮭쒯펱삳\udfb5ힷ풹", num)),
			new sprᜃ(TiffTag.PHOTOMETRIC, 1, 1, TiffType.LONG, 8, false, false, PdfNamedAction.b("\uda89\ue48b\ue18d\ue48f\ufd91煉\uf395\uec97\ue899\uf59bﶝ\ue99f첡킣쎥\udaa7\udaa9\udeab쮭쒯펱삳\udfb5ힷ풹", num)),
			new sprᜃ(TiffTag.THRESHHOLDING, 1, 1, TiffType.SHORT, 9, true, false, PdfNamedAction.b("\ude89\ue48bﲍ\uf58f\ue191ﲓﺕ\uf797\uf699\uf89b\uf79d캟얡", num)),
			new sprᜃ(TiffTag.CELLWIDTH, 1, 1, TiffType.SHORT, 0, true, false, PdfNamedAction.b("즉\ue98b\ue28dﲏ양ﶓ\uf295\uec97\uf299", num)),
			new sprᜃ(TiffTag.CELLLENGTH, 1, 1, TiffType.SHORT, 0, true, false, PdfNamedAction.b("즉\ue98b\ue28dﲏ\ude91\uf193\uf895ﾗ\uee99\uf49b", num)),
			new sprᜃ(TiffTag.FILLORDER, 1, 1, TiffType.SHORT, 10, false, false, PdfNamedAction.b("첉\ue58b\ue28dﲏ\udd91\ue693\uf295ﶗ\ue899", num)),
			new sprᜃ(TiffTag.DOCUMENTNAME, -1, -1, TiffType.ASCII, 65, true, false, PdfNamedAction.b("캉\ue38b\ued8d\ue58fﾑ\uf193\uf895\uec97풙ﶛ\uf39d얟", num)),
			new sprᜃ(TiffTag.IMAGEDESCRIPTION, -1, -1, TiffType.ASCII, 65, true, false, PdfNamedAction.b("쎉\ue18b\uef8d\uf78f\uf791킓\uf395\ueb97蓮\uee9b\uf79d킟횡춣즥욧", num)),
			new sprᜃ(TiffTag.MAKE, -1, -1, TiffType.ASCII, 65, true, false, PdfNamedAction.b("잉\ued8b\ue58d\uf58f", num)),
			new sprᜃ(TiffTag.MODEL, -1, -1, TiffType.ASCII, 65, true, false, PdfNamedAction.b("잉\ue38b\uea8d\uf58fﺑ", num)),
			new sprᜃ(TiffTag.STRIPOFFSETS, -1, -1, TiffType.LONG, 25, false, false, PdfNamedAction.b("\ud989\uf88bﲍ憐\ue291\udb93\uf095ﺗ\ue999鍊\uea9d펟", num)),
			new sprᜃ(TiffTag.STRIPOFFSETS, -1, -1, TiffType.SHORT, 25, false, false, PdfNamedAction.b("\ud989\uf88bﲍ憐\ue291\udb93\uf095ﺗ\ue999鍊\uea9d펟", num)),
			new sprᜃ(TiffTag.ORIENTATION, 1, 1, TiffType.SHORT, 15, false, false, PdfNamedAction.b("얉ﺋ\ue78d\uf58fﲑ\ue093\uf795\uec97\uf399\uf39b\uf09d", num)),
			new sprᜃ(TiffTag.SAMPLESPERPIXEL, 1, 1, TiffType.SHORT, 16, false, false, PdfNamedAction.b("\ud989\ued8b\ue38d\ue08fﺑ\uf193\ue595좗ﾙ\uee9b캝즟\udaa1솣쪥", num)),
			new sprᜃ(TiffTag.ROWSPERSTRIP, 1, 1, TiffType.LONG, 17, false, false, PdfNamedAction.b("\ud889\ue38b轢\ue38f슑\uf193\ue495쮗\uee99\uee9b\uf79d킟", num)),
			new sprᜃ(TiffTag.ROWSPERSTRIP, 1, 1, TiffType.SHORT, 17, false, false, PdfNamedAction.b("\ud889\ue38b轢\ue38f슑\uf193\ue495쮗\uee99\uee9b\uf79d킟", num)),
			new sprᜃ(TiffTag.STRIPBYTECOUNTS, -1, -1, TiffType.LONG, 24, false, false, PdfNamedAction.b("\ud989\uf88bﲍ憐\ue291횓\uef95\uec97ﾙ\udf9b\uf19d햟첡킣향", num)),
			new sprᜃ(TiffTag.STRIPBYTECOUNTS, -1, -1, TiffType.SHORT, 24, false, false, PdfNamedAction.b("\ud989\uf88bﲍ憐\ue291횓\uef95\uec97ﾙ\udf9b\uf19d햟첡킣향", num)),
			new sprᜃ(TiffTag.MINSAMPLEVALUE, -2, -1, TiffType.SHORT, 18, true, false, PdfNamedAction.b("잉\ue58b\ue08d쎏\uf391煉\ue695\uf497ﾙ쪛ﾝ첟힡솣", num)),
			new sprᜃ(TiffTag.MAXSAMPLEVALUE, -2, -1, TiffType.SHORT, 19, true, false, PdfNamedAction.b("잉\ued8b\uf68d쎏\uf391煉\ue695\uf497ﾙ쪛ﾝ첟힡솣", num)),
			new sprᜃ(TiffTag.XRESOLUTION, 1, 1, TiffType.RATIONAL, 3, true, false, PdfNamedAction.b("튉\ude8b\ueb8d\ue38f\ufd91\uf893\ue395\uec97\uf399\uf39b\uf09d", num)),
			new sprᜃ(TiffTag.YRESOLUTION, 1, 1, TiffType.RATIONAL, 3, true, false, PdfNamedAction.b("펉\ude8b\ueb8d\ue38f\ufd91\uf893\ue395\uec97\uf399\uf39b\uf09d", num)),
			new sprᜃ(TiffTag.PLANARCONFIG, 1, 1, TiffType.SHORT, 20, false, false, PdfNamedAction.b("\uda89\ue08b\uef8dﺏ\uf391\ue693햕\uf797\uf499瀞\uf79d잟힡횣장\udca7쎩쎫삭", num)),
			new sprᜃ(TiffTag.PAGENAME, -1, -1, TiffType.ASCII, 65, true, false, PdfNamedAction.b("\uda89\ued8b\ue98d\uf58f\udc91\uf593ﮕﶗ", num)),
			new sprᜃ(TiffTag.XPOSITION, 1, 1, TiffType.RATIONAL, 4, true, false, PdfNamedAction.b("튉\udc8b\ue18d\ue38fﮑ\ue093ﾕ\uf797\uf499", num)),
			new sprᜃ(TiffTag.YPOSITION, 1, 1, TiffType.RATIONAL, 4, true, false, PdfNamedAction.b("펉\udc8b\ue18d\ue38fﮑ\ue093ﾕ\uf797\uf499", num)),
			new sprᜃ(TiffTag.FREEOFFSETS, -1, -1, TiffType.LONG, 0, false, false, PdfNamedAction.b("첉ﺋ\ueb8d\uf58f\udd91\uf293\uf095\ueb97ﾙ\ue89b\ued9d", num)),
			new sprᜃ(TiffTag.FREEBYTECOUNTS, -1, -1, TiffType.LONG, 0, false, false, PdfNamedAction.b("첉ﺋ\ueb8d\uf58f킑\ued93\ue295ﶗ\ud999\uf39b\ueb9d캟횡힣", num)),
			new sprᜃ(TiffTag.GRAYRESPONSEUNIT, 1, 1, TiffType.SHORT, 0, true, false, PdfNamedAction.b("춉ﺋ\uef8d\ue98f삑\uf193\ue595\ue897\uf599\uf29b\ued9d얟\uf7a1쪣쾥\udca7", num)),
			new sprᜃ(TiffTag.GRAYRESPONSECURVE, -1, -1, TiffType.SHORT, 0, true, false, PdfNamedAction.b("춉ﺋ\uef8d\ue98f삑\uf193\ue595\ue897\uf599\uf29b\ued9d얟\ue1a1톣풥\udea7쾩", num)),
			new sprᜃ(TiffTag.RESOLUTIONUNIT, 1, 1, TiffType.SHORT, 22, true, false, PdfNamedAction.b("\ud889\ue98bﶍﾏﺑ\ue193\ue295\uf197\uf599\uf29b쮝캟쮡킣", num)),
			new sprᜃ(TiffTag.PAGENUMBER, 2, 2, TiffType.SHORT, 23, true, false, PdfNamedAction.b("\uda89\ued8b\ue98d\uf58f\udc91\ue193ﮕ流ﾙ\uee9b", num)),
			new sprᜃ(TiffTag.COLORRESPONSEUNIT, 1, 1, TiffType.SHORT, 0, true, false, PdfNamedAction.b("즉\ue38b\ue28dﾏ\ue091욓\uf395\ueb97\uea99\uf39b\uf09d펟잡\uf1a3좥솧\udea9", num)),
			new sprᜃ(TiffTag.TRANSFERFUNCTION, -1, -1, TiffType.SHORT, 44, true, false, PdfNamedAction.b("\ude89ﺋ\uef8dﺏ\ue191\uf293\uf395\uea97\udc99\ue99b\uf09d쎟횡춣즥욧", num)),
			new sprᜃ(TiffTag.SOFTWARE, -1, -1, TiffType.ASCII, 65, true, false, PdfNamedAction.b("\ud989\ue38b\ue88d\ue48f\ue591\uf593\ue495ﶗ", num)),
			new sprᜃ(TiffTag.DATETIME, 20, 20, TiffType.ASCII, 65, true, false, PdfNamedAction.b("캉\ued8b揄\uf58f욑ﶓﮕﶗ", num)),
			new sprᜃ(TiffTag.ARTIST, -1, -1, TiffType.ASCII, 65, true, false, PdfNamedAction.b("쮉ﺋ揄憐\ue191\ue093", num)),
			new sprᜃ(TiffTag.HOSTCOMPUTER, -1, -1, TiffType.ASCII, 65, true, false, PdfNamedAction.b("슉\ue38bﶍ\ue48f톑ﮓﮕ\ue897\uef99\ue89bﮝ튟", num)),
			new sprᜃ(TiffTag.WHITEPOINT, 2, 2, TiffType.RATIONAL, 65, true, false, PdfNamedAction.b("\udd89\ue48b\ue78d\ue48f\uf791쒓秊\uf197\uf499\ue89b", num)),
			new sprᜃ(TiffTag.PRIMARYCHROMATICITIES, 6, 6, TiffType.RATIONAL, 65, true, false, PdfNamedAction.b("\uda89ﺋ\ue78dﶏ\uf391\ue693\uef95\udb97\uf299\uee9b\uf19d춟쎡킣쾥쮧쎩\ud8ab잭햯솱", num)),
			new sprᜃ(TiffTag.COLORMAP, -1, -1, TiffType.SHORT, 26, true, false, PdfNamedAction.b("즉\ue38b\ue28dﾏ\ue091\ud993\uf795\ue897", num)),
			new sprᜃ(TiffTag.HALFTONEHINTS, 2, 2, TiffType.SHORT, 37, true, false, PdfNamedAction.b("슉\ued8b\ue28d\uf68f\ue691ﮓ\uf895ﶗ튙\uf59b\uf09d풟톡", num)),
			new sprᜃ(TiffTag.TILEWIDTH, 1, 1, TiffType.LONG, 2, false, false, PdfNamedAction.b("\ude89\ue58b\ue28d\uf58f양ﶓ\uf295\uec97\uf299", num)),
			new sprᜃ(TiffTag.TILEWIDTH, 1, 1, TiffType.SHORT, 2, false, false, PdfNamedAction.b("\ude89\ue58b\ue28d\uf58f양ﶓ\uf295\uec97\uf299", num)),
			new sprᜃ(TiffTag.TILELENGTH, 1, 1, TiffType.LONG, 2, false, false, PdfNamedAction.b("\ude89\ue58b\ue28d\uf58f\ude91\uf193\uf895ﾗ\uee99\uf49b", num)),
			new sprᜃ(TiffTag.TILELENGTH, 1, 1, TiffType.SHORT, 2, false, false, PdfNamedAction.b("\ude89\ue58b\ue28d\uf58f\ude91\uf193\uf895ﾗ\uee99\uf49b", num)),
			new sprᜃ(TiffTag.TILEOFFSETS, -1, 1, TiffType.LONG, 25, false, false, PdfNamedAction.b("\ude89\ue58b\ue28d\uf58f\udd91\uf293\uf095\ueb97ﾙ\ue89b\ued9d", num)),
			new sprᜃ(TiffTag.TILEBYTECOUNTS, -1, 1, TiffType.LONG, 24, false, false, PdfNamedAction.b("\ude89\ue58b\ue28d\uf58f킑\ued93\ue295ﶗ\ud999\uf39b\ueb9d캟횡힣", num)),
			new sprᜃ(TiffTag.TILEBYTECOUNTS, -1, 1, TiffType.SHORT, 24, false, false, PdfNamedAction.b("\ude89\ue58b\ue28d\uf58f킑\ued93\ue295ﶗ\ud999\uf39b\ueb9d캟횡힣", num)),
			new sprᜃ(TiffTag.SUBIFD, -1, -1, TiffType.IFD, 49, true, true, PdfNamedAction.b("\ud989曆\uec8d\ud98f풑킓", num)),
			new sprᜃ(TiffTag.SUBIFD, -1, -1, TiffType.LONG, 49, true, true, PdfNamedAction.b("\ud989曆\uec8d\ud98f풑킓", num)),
			new sprᜃ(TiffTag.INKSET, 1, 1, TiffType.SHORT, 65, false, false, PdfNamedAction.b("쎉\ue28b\ue58d쎏\uf791\ue093", num)),
			new sprᜃ(TiffTag.INKNAMES, -1, -1, TiffType.ASCII, 46, true, true, PdfNamedAction.b("쎉\ue28b\ue58d\ude8f\uf391煉\uf395\ueb97", num)),
			new sprᜃ(TiffTag.NUMBEROFINKS, 1, 1, TiffType.SHORT, 65, true, false, PdfNamedAction.b("쒉曆\ue38d\uf28f\uf791\ue693\ud995ﺗ펙\uf29b\uf59d펟", num)),
			new sprᜃ(TiffTag.DOTRANGE, 2, 2, TiffType.SHORT, 65, false, false, PdfNamedAction.b("캉\ue38b揄슏\uf391望\uf195ﶗ", num)),
			new sprᜃ(TiffTag.DOTRANGE, 2, 2, TiffType.BYTE, 65, false, false, PdfNamedAction.b("캉\ue38b揄슏\uf391望\uf195ﶗ", num)),
			new sprᜃ(TiffTag.TARGETPRINTER, -1, -1, TiffType.ASCII, 65, true, false, PdfNamedAction.b("\ude89\ued8bﲍ\uf78f\uf791\ue093욕\uea97\uf399\uf29b\uea9d얟킡", num)),
			new sprᜃ(TiffTag.EXTRASAMPLES, -1, -1, TiffType.SHORT, 31, false, true, PdfNamedAction.b("쾉\uf48b揄\ue28f\uf391잓\uf795\uf597\uea99\uf09bﮝ펟", num)),
			new sprᜃ(TiffTag.EXTRASAMPLES, -1, -1, TiffType.BYTE, 31, false, true, PdfNamedAction.b("쾉\uf48b揄\ue28f\uf391잓\uf795\uf597\uea99\uf09bﮝ펟", num)),
			new sprᜃ(TiffTag.SAMPLEFORMAT, -1, -1, TiffType.SHORT, 32, false, false, PdfNamedAction.b("\ud989\ued8b\ue38d\ue08fﺑ\uf193킕\uf797\ue899\uf19bﾝ풟", num)),
			new sprᜃ(TiffTag.SMINSAMPLEVALUE, -2, -1, TiffType.NOTYPE, 33, true, false, PdfNamedAction.b("\ud989솋\ue78dﺏ솑\uf593ﮕ\ue897\uf699鍊좝솟캡톣쎥", num)),
			new sprᜃ(TiffTag.SMAXSAMPLEVALUE, -2, -1, TiffType.NOTYPE, 34, true, false, PdfNamedAction.b("\ud989솋\uef8d\ue88f솑\uf593ﮕ\ue897\uf699鍊좝솟캡톣쎥", num)),
			new sprᜃ(TiffTag.CLIPPATH, -1, -3, TiffType.BYTE, 65, false, true, PdfNamedAction.b("즉\ue08b\ue78d\ue08f슑\uf593\ue295\uf097", num)),
			new sprᜃ(TiffTag.XCLIPPATHUNITS, 1, 1, TiffType.SLONG, 65, false, false, PdfNamedAction.b("튉쾋\ue28d憐\ue291쒓\uf795\uec97\uf299즛\uf09d즟횡힣", num)),
			new sprᜃ(TiffTag.XCLIPPATHUNITS, 1, 1, TiffType.SSHORT, 65, false, false, PdfNamedAction.b("튉쾋\ue28d憐\ue291쒓\uf795\uec97\uf299즛\uf09d즟횡힣", num)),
			new sprᜃ(TiffTag.XCLIPPATHUNITS, 1, 1, TiffType.SBYTE, 65, false, false, PdfNamedAction.b("튉쾋\ue28d憐\ue291쒓\uf795\uec97\uf299즛\uf09d즟횡힣", num)),
			new sprᜃ(TiffTag.YCLIPPATHUNITS, 1, 1, TiffType.SLONG, 65, false, false, PdfNamedAction.b("펉쾋\ue28d憐\ue291쒓\uf795\uec97\uf299즛\uf09d즟횡힣", num)),
			new sprᜃ(TiffTag.YCLIPPATHUNITS, 1, 1, TiffType.SSHORT, 65, false, false, PdfNamedAction.b("펉쾋\ue28d憐\ue291쒓\uf795\uec97\uf299즛\uf09d즟횡힣", num)),
			new sprᜃ(TiffTag.YCLIPPATHUNITS, 1, 1, TiffType.SBYTE, 65, false, false, PdfNamedAction.b("펉쾋\ue28d憐\ue291쒓\uf795\uec97\uf299즛\uf09d즟횡힣", num)),
			new sprᜃ(TiffTag.YCBCRCOEFFICIENTS, 3, 3, TiffType.RATIONAL, 65, false, false, PdfNamedAction.b("펉쾋\uec8d펏\ue091힓秊ﶗﲙ瀞\uf79d쎟쮡솣좥\udca7\ud9a9", num)),
			new sprᜃ(TiffTag.YCBCRSUBSAMPLING, 2, 2, TiffType.SHORT, 39, false, false, PdfNamedAction.b("펉쾋\uec8d펏\ue091잓\ue395流\ue999ﶛ\uf39d킟캡춣좥쾧", num)),
			new sprᜃ(TiffTag.YCBCRPOSITIONING, 1, 1, TiffType.SHORT, 40, false, false, PdfNamedAction.b("펉쾋\uec8d펏\ue091쒓秊\ueb97\uf399\ue89b\uf79d쾟첡춣좥쾧", num)),
			new sprᜃ(TiffTag.REFERENCEBLACKWHITE, 6, 6, TiffType.RATIONAL, 41, true, false, PdfNamedAction.b("\ud889\ue98b\ue88d\uf58f\ue091\uf193\uf895ﮗﾙ\ude9b\uf29d솟송쾣\uf1a5삧쎩\ud8ab쮭", num)),
			new sprᜃ(TiffTag.REFERENCEBLACKWHITE, 6, 6, TiffType.LONG, 41, true, false, PdfNamedAction.b("\ud889\ue98b\ue88d\uf58f\ue091\uf193\uf895ﮗﾙ\ude9b\uf29d솟송쾣\uf1a5삧쎩\ud8ab쮭", num)),
			new sprᜃ(TiffTag.XMLPACKET, -3, -3, TiffType.BYTE, 65, false, true, PdfNamedAction.b("튉솋슍삏\uf391\uf793ﶕﶗ\uee99", num)),
			new sprᜃ(TiffTag.MATTEING, 1, 1, TiffType.SHORT, 31, false, false, PdfNamedAction.b("잉\ued8b揄\ue48f\uf791ﶓ\uf895ﾗ", num)),
			new sprᜃ(TiffTag.DATATYPE, -2, -1, TiffType.SHORT, 32, false, false, PdfNamedAction.b("캉\ued8b揄\uf18f욑\ued93\ue695ﶗ", num)),
			new sprᜃ(TiffTag.IMAGEDEPTH, 1, 1, TiffType.LONG, 35, false, false, PdfNamedAction.b("쎉\ue18b\uef8d\uf78f\uf791킓\uf395\ue897\uee99\uf49b", num)),
			new sprᜃ(TiffTag.IMAGEDEPTH, 1, 1, TiffType.SHORT, 35, false, false, PdfNamedAction.b("쎉\ue18b\uef8d\uf78f\uf791킓\uf395\ue897\uee99\uf49b", num)),
			new sprᜃ(TiffTag.TILEDEPTH, 1, 1, TiffType.LONG, 36, false, false, PdfNamedAction.b("\ude89\ue58b\ue28d\uf58f횑\uf193\ue695\uec97\uf299", num)),
			new sprᜃ(TiffTag.TILEDEPTH, 1, 1, TiffType.SHORT, 36, false, false, PdfNamedAction.b("\ude89\ue58b\ue28d\uf58f횑\uf193\ue695\uec97\uf299", num)),
			new sprᜃ(TiffTag.PIXAR_IMAGEFULLWIDTH, 1, 1, TiffType.LONG, 65, true, false, PdfNamedAction.b("쎉\ue18b\uef8d\uf78f\uf791튓\ue395\uf497\uf699쮛\uf79d쒟횡첣", num)),
			new sprᜃ(TiffTag.PIXAR_IMAGEFULLLENGTH, 1, 1, TiffType.LONG, 65, true, false, PdfNamedAction.b("쎉\ue18b\uef8d\uf78f\uf791튓\ue395\uf497\uf699킛ﮝ캟얡킣캥", num)),
			new sprᜃ(TiffTag.PIXAR_TEXTUREFORMAT, -1, -1, TiffType.ASCII, 65, true, false, PdfNamedAction.b("\ude89\ue98b\uf68d\ue48f\ue791\ue693\uf395\ude97\uf599\uee9b\uf39d솟횡", num)),
			new sprᜃ(TiffTag.PIXAR_WRAPMODES, -1, -1, TiffType.ASCII, 65, true, false, PdfNamedAction.b("\ude89\ue98b\uf68d\ue48f\ue791\ue693\uf395쾗\ue899ﶛ\uee9d\ued9f춡삣쎥\udba7", num)),
			new sprᜃ(TiffTag.PIXAR_FOVCOT, 1, 1, TiffType.FLOAT, 65, true, false, PdfNamedAction.b("첉\ue58b\ueb8dﲏ\uf691\udb93\uf095캗\uf399鍊\ue99d\ue39f춡킣장욧충즫삭쒯", num)),
			new sprᜃ(TiffTag.PIXAR_MATRIX_WORLDTOSCREEN, 16, 16, TiffType.FLOAT, 65, true, false, PdfNamedAction.b("잉\ued8b揄\ue28fﮑ\uec93솕\uf797\ue899\uf09b瞧\uf49f춡\uf7a3얥\udaa7쾩즫삭", num)),
			new sprᜃ(TiffTag.PIXAR_MATRIX_WORLDTOCAMERA, 16, 16, TiffType.FLOAT, 65, true, false, PdfNamedAction.b("잉\ued8b揄\ue28fﮑ\uec93솕\uf797\ue899\uf09b瞧\uf49f춡\ue7a3장얧쾩\udeab쾭", num)),
			new sprᜃ(TiffTag.COPYRIGHT, -1, -1, TiffType.ASCII, 65, true, false, PdfNamedAction.b("즉\ue38bﺍ\ue98f\ue091ﶓ\uf195\uf097\uee99", num)),
			new sprᜃ(TiffTag.RICHTIFFIPTC, -3, -3, TiffType.LONG, 65, false, true, PdfNamedAction.b("\ud889\ue58b\ued8d\uf88f욑\udd93킕\ude97펙첛쪝\ue39f", num)),
			new sprᜃ(TiffTag.PHOTOSHOP, -3, -3, TiffType.BYTE, 65, false, true, PdfNamedAction.b("\uda89\ue48b\ue18d\ue48f\ufd91\ue793ﺕ\uf797\uea99", num)),
			new sprᜃ(TiffTag.EXIFIFD, 1, 1, TiffType.LONG, 65, false, false, PdfNamedAction.b("쾉풋잍횏\udb91튓튕힗ﲙ瀞\ued9d얟횡", num)),
			new sprᜃ(TiffTag.ICCPROFILE, -3, -3, TiffType.UNDEFINED, 65, false, true, PdfNamedAction.b("쎉쾋춍낏슑\ue693秊ﺗ\uf399\uf09bﮝ", num)),
			new sprᜃ(TiffTag.GPSIFD, 1, 1, TiffType.LONG, 65, false, false, PdfNamedAction.b("춉\udc8b\udd8d\ud98f풑킓\ud995ﺗﲙ\uef9bﮝ풟", num)),
			new sprᜃ(TiffTag.STONITS, 1, 1, TiffType.DOUBLE, 65, false, false, PdfNamedAction.b("\ud989\uf88b\ue18d\ude8fﮑ\ue093\ue595", num)),
			new sprᜃ(TiffTag.INTEROPERABILITYIFD, 1, 1, TiffType.LONG, 65, false, false, PdfNamedAction.b("쎉\ue28b揄\uf58f\ue091ﮓ\ue695ﶗ\ue899ﶛﲝ즟캡춣튥톧\ue3a9\ueaab\ueaadﾯ풱튳억\uddb7캹", num)),
			new sprᜃ(TiffTag.DNGVERSION, 4, 4, TiffType.BYTE, 65, false, false, PdfNamedAction.b("캉슋즍욏\uf791\ue693\ue595\uf197\uf599\uf29b", num)),
			new sprᜃ(TiffTag.DNGBACKWARDVERSION, 4, 4, TiffType.BYTE, 65, false, false, PdfNamedAction.b("캉슋즍튏\uf391\uf793ﶕ\uef97ﮙ\uee9b瞧\uf69f잡횣향솧얩슫", num)),
			new sprᜃ(TiffTag.UNIQUECAMERAMODEL, -1, -1, TiffType.ASCII, 65, true, false, PdfNamedAction.b("\udf89\ue28b\ue78d\ue18f\ue791\uf193햕聯\uf799鍊\uec9d솟\uefa1쮣슥춧용", num)),
			new sprᜃ(TiffTag.LOCALIZEDCAMERAMODEL, -1, -1, TiffType.ASCII, 65, true, false, PdfNamedAction.b("욉\ue38b\ued8d\uf18fﺑﶓ\uec95ﶗﺙ\udf9bﾝ춟잡횣장\ue5a7얩좫쮭\udcaf", num)),
			new sprᜃ(TiffTag.LOCALIZEDCAMERAMODEL, -1, -1, TiffType.BYTE, 65, true, true, PdfNamedAction.b("욉\ue38b\ued8d\uf18fﺑﶓ\uec95ﶗﺙ\udf9bﾝ춟잡횣장\ue5a7얩좫쮭\udcaf", num)),
			new sprᜃ(TiffTag.CFAPLANECOLOR, -1, -1, TiffType.BYTE, 65, false, true, PdfNamedAction.b("즉쪋쾍삏ﺑ\uf593\uf895ﶗ\ud999\uf39b\uf29d쾟킡", num)),
			new sprᜃ(TiffTag.CFALAYOUT, 1, 1, TiffType.SHORT, 65, false, false, PdfNamedAction.b("즉쪋쾍\udc8f\uf391\ued93秊\ued97\uee99", num)),
			new sprᜃ(TiffTag.LINEARIZATIONTABLE, -1, -1, TiffType.SHORT, 65, false, true, PdfNamedAction.b("욉\ue58b\ue08d\uf58f\uf391\ue693ﾕ\ue297ﮙ\ue89b\uf79d쾟첡\uf0a3장쪧용즫", num)),
			new sprᜃ(TiffTag.BLACKLEVELREPEATDIM, 2, 2, TiffType.SHORT, 65, false, false, PdfNamedAction.b("좉\ue08b\uef8d\uf38f撚\ud893\uf395\uee97ﾙ\uf09b첝얟튡솣장\udca7\ueea9얫쎭", num)),
			new sprᜃ(TiffTag.BLACKLEVEL, -1, -1, TiffType.LONG, 65, false, true, PdfNamedAction.b("좉\ue08b\uef8d\uf38f撚\ud893\uf395\uee97ﾙ\uf09b", num)),
			new sprᜃ(TiffTag.BLACKLEVEL, -1, -1, TiffType.SHORT, 65, false, true, PdfNamedAction.b("좉\ue08b\uef8d\uf38f撚\ud893\uf395\uee97ﾙ\uf09b", num)),
			new sprᜃ(TiffTag.BLACKLEVEL, -1, -1, TiffType.RATIONAL, 65, false, true, PdfNamedAction.b("좉\ue08b\uef8d\uf38f撚\ud893\uf395\uee97ﾙ\uf09b", num)),
			new sprᜃ(TiffTag.BLACKLEVELDELTAH, -1, -1, TiffType.SRATIONAL, 65, false, true, PdfNamedAction.b("좉\ue08b\uef8d\uf38f撚\ud893\uf395\uee97ﾙ\uf09b\uda9d얟캡킣장\ue0a7", num)),
			new sprᜃ(TiffTag.BLACKLEVELDELTAV, -1, -1, TiffType.SRATIONAL, 65, false, true, PdfNamedAction.b("좉\ue08b\uef8d\uf38f撚\ud893\uf395\uee97ﾙ\uf09b\uda9d얟캡킣장ﺧ", num)),
			new sprᜃ(TiffTag.WHITELEVEL, -2, -2, TiffType.LONG, 65, false, false, PdfNamedAction.b("\udd89\ue48b\ue78d\ue48f\uf791\ud893\uf395\uee97ﾙ\uf09b", num)),
			new sprᜃ(TiffTag.WHITELEVEL, -2, -2, TiffType.SHORT, 65, false, false, PdfNamedAction.b("\udd89\ue48b\ue78d\ue48f\uf791\ud893\uf395\uee97ﾙ\uf09b", num)),
			new sprᜃ(TiffTag.DEFAULTSCALE, 2, 2, TiffType.RATIONAL, 65, false, false, PdfNamedAction.b("캉\ue98b\ue88d\uf18f\ue791\uf893\ue295쮗蓮ﶛ\uf29d얟", num)),
			new sprᜃ(TiffTag.BESTQUALITYSCALE, 1, 1, TiffType.RATIONAL, 65, false, false, PdfNamedAction.b("좉\ue98bﶍ\ue48f쎑\ue193\uf795\uf497\uf399\ue89b\ue79d\uf39f송얣쪥춧", num)),
			new sprᜃ(TiffTag.DEFAULTCROPORIGIN, 2, 2, TiffType.LONG, 65, false, false, PdfNamedAction.b("캉\ue98b\ue88d\uf18f\ue791\uf893\ue295\udb97\ue899\uf39b\uee9d\uef9f킡춣솥솧쒩", num)),
			new sprᜃ(TiffTag.DEFAULTCROPORIGIN, 2, 2, TiffType.SHORT, 65, false, false, PdfNamedAction.b("캉\ue98b\ue88d\uf18f\ue791\uf893\ue295\udb97\ue899\uf39b\uee9d\uef9f킡춣솥솧쒩", num)),
			new sprᜃ(TiffTag.DEFAULTCROPORIGIN, 2, 2, TiffType.RATIONAL, 65, false, false, PdfNamedAction.b("캉\ue98b\ue88d\uf18f\ue791\uf893\ue295\udb97\ue899\uf39b\uee9d\uef9f킡춣솥솧쒩", num)),
			new sprᜃ(TiffTag.DEFAULTCROPSIZE, 2, 2, TiffType.LONG, 65, false, false, PdfNamedAction.b("캉\ue98b\ue88d\uf18f\ue791\uf893\ue295\udb97\ue899\uf39b\uee9d\uf39f쮡\udea3쎥", num)),
			new sprᜃ(TiffTag.DEFAULTCROPSIZE, 2, 2, TiffType.SHORT, 65, false, false, PdfNamedAction.b("캉\ue98b\ue88d\uf18f\ue791\uf893\ue295\udb97\ue899\uf39b\uee9d\uf39f쮡\udea3쎥", num)),
			new sprᜃ(TiffTag.DEFAULTCROPSIZE, 2, 2, TiffType.RATIONAL, 65, false, false, PdfNamedAction.b("캉\ue98b\ue88d\uf18f\ue791\uf893\ue295\udb97\ue899\uf39b\uee9d\uf39f쮡\udea3쎥", num)),
			new sprᜃ(TiffTag.COLORMATRIX1, -1, -1, TiffType.SRATIONAL, 65, false, true, PdfNamedAction.b("즉\ue38b\ue28dﾏ\ue091\ud993\uf795\uec97\ue899\uf59b\ue69d醟", num)),
			new sprᜃ(TiffTag.COLORMATRIX2, -1, -1, TiffType.SRATIONAL, 65, false, true, PdfNamedAction.b("즉\ue38b\ue28dﾏ\ue091\ud993\uf795\uec97\ue899\uf59b\ue69d銟", num)),
			new sprᜃ(TiffTag.CAMERACALIBRATION1, -1, -1, TiffType.SRATIONAL, 65, false, true, PdfNamedAction.b("즉\ued8b\ue38d\uf58f\ue091\uf593햕聯\uf699\uf59bﲝ튟쎡킣쾥잧쒩鶫", num)),
			new sprᜃ(TiffTag.CAMERACALIBRATION2, -1, -1, TiffType.SRATIONAL, 65, false, true, PdfNamedAction.b("즉\ued8b\ue38d\uf58f\ue091\uf593햕聯\uf699\uf59bﲝ튟쎡킣쾥잧쒩麫", num)),
			new sprᜃ(TiffTag.REDUCTIONMATRIX1, -1, -1, TiffType.SRATIONAL, 65, false, true, PdfNamedAction.b("\ud889\ue98b\uea8d\ue58f\uf191\ue093ﾕ\uf797\uf499톛ﾝ풟킡춣\udea5馧", num)),
			new sprᜃ(TiffTag.REDUCTIONMATRIX2, -1, -1, TiffType.SRATIONAL, 65, false, true, PdfNamedAction.b("\ud889\ue98b\uea8d\ue58f\uf191\ue093ﾕ\uf797\uf499톛ﾝ풟킡춣\udea5骧", num)),
			new sprᜃ(TiffTag.ANALOGBALANCE, -1, -1, TiffType.RATIONAL, 65, false, true, PdfNamedAction.b("쮉\ue28b\uef8dﲏ\ufd91\uf393풕聯\uf699ﶛ\uf09d쎟잡", num)),
			new sprᜃ(TiffTag.ASSHOTNEUTRAL, -1, -1, TiffType.SHORT, 65, false, true, PdfNamedAction.b("쮉ﾋ\udd8d\uf88f\ufd91\ue093\ud895ﶗ\uef99\ue89b\uec9d솟캡", num)),
			new sprᜃ(TiffTag.ASSHOTNEUTRAL, -1, -1, TiffType.RATIONAL, 65, false, true, PdfNamedAction.b("쮉ﾋ\udd8d\uf88f\ufd91\ue093\ud895ﶗ\uef99\ue89b\uec9d솟캡", num)),
			new sprᜃ(TiffTag.ASSHOTWHITEXY, 2, 2, TiffType.RATIONAL, 65, false, false, PdfNamedAction.b("쮉ﾋ\udd8d\uf88f\ufd91\ue093솕\uf097\uf399\ue89bﮝ\uf89fﮡ", num)),
			new sprᜃ(TiffTag.BASELINEEXPOSURE, 1, 1, TiffType.SRATIONAL, 65, false, false, PdfNamedAction.b("좉\ued8bﶍ\uf58fﺑﶓ\uf895ﶗ\udf99\ue49b\uee9d쾟톡톣풥춧", num)),
			new sprᜃ(TiffTag.BASELINENOISE, 1, 1, TiffType.RATIONAL, 65, false, false, PdfNamedAction.b("좉\ued8bﶍ\uf58fﺑﶓ\uf895ﶗ풙\uf39b\uf79d펟잡", num)),
			new sprᜃ(TiffTag.BASELINESHARPNESS, 1, 1, TiffType.RATIONAL, 65, false, false, PdfNamedAction.b("좉\ued8bﶍ\uf58fﺑﶓ\uf895ﶗ즙\uf49bﾝ튟튡쪣쎥\udba7\ud9a9", num)),
			new sprᜃ(TiffTag.BAYERGREENSPLIT, 1, 1, TiffType.LONG, 65, false, false, PdfNamedAction.b("좉\ued8b\uf78d\uf58f\ue091펓\ue495ﶗﾙ\uf29b춝킟캡춣튥", num)),
			new sprᜃ(TiffTag.LINEARRESPONSELIMIT, 1, 1, TiffType.RATIONAL, 65, false, false, PdfNamedAction.b("욉\ue58b\ue08d\uf58f\uf391\ue693쒕ﶗ\ue999\uec9b\uf19d캟톡솣\ueaa5솧잩얫\udaad", num)),
			new sprᜃ(TiffTag.CAMERASERIALNUMBER, -1, -1, TiffType.ASCII, 65, true, false, PdfNamedAction.b("즉\ued8b\ue38d\uf58f\ue091\uf593얕ﶗ\ue899\uf59bﾝ첟\ueca1톣쮥쪧쾩\udeab", num)),
			new sprᜃ(TiffTag.LENSINFO, 4, 4, TiffType.RATIONAL, 65, false, false, PdfNamedAction.b("욉\ue98b\ue08d\ue38f\udb91望\uf095\uf797", num)),
			new sprᜃ(TiffTag.CHROMABLURRADIUS, 1, 1, TiffType.RATIONAL, 65, false, false, PdfNamedAction.b("즉\ue48bﲍﾏﾑ\uf593풕\uf497\uef99\uee9b첝솟욡춣펥\udba7", num)),
			new sprᜃ(TiffTag.ANTIALIASSTRENGTH, 1, 1, TiffType.RATIONAL, 65, false, false, PdfNamedAction.b("쮉\ue28b揄憐펑\uf893ﾕ聯\ue999쾛\uea9d튟잡쪣솥\udca7슩", num)),
			new sprᜃ(TiffTag.SHADOWSCALE, 1, 1, TiffType.RATIONAL, 65, false, false, PdfNamedAction.b("\ud989\ue48b\uef8d\uf48f\ufd91\ue393얕ﮗﮙ\uf09bﮝ", num)),
			new sprᜃ(TiffTag.DNGPRIVATEDATA, -1, -1, TiffType.BYTE, 65, false, true, PdfNamedAction.b("캉슋즍삏\ue091ﶓ\ue095聯\uee99鍊\uda9d솟횡얣", num)),
			new sprᜃ(TiffTag.MAKERNOTESAFETY, 1, 1, TiffType.SHORT, 65, false, false, PdfNamedAction.b("잉\ued8b\ue58d\uf58f\ue091\uda93秊\uec97ﾙ쾛ﾝ욟잡킣\udfa5", num)),
			new sprᜃ(TiffTag.CALIBRATIONILLUMINANT1, 1, 1, TiffType.SHORT, 65, false, false, PdfNamedAction.b("즉\ued8b\ue28d憐\uf091\ue693\uf795\uec97\uf399\uf39b\uf09d\ue99f캡좣펥얧쎩슫쾭\udeaf욱薳", num)),
			new sprᜃ(TiffTag.CALIBRATIONILLUMINANT2, 1, 1, TiffType.SHORT, 65, false, false, PdfNamedAction.b("즉\ued8b\ue28d憐\uf091\ue693\uf795\uec97\uf399\uf39b\uf09d\ue99f캡좣펥얧쎩슫쾭\udeaf욱蚳", num)),
			new sprᜃ(TiffTag.RAWDATAUNIQUEID, 16, 16, TiffType.BYTE, 65, false, false, PdfNamedAction.b("\ud889\ued8b轢풏\uf391\ue093\uf795춗\uf499\uf59b\uef9d햟잡\ueda3\ue2a5", num)),
			new sprᜃ(TiffTag.ORIGINALRAWFILENAME, -1, -1, TiffType.ASCII, 65, true, false, PdfNamedAction.b("얉ﺋ\ue78d\uf78fﮑ望\uf795\uf497좙ﶛ\ue99d\ue69f쮡좣쎥\ue6a7쮩솫쮭", num)),
			new sprᜃ(TiffTag.ORIGINALRAWFILENAME, -1, -1, TiffType.BYTE, 65, true, true, PdfNamedAction.b("얉ﺋ\ue78d\uf78fﮑ望\uf795\uf497좙ﶛ\ue99d\ue69f쮡좣쎥\ue6a7쮩솫쮭", num)),
			new sprᜃ(TiffTag.ORIGINALRAWFILEDATA, -1, -1, TiffType.UNDEFINED, 65, false, true, PdfNamedAction.b("얉ﺋ\ue78d\uf78fﮑ望\uf795\uf497좙ﶛ\ue99d\ue69f쮡좣쎥\ueca7쮩\ud8ab쾭", num)),
			new sprᜃ(TiffTag.ACTIVEAREA, 4, 4, TiffType.LONG, 65, false, false, PdfNamedAction.b("쮉\uef8b揄憐\ue491\uf193힕\uea97ﾙﶛ", num)),
			new sprᜃ(TiffTag.ACTIVEAREA, 4, 4, TiffType.SHORT, 65, false, false, PdfNamedAction.b("쮉\uef8b揄憐\ue491\uf193힕\uea97ﾙﶛ", num)),
			new sprᜃ(TiffTag.MASKEDAREAS, -1, -1, TiffType.LONG, 65, false, true, PdfNamedAction.b("잉\ued8bﶍﮏ\uf791\uf093힕\uea97ﾙﶛ\ued9d", num)),
			new sprᜃ(TiffTag.ASSHOTICCPROFILE, -1, -1, TiffType.UNDEFINED, 65, false, true, PdfNamedAction.b("쮉ﾋ\udd8d\uf88f\ufd91\ue093\udf95\udb97\ud999첛\uec9d쾟쒡춣쪥춧", num)),
			new sprᜃ(TiffTag.ASSHOTPREPROFILEMATRIX, -1, -1, TiffType.SRATIONAL, 65, false, true, PdfNamedAction.b("쮉ﾋ\udd8d\uf88f\ufd91\ue093욕\uea97ﾙ첛\uec9d쾟쒡춣쪥춧\ue7a9춫\udaad슯\udbb1첳", num)),
			new sprᜃ(TiffTag.CURRENTICCPROFILE, -1, -1, TiffType.UNDEFINED, 65, false, true, PdfNamedAction.b("즉曆ﲍ\ue28f\uf791望\ue295톗\ud999\udf9b캝튟춡슣쾥쒧쾩", num)),
			new sprᜃ(TiffTag.CURRENTPREPROFILEMATRIX, -1, -1, TiffType.SRATIONAL, 65, false, true, PdfNamedAction.b("즉曆ﲍ\ue28f\uf791望\ue295좗\ue899鍊캝튟춡슣쾥쒧쾩\ue1ab쾭쒯삱\uddb3캵", num))
		};
		sprὋ.\u171D = new sprᜃ[]
		{
			new sprᜃ(TiffTag.EXIF_EXPOSURETIME, 1, 1, TiffType.RATIONAL, 65, true, false, PdfNamedAction.b("쾉\uf48bﺍﾏ\ue191\ue193\ue495ﶗ캙\uf59b\uf39d얟", num)),
			new sprᜃ(TiffTag.EXIF_FNUMBER, 1, 1, TiffType.RATIONAL, 65, true, false, PdfNamedAction.b("첉슋ﮍﶏ\uf091\uf193\ue495", num)),
			new sprᜃ(TiffTag.EXIF_EXPOSUREPROGRAM, 1, 1, TiffType.SHORT, 65, true, false, PdfNamedAction.b("쾉\uf48bﺍﾏ\ue191\ue193\ue495ﶗ쪙\uee9b\uf19d잟킡얣쮥", num)),
			new sprᜃ(TiffTag.EXIF_SPECTRALSENSITIVITY, -1, -1, TiffType.ASCII, 65, true, false, PdfNamedAction.b("\ud989ﲋ\ueb8d\uf38f\ue691\ue693\uf795\uf497즙鍊\uf09d펟쮡킣쾥\udea7쎩\ud8ab\ud7ad", num)),
			new sprᜃ(TiffTag.EXIF_ISOSPEEDRATINGS, -1, -1, TiffType.SHORT, 65, true, true, PdfNamedAction.b("쎉\udf8b속쎏\ue291\uf193\uf395ﲗ좙ﶛ\uea9d즟첡쎣향", num)),
			new sprᜃ(TiffTag.EXIF_OECF, -1, -1, TiffType.UNDEFINED, 65, true, true, PdfNamedAction.b("얉ﲋ揄ﾏ\uf791\uf893\uf395ﮗ\uee99\uee9b\uf79d쎟\ue1a1쮣좥\udea7쾩\udeab\uddad\ud9af\uddb1\udab3\uf0b5\ud9b7\ud9b9좻톽늿", num)),
			new sprᜃ(TiffTag.EXIF_EXIFVERSION, 4, 4, TiffType.UNDEFINED, 65, true, false, PdfNamedAction.b("쾉\uf48b\ue78d\uf68f쒑\uf193\ue495\ueb97\uf399\uf39b\uf09d", num)),
			new sprᜃ(TiffTag.EXIF_DATETIMEORIGINAL, 20, 20, TiffType.ASCII, 65, true, false, PdfNamedAction.b("캉\ued8b揄\uf58f욑ﶓﮕﶗ햙\uee9b\uf79d잟쮡쪣장쒧", num)),
			new sprᜃ(TiffTag.EXIF_DATETIMEDIGITIZED, 20, 20, TiffType.ASCII, 65, true, false, PdfNamedAction.b("캉\ued8b揄\uf58f욑ﶓﮕﶗ\ude99\uf59b劣즟횡춣\udca5춧캩", num)),
			new sprᜃ(TiffTag.EXIF_COMPONENTSCONFIGURATION, 4, 4, TiffType.UNDEFINED, 65, true, false, PdfNamedAction.b("즉\ue38b\ue38d\ue08f\ufd91望\uf395\uf697\uee99\uef9b\udd9d쾟첡슣쾥쾧\udfa9\udeab쾭쒯\udbb1\udbb3\ud8b5", num)),
			new sprᜃ(TiffTag.EXIF_COMPRESSEDBITSPERPIXEL, 1, 1, TiffType.RATIONAL, 65, true, false, PdfNamedAction.b("즉\ue38b\ue38d\ue08f\ue091\uf193\ue595\ueb97ﾙ\uf89b\udc9d즟횡힣\uf6a5춧\ud8a9ﲫ잭좯ힱ\ud8b3", num)),
			new sprᜃ(TiffTag.EXIF_SHUTTERSPEEDVALUE, 1, 1, TiffType.SRATIONAL, 65, true, false, PdfNamedAction.b("\ud989\ue48bﮍ\ue48f\ue691\uf193\ue495쮗\uea99鍊ﮝ쒟\uf4a1얣쪥\udda7쾩", num)),
			new sprᜃ(TiffTag.EXIF_APERTUREVALUE, 1, 1, TiffType.RATIONAL, 65, true, false, PdfNamedAction.b("쮉ﲋ\ueb8d\ue28f\ue691\ue193\ue495ﶗ척ﶛ\uf29d햟잡", num)),
			new sprᜃ(TiffTag.EXIF_BRIGHTNESSVALUE, 1, 1, TiffType.SRATIONAL, 65, true, false, PdfNamedAction.b("좉ﺋ\ue78d\uf78f晴\ue093\uf895ﶗ\ue999\uef9b좝솟캡톣쎥", num)),
			new sprᜃ(TiffTag.EXIF_EXPOSUREBIASVALUE, 1, 1, TiffType.SRATIONAL, 65, true, false, PdfNamedAction.b("쾉\uf48bﺍﾏ\ue191\ue193\ue495ﶗ\ud899\uf59bﾝ펟\uf4a1얣쪥\udda7쾩", num)),
			new sprᜃ(TiffTag.EXIF_MAXAPERTUREVALUE, 1, 1, TiffType.RATIONAL, 65, true, false, PdfNamedAction.b("잉\ued8b\uf68d톏\ue291\uf193\ue495\uec97\uef99\uee9bﮝ\uf69f쎡좣펥춧", num)),
			new sprᜃ(TiffTag.EXIF_SUBJECTDISTANCE, 1, 1, TiffType.RATIONAL, 65, true, false, PdfNamedAction.b("\ud989曆\uec8d摒\uf791\uf793\ue295\udc97\uf399\uef9b\uea9d솟첡잣쎥", num)),
			new sprᜃ(TiffTag.EXIF_METERINGMODE, 1, 1, TiffType.SHORT, 65, true, false, PdfNamedAction.b("잉\ue98b揄\uf58f\ue091ﶓ\uf895ﾗ힙\uf39b瞧얟", num)),
			new sprᜃ(TiffTag.EXIF_LIGHTSOURCE, 1, 1, TiffType.SHORT, 65, true, false, PdfNamedAction.b("욉\ue58b\ue98d\uf88f\ue691잓秊\ued97\ue899ﾛﮝ", num)),
			new sprᜃ(TiffTag.EXIF_FLASH, 1, 1, TiffType.SHORT, 65, true, false, PdfNamedAction.b("첉\ue08b\uef8d\ue38f晴", num)),
			new sprᜃ(TiffTag.EXIF_FOCALLENGTH, 1, 1, TiffType.RATIONAL, 65, true, false, PdfNamedAction.b("첉\ue38b\ued8d\uf18fﺑ\ud893\uf395\uf697ﶙ\ue89b\uf69d", num)),
			new sprᜃ(TiffTag.EXIF_SUBJECTAREA, -1, -1, TiffType.SHORT, 65, true, true, PdfNamedAction.b("\ud989曆\uec8d摒\uf791\uf793\ue295\ud997\ue899鍊ﾝ", num)),
			new sprᜃ(TiffTag.EXIF_MAKERNOTE, -1, -1, TiffType.UNDEFINED, 65, true, true, PdfNamedAction.b("잉\ued8b\ue58d\uf58f\ue091\uda93秊\uec97ﾙ", num)),
			new sprᜃ(TiffTag.EXIF_USERCOMMENT, -1, -1, TiffType.UNDEFINED, 65, true, true, PdfNamedAction.b("\udf89ﾋ\ueb8d\ue28f톑ﮓﮕ\uf597ﾙ\uf29b\uea9d", num)),
			new sprᜃ(TiffTag.EXIF_SUBSECTIME, -1, -1, TiffType.ASCII, 65, true, false, PdfNamedAction.b("\ud989曆\uec8d쎏\uf791\uf793슕\uf197\uf799鍊", num)),
			new sprᜃ(TiffTag.EXIF_SUBSECTIMEORIGINAL, -1, -1, TiffType.ASCII, 65, true, false, PdfNamedAction.b("\ud989曆\uec8d쎏\uf791\uf793슕\uf197\uf799鍊톝튟쮡쎣쾥욧쮩삫", num)),
			new sprᜃ(TiffTag.EXIF_SUBSECTIMEDIGITIZED, -1, -1, TiffType.ASCII, 65, true, false, PdfNamedAction.b("\ud989曆\uec8d쎏\uf791\uf793슕\uf197\uf799鍊\uda9d즟얡춣튥솧킩즫쪭", num)),
			new sprᜃ(TiffTag.EXIF_FLASHPIXVERSION, 4, 4, TiffType.UNDEFINED, 65, true, false, PdfNamedAction.b("첉\ue08b\uef8d\ue38f晴\ue493ﾕ\ue097척鍊\uec9d펟쮡쮣좥", num)),
			new sprᜃ(TiffTag.EXIF_COLORSPACE, 1, 1, TiffType.SHORT, 65, true, false, PdfNamedAction.b("즉\ue38b\ue28dﾏ\ue091잓\ue695聯蓮鍊", num)),
			new sprᜃ(TiffTag.EXIF_PIXELXDIMENSION, 1, 1, TiffType.LONG, 65, true, false, PdfNamedAction.b("\uda89\ue58b\uf68d\uf58fﺑ첓튕\uf197\uf799鍊\uf09d펟쮡쮣좥", num)),
			new sprᜃ(TiffTag.EXIF_PIXELXDIMENSION, 1, 1, TiffType.SHORT, 65, true, false, PdfNamedAction.b("\uda89\ue58b\uf68d\uf58fﺑ첓튕\uf197\uf799鍊\uf09d펟쮡쮣좥", num)),
			new sprᜃ(TiffTag.EXIF_PIXELYDIMENSION, 1, 1, TiffType.LONG, 65, true, false, PdfNamedAction.b("\uda89\ue58b\uf68d\uf58fﺑ춓튕\uf197\uf799鍊\uf09d펟쮡쮣좥", num)),
			new sprᜃ(TiffTag.EXIF_PIXELYDIMENSION, 1, 1, TiffType.SHORT, 65, true, false, PdfNamedAction.b("\uda89\ue58b\uf68d\uf58fﺑ춓튕\uf197\uf799鍊\uf09d펟쮡쮣좥", num)),
			new sprᜃ(TiffTag.EXIF_RELATEDSOUNDFILE, 13, 13, TiffType.ASCII, 65, true, false, PdfNamedAction.b("\ud889\ue98b\ue28d\uf18f\ue691\uf193\uf295쮗\uf599\ue99b\uf09d쒟\ue4a1춣쪥춧", num)),
			new sprᜃ(TiffTag.EXIF_FLASHENERGY, 1, 1, TiffType.RATIONAL, 65, true, false, PdfNamedAction.b("첉\ue08b\uef8d\ue38f晴톓\uf895ﶗ\ue899ﮛ\ue79d", num)),
			new sprᜃ(TiffTag.EXIF_SPATIALFREQUENCYRESPONSE, -1, -1, TiffType.UNDEFINED, 65, true, true, PdfNamedAction.b("\ud989ﲋ\uef8d\ue48fﮑ\uf593歹\ude97\ue899鍊\uef9d햟잡쪣얥톧\uf8a9즫\uddad삯\uddb1\udab3억\uddb7", num)),
			new sprᜃ(TiffTag.EXIF_FOCALPLANEXRESOLUTION, 1, 1, TiffType.RATIONAL, 65, true, false, PdfNamedAction.b("첉\ue38b\ued8d\uf18fﺑ쒓歹聯\uf499鍊욝\uf29f잡힣즥쒧\udfa9\ud8ab잭\udfaf\udcb1", num)),
			new sprᜃ(TiffTag.EXIF_FOCALPLANEYRESOLUTION, 1, 1, TiffType.RATIONAL, 65, true, false, PdfNamedAction.b("첉\ue38b\ued8d\uf18fﺑ쒓歹聯\uf499鍊잝\uf29f잡힣즥쒧\udfa9\ud8ab잭\udfaf\udcb1", num)),
			new sprᜃ(TiffTag.EXIF_FOCALPLANERESOLUTIONUNIT, 1, 1, TiffType.SHORT, 65, true, false, PdfNamedAction.b("첉\ue38b\ued8d\uf18fﺑ쒓歹聯\uf499鍊첝얟톡쮣쪥\udda7\udea9얫솭\udeaf\ue7b1\udab3\udfb5첷", num)),
			new sprᜃ(TiffTag.EXIF_SUBJECTLOCATION, 2, 2, TiffType.SHORT, 65, true, false, PdfNamedAction.b("\ud989曆\uec8d摒\uf791\uf793\ue295풗\uf599ﾛﾝ풟쮡쮣좥", num)),
			new sprᜃ(TiffTag.EXIF_EXPOSUREINDEX, 1, 1, TiffType.RATIONAL, 65, true, false, PdfNamedAction.b("쾉\uf48bﺍﾏ\ue191\ue193\ue495ﶗ펙\uf29b瞧얟\udaa1", num)),
			new sprᜃ(TiffTag.EXIF_SENSINGMETHOD, 1, 1, TiffType.SHORT, 65, true, false, PdfNamedAction.b("\ud989\ue98b\ue08d\ue38fﮑ望\uf195햗ﾙ\ue89b\uf69d쾟욡", num)),
			new sprᜃ(TiffTag.EXIF_FILESOURCE, 1, 1, TiffType.UNDEFINED, 65, true, false, PdfNamedAction.b("첉\ue58b\ue28d\uf58f솑ﮓ\ue395\uea97蓮鍊", num)),
			new sprᜃ(TiffTag.EXIF_SCENETYPE, 1, 1, TiffType.UNDEFINED, 65, true, false, PdfNamedAction.b("\ud989\uef8b\ueb8dﺏ\uf791삓\uef95\ue897ﾙ", num)),
			new sprᜃ(TiffTag.EXIF_CFAPATTERN, -1, -1, TiffType.UNDEFINED, 65, true, true, PdfNamedAction.b("즉쪋쾍삏\uf391\ue093\ue295ﶗ\ue899\uf29b", num)),
			new sprᜃ(TiffTag.EXIF_CUSTOMRENDERED, 1, 1, TiffType.SHORT, 65, true, false, PdfNamedAction.b("즉曆ﶍ\ue48f\ufd91煉쒕ﶗ\uf499\uf89bﮝ튟잡삣", num)),
			new sprᜃ(TiffTag.EXIF_EXPOSUREMODE, 1, 1, TiffType.SHORT, 65, true, false, PdfNamedAction.b("쾉\uf48bﺍﾏ\ue191\ue193\ue495ﶗ힙\uf39b瞧얟", num)),
			new sprᜃ(TiffTag.EXIF_WHITEBALANCE, 1, 1, TiffType.SHORT, 65, true, false, PdfNamedAction.b("\udd89\ue48b\ue78d\ue48f\uf791횓\uf795\uf497ﮙ\uf29bﶝ얟", num)),
			new sprᜃ(TiffTag.EXIF_DIGITALZOOMRATIO, 1, 1, TiffType.RATIONAL, 65, true, false, PdfNamedAction.b("캉\ue58b\ue98d憐\ue691\uf593歹슗\uf599\uf39b\uf39d\uf29f쎡킣쾥잧", num)),
			new sprᜃ(TiffTag.EXIF_FOCALLENGTHIN35MMFILM, 1, 1, TiffType.SHORT, 65, true, false, PdfNamedAction.b("첉\ue38b\ued8d\uf18fﺑ\ud893\uf395\uf697ﶙ\ue89b\uf69d\ue99f첡鞣鎥얧잩\ueaab잭\udcaf\udfb1", num)),
			new sprᜃ(TiffTag.EXIF_SCENECAPTURETYPE, 1, 1, TiffType.SHORT, 65, true, false, PdfNamedAction.b("\ud989\uef8b\ueb8dﺏ\uf791힓\uf795\ue897\uee99\ue99b\uec9d얟\uf6a1\udda3횥춧", num)),
			new sprᜃ(TiffTag.EXIF_GAINCONTROL, 1, 1, TiffType.RATIONAL, 65, true, false, PdfNamedAction.b("춉\ued8b\ue78dﺏ톑ﮓ\uf895\uec97\ue899\uf39b\uf29d", num)),
			new sprᜃ(TiffTag.EXIF_CONTRAST, 1, 1, TiffType.SHORT, 65, true, false, PdfNamedAction.b("즉\ue38b\ue08d\ue48f\ue091\uf593\ue595\uec97", num)),
			new sprᜃ(TiffTag.EXIF_SATURATION, 1, 1, TiffType.SHORT, 65, true, false, PdfNamedAction.b("\ud989\ued8b揄\ue58f\ue091\uf593\ue295\uf197\uf599\uf29b", num)),
			new sprᜃ(TiffTag.EXIF_SHARPNESS, 1, 1, TiffType.SHORT, 65, true, false, PdfNamedAction.b("\ud989\ue48b\uef8d\ue28f\ue291望\uf395\ueb97\ue999", num)),
			new sprᜃ(TiffTag.EXIF_DEVICESETTINGDESCRIPTION, -1, -1, TiffType.UNDEFINED, 65, true, true, PdfNamedAction.b("캉\ue98b\uf88d憐\uf191\uf193얕ﶗ\uee99\ue89b\uf79d캟얡\ue0a3쎥\udba7즩\udeab잭삯욱\uddb3\ud9b5횷", num)),
			new sprᜃ(TiffTag.EXIF_SUBJECTDISTANCERANGE, 1, 1, TiffType.SHORT, 65, true, false, PdfNamedAction.b("\ud989曆\uec8d摒\uf791\uf793\ue295\udc97\uf399\uef9b\uea9d솟첡잣쎥盛쮩슫즭햯", num)),
			new sprᜃ(TiffTag.EXIF_IMAGEUNIQUEID, 33, 33, TiffType.ASCII, 65, true, false, PdfNamedAction.b("쎉\ue18b\uef8d\uf78f\uf791솓\uf895\uf197\ueb99\ue99bﮝ\ue99f\ue6a1", num))
		};
		sprὋ.\u171E = Encoding.GetEncoding(PdfNamedAction.b("욉\ued8b揄憐ﲑꖓ", num));
	}

	// Token: 0x0400177D RID: 6013
	private const int ᜀ = -1;

	// Token: 0x0400177E RID: 6014
	private const int ᜁ = -1;

	// Token: 0x0400177F RID: 6015
	internal const int ᜂ = 0;

	// Token: 0x04001780 RID: 6016
	internal const int ᜃ = 1;

	// Token: 0x04001781 RID: 6017
	internal const int ᜄ = 256;

	// Token: 0x04001782 RID: 6018
	internal const int ᜅ = 512;

	// Token: 0x04001783 RID: 6019
	internal const int ᜆ = 2;

	// Token: 0x04001784 RID: 6020
	private const int ᜇ = 42;

	// Token: 0x04001785 RID: 6021
	private const int ᜈ = 43;

	// Token: 0x04001786 RID: 6022
	private const short ᜉ = 19789;

	// Token: 0x04001787 RID: 6023
	private const short ᜊ = 18761;

	// Token: 0x04001788 RID: 6024
	private const short ᜋ = 20549;

	// Token: 0x04001789 RID: 6025
	private const float ᜌ = 96.425f;

	// Token: 0x0400178A RID: 6026
	private const float ᜍ = 100f;

	// Token: 0x0400178B RID: 6027
	private const float ᜎ = 82.468f;

	// Token: 0x0400178C RID: 6028
	internal const int ᜏ = 8192;

	// Token: 0x0400178D RID: 6029
	internal const TiffFlags ᜐ = TiffFlags.STRIPCHOP;

	// Token: 0x0400178E RID: 6030
	internal const bool ᜑ = true;

	// Token: 0x0400178F RID: 6031
	internal const bool \u1712 = true;

	// Token: 0x04001790 RID: 6032
	private static readonly uint[] \u1713;

	// Token: 0x04001791 RID: 6033
	private static readonly int[] \u1714;

	// Token: 0x04001792 RID: 6034
	private static readonly int[] \u1715;

	// Token: 0x04001793 RID: 6035
	private static readonly string[] \u1716;

	// Token: 0x04001794 RID: 6036
	private static readonly string[] \u1717;

	// Token: 0x04001795 RID: 6037
	private static spr\u2325 \u1718;

	// Token: 0x04001796 RID: 6038
	private static sprὋ.ᜂ \u1719;

	// Token: 0x04001797 RID: 6039
	private static readonly byte[] \u171A;

	// Token: 0x04001798 RID: 6040
	private static readonly byte[] \u171B;

	// Token: 0x04001799 RID: 6041
	private static readonly sprᜃ[] \u171C;

	// Token: 0x0400179A RID: 6042
	private static readonly sprᜃ[] \u171D;

	// Token: 0x0400179B RID: 6043
	internal static readonly Encoding \u171E;

	// Token: 0x0400179C RID: 6044
	internal string ᜟ;

	// Token: 0x0400179D RID: 6045
	internal int ᜠ;

	// Token: 0x0400179E RID: 6046
	internal TiffFlags ᜡ;

	// Token: 0x0400179F RID: 6047
	internal uint ᜢ;

	// Token: 0x040017A0 RID: 6048
	internal spr\u23C0 ᜣ;

	// Token: 0x040017A1 RID: 6049
	internal int ᜤ;

	// Token: 0x040017A2 RID: 6050
	internal int ᜥ;

	// Token: 0x040017A3 RID: 6051
	internal int ᜦ;

	// Token: 0x040017A4 RID: 6052
	internal int ᜧ;

	// Token: 0x040017A5 RID: 6053
	internal spr\u22FB ᜨ;

	// Token: 0x040017A6 RID: 6054
	internal int ᜩ;

	// Token: 0x040017A7 RID: 6055
	internal byte[] ᜪ;

	// Token: 0x040017A8 RID: 6056
	internal int ᜫ;

	// Token: 0x040017A9 RID: 6057
	internal int ᜬ;

	// Token: 0x040017AA RID: 6058
	internal int ᜭ;

	// Token: 0x040017AB RID: 6059
	internal object ᜮ;

	// Token: 0x040017AC RID: 6060
	internal sprὋ.PostDecodeMethodType ᜯ;

	// Token: 0x040017AD RID: 6061
	internal spr\u1C31 ᜰ;

	// Token: 0x040017AE RID: 6062
	private uint ᜱ;

	// Token: 0x040017AF RID: 6063
	private uint[] \u1732;

	// Token: 0x040017B0 RID: 6064
	private int \u1733;

	// Token: 0x040017B1 RID: 6065
	private short \u1734;

	// Token: 0x040017B2 RID: 6066
	private sprℰ \u1735;

	// Token: 0x040017B3 RID: 6067
	private int[] \u1736;

	// Token: 0x040017B4 RID: 6068
	private uint[] \u1737;

	// Token: 0x040017B5 RID: 6069
	private short \u1738;

	// Token: 0x040017B6 RID: 6070
	private uint \u1739;

	// Token: 0x040017B7 RID: 6071
	private uint \u173A;

	// Token: 0x040017B8 RID: 6072
	private short \u173B;

	// Token: 0x040017B9 RID: 6073
	private uint \u173C;

	// Token: 0x040017BA RID: 6074
	private int \u173D;

	// Token: 0x040017BB RID: 6075
	private bool \u173E;

	// Token: 0x040017BC RID: 6076
	private sprᜃ[] \u173F;

	// Token: 0x040017BD RID: 6077
	private int ᝀ;

	// Token: 0x040017BE RID: 6078
	private sprᜃ ᝁ;

	// Token: 0x040017BF RID: 6079
	private sprὋ.ᜃ ᝂ;

	// Token: 0x040017C0 RID: 6080
	private spr\u22FB[] ᝃ;

	// Token: 0x040017C1 RID: 6081
	private sprὋ.ᜁ ᝄ;

	// Token: 0x040017C2 RID: 6082
	private spr\u1C31 ᝅ;

	// Token: 0x040017C3 RID: 6083
	private bool ᝆ;

	// Token: 0x040017C4 RID: 6084
	private Stream ᝇ;

	// Token: 0x040017C5 RID: 6085
	private sprᯍ ᝈ;

	// Token: 0x020003DC RID: 988
	// (Invoke) Token: 0x06001894 RID: 6292
	public delegate void ᜂ(sprὋ A_0);

	// Token: 0x020003DD RID: 989
	// (Invoke) Token: 0x06001898 RID: 6296
	public delegate void ᜀ(byte[] A_0, int A_1, int[] A_2, int A_3, int A_4, int A_5);

	// Token: 0x020003DE RID: 990
	internal enum PostDecodeMethodType
	{
		// Token: 0x040017C7 RID: 6087
		pdmNone,
		// Token: 0x040017C8 RID: 6088
		pdmSwab16Bit,
		// Token: 0x040017C9 RID: 6089
		pdmSwab24Bit,
		// Token: 0x040017CA RID: 6090
		pdmSwab32Bit,
		// Token: 0x040017CB RID: 6091
		pdmSwab64Bit
	}

	// Token: 0x020003DF RID: 991
	private class ᜁ
	{
		// Token: 0x040017CC RID: 6092
		public sprὋ.ᜁ ᜀ;

		// Token: 0x040017CD RID: 6093
		public spr\u22FB ᜁ;
	}

	// Token: 0x020003E0 RID: 992
	private class ᜃ
	{
		// Token: 0x040017CE RID: 6094
		public sprὋ.ᜃ ᜀ;

		// Token: 0x040017CF RID: 6095
		public object ᜁ;

		// Token: 0x040017D0 RID: 6096
		public string ᜂ;
	}
}
