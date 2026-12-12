using System;
using System.Drawing.Drawing2D;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Font.TrueTypeFont;

namespace Spire.Pdf.General.Render.Font
{
	// Token: 0x02000E34 RID: 3636
	public class TTFFont : OutlineFont
	{
		// Token: 0x06006BE9 RID: 27625 RVA: 0x00575FE8 File Offset: 0x00574FE8
		internal spr\u2392 ᜀ()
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
			return spr\u20B9.ᜀ().ᜃ().ᜀ(spr\u25A2.ᜁ(), new spr\u1AD9(((this.ᜂ as spr\u1736).ᜅ() as sprᩏ).ᜆ().GetBuffer()));
		}

		// Token: 0x06006BEA RID: 27626 RVA: 0x0057605C File Offset: 0x0057505C
		internal byte[] ᜁ()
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
			return this.ᜀ.ᜂ();
		}

		// Token: 0x06006BEB RID: 27627 RVA: 0x005760A4 File Offset: 0x005750A4
		internal TTFFont(string A_0, spr\u23E2 A_1, PDFFontDescriptor A_2)
		{
			int num = 15;
			base..ctor(A_0, A_1, A_2);
			string fontName = A_2.FontName;
			this.ᜂ = A_2.FontFile2;
			if (this.ᜂ != null)
			{
				this.ᜀ = new TrueTypeFont();
				this.ᜀ.FontName = base.BaseFont;
				sprᩏ sprᩏ = (this.ᜂ as spr\u1736).ᜅ() as sprᩏ;
				sprᩏ.ᜅ();
				this.ᜀ.LoadFromStream(sprᩏ.ᜆ());
				this.ᜀ.PixelHeight = 1f;
				this.ᜃ = this.ᜀ.UnitsPerEm;
				return;
			}
			this.ᜂ = A_2.FontFile3;
			if (this.ᜂ != null)
			{
				this.ᜁ = new Type1CFont(A_0, A_1, A_2);
				return;
			}
			throw new Exception(PdfNamedAction.b("캌\uee8eﾐ뎒ﮔ\uf896\ued98뮚ﮜ\uf09e풠춢솤螦춨쪪\ud9ac캮醰\udcb2펴鞶\uedb8즺좼\udabe\ue1c0럂별럆곈\uebcaꯌꃎ뿐\ua7d2\uf5d4淪", num));
		}

		// Token: 0x06006BEC RID: 27628 RVA: 0x00576184 File Offset: 0x00575184
		protected internal override GraphicsPath GetOutline(string name, float width)
		{
			int num = 3;
			int glyphId;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						goto IL_0087;
					}
					break;
				case 1:
					glyphId = this.ᜀ.GetGlyphId(name);
					num = 2;
					continue;
				case 2:
					if (glyphId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_003C;
				}
				if (this.ᜀ == null)
				{
					goto IL_0097;
				}
				num = 1;
			}
			IL_003C:
			return null;
			IL_0087:
			if (true)
			{
			}
			if (false)
			{
			}
			return this.ᜀ.GetGlyph(glyphId, width).Outline;
			IL_0097:
			return this.ᜁ.GetOutline(name, width);
		}

		// Token: 0x06006BED RID: 27629 RVA: 0x00576238 File Offset: 0x00575238
		protected internal GraphicsPath GetOutline(int idx, float width)
		{
			int num = 5;
			GraphicsPath graphicsPath;
			for (;;)
			{
				OutlineGlyph glyph;
				switch (num)
				{
				case 0:
					graphicsPath = glyph.Outline;
					num = 1;
					continue;
				case 1:
					goto IL_006E;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A2;
					default:
						if (false)
						{
						}
						num = 6;
						continue;
					}
					break;
				case 3:
					glyph = this.ᜀ.GetGlyph(idx, width);
					graphicsPath = null;
					num = 4;
					continue;
				case 4:
					goto IL_00A2;
				case 6:
					if (idx != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0085;
				}
				if (this.ᜀ != null)
				{
					num = 2;
					continue;
				}
				goto IL_00C4;
				IL_00A2:
				if (true)
				{
				}
				if (glyph == null)
				{
					break;
				}
				num = 0;
			}
			return graphicsPath;
			IL_006E:
			return graphicsPath;
			IL_0085:
			return null;
			IL_00C4:
			return this.ᜁ.GetOutline(FontSupport.GetName(idx), width);
		}

		// Token: 0x06006BEE RID: 27630 RVA: 0x0057631C File Offset: 0x0057531C
		protected internal override GraphicsPath GetOutline(char src, float width)
		{
			int num = 3;
			OutlineGlyph glyph;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (glyph != null)
					{
						if (true)
						{
						}
						num = 2;
						continue;
					}
					goto IL_003C;
				case 1:
				{
					int glyphId = this.ᜀ.GetGlyphId(src);
					glyph = this.ᜀ.GetGlyph(glyphId, width);
					num = 0;
					continue;
				}
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						goto IL_0091;
					}
					break;
				}
				if (this.ᜀ == null)
				{
					goto IL_0099;
				}
				num = 1;
			}
			IL_003C:
			return null;
			IL_0091:
			if (false)
			{
			}
			return glyph.Outline;
			IL_0099:
			return this.ᜁ.GetOutline(src, width);
		}

		// Token: 0x06006BEF RID: 27631 RVA: 0x005763D0 File Offset: 0x005753D0
		internal int ᜀ(char A_0)
		{
			int num;
			for (;;)
			{
				num = 0;
				if (true)
				{
				}
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = this.ᜀ.GetGlyphIdFromCode(A_0);
						num2 = 1;
						continue;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							goto IL_0063;
						}
						break;
					case 2:
						if (this.ᜀ != null)
						{
							num2 = 0;
							continue;
						}
						return num;
					}
					break;
				}
			}
			IL_0063:
			if (false)
			{
			}
			return num;
		}

		// Token: 0x06006BF0 RID: 27632 RVA: 0x00576454 File Offset: 0x00575454
		internal override spr\u2392 GetRenderTTFont()
		{
			if (this.ᜀ != null)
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
					return spr\u20B9.ᜀ().ᜃ().ᜀ(spr\u25A2.ᜁ(), new spr\u1AD9(((this.ᜂ as spr\u1736).ᜅ() as sprᩏ).ᜆ().GetBuffer()));
				}
			}
			return spr\u20B9.ᜀ().ᜃ().ᜀ(spr\u25A2.ᜀ(), new spr\u1AD9(((this.ᜂ as spr\u1736).ᜅ() as sprᩏ).ᜆ().GetBuffer()));
		}

		// Token: 0x04005682 RID: 22146
		internal new TrueTypeFont ᜀ;

		// Token: 0x04005683 RID: 22147
		internal new Type1CFont ᜁ;

		// Token: 0x04005684 RID: 22148
		private spr\u23E2 ᜂ;

		// Token: 0x04005685 RID: 22149
		private int[] \u25D9\u00A4\u007F\u0087;

		// Token: 0x04005686 RID: 22150
		private float[] \u25D9\u0088\u0091\u008D;

		// Token: 0x04005687 RID: 22151
		private float ᜃ;
	}
}
