using System;
using System.Xml;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Addressing
{
	// Token: 0x0200001F RID: 31
	public class ServiceName : OpenAttributeQNameElement, ICloneable
	{
		// Token: 0x06000145 RID: 325 RVA: 0x000066FD File Offset: 0x000056FD
		public ServiceName(string name, string ns)
			: base(name, ns)
		{
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00006707 File Offset: 0x00005707
		public ServiceName(string prefix, string name, string ns)
			: base(prefix, name, ns)
		{
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00006712 File Offset: 0x00005712
		public ServiceName(XmlQualifiedName qname)
			: base(qname)
		{
		}

		// Token: 0x06000148 RID: 328 RVA: 0x0000671B File Offset: 0x0000571B
		public ServiceName(string prefix, XmlQualifiedName qname)
			: base(prefix, qname)
		{
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00006725 File Offset: 0x00005725
		public ServiceName(XmlElement element)
			: base(element)
		{
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00006730 File Offset: 0x00005730
		public object Clone()
		{
			ServiceName serviceName;
			if (base.Value.Prefix == null)
			{
				serviceName = new ServiceName(base.Value.Name, base.Value.Namespace);
			}
			else
			{
				serviceName = new ServiceName(base.Value.Prefix, base.Value.Name, base.Value.Namespace);
			}
			foreach (object obj in base.AnyAttributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				serviceName.AnyAttributes.Add((XmlAttribute)xmlAttribute.CloneNode(true));
			}
			return serviceName;
		}

		// Token: 0x0600014B RID: 331 RVA: 0x000067F0 File Offset: 0x000057F0
		public override bool Equals(object obj)
		{
			if (obj == null || !(obj is ServiceName))
			{
				return false;
			}
			ServiceName serviceName = obj as ServiceName;
			return base.Value.Equals(serviceName.Value) && ((base.AnyAttributes.Count <= 0 && serviceName.AnyAttributes.Count <= 0) || base.AnyAttributes.Equals(serviceName.AnyAttributes));
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00006858 File Offset: 0x00005858
		public override int GetHashCode()
		{
			return base.Value.GetHashCode();
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00006868 File Offset: 0x00005868
		public override XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wsa", "ServiceName", "http://schemas.xmlsoap.org/ws/2004/08/addressing");
			if (this._port != null)
			{
				XmlAttribute xmlAttribute = document.CreateAttribute("wsa", "PortName", "http://schemas.xmlsoap.org/ws/2004/08/addressing");
				xmlAttribute.Value = this._port;
				xmlElement.Attributes.Append(xmlAttribute);
			}
			this.GetXmlElements(document, xmlElement);
			this.GetXmlAttributes(document, xmlElement);
			return xmlElement;
		}

		// Token: 0x0600014E RID: 334 RVA: 0x000068E4 File Offset: 0x000058E4
		public override void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "ServiceName" || element.NamespaceURI != "http://schemas.xmlsoap.org/ws/2004/08/addressing")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "ServiceName", element.LocalName, element.NamespaceURI }));
			}
			this._port = null;
			foreach (object obj in element.Attributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				if (xmlAttribute.LocalName == "PortName" && xmlAttribute.NamespaceURI == "http://schemas.xmlsoap.org/ws/2004/08/addressing")
				{
					this._port = xmlAttribute.Value;
				}
				else
				{
					base.AnyAttributes.Add(xmlAttribute);
				}
			}
			this.LoadXmlElements(element);
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600014F RID: 335 RVA: 0x000069E8 File Offset: 0x000059E8
		// (set) Token: 0x06000150 RID: 336 RVA: 0x000069F0 File Offset: 0x000059F0
		public string PortName
		{
			get
			{
				return this._port;
			}
			set
			{
				this._port = value;
			}
		}

		// Token: 0x04000331 RID: 817
		private string _port;
	}
}
