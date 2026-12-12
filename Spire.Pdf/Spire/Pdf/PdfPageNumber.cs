using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf
{
	/// <summary>
	/// This class allows to manipulate with page
	/// labels of one of the sections.
	/// </summary>
	// Token: 0x02000DED RID: 3565
	public class PdfPageNumber : sprℓ
	{
		/// <summary>
		/// Gets or sets the numbering style.
		/// </summary>
		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x060069B5 RID: 27061 RVA: 0x0055C7F4 File Offset: 0x0055B7F4
		// (set) Token: 0x060069B6 RID: 27062 RVA: 0x0055C8A0 File Offset: 0x0055B8A0
		public PdfNumberStyle NumberStyle
		{
			get
			{
				int num = 1;
				PdfNumberStyle pdfNumberStyle;
				spr\u2017 spr_u;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					IL_0062:
					int num2 = 2;
					for (;;)
					{
						if (true)
						{
						}
						switch (num2)
						{
						case 0:
							return pdfNumberStyle;
						case 1:
							pdfNumberStyle = PdfPageNumber.ᜀ(spr_u.ᜅ());
							num2 = 0;
							continue;
						case 2:
							if (spr\u2017.ᜀ(spr_u, null))
							{
								num2 = 1;
								continue;
							}
							return pdfNumberStyle;
						}
						goto IL_0041;
					}
					return pdfNumberStyle;
				}
				default:
					if (false)
					{
					}
					break;
				}
				IL_0041:
				pdfNumberStyle = PdfNumberStyle.None;
				spr_u = this.ᜀ.ᜈ(PdfNamedAction.b("Ȿ", num)) as spr\u2017;
				goto IL_0062;
			}
			set
			{
				int num = 9;
				string text;
				for (;;)
				{
					text = PdfPageNumber.ᜀ(value);
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (true)
							{
							}
							if (text != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_0045;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								goto IL_009C;
							}
							break;
						case 2:
							num2 = 3;
							continue;
						case 3:
							if (text == string.Empty)
							{
								num2 = 1;
								continue;
							}
							goto IL_00A4;
						}
						break;
					}
				}
				IL_0045:
				this.ᜀ.ᜇ(PdfNamedAction.b("풆", num));
				return;
				IL_009C:
				if (false)
				{
				}
				goto IL_0045;
				IL_00A4:
				this.ᜀ.ᜀ(PdfNamedAction.b("풆", num), text);
			}
		}

		/// <summary>
		/// Gets or sets the prefix.
		/// </summary>
		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x060069B7 RID: 27063 RVA: 0x0055C96C File Offset: 0x0055B96C
		// (set) Token: 0x060069B8 RID: 27064 RVA: 0x0055CA10 File Offset: 0x0055BA10
		public string Prefix
		{
			get
			{
				int num = 12;
				string text;
				for (;;)
				{
					for (;;)
					{
						text = null;
						sprᡧ sprᡧ = this.ᜀ.ᜈ(PdfNamedAction.b("\uda89", num)) as sprᡧ;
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
							int num2 = 0;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									if (sprᡧ != null)
									{
										num2 = 2;
										continue;
									}
									return text;
								case 1:
									return text;
								case 2:
									text = sprᡧ.ᜋ();
									if (true)
									{
									}
									num2 = 1;
									continue;
								}
								break;
							}
							break;
						}
						}
					}
				}
				return text;
			}
			set
			{
				int num = 0;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						if (value == string.Empty)
						{
							num2 = 2;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_005A;
						default:
							goto IL_008F;
						}
						break;
					case 2:
						goto IL_0077;
					case 3:
						goto IL_005A;
					}
					if (value != null)
					{
						num2 = 3;
						continue;
					}
					break;
					IL_005A:
					num2 = 1;
				}
				IL_0040:
				this.ᜀ.ᜇ(PdfNamedAction.b("\u2e7d", num));
				return;
				IL_0077:
				goto IL_0040;
				IL_008F:
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜀ.ᜂ(PdfNamedAction.b("\u2e7d", num), value);
			}
		}

		/// <summary>
		/// Gets or sets the start number.
		/// </summary>
		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x060069B9 RID: 27065 RVA: 0x0055CAD4 File Offset: 0x0055BAD4
		// (set) Token: 0x060069BA RID: 27066 RVA: 0x0055CB78 File Offset: 0x0055BB78
		public int StartNumber
		{
			get
			{
				int num = 2;
				int num2;
				for (;;)
				{
					for (;;)
					{
						num2 = -1;
						spr\u22BC spr_u22BC = this.ᜀ.ᜈ(PdfNamedAction.b("퍿\uf681", num)) as spr\u22BC;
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
							int num3 = 0;
							for (;;)
							{
								switch (num3)
								{
								case 0:
									if (spr_u22BC != null)
									{
										num3 = 2;
										continue;
									}
									return num2;
								case 1:
									return num2;
								case 2:
									if (true)
									{
									}
									num2 = spr_u22BC.ᜀ();
									num3 = 1;
									continue;
								}
								break;
							}
							break;
						}
						}
					}
				}
				return num2;
			}
			set
			{
				int num = 9;
				if (value < 0)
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
							goto IL_002D;
						}
					}
					IL_002D:
					if (false)
					{
					}
					this.ᜀ.ᜇ(PdfNamedAction.b("풆ﶈ", num));
					return;
				}
				this.ᜀ.ᜀ(PdfNamedAction.b("풆ﶈ", num), value);
			}
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x060069BB RID: 27067 RVA: 0x0055CBF8 File Offset: 0x0055BBF8
		public PdfPageNumber()
		{
			int num = 10;
			this.ᜀ = new spr\u1C3E();
			base..ctor();
			this.ᜀ.ᜁ(PdfNamedAction.b("\udc87\uf389ﲋ\ueb8d", num), new spr\u2017(PdfNamedAction.b("\ud887\ueb89\ueb8b\ueb8d\udc8f\uf391\uf693\uf395\uf497", num)));
			this.ᜀ.ᜁ(PdfNamedAction.b("\udb87", num), new spr\u2017(PdfNamedAction.b("첇", num)));
		}

		// Token: 0x060069BC RID: 27068 RVA: 0x0055CC78 File Offset: 0x0055BC78
		private static string ᜀ(PdfNumberStyle A_0)
		{
			int num = 7;
			string text;
			for (;;)
			{
				text = null;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch (A_0)
						{
						case PdfNumberStyle.None:
							return text;
						case PdfNumberStyle.Numeric:
							text = PdfNamedAction.b("솄", num);
							num2 = 2;
							continue;
						case PdfNumberStyle.LowerLatin:
							text = PdfNamedAction.b("\ue484", num);
							goto IL_00A8;
						case PdfNumberStyle.LowerRoman:
							text = PdfNamedAction.b("\uf784", num);
							num2 = 3;
							continue;
						case PdfNumberStyle.UpperLatin:
							text = PdfNamedAction.b("쒄", num);
							num2 = 7;
							continue;
						case PdfNumberStyle.UpperRoman:
							if (true)
							{
							}
							text = PdfNamedAction.b("힄", num);
							num2 = 4;
							continue;
						default:
							num2 = 1;
							continue;
						}
						break;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A8;
						default:
							if (false)
							{
							}
							num2 = 5;
							continue;
						}
						break;
					case 2:
						goto IL_00D2;
					case 3:
						return text;
					case 4:
						goto IL_0094;
					case 5:
						goto IL_0120;
					case 6:
						goto IL_00B3;
					case 7:
						return text;
					}
					break;
					IL_00A8:
					num2 = 6;
				}
			}
			IL_0094:
			IL_00B3:
			IL_00D2:
			return text;
			IL_0120:
			throw new ArgumentException(PdfNamedAction.b("킄\ue986愈ﺊﶌﾎﺐ\ue192\ue194\uf296ﶘ뮚\uee9c\ueb9e\ud8a0쾢삤覦", num), PdfNamedAction.b("\uf684\uf386\uf088\ue78a\ue88c", num));
		}

		// Token: 0x060069BD RID: 27069 RVA: 0x0055CDE0 File Offset: 0x0055BDE0
		private static PdfNumberStyle ᜀ(string A_0)
		{
			int num = 18;
			PdfNumberStyle pdfNumberStyle;
			for (;;)
			{
				pdfNumberStyle = PdfNumberStyle.None;
				int num2 = 8;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						num2 = 11;
						continue;
					case 1:
						num2 = 4;
						continue;
					case 2:
						num2 = 14;
						continue;
					case 3:
						num2 = 21;
						continue;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01F8;
						default:
							if (false)
							{
							}
							if (!(A_0 == PdfNamedAction.b("슏", num)))
							{
								num2 = 5;
								continue;
							}
							pdfNumberStyle = PdfNumberStyle.UpperRoman;
							num2 = 9;
							continue;
						}
						break;
					case 5:
						num2 = 10;
						continue;
					case 6:
						return pdfNumberStyle;
					case 7:
						num2 = 19;
						continue;
					case 8:
						if (A_0 != null)
						{
							num2 = 18;
							continue;
						}
						return pdfNumberStyle;
					case 9:
						goto IL_00E6;
					case 10:
						if (!(A_0 == PdfNamedAction.b("\ue28f", num)))
						{
							num2 = 16;
							continue;
						}
						pdfNumberStyle = PdfNumberStyle.LowerRoman;
						num2 = 12;
						continue;
					case 11:
						if (!(A_0 == PdfNamedAction.b("\uf18f", num)))
						{
							goto IL_01F8;
						}
						pdfNumberStyle = PdfNumberStyle.LowerLatin;
						num2 = 15;
						continue;
					case 12:
						return pdfNumberStyle;
					case 13:
						if (A_0 != string.Empty)
						{
							num2 = 7;
							continue;
						}
						return pdfNumberStyle;
					case 14:
						if (!(A_0 == PdfNamedAction.b("톏", num)))
						{
							num2 = 0;
							continue;
						}
						pdfNumberStyle = PdfNumberStyle.UpperLatin;
						num2 = 17;
						continue;
					case 15:
						goto IL_0115;
					case 16:
						num2 = 20;
						continue;
					case 17:
						goto IL_0093;
					case 18:
						num2 = 13;
						continue;
					case 19:
						if (A_0 != null)
						{
							num2 = 3;
							continue;
						}
						goto IL_011A;
					case 20:
						goto IL_00A3;
					case 21:
						if (!(A_0 == PdfNamedAction.b("풏", num)))
						{
							num2 = 2;
							continue;
						}
						pdfNumberStyle = PdfNumberStyle.Numeric;
						num2 = 6;
						continue;
					}
					break;
					IL_01F8:
					num2 = 1;
				}
			}
			IL_0093:
			return pdfNumberStyle;
			IL_00A3:
			goto IL_011A;
			IL_00E6:
			IL_0115:
			return pdfNumberStyle;
			IL_011A:
			throw new ArgumentException(PdfNamedAction.b("얏ﲑ\ue793\ue395\ue897\uea99\uf39b\uec9d풟잡삣蚥\udba7\udea9햫슭햯銱\udab3ힵ햷\udfb9銻", num), PdfNamedAction.b("ﺏ\uf391煉\uf395", num));
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		/// <value></value>
		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x060069BE RID: 27070 RVA: 0x0055D06C File Offset: 0x0055C06C
		spr\u23E2 sprℓ.Element
		{
			get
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
				return this.ᜀ;
			}
		}

		// Token: 0x04005414 RID: 21524
		private int \u25D9\u0089\u00A5\u0087;

		// Token: 0x04005415 RID: 21525
		private int \u2460\u008B\u0097\u0096;

		// Token: 0x04005416 RID: 21526
		private string \u25D9\u00A0\u00AE\u0099;

		// Token: 0x04005417 RID: 21527
		private byte[] \u2593\u00A2\u008A\u00AC;

		// Token: 0x04005418 RID: 21528
		private int \u25D8\u00A1\u009F\u00A4;

		// Token: 0x04005419 RID: 21529
		private int \u2593\u008A\u00A1\u0089;

		// Token: 0x0400541A RID: 21530
		private spr\u1C3E ᜀ;
	}
}
