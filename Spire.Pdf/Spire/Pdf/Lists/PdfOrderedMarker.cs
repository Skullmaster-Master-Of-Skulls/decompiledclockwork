using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Lists
{
	/// <summary>
	/// Represents marker for ordered list.
	/// </summary>
	// Token: 0x02000113 RID: 275
	public class PdfOrderedMarker : PdfMarkerBase
	{
		/// <summary>
		/// Gets or sets the list numbering style.
		/// </summary>
		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000906 RID: 2310 RVA: 0x000AD760 File Offset: 0x000AC760
		// (set) Token: 0x06000907 RID: 2311 RVA: 0x000AD7A4 File Offset: 0x000AC7A4
		public PdfNumberStyle Style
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
			}
		}

		/// <summary>
		/// Gets ar sets start number for ordered list. Default value is 1.
		/// </summary>
		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000908 RID: 2312 RVA: 0x000AD7E8 File Offset: 0x000AC7E8
		// (set) Token: 0x06000909 RID: 2313 RVA: 0x000AD82C File Offset: 0x000AC82C
		public int StartNumber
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
				return this.ᜁ;
			}
			set
			{
				int num = 18;
				if (value <= 0)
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
						if (true)
						{
						}
						throw new ArgumentException(PdfNamedAction.b("쎏\ue691\uf593\ue495\uec97몙\uf29b\ueb9d춟삡솣풥袧\ud9a9쒫솭얯\udeb1킳隵\udab7\udfb9鲻\ud9bd늿ꟁꗃ닅귇룉\ueccb뫍룏돑뫓\uf6d5\ue8d7", num));
					}
				}
				this.ᜁ = value;
			}
		}

		/// <summary>
		/// Gets or sets the delimiter.
		/// </summary>
		// Token: 0x170002BB RID: 699
		// (get) Token: 0x0600090A RID: 2314 RVA: 0x000AD894 File Offset: 0x000AC894
		// (set) Token: 0x0600090B RID: 2315 RVA: 0x000AD948 File Offset: 0x000AC948
		public string Delimiter
		{
			get
			{
				int num = 18;
				for (;;)
				{
					IL_0009:
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_009D;
						case 1:
							if (this.ᜂ == null)
							{
								num2 = 0;
								continue;
							}
							goto IL_009F;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0009;
							default:
								if (false)
								{
								}
								if (true)
								{
								}
								num2 = 1;
								continue;
							}
							break;
						}
						if (this.ᜂ == string.Empty)
						{
							goto IL_0045;
						}
						num2 = 2;
					}
				}
				IL_0045:
				return PdfNamedAction.b("뺏", num);
				IL_009D:
				goto IL_0045;
				IL_009F:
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
		/// Gets or sets the suffix of the marker.
		/// </summary>
		// Token: 0x170002BC RID: 700
		// (get) Token: 0x0600090C RID: 2316 RVA: 0x000AD98C File Offset: 0x000AC98C
		// (set) Token: 0x0600090D RID: 2317 RVA: 0x000ADA40 File Offset: 0x000ACA40
		public string Suffix
		{
			get
			{
				int num = 14;
				for (;;)
				{
					IL_0009:
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_009D;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0009;
							default:
								if (false)
								{
								}
								num2 = 2;
								continue;
							}
							break;
						case 2:
							if (this.ᜃ == string.Empty)
							{
								num2 = 0;
								continue;
							}
							goto IL_009F;
						}
						if (true)
						{
						}
						if (this.ᜃ == null)
						{
							goto IL_0043;
						}
						num2 = 1;
					}
				}
				IL_0043:
				return PdfNamedAction.b("ꊋ", num);
				IL_009D:
				goto IL_0043;
				IL_009F:
				return this.ᜃ;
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
				this.ᜃ = value;
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x0600090E RID: 2318 RVA: 0x000ADA84 File Offset: 0x000ACA84
		// (set) Token: 0x0600090F RID: 2319 RVA: 0x000ADAC8 File Offset: 0x000ACAC8
		internal int CurrentIndex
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
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜄ = value;
			}
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="style">Number style of marker.</param>
		/// <param name="delimiter">Number delimiter of marker.</param>
		/// <param name="suffix">Number suffix of marker.</param>
		/// <param name="font">Number font of marker.</param>
		// Token: 0x06000910 RID: 2320 RVA: 0x000ADB0C File Offset: 0x000ACB0C
		public PdfOrderedMarker(PdfNumberStyle style, string delimiter, string suffix, PdfFontBase font)
		{
			this.ᜀ = style;
			this.ᜂ = delimiter;
			this.ᜃ = suffix;
			base.Font = font;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="style">Number style of marker.</param>
		/// <param name="suffix">Number suffix of the marker.</param>
		/// <param name="font">Number font of marker.</param>
		// Token: 0x06000911 RID: 2321 RVA: 0x000ADB44 File Offset: 0x000ACB44
		public PdfOrderedMarker(PdfNumberStyle style, string suffix, PdfFontBase font)
			: this(style, string.Empty, suffix, font)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="style">Number style of marker.</param>
		/// <param name="font">Number font of marker.</param>
		// Token: 0x06000912 RID: 2322 RVA: 0x000ADB60 File Offset: 0x000ACB60
		public PdfOrderedMarker(PdfNumberStyle style, PdfFontBase font)
			: this(style, string.Empty, string.Empty, font)
		{
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x000ADB80 File Offset: 0x000ACB80
		internal void ᜀ(PdfCanvas A_0, PointF A_1)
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
			string text = this.ᜀ();
			A_0.DrawString(text + this.Suffix, base.Font, base.Brush, A_1);
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x000ADBE4 File Offset: 0x000ACBE4
		internal void ᜀ(PdfNewPage A_0, PointF A_1)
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
			this.ᜀ(A_0.Canvas, A_1);
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x000ADC2C File Offset: 0x000ACC2C
		internal string ᜀ()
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
			return spr\u1D47.ᜀ(this.ᜁ + this.ᜄ, this.ᜀ);
		}

		// Token: 0x04000872 RID: 2162
		private PdfNumberStyle ᜀ;

		// Token: 0x04000873 RID: 2163
		private long[] \u25D8\u00AC\u0092\u0090;

		// Token: 0x04000874 RID: 2164
		private long[] \u25D8\u0090\u00A7\u00A4;

		// Token: 0x04000875 RID: 2165
		private string[] \u25D9\u0099\u009C\u0091;

		// Token: 0x04000876 RID: 2166
		private int ᜁ = 1;

		// Token: 0x04000877 RID: 2167
		private string \u25D8\u00A5\u009F\u0081;

		// Token: 0x04000878 RID: 2168
		private string ᜂ;

		// Token: 0x04000879 RID: 2169
		private string \u2593\u007F\u0098\u00A8;

		// Token: 0x0400087A RID: 2170
		private float[] \u2609\u0093\u00AB\u0092;

		// Token: 0x0400087B RID: 2171
		private string ᜃ;

		// Token: 0x0400087C RID: 2172
		private int ᜄ;
	}
}
