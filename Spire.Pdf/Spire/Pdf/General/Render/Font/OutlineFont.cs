using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font
{
	// Token: 0x02000E30 RID: 3632
	public abstract class OutlineFont : PDFFontViewer
	{
		// Token: 0x06006BC3 RID: 27587 RVA: 0x00572F88 File Offset: 0x00571F88
		internal OutlineFont(string A_0, spr\u23E2 A_1, PDFFontDescriptor A_2)
		{
			int num = 1;
			base..ctor(A_0, A_2);
			this.ᜀ = -1;
			this.ᜁ = -1;
			spr\u23E2 spr_u23E = PDFFontViewer.ᜁ(A_1, PdfNamedAction.b("㥾\ue880\uf182\uf684\uf386쪈\ue38a\uec8cﶎ", num));
			spr\u23E2 spr_u23E2 = PDFFontViewer.ᜁ(A_1, PdfNamedAction.b("㍾\ue080\uf082\uf184쒆\ue188\uea8aﾌ", num));
			spr\u23E2 spr_u23E3 = PDFFontViewer.ᜁ(A_1, PdfNamedAction.b("⡾\ue880\ue782\uf184\uef86愈", num));
			if (spr_u23E != null)
			{
				this.ᜀ = (spr_u23E as spr\u22BC).ᜀ();
			}
			if (spr_u23E2 != null)
			{
				this.ᜁ = (spr_u23E2 as spr\u22BC).ᜀ();
			}
			if (spr_u23E3 != null)
			{
				spr\u2077 spr_u;
				if (spr_u23E3 is spr\u1736)
				{
					spr_u = (spr_u23E3 as spr\u1736).ᜅ() as spr\u2077;
				}
				else
				{
					spr_u = spr_u23E3 as spr\u2077;
				}
				this.ᜂ = new float[spr_u.ᜈ()];
				for (int i = 0; i < spr_u.ᜈ(); i++)
				{
					this.ᜂ[i] = (spr_u.ᜂ(i) as spr\u22BC).ᜂ() / (float)this.DefaultWidth;
				}
			}
		}

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x06006BC4 RID: 27588 RVA: 0x005730A0 File Offset: 0x005720A0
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
				return this.ᜀ;
			}
		}

		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x06006BC5 RID: 27589 RVA: 0x005730E4 File Offset: 0x005720E4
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
				return this.ᜁ;
			}
		}

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x06006BC6 RID: 27590 RVA: 0x00573128 File Offset: 0x00572128
		public virtual int DefaultWidth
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
				return 1000;
			}
		}

		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x06006BC7 RID: 27591 RVA: 0x00573168 File Offset: 0x00572168
		public int CharCount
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
				return this.LastChar - this.FirstChar + 1;
			}
		}

		// Token: 0x06006BC8 RID: 27592 RVA: 0x005731B4 File Offset: 0x005721B4
		public virtual float GetWidth(char code, string name)
		{
			int num;
			for (;;)
			{
				for (;;)
				{
					num = (int)(code & 'ÿ') - this.FirstChar;
					int num2 = 7;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (num >= this.ᜂ.Length)
							{
								num2 = 5;
								continue;
							}
							goto IL_00F6;
						case 1:
							num2 = 3;
							continue;
						case 2:
							num2 = 0;
							continue;
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								if (this.ᜂ != null)
								{
									if (true)
									{
									}
									num2 = 2;
									continue;
								}
								goto IL_0062;
							}
							break;
						case 4:
							if (base.Descriptor != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_00C0;
						case 5:
							goto IL_0062;
						case 6:
							goto IL_007A;
						case 7:
							if (num >= 0)
							{
								num2 = 1;
								continue;
							}
							goto IL_0062;
						}
						break;
						IL_0062:
						num2 = 4;
					}
				}
			}
			IL_007A:
			return (float)base.Descriptor.MissingWidth / 1000f;
			IL_00C0:
			return 0f;
			IL_00F6:
			return this.ᜂ[num];
		}

		// Token: 0x06006BC9 RID: 27593 RVA: 0x005732C0 File Offset: 0x005722C0
		protected internal override PDFGlyph GetGlyph(char src, string name)
		{
			GraphicsPath graphicsPath;
			float width;
			for (;;)
			{
				graphicsPath = null;
				width = this.GetWidth(src, name);
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0059;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_003E;
						default:
							if (false)
							{
							}
							goto IL_005B;
						}
						break;
					case 2:
						if (name != null)
						{
							num = 4;
							continue;
						}
						goto IL_005B;
					case 3:
						graphicsPath = this.GetOutline(src, width);
						num = 0;
						continue;
					case 4:
						goto IL_003E;
					case 5:
						if (graphicsPath == null)
						{
							num = 3;
							continue;
						}
						goto IL_00AC;
					}
					break;
					IL_003E:
					if (true)
					{
					}
					graphicsPath = this.GetOutline(name, width);
					num = 1;
					continue;
					IL_005B:
					num = 5;
				}
			}
			IL_0059:
			IL_00AC:
			PointF pointF = new PointF(width, 0f);
			return new PDFGlyph(src, name, graphicsPath, pointF);
		}

		// Token: 0x06006BCA RID: 27594
		protected internal abstract GraphicsPath GetOutline(string name, float width);

		// Token: 0x06006BCB RID: 27595
		protected internal abstract GraphicsPath GetOutline(char src, float width);

		// Token: 0x04005661 RID: 22113
		private new int ᜀ;

		// Token: 0x04005662 RID: 22114
		private bool[] \u2609\u0094\u0090\u008F;

		// Token: 0x04005663 RID: 22115
		private bool \u2593\u0098\u0083\u0089;

		// Token: 0x04005664 RID: 22116
		private new int ᜁ;

		// Token: 0x04005665 RID: 22117
		private long \u25D8\u00A6\u00A9\u00A0;

		// Token: 0x04005666 RID: 22118
		private byte[] \u2609\u00AB\u0080\u00AF;

		// Token: 0x04005667 RID: 22119
		private byte[] \u2609\u00A8\u00A4\u0095;

		// Token: 0x04005668 RID: 22120
		private float[] ᜂ;
	}
}
