using System;
using System.Xml;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Addressing
{
	// Token: 0x0200001A RID: 26
	public class PortType : OpenAttributeQNameElement, ICloneable
	{
		// Token: 0x06000100 RID: 256 RVA: 0x00005710 File Offset: 0x00004710
		public static bool operator ==(PortType obj1, PortType obj2)
		{
			return object.Equals(obj1, obj2);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00005719 File Offset: 0x00004719
		public static bool operator !=(PortType obj1, PortType obj2)
		{
			return !(obj1 == obj2);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00005725 File Offset: 0x00004725
		public PortType(string name, string ns)
			: base(name, ns)
		{
		}

		// Token: 0x06000103 RID: 259 RVA: 0x0000572F File Offset: 0x0000472F
		public PortType(string prefix, string name, string ns)
			: base(prefix, name, ns)
		{
		}

		// Token: 0x06000104 RID: 260 RVA: 0x0000573A File Offset: 0x0000473A
		public PortType(XmlQualifiedName qname)
			: base(qname)
		{
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00005743 File Offset: 0x00004743
		public PortType(string prefix, XmlQualifiedName qname)
			: base(prefix, qname)
		{
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0000574D File Offset: 0x0000474D
		public PortType(XmlElement element)
			: base(element)
		{
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00005758 File Offset: 0x00004758
		public object Clone()
		{
			PortType portType;
			if (base.Value.Prefix == null)
			{
				portType = new PortType(base.Value.Name, base.Value.Namespace);
			}
			else
			{
				portType = new PortType(base.Value.Prefix, base.Value.Name, base.Value.Namespace);
			}
			foreach (object obj in base.AnyAttributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				portType.AnyAttributes.Add((XmlAttribute)xmlAttribute.CloneNode(true));
			}
			return portType;
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00005818 File Offset: 0x00004818
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (base.GetType() != obj.GetType())
			{
				return false;
			}
			PortType portType = obj as PortType;
			return base.Value.Equals(portType.Value) && ((base.AnyAttributes.Count <= 0 && portType.AnyAttributes.Count <= 0) || base.AnyAttributes.Equals(portType.AnyAttributes));
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00005888 File Offset: 0x00004888
		public override int GetHashCode()
		{
			return base.Value.GetHashCode();
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00005898 File Offset: 0x00004898
		public override XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wsa", "PortType", "http://schemas.xmlsoap.org/ws/2004/08/addressing");
			this.GetXmlElements(document, xmlElement);
			this.GetXmlAttributes(document, xmlElement);
			return xmlElement;
		}

		// Token: 0x0600010B RID: 267 RVA: 0x000058DC File Offset: 0x000048DC
		public override void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "PortType" || element.NamespaceURI != "http://schemas.xmlsoap.org/ws/2004/08/addressing")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "PortType", element.LocalName, element.NamespaceURI }));
			}
			this.LoadXmlElements(element);
			this.LoadXmlAttributes(element);
		}
	}
}
