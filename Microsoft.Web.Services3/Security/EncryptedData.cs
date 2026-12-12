using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Xml;
using Microsoft.Web.Services3.Configuration;
using Microsoft.Web.Services3.Security.Cryptography;
using Microsoft.Web.Services3.Security.Tokens;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000170 RID: 368
	public sealed class EncryptedData : ISecurityElement, IXmlElement
	{
		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000B4F RID: 2895 RVA: 0x00030BA5 File Offset: 0x0002FBA5
		internal string Id
		{
			get
			{
				return this._id;
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000B50 RID: 2896 RVA: 0x00030BAD File Offset: 0x0002FBAD
		internal Dictionary<XmlElement, string> TargetElementToEncryptedDataIdMap
		{
			get
			{
				if (this.targetElementToEncryptedDataIdMap == null)
				{
					this.targetElementToEncryptedDataIdMap = new Dictionary<XmlElement, string>();
				}
				return this.targetElementToEncryptedDataIdMap;
			}
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x00030BC8 File Offset: 0x0002FBC8
		public EncryptedData(SecurityToken token)
			: this(token, null)
		{
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x00030BD2 File Offset: 0x0002FBD2
		public EncryptedData(SecurityToken token, string reference)
		{
			this._encryptedDataItems = new ArrayList();
			this._referenceListInsideEKT = true;
			base..ctor();
			this.Initialize(token, reference, this._referenceListInsideEKT);
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x00030BFA File Offset: 0x0002FBFA
		public EncryptedData(EncryptedKeyToken token, bool referenceListInsideToken)
			: this(token, null, referenceListInsideToken)
		{
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x00030C05 File Offset: 0x0002FC05
		public EncryptedData(EncryptedKeyToken token, string reference, bool referenceListInsideToken)
		{
			this._encryptedDataItems = new ArrayList();
			this._referenceListInsideEKT = true;
			base..ctor();
			this.Initialize(token, reference, referenceListInsideToken);
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x00030C28 File Offset: 0x0002FC28
		private void Initialize(SecurityToken token, string reference, bool referenceListInside)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			if (!token.IsCurrent)
			{
				throw new ArgumentException(SR.GetString("WSE511", new object[] { token.Id }));
			}
			if (!token.SupportsDataEncryption)
			{
				throw new ArgumentException(SR.GetString("WSE527"));
			}
			if (reference == null)
			{
				this._includeBodyElement = true;
			}
			KeyAlgorithm keyAlgorithm;
			if (token is X509SecurityToken)
			{
				keyAlgorithm = ((X509SecurityToken)token).PublicKey;
			}
			else
			{
				keyAlgorithm = token.Key;
			}
			if (keyAlgorithm == null)
			{
				throw new ArgumentException(SR.GetString("WSE505"));
			}
			if (reference != null && !reference.StartsWith("#", StringComparison.Ordinal))
			{
				throw new ArgumentException(SR.GetString("Cryptography_Xml_InvalidReference"));
			}
			this._token = token;
			this._referenceListInsideEKT = referenceListInside;
			if (keyAlgorithm is AsymmetricKeyAlgorithm)
			{
				this._encryptionKey = ((AsymmetricKeyAlgorithm)keyAlgorithm).GenerateSessionKey();
				this._encryptedKey = new EncryptedKey(token, this._encryptionKey.KeyBytes);
				if (this._encryptionKey.EncryptionFormatter == null)
				{
					throw new InvalidOperationException(SR.GetString("WSE527"));
				}
			}
			else
			{
				if (((SymmetricKeyAlgorithm)keyAlgorithm).EncryptionFormatter == null)
				{
					throw new InvalidOperationException(SR.GetString("WSE527"));
				}
				if (token is EncryptedKeyToken && referenceListInside)
				{
					this._encryptionKey = keyAlgorithm as SymmetricKeyAlgorithm;
					this._encryptedKey = ((EncryptedKeyToken)token).EncryptedKey;
				}
			}
			if (reference != null)
			{
				this.AddReference(new EncryptionReference(reference));
			}
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x00030D90 File Offset: 0x0002FD90
		public EncryptedData(XmlElement element)
		{
			this._encryptedDataItems = new ArrayList();
			this._referenceListInsideEKT = true;
			base..ctor();
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			this._encryptedDataItems.Add(element);
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x00030DC8 File Offset: 0x0002FDC8
		public EncryptedData(XmlElement element, EncryptedKey encryptedKey)
		{
			this._encryptedDataItems = new ArrayList();
			this._referenceListInsideEKT = true;
			base..ctor();
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (encryptedKey == null)
			{
				throw new ArgumentNullException("encryptedKey");
			}
			this._encryptedKey = encryptedKey;
			this._encryptedDataItems.Add(element);
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x00030E1D File Offset: 0x0002FE1D
		public void AddReference(EncryptionReference reference)
		{
			this.EncryptionReferences.Add(reference);
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x00030E2B File Offset: 0x0002FE2B
		public void AddReference(string reference, string type)
		{
			this.EncryptionReferences.Add(new EncryptionReference(reference, type));
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000B5A RID: 2906 RVA: 0x00030E3F File Offset: 0x0002FE3F
		// (set) Token: 0x06000B5B RID: 2907 RVA: 0x00030E5B File Offset: 0x0002FE5B
		public Security Container
		{
			get
			{
				if (this._encryptedKey != null)
				{
					return this._encryptedKey.Container;
				}
				return this._container;
			}
			set
			{
				if (this._encryptedKey != null)
				{
					this._encryptedKey.Container = value;
					return;
				}
				this._container = value;
			}
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x00030E7C File Offset: 0x0002FE7C
		public void Decrypt()
		{
			if (this._encryptedKey != null)
			{
				this._encryptedKey.Decrypt();
			}
			foreach (object obj in this._encryptedDataItems)
			{
				XmlElement xmlElement = (XmlElement)obj;
				this.LoadXml(xmlElement);
				this.Decrypt(xmlElement);
			}
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x00030EF0 File Offset: 0x0002FEF0
		public XmlElement Decrypt(XmlElement encryptedElement)
		{
			if (this._cipherData == null || this._cipherData.CipherValue == null)
			{
				throw new InvalidOperationException();
			}
			if (encryptedElement == null || encryptedElement.ParentNode == null)
			{
				throw new InvalidOperationException();
			}
			if (SoapHelper.IsBodyElement(encryptedElement.ParentNode))
			{
				this._includeBodyElement = true;
			}
			XmlElement xmlElement = encryptedElement.ParentNode as XmlElement;
			EncryptionFormatter encryptionFormatter;
			if (this._encryptedKey == null)
			{
				KeyAlgorithm keyAlgorithm = this.ResolveDecryptionKey(this.EncryptionMethod.Algorithm, this._keyInfo);
				encryptionFormatter = keyAlgorithm.EncryptionFormatter;
			}
			else
			{
				this._encryptedKey.Decrypt();
				encryptionFormatter = KeyAlgorithm.CreateEncryptionFormatter(this.EncryptionMethod.Algorithm) as SymmetricEncryptionFormatter;
				if (encryptionFormatter == null)
				{
					throw new CryptographicException(SR.GetString("WSE2223", new object[] { this.EncryptionMethod.Algorithm }));
				}
				((SymmetricEncryptionFormatter)encryptionFormatter).KeyBytes = this._encryptedKey.KeyBytes;
			}
			byte[] array;
			try
			{
				array = encryptionFormatter.Decrypt(this._cipherData.CipherValue);
			}
			catch (Exception ex)
			{
				throw new SecurityFault("The signature or decryption was invalid", SecurityFault.FailedCheckCode, ex);
			}
			XmlElement xmlElement2 = null;
			if (this._type == null || this._type == "http://www.w3.org/2001/04/xmlenc#Content")
			{
				xmlElement.InnerXml = Encoding.UTF8.GetString(array);
				xmlElement2 = xmlElement;
			}
			else
			{
				ArrayList arrayList = new ArrayList();
				ArrayList arrayList2 = new ArrayList();
				ArrayList arrayList3 = arrayList;
				foreach (object obj in xmlElement.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode == encryptedElement)
					{
						arrayList3 = arrayList2;
					}
					else
					{
						arrayList3.Add(xmlNode);
					}
				}
				xmlElement.InnerXml = Encoding.UTF8.GetString(array);
				if (xmlElement.ChildNodes.Count != 1 || !(xmlElement.ChildNodes[0] is XmlElement))
				{
					throw new SecurityFault("The signature or decryption was invalid", SecurityFault.FailedCheckCode, new InvalidOperationException("When an EncryptedData uses the Element type, its cipher data, when decrypted, must contain one and only one xml Element."));
				}
				xmlElement2 = xmlElement.ChildNodes[0] as XmlElement;
				foreach (object obj2 in arrayList)
				{
					XmlNode xmlNode2 = (XmlNode)obj2;
					xmlElement.InsertBefore(xmlNode2, xmlElement2);
				}
				foreach (object obj3 in arrayList2)
				{
					XmlNode xmlNode3 = (XmlNode)obj3;
					xmlElement.AppendChild(xmlNode3);
				}
			}
			this.TargetElementList.Add(xmlElement2);
			this.TargetElementToEncryptedDataIdMap.Add(xmlElement2, this._id);
			return xmlElement2;
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x000311D8 File Offset: 0x000301D8
		public void Encrypt(XmlDocument message)
		{
			if (message == null)
			{
				throw new ArgumentNullException("message");
			}
			if (this.EncryptionKey == null)
			{
				throw new SecurityFault("An error was discovered processing the <Security> header", SecurityFault.InvalidSecurityCode);
			}
			if (this._token is EncryptedKeyToken && !this.Tokens.Contains(this._token) && this._referenceListInsideEKT)
			{
				this._encryptedKey = null;
				this._referenceListInsideEKT = false;
			}
			if (this.EncryptionReferences.Count != 0)
			{
				if (this._includeBodyElement)
				{
					XmlElement soapBody = Utility.GetSoapBody(message);
					if (soapBody == null)
					{
						throw new CryptographicException(SR.GetString("WSE501"));
					}
					this.Encrypt(message, soapBody, "http://www.w3.org/2001/04/xmlenc#Content", null);
				}
				foreach (object obj in this.EncryptionReferences)
				{
					EncryptionReference encryptionReference = (EncryptionReference)obj;
					string text;
					if (encryptionReference.Reference.StartsWith("#", StringComparison.Ordinal))
					{
						text = encryptionReference.Reference.Substring(1);
					}
					else
					{
						text = encryptionReference.Reference;
					}
					XmlElement idElement = this.GetIdElement(message, text);
					if (idElement == null)
					{
						throw new CryptographicException(SR.GetString("WSE501"));
					}
					this.Encrypt(message, idElement, encryptionReference.Type, encryptionReference.Id);
				}
				return;
			}
			if (!this._includeBodyElement)
			{
				throw new CryptographicException(SR.GetString("WSE501"));
			}
			XmlElement soapBody2 = Utility.GetSoapBody(message);
			if (soapBody2 == null)
			{
				throw new CryptographicException(SR.GetString("WSE501"));
			}
			this.Encrypt(message, soapBody2, "http://www.w3.org/2001/04/xmlenc#Content", null);
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x0003136C File Offset: 0x0003036C
		private void Encrypt(XmlDocument message, XmlElement targetElement, string type, string id)
		{
			if (id == null)
			{
				id = "Enc-" + Guid.NewGuid().ToString();
			}
			if (type == null || type == "http://www.w3.org/2001/04/xmlenc#Content")
			{
				XmlElement xmlElement = this.EncryptContent(message, targetElement, id);
				targetElement.InnerXml = string.Empty;
				targetElement.AppendChild(xmlElement);
			}
			else
			{
				if (SoapHelper.IsHeaderElement(targetElement.ParentNode))
				{
					throw new CryptographicException(SR.GetString("WSE573", new object[] { "http://www.w3.org/2001/04/xmlenc#Element" }));
				}
				XmlElement xmlElement = this.EncryptElement(message, targetElement, id);
				targetElement.ParentNode.ReplaceChild(xmlElement, targetElement);
			}
			this.ReferenceList.Prepend(id);
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x00031424 File Offset: 0x00030424
		internal XmlElement EncryptContent(XmlDocument document, XmlElement element, string id)
		{
			if (id == null)
			{
				throw new ArgumentNullException("id");
			}
			this._id = id;
			EncryptionFormatter encryptionFormatter = this.EncryptionKey.EncryptionFormatter;
			this._ciphertext = encryptionFormatter.Encrypt(Encoding.UTF8.GetBytes(element.InnerXml));
			this._type = "http://www.w3.org/2001/04/xmlenc#Content";
			return this.GetXml(document);
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x00031480 File Offset: 0x00030480
		private XmlElement EncryptElement(XmlDocument document, XmlElement element, string id)
		{
			if (id == null)
			{
				throw new ArgumentNullException("id");
			}
			this._id = id;
			EncryptionFormatter encryptionFormatter = this.EncryptionKey.EncryptionFormatter;
			this._ciphertext = encryptionFormatter.Encrypt(Encoding.UTF8.GetBytes(element.OuterXml));
			this._type = "http://www.w3.org/2001/04/xmlenc#Element";
			return this.GetXml(document);
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000B62 RID: 2914 RVA: 0x000314DC File Offset: 0x000304DC
		private SymmetricKeyAlgorithm EncryptionKey
		{
			get
			{
				SymmetricKeyAlgorithm symmetricKeyAlgorithm = null;
				if (this._encryptionKey != null)
				{
					symmetricKeyAlgorithm = this._encryptionKey;
				}
				else if (this._token != null && this._token.Key is SymmetricKeyAlgorithm)
				{
					if (!this._token.IsCurrent)
					{
						throw new InvalidOperationException(SR.GetString("WSE511", new object[] { this._token.Id }));
					}
					symmetricKeyAlgorithm = this._token.Key as SymmetricKeyAlgorithm;
				}
				return symmetricKeyAlgorithm;
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000B63 RID: 2915 RVA: 0x0003155C File Offset: 0x0003055C
		public EncryptionMethod EncryptionMethod
		{
			get
			{
				if (this._encryptionMethod != null)
				{
					return this._encryptionMethod;
				}
				this._encryptionMethod = new EncryptionMethod(this.EncryptionKey.EncryptionFormatter.AlgorithmURI);
				if (this.EncryptionKey.EncryptionFormatter.Parameters != null && this.EncryptionKey.EncryptionFormatter.Parameters.Length != 0)
				{
					this._encryptionMethod.Parameters = this.EncryptionKey.EncryptionFormatter.Parameters;
				}
				return this._encryptionMethod;
			}
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x000315E0 File Offset: 0x000305E0
		private XmlElement GetIdElement(XmlDocument document, string idValue)
		{
			if (document == null || idValue == null || idValue.Length == 0)
			{
				return null;
			}
			if (idValue.StartsWith("#", StringComparison.Ordinal))
			{
				return this.GetIdElement(document.DocumentElement, idValue.Substring(1));
			}
			return this.GetIdElement(document.DocumentElement, idValue);
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x0003162C File Offset: 0x0003062C
		private XmlElement GetIdElement(XmlElement element, string idValue)
		{
			string text = SoapHelper.TryGetIdFromElement(element);
			if (text != null && text.Length != 0 && text == idValue)
			{
				return element;
			}
			XmlElement xmlElement = null;
			int num = 0;
			while (num < element.ChildNodes.Count && xmlElement == null)
			{
				XmlElement xmlElement2 = element.ChildNodes[num] as XmlElement;
				if (xmlElement2 != null)
				{
					xmlElement = this.GetIdElement(xmlElement2, idValue);
				}
				num++;
			}
			return xmlElement;
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000B66 RID: 2918 RVA: 0x00031690 File Offset: 0x00030690
		public EncryptionReferenceCollection EncryptionReferences
		{
			get
			{
				if (this._encryptionReferences == null)
				{
					this._encryptionReferences = new EncryptionReferenceCollection();
				}
				return this._encryptionReferences;
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000B67 RID: 2919 RVA: 0x000316AB File Offset: 0x000306AB
		// (set) Token: 0x06000B68 RID: 2920 RVA: 0x000316B3 File Offset: 0x000306B3
		public bool IncludeBodyElement
		{
			get
			{
				return this._includeBodyElement;
			}
			set
			{
				this._includeBodyElement = value;
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000B69 RID: 2921 RVA: 0x000316BC File Offset: 0x000306BC
		public string Reference
		{
			get
			{
				if (this._encryptionReferences != null && this._encryptionReferences.Count > 1)
				{
					return this._encryptionReferences[0].Reference;
				}
				return null;
			}
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x000316E8 File Offset: 0x000306E8
		private KeyAlgorithm ResolveDecryptionKey(string algorithmUri, KeyInfo keyInfo)
		{
			if (algorithmUri == null || algorithmUri.Length == 0)
			{
				throw new ArgumentNullException("algorithmUri");
			}
			if (keyInfo == null)
			{
				throw new ArgumentNullException("keyinfo");
			}
			this._token = SecurityTokenManager.GetTokenFromKeyInfo(keyInfo);
			if (this._token == null || this._token.Key == null)
			{
				throw new SecurityFault("Referenced security token could not be retrieved", SecurityFault.SecurityTokenUnavailableCode, new InvalidOperationException(SR.GetString("WSE590", new object[] { KeyInfoHelper.GetXmlKeyInfo(new XmlDocument(), keyInfo).OuterXml })));
			}
			KeyAlgorithm key = this._token.Key;
			if (key is AsymmetricKeyAlgorithm)
			{
				if (algorithmUri != ((AsymmetricKeyAlgorithm)key).KeyExchangeFormatter.AlgorithmURI)
				{
					throw new SecurityFault("An unsupported signature or encryption algorithm was used", SecurityFault.UnsupportedAlgorithmCode);
				}
			}
			else if (algorithmUri != ((SymmetricKeyAlgorithm)key).EncryptionFormatter.AlgorithmURI)
			{
				throw new SecurityFault("An unsupported signature or encryption algorithm was used", SecurityFault.UnsupportedAlgorithmCode);
			}
			return this._token.Key;
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000B6B RID: 2923 RVA: 0x000317E3 File Offset: 0x000307E3
		public SecurityToken SecurityToken
		{
			get
			{
				if (this._token == null && this._encryptedKey != null)
				{
					return this._encryptedKey.SecurityToken;
				}
				return this._token;
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000B6C RID: 2924 RVA: 0x00031807 File Offset: 0x00030807
		public EncryptedKey EncryptedKey
		{
			get
			{
				return this._encryptedKey;
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000B6D RID: 2925 RVA: 0x0003180F File Offset: 0x0003080F
		// (set) Token: 0x06000B6E RID: 2926 RVA: 0x00031817 File Offset: 0x00030817
		public KeyInfo KeyInfo
		{
			get
			{
				return this._keyInfo;
			}
			set
			{
				this._keyInfo = value;
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000B6F RID: 2927 RVA: 0x00031820 File Offset: 0x00030820
		internal ReferenceList ReferenceList
		{
			get
			{
				ReferenceList referenceList;
				if (this._encryptedKey != null)
				{
					referenceList = this._encryptedKey.ReferenceList;
				}
				else
				{
					if (this._referenceList == null)
					{
						this._referenceList = new ReferenceList();
					}
					referenceList = this._referenceList;
				}
				return referenceList;
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000B70 RID: 2928 RVA: 0x00031860 File Offset: 0x00030860
		internal bool ReferenceListInsideEKT
		{
			get
			{
				return this._referenceListInsideEKT;
			}
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x00031868 File Offset: 0x00030868
		public XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			if (this.Reference != null && this.Container != null && !this.Container.IncludeSignatureConfirmation && this.Container.SignatureConfirmationCollection.ContainsReference(this.Reference))
			{
				throw new InvalidOperationException(SR.GetString("WSE580"));
			}
			XmlElement xmlElement = document.CreateElement("xenc", "EncryptedData", "http://www.w3.org/2001/04/xmlenc#");
			xmlElement.SetAttribute("Id", this._id);
			xmlElement.SetAttribute("Type", this._type);
			xmlElement.AppendChild(this.EncryptionMethod.GetXml(document));
			if (this._encryptedKey == null || !this._referenceListInsideEKT)
			{
				if (this._keyInfo == null)
				{
					if (this.Tokens != null && this.Tokens.Contains(this._token))
					{
						this._keyInfo = this._token.AttachedReference;
					}
					else
					{
						if (this._token != null)
						{
							this._keyInfo = this._token.UnattachedReference;
						}
						if (this._keyInfo == null || this._keyInfo.Count == 0)
						{
							throw new InvalidOperationException("Key info is required to reference a token which is not in the message");
						}
					}
				}
				xmlElement.AppendChild(KeyInfoHelper.GetXmlKeyInfo(document, this.KeyInfo));
			}
			if (this._ciphertext != null)
			{
				xmlElement.AppendChild(new CipherData
				{
					CipherValue = this._ciphertext
				}.GetXml(document));
			}
			return xmlElement;
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x000319D4 File Offset: 0x000309D4
		public void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (string.Compare(element.LocalName, "EncryptedData", StringComparison.Ordinal) != 0 || string.Compare(element.NamespaceURI, "http://www.w3.org/2001/04/xmlenc#", StringComparison.Ordinal) != 0)
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "EncryptedData", element.LocalName, element.NamespaceURI }));
			}
			if (element.HasAttribute("Type"))
			{
				this._type = element.GetAttribute("Type");
				if (string.Compare(this._type, "http://www.w3.org/2001/04/xmlenc#Element", StringComparison.Ordinal) != 0 && string.Compare(this._type, "http://www.w3.org/2001/04/xmlenc#Content", StringComparison.Ordinal) != 0)
				{
					throw new ArgumentException(SR.GetString("WSE2226", new object[] { "EncryptedData" }));
				}
			}
			if (element.HasAttribute("Id"))
			{
				this._id = element.GetAttribute("Id");
			}
			foreach (object obj in element.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode is XmlElement)
				{
					XmlElement xmlElement = xmlNode as XmlElement;
					string namespaceURI;
					if ((namespaceURI = xmlElement.NamespaceURI) != null)
					{
						string localName2;
						if (!(namespaceURI == "http://www.w3.org/2001/04/xmlenc#"))
						{
							if (namespaceURI == "http://www.w3.org/2000/09/xmldsig#")
							{
								string localName;
								if ((localName = xmlElement.LocalName) != null && localName == "KeyInfo")
								{
									this._keyInfo = KeyInfoHelper.LoadXmlKeyInfo(xmlElement);
								}
							}
						}
						else if ((localName2 = xmlElement.LocalName) != null)
						{
							if (!(localName2 == "CipherData"))
							{
								if (localName2 == "EncryptionMethod")
								{
									this._encryptionMethod = new EncryptionMethod(xmlElement);
								}
							}
							else
							{
								this._cipherData = new CipherData(xmlElement);
							}
						}
					}
				}
			}
			if (this._cipherData == null)
			{
				throw new SecurityFault("An error was discovered processing the <Security> header", SecurityFault.InvalidSecurityCode);
			}
			if (this._encryptionMethod == null || this._encryptionMethod.Algorithm == null || this._encryptionMethod.Algorithm.Length == 0 || !WebServicesConfiguration.SecurityConfiguration.Cryptography.EncryptionFormatters.Contains(this._encryptionMethod.Algorithm))
			{
				throw new SecurityFault("An unsupported signature or encryption algorithm was used", SecurityFault.UnsupportedAlgorithmCode);
			}
			if (this._encryptedKey == null && (this._keyInfo == null || this._keyInfo.Count == 0))
			{
				throw new SecurityFault("An error was discovered processing the <Security> header", SecurityFault.InvalidSecurityCode);
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000B73 RID: 2931 RVA: 0x00031C60 File Offset: 0x00030C60
		public XmlElement TargetElement
		{
			get
			{
				if (this.TargetElementList.Count == 0)
				{
					return null;
				}
				if (this.TargetElementList.Count == 1)
				{
					return this.TargetElementList[0];
				}
				throw new InvalidOperationException("Please use TargetElementList property since you have multiple target elements");
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000B74 RID: 2932 RVA: 0x00031C96 File Offset: 0x00030C96
		public XmlElementCollection TargetElementList
		{
			get
			{
				if (this._targetElementList == null)
				{
					this._targetElementList = new XmlElementCollection();
				}
				return this._targetElementList;
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000B75 RID: 2933 RVA: 0x00031CB4 File Offset: 0x00030CB4
		private SecurityTokenCollection Tokens
		{
			get
			{
				SecurityTokenCollection securityTokenCollection = null;
				if (this.Container != null)
				{
					securityTokenCollection = this.Container.Tokens;
				}
				else if (SoapContext.Current != null)
				{
					securityTokenCollection = SoapContext.Current.Security.Tokens;
				}
				return securityTokenCollection;
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000B76 RID: 2934 RVA: 0x00031CF1 File Offset: 0x00030CF1
		// (set) Token: 0x06000B77 RID: 2935 RVA: 0x00031D30 File Offset: 0x00030D30
		public string Type
		{
			get
			{
				if (this.EncryptionReferences.Count == 0)
				{
					return "http://www.w3.org/2001/04/xmlenc#Content";
				}
				if (this.EncryptionReferences.Count == 1)
				{
					return this.EncryptionReferences[0].Type;
				}
				throw new InvalidOperationException("Please use EncryptionReferences collection to find the right target element and its type");
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("Type");
				}
				if (value != "http://www.w3.org/2001/04/xmlenc#Content" && value != "http://www.w3.org/2001/04/xmlenc#Element")
				{
					throw new ArgumentException(SR.GetString("WSE540", new object[] { "http://www.w3.org/2001/04/xmlenc#Content", "http://www.w3.org/2001/04/xmlenc#Element" }));
				}
				if (this.EncryptionReferences.Count == 0 && value != "http://www.w3.org/2001/04/xmlenc#Content")
				{
					throw new ArgumentException(SR.GetString("WSE541", new object[] { "http://www.w3.org/2001/04/xmlenc#Content" }));
				}
				if (this.EncryptionReferences.Count == 1)
				{
					this.EncryptionReferences[0].Type = value;
					return;
				}
				throw new InvalidOperationException("Please use EncryptionReferences collection to find the right target element and its type");
			}
		}

		// Token: 0x04000722 RID: 1826
		private SecurityToken _token;

		// Token: 0x04000723 RID: 1827
		private EncryptionMethod _encryptionMethod;

		// Token: 0x04000724 RID: 1828
		private CipherData _cipherData;

		// Token: 0x04000725 RID: 1829
		private byte[] _ciphertext;

		// Token: 0x04000726 RID: 1830
		private EncryptedKey _encryptedKey;

		// Token: 0x04000727 RID: 1831
		private SymmetricKeyAlgorithm _encryptionKey;

		// Token: 0x04000728 RID: 1832
		private string _id;

		// Token: 0x04000729 RID: 1833
		private KeyInfo _keyInfo;

		// Token: 0x0400072A RID: 1834
		private ReferenceList _referenceList;

		// Token: 0x0400072B RID: 1835
		private string _type;

		// Token: 0x0400072C RID: 1836
		private Security _container;

		// Token: 0x0400072D RID: 1837
		private EncryptionReferenceCollection _encryptionReferences;

		// Token: 0x0400072E RID: 1838
		private bool _includeBodyElement;

		// Token: 0x0400072F RID: 1839
		private ArrayList _encryptedDataItems;

		// Token: 0x04000730 RID: 1840
		private XmlElementCollection _targetElementList;

		// Token: 0x04000731 RID: 1841
		private Dictionary<XmlElement, string> targetElementToEncryptedDataIdMap;

		// Token: 0x04000732 RID: 1842
		private bool _referenceListInsideEKT;
	}
}
