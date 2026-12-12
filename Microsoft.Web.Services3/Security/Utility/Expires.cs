using System;
using System.Xml;
using Microsoft.Web.Services3.Configuration;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Security.Utility
{
	// Token: 0x02000262 RID: 610
	public class Expires : OpenAttributeDateTimeElement, IXmlElement
	{
		// Token: 0x060011AB RID: 4523 RVA: 0x0004D924 File Offset: 0x0004C924
		public Expires(DateTime created, long ttlInSeconds)
		{
			if (ttlInSeconds < 0L && ttlInSeconds != -1L)
			{
				throw new ArgumentException(SR.GetString("WSE060"), "TtlInSeconds");
			}
			TimeSpan timeSpan = DateTime.MaxValue.Subtract(created);
			if ((double)ttlInSeconds >= timeSpan.TotalSeconds || ttlInSeconds == -1L)
			{
				base.Value = DateTime.MaxValue;
				return;
			}
			base.Value = created.AddSeconds((double)ttlInSeconds);
		}

		// Token: 0x060011AC RID: 4524 RVA: 0x0004D990 File Offset: 0x0004C990
		public Expires(DateTime expires)
			: base(expires)
		{
		}

		// Token: 0x060011AD RID: 4525 RVA: 0x0004D999 File Offset: 0x0004C999
		public Expires(XmlElement element)
		{
			this.LoadXml(element);
		}

		// Token: 0x060011AE RID: 4526 RVA: 0x0004D9A8 File Offset: 0x0004C9A8
		public override XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wsu", "Expires", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd");
			base.GetXmlElements(document, xmlElement);
			this.GetXmlAttributes(document, xmlElement);
			return xmlElement;
		}

		// Token: 0x060011AF RID: 4527 RVA: 0x0004D9EA File Offset: 0x0004C9EA
		public bool IsExpired()
		{
			return !(base.Value == DateTime.MaxValue) && DateTime.Now > base.Value + WebServicesConfiguration.SecurityConfiguration.TimeToleranceInSeconds;
		}

		// Token: 0x060011B0 RID: 4528 RVA: 0x0004DA20 File Offset: 0x0004CA20
		public override void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "Expires" || element.NamespaceURI != "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "Expires", element.LocalName, element.NamespaceURI }));
			}
			base.LoadXmlElements(element);
			this.LoadXmlAttributes(element);
		}
	}
}
