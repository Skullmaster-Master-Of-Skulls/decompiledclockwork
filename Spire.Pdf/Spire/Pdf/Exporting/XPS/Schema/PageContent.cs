using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Spire.Pdf.Exporting.XPS.Schema
{
	/// <remarks />
	// Token: 0x020001DB RID: 475
	[XmlRoot("PageContent", Namespace = "http://schemas.microsoft.com/xps/2005/06", IsNullable = false)]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/xps/2005/06")]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[DesignerCategory("code")]
	[Serializable]
	public class PageContent
	{
		/// <remarks />
		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06000D65 RID: 3429 RVA: 0x000CEB74 File Offset: 0x000CDB74
		// (set) Token: 0x06000D66 RID: 3430 RVA: 0x000CEBB8 File Offset: 0x000CDBB8
		[XmlArrayItem("LinkTarget", IsNullable = false)]
		[XmlArray("PageContent.LinkTargets")]
		public LinkTarget[] PageContentLinkTargets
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
		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06000D67 RID: 3431 RVA: 0x000CEBFC File Offset: 0x000CDBFC
		// (set) Token: 0x06000D68 RID: 3432 RVA: 0x000CEC40 File Offset: 0x000CDC40
		[XmlAttribute(DataType = "anyURI")]
		public string Source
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
		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06000D69 RID: 3433 RVA: 0x000CEC84 File Offset: 0x000CDC84
		// (set) Token: 0x06000D6A RID: 3434 RVA: 0x000CECC8 File Offset: 0x000CDCC8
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
		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06000D6B RID: 3435 RVA: 0x000CED0C File Offset: 0x000CDD0C
		// (set) Token: 0x06000D6C RID: 3436 RVA: 0x000CED50 File Offset: 0x000CDD50
		[XmlIgnore]
		public bool WidthSpecified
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
		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06000D6D RID: 3437 RVA: 0x000CED94 File Offset: 0x000CDD94
		// (set) Token: 0x06000D6E RID: 3438 RVA: 0x000CEDD8 File Offset: 0x000CDDD8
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
		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06000D6F RID: 3439 RVA: 0x000CEE1C File Offset: 0x000CDE1C
		// (set) Token: 0x06000D70 RID: 3440 RVA: 0x000CEE60 File Offset: 0x000CDE60
		[XmlIgnore]
		public bool HeightSpecified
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

		// Token: 0x04000DBD RID: 3517
		private LinkTarget[] ᜀ;

		// Token: 0x04000DBE RID: 3518
		private bool[] \u2609\u00AB\u0099\u008A;

		// Token: 0x04000DBF RID: 3519
		private float[] \u2460\u00A1\u0087\u0082;

		// Token: 0x04000DC0 RID: 3520
		private string ᜁ;

		// Token: 0x04000DC1 RID: 3521
		private double ᜂ;

		// Token: 0x04000DC2 RID: 3522
		private bool ᜃ;

		// Token: 0x04000DC3 RID: 3523
		private int \u2460\u0096\u0099\u00A0;

		// Token: 0x04000DC4 RID: 3524
		private double ᜄ;

		// Token: 0x04000DC5 RID: 3525
		private bool ᜅ;
	}
}
