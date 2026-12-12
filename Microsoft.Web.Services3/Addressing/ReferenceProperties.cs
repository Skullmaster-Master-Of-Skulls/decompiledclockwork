using System;
using System.Xml;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Addressing
{
	// Token: 0x0200001C RID: 28
	public class ReferenceProperties : OpenElementElement, ICloneable
	{
		// Token: 0x06000116 RID: 278 RVA: 0x00005BDB File Offset: 0x00004BDB
		public static bool operator ==(ReferenceProperties obj1, ReferenceProperties obj2)
		{
			return object.Equals(obj1, obj2);
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00005BE4 File Offset: 0x00004BE4
		public static bool operator !=(ReferenceProperties obj1, ReferenceProperties obj2)
		{
			return !(obj1 == obj2);
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00005BF0 File Offset: 0x00004BF0
		public ReferenceProperties()
		{
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00005BF8 File Offset: 0x00004BF8
		public ReferenceProperties(XmlElement element)
		{
			this.LoadXml(element);
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00005C08 File Offset: 0x00004C08
		private void CheckNamespace(bool isReceive)
		{
			foreach (object obj in base.AnyElements)
			{
				XmlElement xmlElement = (XmlElement)obj;
				if (xmlElement.NamespaceURI == "http://schemas.xmlsoap.org/ws/2004/08/addressing")
				{
					if (isReceive)
					{
						throw new AddressingFault(AddressingFault.InvalidHeaderMessage, AddressingFault.InvalidHeaderCode, new AddressingFormatException(AddressingFormatException.InvalidReferenceProperties));
					}
					throw new InvalidOperationException(SR.GetString("WSE206"));
				}
			}
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00005C9C File Offset: 0x00004C9C
		public object Clone()
		{
			ReferenceProperties referenceProperties = new ReferenceProperties();
			if (this._relatesTo != null)
			{
				referenceProperties.RelatesTo = (RelatesTo)this._relatesTo.Clone();
			}
			foreach (object obj in base.AnyElements)
			{
				XmlElement xmlElement = (XmlElement)obj;
				referenceProperties.AnyElements.Add((XmlElement)xmlElement.CloneNode(true));
			}
			return referenceProperties;
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00005D34 File Offset: 0x00004D34
		internal int CompareTo(object obj)
		{
			if (obj == null)
			{
				return 1;
			}
			if (!(obj is ReferenceProperties))
			{
				throw new ArgumentException(SR.GetString("WSE2121"));
			}
			ReferenceProperties referenceProperties = (ReferenceProperties)obj;
			if (base.AnyElements.Count + this._score == referenceProperties.AnyElements.Count + referenceProperties._score)
			{
				return 0;
			}
			if (base.AnyElements.Count <= referenceProperties.AnyElements.Count)
			{
				return -1;
			}
			return 1;
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00005DA8 File Offset: 0x00004DA8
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
			ReferenceProperties referenceProperties = obj as ReferenceProperties;
			return this._score == referenceProperties._score && (!(this._relatesTo == null) || !(referenceProperties._relatesTo != null)) && (!(this._relatesTo != null) || this._relatesTo.Equals(referenceProperties._relatesTo)) && ((base.AnyElements.Count <= 0 && referenceProperties.AnyElements.Count <= 0) || base.AnyElements.Equals(referenceProperties.AnyElements));
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00005E54 File Offset: 0x00004E54
		public override int GetHashCode()
		{
			int num = this._score;
			if (this._relatesTo != null)
			{
				num += this._relatesTo.GetHashCode();
			}
			if (base.AnyElements.Count > 0)
			{
				num += base.AnyElements.GetHashCode();
			}
			return num;
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00005EA4 File Offset: 0x00004EA4
		public override XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			this.CheckNamespace(false);
			XmlElement xmlElement = document.CreateElement("wsa", "ReferenceProperties", "http://schemas.xmlsoap.org/ws/2004/08/addressing");
			this.GetXmlElements(document, xmlElement);
			return xmlElement;
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00005EE8 File Offset: 0x00004EE8
		public override void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "ReferenceProperties" || element.NamespaceURI != "http://schemas.xmlsoap.org/ws/2004/08/addressing")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "ReferenceProperties", element.LocalName, element.NamespaceURI }));
			}
			this.LoadXmlElements(element);
			this.CheckNamespace(true);
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00005F68 File Offset: 0x00004F68
		public bool Matches(SoapEnvelope message)
		{
			if (message == null)
			{
				throw new ArgumentNullException("message");
			}
			if (this._relatesTo != null && !this._relatesTo.Matches(message))
			{
				return false;
			}
			if (base.AnyElements.Count > 0)
			{
				XmlElement header = message.Header;
				if (header == null || header.ChildNodes.Count < base.AnyElements.Count)
				{
					return false;
				}
				foreach (object obj in base.AnyElements)
				{
					XmlElement xmlElement = (XmlElement)obj;
					bool flag = false;
					int num = 0;
					while (num < header.ChildNodes.Count && !flag)
					{
						if (header.ChildNodes[num] is XmlElement)
						{
							flag = Utility.CompareXmlElement(xmlElement, header.ChildNodes[num] as XmlElement, message.CurrentSoap.ExcludedAttributesList) == 0;
						}
						num++;
					}
					if (!flag)
					{
						return false;
					}
				}
				return true;
			}
			return true;
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000122 RID: 290 RVA: 0x00006084 File Offset: 0x00005084
		// (set) Token: 0x06000123 RID: 291 RVA: 0x0000608C File Offset: 0x0000508C
		public RelatesTo RelatesTo
		{
			get
			{
				return this._relatesTo;
			}
			set
			{
				if (this._relatesTo == null && value != null)
				{
					this._score++;
				}
				else if (this._relatesTo != null && value == null)
				{
					this._score--;
				}
				this._relatesTo = value;
			}
		}

		// Token: 0x0400032B RID: 811
		private RelatesTo _relatesTo;

		// Token: 0x0400032C RID: 812
		private int _score;
	}
}
