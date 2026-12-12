using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Constant values used by the OData or HTTP protocol or OData library.
	/// </summary>
	// Token: 0x0200029C RID: 668
	public static class ODataConstants
	{
		/// <summary>
		/// HTTP method name for GET requests.
		/// </summary>
		// Token: 0x04000907 RID: 2311
		public const string MethodGet = "GET";

		/// <summary>
		/// HTTP method name for POST requests.
		/// </summary>
		// Token: 0x04000908 RID: 2312
		public const string MethodPost = "POST";

		/// <summary>
		/// HTTP method name for PUT requests.
		/// </summary>
		// Token: 0x04000909 RID: 2313
		public const string MethodPut = "PUT";

		/// <summary>
		/// HTTP method name for DELETE requests.
		/// </summary>
		// Token: 0x0400090A RID: 2314
		public const string MethodDelete = "DELETE";

		/// <summary>
		/// HTTP method name for PATCH requests.
		/// </summary>
		// Token: 0x0400090B RID: 2315
		public const string MethodPatch = "PATCH";

		/// <summary>
		/// Custom HTTP method name for MERGE requests.
		/// </summary>
		// Token: 0x0400090C RID: 2316
		public const string MethodMerge = "MERGE";

		/// <summary>
		/// Name of the HTTP content type header.
		/// </summary>
		// Token: 0x0400090D RID: 2317
		public const string ContentTypeHeader = "Content-Type";

		/// <summary>
		/// Name of the OData 'DataServiceVersion' HTTP header.
		/// </summary>
		// Token: 0x0400090E RID: 2318
		public const string DataServiceVersionHeader = "DataServiceVersion";

		/// <summary>
		/// Name of the HTTP content-ID header.
		/// </summary>
		// Token: 0x0400090F RID: 2319
		public const string ContentIdHeader = "Content-ID";

		/// <summary>
		/// Name of the Content-Length HTTP header.
		/// </summary>
		// Token: 0x04000910 RID: 2320
		internal const string ContentLengthHeader = "Content-Length";

		/// <summary>
		/// 'q' - HTTP q-value parameter name.
		/// </summary>
		// Token: 0x04000911 RID: 2321
		internal const string HttpQValueParameter = "q";

		/// <summary>Http Version in batching requests and response.</summary>
		// Token: 0x04000912 RID: 2322
		internal const string HttpVersionInBatching = "HTTP/1.1";

		/// <summary>'charset' - HTTP parameter name.</summary>
		// Token: 0x04000913 RID: 2323
		internal const string Charset = "charset";

		/// <summary>multi-part keyword in content-type to identify batch separator</summary>
		// Token: 0x04000914 RID: 2324
		internal const string HttpMultipartBoundary = "boundary";

		/// <summary>Name of the HTTP content transfer encoding header.</summary>
		// Token: 0x04000915 RID: 2325
		internal const string ContentTransferEncoding = "Content-Transfer-Encoding";

		/// <summary>Content-Transfer-Encoding value for batch payloads.</summary>
		// Token: 0x04000916 RID: 2326
		internal const string BatchContentTransferEncoding = "binary";

		/// <summary>The default protocol version to use in ODataLib if none is specified.</summary>
		// Token: 0x04000917 RID: 2327
		internal const ODataVersion ODataDefaultProtocolVersion = ODataVersion.V3;

		/// <summary>The template used when computing a batch request boundary.</summary>
		// Token: 0x04000918 RID: 2328
		internal const string BatchRequestBoundaryTemplate = "batch_{0}";

		/// <summary>The template used when computing a batch response boundary.</summary>
		// Token: 0x04000919 RID: 2329
		internal const string BatchResponseBoundaryTemplate = "batchresponse_{0}";

		/// <summary>The template used when computing a request changeset boundary.</summary>
		// Token: 0x0400091A RID: 2330
		internal const string RequestChangeSetBoundaryTemplate = "changeset_{0}";

		/// <summary>The template used when computing a response changeset boundary.</summary>
		// Token: 0x0400091B RID: 2331
		internal const string ResponseChangeSetBoundaryTemplate = "changesetresponse_{0}";

		/// <summary>Weak etags in HTTP must start with W/.
		/// Look in http://www.ietf.org/rfc/rfc2616.txt?number=2616 section 14.19 for more information.</summary>
		// Token: 0x0400091C RID: 2332
		internal const string HttpWeakETagPrefix = "W/\"";

		/// <summary>Weak etags in HTTP must end with ".
		/// Look in http://www.ietf.org/rfc/rfc2616.txt?number=2616 section 14.19 for more information.</summary>
		// Token: 0x0400091D RID: 2333
		internal const string HttpWeakETagSuffix = "\"";

		/// <summary>The default maximum allowed recursion depth for recursive payload definitions, such as complex values inside complex values.</summary>
		// Token: 0x0400091E RID: 2334
		internal const int DefaultMaxRecursionDepth = 100;

		/// <summary>The default maximum number of bytes that should be read from a message.</summary>
		// Token: 0x0400091F RID: 2335
		internal const long DefaultMaxReadMessageSize = 1048576L;

		/// <summary>The default maximum number of top-level operations and changesets per batch payload.</summary>
		// Token: 0x04000920 RID: 2336
		internal const int DefaultMaxPartsPerBatch = 100;

		/// <summary>The default maximum number of operations per changeset.</summary>
		// Token: 0x04000921 RID: 2337
		internal const int DefulatMaxOperationsPerChangeset = 1000;

		/// <summary>The default maximum number of entity property mapping attributes for an entity type (on the type itself and all its base types).</summary>
		// Token: 0x04000922 RID: 2338
		internal const int DefaultMaxEntityPropertyMappingsPerType = 100;

		/// <summary>The maximum recognized OData version by this library.</summary>
		// Token: 0x04000923 RID: 2339
		internal const ODataVersion MaxODataVersion = ODataVersion.V3;

		/// <summary>The '/' (forward slash) which is the URI segment separator.</summary>
		// Token: 0x04000924 RID: 2340
		internal const string UriSegmentSeparator = "/";

		/// <summary>The '/' (forward slash) which is the URI segment separator.</summary>
		// Token: 0x04000925 RID: 2341
		internal const char UriSegmentSeparatorChar = '/';

		/// <summary>The '$links' segment name for constructing association links.</summary>
		// Token: 0x04000926 RID: 2342
		internal const string AssociationLinkSegmentName = "$links";

		/// <summary>The '$value' segment name for the default stream value.</summary>
		// Token: 0x04000927 RID: 2343
		internal const string DefaultStreamSegmentName = "$value";
	}
}
