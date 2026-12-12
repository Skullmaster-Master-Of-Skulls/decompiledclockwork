using System;
using System.Security.Permissions;
using System.Xml;

namespace System.Security.Cryptography.Xml
{
	/// <summary>Wraps the <see cref="T:System.Security.Cryptography.Xml.EncryptedKey" /> class, it to be placed as a subelement of the <see cref="T:System.Security.Cryptography.Xml.KeyInfo" /> class.</summary>
	// Token: 0x0200004A RID: 74
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public class KeyInfoEncryptedKey : KeyInfoClause
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.Xml.KeyInfoEncryptedKey" /> class.</summary>
		// Token: 0x0600024F RID: 591 RVA: 0x0000A2F3 File Offset: 0x000084F3
		public KeyInfoEncryptedKey()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.Xml.KeyInfoEncryptedKey" /> class using an <see cref="T:System.Security.Cryptography.Xml.EncryptedKey" /> object.</summary>
		/// <param name="encryptedKey">An <see cref="T:System.Security.Cryptography.Xml.EncryptedKey" /> object that encapsulates an encrypted key.</param>
		// Token: 0x06000250 RID: 592 RVA: 0x0000A40D File Offset: 0x0000860D
		public KeyInfoEncryptedKey(EncryptedKey encryptedKey)
		{
			this.m_encryptedKey = encryptedKey;
		}

		/// <summary>Gets or sets an <see cref="T:System.Security.Cryptography.Xml.EncryptedKey" /> object that encapsulates an encrypted key.</summary>
		/// <returns>An <see cref="T:System.Security.Cryptography.Xml.EncryptedKey" /> object that encapsulates an encrypted key.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The <see cref="P:System.Security.Cryptography.Xml.KeyInfoEncryptedKey.EncryptedKey" /> property is <see langword="null" />.</exception>
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000251 RID: 593 RVA: 0x0000A41C File Offset: 0x0000861C
		// (set) Token: 0x06000252 RID: 594 RVA: 0x0000A424 File Offset: 0x00008624
		public EncryptedKey EncryptedKey
		{
			get
			{
				return this.m_encryptedKey;
			}
			set
			{
				this.m_encryptedKey = value;
			}
		}

		/// <summary>Returns an XML representation of a <see cref="T:System.Security.Cryptography.Xml.KeyInfoEncryptedKey" /> object.</summary>
		/// <returns>An XML representation of a <see cref="T:System.Security.Cryptography.Xml.KeyInfoEncryptedKey" /> object.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The encrypted key is <see langword="null" />.</exception>
		// Token: 0x06000253 RID: 595 RVA: 0x0000A42D File Offset: 0x0000862D
		public override XmlElement GetXml()
		{
			if (this.m_encryptedKey == null)
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_InvalidElement"), "KeyInfoEncryptedKey");
			}
			return this.m_encryptedKey.GetXml();
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000A457 File Offset: 0x00008657
		internal override XmlElement GetXml(XmlDocument xmlDocument)
		{
			if (this.m_encryptedKey == null)
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_InvalidElement"), "KeyInfoEncryptedKey");
			}
			return this.m_encryptedKey.GetXml(xmlDocument);
		}

		/// <summary>Parses the input <see cref="T:System.Xml.XmlElement" /> object and configures the internal state of the <see cref="T:System.Security.Cryptography.Xml.KeyInfoEncryptedKey" /> object to match.</summary>
		/// <param name="value">The <see cref="T:System.Xml.XmlElement" /> object that specifies the state of the <see cref="T:System.Security.Cryptography.Xml.KeyInfoEncryptedKey" /> object.</param>
		// Token: 0x06000255 RID: 597 RVA: 0x0000A482 File Offset: 0x00008682
		public override void LoadXml(XmlElement value)
		{
			this.m_encryptedKey = new EncryptedKey();
			this.m_encryptedKey.LoadXml(value);
		}

		// Token: 0x040003ED RID: 1005
		private EncryptedKey m_encryptedKey;
	}
}
