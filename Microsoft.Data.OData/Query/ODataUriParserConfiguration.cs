using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Query.SemanticAst;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Internal class for storing all the configuration information about the URI parser. Allows us to flow these values around without passing an actual parser.
	/// </summary>
	// Token: 0x0200000C RID: 12
	internal sealed class ODataUriParserConfiguration
	{
		/// <summary>
		/// Initializes a new instance of <see cref="T:Microsoft.Data.OData.Query.ODataUriParserConfiguration" />.
		/// </summary>
		/// <param name="model">Model to use for metadata binding.</param>
		/// <param name="serviceRoot">Absolute URI of the service root.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if input model is null.</exception>
		/// <exception cref="T:System.ArgumentException">Throws if the input serviceRoot is not an AbsoluteUri</exception>
		// Token: 0x06000037 RID: 55 RVA: 0x00002970 File Offset: 0x00000B70
		public ODataUriParserConfiguration(IEdmModel model, Uri serviceRoot)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			if (serviceRoot != null && !serviceRoot.IsAbsoluteUri)
			{
				throw new ArgumentException(Strings.UriParser_UriMustBeAbsolute(serviceRoot), "serviceRoot");
			}
			this.model = model;
			this.serviceRoot = serviceRoot;
			this.Settings = new ODataUriParserSettings();
		}

		/// <summary>
		/// The settings for this instance of <see cref="T:Microsoft.Data.OData.Query.ODataUriParser" />. Refer to the documentation for the individual properties of <see cref="T:Microsoft.Data.OData.Query.ODataUriParserSettings" /> for more information.
		/// </summary>
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000038 RID: 56 RVA: 0x000029D4 File Offset: 0x00000BD4
		// (set) Token: 0x06000039 RID: 57 RVA: 0x000029DC File Offset: 0x00000BDC
		public ODataUriParserSettings Settings { get; private set; }

		/// <summary>
		/// Gets the model for this ODataUriParser
		/// </summary>
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600003A RID: 58 RVA: 0x000029E5 File Offset: 0x00000BE5
		public IEdmModel Model
		{
			get
			{
				return this.model;
			}
		}

		/// <summary>
		/// Gets the absolute URI of the service root.
		/// </summary>
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600003B RID: 59 RVA: 0x000029ED File Offset: 0x00000BED
		public Uri ServiceRoot
		{
			get
			{
				return this.serviceRoot;
			}
		}

		/// <summary>
		/// Gets or Sets the <see cref="T:Microsoft.Data.OData.Query.ODataUrlConventions" /> to use while parsing, specifically
		/// whether to recognize keys as segments or not.
		/// </summary>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input value is null.</exception>
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600003C RID: 60 RVA: 0x000029F5 File Offset: 0x00000BF5
		// (set) Token: 0x0600003D RID: 61 RVA: 0x000029FD File Offset: 0x00000BFD
		public ODataUrlConventions UrlConventions
		{
			get
			{
				return this.urlConventions;
			}
			set
			{
				ExceptionUtils.CheckArgumentNotNull<ODataUrlConventions>(value, "UrlConventions");
				this.urlConventions = value;
			}
		}

		/// <summary>
		/// Gets or Sets a callback that returns a BatchReferenceSegment (to be used for $0 in batch)
		/// </summary>
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600003E RID: 62 RVA: 0x00002A11 File Offset: 0x00000C11
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00002A19 File Offset: 0x00000C19
		public Func<string, BatchReferenceSegment> BatchReferenceCallback { get; set; }

		/// <summary>
		/// Gets or sets a callback that returns the raw string value for an aliased function parameter.
		/// </summary>
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00002A22 File Offset: 0x00000C22
		// (set) Token: 0x06000041 RID: 65 RVA: 0x00002A2A File Offset: 0x00000C2A
		public Func<string, string> FunctionParameterAliasCallback { get; set; }

		/// <summary>
		/// Model to use for metadata binding.
		/// </summary>
		// Token: 0x04000012 RID: 18
		private readonly IEdmModel model;

		/// <summary>
		/// Absolute URI of the service root.
		/// </summary>
		// Token: 0x04000013 RID: 19
		private readonly Uri serviceRoot;

		/// <summary>The conventions to use when parsing URLs.</summary>
		// Token: 0x04000014 RID: 20
		private ODataUrlConventions urlConventions = ODataUrlConventions.Default;
	}
}
