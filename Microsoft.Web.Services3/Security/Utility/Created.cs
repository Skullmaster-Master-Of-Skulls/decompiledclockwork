using System;
using System.Xml;
using Microsoft.Web.Services3.Configuration;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Security.Utility
{
	// Token: 0x02000261 RID: 609
	public class Created : OpenAttributeDateTimeElement, IXmlElement
	{
		// Token: 0x060011A6 RID: 4518 RVA: 0x0004D811 File Offset: 0x0004C811
		public Created(DateTime created)
			: base(created)
		{
		}

		// Token: 0x060011A7 RID: 4519 RVA: 0x0004D81A File Offset: 0x0004C81A
		public Created(XmlElement element)
		{
			this.LoadXml(element);
		}

		// Token: 0x060011A8 RID: 4520 RVA: 0x0004D82C File Offset: 0x0004C82C
		public override XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wsu", "Created", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd");
			base.GetXmlElements(document, xmlElement);
			this.GetXmlAttributes(document, xmlElement);
			return xmlElement;
		}

		// Token: 0x060011A9 RID: 4521 RVA: 0x0004D86E File Offset: 0x0004C86E
		public bool IsPostDated()
		{
			return !(base.Value == DateTime.MinValue) && DateTime.Now < base.Value - WebServicesConfiguration.SecurityConfiguration.TimeToleranceInSeconds;
		}

		// Token: 0x060011AA RID: 4522 RVA: 0x0004D8A4 File Offset: 0x0004C8A4
		public override void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "Created" || element.NamespaceURI != "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "Created", element.LocalName, element.NamespaceURI }));
			}
			base.LoadXmlElements(element);
			this.LoadXmlAttributes(element);
		}
	}
}
