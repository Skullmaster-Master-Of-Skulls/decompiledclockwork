using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Xml;
using Microsoft.Web.Services3.Addressing;
using Microsoft.Web.Services3.Security;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Design
{
	// Token: 0x02000128 RID: 296
	public class MessageProtectionRequirements
	{
		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000984 RID: 2436 RVA: 0x00027F43 File Offset: 0x00026F43
		public ICollection<XmlQualifiedName> CustomSignedHeaders
		{
			get
			{
				return this.customSignedHeaders;
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000985 RID: 2437 RVA: 0x00027F4B File Offset: 0x00026F4B
		// (set) Token: 0x06000986 RID: 2438 RVA: 0x00027F53 File Offset: 0x00026F53
		public bool EncryptBody
		{
			get
			{
				return this.encryptBody;
			}
			set
			{
				this.encryptBody = value;
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000987 RID: 2439 RVA: 0x00027F5C File Offset: 0x00026F5C
		// (set) Token: 0x06000988 RID: 2440 RVA: 0x00027F64 File Offset: 0x00026F64
		public SignatureOptions SignatureOptions
		{
			get
			{
				return this.signatureOptions;
			}
			set
			{
				this.signatureOptions = value;
			}
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x00027F6D File Offset: 0x00026F6D
		public MessageProtectionRequirements()
		{
			this.customSignedHeaders = new Collection<XmlQualifiedName>();
			this.signatureOptions = SignatureOptions.IncludeAction | SignatureOptions.IncludeFaultTo | SignatureOptions.IncludeFrom | SignatureOptions.IncludeMessageId | SignatureOptions.IncludeReferenceProperties | SignatureOptions.IncludeRelatesTo | SignatureOptions.IncludeReplyTo | SignatureOptions.IncludeTo | SignatureOptions.IncludeReferenceParameters | SignatureOptions.IncludeTimestamp | SignatureOptions.IncludeSoapBody;
			this.encryptBody = true;
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x00027F92 File Offset: 0x00026F92
		public MessageProtectionRequirements(MessageProtectionRequirements other)
		{
			if (other == null)
			{
				throw new ArgumentNullException("other");
			}
			this.signatureOptions = other.signatureOptions;
			this.encryptBody = other.encryptBody;
			this.customSignedHeaders = new Collection<XmlQualifiedName>(other.customSignedHeaders);
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x00027FD4 File Offset: 0x00026FD4
		public void WriteXml(string name, XmlWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			writer.WriteStartElement(name);
			PolicyAssertion.WriteAttribute<SignatureOptions>(writer, "signatureOptions", this.signatureOptions);
			PolicyAssertion.WriteAttribute<bool>(writer, "encryptBody", this.encryptBody);
			if (this.customSignedHeaders.Count > 0)
			{
				foreach (XmlQualifiedName xmlQualifiedName in this.customSignedHeaders)
				{
					if (xmlQualifiedName != null)
					{
						writer.WriteStartElement("signedHeader");
						PolicyAssertion.WriteAttribute<string>(writer, "name", xmlQualifiedName.Name);
						PolicyAssertion.WriteAttribute<string>(writer, "namespace", xmlQualifiedName.Namespace);
						writer.WriteEndElement();
					}
				}
			}
			writer.WriteEndElement();
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x000280B0 File Offset: 0x000270B0
		public void ReadXml(XmlReader reader, string name)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			bool isEmptyElement = reader.IsEmptyElement;
			PolicyAssertion.TryGetAttribute<SignatureOptions>(reader, "signatureOptions", ref this.signatureOptions);
			PolicyAssertion.TryGetAttribute<bool>(reader, "encryptBody", ref this.encryptBody);
			reader.ReadStartElement(name);
			if (!isEmptyElement)
			{
				while (reader.MoveToContent() == XmlNodeType.Element)
				{
					if (!(reader.Name == "signedHeader"))
					{
						throw new FormatException(SR.GetString("WSE2015", new object[] { reader.Name }));
					}
					string text = null;
					string text2 = null;
					if (!PolicyAssertion.TryGetAttribute<string>(reader, "name", ref text))
					{
						throw new FormatException("Each 'signedHeader' element must specify 'name' attribute.");
					}
					if (!PolicyAssertion.TryGetAttribute<string>(reader, "namespace", ref text2))
					{
						throw new FormatException("Each 'signedHeader' element must specify 'namespace' attribute.");
					}
					this.customSignedHeaders.Add(new XmlQualifiedName(text, text2));
					bool isEmptyElement2 = reader.IsEmptyElement;
					reader.ReadStartElement();
					if (!isEmptyElement2)
					{
						reader.ReadEndElement();
					}
				}
				reader.ReadEndElement();
			}
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x000281C0 File Offset: 0x000271C0
		public void Protect(SoapEnvelope envelope, Security security, SecurityToken signingToken, SecurityToken encryptingToken, bool requireDerivedKey, MessageProtectionOrder messageProtectionOrder, bool requireSignatureConfirmation, IEnumerable<SecurityToken> endorsedTokens, IEnumerable<SecurityToken> attachedTokens, SecurityToken basicAttachedToken)
		{
			if (security == null)
			{
				throw new ArgumentNullException("security");
			}
			if (signingToken == null)
			{
				throw new ArgumentNullException("signingToken");
			}
			if (!MessageProtectionOrderHelper.IsDefined(messageProtectionOrder))
			{
				throw new ArgumentOutOfRangeException("messageProtectionOrder");
			}
			if (this.customSignedHeaders.Count > 0 && envelope == null)
			{
				throw new InvalidOperationException("SoapEnvelope must be provided when signature of custom headers is required.");
			}
			if (messageProtectionOrder == MessageProtectionOrder.EncryptBeforeSign)
			{
				this.Encrypt(security, encryptingToken, false, requireDerivedKey, null, basicAttachedToken);
				this.Sign(envelope, security, signingToken, requireDerivedKey, requireSignatureConfirmation, endorsedTokens, attachedTokens, basicAttachedToken);
				return;
			}
			MessageSignature messageSignature = this.Sign(envelope, security, signingToken, requireDerivedKey, requireSignatureConfirmation, endorsedTokens, attachedTokens, basicAttachedToken);
			if (messageProtectionOrder == MessageProtectionOrder.SignBeforeEncryptAndEncryptSignature)
			{
				this.Encrypt(security, encryptingToken, true, requireDerivedKey, messageSignature, basicAttachedToken);
				return;
			}
			this.Encrypt(security, encryptingToken, true, requireDerivedKey, null, basicAttachedToken);
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x0002827C File Offset: 0x0002727C
		private MessageSignature Sign(SoapEnvelope envelope, Security security, SecurityToken token, bool requireDerivedKey, bool requireSignatureConfirmation, IEnumerable<SecurityToken> endorsedTokens, IEnumerable<SecurityToken> attachedTokens, SecurityToken basicAttachedToken)
		{
			if (requireDerivedKey)
			{
				token = new DerivedKeyToken((IDerivableToken)token, true);
				security.Tokens.Add(token);
			}
			MessageSignature messageSignature = new MessageSignature(token);
			if (requireSignatureConfirmation)
			{
				messageSignature.SignatureOptions = this.signatureOptions | SignatureOptions.IncludeSignatureConfirmation;
			}
			else
			{
				messageSignature.SignatureOptions = this.signatureOptions;
			}
			this.SignCustomHeaders(messageSignature, envelope);
			if (attachedTokens != null)
			{
				foreach (SecurityToken securityToken in attachedTokens)
				{
					if (securityToken != null)
					{
						SignatureReference signatureReference = new SignatureReference("#" + securityToken.Id);
						messageSignature.AddReference(signatureReference);
					}
				}
			}
			if (basicAttachedToken != null)
			{
				string text = "#" + basicAttachedToken.Id;
				bool flag = false;
				foreach (object obj in security.Elements)
				{
					ISecurityElement securityElement = (ISecurityElement)obj;
					EncryptedData encryptedData = securityElement as EncryptedData;
					if (encryptedData != null)
					{
						foreach (object obj2 in encryptedData.EncryptionReferences)
						{
							EncryptionReference encryptionReference = (EncryptionReference)obj2;
							if (encryptionReference.Reference.Equals(text))
							{
								SignatureReference signatureReference2 = new SignatureReference("#" + encryptionReference.Id);
								messageSignature.AddReference(signatureReference2);
								flag = true;
								break;
							}
						}
						if (flag)
						{
							break;
						}
					}
				}
				if (!flag)
				{
					SignatureReference signatureReference3 = new SignatureReference(text);
					messageSignature.AddReference(signatureReference3);
				}
			}
			if (endorsedTokens != null)
			{
				messageSignature.Signature.Id = "Sig-" + Guid.NewGuid().ToString();
				foreach (SecurityToken securityToken2 in endorsedTokens)
				{
					if (securityToken2 != null)
					{
						MessageSignature messageSignature2 = new MessageSignature(securityToken2);
						messageSignature2.SignatureOptions = SignatureOptions.IncludeNone;
						SignatureReference signatureReference4 = new SignatureReference("#" + messageSignature.Signature.Id);
						messageSignature2.AddReference(signatureReference4);
						security.Elements.Add(messageSignature2);
					}
				}
			}
			security.Elements.Add(messageSignature);
			return messageSignature;
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x00028504 File Offset: 0x00027504
		private void SignCustomHeaders(MessageSignature signature, SoapEnvelope envelope)
		{
			foreach (XmlQualifiedName xmlQualifiedName in this.customSignedHeaders)
			{
				for (int i = 0; i < envelope.Header.ChildNodes.Count; i++)
				{
					XmlElement xmlElement = envelope.Header.ChildNodes[i] as XmlElement;
					if (xmlElement != null && xmlElement.LocalName == xmlQualifiedName.Name && xmlElement.NamespaceURI == xmlQualifiedName.Namespace)
					{
						signature.AddReference(new SignatureReference(xmlElement));
					}
				}
			}
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x000285B4 File Offset: 0x000275B4
		private void Encrypt(Security security, SecurityToken token, bool referenceListInside, bool deriveKey, MessageSignature signature, SecurityToken basicToken)
		{
			if (!this.encryptBody && signature == null && basicToken == null)
			{
				return;
			}
			if (token == null)
			{
				throw new InvalidOperationException(SR.GetString("WSE480"));
			}
			if (deriveKey)
			{
				token = new DerivedKeyToken((IDerivableToken)token);
				security.Tokens.Add(token);
			}
			EncryptedData encryptedData = null;
			if (token is EncryptedKeyToken)
			{
				encryptedData = new EncryptedData((EncryptedKeyToken)token, null, referenceListInside);
			}
			else
			{
				encryptedData = new EncryptedData(token);
			}
			if (basicToken != null)
			{
				encryptedData.AddReference("#" + basicToken.Id, "http://www.w3.org/2001/04/xmlenc#Element");
			}
			if (signature != null)
			{
				if (signature.Signature.Id == null || signature.Signature.Id.Length == 0)
				{
					signature.Signature.Id = "Sig-" + Guid.NewGuid().ToString();
				}
				encryptedData.AddReference("#" + signature.Signature.Id, "http://www.w3.org/2001/04/xmlenc#Element");
				if ((signature.SignatureOptions & SignatureOptions.IncludeSignatureConfirmation) != SignatureOptions.IncludeNone)
				{
					foreach (object obj in security.SignatureConfirmationCollection)
					{
						SignatureConfirmation signatureConfirmation = (SignatureConfirmation)obj;
						encryptedData.AddReference("#" + signatureConfirmation.Id, "http://www.w3.org/2001/04/xmlenc#Element");
					}
				}
			}
			encryptedData.IncludeBodyElement = this.encryptBody;
			security.Elements.Add(encryptedData);
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x00028740 File Offset: 0x00027740
		private bool AreSignatureRequirementsSatisfied(SoapFilter filter, SoapEnvelope envelope, Security security, bool requireDerivedKeys, MessageProtectionOrder messageProtectionOrder, Type signatureToken, Type encryptionToken, Type basicAttachedToken, out SecurityToken signingToken, out MessageSignature messageSignature)
		{
			bool flag = false;
			signingToken = null;
			messageSignature = null;
			foreach (object obj in security.Elements)
			{
				ISecurityElement securityElement = (ISecurityElement)obj;
				MessageSignature messageSignature2 = securityElement as MessageSignature;
				if (messageSignature2 != null && this.IsSatisfactorySignature(filter, messageSignature2, envelope, security, requireDerivedKeys, messageProtectionOrder, signatureToken, encryptionToken, basicAttachedToken))
				{
					signingToken = messageSignature2.SigningToken;
					messageSignature = messageSignature2;
					flag = true;
					break;
				}
			}
			return flag;
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x000287D4 File Offset: 0x000277D4
		private bool IsSatisfactorySignature(SoapFilter filter, MessageSignature signature, SoapEnvelope envelope, Security security, bool requireDerivedKeys, MessageProtectionOrder messageProtectionOrder, Type signatureToken, Type encryptionToken, Type basicAttachedToken)
		{
			if (!this.IsTokenRequirementSatisfied(signature.SigningToken, requireDerivedKeys, signatureToken))
			{
				filter.Trace(SR.GetString("SignatureTokenRequirementCheckFailed"));
				return false;
			}
			if (!this.AreMessagePartsSigned(filter, signature, envelope, security))
			{
				return false;
			}
			if (basicAttachedToken != null && !this.IsBasicAttachedTokenSigned(signature, security, basicAttachedToken))
			{
				filter.Trace(SR.GetString("UsernameTokenSignatureCheckFailed"));
				return false;
			}
			if (messageProtectionOrder == MessageProtectionOrder.SignBeforeEncryptAndEncryptSignature && (!this.IsSignatureEncrypted(signature, security, requireDerivedKeys, encryptionToken) || !this.IsSignatureConfirmationEncrypted(security, requireDerivedKeys, encryptionToken)))
			{
				filter.Trace(SR.GetString("SignatureEncryptionCheckFailed"));
				return false;
			}
			return true;
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x0002886C File Offset: 0x0002786C
		private bool IsSignatureConfirmationEncrypted(Security security, bool requireDerivedKeys, Type encryptionToken)
		{
			bool flag = true;
			if (security.SignatureConfirmationCollection.Count > 0)
			{
				foreach (object obj in security.SignatureConfirmationCollection)
				{
					SignatureConfirmation signatureConfirmation = (SignatureConfirmation)obj;
					flag = false;
					foreach (object obj2 in security.Elements)
					{
						ISecurityElement securityElement = (ISecurityElement)obj2;
						EncryptedData encryptedData = securityElement as EncryptedData;
						if (encryptedData != null && this.IsTokenRequirementSatisfied(encryptedData.SecurityToken, requireDerivedKeys, encryptionToken) && encryptedData.TargetElementList.Contains(signatureConfirmation.TargetElement))
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						break;
					}
				}
			}
			return flag;
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x0002895C File Offset: 0x0002795C
		private bool IsSignatureEncrypted(MessageSignature signature, Security security, bool requireDerivedKeys, Type encryptionToken)
		{
			bool flag = false;
			foreach (object obj in security.Elements)
			{
				ISecurityElement securityElement = (ISecurityElement)obj;
				EncryptedData encryptedData = securityElement as EncryptedData;
				if (encryptedData != null && this.IsTokenRequirementSatisfied(encryptedData.SecurityToken, requireDerivedKeys, encryptionToken) && encryptedData.TargetElementList.Contains(signature.TargetElement))
				{
					flag = true;
					break;
				}
			}
			return flag;
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x000289E8 File Offset: 0x000279E8
		private bool IsBasicAttachedTokenSigned(MessageSignature signature, Security security, Type basicAttachedToken)
		{
			SecurityToken securityToken = this.TryGetUniqueBasicAttachedToken(security, basicAttachedToken);
			if (securityToken == null)
			{
				return false;
			}
			string text = "#" + securityToken.Id;
			string text2 = null;
			foreach (object obj in security.Elements)
			{
				ISecurityElement securityElement = (ISecurityElement)obj;
				EncryptedData encryptedData = securityElement as EncryptedData;
				if (encryptedData != null)
				{
					foreach (object obj2 in encryptedData.TargetElementList)
					{
						XmlElement xmlElement = (XmlElement)obj2;
						string text3 = SoapHelper.TryGetIdFromElement(xmlElement);
						if (securityToken.Id.Equals(text3) && encryptedData.TargetElementToEncryptedDataIdMap.ContainsKey(xmlElement))
						{
							text2 = "#" + encryptedData.TargetElementToEncryptedDataIdMap[xmlElement];
							break;
						}
					}
					if (text2 != null)
					{
						break;
					}
				}
			}
			foreach (object obj3 in signature.SignedInfo.References)
			{
				SignatureReference signatureReference = obj3 as SignatureReference;
				if (signatureReference != null && (signatureReference.Uri == text || signatureReference.Uri == text2))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x00028B84 File Offset: 0x00027B84
		private bool AreMessagePartsSigned(SoapFilter filter, MessageSignature signature, SoapEnvelope envelope, Security security)
		{
			SignatureOptions signatureOptions = this.signatureOptions - (int)(signature.SignatureOptions & this.signatureOptions);
			bool flag = this.IsPartAbsent(filter, signatureOptions & SignatureOptions.IncludeSoapBody, security, envelope) && this.IsPartAbsent(filter, signatureOptions & SignatureOptions.IncludeAction, security, envelope) && this.IsPartAbsent(filter, signatureOptions & SignatureOptions.IncludeFaultTo, security, envelope) && this.IsPartAbsent(filter, signatureOptions & SignatureOptions.IncludeFrom, security, envelope) && this.IsPartAbsent(filter, signatureOptions & SignatureOptions.IncludeRelatesTo, security, envelope) && this.IsPartAbsent(filter, signatureOptions & SignatureOptions.IncludeReplyTo, security, envelope) && this.IsPartAbsent(filter, signatureOptions & SignatureOptions.IncludeTo, security, envelope) && this.IsPartAbsent(filter, signatureOptions & SignatureOptions.IncludeTimestamp, security, envelope) && this.IsPartAbsent(filter, signatureOptions & SignatureOptions.IncludeSignatureConfirmation, security, envelope);
			if (flag)
			{
				flag = this.AreCustomHeadersSigned(filter, signature, envelope);
			}
			return flag;
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x00028C54 File Offset: 0x00027C54
		private bool AreCustomHeadersSigned(SoapFilter filter, MessageSignature signature, SoapEnvelope envelope)
		{
			foreach (XmlQualifiedName xmlQualifiedName in this.customSignedHeaders)
			{
				if (!this.IsCustomHeaderSignedIfPresent(xmlQualifiedName, signature, envelope))
				{
					filter.Trace(SR.GetString("CustomHeaderSignatureCheckFailed", new object[] { xmlQualifiedName.Name, xmlQualifiedName.Namespace }));
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x00028CD8 File Offset: 0x00027CD8
		private bool IsCustomHeaderSignedIfPresent(XmlQualifiedName header, MessageSignature signature, SoapEnvelope envelope)
		{
			if (envelope.Header == null)
			{
				return true;
			}
			for (int i = 0; i < envelope.Header.ChildNodes.Count; i++)
			{
				XmlElement xmlElement = envelope.Header.ChildNodes[i] as XmlElement;
				if (xmlElement != null && xmlElement.LocalName == header.Name && xmlElement.NamespaceURI == header.Namespace)
				{
					string text = SoapHelper.TryGetIdFromElement(xmlElement);
					if (text == null)
					{
						return false;
					}
					text = "#" + text;
					bool flag = false;
					foreach (object obj in signature.SignedInfo.References)
					{
						SignatureReference signatureReference = obj as SignatureReference;
						if (signatureReference != null && signatureReference.Uri == text)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x00028DE4 File Offset: 0x00027DE4
		private bool IsPartAbsent(SoapFilter filter, SignatureOptions options, Security security, SoapEnvelope envelope)
		{
			AddressingHeaders addressing = envelope.Context.Addressing;
			bool flag;
			if (options <= SignatureOptions.IncludeReplyTo)
			{
				switch (options)
				{
				case SignatureOptions.IncludeNone:
					flag = true;
					goto IL_017F;
				case SignatureOptions.IncludeAction:
					flag = addressing.Action == null;
					if (!flag)
					{
						flag = addressing.Action.TargetElement == null;
						goto IL_017F;
					}
					goto IL_017F;
				case SignatureOptions.IncludeFaultTo:
					flag = addressing.FaultTo == null;
					goto IL_017F;
				case SignatureOptions.IncludeAction | SignatureOptions.IncludeFaultTo:
					break;
				case SignatureOptions.IncludeFrom:
					flag = addressing.From == null;
					if (!flag)
					{
						flag = addressing.From.TargetElement == null;
						goto IL_017F;
					}
					goto IL_017F;
				default:
					if (options != SignatureOptions.IncludeRelatesTo)
					{
						if (options == SignatureOptions.IncludeReplyTo)
						{
							flag = addressing.ReplyTo == null;
							if (!flag)
							{
								flag = addressing.ReplyTo.TargetElement == null;
								goto IL_017F;
							}
							goto IL_017F;
						}
					}
					else
					{
						flag = addressing.RelatesTo == null;
						if (!flag)
						{
							flag = addressing.RelatesTo.TargetElement == null;
							goto IL_017F;
						}
						goto IL_017F;
					}
					break;
				}
			}
			else if (options <= SignatureOptions.IncludeTimestamp)
			{
				if (options != SignatureOptions.IncludeTo)
				{
					if (options == SignatureOptions.IncludeTimestamp)
					{
						flag = security.Timestamp.TargetElement == null;
						goto IL_017F;
					}
				}
				else
				{
					flag = addressing.To == null;
					if (!flag)
					{
						flag = addressing.To.TargetElement == null;
						goto IL_017F;
					}
					goto IL_017F;
				}
			}
			else
			{
				if (options == SignatureOptions.IncludeSoapBody)
				{
					flag = false;
					goto IL_017F;
				}
				if (options == SignatureOptions.IncludeSignatureConfirmation)
				{
					flag = security.SignatureConfirmationCollection.Count == 0;
					goto IL_017F;
				}
			}
			throw new ArgumentOutOfRangeException("options");
			IL_017F:
			if (!flag)
			{
				filter.Trace(SR.GetString("SignatureOptionsCheckFailed", new object[] { options.ToString() }));
			}
			return flag;
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x00028F9C File Offset: 0x00027F9C
		private bool AreEncryptionRequirementsSatisfied(SoapFilter filter, Security security, bool requireDerivedKeys, Type encryptionToken, Type basicAttachedToken, out SecurityToken encryptingToken, out EncryptedData bodyEncryption)
		{
			bool flag = true;
			encryptingToken = null;
			bodyEncryption = null;
			if (this.encryptBody)
			{
				flag = this.IsBodyEncryptionRequirementSatisfied(security, requireDerivedKeys, encryptionToken, out encryptingToken, out bodyEncryption);
				if (!flag)
				{
					filter.Trace(SR.GetString("BodyEncryptionCheckFailed"));
				}
			}
			if (flag && basicAttachedToken != null)
			{
				flag = this.IsBasicAttachedTokenEncrypted(security, requireDerivedKeys, encryptionToken, basicAttachedToken);
				if (!flag)
				{
					filter.Trace(SR.GetString("UsernameTokenEncryptionCheckFailed"));
				}
			}
			return flag;
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x00029008 File Offset: 0x00028008
		private SecurityToken TryGetUniqueBasicAttachedToken(Security security, Type type)
		{
			SecurityToken securityToken = null;
			foreach (object obj in security.Tokens)
			{
				SecurityToken securityToken2 = (SecurityToken)obj;
				if (type.IsAssignableFrom(securityToken2.GetType()))
				{
					if (securityToken != null)
					{
						throw new InvalidOperationException(SR.GetString("WSE2123"));
					}
					securityToken = securityToken2;
				}
			}
			return securityToken;
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x00029080 File Offset: 0x00028080
		private bool IsBasicAttachedTokenEncrypted(Security security, bool requireDerivedKeys, Type encryptionToken, Type basicAttachedToken)
		{
			bool flag = false;
			if (basicAttachedToken == null)
			{
				flag = true;
			}
			else
			{
				SecurityToken securityToken = this.TryGetUniqueBasicAttachedToken(security, basicAttachedToken);
				if (securityToken == null)
				{
					flag = false;
				}
				else
				{
					foreach (object obj in security.Elements)
					{
						ISecurityElement securityElement = (ISecurityElement)obj;
						EncryptedData encryptedData = securityElement as EncryptedData;
						if (encryptedData != null && this.IsTokenRequirementSatisfied(encryptedData.SecurityToken, requireDerivedKeys, encryptionToken))
						{
							foreach (object obj2 in encryptedData.TargetElementList)
							{
								XmlElement xmlElement = (XmlElement)obj2;
								string text = SoapHelper.TryGetIdFromElement(xmlElement);
								if (text == securityToken.Id)
								{
									flag = true;
									break;
								}
							}
						}
						if (flag)
						{
							break;
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x00029184 File Offset: 0x00028184
		private bool IsBodyEncryptionRequirementSatisfied(Security security, bool requireDerivedKeys, Type encryptionToken, out SecurityToken encryptingToken, out EncryptedData bodyEncryption)
		{
			bool flag = false;
			encryptingToken = null;
			bodyEncryption = null;
			foreach (object obj in security.Elements)
			{
				ISecurityElement securityElement = (ISecurityElement)obj;
				EncryptedData encryptedData = securityElement as EncryptedData;
				if (encryptedData != null && encryptedData.IncludeBodyElement && this.IsTokenRequirementSatisfied(encryptedData.SecurityToken, requireDerivedKeys, encryptionToken))
				{
					encryptingToken = encryptedData.SecurityToken;
					bodyEncryption = encryptedData;
					flag = true;
					break;
				}
			}
			return flag;
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x00029218 File Offset: 0x00028218
		private bool IsTokenRequirementSatisfied(SecurityToken token, bool requireDerivedKeys, Type type)
		{
			if (token == null)
			{
				return false;
			}
			if (requireDerivedKeys)
			{
				DerivedKeyToken derivedKeyToken = token as DerivedKeyToken;
				if (derivedKeyToken == null)
				{
					return false;
				}
				token = derivedKeyToken.Parent as SecurityToken;
			}
			if (token is EncryptedKeyToken)
			{
				EncryptedKeyToken encryptedKeyToken = (EncryptedKeyToken)token;
				if (encryptedKeyToken.EncryptedKey != null)
				{
					token = encryptedKeyToken.EncryptedKey.SecurityToken;
				}
			}
			return token != null && type.IsAssignableFrom(token.GetType());
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x00029280 File Offset: 0x00028280
		private bool IsTokenRequirementSatisfied(SecurityToken token, bool requireDerivedKeys, SecurityToken tokenExpected)
		{
			if (token == null)
			{
				return false;
			}
			if (requireDerivedKeys)
			{
				DerivedKeyToken derivedKeyToken = token as DerivedKeyToken;
				if (derivedKeyToken == null)
				{
					return false;
				}
				token = derivedKeyToken.Parent as SecurityToken;
			}
			if (token is EncryptedKeyToken)
			{
				EncryptedKeyToken encryptedKeyToken = (EncryptedKeyToken)token;
				if (encryptedKeyToken.EncryptedKey != null)
				{
					token = encryptedKeyToken.EncryptedKey.SecurityToken;
				}
			}
			return tokenExpected == token;
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x000292DC File Offset: 0x000282DC
		public bool AreRequirementsSatisfied(SoapFilter filter, SoapEnvelope envelope, Security security, bool requireDerivedKeys, MessageProtectionOrder messageProtectionOrder, bool requireSignatureConfirmation, Type signatureTokenType, Type encryptionTokenType, Type basicAttachedTokenType, SecurityToken tokenFromRequest)
		{
			if (filter == null)
			{
				throw new ArgumentNullException("filter");
			}
			if (envelope == null)
			{
				throw new ArgumentNullException("envelope");
			}
			if (security == null)
			{
				throw new ArgumentNullException("security");
			}
			if (signatureTokenType == null)
			{
				throw new ArgumentNullException("signatureTokenType");
			}
			if (encryptionTokenType == null)
			{
				throw new ArgumentNullException("encryptionTokenType");
			}
			SecurityToken securityToken = null;
			SecurityToken securityToken2 = null;
			bool flag;
			if (requireSignatureConfirmation && !security.IncludeSignatureConfirmation)
			{
				filter.Trace(SR.GetString("SignatureConfirmationCheckFailed"));
				flag = false;
			}
			else
			{
				if (requireSignatureConfirmation && tokenFromRequest != null)
				{
					bool flag2 = false;
					foreach (object obj in security.Elements)
					{
						ISecurityElement securityElement = (ISecurityElement)obj;
						MessageSignature messageSignature = securityElement as MessageSignature;
						if (messageSignature != null && (messageSignature.SignatureOptions & SignatureOptions.IncludeSignatureConfirmation) == SignatureOptions.IncludeSignatureConfirmation && Utility.GetRootToken(messageSignature.SigningToken) == Utility.GetRootToken(tokenFromRequest))
						{
							flag2 = true;
							break;
						}
					}
					if (!flag2)
					{
						filter.Trace(SR.GetString("SignatureConfirmationCheckFailed"));
						return false;
					}
				}
				EncryptedData encryptedData;
				flag = this.AreEncryptionRequirementsSatisfied(filter, security, requireDerivedKeys, encryptionTokenType, basicAttachedTokenType, out securityToken, out encryptedData);
				if (flag)
				{
					MessageSignature messageSignature2;
					flag = this.AreSignatureRequirementsSatisfied(filter, envelope, security, requireDerivedKeys, messageProtectionOrder, signatureTokenType, encryptionTokenType, basicAttachedTokenType, out securityToken2, out messageSignature2);
					if (flag)
					{
						flag = this.IsProtectionOrderSatisfied(messageProtectionOrder, security, messageSignature2, encryptedData);
						if (!flag)
						{
							filter.Trace(SR.GetString("ProtectionOrderCheckFailed"));
						}
					}
					if (flag)
					{
						flag = this.IsTimestampRequirementSatisfied(security);
						if (!flag)
						{
							filter.Trace(SR.GetString("TimestampCheckFailed"));
						}
					}
					if (flag && tokenFromRequest != null && securityToken2 != null)
					{
						flag = Utility.GetRootToken(securityToken2) == tokenFromRequest;
						if (!flag)
						{
							filter.Trace(SR.GetString("SignatureTokenCheckFailed"));
						}
					}
					if (flag && tokenFromRequest != null && securityToken != null)
					{
						flag = Utility.GetRootToken(securityToken) == tokenFromRequest;
						if (!flag)
						{
							filter.Trace(SR.GetString("EncryptionTokenCheckFailed"));
						}
					}
					if (flag && requireDerivedKeys && securityToken != null && securityToken2 != null)
					{
						flag = securityToken2 != securityToken;
						if (!flag)
						{
							filter.Trace(SR.GetString("DerivedKeyTokenCheckFailed"));
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x000294F0 File Offset: 0x000284F0
		private bool IsTimestampRequirementSatisfied(Security security)
		{
			bool flag = true;
			if ((this.signatureOptions & SignatureOptions.IncludeTimestamp) != SignatureOptions.IncludeNone)
			{
				flag = security.Timestamp.TargetElement != null;
			}
			return flag;
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x00029520 File Offset: 0x00028520
		private bool IsProtectionOrderSatisfied(MessageProtectionOrder messageProtectionOrder, Security security, MessageSignature signature, EncryptedData encryption)
		{
			bool flag = false;
			if (signature == null || encryption == null)
			{
				flag = true;
			}
			else
			{
				foreach (object obj in security.Elements)
				{
					ISecurityElement securityElement = (ISecurityElement)obj;
					if (object.ReferenceEquals(securityElement, signature))
					{
						flag = messageProtectionOrder == MessageProtectionOrder.EncryptBeforeSign;
						break;
					}
					if (object.ReferenceEquals(securityElement, encryption))
					{
						flag = messageProtectionOrder != MessageProtectionOrder.EncryptBeforeSign;
						break;
					}
				}
			}
			return flag;
		}

		// Token: 0x04000699 RID: 1689
		private SignatureOptions signatureOptions;

		// Token: 0x0400069A RID: 1690
		private Collection<XmlQualifiedName> customSignedHeaders;

		// Token: 0x0400069B RID: 1691
		private bool encryptBody;
	}
}
