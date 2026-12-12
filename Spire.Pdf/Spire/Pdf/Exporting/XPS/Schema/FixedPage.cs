using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Spire.Pdf.Exporting.XPS.Schema
{
	/// <remarks />
	// Token: 0x020001D9 RID: 473
	[XmlRoot("FixedPage", Namespace = "http://schemas.microsoft.com/xps/2005/06", IsNullable = false)]
	[XmlType(Namespace = "http://schemas.microsoft.com/xps/2005/06")]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class FixedPage
	{
		/// <remarks />
		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06000D51 RID: 3409 RVA: 0x000CE684 File Offset: 0x000CD684
		// (set) Token: 0x06000D52 RID: 3410 RVA: 0x000CE6C8 File Offset: 0x000CD6C8
		[XmlElement("FixedPage.Resources")]
		public Resources FixedPageResources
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

		/// <remarks />
		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06000D53 RID: 3411 RVA: 0x000CE70C File Offset: 0x000CD70C
		// (set) Token: 0x06000D54 RID: 3412 RVA: 0x000CE750 File Offset: 0x000CD750
		[XmlElement("Path", typeof(Path))]
		[XmlElement("Canvas", typeof(Canvas))]
		[XmlElement("Glyphs", typeof(Glyphs))]
		public object[] Items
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
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜁ = value;
			}
		}

		/// <remarks />
		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06000D55 RID: 3413 RVA: 0x000CE794 File Offset: 0x000CD794
		// (set) Token: 0x06000D56 RID: 3414 RVA: 0x000CE7D8 File Offset: 0x000CD7D8
		[XmlAttribute]
		public double Width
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

		/// <remarks />
		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06000D57 RID: 3415 RVA: 0x000CE81C File Offset: 0x000CD81C
		// (set) Token: 0x06000D58 RID: 3416 RVA: 0x000CE860 File Offset: 0x000CD860
		[XmlAttribute]
		public double Height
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

		/// <remarks />
		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06000D59 RID: 3417 RVA: 0x000CE8A4 File Offset: 0x000CD8A4
		// (set) Token: 0x06000D5A RID: 3418 RVA: 0x000CE8E8 File Offset: 0x000CD8E8
		[XmlAttribute]
		public string ContentBox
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

		/// <remarks />
		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06000D5B RID: 3419 RVA: 0x000CE92C File Offset: 0x000CD92C
		// (set) Token: 0x06000D5C RID: 3420 RVA: 0x000CE970 File Offset: 0x000CD970
		[XmlAttribute]
		public string BleedBox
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

		/// <remarks />
		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06000D5D RID: 3421 RVA: 0x000CE9B4 File Offset: 0x000CD9B4
		// (set) Token: 0x06000D5E RID: 3422 RVA: 0x000CE9F8 File Offset: 0x000CD9F8
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://www.w3.org/XML/1998/namespace")]
		public string lang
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

		/// <remarks />
		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06000D5F RID: 3423 RVA: 0x000CEA3C File Offset: 0x000CDA3C
		// (set) Token: 0x06000D60 RID: 3424 RVA: 0x000CEA80 File Offset: 0x000CDA80
		[XmlAttribute(DataType = "ID")]
		public string Name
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
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				this.ᜇ = value;
			}
		}

		// Token: 0x04000DAD RID: 3501
		private Resources ᜀ;

		// Token: 0x04000DAE RID: 3502
		private object[] ᜁ;

		// Token: 0x04000DAF RID: 3503
		private long \u2609\u00AC\u00A3\u00AF;

		// Token: 0x04000DB0 RID: 3504
		private double ᜂ;

		// Token: 0x04000DB1 RID: 3505
		private double ᜃ;

		// Token: 0x04000DB2 RID: 3506
		private string ᜄ;

		// Token: 0x04000DB3 RID: 3507
		private string ᜅ;

		// Token: 0x04000DB4 RID: 3508
		private string ᜆ;

		// Token: 0x04000DB5 RID: 3509
		private long[] \u25D9\u009B\u0088\u007F;

		// Token: 0x04000DB6 RID: 3510
		private string ᜇ;
	}
}
