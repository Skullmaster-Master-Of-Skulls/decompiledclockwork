using System;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x0200010B RID: 267
	public class SerializableTokenWrapper<TSecurityToken> : IXmlSerializable where TSecurityToken : SecurityToken
	{
		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060008D9 RID: 2265 RVA: 0x00025765 File Offset: 0x00024765
		// (set) Token: 0x060008DA RID: 2266 RVA: 0x0002576D File Offset: 0x0002476D
		public TSecurityToken Token
		{
			get
			{
				return this._token;
			}
			set
			{
				this._token = value;
			}
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x00025776 File Offset: 0x00024776
		public SerializableTokenWrapper()
		{
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x0002577E File Offset: 0x0002477E
		public SerializableTokenWrapper(TSecurityToken token)
		{
			this._token = token;
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x0002578D File Offset: 0x0002478D
		public void WriteXml(XmlWriter writer)
		{
			this.WriteToken(writer, this._token);
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x0002579C File Offset: 0x0002479C
		public void ReadXml(XmlReader reader)
		{
			this.Token = this.ReadToken(reader);
		}

		// Token: 0x060008DF RID: 2271 RVA: 0x000257AB File Offset: 0x000247AB
		public XmlSchema GetSchema()
		{
			return null;
		}

		// Token: 0x060008E0 RID: 2272 RVA: 0x000257B0 File Offset: 0x000247B0
		public void WriteToken(XmlWriter writer, TSecurityToken token)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			if (token == null)
			{
				writer.WriteStartElement("null");
				writer.WriteEndElement();
				return;
			}
			XmlElement xml = token.GetXml(SerializableTokenWrapper<TSecurityToken>.document);
			writer.WriteNode(new XmlNodeReader(xml), false);
		}

		// Token: 0x060008E1 RID: 2273 RVA: 0x00025808 File Offset: 0x00024808
		public TSecurityToken ReadToken(XmlReader reader)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			TSecurityToken tsecurityToken = default(TSecurityToken);
			if (reader.NodeType == XmlNodeType.Element)
			{
				if (reader.Name == "null")
				{
					bool isEmptyElement = reader.IsEmptyElement;
					reader.ReadStartElement();
					if (!isEmptyElement)
					{
						reader.ReadEndElement();
					}
				}
				else
				{
					XmlElement xmlElement = SerializableTokenWrapper<TSecurityToken>.document.ReadNode(reader) as XmlElement;
					if (xmlElement == null)
					{
						throw new FormatException("Security token cannot be deserialized because the token XML cannot be parsed.");
					}
					SecurityToken tokenFromXml = SecurityTokenManager.GetTokenFromXml(xmlElement);
					if (tokenFromXml == null)
					{
						throw new InvalidOperationException("Token XML cannot be deserialized through the list of registered token managers.");
					}
					if (!typeof(TSecurityToken).IsAssignableFrom(tokenFromXml.GetType()))
					{
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Deserialized token is of type '{0}' but expected token type was '{1}'", new object[]
						{
							tokenFromXml.GetType().ToString(),
							typeof(TSecurityToken).ToString()
						}));
					}
					tsecurityToken = (TSecurityToken)((object)tokenFromXml);
				}
				return tsecurityToken;
			}
			throw new FormatException("Security token cannot be deserialized because the reader is not positioned at an element.");
		}

		// Token: 0x04000666 RID: 1638
		private TSecurityToken _token;

		// Token: 0x04000667 RID: 1639
		private static XmlDocument document = new XmlDocument();
	}
}
