using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf
{
	/// <summary>
	/// Describes a page template object that can be used as header/footer, watermark or stamp.
	/// </summary>
	// Token: 0x02000DD1 RID: 3537
	public class PdfPageTemplateElement
	{
		/// <summary>
		/// Gets or sets the dock style of the page template element.
		/// </summary>
		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x0600684E RID: 26702 RVA: 0x00547FF0 File Offset: 0x00546FF0
		// (set) Token: 0x0600684F RID: 26703 RVA: 0x00548034 File Offset: 0x00547034
		public PdfDockStyle Dock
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
						if (this.Type == TemplateType.None)
						{
							num = 4;
							continue;
						}
						return;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0097;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					case 3:
						return;
					case 4:
						goto IL_0097;
					}
					if (this.ᜁ != value)
					{
						if (true)
						{
						}
						num = 1;
						continue;
					}
					break;
					IL_0097:
					this.ᜁ = value;
					this.ᜀ();
					num = 3;
				}
			}
		}

		/// <summary>
		/// Gets or sets alignment of the page template element.
		/// </summary>
		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x06006850 RID: 26704 RVA: 0x005480DC File Offset: 0x005470DC
		// (set) Token: 0x06006851 RID: 26705 RVA: 0x00548120 File Offset: 0x00547120
		public PdfAlignmentStyle Alignment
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
				for (;;)
				{
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							this.ᜀ(value);
							num = 2;
							continue;
						case 2:
							goto IL_0048;
						}
						if (this.ᜂ == value)
						{
							return;
						}
						num = 0;
					}
					IL_0048:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_005E;
					}
				}
				IL_005E:
				if (true)
				{
				}
				if (false)
				{
				}
			}
		}

		/// <summary>
		/// Indicates whether the page template is located in front of 
		/// the page layers or behind of it.
		/// </summary>
		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x06006852 RID: 26706 RVA: 0x0054819C File Offset: 0x0054719C
		// (set) Token: 0x06006853 RID: 26707 RVA: 0x005481E0 File Offset: 0x005471E0
		public bool Foreground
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
				for (;;)
				{
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							this.ᜀ = value;
							num = 2;
							continue;
						case 2:
							goto IL_0050;
						}
						if (true)
						{
						}
						if (this.ᜀ == value)
						{
							return;
						}
						num = 0;
					}
					IL_0050:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0066;
					}
				}
				IL_0066:
				if (false)
				{
				}
			}
		}

		/// <summary>
		/// Indicates whether the page template is located behind of 
		/// the page layers or in front of it.
		/// </summary>
		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x06006854 RID: 26708 RVA: 0x0054825C File Offset: 0x0054725C
		// (set) Token: 0x06006855 RID: 26709 RVA: 0x005482A0 File Offset: 0x005472A0
		public bool Background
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
				return !this.ᜀ;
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
				this.ᜀ = !value;
			}
		}

		/// <summary>
		/// Gets or sets location of the page template element.
		/// </summary>
		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x06006856 RID: 26710 RVA: 0x005482E8 File Offset: 0x005472E8
		// (set) Token: 0x06006857 RID: 26711 RVA: 0x0054832C File Offset: 0x0054732C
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
				return this.ᜅ;
			}
			set
			{
				for (;;)
				{
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0047;
						case 2:
							this.ᜅ = value;
							num = 0;
							continue;
						}
						if (this.Type != TemplateType.None)
						{
							return;
						}
						num = 2;
					}
					IL_0047:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_005D;
					}
				}
				IL_005D:
				if (true)
				{
				}
				if (false)
				{
				}
			}
		}

		/// <summary>
		/// Gets or sets X co-ordinate of the template element on the page.
		/// </summary>
		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x06006858 RID: 26712 RVA: 0x005483A8 File Offset: 0x005473A8
		// (set) Token: 0x06006859 RID: 26713 RVA: 0x005483F0 File Offset: 0x005473F0
		public float X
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
				return this.ᜅ.X;
			}
			set
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0056;
					case 2:
						IL_0034:
						this.ᜅ.X = value;
						num = 0;
						continue;
					}
					if (true)
					{
					}
					if (this.Type == TemplateType.None)
					{
						num = 2;
						continue;
					}
					IL_0056:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0034;
					default:
						goto IL_006C;
					}
				}
				IL_006C:
				if (false)
				{
				}
			}
		}

		/// <summary>
		/// Gets or sets Y co-ordinate of the template element on the page.
		/// </summary>
		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x0600685A RID: 26714 RVA: 0x00548470 File Offset: 0x00547470
		// (set) Token: 0x0600685B RID: 26715 RVA: 0x005484B8 File Offset: 0x005474B8
		public float Y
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
				return this.ᜅ.Y;
			}
			set
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						IL_0034:
						this.ᜅ.Y = value;
						num = 2;
						continue;
					case 2:
						goto IL_0056;
					}
					if (true)
					{
					}
					if (this.Type == TemplateType.None)
					{
						num = 0;
						continue;
					}
					IL_0056:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0034;
					default:
						goto IL_006C;
					}
				}
				IL_006C:
				if (false)
				{
				}
			}
		}

		/// <summary>
		/// Gets or sets size of the page template element.
		/// </summary>
		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x0600685C RID: 26716 RVA: 0x00548538 File Offset: 0x00547538
		// (set) Token: 0x0600685D RID: 26717 RVA: 0x00548580 File Offset: 0x00547580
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
				return this.ᜃ.Size;
			}
			set
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0085;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0085;
						default:
							if (false)
							{
							}
							this.ᜃ.Reset(value);
							num = 2;
							continue;
						}
						break;
					case 2:
						return;
					case 3:
						if (true)
						{
						}
						break;
					case 4:
						if (this.Type == TemplateType.None)
						{
							num = 1;
							continue;
						}
						return;
					}
					if (this.ᜃ.Size != value)
					{
						num = 0;
						continue;
					}
					break;
					IL_0085:
					num = 4;
				}
			}
		}

		/// <summary>
		/// Gets or sets width of the page template element.
		/// </summary>
		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x0600685E RID: 26718 RVA: 0x00548630 File Offset: 0x00547630
		// (set) Token: 0x0600685F RID: 26719 RVA: 0x00548678 File Offset: 0x00547678
		public float Width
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
				return this.ᜃ.Width;
			}
			set
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						goto IL_009A;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009A;
						default:
						{
							if (false)
							{
							}
							SizeF size = this.ᜃ.Size;
							size.Width = value;
							this.ᜃ.Reset(size);
							num = 2;
							continue;
						}
						}
						break;
					case 2:
						return;
					case 3:
						if (this.Type == TemplateType.None)
						{
							num = 1;
							continue;
						}
						return;
					}
					if (this.ᜃ.Width != value)
					{
						num = 0;
						continue;
					}
					break;
					IL_009A:
					num = 3;
				}
			}
		}

		/// <summary>
		/// Gets or sets height of the page template element.
		/// </summary>
		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x06006860 RID: 26720 RVA: 0x00548740 File Offset: 0x00547740
		// (set) Token: 0x06006861 RID: 26721 RVA: 0x00548788 File Offset: 0x00547788
		public float Height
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
				return this.ᜃ.Height;
			}
			set
			{
				int num = 4;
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
						goto IL_0097;
					case 2:
						if (this.Type == TemplateType.None)
						{
							num = 3;
							continue;
						}
						return;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0097;
						default:
						{
							if (false)
							{
							}
							SizeF size = this.ᜃ.Size;
							size.Height = value;
							this.ᜃ.Reset(size);
							num = 0;
							continue;
						}
						}
						break;
					}
					if (this.ᜃ.Height != value)
					{
						num = 1;
						continue;
					}
					break;
					IL_0097:
					num = 2;
				}
			}
		}

		/// <summary>
		/// Gets or sets bounds of the page template element.
		/// </summary>
		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x06006862 RID: 26722 RVA: 0x0054884C File Offset: 0x0054784C
		// (set) Token: 0x06006863 RID: 26723 RVA: 0x00548898 File Offset: 0x00547898
		public RectangleF Bounds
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
				return new RectangleF(this.Location, this.Size);
			}
			set
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_005C;
					case 1:
						IL_002C:
						this.Location = value.Location;
						this.Size = value.Size;
						num = 0;
						continue;
					}
					if (this.Type == TemplateType.None)
					{
						num = 1;
						continue;
					}
					IL_005C:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_002C;
					default:
						goto IL_0072;
					}
				}
				IL_0072:
				if (true)
				{
				}
				if (false)
				{
				}
			}
		}

		/// <summary>
		/// Gets graphics context of the page template element.
		/// </summary>
		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x06006864 RID: 26724 RVA: 0x00548928 File Offset: 0x00547928
		public PdfCanvas Graphics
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
				return this.Template.Graphics;
			}
		}

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x06006865 RID: 26725 RVA: 0x00548970 File Offset: 0x00547970
		internal PdfTemplate Template
		{
			get
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						IL_002C:
						this.ᜃ = new PdfTemplate(this.Size);
						num = 2;
						continue;
					case 2:
						goto IL_0053;
					}
					if (this.ᜃ == null)
					{
						num = 1;
						continue;
					}
					IL_0053:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_002C;
					default:
						goto IL_0071;
					}
				}
				IL_0071:
				if (false)
				{
				}
				return this.ᜃ;
			}
		}

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x06006866 RID: 26726 RVA: 0x005489FC File Offset: 0x005479FC
		// (set) Token: 0x06006867 RID: 26727 RVA: 0x00548A40 File Offset: 0x00547A40
		internal TemplateType Type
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
				return this.ᜄ;
			}
			set
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						IL_002D:
						this.ᜀ(value);
						this.ᜄ = value;
						num = 1;
						continue;
					case 1:
						goto IL_0051;
					}
					if (this.ᜄ != value)
					{
						num = 0;
						continue;
					}
					IL_0051:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_002D;
					default:
						goto IL_0067;
					}
				}
				IL_0067:
				if (true)
				{
				}
				if (false)
				{
				}
			}
		}

		/// <summary>
		/// Creates a new page template.
		/// </summary>
		/// <param name="bounds">Bounds of the template.</param>
		// Token: 0x06006868 RID: 26728 RVA: 0x00548AC4 File Offset: 0x00547AC4
		public PdfPageTemplateElement(RectangleF bounds)
			: this(bounds.X, bounds.Y, bounds.Width, bounds.Height)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="bounds">The bounds.</param>
		/// <param name="page">The page.</param>
		// Token: 0x06006869 RID: 26729 RVA: 0x00548AF4 File Offset: 0x00547AF4
		public PdfPageTemplateElement(RectangleF bounds, PdfNewPage page)
			: this(bounds.X, bounds.Y, bounds.Width, bounds.Height, page)
		{
		}

		/// <summary>
		/// Creates a new page template.
		/// </summary>
		/// <param name="location">Location of the template.</param>
		/// <param name="size">Size of the template.</param>
		// Token: 0x0600686A RID: 26730 RVA: 0x00548B24 File Offset: 0x00547B24
		public PdfPageTemplateElement(PointF location, SizeF size)
			: this(location.X, location.Y, size.Width, size.Height)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="location">The location.</param>
		/// <param name="size">The size.</param>
		/// <param name="page">The page.</param>
		// Token: 0x0600686B RID: 26731 RVA: 0x00548B54 File Offset: 0x00547B54
		public PdfPageTemplateElement(PointF location, SizeF size, PdfNewPage page)
			: this(location.X, location.Y, size.Width, size.Height, page)
		{
		}

		/// <summary>
		/// Creates new page template object.
		/// </summary>
		/// <param name="size">Size of the template.</param>
		// Token: 0x0600686C RID: 26732 RVA: 0x00548B84 File Offset: 0x00547B84
		public PdfPageTemplateElement(SizeF size)
			: this(size.Width, size.Height)
		{
		}

		/// <summary>
		/// Creates a new page template.
		/// </summary>
		/// <param name="width">Width of the template.</param>
		/// <param name="height">Height of the template.</param>
		// Token: 0x0600686D RID: 26733 RVA: 0x00548BA8 File Offset: 0x00547BA8
		public PdfPageTemplateElement(float width, float height)
			: this(0f, 0f, width, height)
		{
		}

		/// <summary>
		/// Creates a new page template.
		/// </summary>
		/// <param name="width">Width of the template.</param>
		/// <param name="height">Height of the template.</param>
		/// <param name="page">The Current Page object.</param>
		// Token: 0x0600686E RID: 26734 RVA: 0x00548BC8 File Offset: 0x00547BC8
		public PdfPageTemplateElement(float width, float height, PdfNewPage page)
			: this(0f, 0f, width, height, page)
		{
		}

		/// <summary>
		/// Creates a new page template.
		/// </summary>
		/// <param name="x">X co-ordinate of the template.</param>
		/// <param name="y">Y co-ordinate of the template.</param>
		/// <param name="width">Width of the template.</param>
		/// <param name="height">Height of the template.</param>
		// Token: 0x0600686F RID: 26735 RVA: 0x00548BE8 File Offset: 0x00547BE8
		public PdfPageTemplateElement(float x, float y, float width, float height)
		{
			this.X = x;
			this.Y = y;
			this.ᜃ = new PdfTemplate(width, height);
		}

		/// <summary>
		/// Creates a new page template.
		/// </summary>
		/// <param name="x">X co-ordinate of the template.</param>
		/// <param name="y">Y co-ordinate of the template.</param>
		/// <param name="width">Width of the template.</param>
		/// <param name="height">Height of the template.</param>
		/// <param name="page">The Current Page object.</param>
		// Token: 0x06006870 RID: 26736 RVA: 0x00548C18 File Offset: 0x00547C18
		public PdfPageTemplateElement(float x, float y, float width, float height, PdfNewPage page)
		{
			this.X = x;
			this.Y = y;
			this.ᜃ = new PdfTemplate(width, height);
			this.Graphics.ColorSpace = page.Document.ColorSpace;
		}

		// Token: 0x06006871 RID: 26737 RVA: 0x00548C60 File Offset: 0x00547C60
		internal void ᜀ(PdfPageLayer A_0, PdfNewDocument A_1)
		{
			int num = 9;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_003C;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0067;
					default:
						goto IL_0085;
					}
					break;
				case 3:
					if (A_1 == null)
					{
						goto IL_0067;
					}
					goto IL_00A1;
				}
				if (true)
				{
				}
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				num2 = 3;
				continue;
				IL_0067:
				num2 = 2;
			}
			IL_003C:
			throw new ArgumentNullException(PdfNamedAction.b("\ueb86\ue888\uf28a\ue88cﶎ", num));
			IL_0085:
			if (false)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ue386\ue688\ue88a\uf88c\ue28e\uf490ﶒ\ue194", num));
			IL_00A1:
			PdfNewPage pdfNewPage = A_0.Page as PdfNewPage;
			RectangleF rectangleF = this.ᜆ(pdfNewPage, A_1);
			A_0.Graphics.DrawTemplate(this.Template, rectangleF.Location, rectangleF.Size);
		}

		// Token: 0x06006872 RID: 26738 RVA: 0x00548D44 File Offset: 0x00547D44
		private void ᜀ(TemplateType A_0)
		{
			int num = 7;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0089;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num = 1;
						continue;
					}
					break;
				case 1:
					goto IL_0074;
				case 2:
					goto IL_0074;
				case 3:
					return;
				case 4:
					switch (A_0)
					{
					case TemplateType.Top:
						this.Dock = PdfDockStyle.Top;
						num = 2;
						continue;
					case TemplateType.Bottom:
						this.Dock = PdfDockStyle.Bottom;
						num = 6;
						continue;
					case TemplateType.Left:
						this.Dock = PdfDockStyle.Left;
						num = 8;
						continue;
					case TemplateType.Right:
						this.Dock = PdfDockStyle.Right;
						num = 9;
						continue;
					default:
						num = 0;
						continue;
					}
					break;
				case 5:
					goto IL_0089;
				case 6:
					goto IL_0074;
				case 8:
					goto IL_0074;
				case 9:
					goto IL_0074;
				}
				if (A_0 != TemplateType.None)
				{
					num = 5;
					continue;
				}
				break;
				IL_0074:
				this.ᜀ();
				num = 3;
				continue;
				IL_0089:
				num = 4;
			}
		}

		// Token: 0x06006873 RID: 26739 RVA: 0x00548E68 File Offset: 0x00547E68
		private void ᜀ()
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
			this.Alignment = PdfAlignmentStyle.None;
		}

		// Token: 0x06006874 RID: 26740 RVA: 0x00548EAC File Offset: 0x00547EAC
		private void ᜀ(PdfAlignmentStyle A_0)
		{
			int num = 14;
			for (;;)
			{
				bool flag;
				bool flag2;
				bool flag3;
				bool flag4;
				bool flag5;
				bool flag6;
				PdfDockStyle dock;
				switch (num)
				{
				case 0:
					flag = A_0 == PdfAlignmentStyle.None;
					goto IL_035B;
				case 1:
					num = 40;
					continue;
				case 2:
					goto IL_01BE;
				case 3:
					if (A_0 != PdfAlignmentStyle.TopLeft)
					{
						num = 33;
						continue;
					}
					goto IL_032D;
				case 4:
					flag2 = true;
					goto IL_02DC;
				case 5:
					this.ᜂ = A_0;
					num = 36;
					continue;
				case 6:
					num = 20;
					continue;
				case 7:
					flag3 = A_0 == PdfAlignmentStyle.None;
					goto IL_02B7;
				case 8:
					goto IL_01BE;
				case 9:
					if (A_0 != PdfAlignmentStyle.MiddleLeft)
					{
						num = 6;
						continue;
					}
					goto IL_0287;
				case 10:
					if (A_0 != PdfAlignmentStyle.MiddleRight)
					{
						num = 1;
						continue;
					}
					goto IL_0257;
				case 11:
					IL_0388:
					if (A_0 != PdfAlignmentStyle.MiddleCenter)
					{
						num = 48;
						continue;
					}
					num = 4;
					continue;
				case 12:
					if (A_0 != PdfAlignmentStyle.TopRight)
					{
						num = 23;
						continue;
					}
					goto IL_0257;
				case 13:
					goto IL_01BE;
				case 15:
					num = 34;
					continue;
				case 16:
					num = 29;
					continue;
				case 17:
					if (A_0 != PdfAlignmentStyle.TopCenter)
					{
						num = 45;
						continue;
					}
					goto IL_032D;
				case 18:
					if (A_0 != PdfAlignmentStyle.TopLeft)
					{
						num = 41;
						continue;
					}
					goto IL_0287;
				case 19:
					goto IL_01BE;
				case 20:
					if (A_0 != PdfAlignmentStyle.BottomLeft)
					{
						num = 31;
						continue;
					}
					goto IL_0287;
				case 21:
					flag4 = A_0 == PdfAlignmentStyle.None;
					goto IL_0194;
				case 22:
					flag5 = A_0 == PdfAlignmentStyle.None;
					goto IL_0405;
				case 23:
					num = 10;
					continue;
				case 24:
					flag4 = true;
					goto IL_0194;
				case 25:
					if (A_0 != PdfAlignmentStyle.BottomRight)
					{
						num = 35;
						continue;
					}
					goto IL_00EF;
				case 26:
					flag2 = A_0 == PdfAlignmentStyle.None;
					goto IL_02DC;
				case 27:
					flag3 = true;
					goto IL_02B7;
				case 28:
					flag = true;
					goto IL_035B;
				case 29:
					if (true)
					{
					}
					if (A_0 != PdfAlignmentStyle.BottomCenter)
					{
						num = 47;
						continue;
					}
					goto IL_00EF;
				case 30:
					if (A_0 != PdfAlignmentStyle.BottomLeft)
					{
						num = 16;
						continue;
					}
					goto IL_00EF;
				case 31:
					num = 7;
					continue;
				case 32:
					num = 0;
					continue;
				case 33:
					num = 17;
					continue;
				case 34:
					goto IL_01BE;
				case 35:
					num = 21;
					continue;
				case 36:
					return;
				case 37:
					if (flag6)
					{
						num = 5;
						continue;
					}
					return;
				case 38:
					goto IL_00ED;
				case 39:
					num = 22;
					continue;
				case 40:
					if (A_0 != PdfAlignmentStyle.BottomRight)
					{
						num = 39;
						continue;
					}
					goto IL_0257;
				case 41:
					num = 9;
					continue;
				case 42:
					if (A_0 != PdfAlignmentStyle.TopRight)
					{
						num = 32;
						continue;
					}
					goto IL_032D;
				case 43:
					flag5 = true;
					goto IL_0405;
				case 44:
					goto IL_01BE;
				case 45:
					num = 42;
					continue;
				case 46:
					switch (dock)
					{
					case PdfDockStyle.Bottom:
						num = 30;
						continue;
					case PdfDockStyle.Top:
						num = 3;
						continue;
					case PdfDockStyle.Left:
						num = 18;
						continue;
					case PdfDockStyle.Right:
						num = 12;
						continue;
					case PdfDockStyle.Fill:
						num = 11;
						continue;
					default:
						num = 15;
						continue;
					}
					break;
				case 47:
					num = 25;
					continue;
				case 48:
					num = 26;
					continue;
				}
				if (this.Dock == PdfDockStyle.None)
				{
					num = 38;
					continue;
				}
				flag6 = false;
				dock = this.Dock;
				num = 46;
				continue;
				IL_00EF:
				num = 24;
				continue;
				IL_0194:
				flag6 = flag4;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0388;
				default:
					if (false)
					{
					}
					num = 44;
					continue;
				}
				IL_01BE:
				num = 37;
				continue;
				IL_0257:
				num = 43;
				continue;
				IL_0287:
				num = 27;
				continue;
				IL_02B7:
				flag6 = flag3;
				num = 2;
				continue;
				IL_02DC:
				flag6 = flag2;
				num = 13;
				continue;
				IL_032D:
				num = 28;
				continue;
				IL_035B:
				flag6 = flag;
				num = 19;
				continue;
				IL_0405:
				flag6 = flag5;
				num = 8;
			}
			IL_00ED:
			this.ᜂ = A_0;
		}

		// Token: 0x06006875 RID: 26741 RVA: 0x00549314 File Offset: 0x00548314
		private RectangleF ᜆ(PdfNewPage A_0, PdfNewDocument A_1)
		{
			int num = 9;
			int num2 = 0;
			RectangleF rectangleF;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					break;
				case 1:
					goto IL_00D5;
				case 2:
					rectangleF = this.ᜅ(A_0, A_1);
					num2 = 4;
					continue;
				case 3:
					return rectangleF;
				case 4:
					goto IL_006A;
				case 5:
					goto IL_0054;
				case 6:
					if (A_1 != null)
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
							rectangleF = this.Bounds;
							num2 = 8;
							continue;
						}
					}
					num2 = 1;
					continue;
				case 7:
					if (this.ᜁ != PdfDockStyle.None)
					{
						num2 = 9;
						continue;
					}
					return rectangleF;
				case 8:
					if (this.ᜂ != PdfAlignmentStyle.None)
					{
						num2 = 2;
						continue;
					}
					num2 = 7;
					continue;
				case 9:
					rectangleF = this.ᜂ(A_0, A_1);
					num2 = 3;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 5;
				}
				else
				{
					num2 = 6;
				}
			}
			IL_0054:
			throw new ArgumentNullException(PdfNamedAction.b("\uf786\ue888\uec8a\ue88c", num));
			IL_006A:
			return rectangleF;
			IL_00D5:
			throw new ArgumentNullException(PdfNamedAction.b("\ue386\ue688\ue88a\uf88c\ue28e\uf490ﶒ\ue194", num));
		}

		// Token: 0x06006876 RID: 26742 RVA: 0x00549458 File Offset: 0x00548458
		private RectangleF ᜅ(PdfNewPage A_0, PdfNewDocument A_1)
		{
			int num = 10;
			int num2 = 7;
			RectangleF rectangleF;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00B4;
				case 1:
					goto IL_0057;
				case 2:
					goto IL_00D7;
				case 3:
					goto IL_0044;
				case 4:
					rectangleF = this.ᜄ(A_0, A_1);
					num2 = 1;
					continue;
				case 5:
					if (A_1 == null)
					{
						num2 = 2;
						continue;
					}
					rectangleF = this.Bounds;
					num2 = 6;
					continue;
				case 6:
					if (this.Type == TemplateType.None)
					{
						num2 = 4;
						continue;
					}
					rectangleF = this.ᜃ(A_0, A_1);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_003C;
					default:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				}
				goto IL_0039;
				IL_003C:
				num2 = 3;
				continue;
				IL_0039:
				if (A_0 == null)
				{
					goto IL_003C;
				}
				if (true)
				{
				}
				num2 = 5;
			}
			IL_0044:
			throw new ArgumentNullException(PdfNamedAction.b("\uf887\ueb89\ueb8b\ueb8d", num));
			IL_0057:
			IL_00B4:
			return rectangleF;
			IL_00D7:
			throw new ArgumentNullException(PdfNamedAction.b("\uec87\ue589\uef8bﮍﶏ\uf791望\ue295", num));
		}

		// Token: 0x06006877 RID: 26743 RVA: 0x00549574 File Offset: 0x00548574
		private RectangleF ᜄ(PdfNewPage A_0, PdfNewDocument A_1)
		{
			int num = 7;
			switch (0)
			{
			default:
			{
				int num2 = 12;
				RectangleF bounds;
				float num3;
				float num4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0141;
					case 1:
						goto IL_0078;
					case 2:
						goto IL_00B4;
					case 3:
						goto IL_01C0;
					case 4:
						goto IL_0310;
					case 5:
						goto IL_011E;
					case 6:
						goto IL_02C3;
					case 7:
						goto IL_00DB;
					case 8:
					{
						if (A_1 == null)
						{
							num2 = 0;
							continue;
						}
						bounds = this.Bounds;
						PdfSection section = A_0.Section;
						RectangleF rectangleF = section.ᜂ(A_1, A_0, false);
						num3 = this.X;
						num4 = this.Y;
						PdfAlignmentStyle pdfAlignmentStyle = this.ᜂ;
						num2 = 14;
						continue;
					}
					case 9:
						goto IL_0299;
					case 10:
						goto IL_02DE;
					case 11:
						num2 = 10;
						continue;
					case 13:
						goto IL_0190;
					case 14:
					{
						PdfAlignmentStyle pdfAlignmentStyle;
						switch (pdfAlignmentStyle)
						{
						case PdfAlignmentStyle.TopLeft:
							num3 = 0f;
							num4 = 0f;
							num2 = 4;
							continue;
						case PdfAlignmentStyle.TopCenter:
						{
							RectangleF rectangleF;
							num3 = (rectangleF.Width - this.Width) / 2f;
							num4 = 0f;
							num2 = 15;
							continue;
						}
						case PdfAlignmentStyle.TopRight:
						{
							RectangleF rectangleF;
							num3 = rectangleF.Width - this.Width;
							num4 = 0f;
							num2 = 7;
							continue;
						}
						case PdfAlignmentStyle.MiddleLeft:
						{
							num3 = 0f;
							RectangleF rectangleF;
							num4 = (rectangleF.Height - this.Height) / 2f;
							num2 = 6;
							continue;
						}
						case PdfAlignmentStyle.MiddleCenter:
						{
							RectangleF rectangleF;
							num3 = (rectangleF.Width - this.Width) / 2f;
							num4 = (rectangleF.Height - this.Height) / 2f;
							num2 = 2;
							continue;
						}
						case PdfAlignmentStyle.MiddleRight:
						{
							RectangleF rectangleF;
							num3 = rectangleF.Width - this.Width;
							num4 = (rectangleF.Height - this.Height) / 2f;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num2 = 13;
								continue;
							}
							break;
						}
						case PdfAlignmentStyle.BottomLeft:
						{
							num3 = 0f;
							RectangleF rectangleF;
							num4 = rectangleF.Height - this.Height;
							num2 = 5;
							continue;
						}
						case PdfAlignmentStyle.BottomCenter:
						{
							RectangleF rectangleF;
							num3 = (rectangleF.Width - this.Width) / 2f;
							num4 = rectangleF.Height - this.Height;
							break;
						}
						case PdfAlignmentStyle.BottomRight:
						{
							RectangleF rectangleF;
							num3 = rectangleF.Width - this.Width;
							num4 = rectangleF.Height - this.Height;
							num2 = 3;
							continue;
						}
						default:
							num2 = 11;
							continue;
						}
						num2 = 9;
						continue;
					}
					case 15:
						goto IL_01ED;
					}
					if (A_0 == null)
					{
						num2 = 1;
					}
					else
					{
						num2 = 8;
					}
				}
				IL_0078:
				throw new ArgumentNullException(PdfNamedAction.b("\uf584\ue686\uee88\uee8a", num));
				IL_00B4:
				IL_00DB:
				IL_011E:
				goto IL_0315;
				IL_0141:
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\ue184\ue886\uea88ﺊ\ue08c\uea8eﾐ\ue792", num));
				IL_0190:
				IL_01C0:
				IL_01ED:
				IL_0299:
				IL_02C3:
				IL_02DE:
				IL_0310:
				IL_0315:
				bounds.X = num3;
				bounds.Y = num4;
				return bounds;
			}
			}
		}

		// Token: 0x06006878 RID: 26744 RVA: 0x005498A8 File Offset: 0x005488A8
		private RectangleF ᜃ(PdfNewPage A_0, PdfNewDocument A_1)
		{
			int num = 12;
			switch (0)
			{
			default:
			{
				int num2 = 20;
				float num3;
				float num4;
				RectangleF bounds;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						RectangleF rectangleF;
						num3 = -rectangleF.X;
						PdfSection section;
						num4 = rectangleF.Height + section.ᜁ(A_1, A_0, false) - this.Height;
						num2 = 32;
						continue;
					}
					case 1:
						if (this.Type == TemplateType.Bottom)
						{
							num2 = 18;
							continue;
						}
						goto IL_05B7;
					case 2:
						if (this.Type == TemplateType.Top)
						{
							num2 = 16;
							continue;
						}
						goto IL_05B7;
					case 3:
						if (this.Type == TemplateType.Bottom)
						{
							num2 = 0;
							continue;
						}
						goto IL_05B7;
					case 4:
						if (this.Type == TemplateType.Left)
						{
							num2 = 23;
							continue;
						}
						num2 = 2;
						continue;
					case 5:
						if (this.Type == TemplateType.Right)
						{
							num2 = 22;
							continue;
						}
						num2 = 27;
						continue;
					case 6:
						goto IL_02B9;
					case 7:
						goto IL_054C;
					case 8:
						goto IL_0128;
					case 9:
					{
						RectangleF rectangleF;
						num3 = -rectangleF.X;
						num4 = rectangleF.Height - this.Height;
						num2 = 10;
						continue;
					}
					case 10:
						goto IL_00F8;
					case 11:
					{
						RectangleF rectangleF;
						PdfSection section;
						num3 = rectangleF.Width + section.ᜄ(A_1, A_0, false) - this.Width;
						num4 = rectangleF.Height - this.Height;
						num2 = 7;
						continue;
					}
					case 12:
						goto IL_0191;
					case 13:
						num2 = 14;
						continue;
					case 14:
						goto IL_030E;
					case 15:
						if (this.Type == TemplateType.Left)
						{
							num2 = 9;
							continue;
						}
						num2 = 3;
						continue;
					case 16:
					{
						RectangleF rectangleF;
						num3 = -rectangleF.X;
						num4 = -rectangleF.Y;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0506;
						default:
							if (false)
							{
							}
							num2 = 24;
							continue;
						}
						break;
					}
					case 17:
					{
						if (A_1 == null)
						{
							goto IL_0506;
						}
						bounds = this.Bounds;
						PdfSection section = A_0.Section;
						RectangleF rectangleF = section.ᜂ(A_1, A_0, false);
						num3 = this.X;
						num4 = this.Y;
						PdfAlignmentStyle pdfAlignmentStyle = this.ᜂ;
						num2 = 25;
						continue;
					}
					case 18:
					{
						RectangleF rectangleF;
						PdfSection section;
						num3 = rectangleF.Width + section.ᜄ(A_1, A_0, false) - this.Width;
						num4 = rectangleF.Height + section.ᜁ(A_1, A_0, false) - this.Height;
						num2 = 6;
						continue;
					}
					case 19:
						goto IL_0512;
					case 21:
						goto IL_024C;
					case 22:
					{
						RectangleF rectangleF;
						PdfSection section;
						num3 = rectangleF.Width + section.ᜄ(A_1, A_0, false) - this.Width;
						num4 = 0f;
						num2 = 30;
						continue;
					}
					case 23:
					{
						RectangleF rectangleF;
						num3 = -rectangleF.X;
						num4 = 0f;
						num2 = 21;
						continue;
					}
					case 24:
						goto IL_03D9;
					case 25:
					{
						PdfAlignmentStyle pdfAlignmentStyle;
						switch (pdfAlignmentStyle)
						{
						case PdfAlignmentStyle.TopLeft:
							num2 = 4;
							continue;
						case PdfAlignmentStyle.TopCenter:
						{
							RectangleF rectangleF;
							num3 = (rectangleF.Width - this.Width) / 2f;
							num4 = -rectangleF.Y;
							num2 = 35;
							continue;
						}
						case PdfAlignmentStyle.TopRight:
							num2 = 5;
							continue;
						case PdfAlignmentStyle.MiddleLeft:
						{
							RectangleF rectangleF;
							num3 = -rectangleF.X;
							num4 = (rectangleF.Height - this.Height) / 2f;
							num2 = 8;
							continue;
						}
						case PdfAlignmentStyle.MiddleCenter:
						{
							RectangleF rectangleF;
							num3 = (rectangleF.Width - this.Width) / 2f;
							num4 = (rectangleF.Height - this.Height) / 2f;
							num2 = 33;
							continue;
						}
						case PdfAlignmentStyle.MiddleRight:
						{
							RectangleF rectangleF;
							PdfSection section;
							num3 = rectangleF.Width + section.ᜄ(A_1, A_0, false) - this.Width;
							num4 = (rectangleF.Height - this.Height) / 2f;
							num2 = 29;
							continue;
						}
						case PdfAlignmentStyle.BottomLeft:
							num2 = 15;
							continue;
						case PdfAlignmentStyle.BottomCenter:
						{
							RectangleF rectangleF;
							num3 = (rectangleF.Width - this.Width) / 2f;
							PdfSection section;
							num4 = rectangleF.Height + section.ᜁ(A_1, A_0, false) - this.Height;
							num2 = 12;
							continue;
						}
						case PdfAlignmentStyle.BottomRight:
							num2 = 34;
							continue;
						default:
							num2 = 13;
							continue;
						}
						break;
					}
					case 26:
					{
						RectangleF rectangleF;
						PdfSection section;
						num3 = rectangleF.Width + section.ᜄ(A_1, A_0, false) - this.Width;
						num4 = -rectangleF.Y;
						num2 = 28;
						continue;
					}
					case 27:
						if (this.Type == TemplateType.Top)
						{
							num2 = 26;
							continue;
						}
						goto IL_05B7;
					case 28:
						goto IL_022B;
					case 29:
						goto IL_05B2;
					case 30:
						goto IL_0464;
					case 31:
						goto IL_00CE;
					case 32:
						goto IL_040D;
					case 33:
						goto IL_04C6;
					case 34:
						if (this.Type == TemplateType.Right)
						{
							num2 = 11;
							continue;
						}
						num2 = 1;
						continue;
					case 35:
						goto IL_02E9;
					}
					if (A_0 == null)
					{
						num2 = 31;
						continue;
					}
					num2 = 17;
					continue;
					IL_0506:
					num2 = 19;
				}
				IL_00CE:
				throw new ArgumentNullException(PdfNamedAction.b("憎\ued8b\ue98d\uf58f", num));
				IL_00F8:
				IL_0128:
				IL_0191:
				IL_022B:
				IL_024C:
				IL_02B9:
				IL_02E9:
				goto IL_05B7;
				IL_030E:
				if (true)
				{
				}
				IL_03D9:
				IL_040D:
				IL_0464:
				IL_04C6:
				goto IL_05B7;
				IL_0512:
				throw new ArgumentNullException(PdfNamedAction.b("\uee89\ue38b\ued8d\ue58fﾑ\uf193\uf895\uec97", num));
				IL_054C:
				IL_05B2:
				IL_05B7:
				bounds.X = num3;
				bounds.Y = num4;
				return bounds;
			}
			}
		}

		// Token: 0x06006879 RID: 26745 RVA: 0x00549E80 File Offset: 0x00548E80
		private RectangleF ᜂ(PdfNewPage A_0, PdfNewDocument A_1)
		{
			int num = 1;
			int num2 = 5;
			RectangleF rectangleF;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.Type == TemplateType.None)
					{
						num2 = 7;
						continue;
					}
					rectangleF = this.ᜀ(A_0, A_1);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_003F;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				case 1:
					goto IL_00DA;
				case 2:
					if (A_1 == null)
					{
						num2 = 1;
						continue;
					}
					rectangleF = this.Bounds;
					num2 = 0;
					continue;
				case 3:
					goto IL_00BF;
				case 4:
					goto IL_0047;
				case 6:
					goto IL_005A;
				case 7:
					rectangleF = this.ᜁ(A_0, A_1);
					num2 = 6;
					continue;
				}
				goto IL_0039;
				IL_003F:
				num2 = 4;
				continue;
				IL_0039:
				if (A_0 == null)
				{
					goto IL_003F;
				}
				num2 = 2;
			}
			IL_0047:
			throw new ArgumentNullException(PdfNamedAction.b("\u0f7e\ue080\ue482\ue084", num));
			IL_005A:
			IL_00BF:
			return rectangleF;
			IL_00DA:
			throw new ArgumentNullException(PdfNamedAction.b("᭾\uee80\ue082\uf084\uea86\uec88\ue58a歷", num));
		}

		// Token: 0x0600687A RID: 26746 RVA: 0x00549FA0 File Offset: 0x00548FA0
		private RectangleF ᜁ(PdfNewPage A_0, PdfNewDocument A_1)
		{
			int num = 13;
			switch (0)
			{
			default:
			{
				int num2 = 3;
				float num3;
				float num4;
				float num5;
				float num6;
				RectangleF bounds;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00A2;
					case 1:
						goto IL_01C4;
					case 2:
						num2 = 8;
						continue;
					case 4:
						goto IL_0136;
					case 5:
						goto IL_00F4;
					case 6:
					{
						PdfDockStyle pdfDockStyle;
						switch (pdfDockStyle)
						{
						case PdfDockStyle.Bottom:
						{
							num3 = 0f;
							RectangleF rectangleF;
							num4 = rectangleF.Height - this.Height;
							num5 = rectangleF.Width;
							num6 = this.Height;
							num2 = 4;
							continue;
						}
						case PdfDockStyle.Top:
						{
							num3 = 0f;
							num4 = 0f;
							RectangleF rectangleF;
							num5 = rectangleF.Width;
							num6 = this.Height;
							num2 = 7;
							continue;
						}
						case PdfDockStyle.Left:
						{
							num3 = 0f;
							num4 = 0f;
							num5 = this.Width;
							RectangleF rectangleF;
							num6 = rectangleF.Height;
							num2 = 10;
							continue;
						}
						case PdfDockStyle.Right:
						{
							RectangleF rectangleF;
							num3 = rectangleF.Width - this.Width;
							num4 = 0f;
							num5 = this.Width;
							num6 = rectangleF.Height;
							num2 = 0;
							continue;
						}
						case PdfDockStyle.Fill:
						{
							num3 = 0f;
							num3 = 0f;
							RectangleF rectangleF;
							num5 = rectangleF.Width;
							num6 = rectangleF.Height;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0264;
							default:
								if (false)
								{
								}
								num2 = 1;
								continue;
							}
							break;
						}
						default:
							num2 = 2;
							continue;
						}
						break;
					}
					case 7:
						goto IL_0179;
					case 8:
						goto IL_025F;
					case 9:
					{
						if (A_1 == null)
						{
							num2 = 5;
							continue;
						}
						bounds = this.Bounds;
						PdfSection section = A_0.Section;
						RectangleF rectangleF = section.ᜂ(A_1, A_0, false);
						num3 = this.X;
						num4 = this.Y;
						num5 = this.Width;
						num6 = this.Height;
						PdfDockStyle pdfDockStyle = this.ᜁ;
						num2 = 6;
						continue;
					}
					case 10:
						goto IL_00D1;
					case 11:
						goto IL_0065;
					}
					if (A_0 == null)
					{
						num2 = 11;
					}
					else
					{
						num2 = 9;
					}
				}
				IL_0065:
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("ﮊ\uec8c\ue88e\uf490", num));
				IL_00A2:
				IL_00D1:
				goto IL_0264;
				IL_00F4:
				throw new ArgumentNullException(PdfNamedAction.b("\uef8a\ue28c\uec8e\ue490ﺒ\uf094練\ued98", num));
				IL_0136:
				IL_0179:
				IL_01C4:
				IL_025F:
				IL_0264:
				bounds = new RectangleF(num3, num4, num5, num6);
				return bounds;
			}
			}
		}

		// Token: 0x0600687B RID: 26747 RVA: 0x0054A220 File Offset: 0x00549220
		private RectangleF ᜀ(PdfNewPage A_0, PdfNewDocument A_1)
		{
			int num = 6;
			switch (0)
			{
			default:
			{
				int num2 = 10;
				RectangleF bounds;
				float num3;
				float num4;
				float num5;
				float num6;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0068;
					case 1:
					{
						if (A_1 == null)
						{
							num2 = 5;
							continue;
						}
						bounds = this.Bounds;
						PdfSection section = A_0.Section;
						RectangleF rectangleF = section.ᜂ(A_1, A_0, false);
						SizeF sizeF = section.PageSettings.ᜁ();
						num3 = this.X;
						num4 = this.Y;
						num5 = this.Width;
						num6 = this.Height;
						PdfDockStyle pdfDockStyle = this.ᜁ;
						num2 = 3;
						continue;
					}
					case 2:
						goto IL_00AB;
					case 3:
					{
						PdfDockStyle pdfDockStyle;
						switch (pdfDockStyle)
						{
						case PdfDockStyle.Bottom:
						{
							RectangleF rectangleF;
							num3 = -rectangleF.X;
							PdfSection section;
							num4 = rectangleF.Height + section.ᜁ(A_1, A_0, false) - this.Height;
							SizeF sizeF;
							num5 = sizeF.Width;
							num6 = this.Height;
							if (true)
							{
							}
							num2 = 8;
							continue;
						}
						case PdfDockStyle.Top:
						{
							RectangleF rectangleF;
							num3 = -rectangleF.X;
							num4 = -rectangleF.Y;
							SizeF sizeF;
							num5 = sizeF.Width;
							num6 = this.Height;
							num2 = 11;
							continue;
						}
						case PdfDockStyle.Left:
						{
							RectangleF rectangleF;
							num3 = -rectangleF.X;
							num4 = 0f;
							num5 = this.Width;
							num6 = rectangleF.Height;
							num2 = 9;
							continue;
						}
						case PdfDockStyle.Right:
						{
							PdfSection section;
							RectangleF rectangleF;
							num3 = rectangleF.Width + section.ᜄ(A_1, A_0, false) - this.Width;
							num4 = 0f;
							num5 = this.Width;
							num6 = rectangleF.Height;
							num2 = 2;
							continue;
						}
						case PdfDockStyle.Fill:
						{
							num3 = 0f;
							num3 = 0f;
							RectangleF rectangleF;
							num5 = rectangleF.Width;
							num6 = rectangleF.Height;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_029D;
							default:
								if (false)
								{
								}
								num2 = 7;
								continue;
							}
							break;
						}
						default:
							num2 = 6;
							continue;
						}
						break;
					}
					case 4:
						goto IL_0298;
					case 5:
						goto IL_0101;
					case 6:
						num2 = 4;
						continue;
					case 7:
						goto IL_01F0;
					case 8:
						goto IL_0159;
					case 9:
						goto IL_00DE;
					case 11:
						goto IL_01A3;
					}
					if (A_0 == null)
					{
						num2 = 0;
					}
					else
					{
						num2 = 1;
					}
				}
				IL_0068:
				throw new ArgumentNullException(PdfNamedAction.b("\uf483\ue785\uef87\uef89", num));
				IL_00AB:
				IL_00DE:
				goto IL_029D;
				IL_0101:
				throw new ArgumentNullException(PdfNamedAction.b("\ue083\ue985\ueb87ﾉ\ue18b\ueb8dﺏ\ue691", num));
				IL_0159:
				IL_01A3:
				IL_01F0:
				IL_0298:
				IL_029D:
				bounds = new RectangleF(num3, num4, num5, num6);
				return bounds;
			}
			}
		}

		// Token: 0x04005342 RID: 21314
		private bool ᜀ;

		// Token: 0x04005343 RID: 21315
		private byte[] \u2460\u0091\u0082\u00A2;

		// Token: 0x04005344 RID: 21316
		private PdfDockStyle ᜁ;

		// Token: 0x04005345 RID: 21317
		private PdfAlignmentStyle ᜂ;

		// Token: 0x04005346 RID: 21318
		private bool[] \u25D8\u009C\u009F\u0083;

		// Token: 0x04005347 RID: 21319
		private PdfTemplate ᜃ;

		// Token: 0x04005348 RID: 21320
		private int \u25D8\u0094\u0096\u008A;

		// Token: 0x04005349 RID: 21321
		private TemplateType ᜄ;

		// Token: 0x0400534A RID: 21322
		private bool \u2460\u0081\u00A1\u009F;

		// Token: 0x0400534B RID: 21323
		private PointF ᜅ;
	}
}
