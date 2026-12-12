using System;
using System.Collections.Generic;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font
{
	// Token: 0x02000E3D RID: 3645
	public class PDFFontEncoding
	{
		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x06006C64 RID: 27748 RVA: 0x0058439C File Offset: 0x0058339C
		internal int[] BaseEncoding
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

		// Token: 0x1700098F RID: 2447
		// (get) Token: 0x06006C65 RID: 27749 RVA: 0x005843E0 File Offset: 0x005833E0
		internal IDictionary<char, string> Difference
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

		// Token: 0x06006C66 RID: 27750 RVA: 0x00584424 File Offset: 0x00583424
		internal PDFFontEncoding(string A_0, spr\u23E2 A_1)
		{
			int num = 6;
			base..ctor();
			if (A_1 is spr\u2017)
			{
				if (A_0.Equals(PdfNamedAction.b("킃ﾅ\uf887\uef89벋", num)))
				{
					this.ᜅ = 1;
					return;
				}
				this.ᜅ = 0;
				this.ᜄ = new Dictionary<char, string>();
				this.ᜃ = this.ᜀ((A_1 as spr\u2017).ᜅ());
				return;
			}
			else
			{
				string text = (PDFFontViewer.ᜁ(A_1, PdfNamedAction.b("킃ﾅ\uf887\uef89", num)) as spr\u2017).ᜅ();
				if (text.Equals(PdfNamedAction.b("솃\ue885\ueb87\ue589\ue88b\ue78dﺏ\uf591", num)))
				{
					this.ᜅ = 0;
					this.ᜀ(A_1);
					return;
				}
				if (text.Equals(PdfNamedAction.b("잃쮅\ue987憎", num)))
				{
					this.ᜅ = 1;
					return;
				}
				throw new ArgumentException(PdfNamedAction.b("톃\ued85\ue687\ue589ﮋ\ue08d낏\uf791望\uf595\uf797ﺙ\uf59b\uf09d잟芡킣\udfa5\ud8a7쾩隫躭", num) + this.ᜅ);
			}
		}

		// Token: 0x06006C67 RID: 27751 RVA: 0x00584520 File Offset: 0x00583520
		private string ᜁ(string A_0)
		{
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					text = string.Empty;
					int num = 0;
					int num2 = 21;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							int[] array;
							if (array.Length > 0)
							{
								num2 = 3;
								continue;
							}
							goto IL_00CD;
						}
						case 1:
							num2 = 5;
							continue;
						case 2:
							goto IL_01A9;
						case 3:
							num2 = 10;
							continue;
						case 4:
						{
							int num3;
							if (num3 == 32)
							{
								num2 = 16;
								continue;
							}
							int num4;
							num4++;
							num2 = 15;
							continue;
						}
						case 5:
						{
							int[] array;
							if (array[0] == 160)
							{
								num2 = 12;
								continue;
							}
							text += (char)array[0];
							num2 = 2;
							continue;
						}
						case 6:
						{
							int[] array;
							if (array != null)
							{
								if (true)
								{
								}
								num2 = 17;
								continue;
							}
							goto IL_00CD;
						}
						case 7:
						{
							if (num >= A_0.Length)
							{
								num2 = 18;
								continue;
							}
							spr\u2087 spr_u = new spr\u2087();
							string text2 = spr_u.ᜀ((int)A_0[num]);
							int[] array = sprẈ.ᜁ(text2);
							num2 = 6;
							continue;
						}
						case 8:
							goto IL_01BE;
						case 9:
							num2 = 13;
							continue;
						case 10:
						{
							int[] array;
							if (array[0] != 0)
							{
								num2 = 1;
								continue;
							}
							goto IL_00CD;
						}
						case 11:
						{
							int num4;
							int[] array2;
							if (num4 >= array2.Length)
							{
								num2 = 9;
								continue;
							}
							int num3 = array2[num4];
							num2 = 4;
							continue;
						}
						case 12:
						{
							int[] array;
							int[] array2 = array;
							int num4 = 0;
							num2 = 8;
							continue;
						}
						case 13:
							goto IL_01A9;
						case 14:
							goto IL_01A9;
						case 15:
							goto IL_01BE;
						case 16:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01A9;
							default:
							{
								if (false)
								{
								}
								int num3;
								text += (char)num3;
								num2 = 14;
								continue;
							}
							}
							break;
						case 17:
							num2 = 0;
							continue;
						case 18:
							return text;
						case 19:
							goto IL_0131;
						case 20:
							goto IL_01A9;
						case 21:
							goto IL_0131;
						}
						break;
						IL_00CD:
						text += A_0[num];
						num2 = 20;
						continue;
						IL_0131:
						num2 = 7;
						continue;
						IL_01A9:
						num++;
						num2 = 19;
						continue;
						IL_01BE:
						num2 = 11;
					}
				}
				return text;
			}
			}
		}

		// Token: 0x06006C68 RID: 27752 RVA: 0x005847B8 File Offset: 0x005837B8
		public IList<PDFGlyph> GetGlyphs(PDFFontViewer font, string text)
		{
			switch (0)
			{
			default:
			{
				IList<PDFGlyph> list;
				for (;;)
				{
					list = new List<PDFGlyph>(text.Length);
					char[] array = text.ToCharArray();
					int num = 0;
					int num2 = 4;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							return list;
						case 1:
							num2 = 8;
							continue;
						case 2:
							goto IL_012E;
						case 3:
						{
							int num3;
							switch (num3)
							{
							case 0:
								list.Add(this.ᜁ(font, array[num]));
								num2 = 7;
								continue;
							case 1:
							{
								char c = (array[num] & 'ÿ') << 8;
								num2 = 5;
								continue;
							}
							default:
								num2 = 1;
								continue;
							}
							break;
						}
						case 4:
							goto IL_00D0;
						case 5:
							if (true)
							{
							}
							if (num < array.Length - 1)
							{
								num2 = 6;
								continue;
							}
							goto IL_0067;
						case 6:
						{
							char c;
							c |= array[++num] & 'ÿ';
							num2 = 9;
							continue;
						}
						case 7:
							goto IL_012E;
						case 8:
							goto IL_012E;
						case 9:
							goto IL_0067;
						case 10:
							goto IL_00D0;
						case 11:
						{
							if (num >= array.Length)
							{
								num2 = 0;
								continue;
							}
							int num3 = this.ᜅ;
							num2 = 3;
							continue;
						}
						}
						break;
						IL_0067:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return list;
						default:
						{
							if (false)
							{
							}
							char c;
							list.Add(this.ᜀ(font, c));
							num2 = 2;
							continue;
						}
						}
						IL_00D0:
						num2 = 11;
						continue;
						IL_012E:
						num++;
						num2 = 10;
					}
				}
				return list;
			}
			}
		}

		// Token: 0x06006C69 RID: 27753 RVA: 0x00584964 File Offset: 0x00583964
		private string ᜀ(char A_0, string A_1)
		{
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					IL_005F:
					int[] array;
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_014A:
						if (array.Length <= 0)
						{
							goto IL_016F;
						}
						num = 10;
						break;
					default:
						if (false)
						{
						}
						text = string.Empty;
						array = sprẈ.ᜁ(A_1);
						num = 6;
						break;
					}
					for (;;)
					{
						IL_0010:
						switch (num)
						{
						case 0:
							if (array[0] == 160)
							{
								num = 7;
								continue;
							}
							text += (char)array[0];
							num = 5;
							continue;
						case 1:
							return text;
						case 2:
							if (array[0] != 0)
							{
								num = 15;
								continue;
							}
							goto IL_016F;
						case 3:
						{
							int num2;
							if (num2 == 32)
							{
								num = 4;
								continue;
							}
							int num3;
							num3++;
							num = 13;
							continue;
						}
						case 4:
						{
							int num2;
							text += (char)num2;
							num = 1;
							continue;
						}
						case 5:
							return text;
						case 6:
							if (array != null)
							{
								num = 14;
								continue;
							}
							goto IL_016F;
						case 7:
						{
							int[] array2 = array;
							int num3 = 0;
							num = 12;
							continue;
						}
						case 8:
						{
							int num3;
							int[] array2;
							if (num3 >= array2.Length)
							{
								num = 9;
								continue;
							}
							if (true)
							{
							}
							int num2 = array2[num3];
							num = 3;
							continue;
						}
						case 9:
							num = 16;
							continue;
						case 10:
							num = 2;
							continue;
						case 11:
							return text;
						case 12:
							goto IL_00AB;
						case 13:
							goto IL_00AB;
						case 14:
							num = 17;
							continue;
						case 15:
							num = 0;
							continue;
						case 16:
							return text;
						case 17:
							goto IL_014A;
						}
						goto IL_005F;
						IL_00AB:
						num = 8;
					}
					IL_016F:
					text += A_0.ToString();
					num = 11;
					goto IL_0010;
				}
				return text;
			}
			}
		}

		// Token: 0x06006C6A RID: 27754 RVA: 0x00584B84 File Offset: 0x00583B84
		public string GetDecodeString(PDFFontViewer font, string text)
		{
			switch (0)
			{
			default:
			{
				string text2;
				for (;;)
				{
					text2 = string.Empty;
					char[] array = text.ToCharArray();
					int num = 0;
					int num2 = 10;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							int num3;
							switch (num3)
							{
							case 0:
							{
								char c = array[num];
								string empty = string.Empty;
								c &= 'ÿ';
								text2 += c;
								num2 = 11;
								continue;
							}
							case 1:
							{
								char c2 = (array[num] & 'ÿ') << 8;
								num2 = 8;
								continue;
							}
							default:
								num2 = 6;
								continue;
							}
							break;
						}
						case 1:
						{
							if (num >= array.Length)
							{
								num2 = 4;
								continue;
							}
							int num3 = this.ᜅ;
							num2 = 0;
							continue;
						}
						case 2:
							goto IL_0132;
						case 3:
						{
							char c2;
							c2 |= array[++num] & 'ÿ';
							num2 = 9;
							continue;
						}
						case 4:
							return text2;
						case 5:
							goto IL_00D4;
						case 6:
							num2 = 2;
							continue;
						case 7:
							if (true)
							{
							}
							goto IL_0132;
						case 8:
							if (num < array.Length - 1)
							{
								num2 = 3;
								continue;
							}
							goto IL_0061;
						case 9:
							goto IL_0061;
						case 10:
							goto IL_00D4;
						case 11:
							goto IL_0132;
						}
						break;
						IL_0061:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return text2;
						default:
						{
							if (false)
							{
							}
							char c2;
							text2 += c2.ToString();
							num2 = 7;
							continue;
						}
						}
						IL_00D4:
						num2 = 1;
						continue;
						IL_0132:
						num++;
						num2 = 5;
					}
				}
				return text2;
			}
			}
		}

		// Token: 0x06006C6B RID: 27755 RVA: 0x00584D3C File Offset: 0x00583D3C
		private PDFGlyph ᜁ(PDFFontViewer A_0, char A_1)
		{
			string text;
			for (;;)
			{
				text = null;
				A_1 &= 'ÿ';
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00B7;
					case 1:
					{
						int num2 = this.ᜃ[(int)A_1];
						text = FontSupport.GetName(num2);
						num = 2;
						continue;
					}
					case 2:
						goto IL_0095;
					case 3:
						if (this.ᜃ != null)
						{
							num = 1;
							continue;
						}
						goto IL_00D1;
					case 4:
						goto IL_00CF;
					case 5:
						if (!this.ᜄ.ContainsKey(A_1))
						{
							num = 3;
							continue;
						}
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00B7;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					}
					break;
					IL_00B7:
					text = this.ᜄ[A_1];
					num = 4;
				}
			}
			IL_0095:
			IL_00CF:
			IL_00D1:
			return A_0.GetCachedGlyph(A_1, text);
		}

		// Token: 0x06006C6C RID: 27756 RVA: 0x00584E24 File Offset: 0x00583E24
		private PDFGlyph ᜀ(PDFFontViewer A_0, char A_1)
		{
			for (;;)
			{
				int num = 0;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						A_0 = ((Type0Font)A_0).GetDescendantFont(num);
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0020;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					case 1:
						goto IL_0076;
					case 2:
						goto IL_0020;
					}
					break;
					IL_0020:
					if (!(A_0 is Type0Font))
					{
						goto IL_0078;
					}
					num2 = 0;
				}
			}
			IL_0076:
			IL_0078:
			return A_0.GetCachedGlyph(A_1, null);
		}

		// Token: 0x06006C6D RID: 27757 RVA: 0x00584EB4 File Offset: 0x00583EB4
		internal void ᜀ(spr\u23E2 A_0)
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				int num3;
				spr\u2077 spr_u;
				for (;;)
				{
					this.ᜄ = new Dictionary<char, string>();
					spr\u23E2 spr_u23E = PDFFontViewer.ᜁ(A_0, PdfNamedAction.b("쎀\ue282\uf684\ue286첈\ue58a\uee8c\ue08e\uf590朗ﮔ\uf096", num));
					int num2 = 0;
					for (;;)
					{
						spr\u23E2 spr_u23E2;
						switch (num2)
						{
						case 0:
							if (spr_u23E != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_00E8;
						case 1:
							this.ᜃ = this.ᜀ((spr_u23E as spr\u2017).ᜅ());
							num2 = 14;
							continue;
						case 2:
							if (num3 >= spr_u.ᜈ())
							{
								num2 = 4;
								continue;
							}
							num2 = 3;
							continue;
						case 3:
							if (spr_u.ᜂ(num3) is spr\u22BC)
							{
								num2 = 5;
								continue;
							}
							num2 = 13;
							continue;
						case 4:
							return;
						case 5:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0126;
							default:
							{
								if (false)
								{
								}
								int num4 = (spr_u.ᜂ(num3) as spr\u22BC).ᜀ();
								num2 = 10;
								continue;
							}
							}
							break;
						case 6:
						{
							spr_u = spr_u23E2 as spr\u2077;
							int num4 = -1;
							num3 = 0;
							num2 = 9;
							continue;
						}
						case 7:
							goto IL_018E;
						case 8:
							goto IL_0120;
						case 9:
							goto IL_018E;
						case 10:
							goto IL_0120;
						case 11:
							if (spr_u23E2 != null)
							{
								num2 = 6;
								continue;
							}
							return;
						case 12:
						{
							int num4;
							char c = (char)num4;
							this.ᜄ[c] = (spr_u.ᜂ(num3) as spr\u2017).ᜅ();
							num4++;
							num2 = 8;
							continue;
						}
						case 13:
							if (spr_u.ᜂ(num3) is spr\u2017)
							{
								if (true)
								{
								}
								num2 = 12;
								continue;
							}
							goto IL_0096;
						case 14:
							goto IL_00E8;
						}
						break;
						IL_00E8:
						spr_u23E2 = PDFFontViewer.ᜁ(A_0, PdfNamedAction.b("얀\uea82\ue384\ue186\uec88力\ue88c\ue18e\uf290\uf692\ue694", num));
						num2 = 11;
						continue;
						IL_0126:
						num2 = 7;
						continue;
						IL_0120:
						num3++;
						goto IL_0126;
						IL_018E:
						num2 = 2;
					}
				}
				IL_0096:
				throw new ArgumentException(PdfNamedAction.b("풀\ued82\ue084ﾆ麗\uee8a\uee8cﮎ\uf490\uf792떔\ue396\ue098\ueb9a\uf89c뾞좠춢薤쎦삨춪쮬辮킰솲잴횶삸膺鶼", num) + spr_u.ᜂ(num3));
			}
			}
		}

		// Token: 0x06006C6E RID: 27758 RVA: 0x0058510C File Offset: 0x0058410C
		private int[] ᜀ(string A_0)
		{
			int num = 6;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00E8;
				case 1:
					goto IL_00C7;
				case 2:
					goto IL_00A0;
				case 3:
					if (A_0.Equals(PdfNamedAction.b("펃\uef85\ue687쮉\ue28bﶍ憐힑望\uf595\uf797ﺙ\uf59b\uf09d잟", num)))
					{
						num2 = 2;
						continue;
					}
					goto IL_00EA;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C7;
					default:
						goto IL_006F;
					}
					break;
				}
				if (A_0.Equals(PdfNamedAction.b("즃\ue785\ueb87\ud889\ue38b\ue38d\uf18fﲑ톓\uf895ﮗ\uf599\uf89b\uf79d캟얡", num)))
				{
					num2 = 4;
					continue;
				}
				if (true)
				{
				}
				num2 = 1;
				continue;
				IL_00C7:
				if (A_0.Equals(PdfNamedAction.b("즃\ue785\ueb87쾉\uf48bﺍ\uf58f\ue091\ue093펕\uf697蓮\uf39b瞧즟첡쎣", num)))
				{
					num2 = 0;
				}
				else
				{
					num2 = 3;
				}
			}
			IL_006F:
			if (false)
			{
			}
			return FontSupport.macRomanEncoding;
			IL_00A0:
			return FontSupport.winAnsiEncoding;
			IL_00E8:
			return FontSupport.type1CExpertCharset;
			IL_00EA:
			throw new ArgumentException(PdfNamedAction.b("톃\ue885\ue387\ue489\ue38b轢ﺏ늑\uf193\uf895ﮗ\uf599\uf89b\uf79d캟얡麣蚥", num) + A_0);
		}

		// Token: 0x040056FE RID: 22270
		private const int ᜀ = 0;

		// Token: 0x040056FF RID: 22271
		private const int ᜁ = 1;

		// Token: 0x04005700 RID: 22272
		internal PDFFontViewer ᜂ;

		// Token: 0x04005701 RID: 22273
		private int[] ᜃ;

		// Token: 0x04005702 RID: 22274
		private IDictionary<char, string> ᜄ;

		// Token: 0x04005703 RID: 22275
		private float[] \u2593\u009B\u0094\u008B;

		// Token: 0x04005704 RID: 22276
		private byte[] \u2593\u00A8\u008C\u00AC;

		// Token: 0x04005705 RID: 22277
		private int ᜅ;
	}
}
