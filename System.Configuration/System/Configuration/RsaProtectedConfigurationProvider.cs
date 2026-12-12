using System;
using System.Collections.Specialized;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.Xml;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Win32;

namespace System.Configuration
{
	/// <summary>Provides a <see cref="T:System.Configuration.ProtectedConfigurationProvider" /> instance that uses RSA encryption to encrypt and decrypt configuration data.</summary>
	// Token: 0x02000084 RID: 132
	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public sealed class RsaProtectedConfigurationProvider : ProtectedConfigurationProvider
	{
		/// <summary>Decrypts the XML node passed to it.</summary>
		/// <param name="encryptedNode">The <see cref="T:System.Xml.XmlNode" /> to decrypt.</param>
		/// <returns>The decrypted XML node.</returns>
		// Token: 0x060004EF RID: 1263 RVA: 0x00019EB4 File Offset: 0x000180B4
		public override XmlNode Decrypt(XmlNode encryptedNode)
		{
			XmlDocument xmlDocument = new XmlDocument();
			RSACryptoServiceProvider cryptoServiceProvider = this.GetCryptoServiceProvider(false, true);
			xmlDocument.PreserveWhitespace = true;
			ProtectedConfigurationProvider.LoadXml(xmlDocument, encryptedNode.OuterXml);
			EncryptedXml encryptedXml = new FipsAwareEncryptedXml(xmlDocument);
			encryptedXml.AddKeyNameMapping(this._KeyName, cryptoServiceProvider);
			encryptedXml.DecryptDocument();
			cryptoServiceProvider.Clear();
			return xmlDocument.DocumentElement;
		}

		/// <summary>Encrypts the XML node passed to it.</summary>
		/// <param name="node">The <see cref="T:System.Xml.XmlNode" /> to encrypt.</param>
		/// <returns>An encrypted <see cref="T:System.Xml.XmlNode" /> object.</returns>
		// Token: 0x060004F0 RID: 1264 RVA: 0x00019F0C File Offset: 0x0001810C
		public override XmlNode Encrypt(XmlNode node)
		{
			RSACryptoServiceProvider cryptoServiceProvider = this.GetCryptoServiceProvider(false, false);
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.PreserveWhitespace = true;
			ProtectedConfigurationProvider.LoadXml(xmlDocument, "<foo>" + node.OuterXml + "</foo>");
			EncryptedXml encryptedXml = new EncryptedXml(xmlDocument);
			XmlElement documentElement = xmlDocument.DocumentElement;
			byte[] array;
			EncryptedData encryptedData;
			EncryptedKey encryptedKey;
			using (SymmetricAlgorithm symAlgorithmProvider = this.GetSymAlgorithmProvider())
			{
				array = encryptedXml.EncryptData(documentElement, symAlgorithmProvider, true);
				encryptedData = new EncryptedData();
				encryptedData.Type = "http://www.w3.org/2001/04/xmlenc#Element";
				encryptedData.EncryptionMethod = this.GetSymEncryptionMethod();
				encryptedData.KeyInfo = new KeyInfo();
				encryptedKey = new EncryptedKey();
				encryptedKey.EncryptionMethod = new EncryptionMethod(this.UseOAEP ? "http://www.w3.org/2001/04/xmlenc#rsa-oaep-mgf1p" : "http://www.w3.org/2001/04/xmlenc#rsa-1_5");
				encryptedKey.KeyInfo = new KeyInfo();
				encryptedKey.CipherData = new CipherData();
				encryptedKey.CipherData.CipherValue = EncryptedXml.EncryptKey(symAlgorithmProvider.Key, cryptoServiceProvider, this.UseOAEP);
			}
			KeyInfoName keyInfoName = new KeyInfoName();
			keyInfoName.Value = this._KeyName;
			encryptedKey.KeyInfo.AddClause(keyInfoName);
			KeyInfoEncryptedKey keyInfoEncryptedKey = new KeyInfoEncryptedKey(encryptedKey);
			encryptedData.KeyInfo.AddClause(keyInfoEncryptedKey);
			encryptedData.CipherData = new CipherData();
			encryptedData.CipherData.CipherValue = array;
			EncryptedXml.ReplaceElement(documentElement, encryptedData, true);
			cryptoServiceProvider.Clear();
			foreach (object obj in xmlDocument.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					foreach (object obj2 in xmlNode.ChildNodes)
					{
						XmlNode xmlNode2 = (XmlNode)obj2;
						if (xmlNode2.NodeType == XmlNodeType.Element)
						{
							return xmlNode2;
						}
					}
				}
			}
			return null;
		}

		/// <summary>Adds a key to the RSA key container.</summary>
		/// <param name="keySize">The size of the key to add.</param>
		/// <param name="exportable">
		///   <see langword="true" /> to indicate that the key is exportable; otherwise, <see langword="false" />.</param>
		// Token: 0x060004F1 RID: 1265 RVA: 0x0001A124 File Offset: 0x00018324
		public void AddKey(int keySize, bool exportable)
		{
			RSACryptoServiceProvider cryptoServiceProvider = this.GetCryptoServiceProvider(exportable, false);
			cryptoServiceProvider.KeySize = keySize;
			cryptoServiceProvider.PersistKeyInCsp = true;
			cryptoServiceProvider.Clear();
		}

		/// <summary>Removes a key from the RSA key container.</summary>
		// Token: 0x060004F2 RID: 1266 RVA: 0x0001A150 File Offset: 0x00018350
		public void DeleteKey()
		{
			RSACryptoServiceProvider cryptoServiceProvider = this.GetCryptoServiceProvider(false, true);
			cryptoServiceProvider.PersistKeyInCsp = false;
			cryptoServiceProvider.Clear();
		}

		/// <summary>Imports an RSA key into the key container.</summary>
		/// <param name="xmlFileName">The file name and path to import the key from.</param>
		/// <param name="exportable">
		///   <see langword="true" /> to indicate that the key is exportable; otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="path" /> is a zero-length string, contains only white space, or contains one or more invalid characters as defined by <see cref="F:System.IO.Path.InvalidPathChars" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="path" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.IO.PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
		/// <exception cref="T:System.IO.DirectoryNotFoundException">The specified path is invalid, such as being on an unmapped drive.</exception>
		/// <exception cref="T:System.IO.IOException">An error occurred while opening the file.</exception>
		/// <exception cref="T:System.UnauthorizedAccessException">
		///   <paramref name="path" /> specified a file that is write-only.  
		/// -or-  
		/// This operation is not supported on the current platform.  
		/// -or-  
		/// <paramref name="path" /> specified a directory.  
		/// -or-  
		/// The caller does not have the required permission.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">The file specified in <paramref name="path" /> was not found.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <paramref name="path" /> is in an invalid format.</exception>
		// Token: 0x060004F3 RID: 1267 RVA: 0x0001A174 File Offset: 0x00018374
		public void ImportKey(string xmlFileName, bool exportable)
		{
			RSACryptoServiceProvider cryptoServiceProvider = this.GetCryptoServiceProvider(exportable, false);
			cryptoServiceProvider.FromXmlString(File.ReadAllText(xmlFileName));
			cryptoServiceProvider.PersistKeyInCsp = true;
			cryptoServiceProvider.Clear();
		}

		/// <summary>Exports an RSA key from the key container.</summary>
		/// <param name="xmlFileName">The file name and path to export the key to.</param>
		/// <param name="includePrivateParameters">
		///   <see langword="true" /> to indicate that private parameters are exported; otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="path" /> is a zero-length string, contains only white space, or contains one or more invalid characters as defined by <see cref="F:System.IO.Path.InvalidPathChars" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="path" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.IO.PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
		/// <exception cref="T:System.IO.DirectoryNotFoundException">The specified path is invalid, such as being on an unmapped drive.</exception>
		/// <exception cref="T:System.IO.IOException">An error occurred while opening the file.</exception>
		/// <exception cref="T:System.UnauthorizedAccessException">
		///   <paramref name="path" /> specified a file that is read-only.  
		/// -or-  
		/// This operation is not supported on the current platform.  
		/// -or-  
		/// <paramref name="path" /> specified a directory.  
		/// -or-  
		/// The caller does not have the required permission.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">The file specified in <paramref name="path" /> was not found.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <paramref name="path" /> is in an invalid format.</exception>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
		// Token: 0x060004F4 RID: 1268 RVA: 0x0001A1A4 File Offset: 0x000183A4
		public void ExportKey(string xmlFileName, bool includePrivateParameters)
		{
			RSACryptoServiceProvider cryptoServiceProvider = this.GetCryptoServiceProvider(false, false);
			string text = cryptoServiceProvider.ToXmlString(includePrivateParameters);
			File.WriteAllText(xmlFileName, text);
			cryptoServiceProvider.Clear();
		}

		/// <summary>Gets the name of the key container.</summary>
		/// <returns>The name of the key container.</returns>
		// Token: 0x17000175 RID: 373
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x0001A1CF File Offset: 0x000183CF
		public string KeyContainerName
		{
			get
			{
				return this._KeyContainerName;
			}
		}

		/// <summary>Gets the name of the Windows cryptography API (crypto API) cryptographic service provider (CSP).</summary>
		/// <returns>The name of the CryptoAPI cryptographic service provider.</returns>
		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x0001A1D7 File Offset: 0x000183D7
		public string CspProviderName
		{
			get
			{
				return this._CspProviderName;
			}
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Configuration.RsaProtectedConfigurationProvider" /> object is using the machine key container.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Configuration.RsaProtectedConfigurationProvider" /> object is using the machine key container; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060004F7 RID: 1271 RVA: 0x0001A1DF File Offset: 0x000183DF
		public bool UseMachineContainer
		{
			get
			{
				return this._UseMachineContainer;
			}
		}

		/// <summary>Gets a value that indicates whether the provider is using Optimal Asymmetric Encryption Padding (OAEP) key exchange data.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Configuration.RsaProtectedConfigurationProvider" /> object is using Optimal Asymmetric Encryption Padding (OAEP) key exchange data; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060004F8 RID: 1272 RVA: 0x0001A1E7 File Offset: 0x000183E7
		public bool UseOAEP
		{
			get
			{
				return this._UseOAEP;
			}
		}

		/// <summary>Gets a value indicating whether the provider uses FIPS.</summary>
		/// <returns>
		///   <see langword="true" /> if the provider uses FIPS; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060004F9 RID: 1273 RVA: 0x0001A1EF File Offset: 0x000183EF
		public bool UseFIPS
		{
			get
			{
				return this._UseFIPS;
			}
		}

		/// <summary>Initializes the provider with default settings.</summary>
		/// <param name="name">The provider name to use for the object.</param>
		/// <param name="configurationValues">A <see cref="T:System.Collections.Specialized.NameValueCollection" /> collection of values to use when initializing the object.</param>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">
		///   <paramref name="configurationValues" /> includes one or more unrecognized values.</exception>
		// Token: 0x060004FA RID: 1274 RVA: 0x0001A1F8 File Offset: 0x000183F8
		public override void Initialize(string name, NameValueCollection configurationValues)
		{
			base.Initialize(name, configurationValues);
			this._KeyName = "Rsa Key";
			this._KeyContainerName = configurationValues["keyContainerName"];
			configurationValues.Remove("keyContainerName");
			if (this._KeyContainerName == null || this._KeyContainerName.Length < 1)
			{
				this._KeyContainerName = "NetFrameworkConfigurationKey";
			}
			this._CspProviderName = configurationValues["cspProviderName"];
			configurationValues.Remove("cspProviderName");
			this._UseMachineContainer = RsaProtectedConfigurationProvider.GetBooleanValue(configurationValues, "useMachineContainer", true);
			this._UseOAEP = RsaProtectedConfigurationProvider.GetBooleanValue(configurationValues, "useOAEP", true);
			this._UseFIPS = RsaProtectedConfigurationProvider.GetBooleanValue(configurationValues, "useFIPS", true);
			if (configurationValues.Count > 0)
			{
				throw new ConfigurationErrorsException(SR.GetString("Unrecognized_initialization_value", new object[] { configurationValues.GetKey(0) }));
			}
		}

		/// <summary>Gets the public key used by the provider.</summary>
		/// <returns>An <see cref="T:System.Security.Cryptography.RSAParameters" /> object that contains the public key used by the provider.</returns>
		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060004FB RID: 1275 RVA: 0x0001A2D0 File Offset: 0x000184D0
		public RSAParameters RsaPublicKey
		{
			get
			{
				return this.GetCryptoServiceProvider(false, false).ExportParameters(false);
			}
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x0001A2E0 File Offset: 0x000184E0
		private RSACryptoServiceProvider GetCryptoServiceProvider(bool exportable, bool keyMustExist)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider;
			try
			{
				CspParameters cspParameters = new CspParameters();
				cspParameters.KeyContainerName = this.KeyContainerName;
				cspParameters.KeyNumber = 1;
				cspParameters.ProviderType = 1;
				if (this.CspProviderName != null && this.CspProviderName.Length > 0)
				{
					cspParameters.ProviderName = this.CspProviderName;
				}
				if (this.UseMachineContainer)
				{
					cspParameters.Flags |= CspProviderFlags.UseMachineKeyStore;
				}
				if (!exportable && !keyMustExist)
				{
					cspParameters.Flags |= CspProviderFlags.UseNonExportableKey;
				}
				if (keyMustExist)
				{
					cspParameters.Flags |= CspProviderFlags.UseExistingKey;
				}
				rsacryptoServiceProvider = new RSACryptoServiceProvider(2048, cspParameters);
			}
			catch
			{
				this.ThrowBetterException(keyMustExist);
				throw;
			}
			return rsacryptoServiceProvider;
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x0001A394 File Offset: 0x00018594
		private void ThrowBetterException(bool keyMustExist)
		{
			SafeCryptContextHandle safeCryptContextHandle = null;
			try
			{
				int num = UnsafeNativeMethods.CryptAcquireContext(out safeCryptContextHandle, this.KeyContainerName, this.CspProviderName, 1U, this.UseMachineContainer ? 32U : 0U);
				if (num == 0)
				{
					int hrforLastWin32Error = Marshal.GetHRForLastWin32Error();
					if (hrforLastWin32Error != -2146893802 || keyMustExist)
					{
						if (hrforLastWin32Error - -2147024891 <= 1 || hrforLastWin32Error == -2146893802)
						{
							throw new ConfigurationErrorsException(SR.GetString("Key_container_doesnt_exist_or_access_denied"));
						}
						Marshal.ThrowExceptionForHR(hrforLastWin32Error);
					}
				}
			}
			finally
			{
				if (safeCryptContextHandle != null && !safeCryptContextHandle.IsInvalid)
				{
					safeCryptContextHandle.Dispose();
				}
			}
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x0001A42C File Offset: 0x0001862C
		private static bool GetBooleanValue(NameValueCollection configurationValues, string valueName, bool defaultValue)
		{
			string text = configurationValues[valueName];
			if (text == null)
			{
				return defaultValue;
			}
			configurationValues.Remove(valueName);
			if (text == "true")
			{
				return true;
			}
			if (text == "false")
			{
				return false;
			}
			throw new ConfigurationErrorsException(SR.GetString("Config_invalid_boolean_attribute", new object[] { valueName }));
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x0001A484 File Offset: 0x00018684
		private SymmetricAlgorithm GetSymAlgorithmProvider()
		{
			SymmetricAlgorithm symmetricAlgorithm;
			if (this.UseFIPS)
			{
				symmetricAlgorithm = new AesCryptoServiceProvider();
			}
			else
			{
				symmetricAlgorithm = new TripleDESCryptoServiceProvider();
			}
			return symmetricAlgorithm;
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x0001A4A8 File Offset: 0x000186A8
		private EncryptionMethod GetSymEncryptionMethod()
		{
			if (!this.UseFIPS)
			{
				return new EncryptionMethod("http://www.w3.org/2001/04/xmlenc#tripledes-cbc");
			}
			return new EncryptionMethod("http://www.w3.org/2001/04/xmlenc#aes256-cbc");
		}

		// Token: 0x040002DC RID: 732
		private const string DefaultRsaKeyContainerName = "NetFrameworkConfigurationKey";

		// Token: 0x040002DD RID: 733
		private string _KeyName;

		// Token: 0x040002DE RID: 734
		private string _KeyContainerName;

		// Token: 0x040002DF RID: 735
		private string _CspProviderName;

		// Token: 0x040002E0 RID: 736
		private bool _UseMachineContainer;

		// Token: 0x040002E1 RID: 737
		private bool _UseOAEP;

		// Token: 0x040002E2 RID: 738
		private bool _UseFIPS;

		// Token: 0x040002E3 RID: 739
		private const uint PROV_Rsa_FULL = 1U;

		// Token: 0x040002E4 RID: 740
		private const uint CRYPT_MACHINE_KEYSET = 32U;
	}
}
