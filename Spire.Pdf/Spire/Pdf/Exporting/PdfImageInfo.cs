using System;
using System.Drawing;

namespace Spire.Pdf.Exporting
{
	/// <summary>
	/// Represents the utility class to store information about Images and its location.
	/// </summary>
	// Token: 0x02000006 RID: 6
	public class PdfImageInfo
	{
		// Token: 0x06000010 RID: 16 RVA: 0x00039080 File Offset: 0x00038080
		internal PdfImageInfo()
		{
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00039094 File Offset: 0x00038094
		internal PdfImageInfo(RectangleF A_0, Image A_1, int A_2)
		{
			this.ᜀ = A_0;
			this.ᜁ = A_1;
			this.ᜂ = A_2;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000390BC File Offset: 0x000380BC
		internal PdfImageInfo(RectangleF A_0, Image A_1, int A_2, string A_3)
		{
			this.ᜀ = A_0;
			this.ᜁ = A_1;
			this.ᜂ = A_2;
			this.ᜃ = A_3;
		}

		/// <summary>
		/// Gets the Image Boundary location.
		/// </summary>
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000013 RID: 19 RVA: 0x000390EC File Offset: 0x000380EC
		// (set) Token: 0x06000014 RID: 20 RVA: 0x00039130 File Offset: 0x00038130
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
				return this.ᜀ;
			}
			internal set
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
		/// Gets the Image.
		/// </summary>
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00039174 File Offset: 0x00038174
		// (set) Token: 0x06000016 RID: 22 RVA: 0x000391B8 File Offset: 0x000381B8
		public Image Image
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
			internal set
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
				this.ᜁ = value;
			}
		}

		/// <summary>
		/// Gets the Image index.
		/// </summary>
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000017 RID: 23 RVA: 0x000391FC File Offset: 0x000381FC
		// (set) Token: 0x06000018 RID: 24 RVA: 0x00039240 File Offset: 0x00038240
		public int Index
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
			internal set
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

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00039284 File Offset: 0x00038284
		// (set) Token: 0x0600001A RID: 26 RVA: 0x000392C8 File Offset: 0x000382C8
		internal string Name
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

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001B RID: 27 RVA: 0x0003930C File Offset: 0x0003830C
		// (set) Token: 0x0600001C RID: 28 RVA: 0x00039350 File Offset: 0x00038350
		internal bool IsImageExtracted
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

		// Token: 0x0400001C RID: 28
		private byte \u2460\u0086\u008A\u0083;

		// Token: 0x0400001D RID: 29
		private bool \u2609\u00A9\u00B0\u00A3;

		// Token: 0x0400001E RID: 30
		private RectangleF ᜀ;

		// Token: 0x0400001F RID: 31
		private int[] \u2609\u009D\u009A\u008E;

		// Token: 0x04000020 RID: 32
		private Image ᜁ;

		// Token: 0x04000021 RID: 33
		private int ᜂ;

		// Token: 0x04000022 RID: 34
		private string ᜃ;

		// Token: 0x04000023 RID: 35
		private bool ᜄ;
	}
}
