using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Annotations.Appearance;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents a Base class for popup annotation which can be either in open or closed state.
	/// </summary>
	// Token: 0x020000DF RID: 223
	public class PdfPopupAnnotation : PdfAnnotation
	{
		/// <summary>
		/// Gets or sets icon style.
		/// </summary>
		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060007D6 RID: 2006 RVA: 0x000A6D78 File Offset: 0x000A5D78
		// (set) Token: 0x060007D7 RID: 2007 RVA: 0x000A6DBC File Offset: 0x000A5DBC
		public PdfPopupIcon Icon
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
				int num = 13;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0036;
						default:
							goto IL_0098;
						}
						break;
					case 1:
						this.ᜁ = value;
						base.Dictionary.ᜀ(PdfNamedAction.b("얊\uec8c\ue28e\uf490", num), this.ᜁ.ToString());
						num2 = 0;
						continue;
					}
					goto IL_0025;
					IL_0036:
					num2 = 1;
					continue;
					IL_0025:
					if (true)
					{
					}
					if (this.ᜁ != value)
					{
						goto IL_0036;
					}
					return;
				}
				IL_0098:
				if (false)
				{
				}
			}
		}

		/// <summary>
		/// Gets or sets value whether annotation is initially open or closed
		/// </summary>
		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060007D8 RID: 2008 RVA: 0x000A6E6C File Offset: 0x000A5E6C
		// (set) Token: 0x060007D9 RID: 2009 RVA: 0x000A6EB0 File Offset: 0x000A5EB0
		public bool Open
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
			set
			{
				int num = 16;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_002E;
						default:
							goto IL_0086;
						}
						break;
					case 2:
						this.ᜀ = value;
						base.Dictionary.ᜀ(PdfNamedAction.b("속\ue08f\uf791望", num), this.ᜀ);
						num2 = 0;
						continue;
					}
					goto IL_0025;
					IL_002E:
					num2 = 2;
					continue;
					IL_0025:
					if (this.ᜀ != value)
					{
						goto IL_002E;
					}
					return;
				}
				IL_0086:
				if (true)
				{
				}
				if (false)
				{
				}
			}
		}

		/// <summary>
		/// Gets or sets appearance of the annotation.
		/// </summary>
		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060007DA RID: 2010 RVA: 0x000A6F54 File Offset: 0x000A5F54
		// (set) Token: 0x060007DB RID: 2011 RVA: 0x000A6FDC File Offset: 0x000A5FDC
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
						this.ᜂ = new PdfAppearance(this);
						num = 2;
						continue;
					case 2:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0024;
						default:
							goto IL_006A;
						}
						break;
					}
					goto IL_001C;
					IL_0024:
					num = 0;
					continue;
					IL_001C:
					if (this.ᜂ == null)
					{
						goto IL_0024;
					}
					goto IL_0072;
				}
				IL_006A:
				if (false)
				{
				}
				IL_0072:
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
						this.ᜂ = value;
						num = 1;
						continue;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_002D;
						default:
							goto IL_0066;
						}
						break;
					}
					goto IL_001C;
					IL_002D:
					num = 0;
					continue;
					IL_001C:
					if (true)
					{
					}
					if (this.ᜂ != value)
					{
						goto IL_002D;
					}
					return;
				}
				IL_0066:
				if (false)
				{
				}
			}
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x060007DC RID: 2012 RVA: 0x000A7058 File Offset: 0x000A6058
		public PdfPopupAnnotation()
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="rectangle">RectangleF structure that specifies the bounds of the annotation.</param>
		// Token: 0x060007DD RID: 2013 RVA: 0x000A706C File Offset: 0x000A606C
		public PdfPopupAnnotation(RectangleF rectangle)
			: base(rectangle)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="rectangle">RectangleF structure that specifies the bounds of the annotation.</param>
		/// <param name="text">The string specifies the annotation text.</param>
		// Token: 0x060007DE RID: 2014 RVA: 0x000A7080 File Offset: 0x000A6080
		public PdfPopupAnnotation(RectangleF rectangle, string text)
		{
			int num = 18;
			base..ctor(rectangle);
			if (text == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue48f\uf791\uec93\ue295", num));
			}
			base.Text = text;
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x000A70C0 File Offset: 0x000A60C0
		protected override void Initialize()
		{
			int num = 14;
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
			base.Dictionary.ᜁ(PdfNamedAction.b("\udf8bﮍ\uf28f\ue691\ued93\ue695ﶗ", num), new spr\u2017(PdfNamedAction.b("\ud88b\ueb8d\ue88f\ue691", num)));
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x000A7138 File Offset: 0x000A6138
		protected override void Save()
		{
			int num = 2;
			for (;;)
			{
				base.Save();
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00BF;
						default:
							if (false)
							{
							}
							if (this.ᜂ.Normal != null)
							{
								num2 = 2;
								continue;
							}
							return;
						}
						break;
					case 1:
						if (this.ᜂ != null)
						{
							num2 = 4;
							continue;
						}
						return;
					case 2:
						goto IL_00BF;
					case 3:
						return;
					case 4:
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					break;
					IL_00BF:
					base.Dictionary.ᜀ(PdfNamedAction.b("셿튁", num), this.ᜂ);
					num2 = 3;
				}
			}
		}

		// Token: 0x04000737 RID: 1847
		private new bool ᜀ;

		// Token: 0x04000738 RID: 1848
		private string[] \u2609\u0089\u00A1\u008E;

		// Token: 0x04000739 RID: 1849
		private int \u2593\u0087\u00A7\u009F;

		// Token: 0x0400073A RID: 1850
		private byte[] \u2593\u009C\u00A1\u0096;

		// Token: 0x0400073B RID: 1851
		private float[] \u25D9\u008F\u0098\u00AC;

		// Token: 0x0400073C RID: 1852
		private int \u2609\u009F\u00A4\u009D;

		// Token: 0x0400073D RID: 1853
		private new PdfPopupIcon ᜁ;

		// Token: 0x0400073E RID: 1854
		private long \u2460\u0092\u0086\u00A1;

		// Token: 0x0400073F RID: 1855
		private PdfAppearance ᜂ;
	}
}
