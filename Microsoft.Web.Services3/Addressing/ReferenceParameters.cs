using System;
using System.Xml;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Addressing
{
	// Token: 0x0200001B RID: 27
	public class ReferenceParameters : OpenElementElement, ICloneable
	{
		// Token: 0x0600010C RID: 268 RVA: 0x0000595B File Offset: 0x0000495B
		public static bool operator ==(ReferenceParameters obj1, ReferenceParameters obj2)
		{
			return object.Equals(obj1, obj2);
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00005964 File Offset: 0x00004964
		public static bool operator !=(ReferenceParameters obj1, ReferenceParameters obj2)
		{
			return !(obj1 == obj2);
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00005970 File Offset: 0x00004970
		public ReferenceParameters()
		{
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00005978 File Offset: 0x00004978
		public ReferenceParameters(XmlElement element)
		{
			this.LoadXml(element);
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00005988 File Offset: 0x00004988
		private void CheckNamespace(bool isReceive)
		{
			foreach (object obj in base.AnyElements)
			{
				XmlElement xmlElement = (XmlElement)obj;
				if (xmlElement.NamespaceURI == "http://schemas.xmlsoap.org/ws/2004/08/addressing")
				{
					if (isReceive)
					{
						throw new AddressingFault(AddressingFault.InvalidHeaderMessage, AddressingFault.InvalidHeaderCode, new AddressingFormatException(AddressingFormatException.InvalidReferenceParameters));
					}
					throw new InvalidOperationException(SR.GetString("WSE207"));
				}
			}
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00005A1C File Offset: 0x00004A1C
		public object Clone()
		{
			ReferenceParameters referenceParameters = new ReferenceParameters();
			foreach (object obj in base.AnyElements)
			{
				XmlElement xmlElement = (XmlElement)obj;
				referenceParameters.AnyElements.Add((XmlElement)xmlElement.CloneNode(true));
			}
			return referenceParameters;
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00005A90 File Offset: 0x00004A90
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
			ReferenceParameters referenceParameters = obj as ReferenceParameters;
			return (base.AnyElements.Count <= 0 && referenceParameters.AnyElements.Count <= 0) || base.AnyElements.Equals(referenceParameters.AnyElements);
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00005AEC File Offset: 0x00004AEC
		public override int GetHashCode()
		{
			int num = 0;
			if (base.AnyElements.Count > 0)
			{
				num += base.AnyElements.GetHashCode();
			}
			return num;
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00005B18 File Offset: 0x00004B18
		public override XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			this.CheckNamespace(false);
			XmlElement xmlElement = document.CreateElement("wsa", "ReferenceParameters", "http://schemas.xmlsoap.org/ws/2004/08/addressing");
			this.GetXmlElements(document, xmlElement);
			return xmlElement;
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00005B5C File Offset: 0x00004B5C
		public override void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "ReferenceParameters" || element.NamespaceURI != "http://schemas.xmlsoap.org/ws/2004/08/addressing")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "ReferenceParameters", element.LocalName, element.NamespaceURI }));
			}
			this.LoadXmlElements(element);
			this.CheckNamespace(true);
		}
	}
}
