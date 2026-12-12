using System;
using System.Xml;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000160 RID: 352
	public class BinarySecret : OpenAttributeElement
	{
		// Token: 0x06000AF0 RID: 2800 RVA: 0x0002F90E File Offset: 0x0002E90E
		public static explicit operator byte[](BinarySecret secret)
		{
			if (secret == null)
			{
				return null;
			}
			return secret.Value;
		}

		// Token: 0x06000AF1 RID: 2801 RVA: 0x0002F91B File Offset: 0x0002E91B
		public BinarySecret(byte[] secret)
		{
			if (secret == null || secret.Length == 0)
			{
				throw new ArgumentNullException("secret");
			}
			this._secret = secret;
			this._type = "http://schemas.xmlsoap.org/ws/2005/02/trust/SymmetricKey";
		}

		// Token: 0x06000AF2 RID: 2802 RVA: 0x0002F948 File Offset: 0x0002E948
		public BinarySecret(byte[] secret, string type)
		{
			if (secret == null || secret.Length == 0)
			{
				throw new ArgumentNullException("secret");
			}
			if (type == null || type.Length == 0)
			{
				throw new ArgumentNullException("type");
			}
			this._secret = secret;
			this._type = type;
		}

		// Token: 0x06000AF3 RID: 2803 RVA: 0x0002F987 File Offset: 0x0002E987
		public BinarySecret(XmlElement element)
		{
			this.LoadXml(element);
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x0002F996 File Offset: 0x0002E996
		private void CheckValid()
		{
			if (this._secret == null)
			{
				throw new InvalidOperationException("BinarySecret has to contain a secret");
			}
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x0002F9AC File Offset: 0x0002E9AC
		public override XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wst", "BinarySecret", "http://schemas.xmlsoap.org/ws/2005/02/trust");
			if (this._type != null && this._type.Length > 0)
			{
				xmlElement.SetAttribute("Type", this._type);
			}
			xmlElement.InnerText = Convert.ToBase64String(this._secret);
			this.GetXmlAttributes(document, xmlElement);
			return xmlElement;
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x0002FA20 File Offset: 0x0002EA20
		public override void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			this._type = null;
			this._secret = null;
			base.AnyAttributes.Clear();
			for (int i = 0; i < element.Attributes.Count; i++)
			{
				XmlAttribute xmlAttribute = element.Attributes[i];
				if (xmlAttribute.LocalName == "Type" && xmlAttribute.NamespaceURI.Length == 0)
				{
					this._type = xmlAttribute.InnerText;
				}
				else
				{
					base.AnyAttributes.Add(xmlAttribute);
				}
			}
			this._secret = Convert.FromBase64String(Utility.GetNodeText(element, true));
			this.CheckValid();
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06000AF7 RID: 2807 RVA: 0x0002FAC9 File Offset: 0x0002EAC9
		// (set) Token: 0x06000AF8 RID: 2808 RVA: 0x0002FAD1 File Offset: 0x0002EAD1
		public string Type
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06000AF9 RID: 2809 RVA: 0x0002FADA File Offset: 0x0002EADA
		// (set) Token: 0x06000AFA RID: 2810 RVA: 0x0002FAE2 File Offset: 0x0002EAE2
		public byte[] Value
		{
			get
			{
				return this._secret;
			}
			set
			{
				if (value == null || value.Length == 0)
				{
					throw new ArgumentNullException("Value");
				}
				this._secret = value;
			}
		}

		// Token: 0x0400070D RID: 1805
		private string _type;

		// Token: 0x0400070E RID: 1806
		private byte[] _secret;

		// Token: 0x02000161 RID: 353
		public class Types
		{
			// Token: 0x0400070F RID: 1807
			public const string PublicKey = "http://schemas.xmlsoap.org/ws/2005/02/trust/PublicKey";

			// Token: 0x04000710 RID: 1808
			public const string SymmetricKey = "http://schemas.xmlsoap.org/ws/2005/02/trust/SymmetricKey";

			// Token: 0x04000711 RID: 1809
			public const string Nonce = "http://schemas.xmlsoap.org/ws/2005/02/trust/Nonce";
		}
	}
}
