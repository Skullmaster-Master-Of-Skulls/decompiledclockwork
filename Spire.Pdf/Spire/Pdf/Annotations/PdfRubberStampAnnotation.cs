using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Annotations.Appearance;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents the Rubber Stamp annotation for a PDF document.
	/// </summary>
	// Token: 0x020000B0 RID: 176
	public class PdfRubberStampAnnotation : PdfAnnotation
	{
		/// <summary>
		/// Gets or sets the annotation's icon. 
		/// </summary>        
		/// <value>A  enumeration member specifying the icon for the annotation when it is displayed in closed state. </value>
		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000648 RID: 1608 RVA: 0x0009AFA0 File Offset: 0x00099FA0
		// (set) Token: 0x06000649 RID: 1609 RVA: 0x0009AFE4 File Offset: 0x00099FE4
		public PdfRubberStampAnnotationIcon Icon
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
				int num = 11;
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜀ = value;
				base.Dictionary.ᜀ(PdfNamedAction.b("있\uea8a\ue08c\uea8e", num), this.ᜀ.ToString());
			}
		}

		/// <summary>
		/// Gets or sets appearance of the annotation.
		/// </summary>
		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x0600064A RID: 1610 RVA: 0x0009B058 File Offset: 0x0009A058
		// (set) Token: 0x0600064B RID: 1611 RVA: 0x0009B0E0 File Offset: 0x0009A0E0
		public PdfAppearance Appearance
		{
			get
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0070;
					case 2:
						this.ᜁ = new PdfAppearance(this);
						if (true)
						{
						}
						num = 0;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0070;
					default:
						if (false)
						{
						}
						if (this.ᜁ != null)
						{
							goto IL_0072;
						}
						num = 2;
						break;
					}
				}
				IL_0070:
				IL_0072:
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
						if (true)
						{
						}
						num = 1;
						continue;
					case 1:
						return;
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
						if (this.ᜁ == value)
						{
							return;
						}
						num = 0;
						break;
					}
				}
			}
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x0600064C RID: 1612 RVA: 0x0009B15C File Offset: 0x0009A15C
		public PdfRubberStampAnnotation()
		{
			this.ᜀ = PdfRubberStampAnnotationIcon.Draft;
			base..ctor();
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// <param name="rectangle">RectangleF structure that specifies the bounds of the annotation.</param>
		/// </summary>
		// Token: 0x0600064D RID: 1613 RVA: 0x0009B178 File Offset: 0x0009A178
		public PdfRubberStampAnnotation(RectangleF rectangle)
		{
			this.ᜀ = PdfRubberStampAnnotationIcon.Draft;
			base..ctor(rectangle);
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="rectangle">RectangleF structure that specifies the bounds of the annotation.</param>
		/// <param name="text">Text of the rubber stamp annotation.</param>
		// Token: 0x0600064E RID: 1614 RVA: 0x0009B194 File Offset: 0x0009A194
		public PdfRubberStampAnnotation(RectangleF rectangle, string text)
		{
			int num = 19;
			this.ᜀ = PdfRubberStampAnnotationIcon.Draft;
			base..ctor(rectangle);
			if (text == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue590\uf692\ued94\ue396", num));
			}
			base.Text = text;
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x0009B1D8 File Offset: 0x0009A1D8
		protected override void Initialize()
		{
			int num = 0;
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
			base.Dictionary.ᜁ(PdfNamedAction.b("\u2d7d\uf57f\ue081\uf083ﾅ\uf887\uef89", num), new spr\u2017(PdfNamedAction.b("\u2d7d\uf47f\ue381\ue983\uf685", num)));
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0009B250 File Offset: 0x0009A250
		protected override void Save()
		{
			int num = 17;
			for (;;)
			{
				IL_0025:
				base.Save();
				for (;;)
				{
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (this.ᜁ.Normal != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_00A2;
						case 1:
							base.Dictionary.ᜀ(PdfNamedAction.b("캎손", num), this.ᜁ);
							num2 = 3;
							continue;
						case 2:
							if (this.ᜁ != null)
							{
								if (true)
								{
								}
								num2 = 4;
								continue;
							}
							goto IL_00A2;
						case 3:
							goto IL_007E;
						case 4:
							num2 = 0;
							continue;
						}
						goto IL_0025;
					}
					IL_00A2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						goto IL_00B8;
					}
					IL_007E:
					goto IL_00A2;
				}
			}
			IL_00B8:
			if (false)
			{
			}
		}

		// Token: 0x04000605 RID: 1541
		private string \u2460\u00A9\u0084ª;

		// Token: 0x04000606 RID: 1542
		private float \u2460\u009A\u008A\u0080;

		// Token: 0x04000607 RID: 1543
		private new PdfRubberStampAnnotationIcon ᜀ;

		// Token: 0x04000608 RID: 1544
		private long \u2609\u00AC\u00A7\u0093;

		// Token: 0x04000609 RID: 1545
		private new PdfAppearance ᜁ;
	}
}
