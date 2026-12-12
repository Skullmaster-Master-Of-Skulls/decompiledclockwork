using System;
using System.Xml;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Addressing
{
	// Token: 0x0200000C RID: 12
	public class Address : OpenAttributeUriElement, IXmlElement, ICloneable
	{
		// Token: 0x06000045 RID: 69 RVA: 0x00002AA8 File Offset: 0x00001AA8
		public static explicit operator Uri(Address obj)
		{
			if (obj == null)
			{
				return null;
			}
			return obj.Value;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002ABB File Offset: 0x00001ABB
		public static implicit operator Address(Uri uri)
		{
			return new Address(uri);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002AC3 File Offset: 0x00001AC3
		public static bool operator ==(Address obj1, Address obj2)
		{
			return object.Equals(obj1, obj2);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002ACC File Offset: 0x00001ACC
		public static bool operator !=(Address obj1, Address obj2)
		{
			return !(obj1 == obj2);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002AD8 File Offset: 0x00001AD8
		public Address(Uri address)
			: base(address)
		{
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002AE1 File Offset: 0x00001AE1
		public Address(XmlElement element)
			: base(element)
		{
			new Address(base.Value);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00002AF8 File Offset: 0x00001AF8
		public object Clone()
		{
			Address address = new Address(base.Value);
			foreach (object obj in base.AnyAttributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				address.AnyAttributes.Add((XmlAttribute)xmlAttribute.CloneNode(true));
			}
			return address;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00002B70 File Offset: 0x00001B70
		internal int CompareTo(object obj)
		{
			if (obj == null)
			{
				return 1;
			}
			if (!(obj is Address))
			{
				throw new ArgumentException(SR.GetString("WSE2119"));
			}
			Address address = obj as Address;
			int num = base.Value.AbsoluteUri.CompareTo(address.Value.AbsoluteUri);
			if (num != 0)
			{
				return num;
			}
			if (base.AnyAttributes.Count == address.AnyAttributes.Count)
			{
				return 0;
			}
			if (base.AnyAttributes.Count <= address.AnyAttributes.Count)
			{
				return -1;
			}
			return 1;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002BF8 File Offset: 0x00001BF8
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
			Address address = obj as Address;
			return base.Value.Equals(address.Value) && ((base.AnyAttributes.Count <= 0 && address.AnyAttributes.Count <= 0) || base.AnyAttributes.Equals(address.AnyAttributes));
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002C68 File Offset: 0x00001C68
		public override int GetHashCode()
		{
			return base.Value.GetHashCode();
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00002C78 File Offset: 0x00001C78
		public override XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wsa", "Address", "http://schemas.xmlsoap.org/ws/2004/08/addressing");
			this.GetXmlAttributes(document, xmlElement);
			base.GetXmlElements(document, xmlElement);
			return xmlElement;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002CBC File Offset: 0x00001CBC
		public override void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "Address" || element.NamespaceURI != "http://schemas.xmlsoap.org/ws/2004/08/addressing")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "Action", element.LocalName, element.NamespaceURI }));
			}
			this.LoadXmlAttributes(element);
			base.LoadXmlElements(element);
		}
	}
}
