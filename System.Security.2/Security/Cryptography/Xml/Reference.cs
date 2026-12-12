using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Xml;

namespace System.Security.Cryptography.Xml
{
	/// <summary>Represents the <see langword="&lt;reference&gt;" /> element of an XML signature.</summary>
	// Token: 0x0200004F RID: 79
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public class Reference
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.Xml.Reference" /> class with default properties.</summary>
		// Token: 0x06000276 RID: 630 RVA: 0x0000AE01 File Offset: 0x00009001
		public Reference()
		{
			this.m_transformChain = new TransformChain();
			this.m_refTarget = null;
			this.m_refTargetType = ReferenceTargetType.UriReference;
			this.m_cachedXml = null;
			this.m_digestMethod = SignedXml.XmlDsigDigestDefault;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.Xml.Reference" /> class with a hash value of the specified <see cref="T:System.IO.Stream" />.</summary>
		/// <param name="stream">The <see cref="T:System.IO.Stream" /> with which to initialize the new instance of <see cref="T:System.Security.Cryptography.Xml.Reference" />.</param>
		// Token: 0x06000277 RID: 631 RVA: 0x0000AE34 File Offset: 0x00009034
		public Reference(Stream stream)
		{
			this.m_transformChain = new TransformChain();
			this.m_refTarget = stream;
			this.m_refTargetType = ReferenceTargetType.Stream;
			this.m_cachedXml = null;
			this.m_digestMethod = SignedXml.XmlDsigDigestDefault;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.Xml.Reference" /> class with the specified <see cref="T:System.Uri" />.</summary>
		/// <param name="uri">The <see cref="T:System.Uri" /> with which to initialize the new instance of <see cref="T:System.Security.Cryptography.Xml.Reference" />.</param>
		// Token: 0x06000278 RID: 632 RVA: 0x0000AE67 File Offset: 0x00009067
		public Reference(string uri)
		{
			this.m_transformChain = new TransformChain();
			this.m_refTarget = uri;
			this.m_uri = uri;
			this.m_refTargetType = ReferenceTargetType.UriReference;
			this.m_cachedXml = null;
			this.m_digestMethod = SignedXml.XmlDsigDigestDefault;
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000AEA1 File Offset: 0x000090A1
		internal Reference(XmlElement element)
		{
			this.m_transformChain = new TransformChain();
			this.m_refTarget = element;
			this.m_refTargetType = ReferenceTargetType.XmlElement;
			this.m_cachedXml = null;
			this.m_digestMethod = SignedXml.XmlDsigDigestDefault;
		}

		/// <summary>Gets or sets the ID of the current <see cref="T:System.Security.Cryptography.Xml.Reference" />.</summary>
		/// <returns>The ID of the current <see cref="T:System.Security.Cryptography.Xml.Reference" />. The default is <see langword="null" />.</returns>
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600027A RID: 634 RVA: 0x0000AED4 File Offset: 0x000090D4
		// (set) Token: 0x0600027B RID: 635 RVA: 0x0000AEDC File Offset: 0x000090DC
		public string Id
		{
			get
			{
				return this.m_id;
			}
			set
			{
				this.m_id = value;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Uri" /> of the current <see cref="T:System.Security.Cryptography.Xml.Reference" />.</summary>
		/// <returns>The <see cref="T:System.Uri" /> of the current <see cref="T:System.Security.Cryptography.Xml.Reference" />.</returns>
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600027C RID: 636 RVA: 0x0000AEE5 File Offset: 0x000090E5
		// (set) Token: 0x0600027D RID: 637 RVA: 0x0000AEED File Offset: 0x000090ED
		public string Uri
		{
			get
			{
				return this.m_uri;
			}
			set
			{
				this.m_uri = value;
				this.m_cachedXml = null;
			}
		}

		/// <summary>Gets or sets the type of the object being signed.</summary>
		/// <returns>The type of the object being signed.</returns>
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600027E RID: 638 RVA: 0x0000AEFD File Offset: 0x000090FD
		// (set) Token: 0x0600027F RID: 639 RVA: 0x0000AF05 File Offset: 0x00009105
		public string Type
		{
			get
			{
				return this.m_type;
			}
			set
			{
				this.m_type = value;
				this.m_cachedXml = null;
			}
		}

		/// <summary>Gets or sets the digest method Uniform Resource Identifier (URI) of the current <see cref="T:System.Security.Cryptography.Xml.Reference" />.</summary>
		/// <returns>The digest method URI of the current <see cref="T:System.Security.Cryptography.Xml.Reference" />. The default value is "http://www.w3.org/2000/09/xmldsig#sha1".</returns>
		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000280 RID: 640 RVA: 0x0000AF15 File Offset: 0x00009115
		// (set) Token: 0x06000281 RID: 641 RVA: 0x0000AF1D File Offset: 0x0000911D
		public string DigestMethod
		{
			get
			{
				return this.m_digestMethod;
			}
			set
			{
				this.m_digestMethod = value;
				this.m_cachedXml = null;
			}
		}

		/// <summary>Gets or sets the digest value of the current <see cref="T:System.Security.Cryptography.Xml.Reference" />.</summary>
		/// <returns>The digest value of the current <see cref="T:System.Security.Cryptography.Xml.Reference" />.</returns>
		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000282 RID: 642 RVA: 0x0000AF2D File Offset: 0x0000912D
		// (set) Token: 0x06000283 RID: 643 RVA: 0x0000AF35 File Offset: 0x00009135
		public byte[] DigestValue
		{
			get
			{
				return this.m_digestValue;
			}
			set
			{
				this.m_digestValue = value;
				this.m_cachedXml = null;
			}
		}

		/// <summary>Gets the transform chain of the current <see cref="T:System.Security.Cryptography.Xml.Reference" />.</summary>
		/// <returns>The transform chain of the current <see cref="T:System.Security.Cryptography.Xml.Reference" />.</returns>
		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000284 RID: 644 RVA: 0x0000AF45 File Offset: 0x00009145
		// (set) Token: 0x06000285 RID: 645 RVA: 0x0000AF60 File Offset: 0x00009160
		public TransformChain TransformChain
		{
			get
			{
				if (this.m_transformChain == null)
				{
					this.m_transformChain = new TransformChain();
				}
				return this.m_transformChain;
			}
			[ComVisible(false)]
			set
			{
				this.m_transformChain = value;
				this.m_cachedXml = null;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000286 RID: 646 RVA: 0x0000AF70 File Offset: 0x00009170
		internal bool CacheValid
		{
			get
			{
				return this.m_cachedXml != null;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000287 RID: 647 RVA: 0x0000AF7B File Offset: 0x0000917B
		// (set) Token: 0x06000288 RID: 648 RVA: 0x0000AF83 File Offset: 0x00009183
		internal SignedXml SignedXml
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

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000289 RID: 649 RVA: 0x0000AF8C File Offset: 0x0000918C
		internal ReferenceTargetType ReferenceTargetType
		{
			get
			{
				return this.m_refTargetType;
			}
		}

		/// <summary>Returns the XML representation of the <see cref="T:System.Security.Cryptography.Xml.Reference" />.</summary>
		/// <returns>The XML representation of the <see cref="T:System.Security.Cryptography.Xml.Reference" />.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The <see cref="P:System.Security.Cryptography.Xml.Reference.DigestMethod" /> property is <see langword="null" />.  
		///  -or-  
		///  The <see cref="P:System.Security.Cryptography.Xml.Reference.DigestValue" /> property is <see langword="null" />.</exception>
		// Token: 0x0600028A RID: 650 RVA: 0x0000AF94 File Offset: 0x00009194
		public XmlElement GetXml()
		{
			if (this.CacheValid)
			{
				return this.m_cachedXml;
			}
			return this.GetXml(new XmlDocument
			{
				PreserveWhitespace = true
			});
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0000AFC4 File Offset: 0x000091C4
		internal XmlElement GetXml(XmlDocument document)
		{
			XmlElement xmlElement = document.CreateElement("Reference", "http://www.w3.org/2000/09/xmldsig#");
			if (!string.IsNullOrEmpty(this.m_id))
			{
				xmlElement.SetAttribute("Id", this.m_id);
			}
			if (this.m_uri != null)
			{
				xmlElement.SetAttribute("URI", this.m_uri);
			}
			if (!string.IsNullOrEmpty(this.m_type))
			{
				xmlElement.SetAttribute("Type", this.m_type);
			}
			if (this.TransformChain.Count != 0)
			{
				xmlElement.AppendChild(this.TransformChain.GetXml(document, "http://www.w3.org/2000/09/xmldsig#"));
			}
			if (string.IsNullOrEmpty(this.m_digestMethod))
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_DigestMethodRequired"));
			}
			XmlElement xmlElement2 = document.CreateElement("DigestMethod", "http://www.w3.org/2000/09/xmldsig#");
			xmlElement2.SetAttribute("Algorithm", this.m_digestMethod);
			xmlElement.AppendChild(xmlElement2);
			if (this.DigestValue == null)
			{
				if (this.m_hashAlgorithm.Hash == null)
				{
					throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_DigestValueRequired"));
				}
				this.DigestValue = this.m_hashAlgorithm.Hash;
			}
			XmlElement xmlElement3 = document.CreateElement("DigestValue", "http://www.w3.org/2000/09/xmldsig#");
			xmlElement3.AppendChild(document.CreateTextNode(Convert.ToBase64String(this.m_digestValue)));
			xmlElement.AppendChild(xmlElement3);
			return xmlElement;
		}

		/// <summary>Loads a <see cref="T:System.Security.Cryptography.Xml.Reference" /> state from an XML element.</summary>
		/// <param name="value">The XML element from which to load the <see cref="T:System.Security.Cryptography.Xml.Reference" /> state.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="value" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The <paramref name="value" /> parameter does not contain any transforms.  
		///  -or-  
		///  The <paramref name="value" /> parameter contains an unknown transform.</exception>
		// Token: 0x0600028C RID: 652 RVA: 0x0000B10C File Offset: 0x0000930C
		public void LoadXml(XmlElement value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.m_id = Utils.GetAttribute(value, "Id", "http://www.w3.org/2000/09/xmldsig#");
			this.m_uri = Utils.GetAttribute(value, "URI", "http://www.w3.org/2000/09/xmldsig#");
			this.m_type = Utils.GetAttribute(value, "Type", "http://www.w3.org/2000/09/xmldsig#");
			if (!Utils.VerifyAttributes(value, new string[] { "Id", "URI", "Type" }))
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_InvalidElement"), "Reference");
			}
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(value.OwnerDocument.NameTable);
			xmlNamespaceManager.AddNamespace("ds", "http://www.w3.org/2000/09/xmldsig#");
			bool flag = false;
			this.TransformChain = new TransformChain();
			XmlNodeList xmlNodeList = value.SelectNodes("ds:Transforms", xmlNamespaceManager);
			if (xmlNodeList != null && xmlNodeList.Count != 0)
			{
				if (!Utils.GetAllowAdditionalSignatureNodes() && xmlNodeList.Count > 1)
				{
					throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_InvalidElement"), "Reference/Transforms");
				}
				flag = true;
				XmlElement xmlElement = xmlNodeList[0] as XmlElement;
				if (!Utils.VerifyAttributes(xmlElement, null))
				{
					throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_InvalidElement"), "Reference/Transforms");
				}
				XmlNodeList xmlNodeList2 = xmlElement.SelectNodes("ds:Transform", xmlNamespaceManager);
				if (xmlNodeList2 != null)
				{
					if (!Utils.GetAllowAdditionalSignatureNodes() && xmlNodeList2.Count != xmlElement.SelectNodes("*").Count)
					{
						throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_InvalidElement"), "Reference/Transforms");
					}
					if ((long)xmlNodeList2.Count > Utils.GetMaxTransformsPerReference())
					{
						throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_InvalidElement"), "Reference/Transforms");
					}
					foreach (object obj in xmlNodeList2)
					{
						XmlNode xmlNode = (XmlNode)obj;
						XmlElement xmlElement2 = xmlNode as XmlElement;
						string attribute = Utils.GetAttribute(xmlElement2, "Algorithm", "http://www.w3.org/2000/09/xmldsig#");
						if ((attribute == null && !Utils.GetSkipSignatureAttributeEnforcement()) || !Utils.VerifyAttributes(xmlElement2, "Algorithm"))
						{
							throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_UnknownTransform"));
						}
						Transform transform = Utils.CreateFromName<Transform>(attribute);
						if (transform == null)
						{
							throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_UnknownTransform"));
						}
						this.AddTransform(transform);
						transform.LoadInnerXml(xmlElement2.ChildNodes);
						if (transform is XmlDsigEnvelopedSignatureTransform)
						{
							XmlNode xmlNode2 = xmlElement2.SelectSingleNode("ancestor::ds:Signature[1]", xmlNamespaceManager);
							XmlNodeList xmlNodeList3 = xmlElement2.SelectNodes("//ds:Signature", xmlNamespaceManager);
							if (xmlNodeList3 != null)
							{
								int num = 0;
								foreach (object obj2 in xmlNodeList3)
								{
									XmlNode xmlNode3 = (XmlNode)obj2;
									num++;
									if (xmlNode3 == xmlNode2)
									{
										((XmlDsigEnvelopedSignatureTransform)transform).SignaturePosition = num;
										break;
									}
								}
							}
						}
					}
				}
			}
			XmlNodeList xmlNodeList4 = value.SelectNodes("ds:DigestMethod", xmlNamespaceManager);
			if (xmlNodeList4 == null || xmlNodeList4.Count == 0 || (!Utils.GetAllowAdditionalSignatureNodes() && xmlNodeList4.Count > 1))
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_InvalidElement"), "Reference/DigestMethod");
			}
			XmlElement xmlElement3 = xmlNodeList4[0] as XmlElement;
			this.m_digestMethod = Utils.GetAttribute(xmlElement3, "Algorithm", "http://www.w3.org/2000/09/xmldsig#");
			if ((this.m_digestMethod == null && !Utils.GetSkipSignatureAttributeEnforcement()) || !Utils.VerifyAttributes(xmlElement3, "Algorithm"))
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_InvalidElement"), "Reference/DigestMethod");
			}
			XmlNodeList xmlNodeList5 = value.SelectNodes("ds:DigestValue", xmlNamespaceManager);
			if (xmlNodeList5 == null || xmlNodeList5.Count == 0 || (!Utils.GetAllowAdditionalSignatureNodes() && xmlNodeList5.Count > 1))
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_InvalidElement"), "Reference/DigestValue");
			}
			XmlElement xmlElement4 = xmlNodeList5[0] as XmlElement;
			this.m_digestValue = Convert.FromBase64String(Utils.DiscardWhiteSpaces(xmlElement4.InnerText));
			if (!Utils.VerifyAttributes(xmlElement4, null))
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_InvalidElement"), "Reference/DigestValue");
			}
			int num2 = (flag ? 3 : 2);
			if (!Utils.GetAllowAdditionalSignatureNodes() && value.SelectNodes("*").Count != num2)
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_InvalidElement"), "Reference");
			}
			this.m_cachedXml = value;
		}

		/// <summary>Adds a <see cref="T:System.Security.Cryptography.Xml.Transform" /> object to the list of transforms to be performed on the data before passing it to the digest algorithm.</summary>
		/// <param name="transform">The transform to be added to the list of transforms.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="transform" /> parameter is <see langword="null" />.</exception>
		// Token: 0x0600028D RID: 653 RVA: 0x0000B57C File Offset: 0x0000977C
		public void AddTransform(Transform transform)
		{
			if (transform == null)
			{
				throw new ArgumentNullException("transform");
			}
			transform.Reference = this;
			this.TransformChain.Add(transform);
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000B59F File Offset: 0x0000979F
		internal void UpdateHashValue(XmlDocument document, CanonicalXmlNodeList refList)
		{
			this.DigestValue = this.CalculateHashValue(document, refList);
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000B5B0 File Offset: 0x000097B0
		internal byte[] CalculateHashValue(XmlDocument document, CanonicalXmlNodeList refList)
		{
			this.m_hashAlgorithm = Utils.CreateFromName<HashAlgorithm>(this.m_digestMethod);
			if (this.m_hashAlgorithm == null)
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_CreateHashAlgorithmFailed"));
			}
			string text = ((document == null) ? (Environment.CurrentDirectory + "\\") : document.BaseURI);
			Stream stream = null;
			WebResponse webResponse = null;
			Stream stream2 = null;
			XmlResolver xmlResolver = null;
			byte[] array = null;
			try
			{
				switch (this.m_refTargetType)
				{
				case ReferenceTargetType.Stream:
					xmlResolver = (this.SignedXml.ResolverSet ? this.SignedXml.m_xmlResolver : new XmlSecureResolver(new XmlUrlResolver(), text));
					stream = this.TransformChain.TransformToOctetStream((Stream)this.m_refTarget, xmlResolver, text);
					goto IL_049B;
				case ReferenceTargetType.XmlElement:
					xmlResolver = (this.SignedXml.ResolverSet ? this.SignedXml.m_xmlResolver : new XmlSecureResolver(new XmlUrlResolver(), text));
					stream = this.TransformChain.TransformToOctetStream(Utils.PreProcessElementInput((XmlElement)this.m_refTarget, xmlResolver, text), xmlResolver, text);
					goto IL_049B;
				case ReferenceTargetType.UriReference:
					if (this.m_uri == null)
					{
						xmlResolver = (this.SignedXml.ResolverSet ? this.SignedXml.m_xmlResolver : new XmlSecureResolver(new XmlUrlResolver(), text));
						stream = this.TransformChain.TransformToOctetStream(null, xmlResolver, text);
						goto IL_049B;
					}
					if (this.m_uri.Length == 0)
					{
						if (document == null)
						{
							throw new CryptographicException(string.Format(CultureInfo.CurrentCulture, SecurityResources.GetResourceString("Cryptography_Xml_SelfReferenceRequiresContext"), new object[] { this.m_uri }));
						}
						xmlResolver = (this.SignedXml.ResolverSet ? this.SignedXml.m_xmlResolver : new XmlSecureResolver(new XmlUrlResolver(), text));
						XmlDocument xmlDocument = Utils.DiscardComments(Utils.PreProcessDocumentInput(document, xmlResolver, text));
						stream = this.TransformChain.TransformToOctetStream(xmlDocument, xmlResolver, text);
						goto IL_049B;
					}
					else if (this.m_uri[0] == '#')
					{
						bool flag = true;
						string idFromLocalUri = Utils.GetIdFromLocalUri(this.m_uri, out flag);
						if (idFromLocalUri == "xpointer(/)")
						{
							if (document == null)
							{
								throw new CryptographicException(string.Format(CultureInfo.CurrentCulture, SecurityResources.GetResourceString("Cryptography_Xml_SelfReferenceRequiresContext"), new object[] { this.m_uri }));
							}
							xmlResolver = (this.SignedXml.ResolverSet ? this.SignedXml.m_xmlResolver : new XmlSecureResolver(new XmlUrlResolver(), text));
							stream = this.TransformChain.TransformToOctetStream(Utils.PreProcessDocumentInput(document, xmlResolver, text), xmlResolver, text);
							goto IL_049B;
						}
						else
						{
							XmlElement xmlElement = this.SignedXml.GetIdElement(document, idFromLocalUri);
							if (xmlElement != null)
							{
								this.m_namespaces = Utils.GetPropagatedAttributes(xmlElement.ParentNode as XmlElement);
							}
							if (xmlElement == null && refList != null)
							{
								foreach (object obj in refList)
								{
									XmlNode xmlNode = (XmlNode)obj;
									XmlElement xmlElement2 = xmlNode as XmlElement;
									if (xmlElement2 != null && Utils.HasAttribute(xmlElement2, "Id", "http://www.w3.org/2000/09/xmldsig#") && Utils.GetAttribute(xmlElement2, "Id", "http://www.w3.org/2000/09/xmldsig#").Equals(idFromLocalUri))
									{
										xmlElement = xmlElement2;
										if (this.m_signedXml.m_context != null)
										{
											this.m_namespaces = Utils.GetPropagatedAttributes(this.m_signedXml.m_context);
											break;
										}
										break;
									}
								}
							}
							if (xmlElement == null)
							{
								throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_InvalidReference"));
							}
							XmlDocument xmlDocument2 = Utils.PreProcessElementInput(xmlElement, xmlResolver, text);
							Utils.AddNamespaces(xmlDocument2.DocumentElement, this.m_namespaces);
							xmlResolver = (this.SignedXml.ResolverSet ? this.SignedXml.m_xmlResolver : new XmlSecureResolver(new XmlUrlResolver(), text));
							if (flag)
							{
								XmlDocument xmlDocument3 = Utils.DiscardComments(xmlDocument2);
								stream = this.TransformChain.TransformToOctetStream(xmlDocument3, xmlResolver, text);
								goto IL_049B;
							}
							stream = this.TransformChain.TransformToOctetStream(xmlDocument2, xmlResolver, text);
							goto IL_049B;
						}
					}
					else
					{
						if (!Utils.AllowDetachedSignature())
						{
							throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_UriNotResolved"), this.m_uri);
						}
						Uri uri = new Uri(this.m_uri, UriKind.RelativeOrAbsolute);
						if (!uri.IsAbsoluteUri)
						{
							uri = new Uri(new Uri(text), uri);
						}
						WebRequest webRequest = WebRequest.Create(uri);
						if (webRequest != null)
						{
							webResponse = webRequest.GetResponse();
							if (webResponse != null)
							{
								stream2 = webResponse.GetResponseStream();
								if (stream2 != null)
								{
									xmlResolver = (this.SignedXml.ResolverSet ? this.SignedXml.m_xmlResolver : new XmlSecureResolver(new XmlUrlResolver(), text));
									stream = this.TransformChain.TransformToOctetStream(stream2, xmlResolver, this.m_uri);
									goto IL_049B;
								}
							}
						}
					}
					break;
				}
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_UriNotResolved"), this.m_uri);
				IL_049B:
				stream = SignedXmlDebugLog.LogReferenceData(this, stream);
				array = this.m_hashAlgorithm.ComputeHash(stream);
			}
			finally
			{
				if (stream != null)
				{
					stream.Close();
				}
				if (webResponse != null)
				{
					webResponse.Close();
				}
				if (stream2 != null)
				{
					stream2.Close();
				}
			}
			return array;
		}

		// Token: 0x040003FA RID: 1018
		private string m_id;

		// Token: 0x040003FB RID: 1019
		private string m_uri;

		// Token: 0x040003FC RID: 1020
		private string m_type;

		// Token: 0x040003FD RID: 1021
		private TransformChain m_transformChain;

		// Token: 0x040003FE RID: 1022
		private string m_digestMethod;

		// Token: 0x040003FF RID: 1023
		private byte[] m_digestValue;

		// Token: 0x04000400 RID: 1024
		private HashAlgorithm m_hashAlgorithm;

		// Token: 0x04000401 RID: 1025
		private object m_refTarget;

		// Token: 0x04000402 RID: 1026
		private ReferenceTargetType m_refTargetType;

		// Token: 0x04000403 RID: 1027
		private XmlElement m_cachedXml;

		// Token: 0x04000404 RID: 1028
		private SignedXml m_signedXml;

		// Token: 0x04000405 RID: 1029
		internal CanonicalXmlNodeList m_namespaces;
	}
}
