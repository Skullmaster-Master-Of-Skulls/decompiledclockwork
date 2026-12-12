using System;
using System.Drawing;
using Spire.Xls.Core;
using Spire.Xls.Core.Spreadsheet;

namespace Spire.Xls
{
	// Token: 0x02000064 RID: 100
	public class ExcelFont : IFont
	{
		// Token: 0x06000B24 RID: 2852 RVA: 0x00070330 File Offset: 0x0006F330
		internal ExcelFont(IFont A_0)
		{
			this.ᜀ = A_0;
		}

		/// <summary>
		/// True if the font style is italic. Read / write Boolean.
		/// </summary>
		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06000B25 RID: 2853 RVA: 0x0007034C File Offset: 0x0006F34C
		// (set) Token: 0x06000B26 RID: 2854 RVA: 0x00070394 File Offset: 0x0006F394
		public bool IsItalic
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
				return this.ᜀ.IsItalic;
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
				this.ᜀ.IsItalic = value;
			}
		}

		/// <summary>
		/// Returns or sets the primary excel color of the object.
		/// </summary>
		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06000B27 RID: 2855 RVA: 0x000703DC File Offset: 0x0006F3DC
		// (set) Token: 0x06000B28 RID: 2856 RVA: 0x00070424 File Offset: 0x0006F424
		public ExcelColors KnownColor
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
				return this.ᜀ.KnownColor;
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
				this.ᜀ.KnownColor = value;
			}
		}

		/// <summary>
		/// Returns or sets the primary color of the font.
		/// </summary>
		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06000B29 RID: 2857 RVA: 0x0007046C File Offset: 0x0006F46C
		// (set) Token: 0x06000B2A RID: 2858 RVA: 0x000704B4 File Offset: 0x0006F4B4
		public Color Color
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
				return this.ᜀ.Color;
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
				this.ᜀ.Color = value;
			}
		}

		/// <summary>
		/// True if the font is bold.
		/// </summary>
		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06000B2B RID: 2859 RVA: 0x000704FC File Offset: 0x0006F4FC
		// (set) Token: 0x06000B2C RID: 2860 RVA: 0x00070544 File Offset: 0x0006F544
		public bool IsBold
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
				return this.ᜀ.IsBold;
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
				this.ᜀ.IsBold = value;
			}
		}

		/// <summary>
		/// Returns or sets the font name. Read / write string.
		/// </summary>
		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06000B2D RID: 2861 RVA: 0x0007058C File Offset: 0x0006F58C
		// (set) Token: 0x06000B2E RID: 2862 RVA: 0x000705D4 File Offset: 0x0006F5D4
		public string FontName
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
				return this.ᜀ.FontName;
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
				this.ᜀ.FontName = value;
			}
		}

		/// <summary>
		/// Returns or sets the size of the font. Read / write integer.
		/// </summary>
		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06000B2F RID: 2863 RVA: 0x0007061C File Offset: 0x0006F61C
		// (set) Token: 0x06000B30 RID: 2864 RVA: 0x00070664 File Offset: 0x0006F664
		public double Size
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
				return this.ᜀ.Size;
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
				this.ᜀ.Size = value;
			}
		}

		/// <summary>
		/// True if the font is struck through with a horizontal line.
		/// Read / write Boolean
		/// </summary>
		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000B31 RID: 2865 RVA: 0x000706AC File Offset: 0x0006F6AC
		// (set) Token: 0x06000B32 RID: 2866 RVA: 0x000706F4 File Offset: 0x0006F6F4
		public bool IsStrikethrough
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
				return this.ᜀ.IsStrikethrough;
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
				this.ᜀ.IsStrikethrough = value;
			}
		}

		/// <summary>
		/// True if the font is formatted as subscript.
		/// False by default. Read / write Boolean.
		/// </summary>
		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000B33 RID: 2867 RVA: 0x0007073C File Offset: 0x0006F73C
		// (set) Token: 0x06000B34 RID: 2868 RVA: 0x00070784 File Offset: 0x0006F784
		public bool IsSubscript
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
				return this.ᜀ.IsSubscript;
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
				this.ᜀ.IsSubscript = value;
			}
		}

		/// <summary>
		/// True if the font is formatted as superscript. False by default.
		/// Read/write Boolean
		/// </summary>
		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000B35 RID: 2869 RVA: 0x000707CC File Offset: 0x0006F7CC
		// (set) Token: 0x06000B36 RID: 2870 RVA: 0x00070814 File Offset: 0x0006F814
		public bool IsSuperscript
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
				return this.ᜀ.IsSuperscript;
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
				this.ᜀ.IsSuperscript = value;
			}
		}

		/// <summary>
		/// Indicates whether color is automatically selected. Read-only.
		/// </summary>
		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000B37 RID: 2871 RVA: 0x0007085C File Offset: 0x0006F85C
		public bool IsAutoColor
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
				return this.ᜀ.IsAutoColor;
			}
		}

		/// <summary>
		/// Returns or sets the type of underline applied to the font. 
		/// </summary>
		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000B38 RID: 2872 RVA: 0x000708A4 File Offset: 0x0006F8A4
		// (set) Token: 0x06000B39 RID: 2873 RVA: 0x000708EC File Offset: 0x0006F8EC
		public FontUnderlineType Underline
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
				return this.ᜀ.Underline;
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
				this.ᜀ.Underline = value;
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06000B3A RID: 2874 RVA: 0x00070934 File Offset: 0x0006F934
		internal XlsFont Wrapped
		{
			get
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0035;
				}
				if (false)
				{
				}
				if (!(this.ᜀ is FontWrapper))
				{
					return null;
				}
				IL_0035:
				if (true)
				{
				}
				return ((FontWrapper)this.ᜀ).Wrapped;
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06000B3B RID: 2875 RVA: 0x00070990 File Offset: 0x0006F990
		internal IFont Wrapper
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
				return this.ᜀ;
			}
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06000B3C RID: 2876 RVA: 0x000709D4 File Offset: 0x0006F9D4
		internal XlsFont Font
		{
			get
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0035;
				}
				if (false)
				{
				}
				if (!(this.ᜀ is FontWrapper))
				{
					return null;
				}
				IL_0035:
				if (true)
				{
				}
				return ((FontWrapper)this.ᜀ).Font;
			}
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06000B3D RID: 2877 RVA: 0x00070A30 File Offset: 0x0006FA30
		// (set) Token: 0x06000B3E RID: 2878 RVA: 0x00070A78 File Offset: 0x0006FA78
		public FontVertialAlignmentType VerticalAlignment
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
				return this.ᜀ.VerticalAlignment;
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
				this.ᜀ.VerticalAlignment = value;
			}
		}

		/// <summary>
		/// Generates system font object.
		/// </summary>
		/// <returns>Font object.</returns>
		// Token: 0x06000B3F RID: 2879 RVA: 0x00070AC0 File Offset: 0x0006FAC0
		public Font GenerateNativeFont()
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
			return this.ᜀ.GenerateNativeFont();
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06000B40 RID: 2880 RVA: 0x00070B08 File Offset: 0x0006FB08
		public object Parent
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
				return this.ᜀ.Parent;
			}
		}

		// Token: 0x06000B41 RID: 2881 RVA: 0x00070B50 File Offset: 0x0006FB50
		public void BeginUpdate()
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
			this.ᜀ.BeginUpdate();
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x00070B98 File Offset: 0x0006FB98
		public void EndUpdate()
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
			this.ᜀ.EndUpdate();
		}

		// Token: 0x04000257 RID: 599
		private string \u2609\u009F\u00AE\u0084;

		// Token: 0x04000258 RID: 600
		private int \u2593\u00AB\u00A3\u0083;

		// Token: 0x04000259 RID: 601
		private long \u2593\u00A4\u009A\u009C;

		// Token: 0x0400025A RID: 602
		private string[] \u2609\u0086\u0098\u009C;

		// Token: 0x0400025B RID: 603
		private int[] \u2609\u00A1\u0098\u00A0;

		// Token: 0x0400025C RID: 604
		private bool[] \u2609\u0086\u00AD\u0098;

		// Token: 0x0400025D RID: 605
		private IFont ᜀ;
	}
}
