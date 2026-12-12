using System;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Microsoft.Web.Services3.Design
{
	// Token: 0x02000135 RID: 309
	public class OperationProtectionRequirements : IXmlSerializable
	{
		// Token: 0x1700021F RID: 543
		// (get) Token: 0x060009D5 RID: 2517 RVA: 0x0002A720 File Offset: 0x00029720
		public MessageProtectionRequirements Request
		{
			get
			{
				return this.request;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x060009D6 RID: 2518 RVA: 0x0002A728 File Offset: 0x00029728
		public MessageProtectionRequirements Response
		{
			get
			{
				return this.response;
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x060009D7 RID: 2519 RVA: 0x0002A730 File Offset: 0x00029730
		public MessageProtectionRequirements Fault
		{
			get
			{
				return this.fault;
			}
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x0002A738 File Offset: 0x00029738
		public OperationProtectionRequirements()
		{
			this.request = new MessageProtectionRequirements();
			this.response = new MessageProtectionRequirements();
			this.fault = new MessageProtectionRequirements();
			this.fault.EncryptBody = false;
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x0002A770 File Offset: 0x00029770
		public OperationProtectionRequirements(OperationProtectionRequirements other)
		{
			if (other == null)
			{
				throw new ArgumentNullException("other");
			}
			this.request = new MessageProtectionRequirements(other.Request);
			this.response = new MessageProtectionRequirements(other.Response);
			this.fault = new MessageProtectionRequirements(other.Fault);
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x0002A7C4 File Offset: 0x000297C4
		public void WriteElements(XmlWriter writer, string name, string requestAction)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			writer.WriteStartElement(name);
			if (requestAction != null)
			{
				PolicyAssertion.WriteAttribute<string>(writer, "requestAction", requestAction);
			}
			this.request.WriteXml("request", writer);
			this.response.WriteXml("response", writer);
			this.fault.WriteXml("fault", writer);
			writer.WriteEndElement();
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x0002A83C File Offset: 0x0002983C
		public void ReadElements(XmlReader reader, string name, out string action)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			action = null;
			PolicyAssertion.TryGetAttribute<string>(reader, "requestAction", ref action);
			bool isEmptyElement = reader.IsEmptyElement;
			reader.ReadStartElement(name);
			if (reader.MoveToContent() == XmlNodeType.Element && reader.Name == "request")
			{
				this.request.ReadXml(reader, "request");
			}
			if (reader.MoveToContent() == XmlNodeType.Element && reader.Name == "response")
			{
				this.response.ReadXml(reader, "response");
			}
			if (reader.MoveToContent() == XmlNodeType.Element && reader.Name == "fault")
			{
				this.fault.ReadXml(reader, "fault");
			}
			if (!isEmptyElement)
			{
				reader.ReadEndElement();
			}
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x0002A910 File Offset: 0x00029910
		public void WriteXml(XmlWriter writer)
		{
			this.WriteElements(writer, "operationProtection", null);
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x0002A920 File Offset: 0x00029920
		public void ReadXml(XmlReader reader)
		{
			string text;
			this.ReadElements(reader, "operationProtection", out text);
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x0002A93B File Offset: 0x0002993B
		public XmlSchema GetSchema()
		{
			return null;
		}

		// Token: 0x040006A9 RID: 1705
		private MessageProtectionRequirements request;

		// Token: 0x040006AA RID: 1706
		private MessageProtectionRequirements response;

		// Token: 0x040006AB RID: 1707
		private MessageProtectionRequirements fault;
	}
}
