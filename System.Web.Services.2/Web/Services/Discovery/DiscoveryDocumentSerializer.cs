using System;
using System.Xml;
using System.Xml.Serialization;

namespace System.Web.Services.Discovery
{
	// Token: 0x020000AD RID: 173
	internal class DiscoveryDocumentSerializer : XmlSerializer
	{
		// Token: 0x06000628 RID: 1576 RVA: 0x000336DF File Offset: 0x000318DF
		protected override XmlSerializationReader CreateReader()
		{
			return new DiscoveryDocumentSerializationReader();
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x000336E6 File Offset: 0x000318E6
		protected override XmlSerializationWriter CreateWriter()
		{
			return new DiscoveryDocumentSerializationWriter();
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x000336ED File Offset: 0x000318ED
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("discovery", "http://schemas.xmlsoap.org/disco/");
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x000336FF File Offset: 0x000318FF
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((DiscoveryDocumentSerializationWriter)writer).Write10_discovery(objectToSerialize);
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x0003370D File Offset: 0x0003190D
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((DiscoveryDocumentSerializationReader)reader).Read10_discovery();
		}
	}
}
