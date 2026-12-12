using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Fills;

// Token: 0x02000B43 RID: 2883
internal class spr\u2278 : sprὃ, sprឲ
{
	// Token: 0x06005A37 RID: 23095 RVA: 0x00485A50 File Offset: 0x00484A50
	public spr\u2278(sprᯂ A_0)
		: base(A_0)
	{
	}

	// Token: 0x06005A38 RID: 23096 RVA: 0x00485A64 File Offset: 0x00484A64
	public sprᲬ \u1714()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_0051;
			case 2:
				IL_0034:
				this.ᜀ = new spr\u18FC(base.\u1716());
				num = 1;
				continue;
			}
			if (true)
			{
			}
			if (this.ᜀ == null)
			{
				num = 2;
				continue;
			}
			IL_0051:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0034;
			default:
				goto IL_0067;
			}
		}
		IL_0067:
		if (false)
		{
		}
		return this.ᜀ;
	}

	// Token: 0x06005A39 RID: 23097 RVA: 0x00485AF0 File Offset: 0x00484AF0
	public void ᜀ(sprᲬ A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x06005A3A RID: 23098 RVA: 0x00485B34 File Offset: 0x00484B34
	internal spr\u2449 \u1715()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				IL_002C:
				this.ᜁ = new sprᦉ(base.\u1716());
				num = 2;
				continue;
			case 2:
				goto IL_0049;
			}
			if (this.ᜁ == null)
			{
				num = 1;
				continue;
			}
			IL_0049:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_002C;
			default:
				goto IL_005F;
			}
		}
		IL_005F:
		if (true)
		{
		}
		if (false)
		{
		}
		return this.ᜁ;
	}

	// Token: 0x06005A3B RID: 23099 RVA: 0x00485BC0 File Offset: 0x00484BC0
	internal void ᜀ(spr\u2449 A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x06005A3C RID: 23100 RVA: 0x00485C04 File Offset: 0x00484C04
	public spr\u2473 ᜀ(spr\u20C4 A_0)
	{
		int num = 2;
		for (;;)
		{
			base.\u1714(A_0);
			int num2 = 8;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (spr᱅.ᮑ == null)
					{
						num2 = 7;
						continue;
					}
					goto IL_0172;
				case 1:
					num2 = 0;
					continue;
				case 2:
					goto IL_01D6;
				case 3:
					goto IL_0168;
				case 4:
					goto IL_0172;
				case 5:
					num2 = 9;
					continue;
				case 6:
				{
					string text;
					int num3;
					if (spr᱅.ᮑ.TryGetValue(text, out num3))
					{
						num2 = 5;
						continue;
					}
					goto IL_01E5;
				}
				case 7:
					spr᱅.ᮑ = new Dictionary<string, int>(6)
					{
						{
							PdfNamedAction.b("\ue27f\uee81\ued83\uf685캇\ue389\ue08b\ue28d", num),
							0
						},
						{
							PdfNamedAction.b("\ue77f\uf081\ue583\ue285캇\ue389\ue08b\ue28d", num),
							1
						},
						{
							PdfNamedAction.b("\ue77f\uf081\uf483삅\ue187\ue689\ue08b", num),
							2
						},
						{
							PdfNamedAction.b("\uee7f\ued81슃\uef85\ue487\ue689", num),
							3
						},
						{
							PdfNamedAction.b("\uf07f\ue381\uf083\uf285캇\ue389\ue08b\ue28d", num),
							4
						},
						{
							PdfNamedAction.b("\uf37f\ued81\ue883\uef85\uec87첉\ue58b\ue28dﲏ", num),
							5
						}
					};
					num2 = 4;
					continue;
				case 8:
				{
					string text;
					if ((text = A_0.ᜟ()) != null)
					{
						num2 = 1;
						continue;
					}
					goto IL_01E5;
				}
				case 9:
				{
					int num3;
					switch (num3)
					{
					case 0:
						goto IL_0069;
					case 1:
						goto IL_019B;
					case 2:
						goto IL_0062;
					case 3:
						goto IL_0133;
					case 4:
						goto IL_0108;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01D6;
						default:
							goto IL_0150;
						}
						break;
					default:
						num2 = 2;
						continue;
					}
					break;
				}
				}
				break;
				IL_0172:
				num2 = 6;
				continue;
				IL_01D6:
				num2 = 3;
			}
		}
		IL_0062:
		return this.ᜐ();
		IL_0069:
		return this.ᜇ();
		IL_0108:
		return this.\u1712();
		IL_0133:
		return this.ᜑ();
		IL_0150:
		if (false)
		{
		}
		return this.\u1713();
		IL_0168:
		if (true)
		{
		}
		goto IL_01E5;
		IL_019B:
		return this.ᜏ();
		IL_01E5:
		base.\u171A();
		return null;
	}

	// Token: 0x06005A3D RID: 23101 RVA: 0x00485E00 File Offset: 0x00484E00
	private spr\u23B6 \u1713()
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
		spr\u23B6 spr_u23B = new spr\u23B6();
		spr_u23B.ᜁ(this.\u1714().ᜀ(this.ᜁ));
		return spr_u23B;
	}

	// Token: 0x06005A3E RID: 23102 RVA: 0x00485E5C File Offset: 0x00484E5C
	private sprᧃ \u1712()
	{
		int num = 13;
		sprᧃ sprᧃ;
		for (;;)
		{
			sprᧃ = new sprᧃ();
			sprᧃ.ᜀ(this.ᜀ());
			int num2 = 11;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00DD;
				case 1:
					goto IL_00E2;
				case 2:
					num2 = 4;
					continue;
				case 3:
					goto IL_0142;
				case 4:
				{
					string text;
					if (!(text == PdfNamedAction.b("\ue98a\uea8c첎\ufd90\ue192", num)))
					{
						num2 = 0;
						continue;
					}
					sprᧃ.ᜂ(this.\u1714().ᜀ(this.ᜁ));
					if (true)
					{
					}
					num2 = 1;
					continue;
				}
				case 5:
					goto IL_00E2;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DD;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				case 7:
				{
					string text;
					if ((text = this.ᜁ.ᜟ()) != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_0142;
				}
				case 8:
					return sprᧃ;
				case 9:
					if (!this.ᜁ.ᜃ(PdfNamedAction.b("ﮊ\uec8cﮎ\ue590햒ﲔﮖ\uf598", num)))
					{
						num2 = 8;
						continue;
					}
					num2 = 7;
					continue;
				case 10:
				{
					string text;
					if (!(text == PdfNamedAction.b("\ued8a\uea8c첎\ufd90\ue192", num)))
					{
						num2 = 6;
						continue;
					}
					sprᧃ.ᜁ(this.\u1714().ᜀ(this.ᜁ));
					num2 = 12;
					continue;
				}
				case 11:
					goto IL_00E2;
				case 12:
					goto IL_00E2;
				}
				break;
				IL_00DD:
				num2 = 10;
				continue;
				IL_00E2:
				num2 = 9;
				continue;
				IL_0142:
				base.\u171A();
				num2 = 5;
			}
		}
		return sprᧃ;
	}

	// Token: 0x06005A3F RID: 23103 RVA: 0x00486024 File Offset: 0x00485024
	private spr\u2226 ᜑ()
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
		return new spr\u2226();
	}

	// Token: 0x06005A40 RID: 23104 RVA: 0x00486064 File Offset: 0x00485064
	private sprḟ ᜐ()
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
		return new sprḟ();
	}

	// Token: 0x06005A41 RID: 23105 RVA: 0x004860A4 File Offset: 0x004850A4
	private spr\u17D4 ᜏ()
	{
		int num = 8;
		spr\u17D4 spr_u17D;
		for (;;)
		{
			spr_u17D = new spr\u17D4();
			spr_u17D.ᜀ(this.ᜈ());
			spr_u17D.ᜀ(this.ᜁ.ᜀ(PdfNamedAction.b("\uf485\ue787ﺉ\udb8b\ue78d\ue48f晴잓ﺕ聯\uea99鍊", num), false));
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
				int num2 = 17;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 13;
						continue;
					case 1:
						goto IL_0181;
					case 2:
						goto IL_0181;
					case 3:
						num2 = 18;
						continue;
					case 4:
						goto IL_0181;
					case 5:
						num2 = 6;
						continue;
					case 6:
					{
						string text;
						if (!(text == PdfNamedAction.b("\ue185ﮇ욉ﾋ揄", num)))
						{
							num2 = 3;
							continue;
						}
						spr_u17D.ᜀ(this.ᜊ());
						num2 = 11;
						continue;
					}
					case 7:
						goto IL_0181;
					case 8:
						num2 = 16;
						continue;
					case 9:
						num2 = 14;
						continue;
					case 10:
						if (!this.ᜁ.ᜃ(PdfNamedAction.b("\ue185慎\ueb89\ue88b좍憐ﺑ\uf893", num)))
						{
							num2 = 15;
							continue;
						}
						num2 = 12;
						continue;
					case 11:
						goto IL_0181;
					case 12:
					{
						string text;
						if ((text = this.ᜁ.ᜟ()) != null)
						{
							num2 = 5;
							continue;
						}
						goto IL_0124;
					}
					case 13:
					{
						string text;
						if (!(text == PdfNamedAction.b("\uf685\ue987ﺉ\ue48b", num)))
						{
							num2 = 9;
							continue;
						}
						spr_u17D.ᜀ(this.ᜎ());
						num2 = 4;
						continue;
					}
					case 14:
					{
						string text;
						if (!(text == PdfNamedAction.b("\uf285\ue187\ue689\ue98b\udc8d\uf58f\uf191\ue093", num)))
						{
							num2 = 8;
							continue;
						}
						if (true)
						{
						}
						spr_u17D.ᜀ(this.ᜍ());
						num2 = 1;
						continue;
					}
					case 15:
						return spr_u17D;
					case 16:
						goto IL_0124;
					case 17:
						goto IL_0181;
					case 18:
					{
						string text;
						if (!(text == PdfNamedAction.b("\uea85\ue187\ue489", num)))
						{
							num2 = 0;
							continue;
						}
						spr_u17D.ᜀ(this.ᜋ());
						num2 = 7;
						continue;
					}
					}
					break;
					IL_0124:
					base.\u171A();
					num2 = 2;
					continue;
					IL_0181:
					num2 = 10;
				}
				break;
			}
			}
		}
		return spr_u17D;
	}

	// Token: 0x06005A42 RID: 23106 RVA: 0x0048633C File Offset: 0x0048533C
	private spr\u22E5 ᜎ()
	{
		int num = 16;
		spr\u22E5 spr_u22E;
		for (;;)
		{
			spr_u22E = new spr\u22E5();
			spr_u22E.ᜀ(this.ᜌ());
			int num2 = 7;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_00BF;
				case 1:
				{
					string text;
					if (text == PdfNamedAction.b("\ue88d憐ﺑ\uf893슕\uf797좙鍊ﶝ풟", num))
					{
						num2 = 6;
						continue;
					}
					goto IL_0059;
				}
				case 2:
					if (!this.ᜁ.ᜃ(PdfNamedAction.b("ﺍ\uf18f\ue691ﲓ", num)))
					{
						num2 = 4;
						continue;
					}
					num2 = 5;
					continue;
				case 3:
					num2 = 1;
					continue;
				case 4:
					return spr_u22E;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0121;
					default:
					{
						if (false)
						{
						}
						string text;
						if ((text = this.ᜁ.ᜟ()) != null)
						{
							num2 = 3;
							continue;
						}
						goto IL_0059;
					}
					}
					break;
				case 6:
					goto IL_0121;
				case 7:
					goto IL_00BF;
				case 8:
					goto IL_00BF;
				}
				break;
				IL_0059:
				base.\u171A();
				num2 = 0;
				continue;
				IL_00BF:
				num2 = 2;
				continue;
				IL_0121:
				spr_u22E.ᜀ(this.ᜍ());
				num2 = 8;
			}
		}
		return spr_u22E;
	}

	// Token: 0x06005A43 RID: 23107 RVA: 0x0048647C File Offset: 0x0048547C
	private sprᥳ ᜍ()
	{
		int num = 19;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		sprᥳ sprᥳ = new sprᥳ();
		sprᥳ.ᜁ(new spr᪉(this.ᜁ.ᜀ(PdfNamedAction.b("\uf390", num), 0.0)));
		sprᥳ.ᜀ(new spr᪉(this.ᜁ.ᜀ(PdfNamedAction.b("\ue590", num), 0.0)));
		sprᥳ.ᜃ(new spr᪉(this.ᜁ.ᜀ(PdfNamedAction.b("\ufd90", num), 0.0)));
		sprᥳ.ᜂ(new spr᪉(this.ᜁ.ᜀ(PdfNamedAction.b("\ue390", num), 0.0)));
		return sprᥳ;
	}

	// Token: 0x06005A44 RID: 23108 RVA: 0x0048657C File Offset: 0x0048557C
	private DmlPathShadeType ᜌ()
	{
		int num = 12;
		for (;;)
		{
			string text = this.ᜁ.ᜀ(PdfNamedAction.b("憎\ued8b揄\uf88f", num), string.Empty);
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					string text2;
					if ((text2 = text) != null)
					{
						num2 = 6;
						continue;
					}
					return DmlPathShadeType.Shape;
				}
				case 1:
					goto IL_0080;
				case 2:
				{
					string text2;
					if (!(text2 == PdfNamedAction.b("黎\ue48b\uef8d\ue08f\uf791", num)))
					{
						num2 = 8;
						continue;
					}
					goto IL_006E;
				}
				case 3:
				{
					string text2;
					if (!(text2 == PdfNamedAction.b("\uf889\ue98b\ued8d\ue48f", num)))
					{
						num2 = 5;
						continue;
					}
					return DmlPathShadeType.Rectangle;
				}
				case 4:
					goto IL_0111;
				case 5:
					num2 = 1;
					continue;
				case 6:
					num2 = 2;
					continue;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0111;
					default:
					{
						if (false)
						{
						}
						string text2;
						if (!(text2 == PdfNamedAction.b("\ue989\ue58bﲍ\uf38fﺑ\uf193", num)))
						{
							num2 = 4;
							continue;
						}
						return DmlPathShadeType.Circle;
					}
					}
					break;
				case 8:
					num2 = 7;
					continue;
				}
				break;
				IL_0111:
				num2 = 3;
			}
		}
		IL_006E:
		if (true)
		{
		}
		return DmlPathShadeType.Shape;
		IL_0080:
		return DmlPathShadeType.Shape;
	}

	// Token: 0x06005A45 RID: 23109 RVA: 0x004866CC File Offset: 0x004856CC
	private spr\u23D8 ᜋ()
	{
		int num = 6;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		spr\u23D8 spr_u23D = new spr\u23D8();
		spr_u23D.ᜀ(new spr\u1733(this.ᜁ.ᜀ(PdfNamedAction.b("\ue583\ue885\uef87", num), 0.0)));
		spr_u23D.ᜀ(this.ᜁ.ᜀ(PdfNamedAction.b("\uf783\ue585\ue987\ue689\ue98b\uea8d", num), false));
		return spr_u23D;
	}

	// Token: 0x06005A46 RID: 23110 RVA: 0x00486764 File Offset: 0x00485764
	private ArrayList ᜊ()
	{
		int num = 15;
		ArrayList arrayList;
		for (;;)
		{
			arrayList = new ArrayList();
			int num2 = 8;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					if (true)
					{
					}
					string text;
					if ((text = this.ᜁ.ᜟ()) != null)
					{
						num2 = 1;
						continue;
					}
					goto IL_0045;
				}
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return arrayList;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				case 2:
				{
					string text;
					if (text == PdfNamedAction.b("\uea8cﲎ", num))
					{
						num2 = 6;
						continue;
					}
					goto IL_0045;
				}
				case 3:
					goto IL_0098;
				case 4:
					goto IL_0098;
				case 5:
					return arrayList;
				case 6:
					arrayList.Add(this.ᜉ());
					num2 = 3;
					continue;
				case 7:
					if (!this.ᜁ.ᜃ(PdfNamedAction.b("\uea8cﲎ\udd90\ue092\ue194", num)))
					{
						num2 = 5;
						continue;
					}
					num2 = 0;
					continue;
				case 8:
					goto IL_0098;
				}
				break;
				IL_0045:
				base.\u171A();
				num2 = 4;
				continue;
				IL_0098:
				num2 = 7;
			}
		}
		return arrayList;
	}

	// Token: 0x06005A47 RID: 23111 RVA: 0x00486898 File Offset: 0x00485898
	private spr\u187E ᜉ()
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
		spr\u187E spr_u187E = new spr\u187E();
		spr_u187E.ᜀ(new spr᪉(this.ᜁ.ᜀ(PdfNamedAction.b("\uf180\uec82\uf684", num), 0.0)));
		spr_u187E.ᜀ(this.\u1714().ᜀ(this.ᜁ));
		return spr_u187E;
	}

	// Token: 0x06005A48 RID: 23112 RVA: 0x00486928 File Offset: 0x00485928
	private DmlTileFlipMode ᜈ()
	{
		int num = 1;
		for (;;)
		{
			string text = this.ᜁ.ᜀ(PdfNamedAction.b("\u197e\ued80\uea82\uf584", num), string.Empty);
			int num2 = 10;
			for (;;)
			{
				string text2;
				switch (num2)
				{
				case 0:
					num2 = 7;
					continue;
				case 1:
					goto IL_00AC;
				case 2:
					num2 = 1;
					continue;
				case 3:
					num2 = 8;
					continue;
				case 4:
					goto IL_00BC;
				case 5:
					num2 = 6;
					continue;
				case 6:
					if (!(text2 == PdfNamedAction.b("ᅾ\uee80\ued82\ue084", num)))
					{
						num2 = 9;
						continue;
					}
					return DmlTileFlipMode.None;
				case 7:
					if (!(text2 == PdfNamedAction.b("پ", num)))
					{
						num2 = 3;
						continue;
					}
					return DmlTileFlipMode.Vertical;
				case 8:
					if (!(text2 == PdfNamedAction.b("ݾ\uf880", num)))
					{
						if (true)
						{
						}
						num2 = 2;
						continue;
					}
					return DmlTileFlipMode.HorizontalAndVertical;
				case 9:
					num2 = 4;
					continue;
				case 10:
					if ((text2 = text) == null)
					{
						return DmlTileFlipMode.None;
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
						num2 = 5;
						continue;
					}
					break;
				}
				break;
				IL_00BC:
				if (text2 == PdfNamedAction.b("ݾ", num))
				{
					return DmlTileFlipMode.Horizontal;
				}
				num2 = 0;
			}
		}
		return DmlTileFlipMode.Horizontal;
		IL_00AC:
		return DmlTileFlipMode.None;
	}

	// Token: 0x06005A49 RID: 23113 RVA: 0x00486AB4 File Offset: 0x00485AB4
	private spr\u2383 ᜇ()
	{
		int num = 13;
		spr\u2383 spr_u;
		for (;;)
		{
			spr_u = new spr\u2383();
			spr_u.ᜀ((uint)this.ᜁ.ᜀ(PdfNamedAction.b("\uef8aﶌ\ue68e", num), 0));
			spr_u.ᜀ(this.ᜁ.ᜀ(PdfNamedAction.b("力\ue28cﮎ욐朗\ue194ﾖ쪘\uf39aﲜ\uef9e쒠", num), false));
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0126;
				case 1:
					goto IL_018E;
				case 2:
				{
					string text;
					if (!(text == PdfNamedAction.b("\ue98a\ue18c\ue68e\ue190", num)))
					{
						num2 = 13;
						continue;
					}
					spr_u.ᜀ(this.ᜃ());
					num2 = 17;
					continue;
				}
				case 3:
					goto IL_018E;
				case 4:
					if (true)
					{
					}
					goto IL_018E;
				case 5:
					goto IL_0199;
				case 6:
					return spr_u;
				case 7:
					goto IL_018E;
				case 8:
				{
					string text;
					if (!(text == PdfNamedAction.b("ﾊ\ue48c\ue38e\uf490", num)))
					{
						num2 = 16;
						continue;
					}
					spr_u.ᜀ(this.ᜆ());
					num2 = 1;
					continue;
				}
				case 9:
					num2 = 8;
					continue;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0199;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				case 11:
					num2 = 18;
					continue;
				case 12:
				{
					string text;
					if (!(text == PdfNamedAction.b("\uf88aﾌ\uec8e쎐\uf692\uf694\ue396", num)))
					{
						num2 = 11;
						continue;
					}
					spr_u.ᜀ(this.ᜍ());
					num2 = 15;
					continue;
				}
				case 13:
					num2 = 12;
					continue;
				case 14:
				{
					string text;
					if ((text = this.ᜁ.ᜟ()) != null)
					{
						num2 = 10;
						continue;
					}
					goto IL_0126;
				}
				case 15:
					goto IL_018E;
				case 16:
					num2 = 0;
					continue;
				case 17:
					goto IL_018E;
				case 18:
				{
					string text;
					if (!(text == PdfNamedAction.b("\uf88a歷ﶎ\uf490\ue792\uf694ﾖ", num)))
					{
						num2 = 9;
						continue;
					}
					spr_u.ᜀ(this.ᜄ());
					num2 = 3;
					continue;
				}
				}
				break;
				IL_0126:
				base.\u171A();
				num2 = 4;
				continue;
				IL_018E:
				num2 = 5;
				continue;
				IL_0199:
				if (!this.ᜁ.ᜃ(PdfNamedAction.b("\ue98a\ue18c\ue68e\ue190햒ﲔﮖ\uf598", num)))
				{
					num2 = 6;
				}
				else
				{
					num2 = 14;
				}
			}
		}
		return spr_u;
	}

	// Token: 0x06005A4A RID: 23114 RVA: 0x00486D60 File Offset: 0x00485D60
	private spr\u228D ᜆ()
	{
		int num = 2;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		spr\u228D spr_u228D = new spr\u228D();
		spr_u228D.ᜀ(this.ᜅ());
		spr_u228D.ᜀ(this.ᜈ());
		spr_u228D.ᜀ(new spr᪉(this.ᜁ.ᜀ(PdfNamedAction.b("\uf37f嬨", num), 1.0)));
		spr_u228D.ᜁ(new spr᪉(this.ᜁ.ᜀ(PdfNamedAction.b("\uf37fﮁ", num), 1.0)));
		spr_u228D.ᜁ(this.ᜁ.ᜀ(PdfNamedAction.b("\uf47f嬨", num), 0.0));
		spr_u228D.ᜀ(this.ᜁ.ᜀ(PdfNamedAction.b("\uf47fﮁ", num), 0.0));
		return spr_u228D;
	}

	// Token: 0x06005A4B RID: 23115 RVA: 0x00486E70 File Offset: 0x00485E70
	private DmlRectangleAlignment ᜅ()
	{
		int num = 1;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00CC:
			num2 = 2;
			break;
		default:
			if (false)
			{
			}
			num2 = 9;
			break;
		}
		for (;;)
		{
			if (true)
			{
			}
			string text;
			switch (num2)
			{
			case 0:
				goto IL_0205;
			case 1:
				goto IL_00CC;
			case 2:
			{
				int num3;
				switch (num3)
				{
				case 0:
					return DmlRectangleAlignment.TopLeft;
				case 1:
					return DmlRectangleAlignment.Top;
				case 2:
					return DmlRectangleAlignment.TopRight;
				case 3:
					return DmlRectangleAlignment.Left;
				case 4:
					return DmlRectangleAlignment.Center;
				case 5:
					return DmlRectangleAlignment.Right;
				case 6:
					return DmlRectangleAlignment.BottomLeft;
				case 7:
					return DmlRectangleAlignment.Bottom;
				case 8:
					return DmlRectangleAlignment.BottomRight;
				default:
					num2 = 6;
					continue;
				}
				break;
			}
			case 3:
				num2 = 7;
				continue;
			case 4:
				spr᱅.ᮒ = new Dictionary<string, int>(9)
				{
					{
						PdfNamedAction.b("\u0b7e\ued80", num),
						0
					},
					{
						PdfNamedAction.b("\u0b7e", num),
						1
					},
					{
						PdfNamedAction.b("\u0b7e\uf380", num),
						2
					},
					{
						PdfNamedAction.b("\u137e", num),
						3
					},
					{
						PdfNamedAction.b("᱾\uf580\uf182", num),
						4
					},
					{
						PdfNamedAction.b("ൾ", num),
						5
					},
					{
						PdfNamedAction.b("ᵾ\ued80", num),
						6
					},
					{
						PdfNamedAction.b("ᵾ", num),
						7
					},
					{
						PdfNamedAction.b("ᵾ\uf380", num),
						8
					}
				};
				num2 = 8;
				continue;
			case 5:
			{
				int num3;
				if (spr᱅.ᮒ.TryGetValue(text, out num3))
				{
					num2 = 1;
					continue;
				}
				return DmlRectangleAlignment.TopLeft;
			}
			case 6:
				num2 = 0;
				continue;
			case 7:
				if (spr᱅.ᮒ == null)
				{
					num2 = 4;
					continue;
				}
				goto IL_00A5;
			case 8:
				goto IL_00A5;
			}
			if ((text = this.ᜁ.ᜀ(PdfNamedAction.b("Ṿ\ued80\ue482\ueb84", num), string.Empty)) != null)
			{
				num2 = 3;
				continue;
			}
			return DmlRectangleAlignment.TopLeft;
			IL_00A5:
			num2 = 5;
		}
		return DmlRectangleAlignment.Center;
		IL_0205:
		return DmlRectangleAlignment.TopLeft;
	}

	// Token: 0x06005A4C RID: 23116 RVA: 0x004870B0 File Offset: 0x004860B0
	private spr\u2106 ᜄ()
	{
		int num = 8;
		spr\u2106 spr_u;
		for (;;)
		{
			spr_u = new spr\u2106();
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					string text;
					if (text == PdfNamedAction.b("\ue085\ue187\ue689\ue08b\udc8d\uf58f\uf191\ue093", num))
					{
						num2 = 7;
						continue;
					}
					goto IL_0045;
				}
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return spr_u;
					default:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				case 2:
					return spr_u;
				case 3:
					goto IL_008C;
				case 4:
					goto IL_008C;
				case 5:
					if (true)
					{
					}
					if (!this.ᜁ.ᜃ(PdfNamedAction.b("\uf585ﲇ\uf889\ue98b揄\uf38f晴", num)))
					{
						num2 = 2;
						continue;
					}
					num2 = 6;
					continue;
				case 6:
				{
					string text;
					if ((text = this.ᜁ.ᜟ()) != null)
					{
						num2 = 1;
						continue;
					}
					goto IL_0045;
				}
				case 7:
					spr_u.ᜀ(this.ᜍ());
					num2 = 3;
					continue;
				case 8:
					goto IL_008C;
				}
				break;
				IL_0045:
				base.\u171A();
				num2 = 8;
				continue;
				IL_008C:
				num2 = 5;
			}
		}
		return spr_u;
	}

	// Token: 0x06005A4D RID: 23117 RVA: 0x004871E0 File Offset: 0x004861E0
	private spr\u2501 ᜃ()
	{
		int num = 19;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		spr\u2501 spr_u = new spr\u2501();
		spr_u.ᜀ(this.ᜁ());
		spr_u.ᜁ(this.ᜁ.ᜀ(PdfNamedAction.b("\uf490ﺒ\uf794\uf296ﶘ", num), string.Empty));
		spr_u.ᜀ(this.ᜁ.ᜀ(PdfNamedAction.b("\ufd90朗ﮔﲖ", num), string.Empty));
		spr_u.ᜀ(this.ᜂ());
		return spr_u;
	}

	// Token: 0x06005A4E RID: 23118 RVA: 0x0048728C File Offset: 0x0048628C
	private ArrayList ᜂ()
	{
		ArrayList arrayList;
		for (;;)
		{
			arrayList = new ArrayList();
			string text = this.ᜁ.ᜟ();
			int num = 2;
			for (;;)
			{
				if (true)
				{
				}
				spr\u1945 spr_u;
				switch (num)
				{
				case 0:
					goto IL_004E;
				case 1:
					if (spr_u != null)
					{
						num = 4;
						continue;
					}
					goto IL_004E;
				case 2:
					goto IL_004E;
				case 3:
					return arrayList;
				case 4:
					goto IL_006E;
				case 5:
					if (!this.ᜁ.ᜃ(text))
					{
						num = 3;
						continue;
					}
					spr_u = this.\u1715().ᜀ(this.ᜁ);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006E;
					default:
						if (false)
						{
						}
						num = 1;
						continue;
					}
					break;
				}
				break;
				IL_004E:
				num = 5;
				continue;
				IL_006E:
				arrayList.Add(spr_u);
				num = 0;
			}
		}
		return arrayList;
	}

	// Token: 0x06005A4F RID: 23119 RVA: 0x00487364 File Offset: 0x00486364
	private new DmlCompressionState ᜁ()
	{
		int num = 16;
		for (;;)
		{
			IL_0009:
			int num2 = 2;
			for (;;)
			{
				string text;
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						num2 = 7;
						continue;
					}
					break;
				case 1:
					num2 = 5;
					continue;
				case 3:
					num2 = 12;
					continue;
				case 4:
					num2 = 11;
					continue;
				case 5:
					if (!(text == PdfNamedAction.b("\ueb8dﶏ\uf391ﶓ歹", num)))
					{
						num2 = 0;
						continue;
					}
					return DmlCompressionState.Email;
				case 6:
					goto IL_0090;
				case 7:
					if (!(text == PdfNamedAction.b("ﶍ\uf38f\ue091\uf193\uf395\uf697", num)))
					{
						num2 = 4;
						continue;
					}
					return DmlCompressionState.Screen;
				case 8:
					num2 = 6;
					continue;
				case 9:
					num2 = 10;
					continue;
				case 10:
					if (!(text == PdfNamedAction.b("\ue08dﾏﲑ\uf193", num)))
					{
						num2 = 8;
						continue;
					}
					return DmlCompressionState.None;
				case 11:
					if (true)
					{
					}
					if (!(text == PdfNamedAction.b("ﺍ\ue28fﮑ望\ue295", num)))
					{
						num2 = 3;
						continue;
					}
					return DmlCompressionState.Print;
				case 12:
					if (!(text == PdfNamedAction.b("\ue68d\ue18f\ue291\ue693ﾕ\uf697\uee99", num)))
					{
						num2 = 9;
						continue;
					}
					return DmlCompressionState.HighQualityPrint;
				}
				if ((text = this.ᜁ.ᜀ(PdfNamedAction.b("\ued8d\ue38f\ue691\uf593\ue295ﶗ", num), string.Empty)) == null)
				{
					return DmlCompressionState.Email;
				}
				num2 = 1;
			}
		}
		return DmlCompressionState.Screen;
		IL_0090:
		return DmlCompressionState.Email;
	}

	// Token: 0x06005A50 RID: 23120 RVA: 0x00487524 File Offset: 0x00486524
	private HatchStyle ᜀ()
	{
		int num = 19;
		for (;;)
		{
			string text = this.ᜁ.ᜀ(PdfNamedAction.b("\ue190\ue192\ue694\ue396", num), string.Empty);
			int num2 = 8;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					num2 = 4;
					continue;
				case 1:
					spr᱅.ᮓ = new Dictionary<string, int>(54)
					{
						{
							PdfNamedAction.b("\ue190\uf092\ue194ꊖ", num),
							0
						},
						{
							PdfNamedAction.b("\ue190\uf092\ue194Ꚗꦘ", num),
							1
						},
						{
							PdfNamedAction.b("\ue190\uf092\ue194ꖖꦘ", num),
							2
						},
						{
							PdfNamedAction.b("\ue190\uf092\ue194ꖖ겘", num),
							3
						},
						{
							PdfNamedAction.b("\ue190\uf092\ue194꒖ꦘ", num),
							4
						},
						{
							PdfNamedAction.b("\ue190\uf092\ue194ꎖꦘ", num),
							5
						},
						{
							PdfNamedAction.b("\ue190\uf092\ue194ꊖꦘ", num),
							6
						},
						{
							PdfNamedAction.b("\ue190\uf092\ue194ꆖꦘ", num),
							7
						},
						{
							PdfNamedAction.b("\ue190\uf092\ue194ꂖꦘ", num),
							8
						},
						{
							PdfNamedAction.b("\ue190\uf092\ue194ꂖ겘", num),
							9
						},
						{
							PdfNamedAction.b("\ue190\uf092\ue194꾖ꦘ", num),
							10
						},
						{
							PdfNamedAction.b("\ue190\uf092\ue194꺖ꦘ", num),
							11
						},
						{
							PdfNamedAction.b("戀ﲒ\ue794\ued96", num),
							12
						},
						{
							PdfNamedAction.b("\ue790\uf692\ue794\ue396", num),
							13
						},
						{
							PdfNamedAction.b("\ufd90\ue792\udd94\uf896\ueb98\ue19a", num),
							14
						},
						{
							PdfNamedAction.b("\ufd90\ue792쎔\uf296\ueb98\uef9a", num),
							15
						},
						{
							PdfNamedAction.b("\uf590\uf892\udd94\uf896\ueb98\ue19a", num),
							16
						},
						{
							PdfNamedAction.b("\uf590\uf892쎔\uf296\ueb98\uef9a", num),
							17
						},
						{
							PdfNamedAction.b("ﾐ\uf292\ue794\udf96\uf698\ue99a\ue79c", num),
							18
						},
						{
							PdfNamedAction.b("ﾐ\uf292\ue794솖ﲘ\ue99a\ue99c", num),
							19
						},
						{
							PdfNamedAction.b("\uf590\uf292\ue694ﾖ톘\uf49a\uef9c\ue59e", num),
							20
						},
						{
							PdfNamedAction.b("\uf590\uf292\ue694ﾖ쾘ﺚ\uef9c\ueb9e", num),
							21
						},
						{
							PdfNamedAction.b("\uf290\ue192杖\ue496\uea98", num),
							22
						},
						{
							PdfNamedAction.b("\uf590ﶒ톔ﺖ\uf898ﲚ", num),
							23
						},
						{
							PdfNamedAction.b("\ue490\ue392톔ﺖ\uf898ﲚ", num),
							24
						},
						{
							PdfNamedAction.b("\ufd90\ue792톔練\udd98\uf29aﲜ\uf89e", num),
							25
						},
						{
							PdfNamedAction.b("\ufd90\ue792삔\ue796\udd98\uf29aﲜ\uf89e", num),
							26
						},
						{
							PdfNamedAction.b("\uf590\uf892톔練\udd98\uf29aﲜ\uf89e", num),
							27
						},
						{
							PdfNamedAction.b("\uf590\uf892삔\ue796\udd98\uf29aﲜ\uf89e", num),
							28
						},
						{
							PdfNamedAction.b("\ue690\uf792톔練\udd98\uf29aﲜ\uf89e", num),
							29
						},
						{
							PdfNamedAction.b("\ue690\uf792삔\ue796\udd98\uf29aﲜ\uf89e", num),
							30
						},
						{
							PdfNamedAction.b("\uf590\uf292\ue694ﾖ\udd98\uf59a\ud99c\uf69e삠쒢", num),
							31
						},
						{
							PdfNamedAction.b("\uf590\uf292\ue694ﾖ처\ueb9a\ud99c\uf69e삠쒢", num),
							32
						},
						{
							PdfNamedAction.b("\uf590朗\uf494\uf096\uda98\ue99a\uf29c\uec9e튠", num),
							33
						},
						{
							PdfNamedAction.b("\ue290ﺒ횔ﾖﲘ\uf89a\uf69c", num),
							34
						},
						{
							PdfNamedAction.b("\ufd90\uf492횔ﾖﲘ\uf89a\uf69c", num),
							35
						},
						{
							PdfNamedAction.b("\ue290ﺒ튔\ue596\uf098ﾚ", num),
							36
						},
						{
							PdfNamedAction.b("\ufd90\uf492튔\ue596\uf098ﾚ", num),
							37
						},
						{
							PdfNamedAction.b("\uf590ﲒ\ue194킖\ueb98\uf29a列", num),
							38
						},
						{
							PdfNamedAction.b("\ue290ﺒ횔\uf896\uf798ﶚ\uf89c\ueb9e햠쪢", num),
							39
						},
						{
							PdfNamedAction.b("\ufd90\uf492횔\uf896\uf798ﶚ\uf89c\ueb9e햠쪢", num),
							40
						},
						{
							PdfNamedAction.b("戀ﲒ\ue794\ued96\udb98\ue99a\uf49cﲞ쪠", num),
							41
						},
						{
							PdfNamedAction.b("\uf590朗\uf494\uf096\udb98\ue99a\uf49cﲞ쪠", num),
							42
						},
						{
							PdfNamedAction.b("\ue290ﲒ璉ﺖﶘ\udf9a\uf09c\uf19e얠", num),
							43
						},
						{
							PdfNamedAction.b("ﺐ\ue392\uf094練\udd98\uf69a\uf39cﮞ", num),
							44
						},
						{
							PdfNamedAction.b("\uf590ﲒ\ue194펖\uf498\uf59a列", num),
							45
						},
						{
							PdfNamedAction.b("\ue190ﾒ\uf494ﺖﶘ", num),
							46
						},
						{
							PdfNamedAction.b("\ue290\ue392ﶔ\uf296\ueb98ﺚ", num),
							47
						},
						{
							PdfNamedAction.b("\ue690\uf692\uf494\ue196ﲘ", num),
							48
						},
						{
							PdfNamedAction.b("\uf590朗\ue394\uf896\ued98", num),
							49
						},
						{
							PdfNamedAction.b("\ue290ﮒﲔ練ﺘ\uf79a\uf89c", num),
							50
						},
						{
							PdfNamedAction.b("\ue690\uf292\ue394\uf296", num),
							51
						},
						{
							PdfNamedAction.b("\ue590\ue192\uf094ﮖ\uf598\uf29a\uee9c", num),
							52
						},
						{
							PdfNamedAction.b("\ueb90朗\uf294춖\uf898ﲚ", num),
							53
						}
					};
					num2 = 9;
					continue;
				case 2:
				{
					int num3;
					switch (num3)
					{
					case 0:
						return HatchStyle.Percent05;
					case 1:
						return HatchStyle.Percent10;
					case 2:
						return HatchStyle.Percent20;
					case 3:
						return HatchStyle.Percent25;
					case 4:
						return HatchStyle.Percent30;
					case 5:
						return HatchStyle.Percent40;
					case 6:
						return HatchStyle.Percent50;
					case 7:
						return HatchStyle.Percent60;
					case 8:
						return HatchStyle.Percent70;
					case 9:
						return HatchStyle.Percent75;
					case 10:
						return HatchStyle.Percent80;
					case 11:
						return HatchStyle.Percent90;
					case 12:
						return HatchStyle.Horizontal;
					case 13:
						return HatchStyle.Vertical;
					case 14:
						return HatchStyle.LightHorizontal;
					case 15:
						return HatchStyle.LightVertical;
					case 16:
						return HatchStyle.DarkHorizontal;
					case 17:
						return HatchStyle.DarkVertical;
					case 18:
						return HatchStyle.NarrowHorizontal;
					case 19:
						return HatchStyle.NarrowVertical;
					case 20:
						return HatchStyle.DashedHorizontal;
					case 21:
						return HatchStyle.DashedVertical;
					case 22:
						return HatchStyle.Cross;
					case 23:
						return HatchStyle.BackwardDiagonal;
					case 24:
						return HatchStyle.ForwardDiagonal;
					case 25:
						return HatchStyle.LightDownwardDiagonal;
					case 26:
						return HatchStyle.LightUpwardDiagonal;
					case 27:
						return HatchStyle.DarkDownwardDiagonal;
					case 28:
						return HatchStyle.DarkUpwardDiagonal;
					case 29:
						return HatchStyle.WideDownwardDiagonal;
					case 30:
						return HatchStyle.WideUpwardDiagonal;
					case 31:
						return HatchStyle.DashedDownwardDiagonal;
					case 32:
						return HatchStyle.DashedUpwardDiagonal;
					case 33:
						return HatchStyle.DiagonalCross;
					case 34:
						return HatchStyle.SmallCheckerBoard;
					case 35:
						return HatchStyle.LargeCheckerBoard;
					case 36:
						return HatchStyle.SmallGrid;
					case 37:
						goto IL_061D;
					case 38:
						return HatchStyle.DottedGrid;
					case 39:
						return HatchStyle.SmallConfetti;
					case 40:
						return HatchStyle.LargeConfetti;
					case 41:
						return HatchStyle.HorizontalBrick;
					case 42:
						return HatchStyle.DiagonalBrick;
					case 43:
						return HatchStyle.SolidDiamond;
					case 44:
						return HatchStyle.OutlinedDiamond;
					case 45:
						return HatchStyle.DottedDiamond;
					case 46:
						return HatchStyle.Plaid;
					case 47:
						return HatchStyle.Sphere;
					case 48:
						return HatchStyle.Weave;
					case 49:
						return HatchStyle.Divot;
					case 50:
						return HatchStyle.Shingle;
					case 51:
						return HatchStyle.Wave;
					case 52:
						return HatchStyle.Trellis;
					case 53:
						return HatchStyle.ZigZag;
					default:
						num2 = 0;
						continue;
					}
					break;
				}
				case 3:
					num2 = 6;
					continue;
				case 4:
					goto IL_05F7;
				case 5:
					num2 = 2;
					continue;
				case 6:
					if (spr᱅.ᮓ == null)
					{
						num2 = 1;
						continue;
					}
					goto IL_05B4;
				case 7:
				{
					int num3;
					string text2;
					if (spr᱅.ᮓ.TryGetValue(text2, out num3))
					{
						num2 = 5;
						continue;
					}
					return HatchStyle.Horizontal;
				}
				case 8:
				{
					string text2;
					if ((text2 = text) != null)
					{
						num2 = 3;
						continue;
					}
					return HatchStyle.Horizontal;
				}
				case 9:
					goto IL_05B4;
				}
				break;
				IL_05B4:
				num2 = 7;
			}
		}
		return HatchStyle.SmallGrid;
		IL_05F7:
		return HatchStyle.Horizontal;
		IL_061D:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return HatchStyle.Percent30;
		default:
			if (false)
			{
			}
			return HatchStyle.Cross;
		}
		return HatchStyle.DarkDownwardDiagonal;
	}

	// Token: 0x04003F33 RID: 16179
	private sprᲬ ᜀ;

	// Token: 0x04003F34 RID: 16180
	private new spr\u2449 ᜁ;
}
