using System;
using System.Collections.Generic;
using Spire.Pdf.Actions;
using Spire.Pdf.ColorSpace;
using Spire.Pdf.Graphics;

// Token: 0x0200046F RID: 1135
internal class spr\u25C9 : spr\u1C3E
{
	// Token: 0x06001D6A RID: 7530 RVA: 0x00168300 File Offset: 0x00167300
	private Dictionary<spr\u23E2, spr\u2017> ᜁ()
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
		return this.ᜂ();
	}

	// Token: 0x06001D6B RID: 7531 RVA: 0x00168344 File Offset: 0x00167344
	internal spr\u25C9()
	{
	}

	// Token: 0x06001D6C RID: 7532 RVA: 0x00168364 File Offset: 0x00167364
	internal spr\u25C9(spr\u1C3E A_0)
		: base(A_0)
	{
	}

	// Token: 0x06001D6D RID: 7533 RVA: 0x00168384 File Offset: 0x00167384
	internal spr\u2017 ᜀ(sprℓ A_0)
	{
		int num = 1;
		int num2 = 4;
		spr\u2017 spr_u;
		for (;;)
		{
			spr\u23E2 spr_u23E;
			switch (num2)
			{
			case 0:
				goto IL_0049;
			case 1:
				goto IL_0047;
			case 2:
			{
				string text = this.ᜀ();
				spr_u = new spr\u2017(text);
				this.ᜁ()[spr_u23E] = spr_u;
				this.ᜀ(A_0, spr_u);
				num2 = 6;
				continue;
			}
			case 3:
				if (true)
				{
				}
				if (spr\u2017.ᜁ(spr_u, null))
				{
					num2 = 2;
					continue;
				}
				goto IL_00FF;
			case 5:
				if (this.ᜁ().ContainsKey(spr_u23E))
				{
					num2 = 7;
					continue;
				}
				goto IL_0049;
			case 6:
				goto IL_00FF;
			case 7:
				goto IL_006F;
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			spr_u23E = A_0.ᜀ();
			spr_u = null;
			num2 = 5;
			continue;
			IL_0049:
			num2 = 3;
			continue;
			IL_006F:
			spr_u = this.ᜁ()[spr_u23E];
			num2 = 0;
			continue;
			IL_00FF:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_006F;
			}
			goto Block_4;
		}
		IL_0047:
		throw new ArgumentNullException(PdfNamedAction.b("ၾ\ue380\ue982", num));
		Block_4:
		if (false)
		{
		}
		return spr_u;
	}

	// Token: 0x06001D6E RID: 7534 RVA: 0x001684B8 File Offset: 0x001674B8
	internal Dictionary<spr\u23E2, spr\u2017> ᜂ()
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			spr\u23E2 spr_u23E;
			spr\u1736 spr_u;
			spr\u1C3E spr_u1C3E;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00B8:
				spr_u = spr_u23E as spr\u1736;
				spr_u1C3E = spr_u23E as spr\u1C3E;
				num2 = 7;
				break;
			default:
				if (false)
				{
				}
				num2 = 0;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 1:
					if (spr_u23E != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_01F5;
				case 2:
					goto IL_0134;
				case 3:
					if (spr_u1C3E != null)
					{
						num2 = 8;
						continue;
					}
					goto IL_01F5;
				case 4:
					this.ᜀ = new Dictionary<spr\u23E2, spr\u2017>();
					spr_u23E = base.ᜈ(PdfNamedAction.b("쎄\ue886\ue788ﾊ", num));
					num2 = 1;
					continue;
				case 5:
					try
					{
						num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								num2 = 4;
								continue;
							case 3:
							{
								Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator;
								if (!enumerator.MoveNext())
								{
									num2 = 0;
									continue;
								}
								KeyValuePair<spr\u2017, spr\u23E2> keyValuePair = enumerator.Current;
								spr\u23E2 spr_u23E2 = spr\u202B.ᜂ(keyValuePair.Value);
								spr\u2017 key = keyValuePair.Key;
								this.ᜀ[spr_u23E2] = key;
								num2 = 1;
								continue;
							}
							case 4:
								goto IL_01C8;
							}
							IL_0169:
							num2 = 3;
							continue;
							goto IL_0169;
						}
						IL_01C8:
						goto IL_01F5;
					}
					finally
					{
						Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					goto IL_01D8;
				case 6:
					goto IL_01D8;
				case 7:
					if (spr\u1736.ᜀ(spr_u, null))
					{
						num2 = 6;
						continue;
					}
					goto IL_009E;
				case 8:
				{
					Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator = spr_u1C3E.\u1714().GetEnumerator();
					num2 = 5;
					continue;
				}
				case 9:
					goto IL_009E;
				}
				if (this.ᜀ == null)
				{
					num2 = 4;
					continue;
				}
				goto IL_01F5;
				IL_009E:
				num2 = 3;
				continue;
				IL_01D8:
				spr_u1C3E = spr\u202B.ᜂ(spr_u23E) as spr\u1C3E;
				num2 = 9;
			}
			IL_0134:
			if (true)
			{
			}
			goto IL_00B8;
			IL_01F5:
			return this.ᜀ;
		}
		}
	}

	// Token: 0x06001D6F RID: 7535 RVA: 0x001686D0 File Offset: 0x001676D0
	internal void ᜀ(string A_0)
	{
		int num = 8;
		int num2 = 2;
		for (;;)
		{
			spr\u2077 spr_u;
			spr\u2017 spr_u2;
			switch (num2)
			{
			case 0:
				spr_u.ᜃ(spr_u2);
				num2 = 3;
				continue;
			case 1:
				if (spr_u == null)
				{
					num2 = 6;
					continue;
				}
				goto IL_006F;
			case 3:
				goto IL_00E2;
			case 4:
				goto IL_0051;
			case 5:
				goto IL_006F;
			case 6:
				spr_u = new spr\u2077();
				base.ᜀ(PdfNamedAction.b("횅慎\ue589\uef8b\udd8d\uf58f\ue691", num), spr_u);
				num2 = 5;
				continue;
			case 7:
				if (!spr_u.ᜀ(spr_u2))
				{
					num2 = 0;
					continue;
				}
				return;
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			spr_u = base.ᜈ(PdfNamedAction.b("횅慎\ue589\uef8b\udd8d\uf58f\ue691", num)) as spr\u2077;
			if (true)
			{
			}
			num2 = 1;
			continue;
			IL_006F:
			spr_u2 = new spr\u2017(A_0);
			num2 = 7;
		}
		IL_0051:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return;
		default:
			if (false)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uf685慎\ue589\uef8b\udd8d\uf58f\ue691\uda93\uf795\uf597ﾙ", num));
		}
		IL_00E2:;
	}

	// Token: 0x06001D70 RID: 7536 RVA: 0x00168804 File Offset: 0x00167804
	private string ᜀ()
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
		return Guid.NewGuid().ToString();
	}

	// Token: 0x06001D71 RID: 7537 RVA: 0x00168854 File Offset: 0x00167854
	private void ᜀ(sprℓ A_0, spr\u2017 A_1)
	{
		switch (0)
		{
		default:
		{
			PdfFontBase pdfFontBase;
			spr\u2083 spr_u;
			PdfColorSpaces pdfColorSpaces;
			PdfTemplate pdfTemplate;
			PdfImage pdfImage;
			PdfBrush pdfBrush;
			for (;;)
			{
				pdfFontBase = A_0 as PdfFontBase;
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0077;
					case 1:
						if (pdfFontBase.Name.Trim().Length > 0)
						{
							num = 14;
							continue;
						}
						goto IL_008F;
					case 2:
						if (spr_u != null)
						{
							num = 7;
							continue;
						}
						pdfColorSpaces = A_0 as PdfColorSpaces;
						num = 8;
						continue;
					case 3:
						goto IL_015C;
					case 4:
						goto IL_01E4;
					case 5:
						if (pdfFontBase != null)
						{
							num = 0;
							continue;
						}
						goto IL_008F;
					case 6:
						goto IL_011E;
					case 7:
						goto IL_01BA;
					case 8:
					{
						if (pdfColorSpaces != null)
						{
							num = 6;
							continue;
						}
						spr\u1C3E spr_u1C3E = A_0 as spr\u1C3E;
						num = 9;
						continue;
					}
					case 9:
					{
						spr\u1C3E spr_u1C3E;
						if (spr_u1C3E != null)
						{
							num = 16;
							continue;
						}
						return;
					}
					case 10:
						if (pdfTemplate != null)
						{
							num = 13;
							continue;
						}
						pdfImage = A_0 as PdfImage;
						num = 11;
						continue;
					case 11:
						if (pdfImage != null)
						{
							num = 4;
							continue;
						}
						pdfBrush = A_0 as PdfBrush;
						num = 12;
						continue;
					case 12:
						if (pdfBrush != null)
						{
							num = 3;
							continue;
						}
						spr_u = A_0 as spr\u2083;
						num = 2;
						continue;
					case 13:
						goto IL_00BE;
					case 14:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0077;
						default:
							goto IL_00E3;
						}
						break;
					case 15:
						goto IL_0135;
					case 16:
						this.ᜀ(pdfColorSpaces, A_1);
						num = 15;
						continue;
					}
					break;
					IL_0077:
					num = 1;
					continue;
					IL_008F:
					pdfTemplate = A_0 as PdfTemplate;
					num = 10;
				}
			}
			IL_00BE:
			this.ᜀ(pdfTemplate, A_1);
			return;
			IL_00E3:
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜀ(pdfFontBase, A_1);
			return;
			IL_011E:
			this.ᜀ(pdfColorSpaces, A_1);
			return;
			IL_0135:
			return;
			IL_015C:
			this.ᜀ(pdfBrush, A_1);
			return;
			IL_01BA:
			this.ᜀ(spr_u, A_1);
			return;
			IL_01E4:
			this.ᜀ(pdfImage, A_1);
			return;
		}
		}
	}

	// Token: 0x06001D72 RID: 7538 RVA: 0x00168A84 File Offset: 0x00167A84
	internal void ᜀ(PdfFontBase A_0, spr\u2017 A_1)
	{
		int num = 8;
		spr\u1C3E spr_u1C3E;
		for (;;)
		{
			spr_u1C3E = null;
			spr\u23E2 spr_u23E = base.ᜈ(PdfNamedAction.b("삅\ue787\ue489\uf88b", num));
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00B8;
				case 1:
				{
					spr\u1736 spr_u;
					if (spr\u1736.ᜀ(spr_u, null))
					{
						num2 = 5;
						continue;
					}
					goto IL_00E9;
				}
				case 2:
					if (spr_u23E != null)
					{
						if (true)
						{
						}
						num2 = 4;
						continue;
					}
					spr_u1C3E = new spr\u1C3E();
					base.ᜀ(PdfNamedAction.b("삅\ue787\ue489\uf88b", num), spr_u1C3E);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B8;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				case 3:
					goto IL_009F;
				case 4:
				{
					spr\u1736 spr_u = spr_u23E as spr\u1736;
					spr_u1C3E = spr_u23E as spr\u1C3E;
					num2 = 1;
					continue;
				}
				case 5:
					spr_u1C3E = spr\u202B.ᜂ(spr_u23E) as spr\u1C3E;
					num2 = 0;
					continue;
				}
				break;
			}
		}
		IL_009F:
		IL_00B8:
		IL_00E9:
		spr_u1C3E.ᜀ(A_1, new spr\u1736(((sprℓ)A_0).ᜀ()));
	}

	// Token: 0x06001D73 RID: 7539 RVA: 0x00168B98 File Offset: 0x00167B98
	internal void ᜀ(string A_0, spr\u1736 A_1)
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
		this.ᜁ.ᜀ(A_0, A_1);
		base.ᜀ(PdfNamedAction.b("\udb8aﾌ\ue08e\ue190\uf692\ue794\ue396\uf098ﺚ\uee9c", num), this.ᜁ);
	}

	// Token: 0x06001D74 RID: 7540 RVA: 0x00168C04 File Offset: 0x00167C04
	private void ᜀ(PdfTemplate A_0, spr\u2017 A_1)
	{
		int num = 13;
		int num2 = 3;
		spr\u1C3E spr_u1C3E;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00F6;
			case 1:
				goto IL_0121;
			case 2:
				if (spr_u1C3E == null)
				{
					num2 = 5;
					continue;
				}
				goto IL_0123;
			case 4:
				goto IL_006C;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00F6;
				default:
					if (false)
					{
					}
					spr_u1C3E = new spr\u1C3E();
					base.ᜀ(PdfNamedAction.b("펊슌\ued8eﮐ\uf692\uf694\ue396", num), spr_u1C3E);
					num2 = 1;
					continue;
				}
				break;
			case 6:
				if (true)
				{
				}
				spr_u1C3E = (base.ᜈ(PdfNamedAction.b("펊슌\ued8eﮐ\uf692\uf694\ue396", num)) as spr\u1736).ᜅ() as spr\u1C3E;
				num2 = 0;
				continue;
			}
			if (base.ᜈ(PdfNamedAction.b("펊슌\ued8eﮐ\uf692\uf694\ue396", num)) is spr\u1736)
			{
				num2 = 6;
				continue;
			}
			spr_u1C3E = base.ᜈ(PdfNamedAction.b("펊슌\ued8eﮐ\uf692\uf694\ue396", num)) as spr\u1C3E;
			num2 = 4;
			continue;
			IL_006C:
			num2 = 2;
			continue;
			IL_00F6:
			goto IL_006C;
		}
		IL_0121:
		IL_0123:
		spr_u1C3E.ᜀ(A_1, new spr\u1736(((sprℓ)A_0).ᜀ()));
	}

	// Token: 0x06001D75 RID: 7541 RVA: 0x00168D48 File Offset: 0x00167D48
	private void ᜀ(PdfImage A_0, spr\u2017 A_1)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			spr\u1C3E spr_u1C3E;
			for (;;)
			{
				spr_u1C3E = base.ᜈ(PdfNamedAction.b("획\udf8f\uf091ﺓ\uf395ﮗ\uee99", num)) as spr\u1C3E;
				spr\u1736 spr_u = base.ᜈ(PdfNamedAction.b("획\udf8f\uf091ﺓ\uf395ﮗ\uee99", num)) as spr\u1736;
				spr\u1C3E spr_u1C3E2 = new spr\u1C3E();
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						try
						{
							num2 = 2;
							for (;;)
							{
								switch (num2)
								{
								case 0:
								{
									Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num2 = 4;
										continue;
									}
									KeyValuePair<spr\u2017, spr\u23E2> keyValuePair = enumerator.Current;
									spr_u1C3E.ᜀ(keyValuePair.Key, keyValuePair.Value as spr\u1736);
									num2 = 3;
									continue;
								}
								case 1:
									goto IL_0111;
								case 4:
									num2 = 1;
									continue;
								}
								IL_00BF:
								num2 = 0;
								continue;
								goto IL_00BF;
							}
							IL_0111:
							goto IL_01C2;
						}
						finally
						{
							Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator;
							((IDisposable)enumerator).Dispose();
						}
						goto IL_0124;
					case 1:
						spr_u1C3E2 = spr_u.ᜅ() as spr\u1C3E;
						num2 = 3;
						continue;
					case 2:
						if (spr_u1C3E == null)
						{
							num2 = 5;
							continue;
						}
						goto IL_0124;
					case 3:
						goto IL_0124;
					case 4:
					{
						spr_u1C3E = new spr\u1C3E();
						base.ᜀ(PdfNamedAction.b("획\udf8f\uf091ﺓ\uf395ﮗ\uee99", num), spr_u1C3E);
						Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator = spr_u1C3E2.\u1714().GetEnumerator();
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					case 5:
						num2 = 7;
						continue;
					case 6:
						if (spr_u1C3E == null)
						{
							goto IL_0136;
						}
						goto IL_01C2;
					case 7:
						if (spr\u1736.ᜀ(spr_u, null))
						{
							num2 = 1;
							continue;
						}
						goto IL_0124;
					}
					break;
					IL_0124:
					num2 = 6;
					continue;
					IL_0136:
					num2 = 4;
					continue;
					IL_01C2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0136;
					}
					goto Block_4;
				}
			}
			Block_4:
			if (false)
			{
			}
			spr_u1C3E.ᜀ(A_1, new spr\u1736(((sprℓ)A_0).ᜀ()));
			return;
		}
		}
	}

	// Token: 0x06001D76 RID: 7542 RVA: 0x00168F60 File Offset: 0x00167F60
	private void ᜀ(PdfBrush A_0, spr\u2017 A_1)
	{
		int num = 14;
		for (;;)
		{
			spr\u23E2 spr_u23E = (A_0 as sprℓ).ᜀ();
			int num2 = 3;
			for (;;)
			{
				if (true)
				{
				}
				spr\u1C3E spr_u1C3E;
				switch (num2)
				{
				case 0:
					return;
				case 1:
					spr_u1C3E = base.ᜈ(PdfNamedAction.b("\udc8b\uef8d\ue48f\ue691\uf193\ue495\uf697", num)) as spr\u1C3E;
					num2 = 4;
					continue;
				case 2:
					IL_00AE:
					goto IL_0055;
				case 3:
					if (spr_u23E != null)
					{
						num2 = 1;
						continue;
					}
					return;
				case 4:
					if (spr_u1C3E == null)
					{
						num2 = 5;
						continue;
					}
					goto IL_0055;
				case 5:
					spr_u1C3E = new spr\u1C3E();
					base.ᜀ(PdfNamedAction.b("\udc8b\uef8d\ue48f\ue691\uf193\ue495\uf697", num), spr_u1C3E);
					num2 = 2;
					continue;
				}
				break;
				IL_0055:
				spr_u1C3E.ᜀ(A_1, new spr\u1736(spr_u23E));
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00AE;
				default:
					if (false)
					{
					}
					num2 = 0;
					break;
				}
			}
		}
	}

	// Token: 0x06001D77 RID: 7543 RVA: 0x00169060 File Offset: 0x00168060
	private void ᜀ(spr\u2083 A_0, spr\u2017 A_1)
	{
		int num = 19;
		for (;;)
		{
			spr\u23E2 spr_u23E = ((sprℓ)A_0).ᜀ();
			int num2 = 4;
			for (;;)
			{
				spr\u1C3E spr_u1C3E;
				switch (num2)
				{
				case 0:
					IL_00A9:
					goto IL_0050;
				case 1:
					spr_u1C3E = new spr\u1C3E();
					base.ᜀ(PdfNamedAction.b("풐\ueb92\ue194킖쪘\uef9aﲜ\ueb9e쒠", num), spr_u1C3E);
					num2 = 0;
					continue;
				case 2:
					return;
				case 3:
					if (true)
					{
					}
					spr_u1C3E = base.ᜈ(PdfNamedAction.b("풐\ueb92\ue194킖쪘\uef9aﲜ\ueb9e쒠", num)) as spr\u1C3E;
					num2 = 5;
					continue;
				case 4:
					if (spr_u23E != null)
					{
						num2 = 3;
						continue;
					}
					return;
				case 5:
					if (spr_u1C3E == null)
					{
						num2 = 1;
						continue;
					}
					goto IL_0050;
				}
				break;
				IL_0050:
				spr_u1C3E.ᜀ(A_1, new spr\u1736(spr_u23E));
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A9;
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

	// Token: 0x06001D78 RID: 7544 RVA: 0x0016915C File Offset: 0x0016815C
	internal void ᜀ(PdfColorSpaces A_0, spr\u2017 A_1)
	{
		int num = 18;
		spr\u1C3E spr_u1C3E;
		for (;;)
		{
			spr_u1C3E = null;
			spr\u23E2 spr_u23E = base.ᜈ(PdfNamedAction.b("펏\ufd91\uf893秊\uea97즙\uec9bﾝ쎟잡", num));
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					spr_u1C3E = spr\u202B.ᜂ(spr_u23E) as spr\u1C3E;
					num2 = 4;
					continue;
				case 1:
				{
					spr\u1736 spr_u = spr_u23E as spr\u1736;
					spr_u1C3E = spr_u23E as spr\u1C3E;
					num2 = 2;
					continue;
				}
				case 2:
				{
					spr\u1736 spr_u;
					if (spr\u1736.ᜀ(spr_u, null))
					{
						num2 = 0;
						continue;
					}
					goto IL_00E9;
				}
				case 3:
					goto IL_009F;
				case 4:
					goto IL_00B8;
				case 5:
					if (spr_u23E != null)
					{
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					spr_u1C3E = new spr\u1C3E();
					base.ᜀ(PdfNamedAction.b("펏\ufd91\uf893秊\uea97즙\uec9bﾝ쎟잡", num), spr_u1C3E);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B8;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				}
				break;
			}
		}
		IL_009F:
		IL_00B8:
		IL_00E9:
		spr_u1C3E.ᜀ(A_1, new spr\u1736(((sprℓ)A_0).ᜀ()));
	}

	// Token: 0x06001D79 RID: 7545 RVA: 0x00169270 File Offset: 0x00168270
	internal void ᜀ(spr\u1C3E A_0, spr\u2017 A_1)
	{
		int num = 19;
		spr\u1C3E spr_u1C3E;
		for (;;)
		{
			spr_u1C3E = null;
			spr\u23E2 spr_u23E = base.ᜈ(PdfNamedAction.b("튐ﲒ璉\uf896\ueb98좚\ued9cﺞ슠욢", num));
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00B8;
				case 1:
					if (spr_u23E != null)
					{
						num2 = 5;
						continue;
					}
					spr_u1C3E = new spr\u1C3E();
					base.ᜀ(PdfNamedAction.b("튐ﲒ璉\uf896\ueb98좚\ued9cﺞ슠욢", num), spr_u1C3E);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B8;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				case 2:
					spr_u1C3E = spr\u202B.ᜂ(spr_u23E) as spr\u1C3E;
					num2 = 0;
					continue;
				case 3:
					goto IL_009F;
				case 4:
				{
					spr\u1736 spr_u;
					if (spr\u1736.ᜀ(spr_u, null))
					{
						num2 = 2;
						continue;
					}
					goto IL_00E9;
				}
				case 5:
				{
					if (true)
					{
					}
					spr\u1736 spr_u = spr_u23E as spr\u1736;
					spr_u1C3E = spr_u23E as spr\u1C3E;
					num2 = 4;
					continue;
				}
				}
				break;
			}
		}
		IL_009F:
		IL_00B8:
		IL_00E9:
		spr_u1C3E.ᜀ(A_1, new spr\u1736(((sprℓ)A_0).ᜀ()));
	}

	// Token: 0x06001D7A RID: 7546 RVA: 0x00169388 File Offset: 0x00168388
	internal void ᜁ(string A_0)
	{
		for (;;)
		{
			spr\u23E2 spr_u23E = null;
			Dictionary<spr\u23E2, spr\u2017>.Enumerator enumerator = this.ᜀ.GetEnumerator();
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0120;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_012D;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						if (spr_u23E != null)
						{
							num = 0;
							continue;
						}
						return;
					}
					break;
				case 2:
					return;
				case 3:
					try
					{
						num = 5;
						for (;;)
						{
							switch (num)
							{
							case 0:
							{
								KeyValuePair<spr\u23E2, spr\u2017> keyValuePair;
								spr_u23E = keyValuePair.Key;
								num = 6;
								continue;
							}
							case 1:
								goto IL_010D;
							case 2:
							{
								if (!enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								KeyValuePair<spr\u23E2, spr\u2017> keyValuePair = enumerator.Current;
								num = 4;
								continue;
							}
							case 3:
								goto IL_0102;
							case 4:
							{
								KeyValuePair<spr\u23E2, spr\u2017> keyValuePair;
								if (spr\u2017.ᜁ(keyValuePair.Value, new spr\u2017(A_0)))
								{
									num = 0;
									continue;
								}
								break;
							}
							case 6:
								goto IL_0102;
							}
							IL_00D5:
							num = 2;
							continue;
							goto IL_00D5;
							IL_0102:
							num = 1;
						}
						IL_010D:
						goto IL_0030;
					}
					finally
					{
						((IDisposable)enumerator).Dispose();
					}
					goto IL_0120;
					IL_0030:
					num = 1;
					continue;
				}
				break;
				IL_012D:
				num = 2;
				continue;
				IL_0120:
				this.ᜀ.Remove(spr_u23E);
				goto IL_012D;
			}
		}
	}

	// Token: 0x040019A0 RID: 6560
	private new Dictionary<spr\u23E2, spr\u2017> ᜀ;

	// Token: 0x040019A1 RID: 6561
	private new spr\u1C3E ᜁ = new spr\u1C3E();
}
