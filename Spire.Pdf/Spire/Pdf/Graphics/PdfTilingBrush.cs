using System;
using System.Drawing;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Implements a colored tiling brush.
	/// </summary>
	// Token: 0x02000F26 RID: 3878
	public sealed class PdfTilingBrush : PdfBrush, sprℓ
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="rectangle">The boundaries of the smallest brush cell.</param>
		// Token: 0x06007342 RID: 29506 RVA: 0x005D708C File Offset: 0x005D608C
		public PdfTilingBrush(RectangleF rectangle)
		{
			int num = 19;
			base..ctor();
			this.ᜂ = new sprᩏ();
			this.ᜃ = new spr\u25C9();
			this.ᜂ.ᜀ(PdfNamedAction.b("쎐\uf692\ue694\uf896\uec98\ue99aﺜ爵튠", num), this.ᜃ);
			this.ᜀ(rectangle);
			this.ᜁ();
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="rectangle">The boundaries of the smallest brush cell.</param>
		/// <param name="page">The Current Page Object.</param>
		// Token: 0x06007343 RID: 29507 RVA: 0x005D70EC File Offset: 0x005D60EC
		public PdfTilingBrush(RectangleF rectangle, PdfNewPage page)
		{
			int num = 1;
			base..ctor();
			this.ᜂ = new sprᩏ();
			this.ᜃ = new spr\u25C9();
			this.ᜂ.ᜀ(PdfNamedAction.b("\u2d7e\ue480\uf082\uea84\uf286ﮈ\ue88a\ue88cﲎ", num), this.ᜃ);
			this.ᜀ(rectangle);
			this.ᜁ();
			this.Graphics.ColorSpace = page.Document.ColorSpace;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="size">The size of the smallest brush cell.</param>
		// Token: 0x06007344 RID: 29508 RVA: 0x005D7160 File Offset: 0x005D6160
		public PdfTilingBrush(SizeF size)
			: this(new RectangleF(PointF.Empty, size))
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="size">The size of the smallest brush cell.</param>
		/// <param name="page">The Current Page Object.</param>
		// Token: 0x06007345 RID: 29509 RVA: 0x005D7180 File Offset: 0x005D6180
		public PdfTilingBrush(SizeF size, PdfNewPage page)
			: this(new RectangleF(PointF.Empty, size), page)
		{
		}

		// Token: 0x06007346 RID: 29510 RVA: 0x005D71A0 File Offset: 0x005D61A0
		private void ᜁ()
		{
			int num = 12;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜂ.ᜀ(PdfNamedAction.b("\uda89\ued8b揄\ue48f\uf791\ue693\uf895첗\ue399\uec9bﮝ", num), new spr\u22BC(1));
			this.ᜂ.ᜀ(PdfNamedAction.b("\uda89\ued8b\ue78dﺏ\ue691삓\uef95\ue897ﾙ", num), new spr\u22BC(1));
			this.ᜂ.ᜀ(PdfNamedAction.b("\ude89\ue58b\ue28d憐ﲑ\uf393슕\ue197\uea99鍊", num), new spr\u22BC(1));
			this.ᜂ.ᜀ(PdfNamedAction.b("튉\udf8b揄\uf58f\ue291", num), new spr\u22BC(this.ᜀ.Right - this.ᜀ.Left));
			this.ᜂ.ᜀ(PdfNamedAction.b("펉\udf8b揄\uf58f\ue291", num), new spr\u22BC(this.ᜀ.Bottom - this.ᜀ.Top));
		}

		// Token: 0x06007347 RID: 29511 RVA: 0x005D72AC File Offset: 0x005D62AC
		private void ᜀ(RectangleF A_0)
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
			this.ᜀ = A_0;
			this.ᜂ.ᜀ(PdfNamedAction.b("즊쾌\ue08e\ue990", num), spr\u2077.ᜀ(this.ᜀ));
		}

		/// <summary>
		/// Gets the boundary box of the smallest brush cell.
		/// </summary>
		// Token: 0x17000C02 RID: 3074
		// (get) Token: 0x06007348 RID: 29512 RVA: 0x005D731C File Offset: 0x005D631C
		public RectangleF Rectangle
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

		/// <summary>
		/// Gets the size of the smallest brush cell.
		/// </summary>
		// Token: 0x17000C03 RID: 3075
		// (get) Token: 0x06007349 RID: 29513 RVA: 0x005D7360 File Offset: 0x005D6360
		public SizeF Size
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
				return this.ᜀ.Size;
			}
		}

		/// <summary>
		/// Gets Graphics context of the brush.
		/// </summary>
		// Token: 0x17000C04 RID: 3076
		// (get) Token: 0x0600734A RID: 29514 RVA: 0x005D73A8 File Offset: 0x005D63A8
		public PdfCanvas Graphics
		{
			get
			{
				int num = 0;
				for (;;)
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
						switch (num)
						{
						case 1:
							if (true)
							{
							}
							goto IL_0052;
						case 2:
							goto IL_0088;
						}
						if (this.ᜁ == null)
						{
							num = 1;
							continue;
						}
						goto IL_008A;
					}
					IL_0052:
					this.ᜁ = new PdfCanvas(this.Size, new PdfCanvas.ᜀ(this.ᜀ), this.ᜂ);
					this.ᜁ.ᜆ();
					num = 2;
				}
				IL_0088:
				IL_008A:
				return this.ᜁ;
			}
		}

		// Token: 0x17000C05 RID: 3077
		// (get) Token: 0x0600734B RID: 29515 RVA: 0x005D7450 File Offset: 0x005D6450
		internal spr\u25C9 Resources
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

		// Token: 0x17000C06 RID: 3078
		// (get) Token: 0x0600734C RID: 29516 RVA: 0x005D7494 File Offset: 0x005D6494
		// (set) Token: 0x0600734D RID: 29517 RVA: 0x005D74D8 File Offset: 0x005D64D8
		internal bool Stroking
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
				this.ᜄ = value;
			}
		}

		// Token: 0x0600734E RID: 29518 RVA: 0x005D751C File Offset: 0x005D651C
		private spr\u25C9 ᜀ()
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
			return this.Resources;
		}

		/// <summary>
		/// Creates a new copy of a brush.
		/// </summary>
		/// <returns>A new instance of the Brush class.</returns>
		// Token: 0x0600734F RID: 29519 RVA: 0x005D7560 File Offset: 0x005D6560
		public override PdfBrush Clone()
		{
			int num = 7;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			PdfTilingBrush pdfTilingBrush = new PdfTilingBrush(this.Rectangle);
			pdfTilingBrush.ᜂ.ᜁ(this.ᜂ.ᜃ());
			pdfTilingBrush.ᜃ = new spr\u25C9(this.ᜃ);
			pdfTilingBrush.ᜂ.ᜀ(PdfNamedAction.b("힄\ue286愈\ue48a\uf88cﶎ\uf290\uf692\ue694", num), pdfTilingBrush.ᜃ);
			return pdfTilingBrush;
		}

		// Token: 0x06007350 RID: 29520 RVA: 0x005D75F8 File Offset: 0x005D65F8
		internal override bool MonitorChanges(PdfBrush brush, sprℂ streamWriter, PdfCanvas.ᜀ getResources, bool saveChanges, PdfColorSpace currentColorSpace)
		{
			int num = 0;
			bool flag;
			for (;;)
			{
				IL_0041:
				flag = false;
				int num2 = 0;
				for (;;)
				{
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return flag;
					default:
						if (false)
						{
						}
						switch (num2)
						{
						case 0:
							if (brush != this)
							{
								num2 = 2;
								continue;
							}
							return flag;
						case 1:
							return flag;
						case 2:
						{
							streamWriter.ᜃ(PdfNamedAction.b("\u2e7d\ue17f\uf681\uf083\ue385慎\ue489", num), this.ᜄ);
							spr\u2017 spr_u = getResources().ᜀ(this);
							streamWriter.ᜀ(null, spr_u, this.ᜄ);
							flag = true;
							num2 = 1;
							continue;
						}
						}
						goto IL_0041;
					}
				}
			}
			return flag;
		}

		// Token: 0x06007351 RID: 29521 RVA: 0x005D76B0 File Offset: 0x005D66B0
		internal override bool MonitorChanges(PdfBrush brush, sprℂ streamWriter, PdfCanvas.ᜀ getResources, bool saveChanges, PdfColorSpace currentColorSpace, bool check)
		{
			int num = 12;
			bool flag;
			for (;;)
			{
				IL_0039:
				if (true)
				{
				}
				flag = false;
				int num2 = 1;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return flag;
					default:
						if (false)
						{
						}
						switch (num2)
						{
						case 0:
						{
							streamWriter.ᜃ(PdfNamedAction.b("\uda89\ued8b揄\ue48f\uf791\ue693\uf895", num), this.ᜄ);
							spr\u2017 spr_u = getResources().ᜀ(this);
							streamWriter.ᜀ(null, spr_u, this.ᜄ);
							flag = true;
							num2 = 2;
							continue;
						}
						case 1:
							if (brush != this)
							{
								num2 = 0;
								continue;
							}
							return flag;
						case 2:
							return flag;
						}
						goto IL_0039;
					}
				}
			}
			return flag;
		}

		// Token: 0x06007352 RID: 29522 RVA: 0x005D7768 File Offset: 0x005D6768
		internal override bool MonitorChanges(PdfBrush brush, sprℂ streamWriter, PdfCanvas.ᜀ getResources, bool saveChanges, PdfColorSpace currentColorSpace, bool check, bool iccbased)
		{
			int num = 1;
			bool flag;
			for (;;)
			{
				IL_0041:
				flag = false;
				int num2 = 1;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return flag;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						switch (num2)
						{
						case 0:
						{
							streamWriter.ᜃ(PdfNamedAction.b("⽾\ue080\uf782\uf184\ue286ﮈ\ue58a", num), this.ᜄ);
							spr\u2017 spr_u = getResources().ᜀ(this);
							streamWriter.ᜀ(null, spr_u, this.ᜄ);
							flag = true;
							num2 = 2;
							continue;
						}
						case 1:
							if (brush != this)
							{
								num2 = 0;
								continue;
							}
							return flag;
						case 2:
							return flag;
						}
						goto IL_0041;
					}
				}
			}
			return flag;
		}

		// Token: 0x06007353 RID: 29523 RVA: 0x005D7820 File Offset: 0x005D6820
		internal override bool MonitorChanges(PdfBrush brush, sprℂ streamWriter, PdfCanvas.ᜀ getResources, bool saveChanges, PdfColorSpace currentColorSpace, bool check, bool iccbased, bool indexed)
		{
			int num = 10;
			bool flag;
			for (;;)
			{
				IL_0041:
				flag = false;
				int num2 = 2;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return flag;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						switch (num2)
						{
						case 0:
						{
							streamWriter.ᜃ(PdfNamedAction.b("\ud887\ueb89\uf88b揄\uf58f\ue091望", num), this.ᜄ);
							spr\u2017 spr_u = getResources().ᜀ(this);
							streamWriter.ᜀ(null, spr_u, this.ᜄ);
							flag = true;
							num2 = 1;
							continue;
						}
						case 1:
							return flag;
						case 2:
							if (brush != this)
							{
								num2 = 0;
								continue;
							}
							return flag;
						}
						goto IL_0041;
					}
				}
			}
			return flag;
		}

		// Token: 0x06007354 RID: 29524 RVA: 0x005D78D8 File Offset: 0x005D68D8
		internal override void ResetChanges(sprℂ streamWriter)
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
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		// Token: 0x17000C07 RID: 3079
		// (get) Token: 0x06007355 RID: 29525 RVA: 0x005D7914 File Offset: 0x005D6914
		spr\u23E2 sprℓ.Element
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
				return this.ᜂ;
			}
		}

		// Token: 0x04005EEB RID: 24299
		private RectangleF ᜀ;

		// Token: 0x04005EEC RID: 24300
		private PdfCanvas ᜁ;

		// Token: 0x04005EED RID: 24301
		private sprᩏ ᜂ;

		// Token: 0x04005EEE RID: 24302
		private int[] \u2609\u0084\u0083\u009C;

		// Token: 0x04005EEF RID: 24303
		private spr\u25C9 ᜃ;

		// Token: 0x04005EF0 RID: 24304
		private bool ᜄ;
	}
}
