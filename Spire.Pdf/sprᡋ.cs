using System;
using System.Collections.Generic;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Fills;

// Token: 0x02000578 RID: 1400
internal class sprᡋ : sprὃ, spr\u1C34
{
	// Token: 0x06002644 RID: 9796 RVA: 0x001D460C File Offset: 0x001D360C
	public sprᡋ(sprᯂ A_0)
		: base(A_0)
	{
	}

	// Token: 0x06002645 RID: 9797 RVA: 0x001D4620 File Offset: 0x001D3620
	public spr\u19F5 ᜀ(spr\u20C4 A_0)
	{
		int num = 5;
		if (A_0.ᜟ() != PdfNamedAction.b("\uf382\ue484\uf386\ue188", num))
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
					goto IL_004E;
				}
			}
			IL_004E:
			if (false)
			{
			}
			return null;
		}
		base.\u1714(A_0);
		this.ᜀ = new spr\u19F5();
		this.ᜈ();
		return this.ᜀ;
	}

	// Token: 0x06002646 RID: 9798 RVA: 0x001D46A4 File Offset: 0x001D36A4
	private void ᜈ()
	{
		int num = 6;
		for (;;)
		{
			this.ᜀ.ᜀ(this.ᜁ.ᜀ(PdfNamedAction.b("\uec83", num), -1.0));
			this.ᜀ.ᜁ(this.ᜁ.ᜀ(PdfNamedAction.b("\uf383", num), -1.0));
			this.ᜀ.ᜀ(this.ᜁ.ᜀ(PdfNamedAction.b("\uf783\uf285慎\ue589\ue78b\ueb8d", num), true));
			this.ᜀ.ᜀ(this.ᜇ());
			int num2 = 17;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 14;
					continue;
				case 1:
					goto IL_02A0;
				case 2:
					goto IL_0249;
				case 3:
				{
					string text;
					int num3;
					if (spr᱅.\u17B6.TryGetValue(text, out num3))
					{
						num2 = 9;
						continue;
					}
					goto IL_02CC;
				}
				case 4:
					goto IL_0249;
				case 5:
					if (!this.ᜁ.ᜃ(PdfNamedAction.b("\uf483\ue785ﲇ\ue289", num)))
					{
						num2 = 11;
						continue;
					}
					num2 = 7;
					continue;
				case 6:
					goto IL_0249;
				case 7:
				{
					string text;
					if ((text = this.ᜁ.ᜟ()) != null)
					{
						num2 = 16;
						continue;
					}
					goto IL_02CC;
				}
				case 8:
					if (spr᱅.\u17B6 == null)
					{
						num2 = 13;
						continue;
					}
					goto IL_02A0;
				case 9:
					goto IL_02CA;
				case 10:
				{
					int num3;
					switch (num3)
					{
					case 0:
						this.ᜀ.ᜀ(this.ᜃ());
						num2 = 12;
						continue;
					case 1:
						this.ᜀ.ᜀ(this.ᜂ());
						num2 = 18;
						continue;
					case 2:
						this.ᜀ.ᜀ(this.ᜀ());
						num2 = 2;
						continue;
					case 3:
						this.ᜀ.ᜀ(this.ᜄ());
						num2 = 19;
						continue;
					case 4:
						this.ᜀ.ᜀ(this.ᜅ());
						num2 = 6;
						continue;
					case 5:
						this.ᜀ.ᜀ(this.ᜆ());
						num2 = 15;
						continue;
					default:
						num2 = 0;
						continue;
					}
					break;
				}
				case 11:
					return;
				case 12:
					goto IL_0249;
				case 13:
					spr᱅.\u17B6 = new Dictionary<string, int>(6)
					{
						{
							PdfNamedAction.b("\ue783\uea85\ue787黎\ue98b", num),
							0
						},
						{
							PdfNamedAction.b("\ue883\ue885\udc87\ue589", num),
							1
						},
						{
							PdfNamedAction.b("\ue983\ue985ﺇ\uef89\ud88b\ue18d", num),
							2
						},
						{
							PdfNamedAction.b("\ue583\uf485\ueb87\ude89\ue38b", num),
							3
						},
						{
							PdfNamedAction.b("\ue783\uf385\uea87\ue389\uef8b첍\uf58f\ue891삓秊", num),
							4
						},
						{
							PdfNamedAction.b("\uf583\uf385\ue987\uee89캋\ueb8d\uea8f욑ﮓ", num),
							5
						}
					};
					num2 = 1;
					continue;
				case 14:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02CA;
					default:
						if (false)
						{
						}
						goto IL_02CC;
					}
					break;
				case 15:
					goto IL_0249;
				case 16:
					if (true)
					{
					}
					num2 = 8;
					continue;
				case 17:
					goto IL_0249;
				case 18:
					goto IL_0249;
				case 19:
					goto IL_0249;
				}
				break;
				IL_0249:
				num2 = 5;
				continue;
				IL_02A0:
				num2 = 3;
				continue;
				IL_02CA:
				num2 = 10;
				continue;
				IL_02CC:
				base.\u171A();
				num2 = 4;
			}
		}
	}

	// Token: 0x06002647 RID: 9799 RVA: 0x001D4A50 File Offset: 0x001D3A50
	private DmlPathFillMode ᜇ()
	{
		int num = 10;
		for (;;)
		{
			IL_0039:
			int num2;
			string text;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0084:
				num2 = 6;
				break;
			default:
				if (false)
				{
				}
				text = this.ᜁ.ᜀ(PdfNamedAction.b("\uee87\ue389\ue08b\ue28d", num), string.Empty);
				num2 = 2;
				break;
			}
			string text2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 3;
					continue;
				case 1:
				{
					int num3;
					switch (num3)
					{
					case 0:
						return DmlPathFillMode.Darken;
					case 1:
						return DmlPathFillMode.DarkenLess;
					case 2:
						return DmlPathFillMode.Lighten;
					case 3:
						return DmlPathFillMode.LightenLess;
					case 4:
						return DmlPathFillMode.Norm;
					case 5:
						return DmlPathFillMode.None;
					default:
						num2 = 0;
						continue;
					}
					break;
				}
				case 2:
					goto IL_007C;
				case 3:
					goto IL_016F;
				case 4:
				{
					int num3;
					if (spr᱅.\u17B7.TryGetValue(text2, out num3))
					{
						num2 = 9;
						continue;
					}
					return DmlPathFillMode.Norm;
				}
				case 5:
					if (spr᱅.\u17B7 == null)
					{
						num2 = 8;
						continue;
					}
					goto IL_0171;
				case 6:
					num2 = 5;
					continue;
				case 7:
					goto IL_0171;
				case 8:
					spr᱅.\u17B7 = new Dictionary<string, int>(6)
					{
						{
							PdfNamedAction.b("\uec87\ueb89ﺋ\ue58d\uf58fﲑ", num),
							0
						},
						{
							PdfNamedAction.b("\uec87\ueb89ﺋ\ue58d\uf58fﲑ\ud893\uf395\ueb97\ue999", num),
							1
						},
						{
							PdfNamedAction.b("\ue487\ue389\ueb8b\ue68d\ue48f\uf791望", num),
							2
						},
						{
							PdfNamedAction.b("\ue487\ue389\ueb8b\ue68d\ue48f\uf791望\uda95ﶗ\ue999\uef9b", num),
							3
						},
						{
							PdfNamedAction.b("\ue687\ue589ﺋ\ue38d", num),
							4
						},
						{
							PdfNamedAction.b("\ue687\ue589\ue28b\ueb8d", num),
							5
						}
					};
					num2 = 7;
					continue;
				case 9:
					if (true)
					{
					}
					num2 = 1;
					continue;
				}
				goto IL_0039;
				IL_0171:
				num2 = 4;
			}
			IL_007C:
			if ((text2 = text) != null)
			{
				goto IL_0084;
			}
			return DmlPathFillMode.Norm;
		}
		return DmlPathFillMode.Lighten;
		IL_016F:
		return DmlPathFillMode.Norm;
	}

	// Token: 0x06002648 RID: 9800 RVA: 0x001D4C38 File Offset: 0x001D3C38
	private sprἮ ᜆ()
	{
		int num = 14;
		spr\u181B[] array;
		for (;;)
		{
			int num2;
			int num3;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0070:
				base.\u171A();
				num2 = 6;
				break;
			default:
				if (false)
				{
				}
				array = new spr\u181B[2];
				num3 = 0;
				num2 = 9;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					string text;
					if (text == PdfNamedAction.b("ﲋ揄", num))
					{
						num2 = 5;
						continue;
					}
					goto IL_0132;
				}
				case 1:
					if (num3 < array.Length)
					{
						num2 = 2;
						continue;
					}
					goto IL_0070;
				case 2:
					array[num3] = this.ᜁ();
					num3++;
					num2 = 3;
					continue;
				case 3:
					goto IL_00CB;
				case 4:
					if (true)
					{
					}
					goto IL_00CB;
				case 5:
					num2 = 1;
					continue;
				case 6:
					goto IL_00CB;
				case 7:
				{
					string text;
					if ((text = this.ᜁ.ᜟ()) != null)
					{
						num2 = 8;
						continue;
					}
					goto IL_0132;
				}
				case 8:
					num2 = 0;
					continue;
				case 9:
					goto IL_00CB;
				case 10:
					if (!this.ᜁ.ᜃ(PdfNamedAction.b("ﶋﮍ\uf18f\uf691횓\uf395\ue297캙\uf39b", num)))
					{
						num2 = 11;
						continue;
					}
					num2 = 7;
					continue;
				case 11:
					goto IL_0106;
				}
				break;
				IL_00CB:
				num2 = 10;
				continue;
				IL_0132:
				base.\u171A();
				num2 = 4;
			}
		}
		IL_0106:
		return new spr\u2428(array);
	}

	// Token: 0x06002649 RID: 9801 RVA: 0x001D4DC0 File Offset: 0x001D3DC0
	private sprἮ ᜅ()
	{
		int num = 4;
		spr\u181B[] array;
		for (;;)
		{
			int num2;
			int num3;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0070:
				base.\u171A();
				num2 = 3;
				break;
			default:
				if (false)
				{
				}
				array = new spr\u181B[3];
				num3 = 0;
				num2 = 9;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0109;
				case 1:
					array[num3] = this.ᜁ();
					num3++;
					num2 = 10;
					continue;
				case 2:
				{
					string text;
					if (text == PdfNamedAction.b("\uf281\uf083", num))
					{
						num2 = 4;
						continue;
					}
					goto IL_013D;
				}
				case 3:
					goto IL_00CE;
				case 4:
					num2 = 11;
					continue;
				case 5:
					goto IL_00CE;
				case 6:
					if (!this.ᜁ.ᜃ(PdfNamedAction.b("\ue181\uf183\ue485\ue187\ue989캋\ueb8d\uea8f욑ﮓ", num)))
					{
						num2 = 0;
						continue;
					}
					num2 = 7;
					continue;
				case 7:
				{
					if (true)
					{
					}
					string text;
					if ((text = this.ᜁ.ᜟ()) != null)
					{
						num2 = 8;
						continue;
					}
					goto IL_013D;
				}
				case 8:
					num2 = 2;
					continue;
				case 9:
					goto IL_00CE;
				case 10:
					goto IL_00CE;
				case 11:
					if (num3 < array.Length)
					{
						num2 = 1;
						continue;
					}
					goto IL_0070;
				}
				break;
				IL_00CE:
				num2 = 6;
				continue;
				IL_013D:
				base.\u171A();
				num2 = 5;
			}
		}
		IL_0109:
		return new spr\u20F3(array);
	}

	// Token: 0x0600264A RID: 9802 RVA: 0x001D4F4C File Offset: 0x001D3F4C
	private sprἮ ᜄ()
	{
		int num = 4;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		sprᜐ sprᜐ = new sprᜐ();
		sprᜐ.ᜀ(new spr\u18FE(this.ᜁ.ᜀ(PdfNamedAction.b("\uea81횃", num), "")));
		sprᜐ.ᜁ(new spr\u18FE(this.ᜁ.ᜀ(PdfNamedAction.b("\uf581횃", num), "")));
		sprᜐ.ᜁ(new sprᮉ(this.ᜁ.ᜀ(PdfNamedAction.b("\uf181\uf083입\ue687\ued89", num), "")));
		sprᜐ.ᜀ(new sprᮉ(this.ᜁ.ᜀ(PdfNamedAction.b("\uf181\uf383입\ue687\ued89", num), "")));
		return sprᜐ;
	}

	// Token: 0x0600264B RID: 9803 RVA: 0x001D503C File Offset: 0x001D403C
	private sprἮ ᜃ()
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
		return new sprជ();
	}

	// Token: 0x0600264C RID: 9804 RVA: 0x001D507C File Offset: 0x001D407C
	private sprἮ ᜂ()
	{
		int num = 2;
		spr\u2577 spr_u;
		for (;;)
		{
			IL_0051:
			spr_u = new spr\u2577();
			int num2 = 4;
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
					switch (num2)
					{
					case 0:
						spr_u.ᜀ(this.ᜁ());
						num2 = 5;
						continue;
					case 1:
					{
						string text;
						if (text == PdfNamedAction.b("\uf07f\uf681", num))
						{
							num2 = 0;
							continue;
						}
						goto IL_0061;
					}
					case 2:
					{
						string text;
						if ((text = this.ᜁ.ᜟ()) != null)
						{
							if (true)
							{
							}
							num2 = 6;
							continue;
						}
						goto IL_0061;
					}
					case 3:
						if (!this.ᜁ.ᜃ(PdfNamedAction.b("\uec7f\uec81킃\ue985", num)))
						{
							num2 = 8;
							continue;
						}
						num2 = 2;
						continue;
					case 4:
						goto IL_00B6;
					case 5:
						goto IL_00B6;
					case 6:
						goto IL_00B4;
					case 7:
						goto IL_00B6;
					case 8:
						return spr_u;
					}
					goto IL_0051;
					IL_0061:
					base.\u171A();
					num2 = 7;
					continue;
					IL_00B6:
					num2 = 3;
					continue;
				}
				IL_00B4:
				num2 = 1;
			}
		}
		return spr_u;
	}

	// Token: 0x0600264D RID: 9805 RVA: 0x001D51B4 File Offset: 0x001D41B4
	private new spr\u181B ᜁ()
	{
		int num = 18;
		if (this.ᜁ.ᜟ() != PdfNamedAction.b("\ue08f\ue691", num))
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
					goto IL_0053;
				}
			}
			IL_0053:
			if (false)
			{
			}
			throw new InvalidOperationException(PdfNamedAction.b("펏\uf391望\uf895\uf797\uee99벛\uec9d얟쎡삣蚥즧誩\udcab솭\ud9af\udcb1삳隵\udeb7좹펻펽\ue0bf뛁곃ꏅ\ue8c7\uedc9럋ﻍ귏\uf5d1\uf4d3ꋕ맗뷙\uf2dbﻝ듟諡臣웥쿧髩飫짭탯蛱闳釵\ud8f7鏹迻\udefd狿朁甃猅愇砉椋樍㸏", num));
		}
		string text = this.ᜁ.ᜀ(PdfNamedAction.b("\ue88f", num), string.Empty);
		string text2 = this.ᜁ.ᜀ(PdfNamedAction.b("\ue98f", num), string.Empty);
		return new spr\u181B(text, text2);
	}

	// Token: 0x0600264E RID: 9806 RVA: 0x001D5274 File Offset: 0x001D4274
	private sprἮ ᜀ()
	{
		int num = 1;
		sprᜊ sprᜊ;
		for (;;)
		{
			IL_0031:
			sprᜊ = new sprᜊ();
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0075:
				goto IL_00AC;
			default:
				if (false)
				{
				}
				num2 = 0;
				break;
			}
			for (;;)
			{
				IL_000B:
				switch (num2)
				{
				case 0:
					goto IL_0065;
				case 1:
					goto IL_0116;
				case 2:
					return sprᜊ;
				case 3:
					if (!this.ᜁ.ᜃ(PdfNamedAction.b("ቾ\uee80\uf582\ue084펆\ue688", num)))
					{
						num2 = 2;
						continue;
					}
					num2 = 5;
					continue;
				case 4:
				{
					string text;
					if (text == PdfNamedAction.b("\u0f7e\uf580", num))
					{
						num2 = 1;
						continue;
					}
					goto IL_0067;
				}
				case 5:
				{
					string text;
					if ((text = this.ᜁ.ᜟ()) != null)
					{
						num2 = 7;
						continue;
					}
					goto IL_0067;
				}
				case 6:
					goto IL_0075;
				case 7:
					if (true)
					{
					}
					num2 = 4;
					continue;
				}
				goto IL_0031;
				IL_0067:
				base.\u171A();
				num2 = 6;
			}
			IL_0065:
			IL_00AC:
			num2 = 3;
			goto IL_000B;
		}
		return sprᜊ;
		IL_0116:
		sprᜊ.ᜀ(this.ᜁ());
		return sprᜊ;
	}

	// Token: 0x04001F39 RID: 7993
	private spr\u19F5 ᜀ;
}
