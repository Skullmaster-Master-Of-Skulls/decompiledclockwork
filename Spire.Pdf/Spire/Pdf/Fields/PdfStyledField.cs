using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Annotations;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Fields
{
	/// <summary>
	/// Represents form's field with style parameters.
	/// </summary>
	// Token: 0x02000091 RID: 145
	public abstract class PdfStyledField : PdfField
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="page">The page where the field should be placed.</param>
		/// <param name="name">The name.</param>
		// Token: 0x060004D1 RID: 1233 RVA: 0x0008FDEC File Offset: 0x0008EDEC
		public PdfStyledField(PdfPageBase page, string name)
			: base(page, name)
		{
			this.ᜁ(page, this.Widget);
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x0008FE18 File Offset: 0x0008EE18
		internal PdfStyledField()
		{
		}

		/// <summary>
		/// Gets or sets the bounds.
		/// </summary>
		/// <value>The bounds.</value>
		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060004D3 RID: 1235 RVA: 0x0008FE34 File Offset: 0x0008EE34
		// (set) Token: 0x060004D4 RID: 1236 RVA: 0x0008FE88 File Offset: 0x0008EE88
		public virtual RectangleF Bounds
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
				RectangleF rectangle = this.ᜁ.Rectangle;
				return this.ᜀ(this.Page, rectangle);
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
				this.ᜁ.Rectangle = value;
				this.ᜁ(this.Page, value);
			}
		}

		/// <summary>
		/// Gets or sets the location.
		/// </summary>
		/// <value>The location.</value>
		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060004D5 RID: 1237 RVA: 0x0008FEDC File Offset: 0x0008EEDC
		// (set) Token: 0x060004D6 RID: 1238 RVA: 0x0008FF24 File Offset: 0x0008EF24
		public PointF Location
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
				return this.ᜁ.Location;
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
				this.ᜁ.ᜀ(value);
			}
		}

		/// <summary>
		/// Gets or sets the size.
		/// </summary>
		/// <value>The size.</value>
		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x0008FF6C File Offset: 0x0008EF6C
		// (set) Token: 0x060004D8 RID: 1240 RVA: 0x0008FFB4 File Offset: 0x0008EFB4
		public SizeF Size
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
				return this.ᜁ.Size;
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
				this.ᜁ.ᜁ(value);
			}
		}

		/// <summary>
		/// Gets or sets the color of the border.
		/// </summary>
		/// <value>The color of the border.</value>
		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060004D9 RID: 1241 RVA: 0x0008FFFC File Offset: 0x0008EFFC
		// (set) Token: 0x060004DA RID: 1242 RVA: 0x00090048 File Offset: 0x0008F048
		public PdfRGBColor BorderColor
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
				return this.ᜁ.ᜂ().ᜃ();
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
				this.ᜁ.ᜂ().ᜁ(value);
				this.ᜁ();
			}
		}

		/// <summary>
		/// Gets or sets the color of the background.
		/// </summary>
		/// <value>The color of the background.</value>
		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060004DB RID: 1243 RVA: 0x0009009C File Offset: 0x0008F09C
		// (set) Token: 0x060004DC RID: 1244 RVA: 0x000900E8 File Offset: 0x0008F0E8
		public PdfRGBColor BackColor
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
				return this.ᜁ.ᜂ().ᜁ();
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
				this.ᜁ.ᜂ().ᜀ(value);
				this.ᜀ();
			}
		}

		/// <summary>
		/// Gets or sets the color of the text.
		/// </summary>
		/// <value>The color of the text.</value>
		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060004DD RID: 1245 RVA: 0x0009013C File Offset: 0x0008F13C
		// (set) Token: 0x060004DE RID: 1246 RVA: 0x00090188 File Offset: 0x0008F188
		public PdfRGBColor ForeColor
		{
			get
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
				return this.ᜁ.ᜉ().ᜂ();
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
				this.ᜁ.ᜉ().ᜀ(value);
				this.ᜆ = new PdfSolidBrush(value);
			}
		}

		/// <summary>
		/// Gets or sets the width of the border.
		/// </summary>
		/// <value>The width of the border.</value>
		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060004DF RID: 1247 RVA: 0x000901E0 File Offset: 0x0008F1E0
		// (set) Token: 0x060004E0 RID: 1248 RVA: 0x0009022C File Offset: 0x0008F22C
		public float BorderWidth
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
				return this.ᜁ.ᜁ().ᜂ();
			}
			set
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							break;
						}
						break;
					case 2:
						this.ᜁ.ᜁ().ᜀ(value);
						this.ᜁ();
						num = 0;
						continue;
					}
					if (this.ᜁ.ᜁ().ᜂ() == value)
					{
						break;
					}
					num = 2;
				}
			}
		}

		/// <summary>
		/// Gets or sets the highlighting mode.
		/// </summary>
		/// <value>The highlighting mode.</value>
		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060004E1 RID: 1249 RVA: 0x000902C4 File Offset: 0x0008F2C4
		// (set) Token: 0x060004E2 RID: 1250 RVA: 0x0009030C File Offset: 0x0008F30C
		public PdfHighlightMode HighlightMode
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
				return this.ᜁ.ᜊ();
			}
			set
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
				this.ᜁ.ᜁ(value);
			}
		}

		/// <summary>
		/// Gets or sets the font.
		/// </summary>
		/// <value>The font.</value>
		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060004E3 RID: 1251 RVA: 0x00090354 File Offset: 0x0008F354
		// (set) Token: 0x060004E4 RID: 1252 RVA: 0x00090398 File Offset: 0x0008F398
		public PdfFontBase Font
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
			set
			{
				int num = 17;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						this.ᜂ = value;
						this.DefineDefaultAppearance();
						num2 = 3;
						continue;
					case 1:
						if (this.ᜂ != value)
						{
							num2 = 0;
							continue;
						}
						goto IL_0092;
					case 3:
						goto IL_0092;
					case 4:
						goto IL_0042;
					}
					if (value == null)
					{
						num2 = 4;
						continue;
					}
					IL_0063:
					num2 = 1;
					continue;
					IL_0092:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0063;
					default:
						goto IL_00A8;
					}
				}
				IL_0042:
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("즎ﺐﶒ\ue194", num));
				IL_00A8:
				if (false)
				{
				}
			}
		}

		/// <summary>
		/// Gets or sets the text alignment.
		/// </summary>
		/// <value>The text alignment.</value>
		/// <remarks>This property is meaningful for fields containing variable text only.
		/// </remarks>
		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060004E5 RID: 1253 RVA: 0x00090454 File Offset: 0x0008F454
		// (set) Token: 0x060004E6 RID: 1254 RVA: 0x0009049C File Offset: 0x0008F49C
		public PdfTextAlignment TextAlignment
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
				return this.Widget.ᜄ();
			}
			set
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.Widget.ᜀ(value);
						this.ᜈ = new PdfStringFormat(value, PdfVerticalAlignment.Middle);
						num = 2;
						continue;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							break;
						}
						break;
					case 2:
						return;
					}
					if (this.Widget.ᜄ() == value)
					{
						break;
					}
					num = 0;
				}
			}
		}

		/// <summary>
		/// Gets the actions of the field.
		/// </summary>
		/// <value>The actions.</value>
		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060004E7 RID: 1255 RVA: 0x00090530 File Offset: 0x0008F530
		public PdfFieldActions Actions
		{
			get
			{
				int num = 15;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0098;
					case 1:
						this.ᜃ = new PdfFieldActions(this.Widget.ᜃ());
						base.Dictionary.ᜀ(PdfNamedAction.b("첌캎", num), this.ᜃ);
						num2 = 0;
						continue;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009A;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					}
					if (this.ᜃ != null)
					{
						break;
					}
					if (true)
					{
					}
					num2 = 1;
				}
				IL_0098:
				IL_009A:
				return this.ᜃ;
			}
		}

		/// <summary>
		/// Gets or sets the border style.
		/// </summary>
		/// <value>The border style.</value>
		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060004E8 RID: 1256 RVA: 0x000905E8 File Offset: 0x0008F5E8
		// (set) Token: 0x060004E9 RID: 1257 RVA: 0x00090634 File Offset: 0x0008F634
		public PdfBorderStyle BorderStyle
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
				return this.Widget.ᜁ().ᜁ();
			}
			set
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
				this.Widget.ᜁ().ᜁ(value);
				this.ᜁ();
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether this  is visible.
		/// </summary>
		/// <value><c>true</c> if visible; otherwise, <c>false</c>.</value>
		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060004EA RID: 1258 RVA: 0x00090688 File Offset: 0x0008F688
		// (set) Token: 0x060004EB RID: 1259 RVA: 0x000906CC File Offset: 0x0008F6CC
		public bool Visible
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
				return this.ᜊ;
			}
			set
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
						goto IL_0052;
					case 2:
						this.ᜊ = value;
						this.ᜁ.Flags = PdfAnnotationFlags.Hidden;
						num = 1;
						continue;
					case 4:
						if (!value)
						{
							num = 2;
							continue;
						}
						goto IL_0073;
					}
					if (this.ᜊ == value)
					{
						break;
					}
					num = 0;
				}
				IL_0052:
				IL_0073:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0052;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					return;
				}
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060004EC RID: 1260 RVA: 0x00090770 File Offset: 0x0008F770
		internal PdfBrush ShadowBrush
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
				return this.ᜉ;
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060004ED RID: 1261 RVA: 0x000907B4 File Offset: 0x0008F7B4
		internal spr\u2414 Widget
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

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x000907F8 File Offset: 0x0008F7F8
		internal PdfTemplate AppearanceTemplate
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

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060004EF RID: 1263 RVA: 0x0009083C File Offset: 0x0008F83C
		internal PdfBrush BackBrush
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
				return this.ᜅ;
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x00090880 File Offset: 0x0008F880
		internal PdfPen BorderPen
		{
			get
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
				return this.ᜇ;
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060004F1 RID: 1265 RVA: 0x000908C4 File Offset: 0x0008F8C4
		internal PdfBrush ForeBrush
		{
			get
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
				return this.ᜆ;
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x00090908 File Offset: 0x0008F908
		internal PdfStringFormat StringFormat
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
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x0009094C File Offset: 0x0008F94C
		internal override void Draw()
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
			this.ᜀ(this.Page, this.Widget);
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x0009099C File Offset: 0x0008F99C
		internal void ᜀ(PdfPageBase A_0, PdfAnnotation A_1)
		{
			int num = 15;
			switch (0)
			{
			default:
			{
				PdfNewPage pdfNewPage;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					IL_005B:
					int num2 = 4;
					PdfPageWidget pdfPageWidget;
					spr\u2077 spr_u;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00AB;
						case 1:
						{
							if (true)
							{
							}
							spr\u1C3E spr_u1C3E;
							spr_u = pdfPageWidget.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("첌\ue18eﾐﲒ\ue194\ue496", num))) as spr\u2077;
							num2 = 0;
							continue;
						}
						case 2:
						{
							spr\u1C3E spr_u1C3E;
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("첌\ue18eﾐﲒ\ue194\ue496", num)))
							{
								num2 = 1;
								continue;
							}
							spr_u = new spr\u2077();
							num2 = 5;
							continue;
						}
						case 3:
							goto IL_0070;
						case 4:
						{
							if (pdfNewPage != null)
							{
								num2 = 3;
								continue;
							}
							pdfPageWidget = A_0 as PdfPageWidget;
							spr\u1C3E spr_u1C3E = pdfPageWidget.Dictionary;
							spr_u = null;
							num2 = 2;
							continue;
						}
						case 5:
							goto IL_0119;
						}
						goto IL_0054;
					}
					IL_0070:
					pdfNewPage.Annotations.Remove(A_1);
					return;
					IL_00AB:
					IL_0119:
					A_1.Dictionary.ᜁ(PdfNamedAction.b("\udd8c", num), new spr\u1736(pdfPageWidget));
					spr_u.ᜂ(new spr\u1736(A_1));
					A_0.Dictionary.ᜁ(PdfNamedAction.b("첌\ue18eﾐﲒ\ue194\ue496", num), spr_u);
					return;
				}
				default:
					if (false)
					{
					}
					break;
				}
				IL_0054:
				pdfNewPage = A_0 as PdfNewPage;
				goto IL_005B;
			}
			}
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x00090B0C File Offset: 0x0008FB0C
		internal void ᜁ(PdfPageBase A_0, PdfAnnotation A_1)
		{
			int num = 14;
			switch (0)
			{
			default:
			{
				PdfNewPage pdfNewPage;
				PdfPageWidget pdfPageWidget;
				spr\u2077 spr_u;
				for (;;)
				{
					pdfNewPage = A_0 as PdfNewPage;
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							if (pdfNewPage != null)
							{
								goto IL_004B;
							}
							pdfPageWidget = A_0 as PdfPageWidget;
							spr\u1C3E spr_u1C3E = pdfPageWidget.Dictionary;
							spr_u = null;
							if (true)
							{
							}
							num2 = 2;
							continue;
						}
						case 1:
						{
							spr\u1C3E spr_u1C3E;
							spr_u = pdfPageWidget.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("춋\ue08dﺏ\ufd91\ue093\ue595", num))) as spr\u2077;
							num2 = 4;
							continue;
						}
						case 2:
						{
							spr\u1C3E spr_u1C3E;
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("춋\ue08dﺏ\ufd91\ue093\ue595", num)))
							{
								num2 = 1;
								continue;
							}
							spr_u = new spr\u2077();
							num2 = 5;
							continue;
						}
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_004B;
							default:
								goto IL_00E7;
							}
							break;
						case 4:
							goto IL_0084;
						case 5:
							goto IL_010D;
						}
						break;
						IL_004B:
						num2 = 3;
					}
				}
				IL_0084:
				goto IL_010F;
				IL_00E7:
				if (false)
				{
				}
				pdfNewPage.Annotations.Add(A_1);
				return;
				IL_010D:
				IL_010F:
				A_1.Dictionary.ᜁ(PdfNamedAction.b("\udc8b", num), new spr\u1736(pdfPageWidget));
				spr_u.ᜃ(new spr\u1736(A_1));
				A_0.Dictionary.ᜁ(PdfNamedAction.b("춋\ue08dﺏ\ufd91\ue093\ue595", num), spr_u);
				return;
			}
			}
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x00090C78 File Offset: 0x0008FC78
		internal void ᜁ(PdfPageBase A_0, RectangleF A_1)
		{
			int num = 2;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					return;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
					{
						if (false)
						{
						}
						RectangleF rectangleF = A_1;
						PointF pointF = new PointF(rectangleF.X, A_0.Size.Height - (rectangleF.Bottom + rectangleF.Height));
						rectangleF = new RectangleF(pointF, rectangleF.Size);
						this.Widget.Rectangle = rectangleF;
						num = 0;
						continue;
					}
					}
					break;
				}
				if (!(A_0 is PdfPageWidget))
				{
					break;
				}
				num = 1;
			}
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x00090D3C File Offset: 0x0008FD3C
		internal RectangleF ᜀ(PdfPageBase A_0, RectangleF A_1)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return A_1;
				case 1:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
					{
						if (false)
						{
						}
						PointF pointF = new PointF(A_1.X, A_0.Size.Height - (A_1.Bottom + A_1.Height));
						A_1 = new RectangleF(pointF, A_1.Size);
						num = 0;
						continue;
					}
					}
					break;
				}
				if (!(A_0 is PdfPageWidget))
				{
					break;
				}
				num = 1;
			}
			return A_1;
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x00090DF4 File Offset: 0x0008FDF4
		protected PdfFontBase GetFont()
		{
			if (true)
			{
			}
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0077;
				case 2:
					goto IL_0068;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				}
				if (this.ᜂ != null)
				{
					num = 3;
				}
				else
				{
					num = 2;
				}
			}
			IL_0068:
			return PdfNewDocument.DefaultFont;
			IL_0077:
			return this.ᜂ;
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x00090E84 File Offset: 0x0008FE84
		protected override void Initialize()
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
			base.Initialize();
			this.ᜁ = new spr\u2414();
			this.ᜁ.ᜀ(this);
			this.ᜆ = new PdfSolidBrush(this.ᜁ.ᜉ().ᜂ());
			this.ᜈ = new PdfStringFormat(this.Widget.ᜄ(), PdfVerticalAlignment.Middle);
			this.ᜁ();
			this.ᜀ();
			spr\u2077 spr_u = new spr\u2077();
			spr_u.ᜃ(new spr\u1736(this.ᜁ));
			base.Dictionary.ᜁ(PdfNamedAction.b("삊\ue48c\ueb8e\ue290", num), new spr\u2077(spr_u));
			this.Widget.ᜉ().ᜀ(PdfNamedAction.b("\udf8a\ue48c\udd8eﺐ", num));
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x00090F78 File Offset: 0x0008FF78
		protected override void DefineDefaultAppearance()
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜂ != null)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
				{
					if (true)
					{
					}
					spr\u2017 spr_u = this.Form.Resources.ᜀ(this.ᜂ);
					this.ᜁ.ᜉ().ᜀ(spr_u.ᜅ());
					this.ᜁ.ᜉ().ᜀ(this.ᜂ.Size);
					num = 4;
					continue;
				}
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
						num = 0;
						continue;
					}
					break;
				case 4:
					return;
				}
				if (this.Form == null)
				{
					break;
				}
				num = 3;
			}
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x00091064 File Offset: 0x00090064
		private void ᜁ()
		{
			for (;;)
			{
				if (true)
				{
				}
				float num = this.ᜁ.ᜁ().ᜂ();
				this.ᜇ = new PdfPen(this.ᜁ.ᜂ().ᜃ(), num);
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						goto IL_005B;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_005B;
						default:
							if (false)
							{
							}
							this.ᜇ.DashStyle = PdfDashStyle.Custom;
							this.ᜇ.DashPattern = new float[] { 3f / num };
							num2 = 0;
							continue;
						}
						break;
					}
					break;
					IL_005B:
					if (this.Widget.ᜁ().ᜁ() != PdfBorderStyle.Dashed)
					{
						return;
					}
					num2 = 2;
				}
			}
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x0009113C File Offset: 0x0009013C
		private void ᜀ()
		{
			PdfRGBColor pdfRGBColor;
			for (;;)
			{
				this.ᜅ = new PdfSolidBrush(this.ᜁ.ᜂ().ᜁ());
				pdfRGBColor = new PdfRGBColor(this.ᜁ.ᜂ().ᜁ());
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						pdfRGBColor.G = ((pdfRGBColor.G - 64 >= 0) ? (pdfRGBColor.G - 64) : 0);
						if (true)
						{
						}
						num = 1;
						continue;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_004E;
						default:
							goto IL_00D5;
						}
						break;
					case 2:
						goto IL_004E;
					}
					break;
					IL_004E:
					pdfRGBColor.R = ((pdfRGBColor.R - 64 >= 0) ? (pdfRGBColor.R - 64) : 0);
					num = 0;
				}
			}
			IL_00D5:
			if (false)
			{
			}
			pdfRGBColor.B = ((pdfRGBColor.B - 64 >= 0) ? (pdfRGBColor.B - 64) : 0);
			this.ᜉ = new PdfSolidBrush(pdfRGBColor);
		}

		// Token: 0x04000549 RID: 1353
		private new const byte ᜀ = 64;

		// Token: 0x0400054A RID: 1354
		private spr\u2414 ᜁ;

		// Token: 0x0400054B RID: 1355
		private PdfFontBase ᜂ;

		// Token: 0x0400054C RID: 1356
		private PdfFieldActions ᜃ;

		// Token: 0x0400054D RID: 1357
		private PdfTemplate ᜄ;

		// Token: 0x0400054E RID: 1358
		private PdfBrush ᜅ;

		// Token: 0x0400054F RID: 1359
		private PdfBrush ᜆ;

		// Token: 0x04000550 RID: 1360
		private PdfPen ᜇ;

		// Token: 0x04000551 RID: 1361
		private bool \u2460\u009B\u009F\u00A7;

		// Token: 0x04000552 RID: 1362
		private PdfStringFormat ᜈ;

		// Token: 0x04000553 RID: 1363
		private PdfBrush ᜉ;

		// Token: 0x04000554 RID: 1364
		private bool ᜊ = true;
	}
}
