using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Lists
{
	/// <summary>
	/// Represents bullet for the list.
	/// </summary>
	// Token: 0x02000121 RID: 289
	public class PdfMarker : PdfMarkerBase
	{
		/// <summary>
		/// Gets or sets template of the marker.
		/// </summary>
		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x0600097E RID: 2430 RVA: 0x000AF888 File Offset: 0x000AE888
		// (set) Token: 0x0600097F RID: 2431 RVA: 0x000AF8CC File Offset: 0x000AE8CC
		public PdfTemplate Template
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
			set
			{
				int num = 0;
				if (value != null)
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
						this.ᜃ = value;
						this.ᜁ = PdfUnorderedMarkerStyle.CustomTemplate;
						return;
					}
				}
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\u0a7d\ue57f\uef81\uf483\uea85\ue987ﺉ\ue98b", num));
			}
		}

		/// <summary>
		/// Gets or sets image of the marker.
		/// </summary>
		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000980 RID: 2432 RVA: 0x000AF938 File Offset: 0x000AE938
		// (set) Token: 0x06000981 RID: 2433 RVA: 0x000AF97C File Offset: 0x000AE97C
		public PdfImage Image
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
				int num = 13;
				if (value != null)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_000C;
					}
					if (true)
					{
					}
					if (false)
					{
					}
					this.ᜂ = value;
					this.ᜁ = PdfUnorderedMarkerStyle.CustomImage;
					return;
				}
				IL_000C:
				throw new ArgumentNullException(PdfNamedAction.b("\ue28a\ue08c\uee8e\uf690\uf692", num));
			}
		}

		/// <summary>
		/// Gets or sets marker text.
		/// </summary>
		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000982 RID: 2434 RVA: 0x000AF9E8 File Offset: 0x000AE9E8
		// (set) Token: 0x06000983 RID: 2435 RVA: 0x000AFA2C File Offset: 0x000AEA2C
		public string Text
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
				int num = 15;
				if (value != null)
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
						this.ᜀ = value;
						this.ᜁ = PdfUnorderedMarkerStyle.CustomString;
						return;
					}
				}
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("歷\uea8e\ue990\ue792", num));
			}
		}

		/// <summary>
		/// Gets or sets the style.
		/// </summary>
		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000984 RID: 2436 RVA: 0x000AFA98 File Offset: 0x000AEA98
		// (set) Token: 0x06000985 RID: 2437 RVA: 0x000AFADC File Offset: 0x000AEADC
		public PdfUnorderedMarkerStyle Style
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
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜁ = value;
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000986 RID: 2438 RVA: 0x000AFB20 File Offset: 0x000AEB20
		// (set) Token: 0x06000987 RID: 2439 RVA: 0x000AFB64 File Offset: 0x000AEB64
		internal SizeF Size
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

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000988 RID: 2440 RVA: 0x000AFBA8 File Offset: 0x000AEBA8
		// (set) Token: 0x06000989 RID: 2441 RVA: 0x000AFBEC File Offset: 0x000AEBEC
		internal PdfFontBase UnicodeFont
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
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="text">The text of the marker.</param>
		/// <param name="font">Marker font.</param>
		// Token: 0x0600098A RID: 2442 RVA: 0x000AFC30 File Offset: 0x000AEC30
		public PdfMarker(string text, PdfFontBase font)
		{
			base.Font = font;
			this.Text = text;
			this.ᜁ = PdfUnorderedMarkerStyle.CustomString;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="style">The style of the marker.</param>
		// Token: 0x0600098B RID: 2443 RVA: 0x000AFC58 File Offset: 0x000AEC58
		public PdfMarker(PdfUnorderedMarkerStyle style)
		{
			this.ᜁ = style;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="image">The image of the marker.</param>
		// Token: 0x0600098C RID: 2444 RVA: 0x000AFC74 File Offset: 0x000AEC74
		public PdfMarker(PdfImage image)
		{
			this.Image = image;
			this.ᜁ = PdfUnorderedMarkerStyle.CustomImage;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="template">Template of the marker.</param>
		// Token: 0x0600098D RID: 2445 RVA: 0x000AFC98 File Offset: 0x000AEC98
		public PdfMarker(PdfTemplate template)
		{
			this.Template = template;
			this.ᜁ = PdfUnorderedMarkerStyle.CustomTemplate;
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x000AFCBC File Offset: 0x000AECBC
		internal void ᜀ(PdfCanvas A_0, PointF A_1, PdfBrush A_2, PdfPen A_3)
		{
			PdfTemplate pdfTemplate;
			for (;;)
			{
				pdfTemplate = new PdfTemplate(this.ᜄ);
				PdfUnorderedMarkerStyle pdfUnorderedMarkerStyle = this.ᜁ;
				int num = 7;
				for (;;)
				{
					PointF empty;
					switch (num)
					{
					case 0:
						goto IL_0107;
					case 1:
						if (A_3 != null)
						{
							num = 8;
							continue;
						}
						goto IL_0107;
					case 2:
						goto IL_00F5;
					case 3:
						goto IL_012D;
					case 4:
						num = 6;
						continue;
					case 5:
						goto IL_0162;
					case 6:
						empty = PointF.Empty;
						num = 1;
						continue;
					case 7:
						switch (pdfUnorderedMarkerStyle)
						{
						case PdfUnorderedMarkerStyle.CustomImage:
							pdfTemplate.Graphics.DrawImage(this.ᜂ, 1f, 1f, this.ᜄ.Width - 2f, this.ᜄ.Height - 2f);
							num = 2;
							continue;
						case PdfUnorderedMarkerStyle.CustomTemplate:
							pdfTemplate = new PdfTemplate(this.ᜄ);
							pdfTemplate.Graphics.DrawTemplate(this.ᜃ, PointF.Empty, this.ᜄ);
							num = 5;
							continue;
						default:
							num = 4;
							continue;
						}
						break;
					case 8:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0122;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							empty.X += A_3.Width;
							empty.Y += A_3.Width;
							num = 0;
							continue;
						}
						break;
					}
					break;
					IL_0122:
					num = 3;
					continue;
					IL_0107:
					pdfTemplate.Graphics.DrawString(this.ᜀ(), this.ᜅ, A_3, A_2, empty);
					goto IL_0122;
				}
			}
			IL_00F5:
			IL_012D:
			IL_0162:
			A_0.DrawTemplate(pdfTemplate, A_1);
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x000AFE7C File Offset: 0x000AEE7C
		internal void ᜀ(PdfNewPage A_0, PointF A_1, PdfBrush A_2, PdfPen A_3)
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
			this.ᜀ(A_0.Canvas, A_1, A_2, A_3);
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x000AFEC8 File Offset: 0x000AEEC8
		internal string ᜀ()
		{
			int num = 9;
			string text;
			for (;;)
			{
				text = string.Empty;
				PdfUnorderedMarkerStyle pdfUnorderedMarkerStyle = this.ᜁ;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_008A:
					text = PdfNamedAction.b("\uda86", num);
					if (true)
					{
					}
					num2 = 1;
					break;
				default:
					if (false)
					{
					}
					num2 = 5;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return text;
					case 1:
						return text;
					case 2:
						num2 = 0;
						continue;
					case 3:
						return text;
					case 4:
						return text;
					case 5:
						switch (pdfUnorderedMarkerStyle)
						{
						case PdfUnorderedMarkerStyle.Disk:
							text = PdfNamedAction.b("\ueb86", num);
							num2 = 3;
							continue;
						case PdfUnorderedMarkerStyle.Square:
							text = PdfNamedAction.b("\ue986", num);
							num2 = 6;
							continue;
						case PdfUnorderedMarkerStyle.Asterisk:
							goto IL_008A;
						case PdfUnorderedMarkerStyle.Circle:
							text = PdfNamedAction.b("\uea86", num);
							num2 = 4;
							continue;
						default:
							num2 = 2;
							continue;
						}
						break;
					case 6:
						return text;
					}
					break;
				}
			}
			return text;
		}

		// Token: 0x040008C1 RID: 2241
		private string ᜀ;

		// Token: 0x040008C2 RID: 2242
		private int[] \u2593\u009F\u0094\u0085;

		// Token: 0x040008C3 RID: 2243
		private PdfUnorderedMarkerStyle ᜁ;

		// Token: 0x040008C4 RID: 2244
		private PdfImage ᜂ;

		// Token: 0x040008C5 RID: 2245
		private PdfTemplate ᜃ;

		// Token: 0x040008C6 RID: 2246
		private SizeF ᜄ;

		// Token: 0x040008C7 RID: 2247
		private PdfFontBase ᜅ;
	}
}
