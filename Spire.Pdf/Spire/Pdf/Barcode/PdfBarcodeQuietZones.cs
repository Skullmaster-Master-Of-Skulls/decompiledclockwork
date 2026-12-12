using System;

namespace Spire.Pdf.Barcode
{
	/// <summary>
	/// Represents the Class for specifying Quiet zones around the barcode.
	/// </summary>
	// Token: 0x02000D80 RID: 3456
	public sealed class PdfBarcodeQuietZones
	{
		/// <summary>
		/// Gets or sets the quiet zones at the right side of the barcode.
		/// </summary>
		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x06006782 RID: 26498 RVA: 0x005409A4 File Offset: 0x0053F9A4
		// (set) Token: 0x06006783 RID: 26499 RVA: 0x005409E8 File Offset: 0x0053F9E8
		public float Right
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

		/// <summary>
		///  Gets or sets the quiet zones at Top of the barcode.
		/// </summary>
		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x06006784 RID: 26500 RVA: 0x00540A2C File Offset: 0x0053FA2C
		// (set) Token: 0x06006785 RID: 26501 RVA: 0x00540A70 File Offset: 0x0053FA70
		public float Top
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
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜂ = value;
			}
		}

		/// <summary>
		///  Gets or sets the quiet zones at the left side of the barcode.
		/// </summary>
		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x06006786 RID: 26502 RVA: 0x00540AB4 File Offset: 0x0053FAB4
		// (set) Token: 0x06006787 RID: 26503 RVA: 0x00540AF8 File Offset: 0x0053FAF8
		public float Left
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

		/// <summary>
		///  Gets or sets the quiet zones at bottom of the barcode.
		/// </summary>
		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x06006788 RID: 26504 RVA: 0x00540B3C File Offset: 0x0053FB3C
		// (set) Token: 0x06006789 RID: 26505 RVA: 0x00540B80 File Offset: 0x0053FB80
		public float Bottom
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

		/// <summary>
		///  Gets or sets the quiet zones around the bar code.
		/// </summary>
		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x0600678A RID: 26506 RVA: 0x00540BC4 File Offset: 0x0053FBC4
		// (set) Token: 0x0600678B RID: 26507 RVA: 0x00540C08 File Offset: 0x0053FC08
		public float All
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
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜄ = value;
				this.ᜃ = value;
				this.ᜂ = value;
				this.ᜁ = value;
			}
		}

		/// <summary>
		/// Check whether all the margin values are equal.
		/// </summary>
		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x0600678C RID: 26508 RVA: 0x00540C68 File Offset: 0x0053FC68
		public bool IsAll
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 3;
						continue;
					case 1:
						goto IL_0096;
					case 2:
						if (true)
						{
						}
						break;
					case 3:
						if (this.ᜃ == this.ᜁ)
						{
							num = 1;
							continue;
						}
						return false;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return false;
					default:
						if (false)
						{
						}
						if (this.ᜃ != this.ᜂ)
						{
							return false;
						}
						num = 0;
						break;
					}
				}
				IL_0096:
				return this.ᜃ == this.ᜄ;
			}
		}

		// Token: 0x04004F24 RID: 20260
		private const float ᜀ = 0f;

		// Token: 0x04004F25 RID: 20261
		private byte[] \u25D9\u00AB\u00AB\u009D;

		// Token: 0x04004F26 RID: 20262
		private bool[] \u2609\u00B0\u00A2\u00AE;

		// Token: 0x04004F27 RID: 20263
		private float ᜁ;

		// Token: 0x04004F28 RID: 20264
		private float ᜂ;

		// Token: 0x04004F29 RID: 20265
		private long[] \u25D9\u00A1\u009A\u0090;

		// Token: 0x04004F2A RID: 20266
		private float ᜃ;

		// Token: 0x04004F2B RID: 20267
		private float ᜄ;
	}
}
