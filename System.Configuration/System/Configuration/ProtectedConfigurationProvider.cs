using System;
using System.Configuration.Provider;
using System.IO;
using System.Xml;

namespace System.Configuration
{
	/// <summary>Is the base class to create providers for encrypting and decrypting protected-configuration data.</summary>
	// Token: 0x0200007C RID: 124
	public abstract class ProtectedConfigurationProvider : ProviderBase
	{
		/// <summary>Encrypts the passed <see cref="T:System.Xml.XmlNode" /> object from a configuration file.</summary>
		/// <param name="node">The <see cref="T:System.Xml.XmlNode" /> object to encrypt.</param>
		/// <returns>The <see cref="T:System.Xml.XmlNode" /> object containing encrypted data.</returns>
		// Token: 0x060004B7 RID: 1207
		public abstract XmlNode Encrypt(XmlNode node);

		/// <summary>Decrypts the passed <see cref="T:System.Xml.XmlNode" /> object from a configuration file.</summary>
		/// <param name="encryptedNode">The <see cref="T:System.Xml.XmlNode" /> object to decrypt.</param>
		/// <returns>The <see cref="T:System.Xml.XmlNode" /> object containing decrypted data.</returns>
		// Token: 0x060004B8 RID: 1208
		public abstract XmlNode Decrypt(XmlNode encryptedNode);

		// Token: 0x060004B9 RID: 1209 RVA: 0x000194C0 File Offset: 0x000176C0
		internal static void LoadXml(XmlDocument xmlDoc, string xmlText)
		{
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xmlText)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Ignore;
				xmlDoc.Load(xmlTextReader);
			}
		}
	}
}
