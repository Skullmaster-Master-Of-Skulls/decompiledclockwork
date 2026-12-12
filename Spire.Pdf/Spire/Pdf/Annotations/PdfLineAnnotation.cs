using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents a line annotation. 
	/// </summary>
	// Token: 0x020000D5 RID: 213
	public class PdfLineAnnotation : PdfAnnotation
	{
		/// <summary>
		/// Gets or sets whether the line annotation caption should be displayed.
		/// </summary>
		/// <value><c>true</c> if the line caption should be displayed, otherwise <c>false</c>.</value>
		// Token: 0x17000225 RID: 549
		// (get) Token: 0x0600073F RID: 1855 RVA: 0x000A2148 File Offset: 0x000A1148
		// (set) Token: 0x06000740 RID: 1856 RVA: 0x000A218C File Offset: 0x000A118C
		public bool LineCaption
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
		/// Gets or sets Leader Line 
		/// </summary>
		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000741 RID: 1857 RVA: 0x000A21D0 File Offset: 0x000A11D0
		// (set) Token: 0x06000742 RID: 1858 RVA: 0x000A2214 File Offset: 0x000A1214
		public int LeaderLine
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
				return this.ᜈ;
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
					case 2:
						this.ᜈ = value;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0024;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num = 0;
							continue;
						}
						break;
					}
					goto IL_001C;
					IL_0024:
					num = 2;
					continue;
					IL_001C:
					if (this.ᜇ != 0)
					{
						goto IL_0024;
					}
					break;
				}
			}
		}

		/// <summary>
		/// Gets or sets Leader Line Extension
		/// </summary>
		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000743 RID: 1859 RVA: 0x000A2290 File Offset: 0x000A1290
		// (set) Token: 0x06000744 RID: 1860 RVA: 0x000A22D4 File Offset: 0x000A12D4
		public int LeaderLineExt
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

		/// <summary>
		/// Gets or sets Border style of the Line Annotation.
		/// </summary>
		/// <value>A  enumeration member specifying the border style for the line.</value>
		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000745 RID: 1861 RVA: 0x000A2318 File Offset: 0x000A1318
		// (set) Token: 0x06000746 RID: 1862 RVA: 0x000A235C File Offset: 0x000A135C
		public LineBorder lineBorder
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
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜂ = value;
			}
		}

		/// <summary>
		/// Gets or sets the style used for the beginning of the line. 
		/// </summary>
		/// <value>A  enumeration member specifying the begin style for the line.</value>
		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000747 RID: 1863 RVA: 0x000A23A0 File Offset: 0x000A13A0
		// (set) Token: 0x06000748 RID: 1864 RVA: 0x000A23E4 File Offset: 0x000A13E4
		public PdfLineEndingStyle BeginLineStyle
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
						return;
					case 2:
						this.ᜀ = value;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0025;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num = 0;
							continue;
						}
						break;
					}
					goto IL_001C;
					IL_0025:
					num = 2;
					continue;
					IL_001C:
					if (this.ᜀ != value)
					{
						goto IL_0025;
					}
					break;
				}
			}
		}

		/// <summary>
		/// Gets or sets the style used for the end of the line. 
		/// </summary>
		/// <value>A  enumeration member specifying the end style for the line.</value>
		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000749 RID: 1865 RVA: 0x000A2460 File Offset: 0x000A1460
		// (set) Token: 0x0600074A RID: 1866 RVA: 0x000A24A4 File Offset: 0x000A14A4
		public PdfLineEndingStyle EndLineStyle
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
				return this.ᜁ;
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
							goto IL_0051;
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
						goto IL_0051;
					case 2:
						return;
					}
					if (this.ᜁ != value)
					{
						num = 1;
						continue;
					}
					break;
					IL_0051:
					this.ᜁ = value;
					num = 2;
				}
			}
		}

		/// <summary>
		/// Gets or sets the line caption text type.
		/// </summary>
		/// <value>A  enumeration member specifying the line caption type.</value>
		// Token: 0x1700022B RID: 555
		// (get) Token: 0x0600074B RID: 1867 RVA: 0x000A2520 File Offset: 0x000A1520
		// (set) Token: 0x0600074C RID: 1868 RVA: 0x000A2564 File Offset: 0x000A1564
		public PdfLineCaptionType CaptionType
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
				return this.m_captionType;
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
				this.m_captionType = value;
			}
		}

		/// <summary>
		/// Gets or sets LineIntent
		/// </summary>
		// Token: 0x1700022C RID: 556
		// (get) Token: 0x0600074D RID: 1869 RVA: 0x000A25A8 File Offset: 0x000A15A8
		// (set) Token: 0x0600074E RID: 1870 RVA: 0x000A25EC File Offset: 0x000A15EC
		public PdfLineIntent LineIntent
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
				return this.ᜊ;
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
				this.ᜊ = value;
			}
		}

		/// <summary>
		/// Gets or sets Inner Color of the PdfLine
		/// </summary>
		// Token: 0x1700022D RID: 557
		// (get) Token: 0x0600074F RID: 1871 RVA: 0x000A2630 File Offset: 0x000A1630
		// (set) Token: 0x06000750 RID: 1872 RVA: 0x000A2674 File Offset: 0x000A1674
		public PdfRGBColor InnerLineColor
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
				this.ᜅ = value;
			}
		}

		/// <summary>
		/// Gets or sets Background Color of the PdfLine
		/// </summary>
		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000751 RID: 1873 RVA: 0x000A26B8 File Offset: 0x000A16B8
		// (set) Token: 0x06000752 RID: 1874 RVA: 0x000A26FC File Offset: 0x000A16FC
		public PdfRGBColor BackColor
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
				return this.ᜆ;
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
				this.ᜆ = value;
			}
		}

		/// <summary>
		/// Initializes new instance of  class.
		/// </summary>
		/// <param name="linePoints">The line points.</param>
		// Token: 0x06000753 RID: 1875 RVA: 0x000A2740 File Offset: 0x000A1740
		public PdfLineAnnotation(int[] linePoints)
		{
			this.ᜃ = new spr\u2077(linePoints);
		}

		/// <summary>
		/// Initializes new instance of  class.
		/// </summary>
		/// <param name="linePoints">The line points.</param>
		/// <param name="text">The line caption text.</param>
		// Token: 0x06000754 RID: 1876 RVA: 0x000A276C File Offset: 0x000A176C
		public PdfLineAnnotation(int[] linePoints, string text)
		{
			this.ᜃ = new spr\u2077(linePoints);
			base.Text = text;
		}

		/// <summary>
		/// Initializes new instance of  class.
		/// </summary>
		/// <param name="rectangle">Bounds of the annotation.</param>
		// Token: 0x06000755 RID: 1877 RVA: 0x000A27A0 File Offset: 0x000A17A0
		public PdfLineAnnotation(RectangleF rectangle)
			: base(rectangle)
		{
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x000A27C0 File Offset: 0x000A17C0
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
			base.Dictionary.ᜁ(PdfNamedAction.b("\ud88a\uf88c\ued8e\ue590\uea92\ue594\uf296", num), new spr\u2017(PdfNamedAction.b("잊\ue48c\ue18e\uf490", num)));
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x000A2838 File Offset: 0x000A1838
		protected override void Save()
		{
			int num = 3;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			base.Save();
			this.ᜄ = new spr\u2077();
			this.ᜄ.ᜀ(0, new spr\u2017(this.BeginLineStyle));
			this.ᜄ.ᜀ(1, new spr\u2017(this.EndLineStyle));
			base.Dictionary.ᜁ(PdfNamedAction.b("춀욂", num), this.ᜄ);
			base.Dictionary.ᜁ(PdfNamedAction.b("춀", num), this.ᜃ);
			base.Dictionary.ᜀ(PdfNamedAction.b("쎀킂", num), this.ᜂ);
			float num2 = (float)this.InnerLineColor.R / 255f;
			float num3 = (float)this.InnerLineColor.G / 255f;
			float num4 = (float)this.InnerLineColor.B / 255f;
			spr\u2077 spr_u = new spr\u2077();
			spr_u.ᜀ(0, new spr\u22BC(num2));
			spr_u.ᜀ(1, new spr\u22BC(num3));
			spr_u.ᜀ(2, new spr\u22BC(num4));
			base.Dictionary.ᜁ(PdfNamedAction.b("좀삂", num), spr_u);
			spr\u2077 spr_u2 = new spr\u2077();
			spr_u2.ᜀ(0, new spr\u22BC((float)this.ᜆ.R / 255f));
			spr_u2.ᜀ(1, new spr\u22BC((float)this.ᜆ.G / 255f));
			spr_u2.ᜀ(2, new spr\u22BC((float)this.ᜆ.B / 255f));
			base.Dictionary.ᜀ(PdfNamedAction.b("슀", num), new spr\u2077(spr_u2));
			base.Dictionary.ᜁ(PdfNamedAction.b("좀힂", num), new spr\u2017(this.ᜊ));
			base.Dictionary.ᜁ(PdfNamedAction.b("춀쾂삄", num), new spr\u22BC(this.ᜇ));
			base.Dictionary.ᜁ(PdfNamedAction.b("춀쾂", num), new spr\u22BC(this.ᜈ));
			base.Dictionary.ᜁ(PdfNamedAction.b("슀펂", num), new spr\u2017(this.m_captionType));
			base.Dictionary.ᜁ(PdfNamedAction.b("슀\ue282\uf584", num), new spr\u1DD5(this.ᜉ));
		}

		// Token: 0x040006E2 RID: 1762
		private new PdfLineEndingStyle ᜀ;

		// Token: 0x040006E3 RID: 1763
		private new PdfLineEndingStyle ᜁ;

		// Token: 0x040006E4 RID: 1764
		private LineBorder ᜂ = new LineBorder();

		// Token: 0x040006E5 RID: 1765
		internal spr\u2077 ᜃ;

		// Token: 0x040006E6 RID: 1766
		private int \u2609\u0095\u00A1\u00A2;

		// Token: 0x040006E7 RID: 1767
		internal spr\u2077 ᜄ;

		// Token: 0x040006E8 RID: 1768
		private PdfRGBColor ᜅ;

		// Token: 0x040006E9 RID: 1769
		private long \u2460\u008A\u0092\u008F;

		// Token: 0x040006EA RID: 1770
		private long \u2460\u0099\u00AE\u009D;

		// Token: 0x040006EB RID: 1771
		private PdfRGBColor ᜆ;

		// Token: 0x040006EC RID: 1772
		private int ᜇ;

		// Token: 0x040006ED RID: 1773
		private int \u2609\u0083\u00AC\u0089;

		// Token: 0x040006EE RID: 1774
		private int ᜈ;

		// Token: 0x040006EF RID: 1775
		private bool ᜉ;

		// Token: 0x040006F0 RID: 1776
		private PdfLineIntent ᜊ;

		/// <summary>
		/// To specifying Caption Type
		/// </summary>
		// Token: 0x040006F1 RID: 1777
		public PdfLineCaptionType m_captionType;
	}
}
