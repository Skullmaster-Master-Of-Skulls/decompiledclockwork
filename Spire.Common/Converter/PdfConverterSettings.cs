using System;
using System.Runtime.CompilerServices;
using Spire.Pdf;

namespace Spire.Xls.Converter
{
	// Token: 0x02000024 RID: 36
	public class PdfConverterSettings
	{
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x00014ADC File Offset: 0x00012CDC
		public static PdfConverterSettings Default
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
				return new PdfConverterSettings
				{
					EmbedFonts = true,
					DisplayGridLines = PdfConverterSettings.GridLinesDisplayStyle.Invisible
				};
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x00014B2C File Offset: 0x00012D2C
		// (set) Token: 0x060000F7 RID: 247 RVA: 0x00014B70 File Offset: 0x00012D70
		public PdfConverterSettings.GridLinesDisplayStyle DisplayGridLines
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
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜀ = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x00014BB4 File Offset: 0x00012DB4
		// (set) Token: 0x060000F9 RID: 249 RVA: 0x00014BF8 File Offset: 0x00012DF8
		public bool EmbedFonts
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

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060000FA RID: 250 RVA: 0x00014C3C File Offset: 0x00012E3C
		// (set) Token: 0x060000FB RID: 251 RVA: 0x00014C80 File Offset: 0x00012E80
		public bool ExportBookmarks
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

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060000FC RID: 252 RVA: 0x00014CC4 File Offset: 0x00012EC4
		// (set) Token: 0x060000FD RID: 253 RVA: 0x00014D08 File Offset: 0x00012F08
		public bool ExportDocumentProperties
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

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000FE RID: 254 RVA: 0x00014D4C File Offset: 0x00012F4C
		// (set) Token: 0x060000FF RID: 255 RVA: 0x00014D90 File Offset: 0x00012F90
		public PdfDocument TemplateDocument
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
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				this.ᜄ = value;
			}
		}

		/// <summary>
		/// Indicate whether fit the entire sheet to one page
		/// </summary>
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000100 RID: 256 RVA: 0x00014DD4 File Offset: 0x00012FD4
		// (set) Token: 0x06000101 RID: 257 RVA: 0x00014E18 File Offset: 0x00013018
		public FitToPageType FitSheetToOnePage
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
		/// Indicate whether use excel page setup.
		/// If true, split worksheet by the page breaks in the sheet.
		/// If false, split worksheet by the PDF page size.
		/// </summary>
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000102 RID: 258 RVA: 0x00014E5C File Offset: 0x0001305C
		// (set) Token: 0x06000103 RID: 259 RVA: 0x00014EA0 File Offset: 0x000130A0
		public bool EnableExcelPageBreak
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
				return this.ᜆ;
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
				this.ᜆ = value;
			}
		}

		/// <summary>
		/// Indicate whether use excel page setup
		/// </summary>
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00014EE4 File Offset: 0x000130E4
		// (set) Token: 0x06000105 RID: 261 RVA: 0x00014F28 File Offset: 0x00013128
		internal bool IsUsingExcelPageSetup
		{
			[CompilerGenerated]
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
				return this.ᜇ;
			}
			[CompilerGenerated]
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
				this.ᜇ = value;
			}
		}

		/// <summary>
		/// Scale page during converting
		/// </summary>
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000106 RID: 262 RVA: 0x00014F6C File Offset: 0x0001316C
		// (set) Token: 0x06000107 RID: 263 RVA: 0x00014FB0 File Offset: 0x000131B0
		internal float? ScalePage
		{
			[CompilerGenerated]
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
				return this.ᜈ;
			}
			[CompilerGenerated]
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
				this.ᜈ = value;
			}
		}

		// Token: 0x0400007B RID: 123
		private PdfConverterSettings.GridLinesDisplayStyle ᜀ;

		// Token: 0x0400007C RID: 124
		private bool ᜁ;

		// Token: 0x0400007D RID: 125
		private bool ᜂ = true;

		// Token: 0x0400007E RID: 126
		private bool ᜃ = true;

		// Token: 0x0400007F RID: 127
		private PdfDocument ᜄ = new PdfDocument();

		// Token: 0x04000080 RID: 128
		private FitToPageType ᜅ;

		// Token: 0x04000081 RID: 129
		private bool ᜆ;

		// Token: 0x04000082 RID: 130
		[CompilerGenerated]
		private bool ᜇ;

		// Token: 0x04000083 RID: 131
		[CompilerGenerated]
		private float? ᜈ;

		// Token: 0x02000025 RID: 37
		public enum GridLinesDisplayStyle
		{
			// Token: 0x04000085 RID: 133
			Auto,
			// Token: 0x04000086 RID: 134
			Visible,
			// Token: 0x04000087 RID: 135
			Invisible
		}
	}
}
