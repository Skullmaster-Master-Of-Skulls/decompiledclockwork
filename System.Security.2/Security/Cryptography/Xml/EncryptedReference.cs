using System;
using System.Security.Permissions;
using System.Xml;

namespace System.Security.Cryptography.Xml
{
	/// <summary>Represents the abstract base class used in XML encryption from which the <see cref="T:System.Security.Cryptography.Xml.CipherReference" />, <see cref="T:System.Security.Cryptography.Xml.KeyReference" />, and <see cref="T:System.Security.Cryptography.Xml.DataReference" /> classes derive.</summary>
	// Token: 0x02000038 RID: 56
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public abstract class EncryptedReference
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.Xml.EncryptedReference" /> class.</summary>
		// Token: 0x0600018D RID: 397 RVA: 0x00007A0C File Offset: 0x00005C0C
		protected EncryptedReference()
			: this(string.Empty, new TransformChain())
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.Xml.EncryptedReference" /> class using the specified Uniform Resource Identifier (URI).</summary>
		/// <param name="uri">The Uniform Resource Identifier (URI) that points to the data to encrypt.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="uri" /> parameter is <see langword="null" />.</exception>
		// Token: 0x0600018E RID: 398 RVA: 0x00007A1E File Offset: 0x00005C1E
		protected EncryptedReference(string uri)
			: this(uri, new TransformChain())
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.Xml.EncryptedReference" /> class using the specified Uniform Resource Identifier (URI) and transform chain.</summary>
		/// <param name="uri">The Uniform Resource Identifier (URI) that points to the data to encrypt.</param>
		/// <param name="transformChain">A <see cref="T:System.Security.Cryptography.Xml.TransformChain" /> object that describes transforms to be done on the data to encrypt.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="uri" /> parameter is <see langword="null" />.</exception>
		// Token: 0x0600018F RID: 399 RVA: 0x00007A2C File Offset: 0x00005C2C
		protected EncryptedReference(string uri, TransformChain transformChain)
		{
			this.TransformChain = transformChain;
			this.Uri = uri;
			this.m_cachedXml = null;
		}

		/// <summary>Gets or sets the Uniform Resource Identifier (URI) of an <see cref="T:System.Security.Cryptography.Xml.EncryptedReference" /> object.</summary>
		/// <returns>The Uniform Resource Identifier (URI) of the <see cref="T:System.Security.Cryptography.Xml.EncryptedReference" /> object.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="P:System.Security.Cryptography.Xml.EncryptedReference.Uri" /> property was set to <see langword="null" />.</exception>
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000190 RID: 400 RVA: 0x00007A49 File Offset: 0x00005C49
		// (set) Token: 0x06000191 RID: 401 RVA: 0x00007A51 File Offset: 0x00005C51
		public string Uri
		{
			get
			{
				return this.m_uri;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException(SecurityResources.GetResourceString("Cryptography_Xml_UriRequired"));
				}
				this.m_uri = value;
				this.m_cachedXml = null;
			}
		}

		/// <summary>Gets or sets the transform chain of an <see cref="T:System.Security.Cryptography.Xml.EncryptedReference" /> object.</summary>
		/// <returns>A <see cref="T:System.Security.Cryptography.Xml.TransformChain" /> object that describes transforms used on the encrypted data.</returns>
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000192 RID: 402 RVA: 0x00007A74 File Offset: 0x00005C74
		// (set) Token: 0x06000193 RID: 403 RVA: 0x00007A8F File Offset: 0x00005C8F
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
			set
			{
				this.m_transformChain = value;
				this.m_cachedXml = null;
			}
		}

		/// <summary>Adds a <see cref="T:System.Security.Cryptography.Xml.Transform" /> object to the current transform chain of an <see cref="T:System.Security.Cryptography.Xml.EncryptedReference" /> object.</summary>
		/// <param name="transform">A <see cref="T:System.Security.Cryptography.Xml.Transform" /> object to add to the transform chain.</param>
		// Token: 0x06000194 RID: 404 RVA: 0x00007A9F File Offset: 0x00005C9F
		public void AddTransform(Transform transform)
		{
			this.TransformChain.Add(transform);
		}

		/// <summary>Gets or sets a reference type.</summary>
		/// <returns>The reference type of the encrypted data.</returns>
		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000195 RID: 405 RVA: 0x00007AAD File Offset: 0x00005CAD
		// (set) Token: 0x06000196 RID: 406 RVA: 0x00007AB5 File Offset: 0x00005CB5
		protected string ReferenceType
		{
			get
			{
				return this.m_referenceType;
			}
			set
			{
				this.m_referenceType = value;
				this.m_cachedXml = null;
			}
		}

		/// <summary>Gets a value that indicates whether the cache is valid.</summary>
		/// <returns>
		///   <see langword="true" /> if the cache is valid; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000197 RID: 407 RVA: 0x00007AC5 File Offset: 0x00005CC5
		protected internal bool CacheValid
		{
			get
			{
				return this.m_cachedXml != null;
			}
		}

		/// <summary>Returns the XML representation of an <see cref="T:System.Security.Cryptography.Xml.EncryptedReference" /> object.</summary>
		/// <returns>An <see cref="T:System.Xml.XmlElement" /> object that represents the values of the <see langword="&lt;EncryptedReference&gt;" /> element in XML encryption.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The <see cref="P:System.Security.Cryptography.Xml.EncryptedReference.ReferenceType" /> property is <see langword="null" />.</exception>
		// Token: 0x06000198 RID: 408 RVA: 0x00007AD0 File Offset: 0x00005CD0
		public virtual XmlElement GetXml()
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

		// Token: 0x06000199 RID: 409 RVA: 0x00007B00 File Offset: 0x00005D00
		internal XmlElement GetXml(XmlDocument document)
		{
			if (this.ReferenceType == null)
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_ReferenceTypeRequired"));
			}
			XmlElement xmlElement = document.CreateElement(this.ReferenceType, "http://www.w3.org/2001/04/xmlenc#");
			if (!string.IsNullOrEmpty(this.m_uri))
			{
				xmlElement.SetAttribute("URI", this.m_uri);
			}
			if (this.TransformChain.Count > 0)
			{
				xmlElement.AppendChild(this.TransformChain.GetXml(document, "http://www.w3.org/2000/09/xmldsig#"));
			}
			return xmlElement;
		}

		/// <summary>Loads an XML element into an <see cref="T:System.Security.Cryptography.Xml.EncryptedReference" /> object.</summary>
		/// <param name="value">An <see cref="T:System.Xml.XmlElement" /> object that represents an XML element.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="value" /> parameter is <see langword="null" />.</exception>
		// Token: 0x0600019A RID: 410 RVA: 0x00007B7C File Offset: 0x00005D7C
		public virtual void LoadXml(XmlElement value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.ReferenceType = value.LocalName;
			this.Uri = Utils.GetAttribute(value, "URI", "http://www.w3.org/2001/04/xmlenc#");
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(value.OwnerDocument.NameTable);
			xmlNamespaceManager.AddNamespace("ds", "http://www.w3.org/2000/09/xmldsig#");
			XmlNode xmlNode = value.SelectSingleNode("ds:Transforms", xmlNamespaceManager);
			if (xmlNode != null)
			{
				this.TransformChain.LoadXml(xmlNode as XmlElement);
			}
			this.m_cachedXml = value;
		}

		// Token: 0x040003B1 RID: 945
		private string m_uri;

		// Token: 0x040003B2 RID: 946
		private string m_referenceType;

		// Token: 0x040003B3 RID: 947
		private TransformChain m_transformChain;

		// Token: 0x040003B4 RID: 948
		internal XmlElement m_cachedXml;
	}
}
