using System;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Class that contains all the constants for various schemas.
	/// </summary>
	// Token: 0x02000016 RID: 22
	internal static class XmlConstants
	{
		/// <summary>"InitializeService" method name for service initialize.</summary>
		// Token: 0x0400001D RID: 29
		internal const string ClrServiceInitializationMethodName = "InitializeService";

		/// <summary>id of the corresponding body</summary>
		// Token: 0x0400001E RID: 30
		internal const string HttpContentID = "Content-ID";

		/// <summary>byte-length of the corresponding body</summary>
		// Token: 0x0400001F RID: 31
		internal const string HttpContentLength = "Content-Length";

		/// <summary>mime-type of the corresponding body</summary>
		// Token: 0x04000020 RID: 32
		internal const string HttpContentType = "Content-Type";

		/// <summary>content disposition of the response (a hint how to handle the response)</summary>
		// Token: 0x04000021 RID: 33
		internal const string HttpContentDisposition = "Content-Disposition";

		/// <summary>'DataServiceVersion' - HTTP header name for data service version.</summary>
		// Token: 0x04000022 RID: 34
		internal const string HttpDataServiceVersion = "DataServiceVersion";

		/// <summary>'MaxDataServiceVersion' - HTTP header name for maximum understood data service version.</summary>
		// Token: 0x04000023 RID: 35
		internal const string HttpMaxDataServiceVersion = "MaxDataServiceVersion";

		/// <summary>
		/// 'Prefer' - HTTP request header name for client preferences. 
		/// Refer to: http://tools.ietf.org/id/draft-snell-http-prefer-02.txt for details.
		/// </summary>
		// Token: 0x04000024 RID: 36
		internal const string HttpPrefer = "Prefer";

		/// <summary>Return no content Prefer header hint value.</summary>
		// Token: 0x04000025 RID: 37
		internal const string HttpPreferReturnNoContent = "return-no-content";

		/// <summary>Return content Prefer header hint value.</summary>
		// Token: 0x04000026 RID: 38
		internal const string HttpPreferReturnContent = "return-content";

		/// <summary>'no-cache' - HTTP value for Cache-Control header.</summary>
		// Token: 0x04000027 RID: 39
		internal const string HttpCacheControlNoCache = "no-cache";

		/// <summary>'charset' - HTTP parameter name.</summary>
		// Token: 0x04000028 RID: 40
		internal const string HttpCharsetParameter = "charset";

		/// <summary>HTTP method name for GET requests.</summary>
		// Token: 0x04000029 RID: 41
		internal const string HttpMethodGet = "GET";

		/// <summary>HTTP method name for POST requests.</summary>
		// Token: 0x0400002A RID: 42
		internal const string HttpMethodPost = "POST";

		/// <summary> Http Put Method name - basically used for updating resource.</summary>
		// Token: 0x0400002B RID: 43
		internal const string HttpMethodPut = "PUT";

		/// <summary>HTTP method name for delete requests.</summary>
		// Token: 0x0400002C RID: 44
		internal const string HttpMethodDelete = "DELETE";

		/// <summary>HTTP method name for MERGE requests.</summary>
		// Token: 0x0400002D RID: 45
		internal const string HttpMethodMerge = "MERGE";

		/// <summary>HTTP method name for PATCH requests.</summary>
		// Token: 0x0400002E RID: 46
		internal const string HttpMethodPatch = "PATCH";

		/// <summary>HTTP query string parameter value for expand.</summary>
		// Token: 0x0400002F RID: 47
		internal const string HttpQueryStringExpand = "$expand";

		/// <summary>HTTP query string parameter value for filtering.</summary>
		// Token: 0x04000030 RID: 48
		internal const string HttpQueryStringFilter = "$filter";

		/// <summary>HTTP query string parameter value for ordering.</summary>
		// Token: 0x04000031 RID: 49
		internal const string HttpQueryStringOrderBy = "$orderby";

		/// <summary>HTTP query string parameter value for skipping elements.</summary>
		// Token: 0x04000032 RID: 50
		internal const string HttpQueryStringSkip = "$skip";

		/// <summary>HTTP query string parameter value for limiting the number of elements.</summary>
		// Token: 0x04000033 RID: 51
		internal const string HttpQueryStringTop = "$top";

		/// <summary>HTTP query string parameter value for counting query result set</summary>
		// Token: 0x04000034 RID: 52
		internal const string HttpQueryStringInlineCount = "$inlinecount";

		/// <summary>HTTP query string parameter value for skipping results based on paging.</summary>
		// Token: 0x04000035 RID: 53
		internal const string HttpQueryStringSkipToken = "$skiptoken";

		/// <summary>Property prefix for the skip token property in expanded results for a skip token</summary>
		// Token: 0x04000036 RID: 54
		internal const string SkipTokenPropertyPrefix = "SkipTokenProperty";

		/// <summary>HTTP query string parameter value for counting query result set</summary>
		// Token: 0x04000037 RID: 55
		internal const string HttpQueryStringValueCount = "$count";

		/// <summary>HTTP query string parameter value for projection.</summary>
		// Token: 0x04000038 RID: 56
		internal const string HttpQueryStringSelect = "$select";

		/// <summary>HTTP query string parameter for specifying the requested content-type of the response.</summary>
		// Token: 0x04000039 RID: 57
		internal const string HttpQueryStringFormat = "$format";

		/// <summary>HTTP query string parameter for specifying the a callback function name for JSONP (JSON padding).</summary>
		// Token: 0x0400003A RID: 58
		internal const string HttpQueryStringCallback = "$callback";

		/// <summary>'q' - HTTP q-value parameter name.</summary>
		// Token: 0x0400003B RID: 59
		internal const string HttpQValueParameter = "q";

		/// <summary>'X-HTTP-Method' - HTTP header name for requests that want to tunnel a method through POST.</summary>
		// Token: 0x0400003C RID: 60
		internal const string HttpXMethod = "X-HTTP-Method";

		/// <summary>HTTP name for Accept header</summary>
		// Token: 0x0400003D RID: 61
		internal const string HttpRequestAccept = "Accept";

		/// <summary>HTTP name for Accept-Charset header</summary>
		// Token: 0x0400003E RID: 62
		internal const string HttpRequestAcceptCharset = "Accept-Charset";

		/// <summary>HTTP name for If-Match header</summary>
		// Token: 0x0400003F RID: 63
		internal const string HttpRequestIfMatch = "If-Match";

		/// <summary>HTTP name for If-None-Match header</summary>
		// Token: 0x04000040 RID: 64
		internal const string HttpRequestIfNoneMatch = "If-None-Match";

		/// <summary>HTTP name for User-Agent header</summary>
		// Token: 0x04000041 RID: 65
		internal const string HttpUserAgent = "User-Agent";

		/// <summary>multi-part keyword in content-type to identify batch separator</summary>
		// Token: 0x04000042 RID: 66
		internal const string HttpMultipartBoundary = "boundary";

		/// <summary>'X-Content-Type-Options' - HTTP header for Internet Explorer 8 and 9 to specify options for content-type handling.</summary>
		// Token: 0x04000043 RID: 67
		internal const string XContentTypeOptions = "X-Content-Type-Options";

		/// <summary>An 'X-Content-Type-Options' HTTP header argument to instruct IE8/9 not to sniff the content and instead display it according to the content-type header.</summary>
		// Token: 0x04000044 RID: 68
		internal const string XContentTypeOptionNoSniff = "nosniff";

		/// <summary>multi-part mixed batch separator</summary>
		// Token: 0x04000045 RID: 69
		internal const string HttpMultipartBoundaryBatch = "batch";

		/// <summary>multi-part mixed changeset separator</summary>
		// Token: 0x04000046 RID: 70
		internal const string HttpMultipartBoundaryChangeSet = "changeset";

		/// <summary>'Allow' - HTTP response header for allowed verbs.</summary>
		// Token: 0x04000047 RID: 71
		internal const string HttpResponseAllow = "Allow";

		/// <summary>HTTP name for Cache-Control header.</summary>
		// Token: 0x04000048 RID: 72
		internal const string HttpResponseCacheControl = "Cache-Control";

		/// <summary>HTTP name for ETag header</summary>
		// Token: 0x04000049 RID: 73
		internal const string HttpResponseETag = "ETag";

		/// <summary>HTTP name for location header</summary>
		// Token: 0x0400004A RID: 74
		internal const string HttpResponseLocation = "Location";

		/// <summary>HTTP name for DataServiceId header</summary>
		// Token: 0x0400004B RID: 75
		internal const string HttpDataServiceId = "DataServiceId";

		/// <summary>HTTP name for Status-Code header</summary>
		// Token: 0x0400004C RID: 76
		internal const string HttpResponseStatusCode = "Status-Code";

		/// <summary>multi-part mixed batch separator for response stream</summary>
		// Token: 0x0400004D RID: 77
		internal const string HttpMultipartBoundaryBatchResponse = "batchresponse";

		/// <summary>multi-part mixed changeset separator</summary>
		// Token: 0x0400004E RID: 78
		internal const string HttpMultipartBoundaryChangesetResponse = "changesetresponse";

		/// <summary>Content-Transfer-Encoding header for batch requests.</summary>
		// Token: 0x0400004F RID: 79
		internal const string HttpContentTransferEncoding = "Content-Transfer-Encoding";

		/// <summary>Http Version in batching requests and response.</summary>
		// Token: 0x04000050 RID: 80
		internal const string HttpVersionInBatching = "HTTP/1.1";

		/// <summary>To checks if the resource exists or not.</summary>
		// Token: 0x04000051 RID: 81
		internal const string HttpAnyETag = "*";

		/// <summary>Weak etags in HTTP must start with W/.
		/// Look in http://www.ietf.org/rfc/rfc2616.txt?number=2616 section 14.19 for more information.</summary>
		// Token: 0x04000052 RID: 82
		internal const string HttpWeakETagPrefix = "W/\"";

		/// <summary>The mime type that client wants the response to be in.</summary>
		// Token: 0x04000053 RID: 83
		internal const string HttpAccept = "Accept";

		/// <summary>The character set the client wants the response to be in.</summary>
		// Token: 0x04000054 RID: 84
		internal const string HttpAcceptCharset = "Accept-Charset";

		/// <summary>The name of the Cookie HTTP header</summary>
		// Token: 0x04000055 RID: 85
		internal const string HttpCookie = "Cookie";

		/// <summary>The Slug header name. Used by ATOM to hint the server on which MR is being POSTed.</summary>
		// Token: 0x04000056 RID: 86
		internal const string HttpSlug = "Slug";

		/// <summary>MIME type for requesting any media type.</summary>
		// Token: 0x04000057 RID: 87
		internal const string MimeAny = "*/*";

		/// <summary>MIME type general binary bodies (http://www.iana.org/assignments/media-types/application/).</summary>
		// Token: 0x04000058 RID: 88
		internal const string MimeApplicationOctetStream = "application/octet-stream";

		/// <summary>'application' - MIME type for application types.</summary>
		// Token: 0x04000059 RID: 89
		internal const string MimeApplicationType = "application";

		/// <summary>'json' - constant for MIME JSON subtypes.</summary>
		// Token: 0x0400005A RID: 90
		internal const string MimeJsonSubType = "json";

		/// <summary>'xml' - constant for MIME xml subtypes.</summary>
		// Token: 0x0400005B RID: 91
		internal const string MimeXmlSubType = "xml";

		/// <summary>'odata' - parameter name for JSON MIME types.</summary>
		// Token: 0x0400005C RID: 92
		internal const string MimeODataParameterName = "odata";

		/// <summary>MIME type for changeset multipart/mixed</summary>
		// Token: 0x0400005D RID: 93
		internal const string MimeMultiPartMixed = "multipart/mixed";

		/// <summary>MIME type for plain text bodies.</summary>
		// Token: 0x0400005E RID: 94
		internal const string MimeTextPlain = "text/plain";

		/// <summary>'text' - MIME type for text subtypes.</summary>
		// Token: 0x0400005F RID: 95
		internal const string MimeTextType = "text";

		/// <summary>MIME type for XML bodies (deprecated).</summary>
		// Token: 0x04000060 RID: 96
		internal const string MimeTextXml = "text/xml";

		/// <summary>Content-Transfer-Encoding value for batch requests.</summary>
		// Token: 0x04000061 RID: 97
		internal const string BatchRequestContentTransferEncoding = "binary";

		/// <summary>Default encoding used for writing textual media link entries</summary>
		// Token: 0x04000062 RID: 98
		internal const string MimeTypeUtf8Encoding = ";charset=UTF-8";

		/// <summary>A prefix that turns an absolute-path URI into an absolute-URI.</summary>
		// Token: 0x04000063 RID: 99
		internal const string UriHttpAbsolutePrefix = "http://host";

		/// <summary>A segment name in a URI that indicates metadata is being requested.</summary>
		// Token: 0x04000064 RID: 100
		internal const string UriMetadataSegment = "$metadata";

		/// <summary>A segment name in a URI that indicates a plain primitive value is being requested.</summary>
		// Token: 0x04000065 RID: 101
		internal const string UriValueSegment = "$value";

		/// <summary>A segment name in a URI that indicates metadata is being requested.</summary>
		// Token: 0x04000066 RID: 102
		internal const string UriBatchSegment = "$batch";

		/// <summary>A segment name in a URI that indicates that this is a link operation.</summary>
		// Token: 0x04000067 RID: 103
		internal const string UriLinkSegment = "$links";

		/// <summary>A segment name in a URI that indicates that this is a count operation.</summary>
		// Token: 0x04000068 RID: 104
		internal const string UriCountSegment = "$count";

		/// <summary>A const value for the query parameter $inlinecount to set counting mode to inline</summary>
		// Token: 0x04000069 RID: 105
		internal const string UriRowCountAllOption = "allpages";

		/// <summary>A const value for the query parameter $inlinecount to set counting mode to none</summary>
		// Token: 0x0400006A RID: 106
		internal const string UriRowCountOffOption = "none";

		/// <summary>Uri method name for Enumerable.Any().</summary>
		// Token: 0x0400006B RID: 107
		internal const string AnyMethodName = "any";

		/// <summary>Uri method name for Enumerable.All().</summary>
		// Token: 0x0400006C RID: 108
		internal const string AllMethodName = "all";

		/// <summary>Implicit parameter "it" used for Queryable.Where lambda.</summary>
		// Token: 0x0400006D RID: 109
		internal const string ImplicitFilterParameter = "$it";

		/// <summary>"Binary" - WCF element name for binary content in XML-wrapping streams.</summary>
		// Token: 0x0400006E RID: 110
		internal const string WcfBinaryElementName = "Binary";

		/// <summary> Schema Namespace prefix for atom.</summary>
		// Token: 0x0400006F RID: 111
		internal const string AtomNamespacePrefix = "atom";

		/// <summary>XML element name to mark content element in Atom.</summary>
		// Token: 0x04000070 RID: 112
		internal const string AtomContentElementName = "content";

		/// <summary>XML element name to mark entry element in Atom.</summary>
		// Token: 0x04000071 RID: 113
		internal const string AtomEntryElementName = "entry";

		/// <summary>XML element name to mark feed element in Atom.</summary>
		// Token: 0x04000072 RID: 114
		internal const string AtomFeedElementName = "feed";

		/// <summary>'author' - XML element name for ATOM 'author' element for entries.</summary>
		// Token: 0x04000073 RID: 115
		internal const string AtomAuthorElementName = "author";

		/// <summary>'contributor' - XML element name for ATOM 'author' element for entries.</summary>
		// Token: 0x04000074 RID: 116
		internal const string AtomContributorElementName = "contributor";

		/// <summary>'category' - XML element name for ATOM 'category' element for entries.</summary>
		// Token: 0x04000075 RID: 117
		internal const string AtomCategoryElementName = "category";

		/// <summary>XML element name to mark link element in Atom.</summary>
		// Token: 0x04000076 RID: 118
		internal const string AtomLinkElementName = "link";

		/// <summary>'scheme' - XML attribute name for ATOM 'scheme' attribute for categories.</summary>
		// Token: 0x04000077 RID: 119
		internal const string AtomCategorySchemeAttributeName = "scheme";

		/// <summary>'term' - XML attribute name for ATOM 'term' attribute for categories.</summary>
		// Token: 0x04000078 RID: 120
		internal const string AtomCategoryTermAttributeName = "term";

		/// <summary>XML element name to mark id element in Atom.</summary>
		// Token: 0x04000079 RID: 121
		internal const string AtomIdElementName = "id";

		/// <summary>XML element name to mark link relation attribute in Atom.</summary>
		// Token: 0x0400007A RID: 122
		internal const string AtomLinkRelationAttributeName = "rel";

		/// <summary>Atom attribute that indicates the actual location for an entry's content.</summary>
		// Token: 0x0400007B RID: 123
		internal const string AtomContentSrcAttributeName = "src";

		/// <summary>XML element string for "next" links: [atom:link rel="next"]</summary>
		// Token: 0x0400007C RID: 124
		internal const string AtomLinkNextAttributeString = "next";

		/// <summary>Type of content for syndication property which can be one of Plaintext, Html or XHtml</summary>
		// Token: 0x0400007D RID: 125
		internal const string MetadataAttributeEpmContentKind = "FC_ContentKind";

		/// <summary>Whether to keep the property value in the content section</summary>
		// Token: 0x0400007E RID: 126
		internal const string MetadataAttributeEpmKeepInContent = "FC_KeepInContent";

		/// <summary>TargetNamespace prefix for non-syndication mapping</summary>
		// Token: 0x0400007F RID: 127
		internal const string MetadataAttributeEpmNsPrefix = "FC_NsPrefix";

		/// <summary>TargetNamespace URI for non-syndication mapping</summary>
		// Token: 0x04000080 RID: 128
		internal const string MetadataAttributeEpmNsUri = "FC_NsUri";

		/// <summary>Target element or attribute name</summary>
		// Token: 0x04000081 RID: 129
		internal const string MetadataAttributeEpmTargetPath = "FC_TargetPath";

		/// <summary>Source property name</summary>
		// Token: 0x04000082 RID: 130
		internal const string MetadataAttributeEpmSourcePath = "FC_SourcePath";

		/// <summary>author/email</summary>
		// Token: 0x04000083 RID: 131
		internal const string SyndAuthorEmail = "SyndicationAuthorEmail";

		/// <summary>author/name</summary>
		// Token: 0x04000084 RID: 132
		internal const string SyndAuthorName = "SyndicationAuthorName";

		/// <summary>author/uri</summary>
		// Token: 0x04000085 RID: 133
		internal const string SyndAuthorUri = "SyndicationAuthorUri";

		/// <summary>published</summary>
		// Token: 0x04000086 RID: 134
		internal const string SyndPublished = "SyndicationPublished";

		/// <summary>rights</summary>
		// Token: 0x04000087 RID: 135
		internal const string SyndRights = "SyndicationRights";

		/// <summary>summary</summary>
		// Token: 0x04000088 RID: 136
		internal const string SyndSummary = "SyndicationSummary";

		/// <summary>title</summary>
		// Token: 0x04000089 RID: 137
		internal const string SyndTitle = "SyndicationTitle";

		/// <summary>'updated' - XML element name for ATOM 'updated' element for entries.</summary>
		// Token: 0x0400008A RID: 138
		internal const string AtomUpdatedElementName = "updated";

		/// <summary>contributor/email</summary>
		// Token: 0x0400008B RID: 139
		internal const string SyndContributorEmail = "SyndicationContributorEmail";

		/// <summary>contributor/name</summary>
		// Token: 0x0400008C RID: 140
		internal const string SyndContributorName = "SyndicationContributorName";

		/// <summary>contributor/uri</summary>
		// Token: 0x0400008D RID: 141
		internal const string SyndContributorUri = "SyndicationContributorUri";

		/// <summary>updated</summary>
		// Token: 0x0400008E RID: 142
		internal const string SyndUpdated = "SyndicationUpdated";

		/// <summary>Plaintext</summary>
		// Token: 0x0400008F RID: 143
		internal const string SyndContentKindPlaintext = "text";

		/// <summary>HTML</summary>
		// Token: 0x04000090 RID: 144
		internal const string SyndContentKindHtml = "html";

		/// <summary>XHTML</summary>
		// Token: 0x04000091 RID: 145
		internal const string SyndContentKindXHtml = "xhtml";

		/// <summary>XML element name to mark href attribute element in Atom.</summary>
		// Token: 0x04000092 RID: 146
		internal const string AtomHRefAttributeName = "href";

		/// <summary>XML attribute name to mark the hreflang attribute in Atom.</summary>
		// Token: 0x04000093 RID: 147
		internal const string AtomHRefLangAttributeName = "hreflang";

		/// <summary>XML element name to mark summary element in Atom.</summary>
		// Token: 0x04000094 RID: 148
		internal const string AtomSummaryElementName = "summary";

		/// <summary>XML element name to mark author/name or contributor/name element in Atom.</summary>
		// Token: 0x04000095 RID: 149
		internal const string AtomNameElementName = "name";

		/// <summary>XML element name to mark author/email or contributor/email element in Atom.</summary>
		// Token: 0x04000096 RID: 150
		internal const string AtomEmailElementName = "email";

		/// <summary>XML element name to mark author/uri or contributor/uri element in Atom.</summary>
		// Token: 0x04000097 RID: 151
		internal const string AtomUriElementName = "uri";

		/// <summary>XML element name to mark published element in Atom.</summary>
		// Token: 0x04000098 RID: 152
		internal const string AtomPublishedElementName = "published";

		/// <summary>XML element name to mark rights element in Atom.</summary>
		// Token: 0x04000099 RID: 153
		internal const string AtomRightsElementName = "rights";

		/// <summary>XML element name to mark 'collection' element in APP.</summary>
		// Token: 0x0400009A RID: 154
		internal const string AtomPublishingCollectionElementName = "collection";

		/// <summary>XML element name to mark 'service' element in APP.</summary>
		// Token: 0x0400009B RID: 155
		internal const string AtomPublishingServiceElementName = "service";

		/// <summary>XML value for a default workspace in APP.</summary>
		// Token: 0x0400009C RID: 156
		internal const string AtomPublishingWorkspaceDefaultValue = "Default";

		/// <summary>XML element name to mark 'workspace' element in APP.</summary>
		// Token: 0x0400009D RID: 157
		internal const string AtomPublishingWorkspaceElementName = "workspace";

		/// <summary>XML element name to mark title element in Atom.</summary>
		// Token: 0x0400009E RID: 158
		internal const string AtomTitleElementName = "title";

		/// <summary>XML attribute name to specify the type of the element.</summary>
		// Token: 0x0400009F RID: 159
		internal const string AtomTypeAttributeName = "type";

		/// <summary> Atom link relation attribute value for self links.</summary>
		// Token: 0x040000A0 RID: 160
		internal const string AtomSelfRelationAttributeValue = "self";

		/// <summary> Atom link relation attribute value for edit links.</summary>
		// Token: 0x040000A1 RID: 161
		internal const string AtomEditRelationAttributeValue = "edit";

		/// <summary> Atom link relation attribute value for edit-media links.</summary>
		// Token: 0x040000A2 RID: 162
		internal const string AtomEditMediaRelationAttributeValue = "edit-media";

		/// <summary>Link relation: alternate - refers to a substitute for this context.</summary>
		// Token: 0x040000A3 RID: 163
		internal const string AtomAlternateRelationAttributeValue = "alternate";

		/// <summary>Link relation: related - identifies a related resource.</summary>
		// Token: 0x040000A4 RID: 164
		internal const string AtomRelatedRelationAttributeValue = "related";

		/// <summary>Link relation: enclosure - identifies a related resource that is potentially large and might require special handling.</summary>
		// Token: 0x040000A5 RID: 165
		internal const string AtomEnclosureRelationAttributeValue = "enclosure";

		/// <summary>Link relation: via - identifies a resource that is the source of the information in the link's context.</summary>
		// Token: 0x040000A6 RID: 166
		internal const string AtomViaRelationAttributeValue = "via";

		/// <summary>Link relation: describedby - refers to a resource providing information about the link's context.</summary>
		// Token: 0x040000A7 RID: 167
		internal const string AtomDescribedByRelationAttributeValue = "describedby";

		/// <summary>Link relation: service - indicates a URI that can be used to retrieve a service document.</summary>
		// Token: 0x040000A8 RID: 168
		internal const string AtomServiceRelationAttributeValue = "service";

		/// <summary> Atom attribute which indicates the null value for the element.</summary>
		// Token: 0x040000A9 RID: 169
		internal const string AtomNullAttributeName = "null";

		/// <summary> Atom attribute which indicates the etag value for the declaring entry element.</summary>
		// Token: 0x040000AA RID: 170
		internal const string AtomETagAttributeName = "etag";

		/// <summary>'Inline' - wrapping element for inlined entry/feed content.</summary>
		// Token: 0x040000AB RID: 171
		internal const string AtomInlineElementName = "inline";

		/// <summary>Element containing property values when 'content' is used for media link entries</summary>
		// Token: 0x040000AC RID: 172
		internal const string AtomPropertiesElementName = "properties";

		/// <summary>'count' element</summary>
		// Token: 0x040000AD RID: 173
		internal const string RowCountElement = "count";

		/// <summary>'element', the XML element name for items in enumerations.</summary>
		// Token: 0x040000AE RID: 174
		internal const string XmlCollectionItemElementName = "element";

		/// <summary>XML element name for an error.</summary>
		// Token: 0x040000AF RID: 175
		internal const string XmlErrorElementName = "error";

		/// <summary>XML element name for an error code.</summary>
		// Token: 0x040000B0 RID: 176
		internal const string XmlErrorCodeElementName = "code";

		/// <summary>XML element name for the inner error details.</summary>
		// Token: 0x040000B1 RID: 177
		internal const string XmlErrorInnerElementName = "innererror";

		/// <summary>XML element name for an internal exception.</summary>
		// Token: 0x040000B2 RID: 178
		internal const string XmlErrorInternalExceptionElementName = "internalexception";

		/// <summary>XML element name for an exception type.</summary>
		// Token: 0x040000B3 RID: 179
		internal const string XmlErrorTypeElementName = "type";

		/// <summary>XML element name for an exception stack trace.</summary>
		// Token: 0x040000B4 RID: 180
		internal const string XmlErrorStackTraceElementName = "stacktrace";

		/// <summary>XML element name for an error message.</summary>
		// Token: 0x040000B5 RID: 181
		internal const string XmlErrorMessageElementName = "message";

		/// <summary>'false' literal, as used in XML.</summary>
		// Token: 0x040000B6 RID: 182
		internal const string XmlFalseLiteral = "false";

		/// <summary>'true' literal, as used in XML.</summary>
		// Token: 0x040000B7 RID: 183
		internal const string XmlTrueLiteral = "true";

		/// <summary>XML attribute value to indicate the base URI for a document or element.</summary>
		// Token: 0x040000B8 RID: 184
		internal const string XmlBaseAttributeName = "base";

		/// <summary>'lang' XML attribute name for annotation language.</summary>
		// Token: 0x040000B9 RID: 185
		internal const string XmlLangAttributeName = "lang";

		/// <summary>XML attribute name for whitespace parsing control.</summary>
		// Token: 0x040000BA RID: 186
		internal const string XmlSpaceAttributeName = "space";

		/// <summary>XML attribute value to indicate whitespace should be preserved.</summary>
		// Token: 0x040000BB RID: 187
		internal const string XmlSpacePreserveValue = "preserve";

		/// <summary>XML attribute name to pass to the XMLReader.GetValue API to get the xml:base attribute value.</summary>
		// Token: 0x040000BC RID: 188
		internal const string XmlBaseAttributeNameWithPrefix = "xml:base";

		/// <summary> Schema Namespace For Edm.</summary>
		// Token: 0x040000BD RID: 189
		internal const string EdmV1Namespace = "http://schemas.microsoft.com/ado/2006/04/edm";

		/// <summary> Schema Namespace For Edm 1.1.</summary>
		// Token: 0x040000BE RID: 190
		internal const string EdmV1dot1Namespace = "http://schemas.microsoft.com/ado/2007/05/edm";

		/// <summary> Schema Namespace For Edm 1.2.</summary>
		// Token: 0x040000BF RID: 191
		internal const string EdmV1dot2Namespace = "http://schemas.microsoft.com/ado/2008/01/edm";

		/// <summary>XML namespace for annotations in EDM such as 'StoreGeneratedPattern' </summary>
		// Token: 0x040000C0 RID: 192
		internal const string EdmAnnotationsNamespace = "http://schemas.microsoft.com/ado/2009/02/edm/annotation";

		/// <summary>XML namespace for data services.</summary>
		// Token: 0x040000C1 RID: 193
		internal const string DataWebNamespace = "http://schemas.microsoft.com/ado/2007/08/dataservices";

		/// <summary>XML namespace for data service annotations.</summary>
		// Token: 0x040000C2 RID: 194
		internal const string DataWebMetadataNamespace = "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata";

		/// <summary>XML namespace for data service links.</summary>
		// Token: 0x040000C3 RID: 195
		internal const string DataWebRelatedNamespace = "http://schemas.microsoft.com/ado/2007/08/dataservices/related/";

		/// <summary>XML namespace for data service related $links.</summary>
		// Token: 0x040000C4 RID: 196
		internal const string DataWebRelatedLinkNamespace = "http://schemas.microsoft.com/ado/2007/08/dataservices/relatedlinks/";

		/// <summary>XML namespace for data service named media resources.</summary>
		// Token: 0x040000C5 RID: 197
		internal const string DataWebMediaResourceNamespace = "http://schemas.microsoft.com/ado/2007/08/dataservices/mediaresource/";

		/// <summary>XML namespace for data service edit-media link for named media resources.</summary>
		// Token: 0x040000C6 RID: 198
		internal const string DataWebMediaResourceEditNamespace = "http://schemas.microsoft.com/ado/2007/08/dataservices/edit-media/";

		/// <summary>ATOM Scheme Namespace For DataWeb.</summary>
		// Token: 0x040000C7 RID: 199
		internal const string DataWebSchemeNamespace = "http://schemas.microsoft.com/ado/2007/08/dataservices/scheme";

		/// <summary>Schema Namespace for Atom Publishing Protocol.</summary>
		// Token: 0x040000C8 RID: 200
		internal const string AppNamespace = "http://www.w3.org/2007/app";

		/// <summary> Schema Namespace For Atom.</summary>
		// Token: 0x040000C9 RID: 201
		internal const string AtomNamespace = "http://www.w3.org/2005/Atom";

		/// <summary> Schema Namespace prefix For xmlns.</summary>
		// Token: 0x040000CA RID: 202
		internal const string XmlnsNamespacePrefix = "xmlns";

		/// <summary> Schema Namespace prefix For xml.</summary>
		// Token: 0x040000CB RID: 203
		internal const string XmlNamespacePrefix = "xml";

		/// <summary> Schema Namespace Prefix For DataWeb.</summary>
		// Token: 0x040000CC RID: 204
		internal const string DataWebNamespacePrefix = "d";

		/// <summary>'adsm' - namespace prefix for DataWebMetadataNamespace.</summary>
		// Token: 0x040000CD RID: 205
		internal const string DataWebMetadataNamespacePrefix = "m";

		/// <summary>'http://www.w3.org/2000/xmlns/' - namespace for namespace declarations.</summary>
		// Token: 0x040000CE RID: 206
		internal const string XmlNamespacesNamespace = "http://www.w3.org/2000/xmlns/";

		/// <summary> Edmx namespace in metadata document.</summary>
		// Token: 0x040000CF RID: 207
		internal const string EdmxNamespace = "http://schemas.microsoft.com/ado/2007/06/edmx";

		/// <summary> Prefix for Edmx Namespace in metadata document.</summary>
		// Token: 0x040000D0 RID: 208
		internal const string EdmxNamespacePrefix = "edmx";

		/// <summary>IANA link relations namespace.</summary>
		// Token: 0x040000D1 RID: 209
		internal const string IanaLinkRelationsNamespace = "http://www.iana.org/assignments/relation/";

		/// <summary>The empty namespace.</summary>
		// Token: 0x040000D2 RID: 210
		internal const string EmptyNamespace = "";

		/// <summary> Association Element Name in csdl.</summary>
		// Token: 0x040000D3 RID: 211
		internal const string Association = "Association";

		/// <summary> AssociationSet Element Name in csdl.</summary>
		// Token: 0x040000D4 RID: 212
		internal const string AssociationSet = "AssociationSet";

		/// <summary> ComplexType Element Name in csdl.</summary>
		// Token: 0x040000D5 RID: 213
		internal const string ComplexType = "ComplexType";

		/// <summary> Dependent Element Name in csdl.</summary>
		// Token: 0x040000D6 RID: 214
		internal const string Dependent = "Dependent";

		/// <summary>The name of the EDM collection type.</summary>
		// Token: 0x040000D7 RID: 215
		internal const string EdmCollectionTypeName = "Collection";

		/// <summary>
		/// Attribute name used to indicate the real type of an EDM property or parameter, in cases where it needs to be different
		/// from the Type attribute of the Property or Parameter element. This is used to support collection types and binary keys,
		/// which are incompatible with EDM 1.1, which we are currently using for validation purposes.
		/// This attribute is inserted into the CSDL in memory while codegen is processing properties that require special
		/// type handling and should only be used in that scenario. This is not a real EDM or Data Services attribute.
		/// </summary>
		// Token: 0x040000D8 RID: 216
		internal const string ActualEdmType = "ActualEdmType";

		/// <summary>TypeRef element name in CSDL document.</summary>
		// Token: 0x040000D9 RID: 217
		internal const string EdmTypeRefElementName = "TypeRef";

		/// <summary>EntitySet attribute name in CSDL documents.</summary>
		// Token: 0x040000DA RID: 218
		internal const string EdmEntitySetAttributeName = "EntitySet";

		/// <summary>EntitySetPath attribute name in CSDL documents.</summary>
		// Token: 0x040000DB RID: 219
		internal const string EdmEntitySetPathAttributeName = "EntitySetPath";

		/// <summary>ExtensionMethod attribute name in CSDL documents.</summary>
		// Token: 0x040000DC RID: 220
		internal const string EdmBindableAttributeName = "Bindable";

		/// <summary>Composable attribute name in CSDL documents.</summary>
		// Token: 0x040000DD RID: 221
		internal const string EdmComposableAttributeName = "Composable";

		/// <summary>SideEffecting attribute name in CSDL documents.</summary>
		// Token: 0x040000DE RID: 222
		internal const string EdmSideEffectingAttributeName = "SideEffecting";

		/// <summary>FunctionImport element name in CSDL documents.</summary>
		// Token: 0x040000DF RID: 223
		internal const string EdmFunctionImportElementName = "FunctionImport";

		/// <summary>Mode attribute name in CSDL documents.</summary>
		// Token: 0x040000E0 RID: 224
		internal const string EdmModeAttributeName = "Mode";

		/// <summary>Mode attribute value for 'in' direction in CSDL documents.</summary>
		// Token: 0x040000E1 RID: 225
		internal const string EdmModeInValue = "In";

		/// <summary>Parameter element name in CSDL documents.</summary>
		// Token: 0x040000E2 RID: 226
		internal const string EdmParameterElementName = "Parameter";

		/// <summary>ReturnType attribute name in CSDL documents.</summary>
		// Token: 0x040000E3 RID: 227
		internal const string EdmReturnTypeAttributeName = "ReturnType";

		/// <summary>
		/// Attribute name used to indicate the real type of an EDM function import return type, in cases where it needs to be different
		/// from the ReturnType attribute of the function import element. This is used to support special primitive types,
		/// which are incompatible with EDM 1.1, which we are currently using for validation purposes.
		/// This attribute is inserted into the CSDL in memory while codegen is processing function imports that require special
		/// type handling and should only be used in that scenario. This is not a real EDM or Data Services attribute.
		/// </summary>
		// Token: 0x040000E4 RID: 228
		internal const string ActualReturnTypeAttributeName = "ActualReturnType";

		/// <summary> End Element Name in csdl.</summary>
		// Token: 0x040000E5 RID: 229
		internal const string End = "End";

		/// <summary> EntityType Element Name in csdl.</summary>
		// Token: 0x040000E6 RID: 230
		internal const string EntityType = "EntityType";

		/// <summary> EntityContainer Element Name in csdl.</summary>
		// Token: 0x040000E7 RID: 231
		internal const string EntityContainer = "EntityContainer";

		/// <summary> Key Element Name in csdl.</summary>
		// Token: 0x040000E8 RID: 232
		internal const string Key = "Key";

		/// <summary> NavigationProperty Element Name in csdl.</summary>
		// Token: 0x040000E9 RID: 233
		internal const string NavigationProperty = "NavigationProperty";

		/// <summary> OnDelete Element Name in csdl.</summary>
		// Token: 0x040000EA RID: 234
		internal const string OnDelete = "OnDelete";

		/// <summary> Principal Element Name in csdl.</summary>
		// Token: 0x040000EB RID: 235
		internal const string Principal = "Principal";

		/// <summary> Property Element Name in csdl.</summary>
		// Token: 0x040000EC RID: 236
		internal const string Property = "Property";

		/// <summary> PropetyRef Element Name in csdl.</summary>
		// Token: 0x040000ED RID: 237
		internal const string PropertyRef = "PropertyRef";

		/// <summary> ReferentialConstraint Element Name in csdl.</summary>
		// Token: 0x040000EE RID: 238
		internal const string ReferentialConstraint = "ReferentialConstraint";

		/// <summary> Role Element Name in csdl.</summary>
		// Token: 0x040000EF RID: 239
		internal const string Role = "Role";

		/// <summary> Schema Element Name in csdl.</summary>
		// Token: 0x040000F0 RID: 240
		internal const string Schema = "Schema";

		/// <summary> Edmx Element Name in the metadata document.</summary>
		// Token: 0x040000F1 RID: 241
		internal const string EdmxElement = "Edmx";

		/// <summary> Edmx DataServices Element Name in the metadata document.</summary>
		// Token: 0x040000F2 RID: 242
		internal const string EdmxDataServicesElement = "DataServices";

		/// <summary>Version attribute for the root Edmx Element in the metadata document.</summary>
		// Token: 0x040000F3 RID: 243
		internal const string EdmxVersion = "Version";

		/// <summary>Value of the version attribute in the root edmx element in metadata document.</summary>
		// Token: 0x040000F4 RID: 244
		internal const string EdmxVersionValue = "1.0";

		/// <summary>Element name for m:action.</summary>
		// Token: 0x040000F5 RID: 245
		internal const string ActionElementName = "action";

		/// <summary>Element name for m:function</summary>
		// Token: 0x040000F6 RID: 246
		internal const string FunctionElementName = "function";

		/// <summary>maps to m:action|m:function\@metadata</summary>
		// Token: 0x040000F7 RID: 247
		internal const string ActionMetadataAttributeName = "metadata";

		/// <summary>maps to m:action|m:function\@target</summary>
		// Token: 0x040000F8 RID: 248
		internal const string ActionTargetAttributeName = "target";

		/// <summary>maps to m:action|m:function\@title</summary>
		// Token: 0x040000F9 RID: 249
		internal const string ActionTitleAttributeName = "title";

		/// <summary> BaseType attribute Name in csdl.</summary>
		// Token: 0x040000FA RID: 250
		internal const string BaseType = "BaseType";

		/// <summary> EntitySet attribute and Element Name in csdl.</summary>
		// Token: 0x040000FB RID: 251
		internal const string EntitySet = "EntitySet";

		/// <summary> EntitySetPath attribute and Element Name in csdl.</summary>
		// Token: 0x040000FC RID: 252
		internal const string EntitySetPath = "EntitySetPath";

		/// <summary> FromRole attribute Name in csdl.</summary>
		// Token: 0x040000FD RID: 253
		internal const string FromRole = "FromRole";

		/// <summary>Abstract attribute Name in csdl.</summary>
		// Token: 0x040000FE RID: 254
		internal const string Abstract = "Abstract";

		/// <summary>Multiplicity attribute Name in csdl.</summary>
		// Token: 0x040000FF RID: 255
		internal const string Multiplicity = "Multiplicity";

		/// <summary>Name attribute Name in csdl.</summary>
		// Token: 0x04000100 RID: 256
		internal const string Name = "Name";

		/// <summary>Namespace attribute Element Name in csdl.</summary>
		// Token: 0x04000101 RID: 257
		internal const string Namespace = "Namespace";

		/// <summary>ToRole attribute Name in csdl.</summary>
		// Token: 0x04000102 RID: 258
		internal const string ToRole = "ToRole";

		/// <summary>Type attribute Name in csdl.</summary>
		// Token: 0x04000103 RID: 259
		internal const string Type = "Type";

		/// <summary>Relationship attribute Name in csdl.</summary>
		// Token: 0x04000104 RID: 260
		internal const string Relationship = "Relationship";

		/// <summary>Using element Name in csdl.</summary>
		// Token: 0x04000105 RID: 261
		internal const string Using = "Using";

		/// <summary>Value for Many multiplicity in csdl.</summary>
		// Token: 0x04000106 RID: 262
		internal const string Many = "*";

		/// <summary>Value for One multiplicity in csdl.</summary>
		// Token: 0x04000107 RID: 263
		internal const string One = "1";

		/// <summary>Value for ZeroOrOne multiplicity in csdl.</summary>
		// Token: 0x04000108 RID: 264
		internal const string ZeroOrOne = "0..1";

		/// <summary>Nullable facet name in CSDL.</summary>
		// Token: 0x04000109 RID: 265
		internal const string CsdlNullableAttributeName = "Nullable";

		/// <summary>The attribute name of the 'Precision' facet.</summary>
		// Token: 0x0400010A RID: 266
		internal const string CsdlPrecisionAttributeName = "Precision";

		/// <summary>The attribute name of the 'Scale' facet.</summary>
		// Token: 0x0400010B RID: 267
		internal const string CsdlScaleAttributeName = "Scale";

		/// <summary>The attribute name of the 'MaxLength' facet.</summary>
		// Token: 0x0400010C RID: 268
		internal const string CsdlMaxLengthAttributeName = "MaxLength";

		/// <summary>The attribute name of the 'FixedLength' facet.</summary>
		// Token: 0x0400010D RID: 269
		internal const string CsdlFixedLengthAttributeName = "FixedLength";

		/// <summary>The attribute name of the 'Unicode' facet.</summary>
		// Token: 0x0400010E RID: 270
		internal const string CsdlUnicodeAttributeName = "Unicode";

		/// <summary>The attribute name of the 'Collation' facet.</summary>
		// Token: 0x0400010F RID: 271
		internal const string CsdlCollationAttributeName = "Collation";

		/// <summary>The attribute name of the 'SRID' facet.</summary>
		// Token: 0x04000110 RID: 272
		internal const string CsdlSridAttributeName = "SRID";

		/// <summary>Name of the concurrency attribute.</summary>
		// Token: 0x04000111 RID: 273
		internal const string CsdlConcurrencyAttributeName = "ConcurrencyMode";

		/// <summary>Name of the default value attribute.</summary>
		// Token: 0x04000112 RID: 274
		internal const string CsdlDefaultValueAttributeName = "DefaultValue";

		/// <summary>The special value for the 'MaxLength' facet to indicate that it has the max length.</summary>
		// Token: 0x04000113 RID: 275
		internal const string CsdlMaxLengthAttributeMaxValue = "Max";

		/// <summary>The attribute name of the 'StoreGeneratedPattern' annotation</summary>
		// Token: 0x04000114 RID: 276
		internal const string CsdlStoreGeneratedPattern = "StoreGeneratedPattern";

		/// <summary>The 'Computed' value for the 'StoreGeneratedPattern' annotation</summary>
		// Token: 0x04000115 RID: 277
		internal const string CsdlStoreGeneratedPatternComputed = "Computed";

		/// <summary>The 'Identity' value for the 'StoreGeneratedPattern' annotation</summary>
		// Token: 0x04000116 RID: 278
		internal const string CsdlStoreGeneratedPatternIdentity = "Identity";

		/// <summary>'MimeType' - attribute name for property MIME type attributes.</summary>
		// Token: 0x04000117 RID: 279
		internal const string DataWebMimeTypeAttributeName = "MimeType";

		/// <summary>'OpenType' - attribute name to indicate a type is an OpenType property.</summary>
		// Token: 0x04000118 RID: 280
		internal const string DataWebOpenTypeAttributeName = "OpenType";

		/// <summary>'HasStream' - attribute name to indicate a type has a default stream property.</summary>
		// Token: 0x04000119 RID: 281
		internal const string DataWebAccessHasStreamAttribute = "HasStream";

		/// <summary>'true' - attribute value to indicate a type has a default stream property.</summary>
		// Token: 0x0400011A RID: 282
		internal const string DataWebAccessDefaultStreamPropertyValue = "true";

		/// <summary>Attribute to indicate whether this is a default entity container or not.</summary>
		// Token: 0x0400011B RID: 283
		internal const string IsDefaultEntityContainerAttribute = "IsDefaultEntityContainer";

		/// <summary>Attribute name in the csdl to indicate whether the service operation must be called using POST or GET verb.</summary>
		// Token: 0x0400011C RID: 284
		internal const string ServiceOperationHttpMethodName = "HttpMethod";

		/// <summary>uri element name for link bind/unbind operations</summary>
		// Token: 0x0400011D RID: 285
		internal const string UriElementName = "uri";

		/// <summary>next element name for link paging</summary>
		// Token: 0x0400011E RID: 286
		internal const string NextElementName = "next";

		/// <summary>XML element name for writing out collection of links.</summary>
		// Token: 0x0400011F RID: 287
		internal const string LinkCollectionElementName = "links";

		/// <summary>JSON property name for an error.</summary>
		// Token: 0x04000120 RID: 288
		internal const string JsonError = "error";

		/// <summary>JSON property name for an error code.</summary>
		// Token: 0x04000121 RID: 289
		internal const string JsonErrorCode = "code";

		/// <summary>JSON property name for the inner error details.</summary>
		// Token: 0x04000122 RID: 290
		internal const string JsonErrorInner = "innererror";

		/// <summary>JSON property name for an internal exception.</summary>
		// Token: 0x04000123 RID: 291
		internal const string JsonErrorInternalException = "internalexception";

		/// <summary>JSON property name for an error message.</summary>
		// Token: 0x04000124 RID: 292
		internal const string JsonErrorMessage = "message";

		/// <summary>JSON property name for an exception stack trace.</summary>
		// Token: 0x04000125 RID: 293
		internal const string JsonErrorStackTrace = "stacktrace";

		/// <summary>JSON property name for an exception type.</summary>
		// Token: 0x04000126 RID: 294
		internal const string JsonErrorType = "type";

		/// <summary>JSON property name for an error message value.</summary>
		// Token: 0x04000127 RID: 295
		internal const string JsonErrorValue = "value";

		/// <summary>namespace for edm primitive types.</summary>
		// Token: 0x04000128 RID: 296
		internal const string EdmNamespace = "Edm";

		/// <summary>edm binary primitive type name</summary>
		// Token: 0x04000129 RID: 297
		internal const string EdmBinaryTypeName = "Edm.Binary";

		/// <summary>edm boolean primitive type name</summary>
		// Token: 0x0400012A RID: 298
		internal const string EdmBooleanTypeName = "Edm.Boolean";

		/// <summary>edm byte primitive type name</summary>
		// Token: 0x0400012B RID: 299
		internal const string EdmByteTypeName = "Edm.Byte";

		/// <summary>edm datetime primitive type name</summary>
		// Token: 0x0400012C RID: 300
		internal const string EdmDateTimeTypeName = "Edm.DateTime";

		/// <summary>edm decimal primitive type name</summary>
		// Token: 0x0400012D RID: 301
		internal const string EdmDecimalTypeName = "Edm.Decimal";

		/// <summary>edm double primitive type name</summary>
		// Token: 0x0400012E RID: 302
		internal const string EdmDoubleTypeName = "Edm.Double";

		/// <summary>edm guid primitive type name</summary>
		// Token: 0x0400012F RID: 303
		internal const string EdmGuidTypeName = "Edm.Guid";

		/// <summary>edm single primitive type name</summary>
		// Token: 0x04000130 RID: 304
		internal const string EdmSingleTypeName = "Edm.Single";

		/// <summary>edm sbyte primitive type name</summary>
		// Token: 0x04000131 RID: 305
		internal const string EdmSByteTypeName = "Edm.SByte";

		/// <summary>edm int16 primitive type name</summary>
		// Token: 0x04000132 RID: 306
		internal const string EdmInt16TypeName = "Edm.Int16";

		/// <summary>edm int32 primitive type name</summary>
		// Token: 0x04000133 RID: 307
		internal const string EdmInt32TypeName = "Edm.Int32";

		/// <summary>edm int64 primitive type name</summary>
		// Token: 0x04000134 RID: 308
		internal const string EdmInt64TypeName = "Edm.Int64";

		/// <summary>edm string primitive type name</summary>
		// Token: 0x04000135 RID: 309
		internal const string EdmStringTypeName = "Edm.String";

		/// <summary>edm stream primitive type name</summary>
		// Token: 0x04000136 RID: 310
		internal const string EdmStreamTypeName = "Edm.Stream";

		/// <summary>edm string indicating that the value may be collection.</summary>
		// Token: 0x04000137 RID: 311
		internal const string CollectionTypeQualifier = "Collection";

		/// <summary>Edm Geography type name</summary>
		// Token: 0x04000138 RID: 312
		internal const string EdmGeographyTypeName = "Edm.Geography";

		/// <summary>Edm Geodetic point type name</summary>
		// Token: 0x04000139 RID: 313
		internal const string EdmPointTypeName = "Edm.GeographyPoint";

		/// <summary>Edm Geodetic linestring type name</summary>
		// Token: 0x0400013A RID: 314
		internal const string EdmLineStringTypeName = "Edm.GeographyLineString";

		/// <summary>Represents a geography Polygon type.</summary>
		// Token: 0x0400013B RID: 315
		internal const string EdmPolygonTypeName = "Edm.GeographyPolygon";

		/// <summary>Represents a geography GeomCollection type.</summary>
		// Token: 0x0400013C RID: 316
		internal const string EdmGeographyCollectionTypeName = "Edm.GeographyCollection";

		/// <summary>Represents a geography MultiPolygon type.</summary>
		// Token: 0x0400013D RID: 317
		internal const string EdmMultiPolygonTypeName = "Edm.GeographyMultiPolygon";

		/// <summary>Represents a geography MultiLineString type.</summary>
		// Token: 0x0400013E RID: 318
		internal const string EdmMultiLineStringTypeName = "Edm.GeographyMultiLineString";

		/// <summary>Represents a geography MultiPoint type.</summary>
		// Token: 0x0400013F RID: 319
		internal const string EdmMultiPointTypeName = "Edm.GeographyMultiPoint";

		/// <summary>Represents an arbitrary Geometry type.</summary>
		// Token: 0x04000140 RID: 320
		internal const string EdmGeometryTypeName = "Edm.Geometry";

		/// <summary>Represents a geometry Point type.</summary>
		// Token: 0x04000141 RID: 321
		internal const string EdmGeometryPointTypeName = "Edm.GeometryPoint";

		/// <summary>Represents a geometry LineString type.</summary>
		// Token: 0x04000142 RID: 322
		internal const string EdmGeometryLineStringTypeName = "Edm.GeometryLineString";

		/// <summary>Represents a geometry Polygon type.</summary>
		// Token: 0x04000143 RID: 323
		internal const string EdmGeometryPolygonTypeName = "Edm.GeometryPolygon";

		/// <summary>Represents a geometry GeomCollection type.</summary>
		// Token: 0x04000144 RID: 324
		internal const string EdmGeometryCollectionTypeName = "Edm.GeometryCollection";

		/// <summary>Represents a geometry MultiPolygon type.</summary>
		// Token: 0x04000145 RID: 325
		internal const string EdmGeometryMultiPolygonTypeName = "Edm.GeometryMultiPolygon";

		/// <summary>Represents a geometry MultiLineString type.</summary>
		// Token: 0x04000146 RID: 326
		internal const string EdmGeometryMultiLineStringTypeName = "Edm.GeometryMultiLineString";

		/// <summary>Represents a geometry MultiPoint type.</summary>
		// Token: 0x04000147 RID: 327
		internal const string EdmGeometryMultiPointTypeName = "Edm.GeometryMultiPoint";

		/// <summary>edm string primitive type name</summary>
		// Token: 0x04000148 RID: 328
		internal const string EdmTimeTypeName = "Edm.Time";

		/// <summary>edm string primitive type name</summary>
		// Token: 0x04000149 RID: 329
		internal const string EdmDateTimeOffsetTypeName = "Edm.DateTimeOffset";

		/// <summary>'1.0' - the version 1.0 text for a data service.</summary>
		// Token: 0x0400014A RID: 330
		internal const string DataServiceVersion1Dot0 = "1.0";

		/// <summary>'2.0' - the version 2.0 text for a data service.</summary>
		// Token: 0x0400014B RID: 331
		internal const string DataServiceVersion2Dot0 = "2.0";

		/// <summary>'3.0' - the version 3.0 text for a data service.</summary>
		// Token: 0x0400014C RID: 332
		internal const string DataServiceVersion3Dot0 = "3.0";

		/// <summary>'2.0;' - the text for the current server version text.</summary>
		// Token: 0x0400014D RID: 333
		internal const string DataServiceVersionCurrent = "2.0;";

		/// <summary>1 - the version 1 text for a data service.</summary>
		// Token: 0x0400014E RID: 334
		internal const int DataServiceVersionCurrentMajor = 1;

		/// <summary>0 - the current minor version for a data service.</summary>
		// Token: 0x0400014F RID: 335
		internal const int DataServiceVersionCurrentMinor = 0;

		/// <summary>'binary' constant prefixed to binary literals.</summary>
		// Token: 0x04000150 RID: 336
		internal const string LiteralPrefixBinary = "binary";

		/// <summary>'datetime' constant prefixed to datetime literals.</summary>
		// Token: 0x04000151 RID: 337
		internal const string LiteralPrefixDateTime = "datetime";

		/// <summary>'guid' constant prefixed to guid literals.</summary>
		// Token: 0x04000152 RID: 338
		internal const string LiteralPrefixGuid = "guid";

		/// <summary>'geography' constant prefixed to geography literals.</summary>
		// Token: 0x04000153 RID: 339
		internal const string LiteralPrefixGeography = "geography";

		/// <summary>'geometry' constant prefixed to geometry literals.</summary>
		// Token: 0x04000154 RID: 340
		internal const string LiteralPrefixGeometry = "geometry";

		/// <summary>'guid' constant prefixed to guid literals.</summary>
		// Token: 0x04000155 RID: 341
		internal const string LiteralPrefixDateTimeOffset = "datetimeoffset";

		/// <summary>'guid' constant prefixed to guid literals.</summary>
		// Token: 0x04000156 RID: 342
		internal const string LiteralPrefixTime = "time";

		/// <summary>'X': Prefix to binary type string representation.</summary>
		// Token: 0x04000157 RID: 343
		internal const string LiteralPrefixShortBinary = "X";

		/// <summary>'M': Suffix for decimal type's string representation</summary>
		// Token: 0x04000158 RID: 344
		internal const string LiteralSuffixDecimal = "M";

		/// <summary>'L': Suffix for long (int64) type's string representation</summary>
		// Token: 0x04000159 RID: 345
		internal const string LiteralSuffixInt64 = "L";

		/// <summary>'f': Suffix for float (single) type's string representation</summary>
		// Token: 0x0400015A RID: 346
		internal const string LiteralSuffixSingle = "f";

		/// <summary>'D': Suffix for double (Real) type's string representation</summary>
		// Token: 0x0400015B RID: 347
		internal const string LiteralSuffixDouble = "D";

		/// <summary>null liternal that needs to be return in ETag value when the value is null</summary>
		// Token: 0x0400015C RID: 348
		internal const string NullLiteralInETag = "null";

		/// <summary>Incoming message property name for the original reqeust uri</summary>
		// Token: 0x0400015D RID: 349
		internal const string MicrosoftDataServicesRequestUri = "MicrosoftDataServicesRequestUri";

		/// <summary>Incoming message property name for the original root service uri</summary>
		// Token: 0x0400015E RID: 350
		internal const string MicrosoftDataServicesRootUri = "MicrosoftDataServicesRootUri";

		/// <summary>
		/// GeoRss namespace
		/// </summary>
		// Token: 0x0400015F RID: 351
		internal const string GeoRssNamespace = "http://www.georss.org/georss";

		/// <summary>
		/// The "georss" prefix
		/// </summary>
		// Token: 0x04000160 RID: 352
		internal const string GeoRssPrefix = "georss";

		/// <summary>
		/// Gml Namespace
		/// </summary>
		// Token: 0x04000161 RID: 353
		internal const string GmlNamespace = "http://www.opengis.net/gml";

		/// <summary>
		/// Gml Prefix
		/// </summary>
		// Token: 0x04000162 RID: 354
		internal const string GmlPrefix = "gml";

		/// <summary>
		/// Embedded Gml tag inside Georss
		/// </summary>
		// Token: 0x04000163 RID: 355
		internal const string GeoRssWhere = "where";

		/// <summary>
		/// GeoRss representation of a point
		/// </summary>
		// Token: 0x04000164 RID: 356
		internal const string GeoRssPoint = "point";

		/// <summary>
		/// GeoRss representation of a line
		/// </summary>
		// Token: 0x04000165 RID: 357
		internal const string GeoRssLine = "line";

		/// <summary>
		/// Gml representation of a point
		/// </summary>
		// Token: 0x04000166 RID: 358
		internal const string GmlPosition = "pos";

		/// <summary>
		/// Gml representation of a point array
		/// </summary>
		// Token: 0x04000167 RID: 359
		internal const string GmlPositionList = "posList";

		/// <summary>
		/// Gml representation of a linestring
		/// </summary>
		// Token: 0x04000168 RID: 360
		internal const string GmlLineString = "LineString";
	}
}
