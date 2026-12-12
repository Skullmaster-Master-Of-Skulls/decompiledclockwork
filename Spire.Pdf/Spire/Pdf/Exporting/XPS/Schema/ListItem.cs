using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Spire.Pdf.Exporting.XPS.Schema
{
	/// <remarks />
	// Token: 0x020001A9 RID: 425
	[DesignerCategory("code")]
	[XmlRoot("ListItemStructure", Namespace = "http://schemas.microsoft.com/xps/2005/06/documentstructure", IsNullable = false)]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/xps/2005/06/documentstructure")]
	[Serializable]
	public class ListItem
	{
		/// <remarks />
		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000BD1 RID: 3025 RVA: 0x000C8558 File Offset: 0x000C7558
		// (set) Token: 0x06000BD2 RID: 3026 RVA: 0x000C859C File Offset: 0x000C759C
		[XmlElement("TableStructure", typeof(Table))]
		[XmlElement("ListStructure", typeof(List))]
		[XmlElement("ParagraphStructure", typeof(Paragraph))]
		[XmlElement("FigureStructure", typeof(Figure))]
		public object[] Items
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
		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000BD3 RID: 3027 RVA: 0x000C85E0 File Offset: 0x000C75E0
		// (set) Token: 0x06000BD4 RID: 3028 RVA: 0x000C8624 File Offset: 0x000C7624
		[XmlAttribute(DataType = "ID")]
		public string Marker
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

		// Token: 0x04000C4C RID: 3148
		private long \u2460\u008A\u0088\u0084;

		// Token: 0x04000C4D RID: 3149
		private object[] ᜀ;

		// Token: 0x04000C4E RID: 3150
		private int \u25D9\u0086\u0095\u00AB;

		// Token: 0x04000C4F RID: 3151
		private float \u25D8\u0084\u008A\u00A4;

		// Token: 0x04000C50 RID: 3152
		private byte \u2609\u0097\u0080\u0088;

		// Token: 0x04000C51 RID: 3153
		private string ᜁ;
	}
}
