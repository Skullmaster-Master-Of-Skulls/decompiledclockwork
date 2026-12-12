using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font
{
	// Token: 0x02000E2F RID: 3631
	public abstract class PDFFontViewer
	{
		// Token: 0x06006BA8 RID: 27560 RVA: 0x00571A14 File Offset: 0x00570A14
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal static PDFFontViewer ᜀ(spr\u23E2 A_0, spr\u25C9 A_1)
		{
			int num = 17;
			switch (0)
			{
			default:
			{
				PDFFontViewer pdffontViewer;
				string text2;
				for (;;)
				{
					pdffontViewer = A_0 as PDFFontViewer;
					int num2 = 5;
					for (;;)
					{
						spr\u23E2 spr_u23E;
						spr\u23E2 spr_u23E2;
						spr\u23E2 spr_u23E3;
						switch (num2)
						{
						case 0:
						{
							string text;
							PDFFontDescriptor pdffontDescriptor;
							pdffontViewer = new Type3Font(text, A_0, A_1, pdffontDescriptor);
							num2 = 46;
							continue;
						}
						case 1:
							if (text2.Equals(PdfNamedAction.b("\udb8e\ue390\ue692\uf094쎖\ue098\ueb9a\uf89c", num)))
							{
								num2 = 35;
								continue;
							}
							num2 = 25;
							continue;
						case 2:
							goto IL_0286;
						case 3:
						{
							string text;
							PDFFontDescriptor pdffontDescriptor;
							pdffontViewer = new CIDFontType2(text, A_0, pdffontDescriptor);
							num2 = 38;
							continue;
						}
						case 4:
						{
							PDFFontEncoding pdffontEncoding = new PDFFontEncoding(text2, spr_u23E);
							num2 = 15;
							continue;
						}
						case 5:
						{
							if (pdffontViewer != null)
							{
								num2 = 31;
								continue;
							}
							string text = null;
							PDFFontEncoding pdffontEncoding = null;
							PDFFontDescriptor pdffontDescriptor = null;
							text2 = PDFFontViewer.ᜀ(A_0, PdfNamedAction.b("\udc8e\ue490\uf192\ue194\uee96\ue998ﺚ", num));
							num2 = 23;
							continue;
						}
						case 6:
							goto IL_019F;
						case 7:
							if (spr_u23E2 != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_0286;
						case 8:
						{
							PDFFontDescriptor pdffontDescriptor;
							if (pdffontDescriptor != null)
							{
								num2 = 14;
								continue;
							}
							goto IL_05F6;
						}
						case 9:
							if (pdffontViewer != null)
							{
								num2 = 37;
								continue;
							}
							return pdffontViewer;
						case 10:
						{
							string text = (spr_u23E2 as spr\u2017).ᜅ();
							num2 = 2;
							continue;
						}
						case 11:
						{
							string text;
							PDFFontDescriptor pdffontDescriptor;
							pdffontViewer = new Type1Font(text, A_0, pdffontDescriptor);
							goto IL_0156;
						}
						case 12:
							goto IL_02E4;
						case 13:
							num2 = 8;
							continue;
						case 14:
							num2 = 39;
							continue;
						case 15:
							goto IL_0375;
						case 16:
							text2 = PDFFontViewer.ᜀ(A_0, PdfNamedAction.b("\udc8e", num));
							num2 = 6;
							continue;
						case 17:
							goto IL_05F6;
						case 18:
						{
							PDFFontDescriptor pdffontDescriptor;
							if (pdffontDescriptor.FontFile3 != null)
							{
								num2 = 20;
								continue;
							}
							goto IL_05F6;
						}
						case 19:
						{
							string text;
							PDFFontDescriptor pdffontDescriptor;
							pdffontViewer = new TTFFont(text, A_0, pdffontDescriptor);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0156;
							}
							if (false)
							{
							}
							num2 = 44;
							continue;
						}
						case 20:
						{
							string text;
							PDFFontDescriptor pdffontDescriptor;
							pdffontViewer = new Type1CFont(text, A_0, pdffontDescriptor);
							num2 = 17;
							continue;
						}
						case 21:
							if (spr_u23E2 != null)
							{
								num2 = 45;
								continue;
							}
							spr_u23E2 = PDFFontViewer.ᜁ(A_0, PdfNamedAction.b("솎\uf090ﺒ\uf094", num));
							num2 = 7;
							continue;
						case 22:
							goto IL_02E4;
						case 23:
							if (text2 == null)
							{
								num2 = 16;
								continue;
							}
							goto IL_019F;
						case 24:
						{
							PDFFontDescriptor pdffontDescriptor;
							if (pdffontDescriptor.FontFile2 != null)
							{
								num2 = 19;
								continue;
							}
							goto IL_05F6;
						}
						case 25:
							if (text2.Equals(PdfNamedAction.b("\udb8e\ue890\ue392\uf094꒖", num)))
							{
								num2 = 0;
								continue;
							}
							num2 = 42;
							continue;
						case 26:
							goto IL_05F6;
						case 27:
						{
							PDFFontDescriptor pdffontDescriptor = new PDFFontDescriptor(spr_u23E3);
							num2 = 22;
							continue;
						}
						case 28:
							if (spr_u23E != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_0375;
						case 29:
						{
							string text;
							PDFFontDescriptor pdffontDescriptor;
							pdffontViewer = new CIDFontType2(text, A_0, pdffontDescriptor);
							num2 = 26;
							continue;
						}
						case 30:
							return pdffontViewer;
						case 31:
							return pdffontViewer;
						case 32:
							if (text2.Equals(PdfNamedAction.b("\udb8e\ue890\ue392\uf094Ꞗ", num)))
							{
								num2 = 41;
								continue;
							}
							num2 = 47;
							continue;
						case 33:
							goto IL_05F6;
						case 34:
							goto IL_0286;
						case 35:
							num2 = 24;
							continue;
						case 36:
							if (text2.Equals(PdfNamedAction.b("첎\ud890힒펔\uf896\uf798\uef9a즜\ue69e토욢閤", num)))
							{
								num2 = 29;
								continue;
							}
							goto IL_022D;
						case 37:
						{
							pdffontViewer.Subtype = text2;
							PDFFontEncoding pdffontEncoding;
							pdffontViewer.Encoding = pdffontEncoding;
							num2 = 30;
							continue;
						}
						case 38:
							goto IL_05F6;
						case 39:
						{
							PDFFontDescriptor pdffontDescriptor;
							if (pdffontDescriptor.FontFile != null)
							{
								if (true)
								{
								}
								num2 = 11;
								continue;
							}
							num2 = 18;
							continue;
						}
						case 40:
						{
							if (spr_u23E3 != null)
							{
								num2 = 27;
								continue;
							}
							string text;
							PDFFontDescriptor pdffontDescriptor = new PDFFontDescriptor(text);
							num2 = 12;
							continue;
						}
						case 41:
						{
							string text;
							PDFFontDescriptor pdffontDescriptor;
							pdffontViewer = new Type0Font(text, A_0, pdffontDescriptor);
							num2 = 43;
							continue;
						}
						case 42:
							if (text2.Equals(PdfNamedAction.b("첎\ud890힒펔\uf896\uf798\uef9a즜\ue69e토욢鞤", num)))
							{
								num2 = 3;
								continue;
							}
							num2 = 36;
							continue;
						case 43:
							goto IL_05F6;
						case 44:
							goto IL_05F6;
						case 45:
						{
							string text = (spr_u23E2 as spr\u2017).ᜅ();
							num2 = 34;
							continue;
						}
						case 46:
							goto IL_05F6;
						case 47:
							if (text2.Equals(PdfNamedAction.b("\udb8e\ue890\ue392\uf094Ꚗ", num)))
							{
								num2 = 13;
								continue;
							}
							num2 = 1;
							continue;
						}
						break;
						IL_0156:
						num2 = 33;
						continue;
						IL_019F:
						spr_u23E2 = PDFFontViewer.ᜁ(A_0, PdfNamedAction.b("춎\uf090\ue092\uf094톖\uf698\uf59a\ue99c", num));
						spr_u23E = PDFFontViewer.ᜁ(A_0, PdfNamedAction.b("쪎ﾐ\uf092杖\uf396\uf098\uf59a煮", num));
						spr_u23E3 = PDFFontViewer.ᜁ(A_0, PdfNamedAction.b("즎ﺐﶒ\ue194펖ﲘ\ue89aﺜ\ued9e좠펢톤좦\udba8", num));
						num2 = 21;
						continue;
						IL_0286:
						num2 = 28;
						continue;
						IL_02E4:
						num2 = 32;
						continue;
						IL_0375:
						num2 = 40;
						continue;
						IL_05F6:
						num2 = 9;
					}
				}
				return pdffontViewer;
				IL_022D:
				throw new Exception(PdfNamedAction.b("쮎ﺐﶒ는\ue396릘\uf09a\uf39c\uf09e횠莢춤좦\udea8讪\ud9ac삮醰\udbb2풴\ud9b6\uddb8ힺ\ud8bc龾ꃀ\ue3c2\ue2c4", num) + text2 + PdfNamedAction.b("ꢎ놐\uf592杖練\ued98", num));
			}
			}
		}

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x06006BA9 RID: 27561 RVA: 0x00572038 File Offset: 0x00571038
		// (set) Token: 0x06006BAA RID: 27562 RVA: 0x0057207C File Offset: 0x0057107C
		public string Subtype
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
			set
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
				this.ᜀ = value;
			}
		}

		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x06006BAB RID: 27563 RVA: 0x005720C0 File Offset: 0x005710C0
		// (set) Token: 0x06006BAC RID: 27564 RVA: 0x00572104 File Offset: 0x00571104
		public string BaseFont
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
			set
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
				this.ᜁ = value;
			}
		}

		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x06006BAD RID: 27565 RVA: 0x00572148 File Offset: 0x00571148
		// (set) Token: 0x06006BAE RID: 27566 RVA: 0x0057218C File Offset: 0x0057118C
		public PDFFontEncoding Encoding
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
				return this.ᜂ;
			}
			set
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
				this.ᜂ = value;
			}
		}

		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x06006BAF RID: 27567 RVA: 0x005721D0 File Offset: 0x005711D0
		// (set) Token: 0x06006BB0 RID: 27568 RVA: 0x00572214 File Offset: 0x00571214
		public PDFFontDescriptor Descriptor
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
			set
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
				this.ᜃ = value;
			}
		}

		// Token: 0x06006BB1 RID: 27569 RVA: 0x00572258 File Offset: 0x00571258
		public IList<PDFGlyph> GetGlyphs(string text)
		{
			switch (0)
			{
			default:
			{
				IList<PDFGlyph> list;
				for (;;)
				{
					list = null;
					int num = 4;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00DB;
						case 1:
							goto IL_00DB;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00A7;
							default:
								goto IL_00C9;
							}
							break;
						case 3:
						{
							int num2;
							char[] array;
							if (num2 >= array.Length)
							{
								num = 5;
								continue;
							}
							char c = array[num2] & 'ÿ';
							list.Add(this.GetCachedGlyph(c, null));
							num2++;
							num = 0;
							continue;
						}
						case 4:
						{
							if (this.ᜂ != null)
							{
								num = 6;
								continue;
							}
							char[] array = text.ToCharArray();
							list = new List<PDFGlyph>(array.Length);
							int num2 = 0;
							num = 1;
							continue;
						}
						case 5:
							return list;
						case 6:
							list = this.ᜂ.GetGlyphs(this, text);
							goto IL_00A7;
						}
						break;
						IL_00A7:
						num = 2;
						continue;
						IL_00DB:
						if (true)
						{
						}
						num = 3;
					}
				}
				IL_00C9:
				if (false)
				{
				}
				return list;
			}
			}
		}

		// Token: 0x06006BB2 RID: 27570 RVA: 0x0057236C File Offset: 0x0057136C
		public PDFGlyph GetCachedGlyph(char src, string name)
		{
			int num = 3;
			PDFGlyph glyph;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜄ = new Dictionary<char, PDFGlyph>();
					num = 5;
					continue;
				case 1:
					glyph = this.GetGlyph(src, name);
					this.ᜄ.Add(src, glyph);
					num = 4;
					continue;
				case 2:
					if (glyph != null)
					{
						return glyph;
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
						num = 1;
						continue;
					}
					break;
				case 3:
					goto IL_0008;
				case 4:
					return glyph;
				case 5:
					goto IL_0062;
				}
				IL_0030:
				if (this.ᜄ == null)
				{
					num = 0;
					continue;
				}
				goto IL_0062;
				IL_0008:
				if (true)
				{
				}
				goto IL_0030;
				IL_0062:
				this.ᜄ.TryGetValue(src, out glyph);
				num = 2;
			}
			return glyph;
		}

		// Token: 0x06006BB3 RID: 27571 RVA: 0x00572444 File Offset: 0x00571444
		protected internal PDFFontViewer(string baseFont_0, PDFFontDescriptor descriptor_1)
		{
			this.BaseFont = baseFont_0;
			this.Descriptor = descriptor_1;
		}

		// Token: 0x06006BB4 RID: 27572
		protected internal abstract PDFGlyph GetGlyph(char src, string name);

		// Token: 0x06006BB5 RID: 27573
		internal abstract spr\u2392 GetRenderTTFont();

		// Token: 0x06006BB6 RID: 27574 RVA: 0x00572468 File Offset: 0x00571468
		public override string ToString()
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
			return this.BaseFont;
		}

		// Token: 0x06006BB7 RID: 27575 RVA: 0x005724AC File Offset: 0x005714AC
		public override bool Equals(object o)
		{
			if (!(o is PDFFontViewer))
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
						goto IL_0032;
					}
				}
				IL_0032:
				if (false)
				{
				}
				return false;
			}
			return ((PDFFontViewer)o).BaseFont.Equals(this.BaseFont);
		}

		// Token: 0x06006BB8 RID: 27576 RVA: 0x0057250C File Offset: 0x0057150C
		public override int GetHashCode()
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
			return this.BaseFont.GetHashCode();
		}

		// Token: 0x06006BB9 RID: 27577 RVA: 0x00572554 File Offset: 0x00571554
		internal static spr\u23E2 ᜁ(spr\u23E2 A_0, string A_1)
		{
			spr\u1C3E spr_u1C3E;
			for (;;)
			{
				IL_0024:
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0097:
					num = 4;
					break;
				default:
					if (false)
					{
					}
					spr_u1C3E = A_0 as spr\u1C3E;
					num = 3;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_008A;
					case 1:
						spr_u1C3E = (A_0 as spr\u1736).ᜅ() as spr\u1C3E;
						num = 2;
						continue;
					case 2:
						goto IL_007F;
					case 3:
						if (spr_u1C3E == null)
						{
							num = 1;
							continue;
						}
						goto IL_007F;
					case 4:
						if (true)
						{
						}
						num = 5;
						continue;
					case 5:
						if (spr_u1C3E.ᜆ(A_1))
						{
							num = 6;
							continue;
						}
						goto IL_00CA;
					case 6:
						goto IL_007D;
					}
					goto IL_0024;
					IL_007F:
					num = 0;
				}
				IL_008A:
				if (spr_u1C3E != null)
				{
					goto IL_0097;
				}
				goto IL_00CA;
			}
			IL_007D:
			return spr_u1C3E.ᜈ(A_1);
			IL_00CA:
			return null;
		}

		// Token: 0x06006BBA RID: 27578 RVA: 0x0057262C File Offset: 0x0057162C
		internal static string ᜀ(spr\u23E2 A_0, string A_1)
		{
			spr\u23E2 spr_u23E;
			for (;;)
			{
				spr\u1C3E spr_u1C3E = A_0 as spr\u1C3E;
				int num = 1;
				for (;;)
				{
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						if (spr_u1C3E.ᜆ(A_1))
						{
							num = 5;
							continue;
						}
						goto IL_0115;
					case 1:
						if (spr_u1C3E == null)
						{
							num = 2;
							continue;
						}
						goto IL_00DB;
					case 2:
						spr_u1C3E = (A_0 as spr\u1736).ᜅ() as spr\u1C3E;
						num = 6;
						continue;
					case 3:
						if (spr_u23E is spr\u2017)
						{
							num = 4;
							continue;
						}
						num = 7;
						continue;
					case 4:
						goto IL_0093;
					case 5:
						spr_u23E = spr_u1C3E.ᜈ(A_1);
						num = 3;
						continue;
					case 6:
						goto IL_00DB;
					case 7:
						if (spr_u23E is sprᡧ)
						{
							num = 8;
							continue;
						}
						goto IL_0115;
					case 8:
						goto IL_006E;
					}
					break;
					IL_00DB:
					num = 0;
				}
			}
			IL_006E:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0093:
				return (spr_u23E as spr\u2017).ᜅ();
			default:
				if (false)
				{
				}
				return (spr_u23E as sprᡧ).ᜋ();
			}
			IL_0115:
			return null;
		}

		// Token: 0x06006BBB RID: 27579 RVA: 0x00572750 File Offset: 0x00571750
		internal static void ᜀ<ᜀ, ᜁ>(IDictionary<ᜀ, ᜁ> A_0, IDictionary<ᜀ, ᜁ> A_1)
		{
			IEnumerator<ᜀ> enumerator = A_1.Keys.GetEnumerator();
			try
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0091;
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							goto IL_0063;
						}
						ᜀ ᜀ = enumerator.Current;
						A_0[ᜀ] = A_1[ᜀ];
						num = 3;
						continue;
					}
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0063;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					}
					IL_0053:
					num = 2;
					continue;
					goto IL_0053;
					IL_0063:
					num = 4;
				}
				IL_0091:;
			}
			finally
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						enumerator.Dispose();
						num = 2;
						continue;
					case 2:
						goto IL_00CA;
					}
					if (enumerator == null)
					{
						break;
					}
					num = 0;
				}
				IL_00CA:;
			}
			if (true)
			{
			}
		}

		// Token: 0x06006BBC RID: 27580 RVA: 0x0057284C File Offset: 0x0057184C
		internal static RectangleF ᜀ(spr\u23E2 A_0)
		{
			int num = 7;
			switch (0)
			{
			default:
			{
				int num2 = 6;
				double num3;
				double num5;
				double num9;
				double num10;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (A_0 is spr\u2077)
						{
							num2 = 4;
							continue;
						}
						goto IL_011E;
					case 1:
					{
						double num4;
						num3 = num4;
						double num6;
						num5 = num6;
						num2 = 7;
						continue;
					}
					case 2:
					{
						spr\u2077 spr_u;
						double num4 = (double)(spr_u.ᜂ(0) as spr\u22BC).ᜂ();
						double num7 = (double)(spr_u.ᜂ(1) as spr\u22BC).ᜂ();
						double num6 = (double)(spr_u.ᜂ(2) as spr\u22BC).ᜂ();
						double num8 = (double)(spr_u.ᜂ(3) as spr\u22BC).ᜂ();
						num2 = 10;
						continue;
					}
					case 3:
					{
						double num7;
						num9 = num7;
						double num8;
						num10 = num8;
						num2 = 9;
						continue;
					}
					case 4:
					{
						spr\u2077 spr_u = A_0 as spr\u2077;
						num2 = 8;
						continue;
					}
					case 5:
						num2 = 13;
						continue;
					case 7:
						goto IL_0198;
					case 8:
					{
						spr\u2077 spr_u;
						if (spr_u.ᜈ() == 4)
						{
							num2 = 2;
							continue;
						}
						goto IL_00D2;
					}
					case 9:
						goto IL_011C;
					case 10:
					{
						double num4;
						double num6;
						if (num4 < num6)
						{
							num2 = 1;
							continue;
						}
						num3 = num6;
						num5 = num4;
						num2 = 12;
						continue;
					}
					case 11:
						A_0 = (A_0 as spr\u1736).ᜅ();
						num2 = 14;
						continue;
					case 12:
						goto IL_0198;
					case 13:
						if (A_0 is spr\u1736)
						{
							num2 = 11;
							continue;
						}
						goto IL_00AD;
					case 14:
						goto IL_00AD;
					case 15:
						goto IL_0091;
					case 16:
					{
						double num7;
						double num8;
						if (num7 < num8)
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
								num2 = 3;
								continue;
							}
						}
						else
						{
							num9 = num8;
							num10 = num7;
						}
						num2 = 15;
						continue;
					}
					}
					if (A_0 != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_027C;
					IL_00AD:
					num2 = 0;
					continue;
					IL_0198:
					num2 = 16;
				}
				IL_0091:
				goto IL_0176;
				IL_00D2:
				if (true)
				{
				}
				throw new Exception(PdfNamedAction.b("힄\ue286\uea88ﾊ\uec8c\ue18e\uf690ﾒ\uf094랖ﶘﺚﮜ\uf69e쾠쪢톤캦욨얪趬쮮\ud8b0ힲ\udbb4邶춸鮺햼\udebe럀ꛂ\ue5c4\uf3c6\ue9c8껊ꇌ\uaace볐뛒믔ꏖ\uaad8", num));
				IL_011C:
				goto IL_0176;
				IL_011E:
				throw new Exception(PdfNamedAction.b("힄\ue286\uea88ﾊ\uec8c\ue18e\uf690ﾒ\uf094랖ﶘﺚﮜ\uf69e쾠쪢톤캦욨얪趬솮\udeb0잲閴횶ힸ鮺\udcbc춾돀ꋂ별", num));
				IL_0176:
				return new RectangleF((float)num3, (float)num9, (float)Math.Abs(num5 - num3), (float)Math.Abs(num10 - num9));
				IL_027C:
				throw new Exception(PdfNamedAction.b("힄\ue286\uea88ﾊ\uec8c\ue18e\uf690ﾒ\uf094랖\uf798\uf49a\ue99c뾞토톢삤풦첨얪\ud9ac", num));
			}
			}
		}

		// Token: 0x06006BBD RID: 27581 RVA: 0x00572AE8 File Offset: 0x00571AE8
		internal static void ᜀ(IDictionary A_0, spr\u1C3E A_1)
		{
			IEnumerator enumerator = A_1.\u1715().GetEnumerator();
			try
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 1:
						num = 2;
						continue;
					case 2:
						goto IL_007A;
					case 4:
					{
						if (!enumerator.MoveNext())
						{
							num = 1;
							continue;
						}
						object obj = enumerator.Current;
						A_0.Add(obj, A_1.ᜈ(obj.ToString()));
						num = 0;
						continue;
					}
					}
					IL_0058:
					num = 4;
					continue;
					goto IL_0058;
				}
				IL_007A:;
			}
			finally
			{
				for (;;)
				{
					IL_0090:
					IDisposable disposable = enumerator as IDisposable;
					for (;;)
					{
						IL_0097:
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								disposable.Dispose();
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0097;
								default:
									if (false)
									{
									}
									num = 2;
									continue;
								}
								break;
							case 1:
								if (disposable != null)
								{
									num = 0;
									continue;
								}
								goto IL_00D8;
							case 2:
								goto IL_00D6;
							}
							goto IL_0090;
						}
					}
				}
				IL_00D6:
				IL_00D8:;
			}
			if (true)
			{
			}
		}

		// Token: 0x06006BBE RID: 27582 RVA: 0x00572BF0 File Offset: 0x00571BF0
		internal static string ᜀ(byte[] A_0)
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
			return global::System.Text.Encoding.ASCII.GetString(A_0, 0, A_0.Length);
		}

		// Token: 0x06006BBF RID: 27583 RVA: 0x00572C3C File Offset: 0x00571C3C
		internal static byte[] ᜀ(string A_0)
		{
			byte[] array;
			for (;;)
			{
				for (;;)
				{
					array = new byte[A_0.Length];
					int num = 0;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (num >= A_0.Length)
							{
								num2 = 3;
								continue;
							}
							if (true)
							{
							}
							array[num] = (byte)A_0[num];
							num++;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num2 = 1;
								continue;
							}
							break;
						case 1:
							goto IL_0030;
						case 2:
							goto IL_0030;
						case 3:
							return array;
						}
						break;
						IL_0030:
						num2 = 0;
					}
				}
			}
			return array;
		}

		// Token: 0x06006BC0 RID: 27584 RVA: 0x00572CE0 File Offset: 0x00571CE0
		public static bool IsDelimiter(int c)
		{
			for (;;)
			{
				int num = 6;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0136;
						default:
							if (false)
							{
							}
							num = 13;
							continue;
						}
						break;
					case 1:
						num = 5;
						continue;
					case 2:
						switch (c)
						{
						case 123:
						case 125:
							return true;
						case 124:
							return false;
						default:
							num = 7;
							continue;
						}
						break;
					case 3:
						switch (c)
						{
						case 60:
						case 62:
							return true;
						case 61:
							return false;
						default:
							num = 10;
							continue;
						}
						break;
					case 4:
						num = 12;
						continue;
					case 5:
						return false;
					case 6:
						if (c <= 47)
						{
							num = 0;
							continue;
						}
						if (true)
						{
						}
						num = 3;
						continue;
					case 7:
						goto IL_0136;
					case 8:
						return false;
					case 9:
						num = 2;
						continue;
					case 10:
						num = 11;
						continue;
					case 11:
						switch (c)
						{
						case 91:
						case 93:
							return true;
						case 92:
							return false;
						default:
							num = 9;
							continue;
						}
						break;
					case 12:
						if (c != 47)
						{
							num = 1;
							continue;
						}
						return true;
					case 13:
						switch (c)
						{
						case 37:
						case 40:
						case 41:
							return true;
						case 38:
						case 39:
							return false;
						default:
							num = 4;
							continue;
						}
						break;
					}
					break;
					IL_0136:
					num = 8;
				}
			}
			return true;
		}

		// Token: 0x06006BC1 RID: 27585 RVA: 0x00572E78 File Offset: 0x00571E78
		public static bool IsRegularCharacter(int c)
		{
			if (true)
			{
			}
			if (PDFFontViewer.IsWhiteSpace(c))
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
					return false;
				}
			}
			return !PDFFontViewer.IsDelimiter(c);
		}

		// Token: 0x06006BC2 RID: 27586 RVA: 0x00572EC8 File Offset: 0x00571EC8
		public static bool IsWhiteSpace(int c)
		{
			for (;;)
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_003A;
					case 1:
						goto IL_004F;
					case 2:
						if (c != 0)
						{
							num = 5;
							continue;
						}
						return true;
					case 3:
						if (c == 32)
						{
							num = 1;
							continue;
						}
						return false;
					case 4:
						switch (c)
						{
						case 9:
						case 10:
						case 12:
						case 13:
							return true;
						case 11:
							return false;
						default:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_003A;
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
					case 5:
						num = 4;
						continue;
					}
					break;
					IL_003A:
					num = 3;
				}
			}
			return true;
			IL_004F:
			return true;
		}

		// Token: 0x04005658 RID: 22104
		private float \u2460\u009C\u008B\u0087;

		// Token: 0x04005659 RID: 22105
		public const int NUL_CHAR = 0;

		// Token: 0x0400565A RID: 22106
		public const int FF_CHAR = 12;

		// Token: 0x0400565B RID: 22107
		private string ᜀ;

		// Token: 0x0400565C RID: 22108
		private string ᜁ;

		// Token: 0x0400565D RID: 22109
		private PDFFontEncoding ᜂ;

		// Token: 0x0400565E RID: 22110
		private PDFFontDescriptor ᜃ;

		// Token: 0x0400565F RID: 22111
		private float[] \u2460\u0093\u00A0\u0083;

		// Token: 0x04005660 RID: 22112
		private IDictionary<char, PDFGlyph> ᜄ;
	}
}
