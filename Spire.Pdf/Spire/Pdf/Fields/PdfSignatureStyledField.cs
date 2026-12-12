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
	// Token: 0x02000099 RID: 153
	public abstract class PdfSignatureStyledField : PdfField
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="page">The page where the field should be placed.</param>
		/// <param name="name">The name.</param>
		// Token: 0x06000555 RID: 1365 RVA: 0x00093AE4 File Offset: 0x00092AE4
		public PdfSignatureStyledField(PdfPageBase page, string name)
			: base(page, name)
		{
			this.ᜁ(page, this.Widget);
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x00093B10 File Offset: 0x00092B10
		internal PdfSignatureStyledField()
		{
		}

		/// <summary>
		/// Gets or sets the bounds.
		/// </summary>
		/// <value>The bounds.</value>
		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000557 RID: 1367 RVA: 0x00093B2C File Offset: 0x00092B2C
		// (set) Token: 0x06000558 RID: 1368 RVA: 0x00093B80 File Offset: 0x00092B80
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
		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000559 RID: 1369 RVA: 0x00093BD4 File Offset: 0x00092BD4
		// (set) Token: 0x0600055A RID: 1370 RVA: 0x00093C1C File Offset: 0x00092C1C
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
		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600055B RID: 1371 RVA: 0x00093C64 File Offset: 0x00092C64
		// (set) Token: 0x0600055C RID: 1372 RVA: 0x00093CAC File Offset: 0x00092CAC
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
		// Token: 0x17000181 RID: 385
		// (get) Token: 0x0600055D RID: 1373 RVA: 0x00093CF4 File Offset: 0x00092CF4
		// (set) Token: 0x0600055E RID: 1374 RVA: 0x00093D40 File Offset: 0x00092D40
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
		// Token: 0x17000182 RID: 386
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x00093D94 File Offset: 0x00092D94
		// (set) Token: 0x06000560 RID: 1376 RVA: 0x00093DE0 File Offset: 0x00092DE0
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
		/// Gets or sets the width of the border.
		/// </summary>
		/// <value>The width of the border.</value>
		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000561 RID: 1377 RVA: 0x00093E34 File Offset: 0x00092E34
		// (set) Token: 0x06000562 RID: 1378 RVA: 0x00093E80 File Offset: 0x00092E80
		public float BorderWidth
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
				return this.ᜁ.ᜁ().ᜂ();
			}
			set
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_005D;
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
					case 1:
						return;
					case 2:
						this.ᜁ.ᜁ().ᜀ(value);
						this.ᜁ();
						num = 1;
						continue;
					}
					goto IL_004A;
					IL_005D:
					num = 2;
					continue;
					IL_004A:
					if (this.ᜁ.ᜁ().ᜂ() != value)
					{
						goto IL_005D;
					}
					break;
				}
			}
		}

		/// <summary>
		/// Gets or sets the highlighting mode.
		/// </summary>
		/// <value>The highlighting mode.</value>
		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000563 RID: 1379 RVA: 0x00093F18 File Offset: 0x00092F18
		// (set) Token: 0x06000564 RID: 1380 RVA: 0x00093F60 File Offset: 0x00092F60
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
		/// Gets the actions of the field.
		/// </summary>
		/// <value>The actions.</value>
		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x00093FA8 File Offset: 0x00092FA8
		public PdfFieldActions Actions
		{
			get
			{
				int num = 4;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						this.ᜂ = new PdfFieldActions(this.Widget.ᜃ());
						base.Dictionary.ᜀ(PdfNamedAction.b("쎁얃", num), this.ᜂ);
						num2 = 1;
						continue;
					case 1:
						goto IL_00A2;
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
							break;
						}
						break;
					}
					goto IL_004B;
					IL_005B:
					num2 = 0;
					continue;
					IL_004B:
					if (true)
					{
					}
					if (this.ᜂ == null)
					{
						goto IL_005B;
					}
					break;
				}
				IL_00A2:
				return this.ᜂ;
			}
		}

		/// <summary>
		/// Gets or sets the border style.
		/// </summary>
		/// <value>The border style.</value>
		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x00094060 File Offset: 0x00093060
		// (set) Token: 0x06000567 RID: 1383 RVA: 0x000940AC File Offset: 0x000930AC
		public PdfBorderStyle BorderStyle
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
				return this.Widget.ᜁ().ᜁ();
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
				this.Widget.ᜁ().ᜁ(value);
				this.ᜁ();
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether this  is visible.
		/// </summary>
		/// <value><c>true</c> if visible; otherwise, <c>false</c>.</value>
		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000568 RID: 1384 RVA: 0x00094100 File Offset: 0x00093100
		// (set) Token: 0x06000569 RID: 1385 RVA: 0x00094144 File Offset: 0x00093144
		public bool Visible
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
				return this.ᜇ;
			}
			set
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_006E;
					case 1:
						if (!value)
						{
							num = 4;
							continue;
						}
						goto IL_0092;
					case 3:
						num = 1;
						continue;
					case 4:
						goto IL_0053;
					}
					if (this.ᜇ == value)
					{
						break;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num = 3;
						continue;
					}
					IL_0053:
					this.ᜇ = value;
					this.ᜁ.Flags = PdfAnnotationFlags.Hidden;
					num = 0;
				}
				IL_006E:
				IL_0092:
				if (true)
				{
				}
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x0600056A RID: 1386 RVA: 0x000941EC File Offset: 0x000931EC
		internal PdfBrush ShadowBrush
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

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x0600056B RID: 1387 RVA: 0x00094230 File Offset: 0x00093230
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

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x0600056C RID: 1388 RVA: 0x00094274 File Offset: 0x00093274
		internal PdfTemplate AppearanceTemplate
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
				return this.ᜃ;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x0600056D RID: 1389 RVA: 0x000942B8 File Offset: 0x000932B8
		internal PdfBrush BackBrush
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
				return this.ᜄ;
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x0600056E RID: 1390 RVA: 0x000942FC File Offset: 0x000932FC
		internal PdfPen BorderPen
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

		// Token: 0x0600056F RID: 1391 RVA: 0x00094340 File Offset: 0x00093340
		internal override void Draw()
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
			this.ᜀ(this.Page, this.Widget);
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x00094390 File Offset: 0x00093390
		internal void ᜀ(PdfPageBase A_0, PdfAnnotation A_1)
		{
			int num = 19;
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
					int num2;
					spr\u1C3E spr_u1C3E;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_006E:
						if (pdfNewPage != null)
						{
							num2 = 2;
						}
						else
						{
							pdfPageWidget = A_0 as PdfPageWidget;
							spr_u1C3E = pdfPageWidget.Dictionary;
							spr_u = null;
							num2 = 1;
						}
						break;
					default:
						if (false)
						{
						}
						num2 = 4;
						break;
					}
					for (;;)
					{
						switch (num2)
						{
						case 0:
							spr_u = pdfPageWidget.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("킐ﶒﮔ\uf896\ued98\ue89a", num))) as spr\u2077;
							num2 = 5;
							continue;
						case 1:
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("킐ﶒﮔ\uf896\ued98\ue89a", num)))
							{
								num2 = 0;
								continue;
							}
							if (true)
							{
							}
							spr_u = new spr\u2077();
							num2 = 3;
							continue;
						case 2:
							goto IL_007A;
						case 3:
							goto IL_0116;
						case 4:
							goto IL_006E;
						case 5:
							goto IL_00AD;
						}
						break;
					}
				}
				IL_007A:
				pdfNewPage.Annotations.Remove(A_1);
				return;
				IL_00AD:
				IL_0116:
				A_1.Dictionary.ᜁ(PdfNamedAction.b("손", num), new spr\u1736(pdfPageWidget));
				spr_u.ᜂ(new spr\u1736(A_1));
				A_0.Dictionary.ᜁ(PdfNamedAction.b("킐ﶒﮔ\uf896\ued98\ue89a", num), spr_u);
				return;
			}
			}
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x000944FC File Offset: 0x000934FC
		internal void ᜁ(PdfPageBase A_0, PdfAnnotation A_1)
		{
			int num = 17;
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
					int num2;
					spr\u1C3E spr_u1C3E;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0076:
						if (pdfNewPage != null)
						{
							num2 = 1;
						}
						else
						{
							pdfPageWidget = A_0 as PdfPageWidget;
							spr_u1C3E = pdfPageWidget.Dictionary;
							spr_u = null;
							num2 = 2;
						}
						break;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 3;
						break;
					}
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0117;
						case 1:
							goto IL_0082;
						case 2:
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("캎ﾐﶒ杖\ue396\uea98", num)))
							{
								num2 = 4;
								continue;
							}
							spr_u = new spr\u2077();
							num2 = 0;
							continue;
						case 3:
							goto IL_0076;
						case 4:
							spr_u = pdfPageWidget.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("캎ﾐﶒ杖\ue396\uea98", num))) as spr\u2077;
							num2 = 5;
							continue;
						case 5:
							goto IL_00B5;
						}
						break;
					}
				}
				IL_0082:
				pdfNewPage.Annotations.Add(A_1);
				return;
				IL_00B5:
				IL_0117:
				A_1.Dictionary.ᜁ(PdfNamedAction.b("\udf8e", num), new spr\u1736(pdfPageWidget));
				spr_u.ᜃ(new spr\u1736(A_1));
				A_0.Dictionary.ᜁ(PdfNamedAction.b("캎ﾐﶒ杖\ue396\uea98", num), spr_u);
				return;
			}
			}
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x00094668 File Offset: 0x00093668
		internal void ᜁ(PdfPageBase A_0, RectangleF A_1)
		{
			for (;;)
			{
				IL_0000:
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
					{
						if (true)
						{
						}
						RectangleF rectangleF = A_1;
						PointF pointF = new PointF(rectangleF.X, A_0.Size.Height - (rectangleF.Bottom + rectangleF.Height));
						rectangleF = new RectangleF(pointF, rectangleF.Size);
						this.Widget.Rectangle = rectangleF;
						num = 0;
						continue;
					}
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0000;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					}
					if (!(A_0 is PdfPageWidget))
					{
						return;
					}
					num = 1;
				}
			}
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x00094728 File Offset: 0x00093728
		internal RectangleF ᜀ(PdfPageBase A_0, RectangleF A_1)
		{
			for (;;)
			{
				IL_0000:
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						PointF pointF = new PointF(A_1.X, A_0.Size.Height - (A_1.Bottom + A_1.Height));
						A_1 = new RectangleF(pointF, A_1.Size);
						if (true)
						{
						}
						num = 1;
						continue;
					}
					case 1:
						return A_1;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0000;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					}
					if (!(A_0 is PdfPageWidget))
					{
						return A_1;
					}
					num = 0;
				}
			}
			return A_1;
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x000947D8 File Offset: 0x000937D8
		protected override void Initialize()
		{
			int num = 8;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			base.Initialize();
			this.ᜁ = new spr\u2414();
			this.ᜁ.ᜀ(this);
			this.ᜁ();
			this.ᜀ();
			spr\u2077 spr_u = new spr\u2077();
			spr_u.ᜃ(new spr\u1736(this.ᜁ));
			base.Dictionary.ᜁ(PdfNamedAction.b("춅\ue187\uee89ﾋ", num), new spr\u2077(spr_u));
			this.Widget.ᜉ().ᜀ(PdfNamedAction.b("튅\ue187\ud889\ue38b", num));
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x0009489C File Offset: 0x0009389C
		private void ᜁ()
		{
			if (true)
			{
			}
			for (;;)
			{
				float num;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = this.ᜁ.ᜁ().ᜂ();
					this.ᜅ = new PdfPen(this.ᜁ.ᜂ().ᜃ(), num);
					num2 = 2;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						this.ᜅ.DashStyle = PdfDashStyle.Custom;
						this.ᜅ.DashPattern = new float[] { 3f / num };
						num2 = 0;
						continue;
					case 2:
						if (this.Widget.ᜁ().ᜁ() == PdfBorderStyle.Dashed)
						{
							num2 = 1;
							continue;
						}
						return;
					}
					break;
				}
			}
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x00094974 File Offset: 0x00093974
		private void ᜀ()
		{
			int num;
			PdfRGBColor pdfRGBColor;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				for (;;)
				{
					IL_0028:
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
						goto IL_00DB;
					case 2:
						pdfRGBColor.R = ((pdfRGBColor.R - 64 >= 0) ? (pdfRGBColor.R - 64) : 0);
						num = 0;
						continue;
					}
					goto IL_003A;
				}
				IL_00DB:
				pdfRGBColor.B = ((pdfRGBColor.B - 64 >= 0) ? (pdfRGBColor.B - 64) : 0);
				this.ᜆ = new PdfSolidBrush(pdfRGBColor);
				return;
			}
			if (false)
			{
			}
			IL_003A:
			this.ᜄ = new PdfSolidBrush(this.ᜁ.ᜂ().ᜁ());
			pdfRGBColor = new PdfRGBColor(this.ᜁ.ᜂ().ᜁ());
			num = 2;
			goto IL_0028;
		}

		// Token: 0x0400057F RID: 1407
		private new const byte ᜀ = 64;

		// Token: 0x04000580 RID: 1408
		private spr\u2414 ᜁ;

		// Token: 0x04000581 RID: 1409
		private int \u2460\u0097\u00A0\u009B;

		// Token: 0x04000582 RID: 1410
		private PdfFieldActions ᜂ;

		// Token: 0x04000583 RID: 1411
		private PdfTemplate ᜃ;

		// Token: 0x04000584 RID: 1412
		private PdfBrush ᜄ;

		// Token: 0x04000585 RID: 1413
		private bool \u25D9\u009E\u00AF\u0090;

		// Token: 0x04000586 RID: 1414
		private PdfPen ᜅ;

		// Token: 0x04000587 RID: 1415
		private byte \u25D9\u00AE\u007F\u0081;

		// Token: 0x04000588 RID: 1416
		private PdfBrush ᜆ;

		// Token: 0x04000589 RID: 1417
		private byte \u2593\u00A8\u0092\u00A2;

		// Token: 0x0400058A RID: 1418
		private bool ᜇ = true;
	}
}
