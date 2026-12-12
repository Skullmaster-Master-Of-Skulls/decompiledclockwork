using System;
using System.IO;
using System.Net;
using System.Security;
using System.Security.Permissions;
using System.Security.Policy;
using System.Threading.Tasks;

namespace System.Xml
{
	/// <summary>Helps to secure another implementation of <see cref="T:System.Xml.XmlResolver" /> by wrapping the <see cref="T:System.Xml.XmlResolver" /> object and restricting the resources that the underlying <see cref="T:System.Xml.XmlResolver" /> has access to.</summary>
	// Token: 0x02000098 RID: 152
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class XmlSecureResolver : XmlResolver
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlSecureResolver" /> class with the <see cref="T:System.Xml.XmlResolver" /> and URL provided.</summary>
		/// <param name="resolver">The XML resolver that is wrapped by the <see cref="T:System.Xml.XmlSecureResolver" />.</param>
		/// <param name="securityUrl">The URL used to create the <see cref="T:System.Security.PermissionSet" /> that will be applied to the underlying <see cref="T:System.Xml.XmlResolver" />. The <see cref="T:System.Xml.XmlSecureResolver" /> calls <see cref="M:System.Security.PermissionSet.PermitOnly" /> on the created <see cref="T:System.Security.PermissionSet" /> before calling <see cref="M:System.Xml.XmlSecureResolver.GetEntity(System.Uri,System.String,System.Type)" /> on the underlying <see cref="T:System.Xml.XmlResolver" />.</param>
		// Token: 0x06000559 RID: 1369 RVA: 0x0001401C File Offset: 0x0001221C
		public XmlSecureResolver(XmlResolver resolver, string securityUrl)
			: this(resolver, XmlSecureResolver.CreateEvidenceForUrl(securityUrl))
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlSecureResolver" /> class with the <see cref="T:System.Xml.XmlResolver" /> and <see cref="T:System.Security.Policy.Evidence" /> specified.</summary>
		/// <param name="resolver">The XML resolver that is wrapped by the <see cref="T:System.Xml.XmlSecureResolver" />.</param>
		/// <param name="evidence">The evidence used to create the <see cref="T:System.Security.PermissionSet" /> that will be applied to the underlying <see cref="T:System.Xml.XmlResolver" />. The <see cref="T:System.Xml.XmlSecureResolver" /> calls the <see cref="M:System.Security.PermissionSet.PermitOnly" /> method on the created <see cref="T:System.Security.PermissionSet" /> before calling <see cref="M:System.Xml.XmlSecureResolver.GetEntity(System.Uri,System.String,System.Type)" /> on the underlying <see cref="T:System.Xml.XmlResolver" />.</param>
		// Token: 0x0600055A RID: 1370 RVA: 0x0001402B File Offset: 0x0001222B
		public XmlSecureResolver(XmlResolver resolver, Evidence evidence)
			: this(resolver, SecurityManager.GetStandardSandbox(evidence))
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlSecureResolver" /> class with the <see cref="T:System.Xml.XmlResolver" /> and <see cref="T:System.Security.PermissionSet" /> specified.</summary>
		/// <param name="resolver">The XML resolver that is wrapped by the <see cref="T:System.Xml.XmlSecureResolver" />.</param>
		/// <param name="permissionSet">The permission set to apply to the underlying <see cref="T:System.Xml.XmlResolver" />. The <see cref="T:System.Xml.XmlSecureResolver" /> calls the <see cref="M:System.Security.PermissionSet.PermitOnly" /> method on the permission set before calling the <see cref="M:System.Xml.XmlSecureResolver.GetEntity(System.Uri,System.String,System.Type)" /> method on the underlying XML resolver.</param>
		// Token: 0x0600055B RID: 1371 RVA: 0x0001403A File Offset: 0x0001223A
		public XmlSecureResolver(XmlResolver resolver, PermissionSet permissionSet)
		{
			this.resolver = resolver;
			this.permissionSet = permissionSet;
		}

		/// <summary>Sets credentials used to authenticate web requests.</summary>
		/// <returns>The credentials to be used to authenticate web requests. The <see cref="T:System.Xml.XmlSecureResolver" /> sets the given credentials on the underlying <see cref="T:System.Xml.XmlResolver" />. If this property is not set, the value defaults to <see langword="null" />; that is, the <see cref="T:System.Xml.XmlSecureResolver" /> has no user credentials.</returns>
		// Token: 0x17000109 RID: 265
		// (set) Token: 0x0600055C RID: 1372 RVA: 0x00014050 File Offset: 0x00012250
		public override ICredentials Credentials
		{
			set
			{
				this.resolver.Credentials = value;
			}
		}

		/// <summary>Maps a URI to an object that contains the actual resource. This method temporarily sets the <see cref="T:System.Security.PermissionSet" /> created in the constructor by calling <see cref="M:System.Security.PermissionSet.PermitOnly" /> before calling <see langword="GetEntity" /> on the underlying <see cref="T:System.Xml.XmlResolver" /> to open the resource.</summary>
		/// <param name="absoluteUri">The URI that is returned from <see cref="M:System.Xml.XmlSecureResolver.ResolveUri(System.Uri,System.String)" />.</param>
		/// <param name="role">Currently not used.</param>
		/// <param name="ofObjectToReturn">The type of object to return. The current version only returns <see cref="T:System.IO.Stream" /> objects.</param>
		/// <returns>The stream returned by calling <see langword="GetEntity" /> on the underlying <see cref="T:System.Xml.XmlResolver" />. If a type other than <see cref="T:System.IO.Stream" /> is specified, the method returns <see langword="null" />.</returns>
		/// <exception cref="T:System.Xml.XmlException">
		///         <paramref name="ofObjectToReturn" /> is neither <see langword="null" /> nor a <see cref="T:System.IO.Stream" /> type.</exception>
		/// <exception cref="T:System.UriFormatException">The specified URI is not an absolute URI.</exception>
		/// <exception cref="T:System.NullReferenceException">
		///         <paramref name="absoluteUri" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Exception">There is a runtime error (for example, an interrupted server connection).</exception>
		// Token: 0x0600055D RID: 1373 RVA: 0x0001405E File Offset: 0x0001225E
		public override object GetEntity(Uri absoluteUri, string role, Type ofObjectToReturn)
		{
			this.permissionSet.PermitOnly();
			return this.resolver.GetEntity(absoluteUri, role, ofObjectToReturn);
		}

		/// <summary>Resolves the absolute URI from the base and relative URIs by calling <see langword="ResolveUri" /> on the underlying <see cref="T:System.Xml.XmlResolver" />.</summary>
		/// <param name="baseUri">The base URI used to resolve the relative URI.</param>
		/// <param name="relativeUri">The URI to resolve. The URI can be absolute or relative. If absolute, this value effectively replaces the <paramref name="baseUri" /> value. If relative, it combines with the <paramref name="baseUri" /> to make an absolute URI.</param>
		/// <returns>The absolute URI or <see langword="null" /> if the relative URI cannot be resolved (returned by calling <see langword="ResolveUri" /> on the underlying <see cref="T:System.Xml.XmlResolver" />).</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="relativeUri" /> is <see langword="null" />.</exception>
		// Token: 0x0600055E RID: 1374 RVA: 0x00014079 File Offset: 0x00012279
		public override Uri ResolveUri(Uri baseUri, string relativeUri)
		{
			return this.resolver.ResolveUri(baseUri, relativeUri);
		}

		/// <summary>Creates evidence using the supplied URL.</summary>
		/// <param name="securityUrl">The URL used to create the evidence.</param>
		/// <returns>The evidence generated from the supplied URL as defined by the default policy.</returns>
		// Token: 0x0600055F RID: 1375 RVA: 0x00014088 File Offset: 0x00012288
		public static Evidence CreateEvidenceForUrl(string securityUrl)
		{
			Evidence evidence = new Evidence();
			if (securityUrl != null && securityUrl.Length > 0)
			{
				evidence.AddHostEvidence<Url>(new Url(securityUrl));
				evidence.AddHostEvidence<Zone>(Zone.CreateFromUrl(securityUrl));
				Uri uri = new Uri(securityUrl, UriKind.RelativeOrAbsolute);
				if (uri.IsAbsoluteUri && !uri.IsFile)
				{
					evidence.AddHostEvidence<Site>(Site.CreateFromUrl(securityUrl));
				}
				if (uri.IsAbsoluteUri && uri.IsUnc)
				{
					string directoryName = Path.GetDirectoryName(uri.LocalPath);
					if (directoryName != null && directoryName.Length != 0)
					{
						evidence.AddHostEvidence<XmlSecureResolver.UncDirectory>(new XmlSecureResolver.UncDirectory(directoryName));
					}
				}
			}
			return evidence;
		}

		/// <summary>Asynchronously maps a URI to an object that contains the actual resource.</summary>
		/// <param name="absoluteUri">The URI returned from <see cref="M:System.Xml.XmlSecureResolver.ResolveUri(System.Uri,System.String)" />.</param>
		/// <param name="role">Currently not used.</param>
		/// <param name="ofObjectToReturn">The type of object to return. The current version only returns <see cref="T:System.IO.Stream" /> objects.</param>
		/// <returns>The stream returned by calling <see langword="GetEntity" /> on the underlying <see cref="T:System.Xml.XmlResolver" />. If a type other than <see cref="T:System.IO.Stream" /> is specified, the method returns <see langword="null" />.</returns>
		// Token: 0x06000560 RID: 1376 RVA: 0x00014117 File Offset: 0x00012317
		public override Task<object> GetEntityAsync(Uri absoluteUri, string role, Type ofObjectToReturn)
		{
			this.permissionSet.PermitOnly();
			return this.resolver.GetEntityAsync(absoluteUri, role, ofObjectToReturn);
		}

		// Token: 0x04000245 RID: 581
		private XmlResolver resolver;

		// Token: 0x04000246 RID: 582
		private PermissionSet permissionSet;

		// Token: 0x02000316 RID: 790
		[Serializable]
		private class UncDirectory : EvidenceBase, IIdentityPermissionFactory
		{
			// Token: 0x06002DBE RID: 11710 RVA: 0x000EDDC1 File Offset: 0x000EBFC1
			public UncDirectory(string uncDirectory)
			{
				this.uncDir = uncDirectory;
			}

			// Token: 0x06002DBF RID: 11711 RVA: 0x000EDDD0 File Offset: 0x000EBFD0
			public IPermission CreateIdentityPermission(Evidence evidence)
			{
				return new FileIOPermission(FileIOPermissionAccess.Read, this.uncDir);
			}

			// Token: 0x06002DC0 RID: 11712 RVA: 0x000EDDDE File Offset: 0x000EBFDE
			public override EvidenceBase Clone()
			{
				return new XmlSecureResolver.UncDirectory(this.uncDir);
			}

			// Token: 0x06002DC1 RID: 11713 RVA: 0x000EDDEC File Offset: 0x000EBFEC
			private SecurityElement ToXml()
			{
				SecurityElement securityElement = new SecurityElement("System.Xml.XmlSecureResolver");
				securityElement.AddAttribute("version", "1");
				securityElement.AddChild(new SecurityElement("UncDirectory", this.uncDir));
				return securityElement;
			}

			// Token: 0x06002DC2 RID: 11714 RVA: 0x000EDE2B File Offset: 0x000EC02B
			public override string ToString()
			{
				return this.ToXml().ToString();
			}

			// Token: 0x0400148E RID: 5262
			private string uncDir;
		}
	}
}
