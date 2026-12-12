using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Spire.Pdf.Exporting.XPS.Schema
{
	/// <remarks />
	// Token: 0x020001B0 RID: 432
	[XmlRoot("SectionStructure", Namespace = "http://schemas.microsoft.com/xps/2005/06/documentstructure", IsNullable = false)]
	[DebuggerStepThrough]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/xps/2005/06/documentstructure")]
	[Serializable]
	public class Section
	{
		/// <remarks />
		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000BEB RID: 3051 RVA: 0x000C8B30 File Offset: 0x000C7B30
		// (set) Token: 0x06000BEC RID: 3052 RVA: 0x000C8B74 File Offset: 0x000C7B74
		[XmlElement("ParagraphStructure", typeof(Paragraph))]
		[XmlElement("TableStructure", typeof(Table))]
		[XmlElement("ListStructure", typeof(List))]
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

		// Token: 0x04000C6F RID: 3183
		private int \u2593\u00AB\u0088\u009B;

		// Token: 0x04000C70 RID: 3184
		private bool[] \u2460\u00A5\u0091\u0087;

		// Token: 0x04000C71 RID: 3185
		private byte \u2460\u009F\u009F\u009E;

		// Token: 0x04000C72 RID: 3186
		private float \u25D9\u0081ª\u0097;

		// Token: 0x04000C73 RID: 3187
		private bool \u25D9\u0088\u008A\u00A7;

		// Token: 0x04000C74 RID: 3188
		private bool \u25D8\u0094\u00A8\u00A3;

		// Token: 0x04000C75 RID: 3189
		private object[] ᜀ;
	}
}
