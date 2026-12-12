using System;
using System.Xml.Linq;

namespace Dapper
{
	// Token: 0x0200004D RID: 77
	internal sealed class XElementHandler : XmlTypeHandler<XElement>
	{
		// Token: 0x0600032A RID: 810 RVA: 0x00011D7C File Offset: 0x0000FF7C
		protected override XElement Parse(string xml)
		{
			return XElement.Parse(xml);
		}

		// Token: 0x0600032B RID: 811 RVA: 0x00011D84 File Offset: 0x0000FF84
		protected override string Format(XElement xml)
		{
			return xml.ToString();
		}
	}
}
