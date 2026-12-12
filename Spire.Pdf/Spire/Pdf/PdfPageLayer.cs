using System;
using System.Drawing;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf
{
	/// <summary>
	/// Describes layer of the page.
	/// </summary>
	// Token: 0x02000E02 RID: 3586
	public class PdfPageLayer : sprℓ
	{
		// Token: 0x17000918 RID: 2328
		// (get) Token: 0x06006A7B RID: 27259 RVA: 0x005669D0 File Offset: 0x005659D0
		// (set) Token: 0x06006A7C RID: 27260 RVA: 0x00566A14 File Offset: 0x00565A14
		internal PdfColorSpace Colorspace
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
				this.ᜆ = value;
			}
		}

		/// <summary>
		/// Gets parent page of the layer.
		/// </summary>
		// Token: 0x17000919 RID: 2329
		// (get) Token: 0x06006A7D RID: 27261 RVA: 0x00566A58 File Offset: 0x00565A58
		public PdfPageBase Page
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
				return this.ᜀ;
			}
		}

		// Token: 0x1700091A RID: 2330
		// (get) Token: 0x06006A7E RID: 27262 RVA: 0x00566A9C File Offset: 0x00565A9C
		// (set) Token: 0x06006A7F RID: 27263 RVA: 0x00566AE0 File Offset: 0x00565AE0
		internal string LayerId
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
				return this.ᜇ;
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
				this.ᜇ = value;
			}
		}

		// Token: 0x1700091B RID: 2331
		// (get) Token: 0x06006A80 RID: 27264 RVA: 0x00566B24 File Offset: 0x00565B24
		// (set) Token: 0x06006A81 RID: 27265 RVA: 0x00566B68 File Offset: 0x00565B68
		internal string Name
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
				return this.ᜈ;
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
				this.ᜈ = value;
			}
		}

		// Token: 0x1700091C RID: 2332
		// (get) Token: 0x06006A82 RID: 27266 RVA: 0x00566BAC File Offset: 0x00565BAC
		// (set) Token: 0x06006A83 RID: 27267 RVA: 0x00566BF0 File Offset: 0x00565BF0
		internal bool Visible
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
				return this.ᜉ;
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
				this.ᜉ = value;
			}
		}

		/// <summary>
		/// Gets Graphics context of the layer.
		/// </summary>
		// Token: 0x1700091D RID: 2333
		// (get) Token: 0x06006A84 RID: 27268 RVA: 0x00566C34 File Offset: 0x00565C34
		public PdfCanvas Graphics
		{
			get
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 4;
						continue;
					case 1:
						goto IL_004A;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0042;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							goto IL_0036;
						}
						break;
					case 4:
						if (this.ᜅ)
						{
							num = 2;
							continue;
						}
						goto IL_0094;
					}
					if (this.ᜁ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0036;
					IL_0042:
					num = 1;
					continue;
					IL_0036:
					this.ᜀ(this.Page);
					goto IL_0042;
				}
				IL_004A:
				IL_0094:
				return this.ᜁ;
			}
		}

		// Token: 0x06006A85 RID: 27269 RVA: 0x00566CDC File Offset: 0x00565CDC
		internal PdfPageLayer ᜀ()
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
			return new PdfPageLayer(this.ᜀ)
			{
				Name = string.Empty
			};
		}

		// Token: 0x1700091E RID: 2334
		// (get) Token: 0x06006A86 RID: 27270 RVA: 0x00566D30 File Offset: 0x00565D30
		internal PdfPageLayerCollection Layers
		{
			get
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜊ = new PdfPageLayerCollection(this.Page);
						num = 2;
						continue;
					case 2:
						goto IL_004F;
					}
					if (true)
					{
					}
					if (this.ᜊ != null)
					{
						goto IL_0077;
					}
					num = 0;
				}
				IL_004F:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					break;
				}
				IL_0077:
				this.ᜊ.ᜁ = true;
				return this.ᜊ;
			}
		}

		/// <summary>
		/// Creates new layer.
		/// </summary>
		/// <param name="page">Parent page of the layer.</param>
		// Token: 0x06006A87 RID: 27271 RVA: 0x00566DC8 File Offset: 0x00565DC8
		public PdfPageLayer(PdfPageBase page)
		{
			int num = 17;
			this.ᜉ = true;
			base..ctor();
			if (page == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("ﾎ\uf090\uf492\uf094", num));
			}
			this.ᜀ = page;
			this.ᜄ = true;
			this.ᜂ = new sprᩏ();
		}

		// Token: 0x06006A88 RID: 27272 RVA: 0x00566E20 File Offset: 0x00565E20
		internal PdfPageLayer(PdfPageBase A_0, sprᩏ A_1)
		{
			int num = 10;
			this.ᜉ = true;
			base..ctor();
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uf887\ueb89\ueb8b\ueb8d", num));
			}
			if (A_1 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("ﮇﺉﺋ\ueb8d\uf18fﾑ", num));
			}
			this.ᜀ = A_0;
			this.ᜂ = A_1;
		}

		// Token: 0x06006A89 RID: 27273 RVA: 0x00566E84 File Offset: 0x00565E84
		internal PdfPageLayer(PdfPageBase A_0, bool A_1)
			: this(A_0)
		{
			this.ᜄ = A_1;
		}

		// Token: 0x06006A8A RID: 27274 RVA: 0x00566EA0 File Offset: 0x00565EA0
		private void ᜀ(PdfPageBase A_0)
		{
			int num = 15;
			switch (0)
			{
			default:
				for (;;)
				{
					PdfNewPage pdfNewPage = A_0 as PdfNewPage;
					int num2 = 45;
					for (;;)
					{
						float num3;
						float num4;
						float num5;
						float num6;
						PdfCanvas.ᜀ ᜀ;
						float num7;
						float num8;
						float num9;
						PointF origin4;
						float num10;
						switch (num2)
						{
						case 0:
							A_0.Canvas.TranslateTransform(0f, A_0.Size.Height);
							A_0.Canvas.RotateTransform(-90f);
							num2 = 56;
							continue;
						case 1:
						{
							PointF origin = A_0.Origin;
							num2 = 36;
							continue;
						}
						case 2:
							if (true)
							{
							}
							if (Math.Floor((double)Math.Abs(num3)) == Math.Floor((double)A_0.Size.Width))
							{
								num2 = 7;
								continue;
							}
							goto IL_0810;
						case 3:
							goto IL_0162;
						case 4:
							num2 = 25;
							continue;
						case 5:
						{
							PointF origin2 = A_0.Origin;
							num2 = 59;
							continue;
						}
						case 6:
						{
							PointF origin3;
							if (origin3.Y >= 0f)
							{
								num2 = 9;
								continue;
							}
							goto IL_0269;
						}
						case 7:
						{
							RectangleF rectangleF = new RectangleF(Math.Min(num4, num3), Math.Min(num5, num6), Math.Max(num4, num3), Math.Max(num5, num6));
							this.ᜁ = new PdfCanvas(new SizeF(rectangleF.Width, rectangleF.Height), ᜀ, this.ᜂ);
							num2 = 62;
							continue;
						}
						case 8:
						{
							if (this.ᜄ)
							{
								num2 = 1;
								continue;
							}
							RectangleF rectangleF2;
							PdfMargins margins;
							this.ᜁ.ᜂ(rectangleF2.X, rectangleF2.Y, margins.Left, margins.Top, margins.Right, margins.Bottom);
							num2 = 29;
							continue;
						}
						case 9:
							this.ᜁ.ᜆ();
							num2 = 51;
							continue;
						case 10:
							if (pdfNewPage != null)
							{
								num2 = 60;
								continue;
							}
							goto IL_09EA;
						case 11:
						{
							PointF origin3 = A_0.Origin;
							num2 = 6;
							continue;
						}
						case 12:
							if (num3 >= 0f)
							{
								num2 = 47;
								continue;
							}
							goto IL_04FD;
						case 13:
							if (!string.IsNullOrEmpty(this.ᜈ))
							{
								num2 = 57;
								continue;
							}
							goto IL_05A0;
						case 14:
							goto IL_02BC;
						case 15:
							goto IL_02FA;
						case 16:
							goto IL_07A3;
						case 17:
							goto IL_02FA;
						case 18:
							num7 = 0f;
							goto IL_044A;
						case 19:
						{
							PdfSectionCollection pdfSectionCollection = pdfNewPage.Section.Parent;
							num2 = 49;
							continue;
						}
						case 20:
						{
							spr\u2077 spr_u;
							if (spr_u == null)
							{
								num2 = 21;
								continue;
							}
							num2 = 58;
							continue;
						}
						case 21:
							num2 = 48;
							continue;
						case 22:
							if (Math.Floor((double)Math.Abs(num5)) == Math.Floor((double)A_0.Size.Height))
							{
								num2 = 52;
								continue;
							}
							goto IL_0810;
						case 23:
							num2 = 33;
							continue;
						case 24:
							goto IL_08C5;
						case 25:
							if ((A_0.Dictionary.ᜈ(PdfNamedAction.b("\udf8c\ue08e\ue590\uf292\ue194\uf296", num)) as spr\u22BC).ᜂ() == 90f)
							{
								num2 = 0;
								continue;
							}
							num2 = 40;
							continue;
						case 26:
						{
							ᜀ = new PdfCanvas.ᜀ(this.Page.GetResources);
							spr\u2077 spr_u = A_0.Dictionary.ᜁ(PdfNamedAction.b("삌\uea8e\uf590朗\uf494햖\uf698\ue39a", num), PdfNamedAction.b("\udd8c\uee8e\ue390\uf692ﮔ\ue396", num)) as spr\u2077;
							num2 = 20;
							continue;
						}
						case 27:
							if ((A_0.Dictionary.ᜈ(PdfNamedAction.b("\udf8c\ue08e\ue590\uf292\ue194\uf296", num)) as spr\u22BC).ᜂ() == 270f)
							{
								goto IL_0236;
							}
							goto IL_02FA;
						case 28:
						{
							spr\u2077 spr_u;
							num8 = (spr_u.ᜂ(2) as spr\u22BC).ᜂ();
							goto IL_05FC;
						}
						case 29:
							goto IL_035E;
						case 30:
						{
							spr\u2077 spr_u;
							if (spr_u == null)
							{
								num2 = 23;
								continue;
							}
							num2 = 37;
							continue;
						}
						case 31:
							goto IL_019D;
						case 32:
							num2 = 12;
							continue;
						case 33:
							num9 = 0f;
							goto IL_0428;
						case 34:
							if (num4 >= 0f)
							{
								num2 = 53;
								continue;
							}
							goto IL_04FD;
						case 35:
							A_0.Canvas.TranslateTransform(A_0.Size.Width, 0f);
							A_0.Canvas.RotateTransform(-270f);
							num2 = 17;
							continue;
						case 36:
						{
							PointF origin;
							if (origin.X >= 0f)
							{
								num2 = 5;
								continue;
							}
							goto IL_09EA;
						}
						case 37:
						{
							spr\u2077 spr_u;
							num9 = (spr_u.ᜂ(1) as spr\u22BC).ᜂ();
							goto IL_0428;
						}
						case 38:
							if (origin4.X >= 0f)
							{
								num2 = 11;
								continue;
							}
							goto IL_0269;
						case 39:
						{
							spr\u2077 spr_u;
							if (spr_u == null)
							{
								num2 = 46;
								continue;
							}
							num2 = 63;
							continue;
						}
						case 40:
							if ((A_0.Dictionary.ᜈ(PdfNamedAction.b("\udf8c\ue08e\ue590\uf292\ue194\uf296", num)) as spr\u22BC).ᜂ() == 180f)
							{
								num2 = 42;
								continue;
							}
							num2 = 27;
							continue;
						case 41:
							num2 = 43;
							continue;
						case 42:
							A_0.Canvas.TranslateTransform(A_0.Size.Width, A_0.Size.Height);
							A_0.Canvas.RotateTransform(-180f);
							num2 = 15;
							continue;
						case 43:
							num8 = 0f;
							goto IL_05FC;
						case 44:
							if (num6 < 0f)
							{
								num2 = 67;
								continue;
							}
							goto IL_0810;
						case 45:
							if (this.ᜁ == null)
							{
								num2 = 26;
								continue;
							}
							goto IL_019D;
						case 46:
							num2 = 18;
							continue;
						case 47:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0236;
							}
							if (false)
							{
							}
							num2 = 44;
							continue;
						case 48:
							num10 = 0f;
							goto IL_086C;
						case 49:
						{
							PdfSectionCollection pdfSectionCollection;
							if (pdfSectionCollection != null)
							{
								num2 = 64;
								continue;
							}
							goto IL_02BC;
						}
						case 50:
							if (A_0.Dictionary.ᜆ(PdfNamedAction.b("\udf8c\ue08e\ue590\uf292\ue194\uf296", num)))
							{
								num2 = 4;
								continue;
							}
							goto IL_02FA;
						case 51:
							goto IL_0162;
						case 52:
							num2 = 2;
							continue;
						case 53:
							num2 = 65;
							continue;
						case 54:
							goto IL_05A0;
						case 55:
						{
							RectangleF rectangleF2;
							this.ᜁ.ᜁ(rectangleF2);
							num2 = 24;
							continue;
						}
						case 56:
							goto IL_02FA;
						case 57:
						{
							byte[] bytes = Encoding.ASCII.GetBytes(PdfNamedAction.b("ꊌ삎튐뎒몔", num) + this.LayerId + PdfNamedAction.b("권춎햐킒龔", num));
							this.ᜂ.ᜀ(bytes);
							num2 = 54;
							continue;
						}
						case 58:
						{
							spr\u2077 spr_u;
							num10 = (spr_u.ᜂ(0) as spr\u22BC).ᜂ();
							goto IL_086C;
						}
						case 59:
						{
							PointF origin2;
							if (origin2.Y >= 0f)
							{
								num2 = 55;
								continue;
							}
							goto IL_09EA;
						}
						case 60:
						{
							RectangleF rectangleF2 = pdfNewPage.Section.ᜀ(pdfNewPage, true);
							PdfMargins margins = pdfNewPage.Section.PageSettings.Margins;
							num2 = 8;
							continue;
						}
						case 61:
						{
							spr\u2077 spr_u;
							if (spr_u == null)
							{
								num2 = 41;
								continue;
							}
							num2 = 28;
							continue;
						}
						case 62:
							goto IL_07A3;
						case 63:
						{
							spr\u2077 spr_u;
							num7 = (spr_u.ᜂ(3) as spr\u22BC).ᜂ();
							goto IL_044A;
						}
						case 64:
						{
							PdfSectionCollection pdfSectionCollection;
							this.ᜁ.ColorSpace = pdfSectionCollection.Document.ColorSpace;
							this.Colorspace = pdfSectionCollection.Document.ColorSpace;
							num2 = 14;
							continue;
						}
						case 65:
							if (num5 >= 0f)
							{
								num2 = 32;
								continue;
							}
							goto IL_04FD;
						case 66:
							if (pdfNewPage != null)
							{
								num2 = 19;
								continue;
							}
							goto IL_02BC;
						case 67:
							goto IL_04FD;
						}
						break;
						IL_0162:
						num2 = 50;
						continue;
						IL_019D:
						this.ᜃ = this.ᜁ.Save();
						num2 = 13;
						continue;
						IL_0236:
						num2 = 35;
						continue;
						IL_0269:
						this.ᜁ.ᜀ(A_0);
						num2 = 3;
						continue;
						IL_02BC:
						this.ᜂ.ᜁ(new sprỨ(this.ᜀ));
						num2 = 31;
						continue;
						IL_02FA:
						num2 = 10;
						continue;
						IL_0428:
						num5 = num9;
						num2 = 61;
						continue;
						IL_044A:
						num6 = num7;
						num2 = 34;
						continue;
						IL_04FD:
						num2 = 22;
						continue;
						IL_05A0:
						origin4 = A_0.Origin;
						num2 = 38;
						continue;
						IL_05FC:
						num3 = num8;
						num2 = 39;
						continue;
						IL_07A3:
						num2 = 66;
						continue;
						IL_0810:
						this.ᜁ = new PdfCanvas(A_0.Size, ᜀ, this.ᜂ);
						num2 = 16;
						continue;
						IL_086C:
						num4 = num10;
						num2 = 30;
					}
				}
				IL_035E:
				IL_08C5:
				IL_09EA:
				this.ᜁ.ᜀ(this);
				this.ᜅ = false;
				return;
			}
		}

		/// <summary>
		/// Gets the wrapped element.
		/// </summary>
		// Token: 0x1700091F RID: 2335
		// (get) Token: 0x06006A8B RID: 27275 RVA: 0x005678AC File Offset: 0x005668AC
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
				return this.ᜂ;
			}
		}

		// Token: 0x06006A8C RID: 27276 RVA: 0x005678F0 File Offset: 0x005668F0
		private void ᜀ(object A_0, spr\u2353 A_1)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					this.Graphics.Restore(this.ᜃ);
					this.ᜃ = null;
					num = 2;
					continue;
				case 2:
					goto IL_0056;
				}
				if (this.ᜃ == null)
				{
					goto IL_007E;
				}
				num = 0;
			}
			IL_0056:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				break;
			}
			IL_007E:
			this.ᜅ = true;
		}

		// Token: 0x040054B8 RID: 21688
		private PdfPageBase ᜀ;

		// Token: 0x040054B9 RID: 21689
		private byte[] \u2460\u008C\u0088\u008B;

		// Token: 0x040054BA RID: 21690
		private PdfCanvas ᜁ;

		// Token: 0x040054BB RID: 21691
		private sprᩏ ᜂ;

		// Token: 0x040054BC RID: 21692
		private float[] \u2609\u0080\u0093\u007F;

		// Token: 0x040054BD RID: 21693
		private PdfGraphicsState ᜃ;

		// Token: 0x040054BE RID: 21694
		private bool ᜄ;

		// Token: 0x040054BF RID: 21695
		private bool ᜅ;

		// Token: 0x040054C0 RID: 21696
		private PdfColorSpace ᜆ;

		// Token: 0x040054C1 RID: 21697
		private string ᜇ;

		// Token: 0x040054C2 RID: 21698
		private string ᜈ;

		// Token: 0x040054C3 RID: 21699
		private bool ᜉ;

		// Token: 0x040054C4 RID: 21700
		private PdfPageLayerCollection ᜊ;

		// Token: 0x040054C5 RID: 21701
		internal bool ᜋ;
	}
}
