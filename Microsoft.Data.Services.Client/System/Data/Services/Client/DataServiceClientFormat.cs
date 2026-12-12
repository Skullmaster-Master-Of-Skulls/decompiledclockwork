using System;
using System.Data.Services.Common;
using System.Linq;
using Microsoft.Data.Edm;
using Microsoft.Data.OData;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Tracks the user-preferred format which the client should use when making requests.
	/// </summary>
	// Token: 0x02000059 RID: 89
	public sealed class DataServiceClientFormat
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Services.Client.DataServiceClientFormat" /> class.
		/// </summary>
		/// <param name="context">DataServiceContext instance associated with this format.</param>
		// Token: 0x060002ED RID: 749 RVA: 0x0000DC40 File Offset: 0x0000BE40
		internal DataServiceClientFormat(DataServiceContext context)
		{
			this.ODataFormat = ODataFormat.Atom;
			this.context = context;
		}

		/// <summary>
		/// Gets the current format. Defaults to Atom if nothing else has been specified.
		/// </summary>
		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060002EE RID: 750 RVA: 0x0000DC5A File Offset: 0x0000BE5A
		// (set) Token: 0x060002EF RID: 751 RVA: 0x0000DC62 File Offset: 0x0000BE62
		public ODataFormat ODataFormat { get; private set; }

		/// <summary>
		/// Invoked when using the parameterless UseJson method in order to get the service model.
		/// </summary>
		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x0000DC6B File Offset: 0x0000BE6B
		// (set) Token: 0x060002F1 RID: 753 RVA: 0x0000DC73 File Offset: 0x0000BE73
		public Func<IEdmModel> LoadServiceModel { get; set; }

		/// <summary>
		/// True if the format has been configured to use Atom, otherwise False.
		/// </summary>
		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060002F2 RID: 754 RVA: 0x0000DC7C File Offset: 0x0000BE7C
		internal bool UsingAtom
		{
			get
			{
				return this.ODataFormat == ODataFormat.Atom;
			}
		}

		/// <summary>
		/// ODataFormat to use when writing URI literals.
		/// </summary>
		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x0000DC8B File Offset: 0x0000BE8B
		internal ODataFormat UriLiteralFormat
		{
			get
			{
				if (!this.UsingAtom)
				{
					return ODataFormat.Json;
				}
				return ODataFormat.VerboseJson;
			}
		}

		/// <summary>
		/// Gets the service model.
		/// </summary>
		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060002F4 RID: 756 RVA: 0x0000DCA0 File Offset: 0x0000BEA0
		// (set) Token: 0x060002F5 RID: 757 RVA: 0x0000DCA8 File Offset: 0x0000BEA8
		internal IEdmModel ServiceModel { get; private set; }

		/// <summary>
		/// Indicates that the client should use the efficient JSON format.
		/// </summary>
		/// <param name="serviceModel">The model of the service.</param>
		// Token: 0x060002F6 RID: 758 RVA: 0x0000DCB4 File Offset: 0x0000BEB4
		public void UseJson(IEdmModel serviceModel)
		{
			Util.CheckArgumentNull<IEdmModel>(serviceModel, "serviceModel");
			if (this.context.HasAtomEventHandlers)
			{
				throw new InvalidOperationException(Strings.DataServiceClientFormat_AtomEventsOnlySupportedWithAtomFormat);
			}
			if (this.context.MaxProtocolVersion < DataServiceProtocolVersion.V3)
			{
				throw new InvalidOperationException(Strings.DataServiceClientFormat_JsonUnsupportedForLessThanV3);
			}
			this.ODataFormat = ODataFormat.Json;
			this.ServiceModel = serviceModel;
		}

		/// <summary>
		/// Indicates that the client should use the efficient JSON format. Will invoke the LoadServiceModel delegate property in order to get the required service model.
		/// </summary>
		// Token: 0x060002F7 RID: 759 RVA: 0x0000DD10 File Offset: 0x0000BF10
		public void UseJson()
		{
			IEdmModel edmModel = null;
			if (this.LoadServiceModel != null)
			{
				edmModel = this.LoadServiceModel();
			}
			if (edmModel == null)
			{
				throw new InvalidOperationException(Strings.DataServiceClientFormat_LoadServiceModelRequired);
			}
			this.UseJson(edmModel);
		}

		/// <summary>
		/// Indicates that the client should use the Atom format.
		/// </summary>
		// Token: 0x060002F8 RID: 760 RVA: 0x0000DD48 File Offset: 0x0000BF48
		public void UseAtom()
		{
			this.ODataFormat = ODataFormat.Atom;
			this.ServiceModel = null;
		}

		/// <summary>
		/// Sets the value of the Accept header to the appropriate value for the current format.
		/// </summary>
		/// <param name="headers">The headers to modify.</param>
		// Token: 0x060002F9 RID: 761 RVA: 0x0000DD5C File Offset: 0x0000BF5C
		internal void SetRequestAcceptHeader(HeaderCollection headers)
		{
			this.SetAcceptHeaderAndCharset(headers, this.ChooseMediaType("application/atom+xml,application/xml", false));
		}

		/// <summary>
		/// Sets the value of the Accept header for a query.
		/// </summary>
		/// <param name="headers">The headers to modify.</param>
		/// <param name="components">The query components for the request.</param>
		// Token: 0x060002FA RID: 762 RVA: 0x0000DD71 File Offset: 0x0000BF71
		internal void SetRequestAcceptHeaderForQuery(HeaderCollection headers, QueryComponents components)
		{
			this.SetAcceptHeaderAndCharset(headers, this.ChooseMediaType("application/atom+xml,application/xml", components.HasSelectQueryOption));
		}

		/// <summary>
		/// Sets the value of the Accept header for a stream request (will set it to '*/*').
		/// </summary>
		/// <param name="headers">The headers to modify.</param>
		// Token: 0x060002FB RID: 763 RVA: 0x0000DD8B File Offset: 0x0000BF8B
		internal void SetRequestAcceptHeaderForStream(HeaderCollection headers)
		{
			this.SetAcceptHeaderAndCharset(headers, "*/*");
		}

		/// <summary>
		/// Sets the value of the Accept header for a count request (will set it to 'text/plain').
		/// </summary>
		/// <param name="headers">The headers to modify.</param>
		// Token: 0x060002FC RID: 764 RVA: 0x0000DD99 File Offset: 0x0000BF99
		internal void SetRequestAcceptHeaderForCount(HeaderCollection headers)
		{
			this.SetAcceptHeaderAndCharset(headers, "text/plain");
		}

		/// <summary>
		/// Sets the value of the Accept header for a count request (will set it to 'multipart/mixed').
		/// </summary>
		/// <param name="headers">The headers to modify.</param>
		// Token: 0x060002FD RID: 765 RVA: 0x0000DDA7 File Offset: 0x0000BFA7
		internal void SetRequestAcceptHeaderForBatch(HeaderCollection headers)
		{
			this.SetAcceptHeaderAndCharset(headers, "multipart/mixed");
		}

		/// <summary>
		/// Sets the value of the ContentType header on the specified entry request to the appropriate value for the current format.
		/// </summary>
		/// <param name="headers">Dictionary of request headers.</param>
		// Token: 0x060002FE RID: 766 RVA: 0x0000DDB5 File Offset: 0x0000BFB5
		internal void SetRequestContentTypeForEntry(HeaderCollection headers)
		{
			this.SetRequestContentTypeHeader(headers, this.ChooseMediaType("application/atom+xml", false));
		}

		/// <summary>
		/// Sets the value of the  Content-Type header a request with operation parameters to the appropriate value for the current format.
		/// </summary>
		/// <param name="headers">Dictionary of request headers.</param>
		// Token: 0x060002FF RID: 767 RVA: 0x0000DDCA File Offset: 0x0000BFCA
		internal void SetRequestContentTypeForOperationParameters(HeaderCollection headers)
		{
			this.SetRequestContentTypeHeader(headers, this.ChooseMediaType("application/json;odata=verbose", false));
		}

		/// <summary>
		/// Sets the value of the ContentType header on the specified links request to the appropriate value for the current format.
		/// </summary>
		/// <param name="headers">Dictionary of request headers.</param>
		// Token: 0x06000300 RID: 768 RVA: 0x0000DDDF File Offset: 0x0000BFDF
		internal void SetRequestContentTypeForLinks(HeaderCollection headers)
		{
			this.SetRequestContentTypeHeader(headers, this.ChooseMediaType("application/xml", false));
		}

		/// <summary>
		/// Validates that we can write the request format.
		/// </summary>
		/// <param name="requestMessage">The request message to get the format from.</param>
		/// <param name="isParameterPayload">true if the writer is intended to for a parameter payload, false otherwise.</param>
		// Token: 0x06000301 RID: 769 RVA: 0x0000DDF4 File Offset: 0x0000BFF4
		internal void ValidateCanWriteRequestFormat(IODataRequestMessage requestMessage, bool isParameterPayload)
		{
			string header = requestMessage.GetHeader("Content-Type");
			this.ValidateContentType(header, isParameterPayload);
		}

		/// <summary>
		/// Validates that we can read the response format.
		/// </summary>
		/// <param name="responseMessage">The response message to get the format from.</param>
		// Token: 0x06000302 RID: 770 RVA: 0x0000DE18 File Offset: 0x0000C018
		internal void ValidateCanReadResponseFormat(IODataResponseMessage responseMessage)
		{
			string header = responseMessage.GetHeader("Content-Type");
			this.ValidateContentType(header, false);
		}

		/// <summary>
		/// Throws InvalidOperationException for JSON Light without a model.
		/// </summary>
		// Token: 0x06000303 RID: 771 RVA: 0x0000DE39 File Offset: 0x0000C039
		private static void ThrowInvalidOperationExceptionForJsonLightWithoutModel()
		{
			throw new InvalidOperationException(Strings.DataServiceClientFormat_ValidServiceModelRequiredForJson);
		}

		/// <summary>
		/// Throws NotSupportedException for JSON Verbose format.
		/// </summary>
		/// <param name="contentType">Content-type to appear on the message.</param>
		// Token: 0x06000304 RID: 772 RVA: 0x0000DE45 File Offset: 0x0000C045
		private static void ThrowNotSupportedExceptionForJsonVerbose(string contentType)
		{
			throw new NotSupportedException(Strings.DataServiceClientFormat_JsonVerboseUnsupported(contentType));
		}

		/// <summary>
		/// Validates that we can read or write a message with the given content-type value.
		/// </summary>
		/// <param name="contentType">The content-type value in question.</param>
		/// <param name="isParameterPayload">true if the writer is intended to for a parameter payload, false otherwise.</param>
		// Token: 0x06000305 RID: 773 RVA: 0x0000DE7C File Offset: 0x0000C07C
		private void ValidateContentType(string contentType, bool isParameterPayload)
		{
			if (string.IsNullOrEmpty(contentType))
			{
				return;
			}
			string text;
			ContentTypeUtil.MediaParameter[] array = ContentTypeUtil.ReadContentType(contentType, out text);
			if ("application/json".Equals(text, StringComparison.OrdinalIgnoreCase))
			{
				if (this.context.MaxProtocolVersion >= DataServiceProtocolVersion.V3)
				{
					if (array != null)
					{
						if (array.Any<ContentTypeUtil.MediaParameter>((ContentTypeUtil.MediaParameter p) => p.Name.Equals("odata", StringComparison.OrdinalIgnoreCase) && p.Value.Equals("verbose", StringComparison.OrdinalIgnoreCase)))
						{
							goto IL_0056;
						}
					}
					if (this.ServiceModel == null)
					{
						DataServiceClientFormat.ThrowInvalidOperationExceptionForJsonLightWithoutModel();
						return;
					}
					return;
				}
				IL_0056:
				if (!isParameterPayload)
				{
					DataServiceClientFormat.ThrowNotSupportedExceptionForJsonVerbose(contentType);
					return;
				}
			}
		}

		/// <summary>
		/// Sets the request's content type header.
		/// </summary>
		/// <param name="headers">Dictionary of request headers.</param>
		/// <param name="mediaType">content type</param>
		// Token: 0x06000306 RID: 774 RVA: 0x0000DEF6 File Offset: 0x0000C0F6
		private void SetRequestContentTypeHeader(HeaderCollection headers, string mediaType)
		{
			if (mediaType == "application/json;odata=minimalmetadata")
			{
				headers.SetRequestVersion(Util.DataServiceVersion3, this.context.MaxProtocolVersionAsVersion);
			}
			headers.SetHeaderIfUnset("Content-Type", mediaType);
		}

		/// <summary>
		/// Sets the accept header to the given value and the charset to UTF-8.
		/// </summary>
		/// <param name="headers">The headers to update.</param>
		/// <param name="mediaType">The media type for the accept header.</param>
		// Token: 0x06000307 RID: 775 RVA: 0x0000DF27 File Offset: 0x0000C127
		private void SetAcceptHeaderAndCharset(HeaderCollection headers, string mediaType)
		{
			headers.SetHeaderIfUnset("Accept", mediaType);
			headers.SetHeaderIfUnset("Accept-Charset", "UTF-8");
		}

		/// <summary>
		/// Chooses between using JSON-Light and the context-dependent media type for when Atom is selected based on the user-selected format.
		/// </summary>
		/// <param name="valueIfUsingAtom">The value if using atom.</param>
		/// <param name="hasSelectQueryOption">
		///   Whether or not the select query option is present in the request URI. 
		///   If true, indicates that the client should ask the server to include all metadata in a JSON-Light response.
		/// </param>
		/// <returns>The media type to use (either JSON-Light or the provided value)</returns>
		// Token: 0x06000308 RID: 776 RVA: 0x0000DF45 File Offset: 0x0000C145
		private string ChooseMediaType(string valueIfUsingAtom, bool hasSelectQueryOption)
		{
			if (this.UsingAtom)
			{
				return valueIfUsingAtom;
			}
			if (hasSelectQueryOption)
			{
				return "application/json;odata=fullmetadata";
			}
			return "application/json;odata=minimalmetadata";
		}

		/// <summary>MIME type for ATOM bodies (http://www.iana.org/assignments/media-types/application/).</summary>
		// Token: 0x04000267 RID: 615
		private const string MimeApplicationAtom = "application/atom+xml";

		/// <summary>MIME type for JSON bodies (implies light in V3, verbose otherwise) (http://www.iana.org/assignments/media-types/application/).</summary>
		// Token: 0x04000268 RID: 616
		private const string MimeApplicationJson = "application/json";

		/// <summary>MIME type for JSON bodies in light mode (http://www.iana.org/assignments/media-types/application/).</summary>
		// Token: 0x04000269 RID: 617
		private const string MimeApplicationJsonODataLight = "application/json;odata=minimalmetadata";

		/// <summary>MIME type for JSON bodies in light mode with all metadata.</summary>
		// Token: 0x0400026A RID: 618
		private const string MimeApplicationJsonODataLightWithAllMetadata = "application/json;odata=fullmetadata";

		/// <summary>MIME type for JSON bodies in verbose mode (http://www.iana.org/assignments/media-types/application/).</summary>
		// Token: 0x0400026B RID: 619
		private const string MimeApplicationJsonODataVerbose = "application/json;odata=verbose";

		/// <summary>OData parameter value for verbose.</summary>
		// Token: 0x0400026C RID: 620
		private const string MimeODataParameterVerboseValue = "verbose";

		/// <summary>MIME type for changeset multipart/mixed</summary>
		// Token: 0x0400026D RID: 621
		private const string MimeMultiPartMixed = "multipart/mixed";

		/// <summary>MIME type for XML bodies.</summary>
		// Token: 0x0400026E RID: 622
		private const string MimeApplicationXml = "application/xml";

		/// <summary>Combined accept header value for either 'application/atom+xml' or 'application/xml'.</summary>
		// Token: 0x0400026F RID: 623
		private const string MimeApplicationAtomOrXml = "application/atom+xml,application/xml";

		/// <summary>text for the utf8 encoding</summary>
		// Token: 0x04000270 RID: 624
		private const string Utf8Encoding = "UTF-8";

		/// <summary>The character set the client wants the response to be in.</summary>
		// Token: 0x04000271 RID: 625
		private const string HttpAcceptCharset = "Accept-Charset";

		/// <summary>The context this format instance is associated with.</summary>
		// Token: 0x04000272 RID: 626
		private readonly DataServiceContext context;
	}
}
