using System;
using System.Collections.Generic;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Exceptions;

namespace Spire.Pdf.Graphics.Fonts
{
	/// <summary>
	/// Represents the used fonts in a PDF document.
	/// </summary>
	// Token: 0x02000125 RID: 293
	public class PdfUsedFont
	{
		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x0600099E RID: 2462 RVA: 0x000B0D94 File Offset: 0x000AFD94
		internal PdfFontBase InternalFont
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
				return this.ᜄ;
			}
		}

		/// <summary>
		/// Gets the name.
		/// </summary>
		/// <value>The name.</value>
		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x0600099F RID: 2463 RVA: 0x000B0DD8 File Offset: 0x000AFDD8
		public string Name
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

		/// <summary>
		/// Gets the size.
		/// </summary>
		/// <value>The size.</value>
		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x060009A0 RID: 2464 RVA: 0x000B0E1C File Offset: 0x000AFE1C
		public float Size
		{
			get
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
				return this.ᜁ;
			}
		}

		/// <summary>
		/// Gets the style.
		/// </summary>
		/// <value>The style.</value>
		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x060009A1 RID: 2465 RVA: 0x000B0E60 File Offset: 0x000AFE60
		public PdfFontStyle Style
		{
			get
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
				return this.ᜂ;
			}
		}

		/// <summary>
		/// Gets the type.
		/// </summary>
		/// <value>The type.</value>
		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x060009A2 RID: 2466 RVA: 0x000B0EA4 File Offset: 0x000AFEA4
		public PdfFontType Type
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
				return this.ᜃ;
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x060009A3 RID: 2467 RVA: 0x000B0EE8 File Offset: 0x000AFEE8
		internal string ActualFontName
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0066;
					case 1:
						this.ᜆ = this.ᜁ();
						num = 0;
						continue;
					}
					for (;;)
					{
						if (true)
						{
						}
						if (this.ᜆ != null)
						{
							goto IL_0068;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0042;
						}
					}
					IL_0042:
					if (false)
					{
					}
					num = 1;
				}
				IL_0066:
				IL_0068:
				return this.ᜁ();
			}
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		// Token: 0x060009A4 RID: 2468 RVA: 0x000B0F70 File Offset: 0x000AFF70
		public PdfUsedFont(PdfFontBase font, PdfPageWidget pageWidget)
		{
			this.ᜀ(font, pageWidget);
		}

		/// <summary>
		/// Replaces the specified new font.
		/// </summary>
		/// <param name="newFont">The new font.</param>
		// Token: 0x060009A5 RID: 2469 RVA: 0x000B0F8C File Offset: 0x000AFF8C
		public void Replace(PdfFontBase fontToReplace)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					this.ᜀ();
					PdfFontBase pdfFontBase = fontToReplace;
					spr\u25C9 resources = this.ᜅ.GetResources();
					int num = 9;
					for (;;)
					{
						Font font;
						switch (num)
						{
						case 0:
						{
							string text;
							if (text != null)
							{
								num = 2;
								continue;
							}
							goto IL_00D2;
						}
						case 1:
							num = 3;
							continue;
						case 2:
						{
							string text;
							pdfFontBase = new PdfTrueTypeFont(text, fontToReplace.Size, true);
							num = 11;
							continue;
						}
						case 3:
							if (pdfFontBase != null)
							{
								num = 10;
								continue;
							}
							return;
						case 4:
						{
							if (true)
							{
							}
							font = (fontToReplace as PdfTrueTypeFont).Font;
							string text = (fontToReplace as PdfTrueTypeFont).FontFile;
							goto IL_0153;
						}
						case 5:
							goto IL_00AF;
						case 6:
							return;
						case 7:
							num = 0;
							continue;
						case 8:
							if (resources != null)
							{
								num = 1;
								continue;
							}
							return;
						case 9:
							if (!(fontToReplace is PdfTrueTypeFont))
							{
								goto IL_00AF;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0153;
							default:
								if (false)
								{
								}
								num = 4;
								continue;
							}
							break;
						case 10:
						{
							spr\u2017 spr_u = resources.ᜅ(this.ActualFontName);
							resources.ᜁ(spr_u.ᜅ());
							resources.ᜀ(pdfFontBase, spr_u);
							num = 6;
							continue;
						}
						case 11:
							goto IL_00AF;
						case 12:
							if (font == null)
							{
								num = 7;
								continue;
							}
							goto IL_00D2;
						}
						break;
						IL_00AF:
						num = 8;
						continue;
						IL_00D2:
						pdfFontBase = new PdfTrueTypeFont(font, true, true);
						num = 5;
						continue;
						IL_0153:
						num = 12;
					}
				}
				return;
			}
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x000B1150 File Offset: 0x000B0150
		private void ᜀ(PdfFontBase A_0, PdfPageWidget A_1)
		{
			for (;;)
			{
				this.ᜅ = A_1;
				this.ᜄ = A_0;
				this.ᜀ = A_0.Name;
				this.ᜁ = A_0.Size;
				this.ᜂ = A_0.Style;
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 3;
						continue;
					case 1:
						goto IL_006A;
					case 2:
						goto IL_008C;
					case 3:
						if (!(A_0 as PdfTrueTypeFont).Unicode)
						{
							num = 2;
							continue;
						}
						goto IL_00EC;
					case 4:
						if (A_0 is PdfFont)
						{
							num = 1;
							continue;
						}
						num = 5;
						continue;
					case 5:
						if (true)
						{
						}
						if (A_0 is PdfTrueTypeFont)
						{
							num = 0;
							continue;
						}
						goto IL_00EC;
					}
					break;
				}
			}
			IL_006A:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_008C:
				this.ᜃ = PdfFontType.TrueType;
				return;
			}
			if (false)
			{
			}
			this.ᜃ = PdfFontType.Standard;
			return;
			IL_00EC:
			this.ᜃ = PdfFontType.TrueTypeEmbedded;
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x000B1250 File Offset: 0x000B0250
		private string ᜁ()
		{
			int num = 14;
			string text;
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
				switch (0)
				{
				default:
				{
					text = string.Empty;
					spr\u25C9 resources = this.ᜅ.GetResources();
					Dictionary<spr\u23E2, spr\u2017> dictionary = resources.ᜂ();
					using (Dictionary<spr\u23E2, spr\u2017>.Enumerator enumerator = dictionary.GetEnumerator())
					{
						int num2 = 6;
						for (;;)
						{
							KeyValuePair<spr\u23E2, spr\u2017> keyValuePair;
							switch (num2)
							{
							case 0:
								goto IL_0181;
							case 1:
								goto IL_0175;
							case 2:
								goto IL_0175;
							case 3:
								num2 = 8;
								continue;
							case 4:
								goto IL_015A;
							case 5:
							{
								string text2;
								if (!(text2 == this.Name))
								{
									num2 = 3;
									continue;
								}
								goto IL_015A;
							}
							case 7:
							{
								if (!enumerator.MoveNext())
								{
									num2 = 1;
									continue;
								}
								keyValuePair = enumerator.Current;
								string text2 = (keyValuePair.Key as spr\u1C3E).ᜈ(PdfNamedAction.b("캋\uef8d\ue38f\uf791튓秊\uf697\uee99", num)).ToString().TrimStart(new char[] { '/' });
								num2 = 5;
								continue;
							}
							case 8:
							{
								string text2;
								if (text2 == this.InternalFont.InternalFontName)
								{
									num2 = 4;
									continue;
								}
								break;
							}
							}
							IL_0109:
							num2 = 7;
							continue;
							goto IL_0109;
							IL_015A:
							text = keyValuePair.Value.ToString();
							num2 = 2;
							continue;
							IL_0175:
							num2 = 0;
						}
						IL_0181:;
					}
					break;
				}
				}
				break;
			}
			return text.TrimStart(new char[] { '/' });
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x000B1420 File Offset: 0x000B0420
		private void ᜀ()
		{
			int num = 19;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (this.Type != PdfFontType.TrueTypeEmbedded)
				{
					return;
				}
				break;
			}
			if (true)
			{
			}
			throw new PdfException(PdfNamedAction.b("\uf290\uf292ﮔ랖\uf798\uf49a\ue99c뾞펠욢햤쮦좨좪좬辮ힰ\udcb2\udbb4쎶閸鮺鶼쮾\ua9c0ꛂ\ue5c4ꇆꛈꗊ만\uefce룐ꃒ\uf5d4뛖뗘\ua9da룜뻞藠髢엤苦蓨觪裬诮闰雲釴", num));
		}

		// Token: 0x040008D7 RID: 2263
		private string ᜀ;

		// Token: 0x040008D8 RID: 2264
		private float ᜁ;

		// Token: 0x040008D9 RID: 2265
		private float \u2609\u00A8\u00ACª;

		// Token: 0x040008DA RID: 2266
		private PdfFontStyle ᜂ;

		// Token: 0x040008DB RID: 2267
		private byte \u25D9\u008A\u00AD\u009E;

		// Token: 0x040008DC RID: 2268
		private PdfFontType ᜃ;

		// Token: 0x040008DD RID: 2269
		private PdfFontBase ᜄ;

		// Token: 0x040008DE RID: 2270
		private bool[] \u2460\u00A3\u009F\u0093;

		// Token: 0x040008DF RID: 2271
		private float \u25D9\u00AE\u0090\u00AB;

		// Token: 0x040008E0 RID: 2272
		private float[] \u25D9\u00A3\u00A8\u0088;

		// Token: 0x040008E1 RID: 2273
		private PdfPageWidget ᜅ;

		// Token: 0x040008E2 RID: 2274
		private long[] \u25D9\u0080\u0096\u0083;

		// Token: 0x040008E3 RID: 2275
		private string ᜆ;
	}
}
