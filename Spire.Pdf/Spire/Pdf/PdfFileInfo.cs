using System;

namespace Spire.Pdf
{
	/// <summary>
	/// This class represents a set of the properties that define the internal structure of PDF file.
	/// </summary>
	// Token: 0x02000DDF RID: 3551
	public class PdfFileInfo
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>    
		// Token: 0x06006889 RID: 26761 RVA: 0x0054AA40 File Offset: 0x00549A40
		public PdfFileInfo()
		{
			this.ᜀ = PdfVersion.Version1_5;
			this.ᜁ = PdfCrossReferenceType.CrossReferenceStream;
			this.ᜂ = PdfFileFormat.Plain;
			this.ᜃ = true;
			this.ᜄ = false;
		}

		/// <summary>
		/// Gets or sets the version of the PDF document.
		/// </summary>
		/// <value>The document version.</value>
		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x0600688A RID: 26762 RVA: 0x0054AA78 File Offset: 0x00549A78
		// (set) Token: 0x0600688B RID: 26763 RVA: 0x0054AABC File Offset: 0x00549ABC
		public PdfVersion Version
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
		/// Gets or sets a value indicating whether [incremental update].
		/// </summary>
		/// <value><c>true</c> if [incremental update]; otherwise, <c>false</c>.</value>
		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x0600688C RID: 26764 RVA: 0x0054AB00 File Offset: 0x00549B00
		// (set) Token: 0x0600688D RID: 26765 RVA: 0x0054AB44 File Offset: 0x00549B44
		public bool IncrementalUpdate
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
				return this.ᜃ;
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
				this.ᜃ = value;
			}
		}

		/// <summary>
		/// Gets or sets the type of PDF cross-reference.
		/// </summary>
		/// <remarks>Please see the description of  for more details.</remarks>
		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x0600688E RID: 26766 RVA: 0x0054AB88 File Offset: 0x00549B88
		// (set) Token: 0x0600688F RID: 26767 RVA: 0x0054ABCC File Offset: 0x00549BCC
		public PdfCrossReferenceType CrossReferenceType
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

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x06006890 RID: 26768 RVA: 0x0054AC10 File Offset: 0x00549C10
		// (set) Token: 0x06006891 RID: 26769 RVA: 0x0054AC54 File Offset: 0x00549C54
		internal PdfFileFormat FileFormat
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
		/// Gets the value indicating whether the PDF document is tagged one or not.
		/// </summary>
		/// <value>If true PDF document is tagged, otherwise false.</value>
		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x06006892 RID: 26770 RVA: 0x0054AC98 File Offset: 0x00549C98
		// (set) Token: 0x06006893 RID: 26771 RVA: 0x0054ACDC File Offset: 0x00549CDC
		public bool TaggedPdf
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
			internal set
			{
				int num = 0;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						switch (num)
						{
						case 1:
							return;
						case 2:
							this.ᜄ = value;
							if (true)
							{
							}
							num = 1;
							continue;
						}
						if (this.ᜄ == value)
						{
							return;
						}
						num = 2;
						break;
					}
				}
			}
		}

		// Token: 0x0400539C RID: 21404
		private PdfVersion ᜀ;

		// Token: 0x0400539D RID: 21405
		private PdfCrossReferenceType ᜁ;

		// Token: 0x0400539E RID: 21406
		private PdfFileFormat ᜂ;

		// Token: 0x0400539F RID: 21407
		private bool ᜃ;

		// Token: 0x040053A0 RID: 21408
		private long \u25D8\u0094\u008B\u0092;

		// Token: 0x040053A1 RID: 21409
		private bool[] \u2609\u00A8\u009F\u009D;

		// Token: 0x040053A2 RID: 21410
		private float \u25D8\u009B\u00A0\u007F;

		// Token: 0x040053A3 RID: 21411
		private bool[] \u2593\u009B\u0089\u00A3;

		// Token: 0x040053A4 RID: 21412
		private byte \u25D8\u0098\u0094\u009C;

		// Token: 0x040053A5 RID: 21413
		private bool ᜄ;
	}
}
