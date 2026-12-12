using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Threading;
using System.Xml;
using Microsoft.Web.Services3.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Tokens
{
	// Token: 0x02000223 RID: 547
	public class DerivedKeyToken : SecurityToken, IDerivableToken, IMutableSecurityToken
	{
		// Token: 0x06000FAA RID: 4010 RVA: 0x000446E4 File Offset: 0x000436E4
		public DerivedKeyToken(IDerivableToken parent)
			: this(parent, false)
		{
		}

		// Token: 0x06000FAB RID: 4011 RVA: 0x000446F0 File Offset: 0x000436F0
		public DerivedKeyToken(IDerivableToken parent, bool isForSigningOnly)
		{
			this._offset = -1;
			this._length = -1;
			this._keyDerivationAlgorithm = string.Empty;
			this._generationLimit = -1;
			this._offsetLimit = -1;
			base..ctor("http://schemas.xmlsoap.org/ws/2005/02/sc/dk");
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			if (!(parent is SecurityToken))
			{
				throw new ArgumentException(SR.GetString("WSE2404"), "parent");
			}
			this._isForSigningOnly = isForSigningOnly;
			this._parent = parent;
			this._keyDerivationAlgorithm = "http://schemas.xmlsoap.org/ws/2005/02/sc/dk/p_sha1";
			if (this._isForSigningOnly)
			{
				DerivedKeyTokenManager derivedKeyTokenManager = SecurityTokenManager.GetSecurityTokenManagerByTokenType("http://schemas.xmlsoap.org/ws/2005/02/sc/dk") as DerivedKeyTokenManager;
				if (derivedKeyTokenManager != null)
				{
					this._key = new DerivedKeyToken.Psha1SymmetricKeyAlgorithm(derivedKeyTokenManager.SignatureKeyLength);
				}
			}
			else
			{
				this._key = SecurityTokenManager.CreateTokenKeyAlgorithm("http://schemas.xmlsoap.org/ws/2005/02/sc/dk", typeof(SymmetricKeyAlgorithm)) as SymmetricKeyAlgorithm;
			}
			this._length = this._key.KeySize >> 3;
			if (this._parent is DerivedKeyToken)
			{
				DerivedKeyToken derivedKeyToken = this._parent as DerivedKeyToken;
				if (derivedKeyToken._properties != null && derivedKeyToken._properties.Name.Length != 0)
				{
					this._parentReference = new SecurityTokenReference();
					this._parentReference.AbsoluteReference = derivedKeyToken.Properties.Name;
					this._parentReference.ValueType = "http://schemas.xmlsoap.org/ws/2005/02/sc/dk";
				}
			}
		}

		// Token: 0x06000FAC RID: 4012 RVA: 0x00044837 File Offset: 0x00043837
		public DerivedKeyToken(XmlElement element)
		{
			this._offset = -1;
			this._length = -1;
			this._keyDerivationAlgorithm = string.Empty;
			this._generationLimit = -1;
			this._offsetLimit = -1;
			base..ctor(element, "http://schemas.xmlsoap.org/ws/2005/02/sc/dk");
		}

		// Token: 0x06000FAD RID: 4013 RVA: 0x0004486C File Offset: 0x0004386C
		private DerivedKeyToken(DerivedKeyToken other)
		{
			this._offset = -1;
			this._length = -1;
			this._keyDerivationAlgorithm = string.Empty;
			this._generationLimit = -1;
			this._offsetLimit = -1;
			base..ctor("http://schemas.xmlsoap.org/ws/2005/02/sc/dk");
			this._parentReference = other._parentReference;
			this._properties = other._properties;
			this._generation = other._generation;
			this._offset = other._offset;
			this._label = other._label;
			this._nonce = other._nonce;
			this._keyDerivationAlgorithm = other._keyDerivationAlgorithm;
			this._isForSigningOnly = other._isForSigningOnly;
			if (this._isForSigningOnly)
			{
				DerivedKeyTokenManager derivedKeyTokenManager = SecurityTokenManager.GetSecurityTokenManagerByTokenType("http://schemas.xmlsoap.org/ws/2005/02/sc/dk") as DerivedKeyTokenManager;
				if (derivedKeyTokenManager != null)
				{
					this._key = new DerivedKeyToken.Psha1SymmetricKeyAlgorithm(derivedKeyTokenManager.SignatureKeyLength);
				}
			}
			else
			{
				this._key = SecurityTokenManager.CreateTokenKeyAlgorithm("http://schemas.xmlsoap.org/ws/2005/02/sc/dk", typeof(SymmetricKeyAlgorithm)) as SymmetricKeyAlgorithm;
			}
			this._length = this._key.KeySize >> 3;
			this._parent = other._parent;
			this.Principal = other.Principal;
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000FAE RID: 4014 RVA: 0x00044983 File Offset: 0x00043983
		public override KeyAlgorithm Key
		{
			get
			{
				this._key.KeyBytes = this.KeyBytes;
				return this._key;
			}
		}

		// Token: 0x06000FAF RID: 4015 RVA: 0x0004499C File Offset: 0x0004399C
		private void CheckValid()
		{
			if (this._length != this._key.KeySize >> 3)
			{
				throw new SecurityFormatException(SR.GetString("WSE558", new object[]
				{
					this._length,
					this._key.KeySize >> 3
				}));
			}
			if (this._keyDerivationAlgorithm != "http://schemas.xmlsoap.org/ws/2005/02/sc/dk/p_sha1")
			{
				throw new SecurityFormatException(SecurityFormatException.InvalidKeyGenerationAlgorithm);
			}
			if (this._parentReference == null)
			{
				throw new SecurityFault("The specified source for the derivation is unknown", SecureConversationFault.UnknownDerivationSourceCode);
			}
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06000FB0 RID: 4016 RVA: 0x00044A2E File Offset: 0x00043A2E
		public byte[] KeyBytes
		{
			get
			{
				return this.DerivedKeyGenerator.GetKeyBytes(this.GetKeyPosition(), this.Length);
			}
		}

		// Token: 0x06000FB1 RID: 4017 RVA: 0x00044A48 File Offset: 0x00043A48
		public void Mutate()
		{
			if (this._hasMutated == 0)
			{
				if (this.Parent is IMutableSecurityToken)
				{
					((IMutableSecurityToken)this.Parent).Mutate();
				}
				if (!(this.Parent is DerivedKeyToken))
				{
					this._nonce = new Nonce(16);
				}
				Interlocked.Exchange(ref this._hasMutated, 1);
			}
		}

		// Token: 0x06000FB2 RID: 4018 RVA: 0x00044AA1 File Offset: 0x00043AA1
		public IMutableSecurityToken Clone()
		{
			return new DerivedKeyToken(this);
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06000FB3 RID: 4019 RVA: 0x00044AA9 File Offset: 0x00043AA9
		private PSHA1 DerivedKeyGenerator
		{
			get
			{
				return new PSHA1(this.Parent.KeyBytes, this.Label, this.Nonce.GetValueBytes());
			}
		}

		// Token: 0x06000FB4 RID: 4020 RVA: 0x00044ACC File Offset: 0x00043ACC
		public override bool Equals(SecurityToken token)
		{
			if (token == null || token.GetType() != base.GetType())
			{
				return false;
			}
			DerivedKeyToken derivedKeyToken = (DerivedKeyToken)token;
			return this.Parent.Equals(derivedKeyToken.Parent) && this.Generation == derivedKeyToken.Generation && this.Offset == derivedKeyToken.Offset && this.Label == derivedKeyToken.Label && this.Length == derivedKeyToken.Length && this.KeyDerivationAlgorithm == derivedKeyToken.KeyDerivationAlgorithm && Utility.CompareArray(this.KeyBytes, derivedKeyToken.KeyBytes);
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06000FB5 RID: 4021 RVA: 0x00044B69 File Offset: 0x00043B69
		// (set) Token: 0x06000FB6 RID: 4022 RVA: 0x00044B71 File Offset: 0x00043B71
		public int Generation
		{
			get
			{
				return this._generation;
			}
			set
			{
				if (value < 0 || value > this.GenerationLimit || value * this._length < 0)
				{
					throw new ArgumentOutOfRangeException("Generation");
				}
				this._offset = -1;
				this._generation = value;
			}
		}

		// Token: 0x06000FB7 RID: 4023 RVA: 0x00044BA4 File Offset: 0x00043BA4
		private int GetKeyPosition()
		{
			int num = 0;
			if (this._generation >= 0)
			{
				num = this._generation * this._length;
			}
			if (this._offset >= 0)
			{
				num = this._offset;
			}
			return num;
		}

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06000FB8 RID: 4024 RVA: 0x00044BDC File Offset: 0x00043BDC
		public virtual int GenerationLimit
		{
			get
			{
				if (this._generationLimit == -1)
				{
					ISecurityTokenManager securityTokenManagerByTokenType = SecurityTokenManager.GetSecurityTokenManagerByTokenType("http://schemas.xmlsoap.org/ws/2005/02/sc/dk");
					if (securityTokenManagerByTokenType is DerivedKeyTokenManager)
					{
						DerivedKeyTokenManager derivedKeyTokenManager = securityTokenManagerByTokenType as DerivedKeyTokenManager;
						this._generationLimit = derivedKeyTokenManager.GenerationLimit;
					}
					else
					{
						this._generationLimit = 64;
					}
				}
				return this._generationLimit;
			}
		}

		// Token: 0x06000FB9 RID: 4025 RVA: 0x00044C28 File Offset: 0x00043C28
		public override int GetHashCode()
		{
			return Utility.GetHashCode(this.KeyBytes);
		}

		// Token: 0x06000FBA RID: 4026 RVA: 0x00044C38 File Offset: 0x00043C38
		public override XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wssc", "DerivedKeyToken", "http://schemas.xmlsoap.org/ws/2005/02/sc");
			if (this.Id != null && this.Id.Length != 0)
			{
				XmlAttribute xmlAttribute = document.CreateAttribute("wsu", "Id", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd");
				xmlAttribute.InnerText = this.Id;
				xmlElement.Attributes.Append(xmlAttribute);
			}
			if (this._keyDerivationAlgorithm != null && this._keyDerivationAlgorithm.Length != 0)
			{
				XmlAttribute xmlAttribute2 = document.CreateAttribute("Algorithm");
				xmlAttribute2.InnerText = this.KeyDerivationAlgorithm;
				xmlElement.Attributes.Append(xmlAttribute2);
			}
			if (this._parentReference == null)
			{
				SecurityToken securityToken = this.Parent as SecurityToken;
				SecurityTokenCollection securityTokenCollection = null;
				if (document is SoapEnvelope)
				{
					SoapEnvelope soapEnvelope = document as SoapEnvelope;
					securityTokenCollection = soapEnvelope.Context.Security.Tokens;
				}
				else if (SoapContext.Current != null)
				{
					securityTokenCollection = SoapContext.Current.Security.Tokens;
				}
				if (securityTokenCollection != null && securityTokenCollection.Contains(securityToken))
				{
					this._parentReference = Utility.GetSecurityTokenReference(securityToken.AttachedReference);
				}
				else
				{
					this._parentReference = Utility.GetSecurityTokenReference(securityToken.UnattachedReference);
				}
				if (this._parentReference == null)
				{
					throw new InvalidOperationException(SR.GetString("WSE589"));
				}
			}
			xmlElement.AppendChild(this._parentReference.GetXml(document));
			if (this._properties != null)
			{
				xmlElement.AppendChild(this._properties.GetXml(document));
			}
			if (this._generation != -1)
			{
				XmlElement xmlElement2 = document.CreateElement("wssc", "Generation", "http://schemas.xmlsoap.org/ws/2005/02/sc");
				xmlElement2.InnerText = Convert.ToString(this._generation, CultureInfo.InvariantCulture);
				xmlElement.AppendChild(xmlElement2);
			}
			if (this._offset != -1)
			{
				XmlElement xmlElement2 = document.CreateElement("wssc", "Offset", "http://schemas.xmlsoap.org/ws/2005/02/sc");
				xmlElement2.InnerText = Convert.ToString(this._offset, CultureInfo.InvariantCulture);
				xmlElement.AppendChild(xmlElement2);
			}
			if (this._length != -1)
			{
				XmlElement xmlElement2 = document.CreateElement("wssc", "Length", "http://schemas.xmlsoap.org/ws/2005/02/sc");
				xmlElement2.InnerText = Convert.ToString(this._length, CultureInfo.InvariantCulture);
				xmlElement.AppendChild(xmlElement2);
			}
			if (this.Label != null && this.Label.Length != 0)
			{
				XmlElement xmlElement2 = document.CreateElement("wssc", "Label", "http://schemas.xmlsoap.org/ws/2005/02/sc");
				xmlElement2.InnerText = this.Label;
				xmlElement.AppendChild(xmlElement2);
			}
			if (this.Nonce != null)
			{
				xmlElement.AppendChild(this.Nonce.GetXml(document, true));
			}
			Interlocked.Exchange(ref this._hasMutated, 0);
			return xmlElement;
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06000FBB RID: 4027 RVA: 0x00044EDE File Offset: 0x00043EDE
		public virtual SecurityToken Root
		{
			get
			{
				if (this.Parent is DerivedKeyToken)
				{
					return ((DerivedKeyToken)this.Parent).Root;
				}
				return this.Parent as SecurityToken;
			}
		}

		// Token: 0x06000FBC RID: 4028 RVA: 0x00044F0C File Offset: 0x00043F0C
		private void InitializeLabel()
		{
			this._label = "WS-SecureConversationWS-SecureConversation";
			if (this.Parent != null && this.Parent is DerivedKeyToken)
			{
				DerivedKeyToken derivedKeyToken = this.Parent as DerivedKeyToken;
				if (derivedKeyToken.Label != null && derivedKeyToken.Label.Length != 0)
				{
					this._label = derivedKeyToken.Label;
				}
				if (derivedKeyToken.Properties != null && derivedKeyToken.Properties.Label != null && derivedKeyToken.Properties.Label.Length != 0)
				{
					this._label = derivedKeyToken.Properties.Label;
				}
			}
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06000FBD RID: 4029 RVA: 0x00044F9E File Offset: 0x00043F9E
		public override bool IsCurrent
		{
			get
			{
				return !(this.Parent is SecurityToken) || ((SecurityToken)this.Parent).IsCurrent;
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06000FBE RID: 4030 RVA: 0x00044FBF File Offset: 0x00043FBF
		public string KeyDerivationAlgorithm
		{
			get
			{
				return this._keyDerivationAlgorithm;
			}
		}

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06000FBF RID: 4031 RVA: 0x00044FC7 File Offset: 0x00043FC7
		// (set) Token: 0x06000FC0 RID: 4032 RVA: 0x00044FDD File Offset: 0x00043FDD
		public string Label
		{
			get
			{
				if (this._label == null)
				{
					this.InitializeLabel();
				}
				return this._label;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("Label");
				}
				this._label = value;
			}
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06000FC1 RID: 4033 RVA: 0x00044FF4 File Offset: 0x00043FF4
		public int Length
		{
			get
			{
				return this._length;
			}
		}

		// Token: 0x06000FC2 RID: 4034 RVA: 0x00044FFC File Offset: 0x00043FFC
		public override void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "DerivedKeyToken" || element.NamespaceURI != "http://schemas.xmlsoap.org/ws/2005/02/sc")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "DerivedKeyToken", element.LocalName, element.NamespaceURI }));
			}
			this._parentReference = null;
			this._parent = null;
			this._properties = null;
			this._generation = -1;
			this._offset = -1;
			this._label = null;
			this._nonce = null;
			this._keyDerivationAlgorithm = "http://schemas.xmlsoap.org/ws/2005/02/sc/dk/p_sha1";
			this._length = 32;
			this._key = null;
			foreach (object obj in element.Attributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				string namespaceURI;
				if ((namespaceURI = xmlAttribute.NamespaceURI) != null)
				{
					string localName2;
					if (!(namespaceURI == "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd"))
					{
						if (namespaceURI == "")
						{
							string localName;
							if ((localName = xmlAttribute.LocalName) != null && localName == "Algorithm")
							{
								this._keyDerivationAlgorithm = xmlAttribute.InnerText;
							}
						}
					}
					else if ((localName2 = xmlAttribute.LocalName) != null && localName2 == "Id")
					{
						this.Id = xmlAttribute.InnerText;
					}
				}
			}
			if (element.HasChildNodes)
			{
				foreach (object obj2 in element.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj2;
					XmlElement xmlElement = xmlNode as XmlElement;
					if (xmlElement != null)
					{
						string localName3;
						if (xmlElement.NamespaceURI == "http://schemas.xmlsoap.org/ws/2005/02/sc" && (localName3 = xmlElement.LocalName) != null)
						{
							if (<PrivateImplementationDetails>{DD71BDBB-9D22-4871-90B7-AA68BA1A42C3}.$$method0x6000f96-1 == null)
							{
								<PrivateImplementationDetails>{DD71BDBB-9D22-4871-90B7-AA68BA1A42C3}.$$method0x6000f96-1 = new Dictionary<string, int>(6)
								{
									{ "Properties", 0 },
									{ "Nonce", 1 },
									{ "Generation", 2 },
									{ "Offset", 3 },
									{ "Length", 4 },
									{ "Label", 5 }
								};
							}
							int num;
							if (<PrivateImplementationDetails>{DD71BDBB-9D22-4871-90B7-AA68BA1A42C3}.$$method0x6000f96-1.TryGetValue(localName3, out num))
							{
								switch (num)
								{
								case 0:
									this._properties = new Properties(xmlElement);
									break;
								case 1:
									this._nonce = new Nonce(xmlElement);
									break;
								case 2:
									if (this.Offset >= 0)
									{
										throw new SecurityFormatException(SecurityFormatException.EitherGenerationOrOffset);
									}
									this.Generation = Convert.ToInt32(Utility.GetNodeText(xmlElement, true), CultureInfo.InvariantCulture);
									break;
								case 3:
									if (this.Generation >= 0)
									{
										throw new SecurityFormatException(SecurityFormatException.EitherGenerationOrOffset);
									}
									this.Offset = Convert.ToInt32(Utility.GetNodeText(xmlElement, true), CultureInfo.InvariantCulture);
									break;
								case 4:
									this._length = Convert.ToInt32(Utility.GetNodeText(xmlElement, true), CultureInfo.InvariantCulture);
									break;
								case 5:
									this._label = Utility.GetNodeText(xmlElement, true);
									break;
								}
							}
						}
						string localName4;
						if (xmlElement.NamespaceURI == "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd" && (localName4 = xmlElement.LocalName) != null && localName4 == "SecurityTokenReference")
						{
							this._parentReference = new SecurityTokenReference(xmlElement);
							this._parent = this._parentReference.Resolve() as IDerivableToken;
							if (this._parent == null)
							{
								throw new SecurityFault("The specified source for the derivation is unknown", SecureConversationFault.UnknownDerivationSourceCode, new Exception(SR.GetString("WSE512", new object[] { xmlElement.OuterXml })));
							}
						}
					}
				}
			}
			if (this.Generation == -1 && this.Offset == -1)
			{
				this._generation = 0;
			}
			SymmetricKeyAlgorithm symmetricKeyAlgorithm = SecurityTokenManager.CreateTokenKeyAlgorithm("http://schemas.xmlsoap.org/ws/2005/02/sc/dk", typeof(SymmetricKeyAlgorithm)) as SymmetricKeyAlgorithm;
			if (symmetricKeyAlgorithm == null)
			{
				this._isForSigningOnly = true;
			}
			else if (this._length != symmetricKeyAlgorithm.KeySize >> 3)
			{
				this._isForSigningOnly = true;
			}
			else
			{
				this._isForSigningOnly = false;
			}
			if (this._isForSigningOnly)
			{
				this._key = new DerivedKeyToken.Psha1SymmetricKeyAlgorithm(this._length << 3);
			}
			else
			{
				this._key = symmetricKeyAlgorithm;
			}
			this.CheckValid();
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06000FC3 RID: 4035 RVA: 0x00045470 File Offset: 0x00044470
		public Nonce Nonce
		{
			get
			{
				if (this.Parent is DerivedKeyToken)
				{
					DerivedKeyToken derivedKeyToken = this.Parent as DerivedKeyToken;
					if (derivedKeyToken.Nonce != null)
					{
						return derivedKeyToken.Nonce;
					}
					if (derivedKeyToken.Properties != null && derivedKeyToken.Properties.Nonce != null)
					{
						return derivedKeyToken.Properties.Nonce;
					}
				}
				if (this._nonce == null)
				{
					this._nonce = new Nonce(16);
				}
				return this._nonce;
			}
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06000FC4 RID: 4036 RVA: 0x000454E1 File Offset: 0x000444E1
		// (set) Token: 0x06000FC5 RID: 4037 RVA: 0x000454E9 File Offset: 0x000444E9
		public int Offset
		{
			get
			{
				return this._offset;
			}
			set
			{
				if (value < 0 || value > this.OffsetLimit)
				{
					throw new ArgumentOutOfRangeException("Offset");
				}
				this._generation = -1;
				this._offset = value;
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06000FC6 RID: 4038 RVA: 0x00045514 File Offset: 0x00044514
		public virtual int OffsetLimit
		{
			get
			{
				if (this._offsetLimit == -1)
				{
					ISecurityTokenManager securityTokenManagerByTokenType = SecurityTokenManager.GetSecurityTokenManagerByTokenType("http://schemas.xmlsoap.org/ws/2005/02/sc/dk");
					if (securityTokenManagerByTokenType is DerivedKeyTokenManager)
					{
						DerivedKeyTokenManager derivedKeyTokenManager = securityTokenManagerByTokenType as DerivedKeyTokenManager;
						this._offsetLimit = derivedKeyTokenManager.OffsetLimit;
					}
					else
					{
						this._offsetLimit = 1024;
					}
				}
				return this._offsetLimit;
			}
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06000FC7 RID: 4039 RVA: 0x00045563 File Offset: 0x00044563
		public IDerivableToken Parent
		{
			get
			{
				return this._parent;
			}
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06000FC8 RID: 4040 RVA: 0x0004556B File Offset: 0x0004456B
		// (set) Token: 0x06000FC9 RID: 4041 RVA: 0x0004557D File Offset: 0x0004457D
		public override IPrincipal Principal
		{
			get
			{
				return ((SecurityToken)this.Parent).Principal;
			}
			set
			{
				((SecurityToken)this.Parent).Principal = value;
			}
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06000FCA RID: 4042 RVA: 0x00045590 File Offset: 0x00044590
		public Properties Properties
		{
			get
			{
				if (this._properties == null)
				{
					this._properties = new Properties();
				}
				return this._properties;
			}
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06000FCB RID: 4043 RVA: 0x000455AB File Offset: 0x000445AB
		// (set) Token: 0x06000FCC RID: 4044 RVA: 0x000455B3 File Offset: 0x000445B3
		public SecurityTokenReference ParentReference
		{
			get
			{
				return this._parentReference;
			}
			set
			{
				this._parentReference = value;
			}
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06000FCD RID: 4045 RVA: 0x000455BC File Offset: 0x000445BC
		public override bool SupportsDataEncryption
		{
			get
			{
				return !this._isForSigningOnly;
			}
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06000FCE RID: 4046 RVA: 0x000455C7 File Offset: 0x000445C7
		public override bool SupportsDigitalSignature
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04000942 RID: 2370
		private SecurityTokenReference _parentReference;

		// Token: 0x04000943 RID: 2371
		private Properties _properties;

		// Token: 0x04000944 RID: 2372
		private int _generation;

		// Token: 0x04000945 RID: 2373
		private int _offset;

		// Token: 0x04000946 RID: 2374
		private string _label;

		// Token: 0x04000947 RID: 2375
		private Nonce _nonce;

		// Token: 0x04000948 RID: 2376
		private int _length;

		// Token: 0x04000949 RID: 2377
		private string _keyDerivationAlgorithm;

		// Token: 0x0400094A RID: 2378
		private int _hasMutated;

		// Token: 0x0400094B RID: 2379
		private int _generationLimit;

		// Token: 0x0400094C RID: 2380
		private int _offsetLimit;

		// Token: 0x0400094D RID: 2381
		private bool _isForSigningOnly;

		// Token: 0x0400094E RID: 2382
		private SymmetricKeyAlgorithm _key;

		// Token: 0x0400094F RID: 2383
		private IDerivableToken _parent;

		// Token: 0x02000224 RID: 548
		private class Psha1SymmetricKeyAlgorithm : SymmetricKeyAlgorithm
		{
			// Token: 0x06000FCF RID: 4047 RVA: 0x000455CA File Offset: 0x000445CA
			public Psha1SymmetricKeyAlgorithm(int keyLength)
			{
				this.keyLength = keyLength;
			}

			// Token: 0x06000FD0 RID: 4048 RVA: 0x000455E4 File Offset: 0x000445E4
			public override void GenerateKey()
			{
				lock (this.syncRoot)
				{
					this.keyBytes = null;
					this.EnsureKeyCreated();
				}
			}

			// Token: 0x06000FD1 RID: 4049 RVA: 0x00045628 File Offset: 0x00044628
			private byte[] EnsureKeyCreated()
			{
				byte[] array = this.keyBytes;
				if (array == null)
				{
					lock (this.syncRoot)
					{
						if (this.keyBytes == null)
						{
							this.keyBytes = new byte[this.keyLength >> 3];
							DerivedKeyToken.Psha1SymmetricKeyAlgorithm.rng.GetBytes(this.keyBytes);
						}
						array = this.keyBytes;
					}
				}
				return array;
			}

			// Token: 0x170003DF RID: 991
			// (get) Token: 0x06000FD2 RID: 4050 RVA: 0x00045698 File Offset: 0x00044698
			// (set) Token: 0x06000FD3 RID: 4051 RVA: 0x0004569B File Offset: 0x0004469B
			public override SymmetricAlgorithm Key
			{
				get
				{
					return null;
				}
				set
				{
					throw new InvalidOperationException(SR.GetString("WSE914"));
				}
			}

			// Token: 0x170003E0 RID: 992
			// (get) Token: 0x06000FD4 RID: 4052 RVA: 0x000456AC File Offset: 0x000446AC
			// (set) Token: 0x06000FD5 RID: 4053 RVA: 0x000456D8 File Offset: 0x000446D8
			public override byte[] KeyBytes
			{
				get
				{
					byte[] array = this.keyBytes;
					if (array == null)
					{
						array = this.EnsureKeyCreated();
					}
					return (byte[])array.Clone();
				}
				set
				{
					if (value == null)
					{
						throw new ArgumentNullException("value");
					}
					if (value.Length != this.keyLength >> 3)
					{
						throw new ArgumentOutOfRangeException("value");
					}
					lock (this.syncRoot)
					{
						this.keyBytes = (byte[])value.Clone();
					}
				}
			}

			// Token: 0x170003E1 RID: 993
			// (get) Token: 0x06000FD6 RID: 4054 RVA: 0x00045744 File Offset: 0x00044744
			public override int KeySize
			{
				get
				{
					return this.keyLength;
				}
			}

			// Token: 0x170003E2 RID: 994
			// (get) Token: 0x06000FD7 RID: 4055 RVA: 0x0004574C File Offset: 0x0004474C
			public override EncryptionFormatter EncryptionFormatter
			{
				get
				{
					throw new InvalidOperationException(SR.GetString("WSE914"));
				}
			}

			// Token: 0x170003E3 RID: 995
			// (get) Token: 0x06000FD8 RID: 4056 RVA: 0x0004575D File Offset: 0x0004475D
			public override KeyExchangeFormatter KeyExchangeFormatter
			{
				get
				{
					throw new InvalidOperationException(SR.GetString("WSE914"));
				}
			}

			// Token: 0x170003E4 RID: 996
			// (get) Token: 0x06000FD9 RID: 4057 RVA: 0x00045770 File Offset: 0x00044770
			public override SignatureFormatter SignatureFormatter
			{
				get
				{
					KeyedHashSignatureFormatter keyedHashSignatureFormatter = KeyAlgorithm.CreateSignatureFormatter("http://www.w3.org/2000/09/xmldsig#hmac-sha1") as KeyedHashSignatureFormatter;
					if (keyedHashSignatureFormatter == null)
					{
						throw new CryptographicException(SR.GetString("WSE2352", new object[] { "http://www.w3.org/2000/09/xmldsig#hmac-sha1" }));
					}
					keyedHashSignatureFormatter.Key = this.EnsureKeyCreated();
					return keyedHashSignatureFormatter;
				}
			}

			// Token: 0x04000950 RID: 2384
			private static RandomNumberGenerator rng = RandomNumberGenerator.Create();

			// Token: 0x04000951 RID: 2385
			private byte[] keyBytes;

			// Token: 0x04000952 RID: 2386
			private int keyLength;

			// Token: 0x04000953 RID: 2387
			private object syncRoot = new object();
		}
	}
}
