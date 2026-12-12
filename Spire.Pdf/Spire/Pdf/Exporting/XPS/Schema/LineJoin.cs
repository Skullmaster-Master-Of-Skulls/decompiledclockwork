using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Spire.Pdf.Exporting.XPS.Schema
{
	/// <remarks />
	// Token: 0x020001D7 RID: 471
	[XmlType(Namespace = "http://schemas.microsoft.com/xps/2005/06")]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[Serializable]
	public enum LineJoin
	{
		/// <remarks />
		// Token: 0x04000DA8 RID: 3496
		Miter,
		/// <remarks />
		// Token: 0x04000DA9 RID: 3497
		Bevel,
		/// <remarks />
		// Token: 0x04000DAA RID: 3498
		Round
	}
}
