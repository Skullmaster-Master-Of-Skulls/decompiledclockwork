using System;
using System.Collections;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.Xml;
using System.Xml;
using Microsoft.Web.Services3.Addressing;
using Microsoft.Web.Services3.Security.Cryptography;
using Microsoft.Web.Services3.Security.Tokens;
using Microsoft.Web.Services3.Security.Xml;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x0200017F RID: 383
	public class MessageSignature : IXmlElement, ISecurityElement
	{
		// Token: 0x06000BFB RID: 3067 RVA: 0x00034888 File Offset: 0x00033888
		public MessageSignature()
		{
			this._document = null;
			this.m_parentElement = null;
			this._signingKey = null;
			this.m_signature = new SignedXmlSignature();
			this.m_signature.SignedInfo = new SignedInfo();
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x000348D8 File Offset: 0x000338D8
		public MessageSignature(SecurityToken token)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			if (!token.IsCurrent)
			{
				throw new ArgumentException(SR.GetString("WSE511", new object[] { token.Id }));
			}
			if (!token.SupportsDigitalSignature)
			{
				throw new ArgumentException(SR.GetString("WSE528"));
			}
			if (token.Key == null)
			{
				throw new ArgumentException(SR.GetString("WSE505"));
			}
			this._document = null;
			this.m_parentElement = null;
			this._signingKey = null;
			this.m_signature = new SignedXmlSignature();
			this.SigningToken = token;
			this.m_signature.SignedInfo = new SignedInfo();
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x00034994 File Offset: 0x00033994
		public MessageSignature(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			this.Document = document;
			this._signingKey = null;
			this.m_signature = new SignedXmlSignature();
			this.m_signature.SignedInfo = new SignedInfo();
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000BFE RID: 3070 RVA: 0x000349E9 File Offset: 0x000339E9
		public XmlElement TargetElement
		{
			get
			{
				return this.targetElement;
			}
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000BFF RID: 3071 RVA: 0x000349F1 File Offset: 0x000339F1
		// (set) Token: 0x06000C00 RID: 3072 RVA: 0x000349FE File Offset: 0x000339FE
		public KeyInfo KeyInfo
		{
			get
			{
				return this.m_signature.KeyInfo;
			}
			set
			{
				this.m_signature.KeyInfo = value;
			}
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x00034A0C File Offset: 0x00033A0C
		public void AddReference(SignatureReference reference)
		{
			this.m_signature.SignedInfo.AddReference(reference);
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x00034A1F File Offset: 0x00033A1F
		public void AddObject(DataObject dataObject)
		{
			this.m_signature.AddObject(dataObject);
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x00034A30 File Offset: 0x00033A30
		private void BuildDigestedReferences()
		{
			ArrayList references = this.SignedInfo.References;
			this.m_refProcessed = new bool[references.Count];
			this.m_refLevelCache = new int[references.Count];
			ArrayList arrayList = new ArrayList();
			foreach (object obj in references)
			{
				SignatureReference signatureReference = (SignatureReference)obj;
				arrayList.Add(signatureReference);
			}
			arrayList.Sort(new MessageSignature.ReferenceLevelSortOrder
			{
				References = references,
				MessageSignature = this
			});
			CanonicalXmlNodeList canonicalXmlNodeList = new CanonicalXmlNodeList();
			foreach (object obj2 in this.m_signature.ObjectList)
			{
				DataObject dataObject = (DataObject)obj2;
				canonicalXmlNodeList.Add(dataObject.GetXml());
			}
			foreach (object obj3 in this.KeyInfo)
			{
				KeyInfoClause keyInfoClause = (KeyInfoClause)obj3;
				if (keyInfoClause is SecurityTokenReference)
				{
					canonicalXmlNodeList.Add(keyInfoClause.GetXml());
				}
			}
			foreach (object obj4 in arrayList)
			{
				SignatureReference signatureReference2 = (SignatureReference)obj4;
				if (signatureReference2.DigestMethod == null)
				{
					signatureReference2.DigestMethod = "http://www.w3.org/2000/09/xmldsig#sha1";
				}
				signatureReference2.Signature = this;
				signatureReference2.UpdateHashValue(this._document, canonicalXmlNodeList);
				if (signatureReference2.Id != null)
				{
					canonicalXmlNodeList.Add(signatureReference2.GetXml());
				}
			}
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x00034C28 File Offset: 0x00033C28
		private byte[] BuildSignedInfo(SignatureFormatter formatter)
		{
			if (formatter.AlgorithmURI != null)
			{
				this.SignedInfo.SignatureMethod = formatter.AlgorithmURI;
				return formatter.Sign(this.CanonicalizeSignedInfo());
			}
			throw new CryptographicException(SR.GetString("Cryptography_Xml_CreatedKeyFailed"));
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x00034C64 File Offset: 0x00033C64
		private bool CheckDigestedReferences()
		{
			ArrayList references = this.m_signature.SignedInfo.References;
			for (int i = 0; i < references.Count; i++)
			{
				SignatureReference signatureReference = (SignatureReference)references[i];
				signatureReference.Signature = this;
				byte[] array = signatureReference.CalculateHashValue(this._document, this.m_signature.ReferencedItems);
				if (!Utility.CompareArray(array, signatureReference.DigestValue))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x00034CD0 File Offset: 0x00033CD0
		private bool CheckAsymmetricSignature(AsymmetricKeyAlgorithm key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			SignatureFormatter signatureFormatter = key.SignatureFormatter;
			if (signatureFormatter == null)
			{
				throw new CryptographicException(SR.GetString("Cryptography_Xml_SignatureDescriptionNotCreated"));
			}
			return this.CheckSignedInfo(signatureFormatter) && this.CheckDigestedReferences();
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x00034D18 File Offset: 0x00033D18
		private bool CheckKeyedHashSignature(SymmetricKeyAlgorithm key)
		{
			KeyedHashSignatureFormatter keyedHashSignatureFormatter = (KeyedHashSignatureFormatter)key.SignatureFormatter;
			if (keyedHashSignatureFormatter == null)
			{
				throw new CryptographicException(SR.GetString("Cryptography_Xml_SignatureDescriptionNotCreated"));
			}
			return this.CheckSignedInfo(keyedHashSignatureFormatter) && this.CheckDigestedReferences();
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x00034D58 File Offset: 0x00033D58
		public bool CheckSignature()
		{
			this.ClearIdElements();
			if (this.SigningToken == null && this.VerificationKey == null)
			{
				if (this.KeyInfo == null || this.KeyInfo.Count == 0)
				{
					throw new SecurityFault("Referenced security token could not be retrieved", SecurityFault.SecurityTokenUnavailableCode);
				}
				this.SigningToken = SecurityTokenManager.GetTokenFromKeyInfo(this.KeyInfo);
				if (this.SigningToken == null || this.VerificationKey == null)
				{
					throw new SecurityFault("Referenced security token could not be retrieved", SecurityFault.SecurityTokenUnavailableCode, new Exception(SR.GetString("WSE590", new object[] { KeyInfoHelper.GetXmlKeyInfo(new XmlDocument(), this.KeyInfo).OuterXml })));
				}
				if (this.SigningToken != null && !(this.SigningToken is X509SecurityToken) && !this.SigningToken.SupportsDigitalSignature)
				{
					throw new SecurityFault("An invalid security token was provided", SecurityFault.InvalidSecurityTokenCode);
				}
			}
			bool flag;
			try
			{
				if (this.VerificationKey is AsymmetricKeyAlgorithm)
				{
					flag = this.CheckAsymmetricSignature((AsymmetricKeyAlgorithm)this.VerificationKey);
				}
				else
				{
					flag = this.CheckKeyedHashSignature((SymmetricKeyAlgorithm)this.VerificationKey);
				}
			}
			catch (Exception ex)
			{
				throw new SecurityFault("An error was discovered processing the <Security> header", SecurityFault.InvalidSecurityCode, ex);
			}
			return flag;
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x00034E90 File Offset: 0x00033E90
		public bool CheckSignature(KeyAlgorithm key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this.VerificationKey = key;
			return this.CheckSignature();
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x00034EAD File Offset: 0x00033EAD
		public bool CheckSignature(SecurityToken token)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			this.SigningToken = token;
			return this.CheckSignature();
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x00034ECC File Offset: 0x00033ECC
		private bool CheckSignedInfo(SignatureFormatter formatter)
		{
			if (this.m_signature.SignedInfo.SignatureMethod != formatter.AlgorithmURI)
			{
				throw new CryptographicException(SR.GetString("Cryptography_Xml_SignatureDescriptionNotCreated"));
			}
			return formatter.Verify(this.m_signature.SignatureValue, this.CanonicalizeSignedInfo());
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x00034F1D File Offset: 0x00033F1D
		protected void ClearIdElements()
		{
			this._idElements = null;
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x00034F28 File Offset: 0x00033F28
		private void ComputeAsymmetricSignature(AsymmetricKeyAlgorithm key)
		{
			SignatureFormatter signatureFormatter = key.SignatureFormatter;
			if (signatureFormatter == null)
			{
				throw new CryptographicException(SR.GetString("Cryptography_Xml_SignatureDescriptionNotCreated"));
			}
			this.BuildDigestedReferences();
			this.m_signature.SignatureValue = this.BuildSignedInfo(signatureFormatter);
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x00034F68 File Offset: 0x00033F68
		private void ComputeKeyedHashSignature(SymmetricKeyAlgorithm key)
		{
			KeyedHashSignatureFormatter keyedHashSignatureFormatter = (KeyedHashSignatureFormatter)key.SignatureFormatter;
			if (keyedHashSignatureFormatter == null)
			{
				throw new CryptographicException(SR.GetString("Cryptography_Xml_SignatureDescriptionNotCreated"));
			}
			this.BuildDigestedReferences();
			this.m_signature.SignatureValue = this.BuildSignedInfo(keyedHashSignatureFormatter);
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x00034FAC File Offset: 0x00033FAC
		public void ComputeSignature()
		{
			if (this.SigningKey == null)
			{
				throw new InvalidOperationException("No signing key");
			}
			if (this._document == null)
			{
				throw new InvalidOperationException("No document to process");
			}
			this.ClearIdElements();
			if (this._autoReferences != null)
			{
				foreach (object obj in this._autoReferences)
				{
					SignatureReference signatureReference = (SignatureReference)obj;
					this.SignedInfo.References.Remove(signatureReference);
				}
				this._autoReferences.Clear();
			}
			if (SoapHelper.IsEnvelopeElement(this._document.DocumentElement) && this._signatureOptions != SignatureOptions.IncludeNone)
			{
				SignatureOptions signatureOptions = SignatureOptions.IncludeNone;
				for (int i = 0; i < this._document.DocumentElement.ChildNodes.Count; i++)
				{
					XmlElement xmlElement = this._document.DocumentElement.ChildNodes[i] as XmlElement;
					if (xmlElement != null)
					{
						if (SoapHelper.IsHeaderElement(xmlElement) && (this._signatureOptions & (SignatureOptions.IncludeAction | SignatureOptions.IncludeFaultTo | SignatureOptions.IncludeFrom | SignatureOptions.IncludeMessageId | SignatureOptions.IncludeReferenceProperties | SignatureOptions.IncludeRelatesTo | SignatureOptions.IncludeReplyTo | SignatureOptions.IncludeTo | SignatureOptions.IncludeReferenceParameters | SignatureOptions.IncludeTimestamp | SignatureOptions.IncludeSoapBody)) != SignatureOptions.IncludeNone)
						{
							XmlElement xmlElement2 = xmlElement;
							for (int j = 0; j < xmlElement2.ChildNodes.Count; j++)
							{
								xmlElement = xmlElement2.ChildNodes[j] as XmlElement;
								if (xmlElement != null)
								{
									string namespaceURI;
									if ((namespaceURI = xmlElement.NamespaceURI) != null)
									{
										if (!(namespaceURI == "http://schemas.xmlsoap.org/ws/2004/08/addressing"))
										{
											if (namespaceURI == "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd")
											{
												if (xmlElement == this._ownerElement && (this._signatureOptions & SignatureOptions.IncludeTimestamp) != SignatureOptions.IncludeNone)
												{
													this.Sign(xmlElement, "Timestamp", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd");
												}
												if (xmlElement == this._ownerElement && (this._signatureOptions & SignatureOptions.IncludeSignatureConfirmation) != SignatureOptions.IncludeNone)
												{
													this.Sign(xmlElement, "SignatureConfirmation", "http://docs.oasis-open.org/wss/oasis-wss-wssecurity-secext-1.1.xsd");
												}
												if ((this._signatureOptions & SignatureOptions.IncludeReferenceProperties) != SignatureOptions.IncludeNone && MessageSignature.IsReferenceProperty(this._document, xmlElement))
												{
													this.Sign(xmlElement);
												}
												if ((this._signatureOptions & SignatureOptions.IncludeReferenceParameters) != SignatureOptions.IncludeNone && MessageSignature.IsReferenceParameter(this._document, xmlElement))
												{
													this.Sign(xmlElement);
													goto IL_0531;
												}
												goto IL_0531;
											}
										}
										else
										{
											string localName;
											switch (localName = xmlElement.LocalName)
											{
											case "Action":
												if ((signatureOptions & SignatureOptions.IncludeAction) != SignatureOptions.IncludeNone)
												{
													throw new InvalidOperationException(SR.GetString("WSE013", new object[] { "Action" }));
												}
												if ((this._signatureOptions & SignatureOptions.IncludeAction) != SignatureOptions.IncludeNone)
												{
													this.Sign(xmlElement);
													signatureOptions |= SignatureOptions.IncludeAction;
													goto IL_0531;
												}
												goto IL_0531;
											case "FaultTo":
												if ((signatureOptions & SignatureOptions.IncludeFaultTo) != SignatureOptions.IncludeNone)
												{
													throw new InvalidOperationException(SR.GetString("WSE013", new object[] { "FaultTo" }));
												}
												if ((this._signatureOptions & SignatureOptions.IncludeFaultTo) != SignatureOptions.IncludeNone)
												{
													this.Sign(xmlElement);
													signatureOptions |= SignatureOptions.IncludeFaultTo;
													goto IL_0531;
												}
												goto IL_0531;
											case "From":
												if ((signatureOptions & SignatureOptions.IncludeFrom) != SignatureOptions.IncludeNone)
												{
													throw new InvalidOperationException(SR.GetString("WSE013", new object[] { "From" }));
												}
												if ((this._signatureOptions & SignatureOptions.IncludeFrom) != SignatureOptions.IncludeNone)
												{
													this.Sign(xmlElement);
													signatureOptions |= SignatureOptions.IncludeFrom;
													goto IL_0531;
												}
												goto IL_0531;
											case "MessageID":
												if ((signatureOptions & SignatureOptions.IncludeMessageId) != SignatureOptions.IncludeNone)
												{
													throw new InvalidOperationException(SR.GetString("WSE013", new object[] { "MessageID" }));
												}
												if ((this._signatureOptions & SignatureOptions.IncludeMessageId) != SignatureOptions.IncludeNone)
												{
													this.Sign(xmlElement);
													signatureOptions |= SignatureOptions.IncludeMessageId;
													goto IL_0531;
												}
												goto IL_0531;
											case "RelatesTo":
												if ((signatureOptions & SignatureOptions.IncludeRelatesTo) != SignatureOptions.IncludeNone)
												{
													throw new InvalidOperationException(SR.GetString("WSE013", new object[] { "RelatesTo" }));
												}
												if ((this._signatureOptions & SignatureOptions.IncludeRelatesTo) != SignatureOptions.IncludeNone)
												{
													this.Sign(xmlElement);
													signatureOptions |= SignatureOptions.IncludeRelatesTo;
													goto IL_0531;
												}
												goto IL_0531;
											case "ReplyTo":
												if ((signatureOptions & SignatureOptions.IncludeReplyTo) != SignatureOptions.IncludeNone)
												{
													throw new InvalidOperationException(SR.GetString("WSE013", new object[] { "ReplyTo" }));
												}
												if ((this._signatureOptions & SignatureOptions.IncludeReplyTo) != SignatureOptions.IncludeNone)
												{
													this.Sign(xmlElement);
													signatureOptions |= SignatureOptions.IncludeReplyTo;
													goto IL_0531;
												}
												goto IL_0531;
											case "To":
												if ((signatureOptions & SignatureOptions.IncludeTo) != SignatureOptions.IncludeNone)
												{
													throw new InvalidOperationException(SR.GetString("WSE013", new object[] { "To" }));
												}
												if ((this._signatureOptions & SignatureOptions.IncludeTo) != SignatureOptions.IncludeNone)
												{
													this.Sign(xmlElement);
													signatureOptions |= SignatureOptions.IncludeTo;
													goto IL_0531;
												}
												goto IL_0531;
											}
											if ((this._signatureOptions & SignatureOptions.IncludeReferenceProperties) != SignatureOptions.IncludeNone && MessageSignature.IsReferenceProperty(this._document, xmlElement))
											{
												this.Sign(xmlElement);
											}
											if ((this._signatureOptions & SignatureOptions.IncludeReferenceParameters) != SignatureOptions.IncludeNone && MessageSignature.IsReferenceParameter(this._document, xmlElement))
											{
												this.Sign(xmlElement);
											}
											if ((this._signatureOptions & SignatureOptions.IncludeAddressing) == SignatureOptions.IncludeAddressing)
											{
												this.Sign(xmlElement);
												goto IL_0531;
											}
											goto IL_0531;
										}
									}
									if ((this._signatureOptions & SignatureOptions.IncludeReferenceProperties) != SignatureOptions.IncludeNone && MessageSignature.IsReferenceProperty(this._document, xmlElement))
									{
										this.Sign(xmlElement);
									}
									if ((this._signatureOptions & SignatureOptions.IncludeReferenceParameters) != SignatureOptions.IncludeNone && MessageSignature.IsReferenceParameter(this._document, xmlElement))
									{
										this.Sign(xmlElement);
									}
								}
								IL_0531:;
							}
						}
						else if (SoapHelper.IsBodyElement(xmlElement) && (this._signatureOptions & SignatureOptions.IncludeSoapBody) != SignatureOptions.IncludeNone)
						{
							this.Sign(xmlElement);
						}
					}
				}
			}
			if (this.KeyInfo == null)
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
				if (securityTokenCollection != null && securityTokenCollection.Contains(this.SigningToken))
				{
					this.KeyInfo = this.SigningToken.AttachedReference;
				}
				else
				{
					if (this.SigningToken != null)
					{
						if (this.SigningToken is IMutableSecurityToken)
						{
							throw new InvalidOperationException("Mutable Security Token has to be added into the tokens collection");
						}
						this.KeyInfo = this.SigningToken.UnattachedReference;
					}
					if (this.KeyInfo == null || this.KeyInfo.Count == 0)
					{
						throw new InvalidOperationException("Key info is required to reference a token which is not in the message");
					}
				}
			}
			this._signing = true;
			if (this.SigningKey is AsymmetricKeyAlgorithm)
			{
				this.ComputeAsymmetricSignature((AsymmetricKeyAlgorithm)this.SigningKey);
			}
			else
			{
				this.ComputeKeyedHashSignature((SymmetricKeyAlgorithm)this.SigningKey);
			}
			this._signing = false;
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x00035644 File Offset: 0x00034644
		public void ComputeSignature(KeyAlgorithm signingKey)
		{
			if (signingKey == null)
			{
				throw new ArgumentNullException("signingKey");
			}
			this.SigningKey = signingKey;
			this.ComputeSignature();
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x00035661 File Offset: 0x00034661
		public void ComputeSignature(SecurityToken token)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			this.SigningToken = token;
			this.ComputeSignature();
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x0003567E File Offset: 0x0003467E
		private Stream CanonicalizeSignedInfo()
		{
			return this.ComputeSignedInfo(null) as Stream;
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x0003568C File Offset: 0x0003468C
		private object ComputeSignedInfo(HashAlgorithm hash)
		{
			XmlElement xml = this.SignedInfo.GetXml();
			ArrayList arrayList = null;
			object obj = null;
			try
			{
				if (this._ownerElement != null)
				{
					arrayList = MessageSignature.SetPropagatedAttributes(this._ownerElement, xml);
				}
				else if (xml.ParentNode is XmlElement)
				{
					arrayList = MessageSignature.SetPropagatedAttributes(xml.ParentNode as XmlElement, xml);
				}
				else
				{
					arrayList = MessageSignature.SetPropagatedAttributes(this._document.DocumentElement, xml);
				}
				TransformChain transformChain = new TransformChain();
				Transform transform = MessageSignature.CreateTransform(this.SignedInfo.CanonicalizationMethod, this.SignedInfo.InclusiveNamespacesPrefixList);
				transformChain.Add(transform);
				if (transform == null)
				{
					throw new CryptographicException(SR.GetString("Cryptography_Xml_CreateTransformFailed", new object[] { this.SignedInfo.CanonicalizationMethod }));
				}
				if (hash == null || !transformChain.CanTransformAndHash)
				{
					obj = transformChain.TransformToOctetStream(xml);
				}
				else
				{
					obj = transformChain.TransformAndHash(xml, hash);
				}
			}
			finally
			{
				if (arrayList != null && arrayList.Count > 0)
				{
					MessageSignature.RemovePropagatedAttributes(arrayList, xml);
				}
			}
			return obj;
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000C14 RID: 3092 RVA: 0x00035790 File Offset: 0x00034790
		// (set) Token: 0x06000C15 RID: 3093 RVA: 0x0003579D File Offset: 0x0003479D
		public Security Container
		{
			get
			{
				return this.m_signature.Container;
			}
			set
			{
				this.m_signature.Container = value;
			}
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x000357AB File Offset: 0x000347AB
		internal static Transform CreateTransform(string algorithm)
		{
			return MessageSignature.CreateTransform(algorithm, null);
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x000357B4 File Offset: 0x000347B4
		internal static Transform CreateTransform(string algorithm, string inclusiveNamespacesPrefixList)
		{
			Transform transform = (Transform)CryptoConfig.CreateFromName(algorithm);
			if (typeof(global::System.Security.Cryptography.Xml.XmlDsigExcC14NTransform).IsInstanceOfType(transform))
			{
				transform = null;
			}
			if (transform == null)
			{
				if (algorithm != null)
				{
					if (!(algorithm == "http://www.w3.org/2001/10/xml-exc-c14n#"))
					{
						if (!(algorithm == "http://www.w3.org/2001/10/xml-exc-c14n#WithComments"))
						{
							if (algorithm == "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-soap-message-security-1.0#STR-Transform")
							{
								transform = new SecurityTokenReferenceTransform(inclusiveNamespacesPrefixList);
							}
						}
						else
						{
							transform = new Microsoft.Web.Services3.Security.Xml.XmlDsigExcC14NWithCommentsTransform(inclusiveNamespacesPrefixList);
						}
					}
					else
					{
						transform = new Microsoft.Web.Services3.Security.Xml.XmlDsigExcC14NTransform(inclusiveNamespacesPrefixList);
					}
				}
			}
			else if (transform is global::System.Security.Cryptography.Xml.XmlDsigXPathTransform)
			{
				transform = new Microsoft.Web.Services3.Security.Xml.XmlDsigXPathTransform();
			}
			else if (transform is global::System.Security.Cryptography.Xml.XmlDsigEnvelopedSignatureTransform)
			{
				transform = new Microsoft.Web.Services3.Security.Xml.XmlDsigEnvelopedSignatureTransform();
			}
			return transform;
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x0003584C File Offset: 0x0003484C
		internal static string DiscardWhiteSpaces(string inputBuffer)
		{
			return MessageSignature.DiscardWhiteSpaces(inputBuffer, 0, inputBuffer.Length);
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x0003585C File Offset: 0x0003485C
		internal static string DiscardWhiteSpaces(string inputBuffer, int inputOffset, int inputCount)
		{
			int num = 0;
			for (int i = 0; i < inputCount; i++)
			{
				if (char.IsWhiteSpace(inputBuffer[inputOffset + i]))
				{
					num++;
				}
			}
			char[] array = new char[inputCount - num];
			num = 0;
			for (int i = 0; i < inputCount; i++)
			{
				if (!char.IsWhiteSpace(inputBuffer[inputOffset + i]))
				{
					array[num++] = inputBuffer[inputOffset + i];
				}
			}
			return new string(array);
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000C1A RID: 3098 RVA: 0x000358C8 File Offset: 0x000348C8
		// (set) Token: 0x06000C1B RID: 3099 RVA: 0x000358D0 File Offset: 0x000348D0
		public XmlDocument Document
		{
			get
			{
				return this._document;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("Document");
				}
				this._document = value;
				this.m_parentElement = this._document.DocumentElement;
			}
		}

		// Token: 0x06000C1C RID: 3100 RVA: 0x000358F8 File Offset: 0x000348F8
		private void FindIdElements(XmlElement element)
		{
			string text = string.Empty;
			string namespaceURI;
			if ((namespaceURI = element.NamespaceURI) != null)
			{
				if (namespaceURI == "http://www.w3.org/2000/09/xmldsig#" || namespaceURI == "http://www.w3.org/2001/04/xmlenc#")
				{
					text = element.GetAttribute("Id");
					goto IL_0081;
				}
				if (namespaceURI == "urn:oasis:names:tc:SAML:1.0:assertion")
				{
					text = element.GetAttribute("AssertionID");
					goto IL_0081;
				}
				if (namespaceURI == "urn:mpeg:mpeg21:2003:01-REL-R-NS")
				{
					text = element.GetAttribute("licenseId");
					goto IL_0081;
				}
			}
			text = element.GetAttribute("Id", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd");
			IL_0081:
			if (text.Length != 0)
			{
				if (this._idElements.Contains(text))
				{
					throw new CryptographicException(SR.GetString("WSE009", new object[] { text }));
				}
				this._idElements[text] = element;
			}
			for (XmlNode xmlNode = element.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
			{
				if (xmlNode is XmlElement)
				{
					this.FindIdElements(xmlNode as XmlElement);
				}
			}
		}

		// Token: 0x06000C1D RID: 3101 RVA: 0x000359EC File Offset: 0x000349EC
		public virtual XmlElement GetIdElement(XmlDocument document, string idValue)
		{
			if (document == null)
			{
				return null;
			}
			if (document.DocumentElement == null)
			{
				return null;
			}
			if (this._idElements == null)
			{
				this._idElements = new Hashtable();
				this.FindIdElements(document.DocumentElement);
			}
			XmlElement xmlElement = this._idElements[idValue] as XmlElement;
			if (xmlElement == null)
			{
				xmlElement = document.SelectSingleNode("//*[@Id=\"" + idValue + "\"]") as XmlElement;
			}
			if (!this._signing && xmlElement != null)
			{
				if (SoapHelper.IsBodyElement(xmlElement))
				{
					this._signatureOptions |= SignatureOptions.IncludeSoapBody;
				}
				if (document is SoapEnvelope)
				{
					AddressingHeaders addressing = ((SoapEnvelope)document).Context.Addressing;
					if (addressing.Action != null && addressing.Action.TargetElement == xmlElement)
					{
						this._signatureOptions |= SignatureOptions.IncludeAction;
					}
					else if (addressing.FaultTo != null && addressing.FaultTo.TargetElement == xmlElement)
					{
						this._signatureOptions |= SignatureOptions.IncludeFaultTo;
					}
					else if (addressing.From != null && addressing.From.TargetElement == xmlElement)
					{
						this._signatureOptions |= SignatureOptions.IncludeFrom;
					}
					else if (addressing.MessageID != null && addressing.MessageID.TargetElement == xmlElement)
					{
						this._signatureOptions |= SignatureOptions.IncludeMessageId;
					}
					else if (addressing.RelatesTo != null && addressing.RelatesTo.TargetElement == xmlElement)
					{
						this._signatureOptions |= SignatureOptions.IncludeRelatesTo;
					}
					else if (addressing.ReplyTo != null && addressing.ReplyTo.TargetElement == xmlElement)
					{
						this._signatureOptions |= SignatureOptions.IncludeReplyTo;
					}
					else if (addressing.To != null && addressing.To.TargetElement == xmlElement)
					{
						this._signatureOptions |= SignatureOptions.IncludeTo;
					}
				}
			}
			return xmlElement;
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x00035BE4 File Offset: 0x00034BE4
		internal static Hashtable GetPropagatedAttributes(XmlElement elem)
		{
			if (elem == null)
			{
				throw new ArgumentNullException("elem");
			}
			Hashtable hashtable = new Hashtable();
			for (XmlNode xmlNode = elem; xmlNode != null; xmlNode = xmlNode.ParentNode)
			{
				if (xmlNode is XmlElement)
				{
					XmlElement xmlElement = xmlNode as XmlElement;
					string text = ((xmlElement.Prefix.Length > 0) ? ("xmlns:" + xmlElement.Prefix) : "xmlns");
					if (!hashtable.Contains(text))
					{
						hashtable.Add(text, xmlElement.NamespaceURI);
					}
					foreach (object obj in xmlElement.Attributes)
					{
						XmlAttribute xmlAttribute = (XmlAttribute)obj;
						if (xmlAttribute.Prefix == "xmlns" || xmlAttribute.Name == "xmlns")
						{
							if (!hashtable.Contains(xmlAttribute.Name))
							{
								hashtable.Add(xmlAttribute.Name, xmlAttribute.InnerText);
							}
						}
						else if (xmlAttribute.Prefix.Length > 0)
						{
							text = "xmlns:" + xmlAttribute.Prefix;
							if (!hashtable.Contains(text))
							{
								hashtable.Add(text, xmlAttribute.NamespaceURI);
							}
						}
					}
				}
			}
			return hashtable;
		}

		// Token: 0x06000C1F RID: 3103 RVA: 0x00035D40 File Offset: 0x00034D40
		private int GetReferenceLevel(int index, ArrayList references)
		{
			if (this.m_refProcessed[index])
			{
				return this.m_refLevelCache[index];
			}
			this.m_refProcessed[index] = true;
			SignatureReference signatureReference = (SignatureReference)references[index];
			if (signatureReference.Uri == null || signatureReference.Uri.Length == 0 || (signatureReference.Uri.Length > 0 && signatureReference.Uri[0] != '#'))
			{
				this.m_refLevelCache[index] = 0;
				return 0;
			}
			if (signatureReference.Uri.Length <= 0 || signatureReference.Uri[0] != '#')
			{
				throw new CryptographicException(SR.GetString("Cryptography_Xml_InvalidReference"));
			}
			string text = signatureReference.Uri.Substring(1);
			if (text == "xpointer(/)")
			{
				this.m_refLevelCache[index] = 0;
				return 0;
			}
			if (text.StartsWith("xpointer(id(", StringComparison.Ordinal))
			{
				int num = text.IndexOf("id(", StringComparison.Ordinal);
				int num2 = text.IndexOf(")", StringComparison.Ordinal);
				if (num2 < 0 || num2 < num + 3)
				{
					throw new CryptographicException(SR.GetString("Cryptography_Xml_InvalidReference"));
				}
				text = text.Substring(num + 3, num2 - num - 3);
				text = text.Replace("'", "");
				text = text.Replace("\"", "");
			}
			for (int i = 0; i < references.Count; i++)
			{
				if (((SignatureReference)references[i]).Id == text)
				{
					this.m_refLevelCache[index] = this.GetReferenceLevel(i, references) + 1;
					return this.m_refLevelCache[index];
				}
			}
			this.m_refLevelCache[index] = 0;
			return 0;
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x00035ED5 File Offset: 0x00034ED5
		public XmlElement GetXml(XmlDocument document)
		{
			this.targetElement = this.m_signature.GetXml(document);
			return this.targetElement;
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x00035EF0 File Offset: 0x00034EF0
		private static bool IsReferenceProperty(XmlDocument document, XmlElement child)
		{
			SoapEnvelope soapEnvelope = document as SoapEnvelope;
			return soapEnvelope != null && !(soapEnvelope.Context.Addressing.Destination == null) && !(soapEnvelope.Context.Addressing.Destination.ReferenceProperties == null) && soapEnvelope.Context.Addressing.Destination.ReferenceProperties.AnyElements.Count != 0 && soapEnvelope.Context.Addressing.Destination.ReferenceProperties.AnyElements.Contains(child);
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x00035F80 File Offset: 0x00034F80
		private static bool IsReferenceParameter(XmlDocument document, XmlElement child)
		{
			SoapEnvelope soapEnvelope = document as SoapEnvelope;
			return soapEnvelope != null && !(soapEnvelope.Context.Addressing.Destination == null) && !(soapEnvelope.Context.Addressing.Destination.ReferenceParameters == null) && soapEnvelope.Context.Addressing.Destination.ReferenceParameters.AnyElements.Count != 0 && soapEnvelope.Context.Addressing.Destination.ReferenceParameters.AnyElements.Contains(child);
		}

		// Token: 0x06000C23 RID: 3107 RVA: 0x00036010 File Offset: 0x00035010
		public void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			this._signatureOptions = SignatureOptions.IncludeNone;
			try
			{
				this.m_signature.LoadXml(element);
				this.targetElement = element;
			}
			catch (Exception ex)
			{
				throw new SecurityFault("An error was discovered processing the <Security> header", SecurityFault.InvalidSecurityCode, ex);
			}
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000C24 RID: 3108 RVA: 0x0003606C File Offset: 0x0003506C
		// (set) Token: 0x06000C25 RID: 3109 RVA: 0x00036074 File Offset: 0x00035074
		public XmlElement OwnerElement
		{
			get
			{
				return this._ownerElement;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("OwnerElement");
				}
				this._ownerElement = value;
			}
		}

		// Token: 0x06000C26 RID: 3110 RVA: 0x0003608C File Offset: 0x0003508C
		internal static void RemovePropagatedAttributes(ArrayList removeList, XmlElement targetElement)
		{
			if (removeList == null || removeList.Count == 0)
			{
				return;
			}
			foreach (object obj in removeList)
			{
				string text = (string)obj;
				targetElement.RemoveAttribute(text);
			}
		}

		// Token: 0x06000C27 RID: 3111 RVA: 0x000360EC File Offset: 0x000350EC
		internal static ArrayList SetPropagatedAttributes(XmlElement parentNode, XmlElement targetNode)
		{
			return MessageSignature.SetPropagatedAttributes(MessageSignature.GetPropagatedAttributes(parentNode), targetNode);
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x000360FC File Offset: 0x000350FC
		internal static ArrayList SetPropagatedAttributes(Hashtable namespaces, XmlElement targetNode)
		{
			ArrayList arrayList = new ArrayList();
			if (namespaces != null)
			{
				if (targetNode.Prefix.Length == 0 && !targetNode.HasAttribute("xmlns"))
				{
					arrayList.Add("xmlns");
					targetNode.SetAttribute("xmlns", targetNode.NamespaceURI);
				}
				foreach (object obj in namespaces)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					string text = dictionaryEntry.Key as string;
					if (!targetNode.HasAttribute(text))
					{
						arrayList.Add(text);
						targetNode.SetAttribute(text, (string)dictionaryEntry.Value);
					}
				}
			}
			return arrayList;
		}

		// Token: 0x06000C29 RID: 3113 RVA: 0x000361C4 File Offset: 0x000351C4
		private void Sign(XmlElement element)
		{
			if (this._autoReferences == null)
			{
				this._autoReferences = new ArrayList();
			}
			SignatureReference signatureReference = new SignatureReference(element);
			this.AddReference(signatureReference);
			this._autoReferences.Add(signatureReference);
		}

		// Token: 0x06000C2A RID: 3114 RVA: 0x00036200 File Offset: 0x00035200
		private void Sign(XmlElement parent, string localName, string namespaceuri)
		{
			if (this._autoReferences == null)
			{
				this._autoReferences = new ArrayList();
			}
			foreach (object obj in parent.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == localName && xmlNode.NamespaceURI == namespaceuri && xmlNode is XmlElement)
				{
					this.Sign(xmlNode as XmlElement);
				}
			}
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000C2B RID: 3115 RVA: 0x00036298 File Offset: 0x00035298
		public SignedXmlSignature Signature
		{
			get
			{
				return this.m_signature;
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000C2C RID: 3116 RVA: 0x000362A0 File Offset: 0x000352A0
		public string SignatureLength
		{
			get
			{
				return this.m_signature.SignedInfo.SignatureLength;
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000C2D RID: 3117 RVA: 0x000362B2 File Offset: 0x000352B2
		public string SignatureMethod
		{
			get
			{
				return this.m_signature.SignedInfo.SignatureMethod;
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000C2E RID: 3118 RVA: 0x000362C4 File Offset: 0x000352C4
		// (set) Token: 0x06000C2F RID: 3119 RVA: 0x000362CC File Offset: 0x000352CC
		public SignatureOptions SignatureOptions
		{
			get
			{
				return this._signatureOptions;
			}
			set
			{
				this._signatureOptions = value;
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000C30 RID: 3120 RVA: 0x000362D5 File Offset: 0x000352D5
		public byte[] SignatureValue
		{
			get
			{
				return this.m_signature.SignatureValue;
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000C31 RID: 3121 RVA: 0x000362E2 File Offset: 0x000352E2
		public SignedInfo SignedInfo
		{
			get
			{
				return this.m_signature.SignedInfo;
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000C32 RID: 3122 RVA: 0x000362F0 File Offset: 0x000352F0
		// (set) Token: 0x06000C33 RID: 3123 RVA: 0x00036354 File Offset: 0x00035354
		public KeyAlgorithm SigningKey
		{
			get
			{
				if (this._signingKey != null)
				{
					return this._signingKey;
				}
				if (this.SigningToken == null)
				{
					return null;
				}
				if (!this.SigningToken.IsCurrent)
				{
					throw new InvalidOperationException(SR.GetString("WSE511", new object[] { this.SigningToken.Id }));
				}
				return this.SigningToken.Key;
			}
			set
			{
				this.SigningToken = null;
				this._signingKey = value;
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000C34 RID: 3124 RVA: 0x00036364 File Offset: 0x00035364
		// (set) Token: 0x06000C35 RID: 3125 RVA: 0x00036371 File Offset: 0x00035371
		public SecurityToken SigningToken
		{
			get
			{
				return this.m_signature.SigningToken;
			}
			set
			{
				this.m_signature.SigningToken = value;
				this._signingKey = null;
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000C36 RID: 3126 RVA: 0x00036388 File Offset: 0x00035388
		// (set) Token: 0x06000C37 RID: 3127 RVA: 0x0003640A File Offset: 0x0003540A
		private KeyAlgorithm VerificationKey
		{
			get
			{
				if (this._signingKey != null)
				{
					return this._signingKey;
				}
				if (this.SigningToken == null)
				{
					return null;
				}
				if (!this.SigningToken.IsCurrent)
				{
					throw new InvalidOperationException(SR.GetString("WSE511", new object[] { this.SigningToken.Id }));
				}
				if (this.SigningToken is X509SecurityToken)
				{
					return ((X509SecurityToken)this.SigningToken).PublicKey;
				}
				return this.SigningToken.Key;
			}
			set
			{
				this.SigningToken = null;
				this._signingKey = value;
			}
		}

		// Token: 0x0400076A RID: 1898
		private const string Xml = "xml";

		// Token: 0x0400076B RID: 1899
		private const string Xmlns = "xmlns";

		// Token: 0x0400076C RID: 1900
		private const string XmlnsPrefix = "xmlns:";

		// Token: 0x0400076D RID: 1901
		private SignedXmlSignature m_signature;

		// Token: 0x0400076E RID: 1902
		private ArrayList _autoReferences;

		// Token: 0x0400076F RID: 1903
		private XmlDocument _document;

		// Token: 0x04000770 RID: 1904
		private XmlElement _ownerElement;

		// Token: 0x04000771 RID: 1905
		private KeyAlgorithm _signingKey;

		// Token: 0x04000772 RID: 1906
		private SignatureOptions _signatureOptions = SignatureOptions.IncludeAction | SignatureOptions.IncludeFaultTo | SignatureOptions.IncludeFrom | SignatureOptions.IncludeMessageId | SignatureOptions.IncludeReferenceProperties | SignatureOptions.IncludeRelatesTo | SignatureOptions.IncludeReplyTo | SignatureOptions.IncludeTo | SignatureOptions.IncludeReferenceParameters | SignatureOptions.IncludeTimestamp | SignatureOptions.IncludeSoapBody;

		// Token: 0x04000773 RID: 1907
		private bool _signing;

		// Token: 0x04000774 RID: 1908
		private XmlElement m_parentElement;

		// Token: 0x04000775 RID: 1909
		private XmlElement targetElement;

		// Token: 0x04000776 RID: 1910
		private bool[] m_refProcessed;

		// Token: 0x04000777 RID: 1911
		private int[] m_refLevelCache;

		// Token: 0x04000778 RID: 1912
		private Hashtable _idElements;

		// Token: 0x02000180 RID: 384
		private class ReferenceLevelSortOrder : IComparer
		{
			// Token: 0x170002AD RID: 685
			// (get) Token: 0x06000C39 RID: 3129 RVA: 0x00036422 File Offset: 0x00035422
			// (set) Token: 0x06000C3A RID: 3130 RVA: 0x0003642A File Offset: 0x0003542A
			public ArrayList References
			{
				get
				{
					return this.m_references;
				}
				set
				{
					this.m_references = value;
				}
			}

			// Token: 0x170002AE RID: 686
			// (get) Token: 0x06000C3B RID: 3131 RVA: 0x00036433 File Offset: 0x00035433
			// (set) Token: 0x06000C3C RID: 3132 RVA: 0x0003643B File Offset: 0x0003543B
			public MessageSignature MessageSignature
			{
				get
				{
					return this.m_signedXml;
				}
				set
				{
					this.m_signedXml = value;
				}
			}

			// Token: 0x06000C3D RID: 3133 RVA: 0x00036444 File Offset: 0x00035444
			public int Compare(object a, object b)
			{
				SignatureReference signatureReference = a as SignatureReference;
				SignatureReference signatureReference2 = b as SignatureReference;
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				foreach (object obj in this.References)
				{
					SignatureReference signatureReference3 = (SignatureReference)obj;
					if (signatureReference3 == signatureReference)
					{
						num = num3;
					}
					if (signatureReference3 == signatureReference2)
					{
						num2 = num3;
					}
					num3++;
				}
				int referenceLevel = this.MessageSignature.GetReferenceLevel(num, this.References);
				int referenceLevel2 = this.MessageSignature.GetReferenceLevel(num2, this.References);
				return referenceLevel.CompareTo(referenceLevel2);
			}

			// Token: 0x04000779 RID: 1913
			private ArrayList m_references;

			// Token: 0x0400077A RID: 1914
			private MessageSignature m_signedXml;
		}
	}
}
