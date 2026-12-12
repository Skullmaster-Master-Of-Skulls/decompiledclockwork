using System;
using System.Xml;

namespace Microsoft.Web.Services3.Xml
{
	// Token: 0x02000007 RID: 7
	public interface IXmlElement
	{
		// Token: 0x06000020 RID: 32
		XmlElement GetXml(XmlDocument document);

		// Token: 0x06000021 RID: 33
		void LoadXml(XmlElement element);
	}
}
