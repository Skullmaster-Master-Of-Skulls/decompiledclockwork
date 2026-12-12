using System;
using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Web.Services3.Design
{
	// Token: 0x0200013A RID: 314
	public class RequireActionHeaderAssertion : RequireSoapHeaderAssertion
	{
		// Token: 0x06000A14 RID: 2580 RVA: 0x0002B5D2 File Offset: 0x0002A5D2
		public RequireActionHeaderAssertion()
			: base("Action", "http://schemas.xmlsoap.org/ws/2004/08/addressing")
		{
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x0002B5E4 File Offset: 0x0002A5E4
		public override IEnumerable<KeyValuePair<string, Type>> GetExtensions()
		{
			return new KeyValuePair<string, Type>[]
			{
				new KeyValuePair<string, Type>("requireActionHeader", base.GetType())
			};
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x0002B615 File Offset: 0x0002A615
		public override void WriteXml(XmlWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			writer.WriteStartElement("requireActionHeader");
			writer.WriteEndElement();
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x0002B638 File Offset: 0x0002A638
		public override void ReadXml(XmlReader reader, IDictionary<string, Type> extensions)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			if (extensions == null)
			{
				throw new ArgumentNullException("extensions");
			}
			bool isEmptyElement = reader.IsEmptyElement;
			reader.ReadStartElement("requireActionHeader");
			if (!isEmptyElement)
			{
				reader.ReadEndElement();
			}
		}
	}
}
