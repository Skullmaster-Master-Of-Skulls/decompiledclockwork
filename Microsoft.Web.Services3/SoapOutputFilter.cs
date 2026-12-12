using System;
using System.Globalization;
using System.Xml;

namespace Microsoft.Web.Services3
{
	// Token: 0x0200004D RID: 77
	internal abstract class SoapOutputFilter
	{
		// Token: 0x060002E3 RID: 739
		public abstract void ProcessMessage(SoapEnvelope envelope);

		// Token: 0x060002E4 RID: 740 RVA: 0x0000B718 File Offset: 0x0000A718
		protected void AddEnvelopeNamespaceDeclaration(SoapEnvelope envelope, string prefix, string namespaceUri)
		{
			if (envelope == null)
			{
				throw new ArgumentNullException("envelope");
			}
			XmlElement envelope2 = envelope.Envelope;
			envelope2.SetAttribute(string.Format(CultureInfo.InvariantCulture, "xmlns:{0}", new object[] { prefix }), namespaceUri);
		}
	}
}
