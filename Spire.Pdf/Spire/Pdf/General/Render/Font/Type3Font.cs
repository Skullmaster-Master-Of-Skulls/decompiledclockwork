using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font
{
	// Token: 0x02000E40 RID: 3648
	public class Type3Font : PDFFontViewer
	{
		// Token: 0x06006C7B RID: 27771 RVA: 0x0058558C File Offset: 0x0058458C
		internal Type3Font(string A_0, spr\u23E2 A_1, spr\u25C9 A_2, PDFFontDescriptor A_3)
		{
			int num = 2;
			base..ctor(A_0, A_3);
			this.ᜀ = new Dictionary<string, spr\u25C9>();
			if (A_2 != null)
			{
				PDFFontViewer.ᜀ(this.ᜀ, A_2);
			}
			spr\u23E2 spr_u23E = PDFFontViewer.ᜁ(A_1, PdfNamedAction.b("왿\ued81\uea83\uf285얇\ueb89\uf88bﲍ憐\uea91", num));
			if (spr_u23E is spr\u1736)
			{
				spr_u23E = (spr_u23E as spr\u1736).ᜅ() as spr\u2077;
			}
			float[] array = new float[6];
			for (int i = 0; i < 6; i++)
			{
				array[i] = ((spr_u23E as spr\u2077).ᜂ(i) as spr\u22BC).ᜂ();
			}
			this.ᜃ = new Matrix(array[0], array[1], array[2], array[3], array[4], array[5]);
			if (base.Descriptor != null)
			{
				RectangleF fontBBox = base.Descriptor.FontBBox;
				this.ᜃ.Translate(0f, -base.Descriptor.FontBBox.Height);
			}
			float num2 = array[0];
			float num3 = array[2];
			spr\u1C3E spr_u1C3E = PDFFontViewer.ᜁ(A_1, PdfNamedAction.b("퉿\ue781\uf783\ue985ﶇ\uf889\uef8b\ueb8d\ue38f", num)) as spr\u1C3E;
			if (spr_u1C3E != null)
			{
				PDFFontViewer.ᜀ(this.ᜀ, spr_u1C3E);
			}
			this.ᜁ = PDFFontViewer.ᜁ(A_1, PdfNamedAction.b("썿\uea81\ue583\uf485\ud887\uf889\ue38b\ued8d\ue38f", num)) as spr\u1C3E;
			this.ᜂ = PDFFontViewer.ᜀ(PDFFontViewer.ᜁ(A_1, PdfNamedAction.b("왿\ued81\uea83\uf285쪇좉\ue38b\uf68d", num)));
			spr\u2077 spr_u = (PDFFontViewer.ᜁ(A_1, PdfNamedAction.b("흿\ueb81\ue083\uf285\ue087黎", num)) as spr\u1736).ᜅ() as spr\u2077;
			this.ᜄ = new float[spr_u.ᜈ()];
			for (int j = 0; j < spr_u.ᜈ(); j++)
			{
				this.ᜄ[j] = (spr_u.ᜂ(j) as spr\u22BC).ᜂ();
			}
			this.ᜅ = (PDFFontViewer.ᜁ(A_1, PdfNamedAction.b("왿\ueb81\uf683\uf585ﲇ즉\ue48b\uef8d\ue28f", num)) as spr\u22BC).ᜀ();
			this.ᜆ = (PDFFontViewer.ᜁ(A_1, PdfNamedAction.b("챿\ue381\uf783\uf285쮇\ue289\ued8bﲍ", num)) as spr\u22BC).ᜀ();
		}

		// Token: 0x17000995 RID: 2453
		// (get) Token: 0x06006C7C RID: 27772 RVA: 0x005857D4 File Offset: 0x005847D4
		public int FirstChar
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
				return this.ᜅ;
			}
		}

		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x06006C7D RID: 27773 RVA: 0x00585818 File Offset: 0x00584818
		public int LastChar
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
				return this.ᜆ;
			}
		}

		// Token: 0x06006C7E RID: 27774 RVA: 0x0058585C File Offset: 0x0058485C
		protected internal override PDFGlyph GetGlyph(char src, string name)
		{
			int num = 17;
			for (;;)
			{
				switch (0)
				{
				default:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_002D;
					}
					break;
				}
			}
			IL_002D:
			if (false)
			{
			}
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
				{
					if (true)
					{
					}
					spr\u23E2 spr_u23E;
					if (spr_u23E == null)
					{
						num2 = 2;
						continue;
					}
					goto IL_0073;
				}
				case 2:
					goto IL_0153;
				case 3:
					goto IL_0064;
				}
				if (name == null)
				{
					num2 = 3;
				}
				else
				{
					spr\u23E2 spr_u23E = this.ᜁ.ᜈ(name);
					num2 = 1;
				}
			}
			IL_0064:
			throw new ArgumentException(PdfNamedAction.b("좎\ufd90\uea92\ue594ﾖ릘\uf59aﲜ\uf29e쒠莢\ud7a4슦\ud8a8\udeaa쒬\uddae풰ힲ閴톶횸즺鶼\uebbe룀돂ꃄ\uf4c6\ue9c8귊ꋌꇎꗐ\uf2d2蛔룖곘\ua9da뻜뫞쇠胢跤蛦鯨諪軬鯮铰臲쿴ퟶ", num) + (int)src);
			try
			{
				IL_0073:
				float num3 = this.ᜄ[(int)src - this.ᜅ];
				PointF pointF = new PointF(this.ᜂ.Left + num3, this.ᜂ.Y);
				this.ᜃ.Translate(pointF.X, pointF.Y);
				pointF = new PointF(this.ᜃ.OffsetX, this.ᜃ.OffsetY);
				return new PDFGlyph(src, name, pointF);
			}
			catch (IOException)
			{
				return null;
			}
			IL_00E8:
			return new PDFGlyph(src, name, new GraphicsPath(), new Point(0, 0));
			IL_0153:
			goto IL_00E8;
		}

		// Token: 0x06006C7F RID: 27775 RVA: 0x005859D0 File Offset: 0x005849D0
		internal override spr\u2392 GetRenderTTFont()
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
			return null;
		}

		// Token: 0x04005713 RID: 22291
		private long \u25D9\u0086\u00AB\u0084;

		// Token: 0x04005714 RID: 22292
		internal new Dictionary<string, spr\u25C9> ᜀ;

		// Token: 0x04005715 RID: 22293
		internal new spr\u1C3E ᜁ;

		// Token: 0x04005716 RID: 22294
		internal RectangleF ᜂ;

		// Token: 0x04005717 RID: 22295
		internal Matrix ᜃ;

		// Token: 0x04005718 RID: 22296
		private bool[] \u25D9\u00A8\u00B0\u009B;

		// Token: 0x04005719 RID: 22297
		private long \u25D9\u00A0\u0099\u009A;

		// Token: 0x0400571A RID: 22298
		private bool[] \u25D9\u00A0\u00AB\u009D;

		// Token: 0x0400571B RID: 22299
		internal float[] ᜄ;

		// Token: 0x0400571C RID: 22300
		internal int ᜅ;

		// Token: 0x0400571D RID: 22301
		private bool \u25D8\u00AB\u0087\u008C;

		// Token: 0x0400571E RID: 22302
		internal int ᜆ;
	}
}
