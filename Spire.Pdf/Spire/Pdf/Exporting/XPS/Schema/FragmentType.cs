using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Spire.Pdf.Exporting.XPS.Schema
{
	/// <remarks />
	// Token: 0x020001B1 RID: 433
	[XmlType(Namespace = "http://schemas.microsoft.com/xps/2005/06/documentstructure")]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[Serializable]
	public enum FragmentType
	{
		/// <remarks />
		// Token: 0x04000C77 RID: 3191
		Content,
		/// <remarks />
		// Token: 0x04000C78 RID: 3192
		Header,
		/// <remarks />
		// Token: 0x04000C79 RID: 3193
		Footer
	}
}
