using System;
using System.Collections;
using System.Globalization;
using System.Xml;
using Microsoft.Web.Services3.Configuration;
using Microsoft.Web.Services3.Security.Configuration;
using Microsoft.Web.Services3.Security.Tokens;
using Microsoft.Web.Services3.Security.Utility;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000196 RID: 406
	public class Security : WSESoapHeader
	{
		// Token: 0x06000CBC RID: 3260 RVA: 0x00038900 File Offset: 0x00037900
		internal Security()
		{
			base.MustUnderstand = true;
			this._elements.Container = this;
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x00038934 File Offset: 0x00037934
		internal Security(string actor)
		{
			if (actor == null || actor.Length == 0)
			{
				throw new ArgumentNullException("actor");
			}
			base.Actor = actor;
			base.MustUnderstand = true;
			this._elements.Container = this;
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x0003898D File Offset: 0x0003798D
		internal Security(XmlElement element)
		{
			this._elements.Container = this;
			this.LoadXml(element);
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x000389C0 File Offset: 0x000379C0
		internal Security Clone()
		{
			Security security = new Security();
			security.Actor = base.Actor;
			security.MustUnderstand = base.MustUnderstand;
			foreach (object obj in this._tokens)
			{
				SecurityToken securityToken = (SecurityToken)obj;
				security.Tokens.Add(securityToken);
			}
			foreach (object obj2 in this._elements)
			{
				ISecurityElement securityElement = (ISecurityElement)obj2;
				security.Elements.Add(securityElement);
			}
			if (this._timestamp != null)
			{
				security._timestamp = this._timestamp.Clone();
			}
			if (this._requestSecurity != null)
			{
				security._requestSecurity = this._requestSecurity;
			}
			return security;
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x00038AC4 File Offset: 0x00037AC4
		private ArrayList ComputeSerializationPlan()
		{
			DependancyTable dependancyTable = new DependancyTable();
			DependancyTableItem dependancyTableItem = null;
			if (this._timestamp != null)
			{
				dependancyTableItem = dependancyTable.Add(this._timestamp);
			}
			ArrayList arrayList = null;
			if (this.IncludeSignatureConfirmation)
			{
				foreach (object obj in this.SignatureConfirmationCollection)
				{
					SignatureConfirmation signatureConfirmation = (SignatureConfirmation)obj;
					if (arrayList == null)
					{
						arrayList = new ArrayList();
					}
					arrayList.Add(dependancyTable.Add(signatureConfirmation));
				}
			}
			foreach (object obj2 in this.Tokens)
			{
				SecurityToken securityToken = (SecurityToken)obj2;
				DependancyTableItem dependancyTableItem2 = dependancyTable.Add(securityToken);
				if (securityToken is DerivedKeyToken)
				{
					DerivedKeyToken derivedKeyToken = securityToken as DerivedKeyToken;
					if (this.Tokens.Contains(derivedKeyToken.Parent as SecurityToken))
					{
						if (dependancyTable[derivedKeyToken.Parent] == null)
						{
							throw new ApplicationException(SR.GetString("WSE506"));
						}
						dependancyTableItem2.DependancyList.Add(dependancyTable[derivedKeyToken.Parent]);
					}
				}
				else if (securityToken is EncryptedKeyToken)
				{
					EncryptedKeyToken encryptedKeyToken = securityToken as EncryptedKeyToken;
					if (this.Tokens.Contains(encryptedKeyToken.EncryptedKey.SecurityToken))
					{
						if (dependancyTable[encryptedKeyToken.EncryptedKey.SecurityToken] == null)
						{
							throw new ApplicationException(SR.GetString("WSE507"));
						}
						dependancyTableItem2.DependancyList.Add(dependancyTable[encryptedKeyToken.EncryptedKey.SecurityToken]);
					}
				}
			}
			int num = this.Elements.Count;
			EncryptedData encryptedData = null;
			DependancyTableItem dependancyTableItem3 = null;
			while (--num > -1)
			{
				DependancyTableItem dependancyTableItem4 = dependancyTable.Add(this.Elements[num]);
				if (dependancyTableItem3 != null)
				{
					if (dependancyTableItem4.Value is EncryptedData && this.IsRLInsideEncryptedKeyToken(dependancyTableItem4.Value as EncryptedData))
					{
						dependancyTable[((EncryptedData)dependancyTableItem4.Value).SecurityToken].DependancyList.Add(dependancyTableItem3);
					}
					else
					{
						dependancyTableItem4.DependancyList.Add(dependancyTableItem3);
					}
				}
				if (this.Elements[num] is EncryptedData)
				{
					encryptedData = this.Elements[num] as EncryptedData;
					if (this.Tokens.Contains(encryptedData.SecurityToken) && !this.IsRLInsideEncryptedKeyToken(encryptedData))
					{
						dependancyTableItem4.DependancyList.Add(dependancyTable[encryptedData.SecurityToken]);
					}
					using (IEnumerator enumerator3 = encryptedData.EncryptionReferences.GetEnumerator())
					{
						while (enumerator3.MoveNext())
						{
							object obj3 = enumerator3.Current;
							EncryptionReference encryptionReference = (EncryptionReference)obj3;
							if (encryptionReference != null)
							{
								if (this.Tokens[encryptionReference.Reference] != null)
								{
									if (this.IsRLInsideEncryptedKeyToken(encryptedData))
									{
										dependancyTable[this.Tokens[encryptionReference.Reference]].DependancyList.Add(dependancyTable[((EncryptedData)dependancyTableItem4.Value).SecurityToken]);
									}
									else
									{
										dependancyTable[this.Tokens[encryptionReference.Reference]].DependancyList.Add(dependancyTableItem4);
									}
								}
								string text = encryptionReference.Reference;
								if (text.StartsWith("#", StringComparison.Ordinal))
								{
									text = text.Substring(1);
								}
								if (dependancyTableItem != null && text == this._timestamp.Id)
								{
									if (this.IsRLInsideEncryptedKeyToken(encryptedData))
									{
										dependancyTableItem.DependancyList.Add(dependancyTable[((EncryptedData)dependancyTableItem4.Value).SecurityToken]);
									}
									else
									{
										dependancyTableItem.DependancyList.Add(dependancyTableItem4);
									}
								}
								if (arrayList != null)
								{
									foreach (object obj4 in arrayList)
									{
										DependancyTableItem dependancyTableItem5 = (DependancyTableItem)obj4;
										SignatureConfirmation signatureConfirmation2 = dependancyTableItem5.Value as SignatureConfirmation;
										if (text == signatureConfirmation2.Id)
										{
											if (this.IsRLInsideEncryptedKeyToken(encryptedData))
											{
												dependancyTableItem5.DependancyList.Add(dependancyTable[((EncryptedData)dependancyTableItem4.Value).SecurityToken]);
											}
											else
											{
												dependancyTableItem5.DependancyList.Add(dependancyTableItem4);
											}
										}
									}
								}
							}
						}
						goto IL_0546;
					}
					goto IL_046A;
				}
				goto IL_046A;
				IL_0546:
				dependancyTableItem3 = dependancyTableItem4;
				continue;
				IL_046A:
				if (!(this.Elements[num] is MessageSignature))
				{
					goto IL_0546;
				}
				MessageSignature messageSignature = this.Elements[num] as MessageSignature;
				if (this.Tokens.Contains(messageSignature.SigningToken))
				{
					dependancyTableItem4.DependancyList.Add(dependancyTable[messageSignature.SigningToken]);
				}
				if (dependancyTableItem != null && (messageSignature.SignatureOptions & SignatureOptions.IncludeTimestamp) == SignatureOptions.IncludeTimestamp)
				{
					dependancyTableItem4.DependancyList.Add(dependancyTableItem);
				}
				if (arrayList != null && (messageSignature.SignatureOptions & SignatureOptions.IncludeSignatureConfirmation) == SignatureOptions.IncludeSignatureConfirmation)
				{
					foreach (object obj5 in arrayList)
					{
						DependancyTableItem dependancyTableItem6 = (DependancyTableItem)obj5;
						dependancyTableItem4.DependancyList.Add(dependancyTableItem6);
					}
					goto IL_0546;
				}
				goto IL_0546;
			}
			return dependancyTable.GetOrderedList();
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x000390AC File Offset: 0x000380AC
		private bool IsRLInsideEncryptedKeyToken(EncryptedData ed)
		{
			return ed.SecurityToken is EncryptedKeyToken && this._tokens.Contains(ed.SecurityToken) && ed.ReferenceListInsideEKT;
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x000390D6 File Offset: 0x000380D6
		public void Clear()
		{
			this._elements.Clear();
			this._tokens.Clear();
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x000390F0 File Offset: 0x000380F0
		private void ConfirmSignature(Security requestSecurity, SignatureConfirmationCollection signatureConfirmationCollection)
		{
			if (signatureConfirmationCollection.Count > 0)
			{
				int num = 0;
				foreach (object obj in requestSecurity.Elements)
				{
					ISecurityElement securityElement = (ISecurityElement)obj;
					MessageSignature messageSignature = securityElement as MessageSignature;
					if (messageSignature != null)
					{
						num++;
						if (!signatureConfirmationCollection.ContainsSignatureValue(messageSignature.SignatureValue))
						{
							throw new SecurityFault("The signature or decryption was invalid", SecurityFault.FailedCheckCode, new Exception(SR.GetString("WSE581", new object[] { Convert.ToBase64String(messageSignature.SignatureValue) })));
						}
					}
				}
				if (num > 0 && num != signatureConfirmationCollection.Count)
				{
					throw new SecurityFault("The signature or decryption was invalid", SecurityFault.FailedCheckCode, new Exception(SR.GetString("WSE582", new object[] { num, signatureConfirmationCollection.Count })));
				}
				if (num == 0 && (signatureConfirmationCollection.Count != 1 || signatureConfirmationCollection[0].SignatureValue != null))
				{
					throw new SecurityFault("The signature or decryption was invalid", SecurityFault.FailedCheckCode, new Exception(SR.GetString("WSE583")));
				}
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000CC4 RID: 3268 RVA: 0x00039234 File Offset: 0x00038234
		public SecurityElementCollection Elements
		{
			get
			{
				return this._elements;
			}
		}

		// Token: 0x06000CC5 RID: 3269 RVA: 0x0003923C File Offset: 0x0003823C
		public void SerializeXml(SoapEnvelope document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wsse", "Security", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd");
			base.GetAttributeXml(document, xmlElement);
			if (this._timestamp == null && !document.Context.IsIntermediary)
			{
				this._timestamp = new Timestamp();
			}
			if (xmlElement.ChildNodes.Count == 0 && this._timestamp == null && this.Elements.Count == 0 && this.Tokens.Count == 0 && (!this.IncludeSignatureConfirmation || this.SignatureConfirmationCollection.Count == 0))
			{
				return;
			}
			document.CreateHeader().AppendChild(xmlElement);
			if (this._tokens.Count != 0 || this._elements.Count != 0 || this._timestamp != null || (this.IncludeSignatureConfirmation && this.SignatureConfirmationCollection.Count > 0))
			{
				this.MutateTokens();
				ArrayList arrayList = this.ComputeSerializationPlan();
				Stack stack = new Stack(arrayList.Count);
				XmlNode xmlNode = null;
				ArrayList arrayList2 = new ArrayList();
				ArrayList arrayList3 = new ArrayList();
				int count = arrayList.Count;
				for (int i = 0; i < count; i++)
				{
					IXmlElement xmlElement2 = arrayList[i] as IXmlElement;
					if (xmlElement2 is SecurityToken || xmlElement2 is Timestamp || xmlElement2 is SignatureConfirmation)
					{
						xmlNode = xmlElement2.GetXml(document);
						xmlElement.AppendChild(xmlNode);
						if (xmlElement2 is EncryptedKeyToken)
						{
							((EncryptedKeyToken)xmlElement2).EncryptedKey.ReferenceList.Clear();
							arrayList2.Add(xmlElement2);
							arrayList3.Add(xmlNode);
						}
					}
					else
					{
						if (xmlElement2 is EncryptedData)
						{
							((EncryptedData)xmlElement2).ReferenceList.Clear();
						}
						stack.Push(xmlNode);
					}
				}
				int num = count;
				while (--num > -1)
				{
					IXmlElement xmlElement3 = arrayList[num] as IXmlElement;
					if (xmlElement3 is MessageSignature)
					{
						int num2 = num;
						while (num2 > 0 && arrayList[num2 - 1] is MessageSignature)
						{
							num2--;
						}
						xmlNode = null;
						for (int j = num2; j <= num; j++)
						{
							if (xmlNode == null)
							{
								xmlNode = stack.Pop() as XmlNode;
							}
							else
							{
								stack.Pop();
							}
							MessageSignature messageSignature = (MessageSignature)arrayList[j];
							messageSignature.Document = document;
							messageSignature.OwnerElement = xmlElement;
							messageSignature.ComputeSignature();
							XmlElement xml = messageSignature.GetXml(document);
							xmlElement.InsertAfter(xml, xmlNode);
							xmlNode = xml;
						}
						num = num2;
					}
					else if (xmlElement3 is EncryptedData)
					{
						xmlNode = null;
						if (stack.Count > 0)
						{
							xmlNode = stack.Pop() as XmlNode;
						}
						EncryptedData encryptedData = xmlElement3 as EncryptedData;
						encryptedData.Encrypt(document);
						if (!this.IsRLInsideEncryptedKeyToken(encryptedData))
						{
							if (encryptedData.EncryptedKey != null)
							{
								xmlElement.InsertAfter(encryptedData.EncryptedKey.GetXml(document), xmlNode);
							}
							else
							{
								xmlElement.InsertAfter(encryptedData.ReferenceList.GetXml(document), xmlNode);
							}
						}
					}
				}
				for (int k = 0; k < arrayList2.Count; k++)
				{
					EncryptedKeyToken encryptedKeyToken = arrayList2[k] as EncryptedKeyToken;
					if (encryptedKeyToken.EncryptedKey.ReferenceList.Count > 0)
					{
						XmlNode xmlNode2 = arrayList3[k] as XmlNode;
						xmlNode2.AppendChild(encryptedKeyToken.EncryptedKey.ReferenceList.GetXml(document));
					}
				}
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000CC6 RID: 3270 RVA: 0x00039594 File Offset: 0x00038594
		internal bool IncludeSignatureConfirmation
		{
			get
			{
				foreach (object obj in this.Elements)
				{
					ISecurityElement securityElement = (ISecurityElement)obj;
					MessageSignature messageSignature = securityElement as MessageSignature;
					if (messageSignature != null && (messageSignature.SignatureOptions & SignatureOptions.IncludeSignatureConfirmation) == SignatureOptions.IncludeSignatureConfirmation)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x06000CC7 RID: 3271 RVA: 0x00039610 File Offset: 0x00038610
		private void LoadToken(XmlElement element, SecurityConfiguration configuration, ref int tokenCount)
		{
			if (configuration.MaxTokens != -1 && ++tokenCount > configuration.MaxTokens)
			{
				throw new SecurityFault("The security token could not be authenticated or authorized", SecurityFault.FailedAuthenticationCode, new Exception(SR.GetString("WSE574", new object[] { "maxTokens" })));
			}
			SecurityToken tokenFromXml = SecurityTokenManager.GetTokenFromXml(element);
			bool flag = false;
			try
			{
				flag = tokenFromXml.IsCurrent;
			}
			catch (Exception ex)
			{
				throw new SecurityFault("An invalid security token was provided", SecurityFault.InvalidSecurityTokenCode, ex);
			}
			if (!flag)
			{
				throw new SecurityFault("An invalid security token was provided", SecurityFault.InvalidSecurityTokenCode, new Exception(SR.GetString("WSE511", new object[] { tokenFromXml.Id })));
			}
			this._tokens.Add(tokenFromXml);
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x000396E0 File Offset: 0x000386E0
		public void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "Security" || element.NamespaceURI != "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "Security", element.LocalName, element.NamespaceURI }));
			}
			XmlDocument ownerDocument = element.OwnerDocument;
			base.LoadAttributeXml(element);
			this._timestamp = null;
			this._elements.Clear();
			this._tokens.Clear();
			Hashtable hashtable = this.RetrieveEncryptedDataNodes(ownerDocument);
			XmlElement xmlElement = null;
			SecurityConfiguration securityConfiguration = WebServicesConfiguration.SecurityConfiguration;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			this.SignatureConfirmationCollection.Clear();
			int i = 0;
			int count = element.ChildNodes.Count;
			while (i < count)
			{
				XmlElement xmlElement2 = element.ChildNodes[i] as XmlElement;
				if (xmlElement2 != null)
				{
					if (xmlElement2.NamespaceURI == "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd")
					{
						this.LoadToken(xmlElement2, securityConfiguration, ref num);
					}
					else if (xmlElement2.NamespaceURI == "http://www.w3.org/2001/04/xmlenc#")
					{
						string localName;
						if ((localName = xmlElement2.LocalName) != null && (localName == "ReferenceList" || localName == "EncryptedKey"))
						{
							EncryptedKey encryptedKey = null;
							EncryptedData encryptedData = null;
							ReferenceList referenceList;
							if (xmlElement2.LocalName == "EncryptedKey")
							{
								encryptedKey = new EncryptedKey(xmlElement2);
								referenceList = encryptedKey.ReferenceList;
								encryptedKey.Decrypt();
								this.LoadToken(xmlElement2, securityConfiguration, ref num);
							}
							else
							{
								referenceList = new ReferenceList(xmlElement2);
							}
							using (IEnumerator enumerator = referenceList.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									object obj = enumerator.Current;
									string text = (string)obj;
									if (securityConfiguration.MaxEncryptedItems != -1 && ++num3 > securityConfiguration.MaxEncryptedItems)
									{
										throw new SecurityFault("The signature or decryption was invalid", SecurityFault.FailedCheckCode, new Exception(SR.GetString("WSE574", new object[] { "maxEncryptedItems" })));
									}
									XmlElement xmlElement3 = hashtable[text] as XmlElement;
									if (xmlElement3 == null)
									{
										throw new SecurityFormatException(SR.GetString("WSE526"));
									}
									if (encryptedData == null)
									{
										if (encryptedKey != null)
										{
											encryptedData = new EncryptedData(xmlElement3, encryptedKey);
										}
										else
										{
											encryptedData = new EncryptedData(xmlElement3);
										}
										encryptedData.Decrypt();
										this.RetrieveEncryptedDataNodes(encryptedData.TargetElement, hashtable);
										this._elements.Add(encryptedData);
									}
									else
									{
										encryptedData.LoadXml(xmlElement3);
										XmlElement xmlElement4 = encryptedData.Decrypt(xmlElement3);
										this.RetrieveEncryptedDataNodes(xmlElement4, hashtable);
									}
								}
								goto IL_046C;
							}
						}
						this.LoadToken(xmlElement2, securityConfiguration, ref num);
					}
					else if (xmlElement2.NamespaceURI == "http://www.w3.org/2000/09/xmldsig#")
					{
						string localName2;
						if ((localName2 = xmlElement2.LocalName) != null && localName2 == "Signature")
						{
							MessageSignature messageSignature = new MessageSignature(ownerDocument);
							messageSignature.LoadXml(xmlElement2);
							num2 += messageSignature.SignedInfo.References.Count;
							if (securityConfiguration.MaxSignedItems != -1 && num2 > securityConfiguration.MaxSignedItems)
							{
								throw new SecurityFault("The signature or decryption was invalid", SecurityFault.FailedCheckCode, new Exception(SR.GetString("WSE574", new object[] { "maxSignedItems" })));
							}
							this._elements.Add(messageSignature);
							if (!messageSignature.CheckSignature())
							{
								throw new SecurityFault("The signature or decryption was invalid", SecurityFault.FailedCheckCode);
							}
						}
						else
						{
							this.LoadToken(xmlElement2, securityConfiguration, ref num);
						}
					}
					else if (xmlElement2.NamespaceURI == "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd")
					{
						string localName3;
						if ((localName3 = xmlElement2.LocalName) != null && localName3 == "Timestamp")
						{
							if (this._timestamp != null)
							{
								throw new SecurityFormatException(SR.GetString("WSE001", new object[] { "Security", "Timestamp" }));
							}
							xmlElement = xmlElement2;
							this._timestamp = new Timestamp(xmlElement);
						}
						else
						{
							this.LoadToken(xmlElement2, securityConfiguration, ref num);
						}
					}
					else if (xmlElement2.NamespaceURI == "http://docs.oasis-open.org/wss/oasis-wss-wssecurity-secext-1.1.xsd")
					{
						string localName4;
						if ((localName4 = xmlElement2.LocalName) != null && localName4 == "SignatureConfirmation")
						{
							SignatureConfirmation signatureConfirmation = new SignatureConfirmation(xmlElement2);
							this.SignatureConfirmationCollection.Add(signatureConfirmation);
						}
						else
						{
							this.LoadToken(xmlElement2, securityConfiguration, ref num);
						}
					}
					else
					{
						this.LoadToken(xmlElement2, securityConfiguration, ref num);
					}
				}
				IL_046C:
				i++;
			}
			if (this.RequestSecurity != null)
			{
				this.ConfirmSignature(this.RequestSecurity, this.SignatureConfirmationCollection);
			}
			else if (this.SignatureConfirmationCollection.Count > 0)
			{
				throw new SecurityFault("The signature or decryption was invalid", SecurityFault.FailedCheckCode, new Exception(SR.GetString("WSE586")));
			}
			if (xmlElement != null)
			{
				this.SetTimestampSignatureOptions(xmlElement);
			}
			if (this.SignatureConfirmationCollection.Count > 0)
			{
				this.SetSignatureConfirmationOptions(this.SignatureConfirmationCollection);
			}
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x00039BE8 File Offset: 0x00038BE8
		private void MutateTokens()
		{
			foreach (object obj in this._tokens)
			{
				SecurityToken securityToken = (SecurityToken)obj;
				IMutableSecurityToken mutableSecurityToken = securityToken as IMutableSecurityToken;
				if (mutableSecurityToken != null)
				{
					mutableSecurityToken.Mutate();
				}
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000CCA RID: 3274 RVA: 0x00039C4C File Offset: 0x00038C4C
		// (set) Token: 0x06000CCB RID: 3275 RVA: 0x00039C54 File Offset: 0x00038C54
		public Security RequestSecurity
		{
			get
			{
				return this._requestSecurity;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("RequestSecurity");
				}
				this._requestSecurity = value;
				this._signatureConfirmationCollection = new SignatureConfirmationCollection(this._requestSecurity);
			}
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x00039C7C File Offset: 0x00038C7C
		private Hashtable RetrieveEncryptedDataNodes(XmlDocument message)
		{
			Hashtable hashtable = new Hashtable();
			this.RetrieveEncryptedDataNodes(message.DocumentElement, hashtable);
			return hashtable;
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x00039CA0 File Offset: 0x00038CA0
		private void RetrieveEncryptedDataNodes(XmlElement element, Hashtable table)
		{
			if (string.Compare(element.LocalName, "EncryptedData", StringComparison.Ordinal) == 0 && string.Compare(element.NamespaceURI, "http://www.w3.org/2001/04/xmlenc#", StringComparison.Ordinal) == 0)
			{
				string attribute = element.GetAttribute("Id");
				if (attribute.Length != 0)
				{
					table.Add(attribute, element);
					return;
				}
			}
			else
			{
				for (XmlNode xmlNode = element.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
				{
					if (xmlNode is XmlElement)
					{
						this.RetrieveEncryptedDataNodes(xmlNode as XmlElement, table);
					}
				}
			}
		}

		// Token: 0x06000CCE RID: 3278 RVA: 0x00039D18 File Offset: 0x00038D18
		private void SetTimestampSignatureOptions(XmlElement timestampElement)
		{
			foreach (object obj in this.Elements)
			{
				ISecurityElement securityElement = (ISecurityElement)obj;
				if (securityElement is MessageSignature)
				{
					MessageSignature messageSignature = securityElement as MessageSignature;
					foreach (object obj2 in messageSignature.SignedInfo.References)
					{
						SignatureReference signatureReference = (SignatureReference)obj2;
						if (signatureReference.TargetElement == timestampElement)
						{
							messageSignature.SignatureOptions |= SignatureOptions.IncludeTimestamp;
							break;
						}
					}
				}
			}
		}

		// Token: 0x06000CCF RID: 3279 RVA: 0x00039DEC File Offset: 0x00038DEC
		private void SetSignatureConfirmationOptions(SignatureConfirmationCollection list)
		{
			foreach (object obj in list)
			{
				SignatureConfirmation signatureConfirmation = (SignatureConfirmation)obj;
				bool flag = false;
				foreach (object obj2 in this.Elements)
				{
					ISecurityElement securityElement = (ISecurityElement)obj2;
					if (securityElement is MessageSignature)
					{
						MessageSignature messageSignature = securityElement as MessageSignature;
						foreach (object obj3 in messageSignature.SignedInfo.References)
						{
							SignatureReference signatureReference = (SignatureReference)obj3;
							string text = signatureReference.Uri;
							if (text.StartsWith("#", StringComparison.Ordinal))
							{
								text = text.Substring(1);
							}
							if (text == signatureConfirmation.Id)
							{
								messageSignature.SignatureOptions |= SignatureOptions.IncludeSignatureConfirmation;
								flag = true;
								break;
							}
						}
					}
				}
				if (!flag)
				{
					throw new SecurityFault("The signature or decryption was invalid", SecurityFault.FailedCheckCode, new Exception(SR.GetString("WSE584")));
				}
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000CD0 RID: 3280 RVA: 0x00039F84 File Offset: 0x00038F84
		public SignatureConfirmationCollection SignatureConfirmationCollection
		{
			get
			{
				if (this._signatureConfirmationCollection == null)
				{
					this._signatureConfirmationCollection = new SignatureConfirmationCollection();
				}
				return this._signatureConfirmationCollection;
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000CD1 RID: 3281 RVA: 0x00039F9F File Offset: 0x00038F9F
		public SecurityTokenCollection Tokens
		{
			get
			{
				return this._tokens;
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000CD2 RID: 3282 RVA: 0x00039FA7 File Offset: 0x00038FA7
		public Timestamp Timestamp
		{
			get
			{
				if (this._timestamp == null)
				{
					this._timestamp = new Timestamp();
				}
				return this._timestamp;
			}
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x00039FC4 File Offset: 0x00038FC4
		internal static void AddEnvelopeNamespaceDeclaration(SoapEnvelope envelope, string prefix, string namespaceUri)
		{
			XmlElement envelope2 = envelope.Envelope;
			envelope2.SetAttribute(string.Format(CultureInfo.InvariantCulture, "xmlns:{0}", new object[] { prefix }), namespaceUri);
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x00039FFC File Offset: 0x00038FFC
		internal void Execute(SoapEnvelope envelope)
		{
			if (!envelope.Context.IsIntermediary || this.Tokens.Count > 0 || this.Elements.Count > 0)
			{
				Security.AddEnvelopeNamespaceDeclaration(envelope, "wsse", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd");
				Security.AddEnvelopeNamespaceDeclaration(envelope, "wsu", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd");
				if (this.Tokens.Count == 0 && this.Elements.Count == 0)
				{
					base.MustUnderstand = false;
				}
				this.SerializeXml(envelope);
			}
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x0003A07C File Offset: 0x0003907C
		private static bool CanProcessHeader(XmlElement header, SoapContext context, string requestedActor)
		{
			if (header == null)
			{
				throw new ArgumentNullException("header");
			}
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			string actorAttribute = SoapHelper.GetActorAttribute(header);
			if (requestedActor != null && requestedActor.Length != 0)
			{
				return requestedActor == actorAttribute;
			}
			if (actorAttribute.Length == 0)
			{
				return !context.IsIntermediary;
			}
			Uri uri = new Uri(actorAttribute);
			return context.Envelope.CurrentSoap.IsActorNext(uri) || uri.Equals(context.Actor);
		}

		// Token: 0x06000CD6 RID: 3286 RVA: 0x0003A100 File Offset: 0x00039100
		internal static Security CreateFrom(SoapEnvelope envelope, string localActor, string serviceActor)
		{
			if (envelope == null)
			{
				throw new ArgumentNullException("envelope");
			}
			if (envelope.Header == null)
			{
				return null;
			}
			Security security = null;
			XmlElement xmlElement = null;
			for (int i = 0; i < envelope.Header.ChildNodes.Count; i++)
			{
				XmlElement xmlElement2 = envelope.Header.ChildNodes[i] as XmlElement;
				if (xmlElement2 != null && xmlElement2.LocalName == "Security" && xmlElement2.NamespaceURI == "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd" && Security.CanProcessHeader(xmlElement2, envelope.Context, localActor))
				{
					if (xmlElement != null)
					{
						throw new SecurityFault("An error was discovered processing the <Security> header", SecurityFault.InvalidSecurityCode);
					}
					xmlElement = xmlElement2;
					try
					{
						RequestSecurity requestSecurity = envelope.Context.OperationState.Get<RequestSecurity>(serviceActor);
						Security security2 = SoapContext.Current.Security;
						try
						{
							SoapContext.Current.Security = null;
							if (requestSecurity != null)
							{
								SoapContext.Current.Security.RequestSecurity = requestSecurity.Security;
							}
							SoapContext.Current.Security.LoadXml(xmlElement);
							security = SoapContext.Current.Security;
						}
						catch
						{
							SoapContext.Current.Security = security2;
							throw;
						}
						security.DidUnderstand = true;
					}
					catch (SecurityFormatException ex)
					{
						throw new SecurityFault("An error was discovered processing the <Security> header", SecurityFault.InvalidSecurityCode, ex);
					}
				}
			}
			if (xmlElement != null)
			{
				envelope.Header.RemoveChild(xmlElement);
			}
			return security;
		}

		// Token: 0x040007C8 RID: 1992
		private SecurityElementCollection _elements = new SecurityElementCollection();

		// Token: 0x040007C9 RID: 1993
		private SecurityTokenCollection _tokens = new SecurityTokenCollection();

		// Token: 0x040007CA RID: 1994
		private Timestamp _timestamp;

		// Token: 0x040007CB RID: 1995
		private Security _requestSecurity;

		// Token: 0x040007CC RID: 1996
		private SignatureConfirmationCollection _signatureConfirmationCollection;
	}
}
