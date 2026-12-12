using System;
using System.Drawing;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General
{
	/// <summary>
	/// Represents an anchor in the document where bookmarks or annotations can direct when clicked.
	/// </summary>
	// Token: 0x02000E7C RID: 3708
	public class PdfDestination : sprℓ
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="page">The page.</param>
		// Token: 0x06006D5D RID: 27997 RVA: 0x0058DD78 File Offset: 0x0058CD78
		public PdfDestination(PdfPageBase page)
		{
			int num = 3;
			this.ᜂ = PointF.Empty;
			this.ᜄ = new spr\u2077();
			this.ᜅ = true;
			base..ctor();
			if (page == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uf180\ue282\ue284\ue286", num));
			}
			PdfPageRotateAngle pdfPageRotateAngle = PdfPageRotateAngle.RotateAngle0;
			if (page.Rotation != PdfPageRotateAngle.RotateAngle0 && page.Rotation != PdfPageRotateAngle.RotateAngle90)
			{
				pdfPageRotateAngle = page.Rotation;
			}
			if (page != null)
			{
				PdfNewPage pdfNewPage = page as PdfNewPage;
				if (pdfNewPage != null)
				{
					PdfPageRotateAngle rotate = pdfNewPage.Section.PageSettings.Rotate;
					if (rotate != PdfPageRotateAngle.RotateAngle0 && rotate != PdfPageRotateAngle.RotateAngle90 && rotate != pdfPageRotateAngle)
					{
						pdfPageRotateAngle = rotate;
					}
				}
			}
			if (pdfPageRotateAngle != PdfPageRotateAngle.RotateAngle0 && pdfPageRotateAngle != PdfPageRotateAngle.RotateAngle90)
			{
				this.ᜂ = new PointF(page.Size.Width, page.Size.Height);
			}
			this.ᜃ = page;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="page">The page.</param>
		/// <param name="location">The location.</param>
		// Token: 0x06006D5E RID: 27998 RVA: 0x0058DE60 File Offset: 0x0058CE60
		public PdfDestination(PdfPageBase page, PointF location)
		{
			int num = 10;
			this..ctor(page);
			if (page == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uf887\ueb89\ueb8b\ueb8d", num));
			}
			this.ᜂ = location;
		}

		/// <summary>
		/// Gets or sets zoom factor.
		/// </summary>
		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x06006D5F RID: 27999 RVA: 0x0058DEA0 File Offset: 0x0058CEA0
		// (set) Token: 0x06006D60 RID: 28000 RVA: 0x0058DEE4 File Offset: 0x0058CEE4
		public float Zoom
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
			set
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜁ = value;
						this.ᜁ();
						num = 1;
						continue;
					case 1:
						return;
					}
					if (true)
					{
					}
					if (this.ᜁ == value)
					{
						break;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						num = 0;
						break;
					}
				}
			}
		}

		/// <summary>
		/// Gets or sets a page where the destination is situated.
		/// </summary>
		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x06006D61 RID: 28001 RVA: 0x0058DF68 File Offset: 0x0058CF68
		// (set) Token: 0x06006D62 RID: 28002 RVA: 0x0058DFAC File Offset: 0x0058CFAC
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
				return this.ᜃ;
			}
			set
			{
				int num = 15;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (false)
					{
					}
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 1:
							if (true)
							{
							}
							this.ᜃ = value;
							this.ᜁ();
							num2 = 4;
							continue;
						case 2:
							goto IL_0054;
						case 3:
							if (this.ᜃ != value)
							{
								num2 = 1;
								continue;
							}
							return;
						case 4:
							return;
						}
						if (value == null)
						{
							num2 = 2;
						}
						else
						{
							num2 = 3;
						}
					}
					return;
				}
				}
				IL_0054:
				throw new ArgumentNullException(PdfNamedAction.b("\udd8c\uee8e\uf690\uf692", num));
			}
		}

		/// <summary>
		/// Gets or sets mode of the destination.
		/// </summary>
		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x06006D63 RID: 28003 RVA: 0x0058E068 File Offset: 0x0058D068
		// (set) Token: 0x06006D64 RID: 28004 RVA: 0x0058E0AC File Offset: 0x0058D0AC
		public PdfDestinationMode Mode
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
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜀ = value;
						this.ᜁ();
						num = 2;
						continue;
					case 2:
						return;
					}
					if (true)
					{
					}
					if (this.ᜀ == value)
					{
						break;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						num = 0;
						break;
					}
				}
			}
		}

		/// <summary>
		/// Gets or sets a location of the destination.
		/// </summary>
		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x06006D65 RID: 28005 RVA: 0x0058E130 File Offset: 0x0058D130
		// (set) Token: 0x06006D66 RID: 28006 RVA: 0x0058E174 File Offset: 0x0058D174
		public PointF Location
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
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						this.ᜂ = value;
						this.ᜁ();
						num = 0;
						continue;
					}
					if (!(this.ᜂ != value))
					{
						break;
					}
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
						num = 1;
						break;
					}
				}
			}
		}

		/// <summary>
		/// Gets a value indicating whether this instance is valid.
		/// </summary>
		/// <value><c>true</c> if this instance is valid; otherwise, <c>false</c>.</value>
		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x06006D67 RID: 28007 RVA: 0x0058E1FC File Offset: 0x0058D1FC
		public bool IsValid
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

		// Token: 0x06006D68 RID: 28008 RVA: 0x0058E240 File Offset: 0x0058D240
		internal void ᜀ(bool A_0)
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
			this.ᜅ = A_0;
		}

		// Token: 0x06006D69 RID: 28009 RVA: 0x0058E284 File Offset: 0x0058D284
		private PointF ᜀ(PdfNewPage A_0, PointF A_1)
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
			PdfSection section = A_0.Section;
			return section.ᜀ(A_0, A_1);
		}

		// Token: 0x06006D6A RID: 28010 RVA: 0x0058E2D0 File Offset: 0x0058D2D0
		private void ᜁ()
		{
			int num = 17;
			switch (0)
			{
			default:
			{
				PointF pointF;
				for (;;)
				{
					for (;;)
					{
						this.ᜄ.ᜆ();
						this.ᜄ.ᜃ(new spr\u1736(this.ᜃ));
						PdfDestinationMode pdfDestinationMode = this.ᜀ;
						int num2 = 4;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_00FF;
							case 1:
								goto IL_00E3;
							case 2:
							{
								PdfNewPage pdfNewPage;
								if (pdfNewPage != null)
								{
									num2 = 5;
									continue;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
								{
									if (false)
									{
									}
									PdfPageWidget pdfPageWidget = this.ᜃ as PdfPageWidget;
									pointF.Y = pdfPageWidget.Size.Height - this.ᜂ.Y;
									num2 = 1;
									continue;
								}
								}
								break;
							}
							case 3:
								goto IL_0080;
							case 4:
								switch (pdfDestinationMode)
								{
								case PdfDestinationMode.Location:
								{
									PdfNewPage pdfNewPage = this.ᜃ as PdfNewPage;
									pointF = PointF.Empty;
									num2 = 2;
									continue;
								}
								case PdfDestinationMode.FitToPage:
									goto IL_01A4;
								default:
									num2 = 3;
									continue;
								}
								break;
							case 5:
							{
								PdfNewPage pdfNewPage;
								pointF = this.ᜀ(pdfNewPage, this.ᜂ);
								num2 = 0;
								continue;
							}
							}
							break;
						}
					}
				}
				IL_0080:
				if (true)
				{
				}
				return;
				IL_00E3:
				IL_00FF:
				this.ᜄ.ᜃ(new spr\u2017(PdfNamedAction.b("힎좐즒", num)));
				this.ᜄ.ᜃ(new spr\u22BC(pointF.X));
				this.ᜄ.ᜃ(new spr\u22BC(pointF.Y));
				this.ᜄ.ᜃ(new spr\u22BC(this.ᜁ));
				return;
				IL_01A4:
				this.ᜄ.ᜃ(new spr\u2017(PdfNamedAction.b("즎\uf890\ue792", num)));
				return;
			}
			}
		}

		// Token: 0x06006D6B RID: 28011 RVA: 0x0058E4A0 File Offset: 0x0058D4A0
		private void ᜀ()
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
		/// Gets pdf primitive representing this object.
		/// </summary>
		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x06006D6C RID: 28012 RVA: 0x0058E4DC File Offset: 0x0058D4DC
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
				this.ᜁ();
				return this.ᜄ;
			}
		}

		// Token: 0x04005A87 RID: 23175
		private byte \u25D9\u0091\u00A7\u008A;

		// Token: 0x04005A88 RID: 23176
		private PdfDestinationMode ᜀ;

		// Token: 0x04005A89 RID: 23177
		private float ᜁ;

		// Token: 0x04005A8A RID: 23178
		private PointF ᜂ;

		// Token: 0x04005A8B RID: 23179
		private long[] \u2593\u0090\u009E\u00A1;

		// Token: 0x04005A8C RID: 23180
		private long[] \u2609\u00A7\u008A\u008F;

		// Token: 0x04005A8D RID: 23181
		private PdfPageBase ᜃ;

		// Token: 0x04005A8E RID: 23182
		private spr\u2077 ᜄ;

		// Token: 0x04005A8F RID: 23183
		private bool ᜅ;
	}
}
