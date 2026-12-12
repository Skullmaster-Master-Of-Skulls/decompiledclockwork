using System;
using System.Xml.Linq;

namespace Dapper
{
	// Token: 0x0200004C RID: 76
	internal sealed class XDocumentHandler : XmlTypeHandler<XDocument>
	{
		// Token: 0x06000327 RID: 807 RVA: 0x00011D64 File Offset: 0x0000FF64
		protected override XDocument Parse(string xml)
		{
			return XDocument.Parse(xml);
		}

		// Token: 0x06000328 RID: 808 RVA: 0x00011D6C File Offset: 0x0000FF6C
		protected override string Format(XDocument xml)
		{
			return xml.ToString();
		}
	}
}
