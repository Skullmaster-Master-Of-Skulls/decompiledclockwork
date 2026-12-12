using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Constant values related to media types.
	/// </summary>
	// Token: 0x02000299 RID: 665
	internal static class MimeConstants
	{
		/// <summary>Media type for requesting any media type.</summary>
		// Token: 0x040008E1 RID: 2273
		internal const string MimeAny = "*/*";

		/// <summary>'application' - media type for application types.</summary>
		// Token: 0x040008E2 RID: 2274
		internal const string MimeApplicationType = "application";

		/// <summary>'text' - media type for text subtypes.</summary>
		// Token: 0x040008E3 RID: 2275
		internal const string MimeTextType = "text";

		/// <summary>'multipart' - media type.</summary>
		// Token: 0x040008E4 RID: 2276
		internal const string MimeMultipartType = "multipart";

		/// <summary>'atom+xml' - constant for atom+xml subtypes.</summary>
		// Token: 0x040008E5 RID: 2277
		internal const string MimeAtomXmlSubType = "atom+xml";

		/// <summary>'atomsvc+xml' - constant for atomsvc+xml subtypes.</summary>
		// Token: 0x040008E6 RID: 2278
		internal const string MimeAtomSvcXmlSubType = "atomsvc+xml";

		/// <summary>'xml' - constant for xml subtypes.</summary>
		// Token: 0x040008E7 RID: 2279
		internal const string MimeXmlSubType = "xml";

		/// <summary>'json' - constant for JSON subtypes.</summary>
		// Token: 0x040008E8 RID: 2280
		internal const string MimeJsonSubType = "json";

		/// <summary>'plain' - constant for text subtypes.</summary>
		// Token: 0x040008E9 RID: 2281
		internal const string MimePlainSubType = "plain";

		/// <summary>'javascript' - constant for javascript subtypes.</summary>
		// Token: 0x040008EA RID: 2282
		internal const string MimeJavaScriptType = "javascript";

		/// <summary>'octet-stream' subtype.</summary>
		// Token: 0x040008EB RID: 2283
		internal const string MimeOctetStreamSubType = "octet-stream";

		/// <summary>'mixed' subtype.</summary>
		// Token: 0x040008EC RID: 2284
		internal const string MimeMixedSubType = "mixed";

		/// <summary>'http' subtype.</summary>
		// Token: 0x040008ED RID: 2285
		internal const string MimeHttpSubType = "http";

		/// <summary>Parameter name for 'type' parameters.</summary>
		// Token: 0x040008EE RID: 2286
		internal const string MimeTypeParameterName = "type";

		/// <summary>Parameter value for type 'entry'.</summary>
		// Token: 0x040008EF RID: 2287
		internal const string MimeTypeParameterValueEntry = "entry";

		/// <summary>Parameter value for type 'feed'.</summary>
		// Token: 0x040008F0 RID: 2288
		internal const string MimeTypeParameterValueFeed = "feed";

		/// <summary>Parameter name for 'odata' parameters.</summary>
		// Token: 0x040008F1 RID: 2289
		internal const string MimeODataParameterName = "odata";

		/// <summary>Parameter value for 'verbose' JSON.</summary>
		// Token: 0x040008F2 RID: 2290
		internal const string MimeODataParameterValueVerbose = "verbose";

		/// <summary>JSON Light parameter value 'fullmetadata'.</summary>
		// Token: 0x040008F3 RID: 2291
		internal const string MimeODataParameterValueFullMetadata = "fullmetadata";

		/// <summary>JSON Light parameter value 'minimalmetadata'.</summary>
		// Token: 0x040008F4 RID: 2292
		internal const string MimeODataParameterValueMinimalMetadata = "minimalmetadata";

		/// <summary>JSON Light parameter value 'nometadata'.</summary>
		// Token: 0x040008F5 RID: 2293
		internal const string MimeODataParameterValueNoMetadata = "nometadata";

		/// <summary>Parameter name for 'streaming' parameter.</summary>
		// Token: 0x040008F6 RID: 2294
		internal const string MimeStreamingParameterName = "streaming";

		/// <summary>JSON Light streaming parameter value 'true'.</summary>
		// Token: 0x040008F7 RID: 2295
		internal const string MimeStreamingParameterValueTrue = "true";

		/// <summary>JSON Light streaming parameter value 'false'.</summary>
		// Token: 0x040008F8 RID: 2296
		internal const string MimeStreamingParameterValueFalse = "false";

		/// <summary>Media type for XML bodies.</summary>
		// Token: 0x040008F9 RID: 2297
		internal const string MimeApplicationXml = "application/xml";

		/// <summary>Media type for ATOM payloads.</summary>
		// Token: 0x040008FA RID: 2298
		internal const string MimeApplicationAtomXml = "application/atom+xml";

		/// <summary>Media type for links referencing a single entry.</summary>
		// Token: 0x040008FB RID: 2299
		internal const string MimeApplicationAtomXmlTypeEntry = "application/atom+xml;type=entry";

		/// <summary>Media type for links referencing a collection of entries.</summary>
		// Token: 0x040008FC RID: 2300
		internal const string MimeApplicationAtomXmlTypeFeed = "application/atom+xml;type=feed";

		/// <summary>Media type for JSON payloads.</summary>
		// Token: 0x040008FD RID: 2301
		internal const string MimeApplicationJson = "application/json";

		/// <summary>Media type for binary raw content.</summary>
		// Token: 0x040008FE RID: 2302
		internal const string MimeApplicationOctetStream = "application/octet-stream";

		/// <summary>Media type for batch parts.</summary>
		// Token: 0x040008FF RID: 2303
		internal const string MimeApplicationHttp = "application/http";

		/// <summary>Media type for Xml bodies (deprecated).</summary>
		// Token: 0x04000900 RID: 2304
		internal const string MimeTextXml = "text/xml";

		/// <summary>Media type for raw content (except binary).</summary>
		// Token: 0x04000901 RID: 2305
		internal const string MimeTextPlain = "text/plain";

		/// <summary>Media type for javascript content.</summary>
		// Token: 0x04000902 RID: 2306
		internal const string TextJavaScript = "text/javascript";

		/// <summary>Media type for raw content (except binary).</summary>
		// Token: 0x04000903 RID: 2307
		internal const string MimeMultipartMixed = "multipart/mixed";

		/// <summary>The '*' wildcard usable in type names and subtype names.</summary>
		// Token: 0x04000904 RID: 2308
		internal const string MimeStar = "*";

		/// <summary>Separator between mediat type and subtype.</summary>
		// Token: 0x04000905 RID: 2309
		private const string Separator = "/";
	}
}
