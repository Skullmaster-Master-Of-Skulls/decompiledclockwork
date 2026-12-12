using System;
using System.Collections;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Xml;

namespace System.Security.Cryptography.Xml
{
	/// <summary>Represents the abstract base class from which all <see langword="&lt;Transform&gt;" /> elements that can be used in an XML digital signature derive.</summary>
	// Token: 0x02000056 RID: 86
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public abstract class Transform
	{
		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000323 RID: 803 RVA: 0x0000F4B5 File Offset: 0x0000D6B5
		// (set) Token: 0x06000324 RID: 804 RVA: 0x0000F4BD File Offset: 0x0000D6BD
		internal string BaseURI
		{
			get
			{
				return this.m_baseUri;
			}
			set
			{
				this.m_baseUri = value;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000325 RID: 805 RVA: 0x0000F4C6 File Offset: 0x0000D6C6
		// (set) Token: 0x06000326 RID: 806 RVA: 0x0000F4CE File Offset: 0x0000D6CE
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

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000327 RID: 807 RVA: 0x0000F4D7 File Offset: 0x0000D6D7
		// (set) Token: 0x06000328 RID: 808 RVA: 0x0000F4DF File Offset: 0x0000D6DF
		internal Reference Reference
		{
			get
			{
				return this.m_reference;
			}
			set
			{
				this.m_reference = value;
			}
		}

		/// <summary>Gets or sets the Uniform Resource Identifier (URI) that identifies the algorithm performed by the current transform.</summary>
		/// <returns>The URI that identifies the algorithm performed by the current <see cref="T:System.Security.Cryptography.Xml.Transform" /> object.</returns>
		// Token: 0x170000AA RID: 170
		// (get) Token: 0x0600032A RID: 810 RVA: 0x0000F4E8 File Offset: 0x0000D6E8
		// (set) Token: 0x0600032B RID: 811 RVA: 0x0000F4F0 File Offset: 0x0000D6F0
		public string Algorithm
		{
			get
			{
				return this.m_algorithm;
			}
			set
			{
				this.m_algorithm = value;
			}
		}

		/// <summary>Sets the current <see cref="T:System.Xml.XmlResolver" /> object.</summary>
		/// <returns>The current <see cref="T:System.Xml.XmlResolver" /> object. This property defaults to an <see cref="T:System.Xml.XmlSecureResolver" /> object.</returns>
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600032D RID: 813 RVA: 0x0000F509 File Offset: 0x0000D709
		// (set) Token: 0x0600032C RID: 812 RVA: 0x0000F4F9 File Offset: 0x0000D6F9
		[ComVisible(false)]
		public XmlResolver Resolver
		{
			internal get
			{
				return this.m_xmlResolver;
			}
			set
			{
				this.m_xmlResolver = value;
				this.m_bResolverSet = true;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600032E RID: 814 RVA: 0x0000F511 File Offset: 0x0000D711
		internal bool ResolverSet
		{
			get
			{
				return this.m_bResolverSet;
			}
		}

		/// <summary>When overridden in a derived class, gets an array of types that are valid inputs to the <see cref="M:System.Security.Cryptography.Xml.Transform.LoadInput(System.Object)" /> method of the current <see cref="T:System.Security.Cryptography.Xml.Transform" /> object.</summary>
		/// <returns>An array of valid input types for the current <see cref="T:System.Security.Cryptography.Xml.Transform" /> object; you can pass only objects of one of these types to the <see cref="M:System.Security.Cryptography.Xml.Transform.LoadInput(System.Object)" /> method of the current <see cref="T:System.Security.Cryptography.Xml.Transform" /> object.</returns>
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600032F RID: 815
		public abstract Type[] InputTypes { get; }

		/// <summary>When overridden in a derived class, gets an array of types that are possible outputs from the <see cref="M:System.Security.Cryptography.Xml.Transform.GetOutput" /> methods of the current <see cref="T:System.Security.Cryptography.Xml.Transform" /> object.</summary>
		/// <returns>An array of valid output types for the current <see cref="T:System.Security.Cryptography.Xml.Transform" /> object; only objects of one of these types are returned from the <see cref="M:System.Security.Cryptography.Xml.Transform.GetOutput" /> methods of the current <see cref="T:System.Security.Cryptography.Xml.Transform" /> object.</returns>
		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000330 RID: 816
		public abstract Type[] OutputTypes { get; }

		// Token: 0x06000331 RID: 817 RVA: 0x0000F51C File Offset: 0x0000D71C
		internal bool AcceptsType(Type inputType)
		{
			if (this.InputTypes != null)
			{
				for (int i = 0; i < this.InputTypes.Length; i++)
				{
					if (inputType == this.InputTypes[i] || inputType.IsSubclassOf(this.InputTypes[i]))
					{
						return true;
					}
				}
			}
			return false;
		}

		/// <summary>Returns the XML representation of the current <see cref="T:System.Security.Cryptography.Xml.Transform" /> object.</summary>
		/// <returns>The XML representation of the current <see cref="T:System.Security.Cryptography.Xml.Transform" /> object.</returns>
		// Token: 0x06000332 RID: 818 RVA: 0x0000F568 File Offset: 0x0000D768
		public XmlElement GetXml()
		{
			return this.GetXml(new XmlDocument
			{
				PreserveWhitespace = true
			});
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0000F589 File Offset: 0x0000D789
		internal XmlElement GetXml(XmlDocument document)
		{
			return this.GetXml(document, "Transform");
		}

		// Token: 0x06000334 RID: 820 RVA: 0x0000F598 File Offset: 0x0000D798
		internal XmlElement GetXml(XmlDocument document, string name)
		{
			XmlElement xmlElement = document.CreateElement(name, "http://www.w3.org/2000/09/xmldsig#");
			if (!string.IsNullOrEmpty(this.Algorithm))
			{
				xmlElement.SetAttribute("Algorithm", this.Algorithm);
			}
			XmlNodeList innerXml = this.GetInnerXml();
			if (innerXml != null)
			{
				foreach (object obj in innerXml)
				{
					XmlNode xmlNode = (XmlNode)obj;
					xmlElement.AppendChild(document.ImportNode(xmlNode, true));
				}
			}
			return xmlElement;
		}

		/// <summary>When overridden in a derived class, parses the specified <see cref="T:System.Xml.XmlNodeList" /> object as transform-specific content of a <see langword="&lt;Transform&gt;" /> element and configures the internal state of the current <see cref="T:System.Security.Cryptography.Xml.Transform" /> object to match the <see langword="&lt;Transform&gt;" /> element.</summary>
		/// <param name="nodeList">An <see cref="T:System.Xml.XmlNodeList" /> object that specifies transform-specific content for the current <see cref="T:System.Security.Cryptography.Xml.Transform" /> object.</param>
		// Token: 0x06000335 RID: 821
		public abstract void LoadInnerXml(XmlNodeList nodeList);

		/// <summary>When overridden in a derived class, returns an XML representation of the parameters of the <see cref="T:System.Security.Cryptography.Xml.Transform" /> object that are suitable to be included as subelements of an XMLDSIG <see langword="&lt;Transform&gt;" /> element.</summary>
		/// <returns>A list of the XML nodes that represent the transform-specific content needed to describe the current <see cref="T:System.Security.Cryptography.Xml.Transform" /> object in an XMLDSIG <see langword="&lt;Transform&gt;" /> element.</returns>
		// Token: 0x06000336 RID: 822
		protected abstract XmlNodeList GetInnerXml();

		/// <summary>When overridden in a derived class, loads the specified input into the current <see cref="T:System.Security.Cryptography.Xml.Transform" /> object.</summary>
		/// <param name="obj">The input to load into the current <see cref="T:System.Security.Cryptography.Xml.Transform" /> object.</param>
		// Token: 0x06000337 RID: 823
		public abstract void LoadInput(object obj);

		/// <summary>When overridden in a derived class, returns the output of the current <see cref="T:System.Security.Cryptography.Xml.Transform" /> object.</summary>
		/// <returns>The output of the current <see cref="T:System.Security.Cryptography.Xml.Transform" /> object.</returns>
		// Token: 0x06000338 RID: 824
		public abstract object GetOutput();

		/// <summary>When overridden in a derived class, returns the output of the current <see cref="T:System.Security.Cryptography.Xml.Transform" /> object of the specified type.</summary>
		/// <param name="type">The type of the output to return. This must be one of the types in the <see cref="P:System.Security.Cryptography.Xml.Transform.OutputTypes" /> property.</param>
		/// <returns>The output of the current <see cref="T:System.Security.Cryptography.Xml.Transform" /> object as an object of the specified type.</returns>
		// Token: 0x06000339 RID: 825
		public abstract object GetOutput(Type type);

		/// <summary>When overridden in a derived class, returns the digest associated with a <see cref="T:System.Security.Cryptography.Xml.Transform" /> object.</summary>
		/// <param name="hash">The <see cref="T:System.Security.Cryptography.HashAlgorithm" /> object used to create a digest.</param>
		/// <returns>The digest associated with a <see cref="T:System.Security.Cryptography.Xml.Transform" /> object.</returns>
		// Token: 0x0600033A RID: 826 RVA: 0x0000F630 File Offset: 0x0000D830
		[ComVisible(false)]
		public virtual byte[] GetDigestedOutput(HashAlgorithm hash)
		{
			return hash.ComputeHash((Stream)this.GetOutput(typeof(Stream)));
		}

		/// <summary>Gets or sets an <see cref="T:System.Xml.XmlElement" /> object that represents the document context under which the current <see cref="T:System.Security.Cryptography.Xml.Transform" /> object is running.</summary>
		/// <returns>An <see cref="T:System.Xml.XmlElement" /> object that represents the document context under which the current <see cref="T:System.Security.Cryptography.Xml.Transform" /> object is running.</returns>
		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600033B RID: 827 RVA: 0x0000F650 File Offset: 0x0000D850
		// (set) Token: 0x0600033C RID: 828 RVA: 0x0000F690 File Offset: 0x0000D890
		[ComVisible(false)]
		public XmlElement Context
		{
			get
			{
				if (this.m_context != null)
				{
					return this.m_context;
				}
				Reference reference = this.Reference;
				SignedXml signedXml = ((reference == null) ? this.SignedXml : reference.SignedXml);
				if (signedXml == null)
				{
					return null;
				}
				return signedXml.m_context;
			}
			set
			{
				this.m_context = value;
			}
		}

		/// <summary>Gets or sets a <see cref="T:System.Collections.Hashtable" /> object that contains the namespaces that are propagated into the signature.</summary>
		/// <returns>A <see cref="T:System.Collections.Hashtable" /> object that contains the namespaces that are propagated into the signature.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="P:System.Security.Cryptography.Xml.Transform.PropagatedNamespaces" /> property was set to <see langword="null" />.</exception>
		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600033D RID: 829 RVA: 0x0000F69C File Offset: 0x0000D89C
		[ComVisible(false)]
		public Hashtable PropagatedNamespaces
		{
			get
			{
				if (this.m_propagatedNamespaces != null)
				{
					return this.m_propagatedNamespaces;
				}
				Reference reference = this.Reference;
				SignedXml signedXml = ((reference == null) ? this.SignedXml : reference.SignedXml);
				if (reference != null && (reference.ReferenceTargetType != ReferenceTargetType.UriReference || reference.Uri == null || reference.Uri.Length == 0 || reference.Uri[0] != '#'))
				{
					this.m_propagatedNamespaces = new Hashtable(0);
					return this.m_propagatedNamespaces;
				}
				CanonicalXmlNodeList canonicalXmlNodeList = null;
				if (reference != null)
				{
					canonicalXmlNodeList = reference.m_namespaces;
				}
				else if (signedXml.m_context != null)
				{
					canonicalXmlNodeList = Utils.GetPropagatedAttributes(signedXml.m_context);
				}
				if (canonicalXmlNodeList == null)
				{
					this.m_propagatedNamespaces = new Hashtable(0);
					return this.m_propagatedNamespaces;
				}
				this.m_propagatedNamespaces = new Hashtable(canonicalXmlNodeList.Count);
				foreach (object obj in canonicalXmlNodeList)
				{
					XmlNode xmlNode = (XmlNode)obj;
					string text = ((xmlNode.Prefix.Length > 0) ? (xmlNode.Prefix + ":" + xmlNode.LocalName) : xmlNode.LocalName);
					if (!this.m_propagatedNamespaces.Contains(text))
					{
						this.m_propagatedNamespaces.Add(text, xmlNode.Value);
					}
				}
				return this.m_propagatedNamespaces;
			}
		}

		// Token: 0x04000451 RID: 1105
		private string m_algorithm;

		// Token: 0x04000452 RID: 1106
		private string m_baseUri;

		// Token: 0x04000453 RID: 1107
		internal XmlResolver m_xmlResolver;

		// Token: 0x04000454 RID: 1108
		private bool m_bResolverSet;

		// Token: 0x04000455 RID: 1109
		private SignedXml m_signedXml;

		// Token: 0x04000456 RID: 1110
		private Reference m_reference;

		// Token: 0x04000457 RID: 1111
		private Hashtable m_propagatedNamespaces;

		// Token: 0x04000458 RID: 1112
		private XmlElement m_context;
	}
}
