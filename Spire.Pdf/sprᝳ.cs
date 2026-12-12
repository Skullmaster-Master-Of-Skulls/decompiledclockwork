using System;
using System.Collections;
using System.Collections.Generic;
using Spire.Pdf.Actions;

// Token: 0x02000600 RID: 1536
internal class spr\u1773 : sprὃ, sprḔ
{
	// Token: 0x06002C16 RID: 11286 RVA: 0x0021E71C File Offset: 0x0021D71C
	public spr\u1773(sprᯂ A_0)
		: base(A_0)
	{
	}

	// Token: 0x06002C17 RID: 11287 RVA: 0x0021E730 File Offset: 0x0021D730
	public sprὢ ᜃ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0024:
			if (true)
			{
			}
			goto IL_004A;
		default:
			if (false)
			{
			}
			num = 1;
			break;
		}
		for (;;)
		{
			IL_0038:
			switch (num)
			{
			case 0:
				this.ᜁ = new spr\u2172();
				num = 2;
				continue;
			case 1:
				goto IL_0024;
			case 2:
				goto IL_006F;
			}
			goto IL_004A;
		}
		IL_006F:
		goto IL_0071;
		IL_004A:
		if (this.ᜁ == null)
		{
			num = 0;
			goto IL_0038;
		}
		IL_0071:
		return this.ᜁ;
	}

	// Token: 0x06002C18 RID: 11288 RVA: 0x0021E7B4 File Offset: 0x0021D7B4
	public void ᜀ(sprὢ A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x06002C19 RID: 11289 RVA: 0x0021E7F8 File Offset: 0x0021D7F8
	public sprᠫ ᜀ(spr\u20C4 A_0)
	{
		int num = 17;
		for (;;)
		{
			base.\u1714(A_0);
			this.ᜀ = new sprᠫ();
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0136;
				case 1:
				{
					string text;
					if (this.ᜁ(text))
					{
						num2 = 4;
						continue;
					}
					goto IL_01C0;
				}
				case 2:
					num2 = 0;
					continue;
				case 3:
					goto IL_0147;
				case 4:
					this.ᜀ(PdfNamedAction.b("ﾎ\ue390\ue092\ue194킖ﲘ\uf49a\uf09c", num));
					num2 = 10;
					continue;
				case 5:
					if (true)
					{
					}
					num2 = 8;
					continue;
				case 6:
					num2 = 11;
					continue;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01AE;
					default:
					{
						if (false)
						{
						}
						string text2;
						if ((text2 = A_0.ᜟ()) != null)
						{
							num2 = 6;
							continue;
						}
						goto IL_0136;
					}
					}
					break;
				case 8:
				{
					string text2;
					if (!(text2 == PdfNamedAction.b("ﾎ\ue390\ue092\ue194킖ﲘ\uf49a\uf09c", num)))
					{
						num2 = 2;
						continue;
					}
					string text = A_0.ᜀ(PdfNamedAction.b("ﾎ\ue390\ue092\ue194", num), "");
					this.ᜀ.ᜀ(text);
					num2 = 1;
					continue;
				}
				case 9:
					goto IL_0100;
				case 10:
					goto IL_01AE;
				case 11:
				{
					string text2;
					if (!(text2 == PdfNamedAction.b("\uec8e\ue490\ue092\ue194킖ﲘ\uf49a\uf09c", num)))
					{
						num2 = 5;
						continue;
					}
					this.ᜀ(PdfNamedAction.b("\uec8e\ue490\ue092\ue194킖ﲘ\uf49a\uf09c", num));
					num2 = 9;
					continue;
				}
				}
				break;
				IL_0136:
				base.\u171A();
				num2 = 3;
			}
		}
		IL_0100:
		IL_0147:
		IL_01AE:
		IL_01C0:
		return this.ᜀ;
	}

	// Token: 0x06002C1A RID: 11290 RVA: 0x0021E9CC File Offset: 0x0021D9CC
	private new bool ᜁ(string A_0)
	{
		int num = 5;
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
			spr\u20C4 spr_u20C = this.ᜁ;
			try
			{
				for (;;)
				{
					string text = this.ᜃ().ᜀ(A_0);
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							flag = false;
							num2 = 2;
							continue;
						case 1:
							goto IL_010F;
						case 2:
							goto IL_008D;
						case 3:
							if (!spr\u1CC6.ᜋ(text))
							{
								num2 = 0;
								continue;
							}
							num2 = 4;
							continue;
						case 4:
							if (A_0 == PdfNamedAction.b("\uf182\ue084\ue486ﶈ", num))
							{
								num2 = 5;
								continue;
							}
							goto IL_010F;
						case 5:
							text = PdfNamedAction.b("뾂\uf784\ue286\uea88ﾊ벌", num) + text.Substring(5, text.Length - 10) + PdfNamedAction.b("\uf182\ue084\ue486ﶈ몊뎌", num);
							A_0 = PdfNamedAction.b("\uf182\ue084\ue486ﶈ몊", num);
							num2 = 1;
							continue;
						case 6:
							goto IL_0134;
						}
						break;
						IL_010F:
						this.ᜁ = new spr\u20C4(text, new Hashtable());
						this.ᜀ(A_0);
						flag = true;
						num2 = 6;
					}
				}
				IL_008D:
				IL_0134:;
			}
			finally
			{
				if (true)
				{
				}
				this.ᜁ = spr_u20C;
			}
			break;
		}
		}
		return flag;
	}

	// Token: 0x06002C1B RID: 11291 RVA: 0x0021EB30 File Offset: 0x0021DB30
	private void ᜀ(string A_0)
	{
		int num = 16;
		int num2 = 12;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (spr᱅.\u17F4 == null)
				{
					num2 = 2;
					continue;
				}
				goto IL_0257;
			case 1:
				goto IL_0257;
			case 2:
				spr᱅.\u17F4 = new Dictionary<string, int>(6)
				{
					{
						PdfNamedAction.b("ﺍ\uf18f\ue691ﲓ\uda95\ueb97\uee99", num),
						0
					},
					{
						PdfNamedAction.b("\uef8d\ue68f\ude91\ue793\ue295", num),
						1
					},
					{
						PdfNamedAction.b("\ue98d\uf48f\ude91\ue793\ue295", num),
						2
					},
					{
						PdfNamedAction.b("\uef8d\uf88f\ude91\ue793\ue295", num),
						3
					},
					{
						PdfNamedAction.b("\ued8d\ue88fﲑ\ud893\ue595\uec97", num),
						4
					},
					{
						PdfNamedAction.b("ﲍ\uf58f\uf191\ue093", num),
						5
					}
				};
				num2 = 1;
				continue;
			case 4:
			{
				string text;
				if ((text = this.ᜁ.ᜟ()) != null)
				{
					num2 = 15;
					continue;
				}
				goto IL_0127;
			}
			case 5:
				num2 = 10;
				continue;
			case 7:
				if (true)
				{
				}
				break;
			case 9:
				goto IL_0127;
			case 10:
			{
				int num3;
				switch (num3)
				{
				case 0:
					this.ᜀ();
					goto IL_007F;
				case 1:
					this.ᜁ();
					num2 = 11;
					continue;
				case 2:
					this.ᜂ();
					num2 = 8;
					continue;
				case 3:
				case 4:
				case 5:
					base.\u1719();
					num2 = 6;
					continue;
				default:
					num2 = 13;
					continue;
				}
				break;
			}
			case 13:
				num2 = 9;
				continue;
			case 14:
				if (!this.ᜁ.ᜃ(A_0))
				{
					num2 = 16;
					continue;
				}
				num2 = 4;
				continue;
			case 15:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007F;
				}
				if (false)
				{
				}
				num2 = 0;
				continue;
			case 16:
				return;
			case 17:
			{
				string text;
				int num3;
				if (spr᱅.\u17F4.TryGetValue(text, out num3))
				{
					num2 = 5;
					continue;
				}
				goto IL_0127;
			}
			}
			goto IL_0061;
			IL_007F:
			num2 = 3;
			continue;
			IL_0127:
			base.\u171A();
			num2 = 7;
			continue;
			IL_01A2:
			num2 = 14;
			continue;
			IL_0061:
			goto IL_01A2;
			IL_0257:
			num2 = 17;
		}
	}

	// Token: 0x06002C1C RID: 11292 RVA: 0x0021EDC4 File Offset: 0x0021DDC4
	private void ᜂ()
	{
		int num = 18;
		int num2 = 8;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return;
			case 1:
			{
				string text;
				if (text == PdfNamedAction.b("\uf78f\uf691", num))
				{
					num2 = 7;
					continue;
				}
				goto IL_003F;
			}
			case 2:
				num2 = 1;
				continue;
			case 3:
				if (!this.ᜁ.ᜃ(PdfNamedAction.b("\uf78f\uf691\ud893\ue595\uec97", num)))
				{
					num2 = 0;
					continue;
				}
				goto IL_0084;
			case 5:
			{
				string text;
				if ((text = this.ᜁ.ᜟ()) != null)
				{
					num2 = 2;
					continue;
				}
				goto IL_003F;
			}
			case 7:
				if (true)
				{
				}
				this.ᜀ(false);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0084;
				default:
					if (false)
					{
					}
					num2 = 4;
					continue;
				}
				break;
			}
			goto IL_003D;
			IL_003F:
			base.\u171A();
			num2 = 6;
			continue;
			IL_0084:
			num2 = 5;
			continue;
			IL_00A8:
			num2 = 3;
			continue;
			IL_003D:
			goto IL_00A8;
		}
	}

	// Token: 0x06002C1D RID: 11293 RVA: 0x0021EEEC File Offset: 0x0021DEEC
	private void ᜀ(bool A_0)
	{
		int num = 12;
		string text;
		string text2;
		for (;;)
		{
			text = this.ᜁ.ᜀ(PdfNamedAction.b("\ue489\ued8b\ue38d\uf58f", num), "");
			text2 = this.ᜁ.ᜀ(PdfNamedAction.b("\uec89\ue18b\ue28d\uf18f", num), "");
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00F6;
				case 1:
					if (true)
					{
					}
					num2 = 2;
					continue;
				case 2:
					if (!(text == ""))
					{
						num2 = 5;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F8;
					default:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				case 3:
					if (!(text2 == ""))
					{
						num2 = 1;
						continue;
					}
					return;
				case 4:
					goto IL_00AC;
				case 5:
					if (A_0)
					{
						num2 = 4;
						continue;
					}
					goto IL_010B;
				}
				break;
			}
		}
		IL_00AC:
		goto IL_00F8;
		IL_00F6:
		return;
		IL_00F8:
		this.ᜀ.ᜂ().ᜁ(text, text2);
		return;
		IL_010B:
		this.ᜀ.ᜂ().ᜀ(text, text2);
	}

	// Token: 0x06002C1E RID: 11294 RVA: 0x0021F018 File Offset: 0x0021E018
	private new void ᜁ()
	{
		int num = 16;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				string text;
				if (text == PdfNamedAction.b("\ue98d\uf48f", num))
				{
					num2 = 7;
					continue;
				}
				goto IL_003F;
			}
			case 1:
				return;
			case 2:
				num2 = 0;
				continue;
			case 3:
			{
				string text;
				if ((text = this.ᜁ.ᜟ()) != null)
				{
					num2 = 2;
					continue;
				}
				goto IL_003F;
			}
			case 5:
				if (true)
				{
				}
				break;
			case 7:
				this.ᜀ(true);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0084;
				default:
					if (false)
					{
					}
					num2 = 6;
					continue;
				}
				break;
			case 8:
				if (!this.ᜁ.ᜃ(PdfNamedAction.b("\uef8d\ue68f\ude91\ue793\ue295", num)))
				{
					num2 = 1;
					continue;
				}
				goto IL_0084;
			}
			goto IL_003D;
			IL_003F:
			base.\u171A();
			num2 = 5;
			continue;
			IL_0084:
			num2 = 3;
			continue;
			IL_00A8:
			num2 = 8;
			continue;
			IL_003D:
			goto IL_00A8;
		}
	}

	// Token: 0x06002C1F RID: 11295 RVA: 0x0021F140 File Offset: 0x0021E140
	private void ᜀ()
	{
		int num = 13;
		for (;;)
		{
			sprᡋ sprᡋ = new sprᡋ(base.\u1716());
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					string text;
					if (text == PdfNamedAction.b("ﮊ\uec8cﮎ戀", num))
					{
						num2 = 2;
						continue;
					}
					goto IL_004B;
				}
				case 1:
					goto IL_00F5;
				case 2:
				{
					spr\u19F5 spr_u19F = sprᡋ.ᜀ(this.ᜁ);
					this.ᜀ.ᜀ(spr_u19F);
					goto IL_0090;
				}
				case 3:
					goto IL_00C4;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0090;
					default:
						if (false)
						{
						}
						goto IL_00C4;
					}
					break;
				case 5:
				{
					string text;
					if ((text = this.ᜁ.ᜟ()) != null)
					{
						num2 = 7;
						continue;
					}
					goto IL_004B;
				}
				case 6:
					if (!this.ᜁ.ᜃ(PdfNamedAction.b("ﮊ\uec8cﮎ戀\udf92\ue694\ue396", num)))
					{
						num2 = 1;
						continue;
					}
					num2 = 5;
					continue;
				case 7:
					num2 = 0;
					continue;
				case 8:
					goto IL_00C4;
				}
				break;
				IL_004B:
				base.\u171A();
				num2 = 4;
				continue;
				IL_0090:
				num2 = 8;
				continue;
				IL_00C4:
				num2 = 6;
			}
		}
		IL_00F5:
		if (true)
		{
		}
	}

	// Token: 0x040022F5 RID: 8949
	private sprᠫ ᜀ;

	// Token: 0x040022F6 RID: 8950
	private new sprὢ ᜁ;
}
