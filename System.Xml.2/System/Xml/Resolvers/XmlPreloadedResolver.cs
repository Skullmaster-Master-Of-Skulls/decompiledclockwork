using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace System.Xml.Resolvers
{
	/// <summary>Represents a class that is used to prepopulate the cache with DTDs or XML streams.</summary>
	// Token: 0x020002F2 RID: 754
	public class XmlPreloadedResolver : XmlResolver
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Resolvers.XmlPreloadedResolver" /> class.</summary>
		// Token: 0x06002D49 RID: 11593 RVA: 0x000EC166 File Offset: 0x000EA366
		public XmlPreloadedResolver()
			: this(null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Resolvers.XmlPreloadedResolver" /> class with the specified preloaded well-known DTDs.</summary>
		/// <param name="preloadedDtds">The well-known DTDs that should be prepopulated into the cache.</param>
		// Token: 0x06002D4A RID: 11594 RVA: 0x000EC16F File Offset: 0x000EA36F
		public XmlPreloadedResolver(XmlKnownDtds preloadedDtds)
			: this(null, preloadedDtds, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Resolvers.XmlPreloadedResolver" /> class with the specified fallback resolver.</summary>
		/// <param name="fallbackResolver">The <see langword="XmlResolver" />, <see langword="XmlXapResolver" />, or your own resolver.</param>
		// Token: 0x06002D4B RID: 11595 RVA: 0x000EC17A File Offset: 0x000EA37A
		public XmlPreloadedResolver(XmlResolver fallbackResolver)
			: this(fallbackResolver, XmlKnownDtds.All, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Resolvers.XmlPreloadedResolver" /> class with the specified fallback resolver and preloaded well-known DTDs.</summary>
		/// <param name="fallbackResolver">The <see langword="XmlResolver" />, <see langword="XmlXapResolver" />, or your own resolver.</param>
		/// <param name="preloadedDtds">The well-known DTDs that should be prepopulated into the cache.</param>
		// Token: 0x06002D4C RID: 11596 RVA: 0x000EC189 File Offset: 0x000EA389
		public XmlPreloadedResolver(XmlResolver fallbackResolver, XmlKnownDtds preloadedDtds)
			: this(fallbackResolver, preloadedDtds, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Resolvers.XmlPreloadedResolver" /> class with the specified fallback resolver, preloaded well-known DTDs, and URI equality comparer.</summary>
		/// <param name="fallbackResolver">The <see langword="XmlResolver" />, <see langword="XmlXapResolver" />, or your own resolver.</param>
		/// <param name="preloadedDtds">The well-known DTDs that should be prepopulated into cache.</param>
		/// <param name="uriComparer">The implementation of the <see cref="T:System.Collections.Generic.IEqualityComparer`1" /> generic interface to use when you compare URIs.</param>
		// Token: 0x06002D4D RID: 11597 RVA: 0x000EC194 File Offset: 0x000EA394
		public XmlPreloadedResolver(XmlResolver fallbackResolver, XmlKnownDtds preloadedDtds, IEqualityComparer<Uri> uriComparer)
		{
			this.fallbackResolver = fallbackResolver;
			this.mappings = new Dictionary<Uri, XmlPreloadedResolver.PreloadedData>(16, uriComparer);
			this.preloadedDtds = preloadedDtds;
			if (preloadedDtds != XmlKnownDtds.None)
			{
				if ((preloadedDtds & XmlKnownDtds.Xhtml10) != XmlKnownDtds.None)
				{
					this.AddKnownDtd(XmlPreloadedResolver.Xhtml10_Dtd);
				}
				if ((preloadedDtds & XmlKnownDtds.Rss091) != XmlKnownDtds.None)
				{
					this.AddKnownDtd(XmlPreloadedResolver.Rss091_Dtd);
				}
			}
		}

		/// <summary>Resolves the absolute URI from the base and relative URIs.</summary>
		/// <param name="baseUri">The base URI used to resolve the relative URI.</param>
		/// <param name="relativeUri">The URI to resolve. The URI can be absolute or relative. If absolute, this value effectively replaces the <paramref name="baseUri" /> value. If relative, it combines with the <paramref name="baseUri" /> to make an absolute URI.</param>
		/// <returns>The <see cref="T:System.Uri" /> representing the absolute URI or <see langword="null" /> if the relative URI cannot be resolved.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="uri" /> is <see langword="null" />.</exception>
		// Token: 0x06002D4E RID: 11598 RVA: 0x000EC1E8 File Offset: 0x000EA3E8
		public override Uri ResolveUri(Uri baseUri, string relativeUri)
		{
			if (relativeUri != null && relativeUri.StartsWith("-//", StringComparison.CurrentCulture))
			{
				if ((this.preloadedDtds & XmlKnownDtds.Xhtml10) != XmlKnownDtds.None && relativeUri.StartsWith("-//W3C//", StringComparison.CurrentCulture))
				{
					for (int i = 0; i < XmlPreloadedResolver.Xhtml10_Dtd.Length; i++)
					{
						if (relativeUri == XmlPreloadedResolver.Xhtml10_Dtd[i].publicId)
						{
							return new Uri(relativeUri, UriKind.Relative);
						}
					}
				}
				if ((this.preloadedDtds & XmlKnownDtds.Rss091) != XmlKnownDtds.None && relativeUri == XmlPreloadedResolver.Rss091_Dtd[0].publicId)
				{
					return new Uri(relativeUri, UriKind.Relative);
				}
			}
			return base.ResolveUri(baseUri, relativeUri);
		}

		/// <summary>Maps a URI to an object that contains the actual resource.</summary>
		/// <param name="absoluteUri">The URI returned from <see cref="M:System.Xml.XmlResolver.ResolveUri(System.Uri,System.String)" />.</param>
		/// <param name="role">The current version of the .NET Framework for Silverlight does not use this parameter when resolving URIs. This parameter is provided for future extensibility purposes. For example, this parameter can be mapped to the xlink:role and used as an implementation-specific argument in other scenarios.</param>
		/// <param name="ofObjectToReturn">The type of object to return. The <see cref="T:System.Xml.Resolvers.XmlPreloadedResolver" /> supports <see cref="T:System.IO.Stream" /> objects and <see cref="T:System.IO.TextReader" /> objects for URIs that were added as <see langword="String" />. If the requested type is not supported by the resolver, an exception will be thrown. Use the <see cref="M:System.Xml.Resolvers.XmlPreloadedResolver.SupportsType(System.Uri,System.Type)" /> method to determine whether a certain <see langword="Type" /> is supported by this resolver.</param>
		/// <returns>A <see cref="T:System.IO.Stream" /> or <see cref="T:System.IO.TextReader" /> object that corresponds to the actual source.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="absoluteUri" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Xml.XmlException">Cannot resolve URI passed in <paramref name="absoluteUri" />.-or-
		///         <paramref name="ofObjectToReturn" /> is not of a supported type.</exception>
		// Token: 0x06002D4F RID: 11599 RVA: 0x000EC27C File Offset: 0x000EA47C
		public override object GetEntity(Uri absoluteUri, string role, Type ofObjectToReturn)
		{
			if (absoluteUri == null)
			{
				throw new ArgumentNullException("absoluteUri");
			}
			XmlPreloadedResolver.PreloadedData preloadedData;
			if (!this.mappings.TryGetValue(absoluteUri, out preloadedData))
			{
				if (this.fallbackResolver != null)
				{
					return this.fallbackResolver.GetEntity(absoluteUri, role, ofObjectToReturn);
				}
				throw new XmlException(Res.GetString("Xml_CannotResolveUrl", new object[] { absoluteUri.ToString() }));
			}
			else
			{
				if (ofObjectToReturn == null || ofObjectToReturn == typeof(Stream) || ofObjectToReturn == typeof(object))
				{
					return preloadedData.AsStream();
				}
				if (ofObjectToReturn == typeof(TextReader))
				{
					return preloadedData.AsTextReader();
				}
				throw new XmlException(Res.GetString("Xml_UnsupportedClass"));
			}
		}

		/// <summary>Sets the credentials that are used to authenticate the underlying <see cref="T:System.Net.WebRequest" />.</summary>
		/// <returns>The credentials that are used to authenticate the underlying web request.</returns>
		// Token: 0x170009FD RID: 2557
		// (set) Token: 0x06002D50 RID: 11600 RVA: 0x000EC33F File Offset: 0x000EA53F
		public override ICredentials Credentials
		{
			set
			{
				if (this.fallbackResolver != null)
				{
					this.fallbackResolver.Credentials = value;
				}
			}
		}

		/// <summary>Determines whether the resolver supports other <see cref="T:System.Type" />s than just <see cref="T:System.IO.Stream" />.</summary>
		/// <param name="absoluteUri">The absolute URI to check.</param>
		/// <param name="type">The <see cref="T:System.Type" /> to return.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Type" /> is supported; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="uri" /> is <see langword="null" />.</exception>
		// Token: 0x06002D51 RID: 11601 RVA: 0x000EC358 File Offset: 0x000EA558
		public override bool SupportsType(Uri absoluteUri, Type type)
		{
			if (absoluteUri == null)
			{
				throw new ArgumentNullException("absoluteUri");
			}
			XmlPreloadedResolver.PreloadedData preloadedData;
			if (this.mappings.TryGetValue(absoluteUri, out preloadedData))
			{
				return preloadedData.SupportsType(type);
			}
			if (this.fallbackResolver != null)
			{
				return this.fallbackResolver.SupportsType(absoluteUri, type);
			}
			return base.SupportsType(absoluteUri, type);
		}

		/// <summary>Adds a byte array to the <see cref="T:System.Xml.Resolvers.XmlPreloadedResolver" /> store and maps it to a URI. If the store already contains a mapping for the same URI, the existing mapping is overridden.</summary>
		/// <param name="uri">The URI of the data that is being added to the <see cref="T:System.Xml.Resolvers.XmlPreloadedResolver" /> store.</param>
		/// <param name="value">A byte array with the data that corresponds to the provided URI.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="uri" /> or <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x06002D52 RID: 11602 RVA: 0x000EC3AF File Offset: 0x000EA5AF
		public void Add(Uri uri, byte[] value)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.Add(uri, new XmlPreloadedResolver.ByteArrayChunk(value, 0, value.Length));
		}

		/// <summary>Adds a byte array to the <see cref="T:System.Xml.Resolvers.XmlPreloadedResolver" /> store and maps it to a URI. If the store already contains a mapping for the same URI, the existing mapping is overridden.</summary>
		/// <param name="uri">The URI of the data that is being added to the <see cref="T:System.Xml.Resolvers.XmlPreloadedResolver" /> store.</param>
		/// <param name="value">A byte array with the data that corresponds to the provided URI.</param>
		/// <param name="offset">The offset in the provided byte array where the data starts.</param>
		/// <param name="count">The number of bytes to read from the byte array, starting at the provided offset.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="uri" /> or <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="offset" /> or <paramref name="count" /> is less than 0.-or-The length of the <paramref name="value" /> minus <paramref name="offset" /> is less than <paramref name="count." /></exception>
		// Token: 0x06002D53 RID: 11603 RVA: 0x000EC3E4 File Offset: 0x000EA5E4
		public void Add(Uri uri, byte[] value, int offset, int count)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (value.Length - offset < count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			this.Add(uri, new XmlPreloadedResolver.ByteArrayChunk(value, offset, count));
		}

		/// <summary>Adds a <see cref="T:System.IO.Stream" /> to the <see cref="T:System.Xml.Resolvers.XmlPreloadedResolver" /> store and maps it to a URI. If the store already contains a mapping for the same URI, the existing mapping is overridden.</summary>
		/// <param name="uri">The URI of the data that is being added to the <see cref="T:System.Xml.Resolvers.XmlPreloadedResolver" /> store.</param>
		/// <param name="value">A <see cref="T:System.IO.Stream" /> with the data that corresponds to the provided URI.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="uri" /> or <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x06002D54 RID: 11604 RVA: 0x000EC458 File Offset: 0x000EA658
		public void Add(Uri uri, Stream value)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			checked
			{
				if (value.CanSeek)
				{
					int num = (int)value.Length;
					byte[] array = new byte[num];
					value.Read(array, 0, num);
					this.Add(uri, new XmlPreloadedResolver.ByteArrayChunk(array));
					return;
				}
				MemoryStream memoryStream = new MemoryStream();
				byte[] array2 = new byte[4096];
				int num2;
				while ((num2 = value.Read(array2, 0, array2.Length)) > 0)
				{
					memoryStream.Write(array2, 0, num2);
				}
				int num3 = (int)memoryStream.Position;
				byte[] array3 = new byte[num3];
				Array.Copy(memoryStream.GetBuffer(), array3, num3);
				this.Add(uri, new XmlPreloadedResolver.ByteArrayChunk(array3));
			}
		}

		/// <summary>Adds a string with preloaded data to the <see cref="T:System.Xml.Resolvers.XmlPreloadedResolver" /> store and maps it to a URI. If the store already contains a mapping for the same URI, the existing mapping is overridden.</summary>
		/// <param name="uri">The URI of the data that is being added to the <see cref="T:System.Xml.Resolvers.XmlPreloadedResolver" /> store.</param>
		/// <param name="value">A <see langword="String" /> with the data that corresponds to the provided URI.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="uri" /> or <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x06002D55 RID: 11605 RVA: 0x000EC513 File Offset: 0x000EA713
		public void Add(Uri uri, string value)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.Add(uri, new XmlPreloadedResolver.StringData(value));
		}

		/// <summary>Gets a collection of preloaded URIs.</summary>
		/// <returns>The collection of preloaded URIs.</returns>
		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x06002D56 RID: 11606 RVA: 0x000EC544 File Offset: 0x000EA744
		public IEnumerable<Uri> PreloadedUris
		{
			get
			{
				return this.mappings.Keys;
			}
		}

		/// <summary>Removes the data that corresponds to the URI from the <see cref="T:System.Xml.Resolvers.XmlPreloadedResolver" />.</summary>
		/// <param name="uri">The URI of the data that should be removed from the <see cref="T:System.Xml.Resolvers.XmlPreloadedResolver" /> store.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="uri" /> is <see langword="null" />.</exception>
		// Token: 0x06002D57 RID: 11607 RVA: 0x000EC551 File Offset: 0x000EA751
		public void Remove(Uri uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			this.mappings.Remove(uri);
		}

		// Token: 0x06002D58 RID: 11608 RVA: 0x000EC574 File Offset: 0x000EA774
		private void Add(Uri uri, XmlPreloadedResolver.PreloadedData data)
		{
			if (this.mappings.ContainsKey(uri))
			{
				this.mappings[uri] = data;
				return;
			}
			this.mappings.Add(uri, data);
		}

		// Token: 0x06002D59 RID: 11609 RVA: 0x000EC5A0 File Offset: 0x000EA7A0
		private void AddKnownDtd(XmlPreloadedResolver.XmlKnownDtdData[] dtdSet)
		{
			foreach (XmlPreloadedResolver.XmlKnownDtdData xmlKnownDtdData in dtdSet)
			{
				this.mappings.Add(new Uri(xmlKnownDtdData.publicId, UriKind.RelativeOrAbsolute), xmlKnownDtdData);
				this.mappings.Add(new Uri(xmlKnownDtdData.systemId, UriKind.RelativeOrAbsolute), xmlKnownDtdData);
			}
		}

		/// <summary>Asynchronously maps a URI to an object that contains the actual resource.</summary>
		/// <param name="absoluteUri">The URI returned from <see cref="M:System.Xml.XmlResolver.ResolveUri(System.Uri,System.String)" />.</param>
		/// <param name="role">The current version of the .NET Framework for Silverlight does not use this parameter when resolving URIs. This parameter is provided for future extensibility purposes. For example, this parameter can be mapped to the xlink:role and used as an implementation-specific argument in other scenarios.</param>
		/// <param name="ofObjectToReturn">The type of object to return. The <see cref="T:System.Xml.Resolvers.XmlPreloadedResolver" /> supports <see cref="T:System.IO.Stream" /> objects and <see cref="T:System.IO.TextReader" /> objects for URIs that were added as <see langword="String" />. If the requested type is not supported by the resolver, an exception will be thrown. Use the <see cref="M:System.Xml.Resolvers.XmlPreloadedResolver.SupportsType(System.Uri,System.Type)" /> method to determine whether a certain <see langword="Type" /> is supported by this resolver.</param>
		/// <returns>A <see cref="T:System.IO.Stream" /> or <see cref="T:System.IO.TextReader" /> object that corresponds to the actual source.</returns>
		// Token: 0x06002D5A RID: 11610 RVA: 0x000EC5F0 File Offset: 0x000EA7F0
		public override Task<object> GetEntityAsync(Uri absoluteUri, string role, Type ofObjectToReturn)
		{
			if (absoluteUri == null)
			{
				throw new ArgumentNullException("absoluteUri");
			}
			XmlPreloadedResolver.PreloadedData preloadedData;
			if (!this.mappings.TryGetValue(absoluteUri, out preloadedData))
			{
				if (this.fallbackResolver != null)
				{
					return this.fallbackResolver.GetEntityAsync(absoluteUri, role, ofObjectToReturn);
				}
				throw new XmlException(Res.GetString("Xml_CannotResolveUrl", new object[] { absoluteUri.ToString() }));
			}
			else
			{
				if (ofObjectToReturn == null || ofObjectToReturn == typeof(Stream) || ofObjectToReturn == typeof(object))
				{
					return Task.FromResult<object>(preloadedData.AsStream());
				}
				if (ofObjectToReturn == typeof(TextReader))
				{
					return Task.FromResult<object>(preloadedData.AsTextReader());
				}
				throw new XmlException(Res.GetString("Xml_UnsupportedClass"));
			}
		}

		// Token: 0x0400138B RID: 5003
		private XmlResolver fallbackResolver;

		// Token: 0x0400138C RID: 5004
		private Dictionary<Uri, XmlPreloadedResolver.PreloadedData> mappings;

		// Token: 0x0400138D RID: 5005
		private XmlKnownDtds preloadedDtds;

		// Token: 0x0400138E RID: 5006
		private static XmlPreloadedResolver.XmlKnownDtdData[] Xhtml10_Dtd = new XmlPreloadedResolver.XmlKnownDtdData[]
		{
			new XmlPreloadedResolver.XmlKnownDtdData("-//W3C//DTD XHTML 1.0 Strict//EN", "http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd", "xhtml1-strict.dtd"),
			new XmlPreloadedResolver.XmlKnownDtdData("-//W3C//DTD XHTML 1.0 Transitional//EN", "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd", "xhtml1-transitional.dtd"),
			new XmlPreloadedResolver.XmlKnownDtdData("-//W3C//DTD XHTML 1.0 Frameset//EN", "http://www.w3.org/TR/xhtml1/DTD/xhtml1-frameset.dtd", "xhtml1-frameset.dtd"),
			new XmlPreloadedResolver.XmlKnownDtdData("-//W3C//ENTITIES Latin 1 for XHTML//EN", "http://www.w3.org/TR/xhtml1/DTD/xhtml-lat1.ent", "xhtml-lat1.ent"),
			new XmlPreloadedResolver.XmlKnownDtdData("-//W3C//ENTITIES Symbols for XHTML//EN", "http://www.w3.org/TR/xhtml1/DTD/xhtml-symbol.ent", "xhtml-symbol.ent"),
			new XmlPreloadedResolver.XmlKnownDtdData("-//W3C//ENTITIES Special for XHTML//EN", "http://www.w3.org/TR/xhtml1/DTD/xhtml-special.ent", "xhtml-special.ent")
		};

		// Token: 0x0400138F RID: 5007
		private static XmlPreloadedResolver.XmlKnownDtdData[] Rss091_Dtd = new XmlPreloadedResolver.XmlKnownDtdData[]
		{
			new XmlPreloadedResolver.XmlKnownDtdData("-//Netscape Communications//DTD RSS 0.91//EN", "http://my.netscape.com/publish/formats/rss-0.91.dtd", "rss-0.91.dtd")
		};

		// Token: 0x020004C1 RID: 1217
		private abstract class PreloadedData
		{
			// Token: 0x060031AE RID: 12718
			internal abstract Stream AsStream();

			// Token: 0x060031AF RID: 12719 RVA: 0x00121069 File Offset: 0x0011F269
			internal virtual TextReader AsTextReader()
			{
				throw new XmlException(Res.GetString("Xml_UnsupportedClass"));
			}

			// Token: 0x060031B0 RID: 12720 RVA: 0x0012107A File Offset: 0x0011F27A
			internal virtual bool SupportsType(Type type)
			{
				return type == null || type == typeof(Stream);
			}
		}

		// Token: 0x020004C2 RID: 1218
		private class XmlKnownDtdData : XmlPreloadedResolver.PreloadedData
		{
			// Token: 0x060031B2 RID: 12722 RVA: 0x001210A2 File Offset: 0x0011F2A2
			internal XmlKnownDtdData(string publicId, string systemId, string resourceName)
			{
				this.publicId = publicId;
				this.systemId = systemId;
				this.resourceName = resourceName;
			}

			// Token: 0x060031B3 RID: 12723 RVA: 0x001210C0 File Offset: 0x0011F2C0
			internal override Stream AsStream()
			{
				Assembly executingAssembly = Assembly.GetExecutingAssembly();
				return executingAssembly.GetManifestResourceStream(this.resourceName);
			}

			// Token: 0x04001F9D RID: 8093
			internal string publicId;

			// Token: 0x04001F9E RID: 8094
			internal string systemId;

			// Token: 0x04001F9F RID: 8095
			private string resourceName;
		}

		// Token: 0x020004C3 RID: 1219
		private class ByteArrayChunk : XmlPreloadedResolver.PreloadedData
		{
			// Token: 0x060031B4 RID: 12724 RVA: 0x001210DF File Offset: 0x0011F2DF
			internal ByteArrayChunk(byte[] array)
				: this(array, 0, array.Length)
			{
			}

			// Token: 0x060031B5 RID: 12725 RVA: 0x001210EC File Offset: 0x0011F2EC
			internal ByteArrayChunk(byte[] array, int offset, int length)
			{
				this.array = array;
				this.offset = offset;
				this.length = length;
			}

			// Token: 0x060031B6 RID: 12726 RVA: 0x00121109 File Offset: 0x0011F309
			internal override Stream AsStream()
			{
				return new MemoryStream(this.array, this.offset, this.length);
			}

			// Token: 0x04001FA0 RID: 8096
			private byte[] array;

			// Token: 0x04001FA1 RID: 8097
			private int offset;

			// Token: 0x04001FA2 RID: 8098
			private int length;
		}

		// Token: 0x020004C4 RID: 1220
		private class StringData : XmlPreloadedResolver.PreloadedData
		{
			// Token: 0x060031B7 RID: 12727 RVA: 0x00121122 File Offset: 0x0011F322
			internal StringData(string str)
			{
				this.str = str;
			}

			// Token: 0x060031B8 RID: 12728 RVA: 0x00121131 File Offset: 0x0011F331
			internal override Stream AsStream()
			{
				return new MemoryStream(Encoding.Unicode.GetBytes(this.str));
			}

			// Token: 0x060031B9 RID: 12729 RVA: 0x00121148 File Offset: 0x0011F348
			internal override TextReader AsTextReader()
			{
				return new StringReader(this.str);
			}

			// Token: 0x060031BA RID: 12730 RVA: 0x00121155 File Offset: 0x0011F355
			internal override bool SupportsType(Type type)
			{
				return type == typeof(TextReader) || base.SupportsType(type);
			}

			// Token: 0x04001FA3 RID: 8099
			private string str;
		}
	}
}
