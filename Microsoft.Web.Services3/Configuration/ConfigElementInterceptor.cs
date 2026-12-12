using System;
using System.Configuration;
using System.IO;
using System.Xml;

namespace Microsoft.Web.Services3.Configuration
{
	// Token: 0x0200006E RID: 110
	public class ConfigElementInterceptor : ConfigurationElement
	{
		// Token: 0x060003DC RID: 988 RVA: 0x0000F46C File Offset: 0x0000E46C
		protected override void DeserializeElement(XmlReader reader, bool serializeCollectionKey)
		{
			this.elementXml = new XmlDocument();
			this.elementXml.LoadXml(reader.ReadOuterXml());
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(this.elementXml.DocumentElement.OuterXml));
			xmlTextReader.Read();
			base.DeserializeElement(xmlTextReader, serializeCollectionKey);
		}

		// Token: 0x060003DD RID: 989 RVA: 0x0000F4BF File Offset: 0x0000E4BF
		protected override bool OnDeserializeUnrecognizedAttribute(string name, string value)
		{
			return true;
		}

		// Token: 0x060003DE RID: 990 RVA: 0x0000F4C2 File Offset: 0x0000E4C2
		protected override bool OnDeserializeUnrecognizedElement(string elementName, XmlReader reader)
		{
			return true;
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060003DF RID: 991 RVA: 0x0000F4C5 File Offset: 0x0000E4C5
		internal XmlElement ElementAsXml
		{
			get
			{
				if (this.elementXml != null)
				{
					return this.elementXml.DocumentElement;
				}
				return null;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x0000F4DC File Offset: 0x0000E4DC
		internal XmlNodeList ChildNodes
		{
			get
			{
				if (this.elementXml != null && this.ElementAsXml.ChildNodes.Count != 0)
				{
					return this.ElementAsXml.ChildNodes;
				}
				return null;
			}
		}

		// Token: 0x04000415 RID: 1045
		private XmlDocument elementXml;
	}
}
