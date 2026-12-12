using System;
using System.Xml;

namespace Dapper
{
	// Token: 0x0200004B RID: 75
	internal sealed class XmlDocumentHandler : XmlTypeHandler<XmlDocument>
	{
		// Token: 0x06000324 RID: 804 RVA: 0x00011D44 File Offset: 0x0000FF44
		protected override XmlDocument Parse(string xml)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(xml);
			return xmlDocument;
		}

		// Token: 0x06000325 RID: 805 RVA: 0x00011D54 File Offset: 0x0000FF54
		protected override string Format(XmlDocument xml)
		{
			return xml.OuterXml;
		}
	}
}
