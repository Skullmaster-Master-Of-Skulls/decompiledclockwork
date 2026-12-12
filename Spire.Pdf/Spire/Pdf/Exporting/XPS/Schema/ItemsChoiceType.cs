using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Spire.Pdf.Exporting.XPS.Schema
{
	/// <remarks />
	// Token: 0x020001AF RID: 431
	[XmlType(Namespace = "http://schemas.microsoft.com/xps/2005/06/documentstructure", IncludeInSchema = false)]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[Serializable]
	public enum ItemsChoiceType
	{
		/// <remarks />
		// Token: 0x04000C6B RID: 3179
		FigureStructure,
		/// <remarks />
		// Token: 0x04000C6C RID: 3180
		ListStructure,
		/// <remarks />
		// Token: 0x04000C6D RID: 3181
		ParagraphStructure,
		/// <remarks />
		// Token: 0x04000C6E RID: 3182
		TableStructure
	}
}
