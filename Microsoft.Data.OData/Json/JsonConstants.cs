using System;

namespace Microsoft.Data.OData.Json
{
	/// <summary>
	/// Constants for the JSON format.
	/// </summary>
	// Token: 0x020002A4 RID: 676
	internal static class JsonConstants
	{
		/// <summary>
		/// "results" header for Json data array.
		/// </summary>
		// Token: 0x0400093B RID: 2363
		internal const string ODataResultsName = "results";

		/// <summary>
		/// Text used to start a data object wrapper in JSON.
		/// </summary>
		// Token: 0x0400093C RID: 2364
		internal const string ODataDataWrapper = "\"d\":";

		/// <summary>
		/// Data property name of the data object wrapper in JSON.
		/// </summary>
		// Token: 0x0400093D RID: 2365
		internal const string ODataDataWrapperPropertyName = "d";

		/// <summary>
		/// "id" header for the id of an Entry. 
		/// </summary>
		// Token: 0x0400093E RID: 2366
		internal const string ODataEntryIdName = "id";

		/// <summary>
		/// "__metadata" header for Json metadata object
		/// </summary>
		// Token: 0x0400093F RID: 2367
		internal const string ODataMetadataName = "__metadata";

		/// <summary>
		/// "uri" header for the URI identifying the entry being represented.
		/// </summary>
		// Token: 0x04000940 RID: 2368
		internal const string ODataMetadataUriName = "uri";

		/// <summary>
		/// "type" header for the type name of the entity
		/// </summary>
		// Token: 0x04000941 RID: 2369
		internal const string ODataMetadataTypeName = "type";

		/// <summary>
		/// "etag" header for the ETag of an entity
		/// </summary>
		// Token: 0x04000942 RID: 2370
		internal const string ODataMetadataETagName = "etag";

		/// <summary>
		/// "__mediaresource" property name for the metadata of a stream reference value.
		/// </summary>
		// Token: 0x04000943 RID: 2371
		internal const string ODataMetadataMediaResourceName = "__mediaresource";

		/// <summary>
		/// "media_src" header for the MLE read link
		/// </summary>
		// Token: 0x04000944 RID: 2372
		internal const string ODataMetadataMediaUriName = "media_src";

		/// <summary>
		/// "content_type" header for the MLE
		/// </summary>
		// Token: 0x04000945 RID: 2373
		internal const string ODataMetadataContentTypeName = "content_type";

		/// <summary>
		/// "media_etag" header for the MLE
		/// </summary>
		// Token: 0x04000946 RID: 2374
		internal const string ODataMetadataMediaETagName = "media_etag";

		/// <summary>
		/// "edit_media" header for the MLE
		/// </summary>
		// Token: 0x04000947 RID: 2375
		internal const string ODataMetadataEditMediaName = "edit_media";

		/// <summary>
		/// "properties" header for the property metadata
		/// </summary>
		// Token: 0x04000948 RID: 2376
		internal const string ODataMetadataPropertiesName = "properties";

		/// <summary>
		/// "associationuri" header for the association link url of a navigation property
		/// </summary>
		// Token: 0x04000949 RID: 2377
		internal const string ODataMetadataPropertiesAssociationUriName = "associationuri";

		/// <summary>
		/// "__count" header for the inline count in a feed
		/// </summary>
		// Token: 0x0400094A RID: 2378
		internal const string ODataCountName = "__count";

		/// <summary>
		/// "__next" header for the next link in a feed
		/// </summary>
		// Token: 0x0400094B RID: 2379
		internal const string ODataNextLinkName = "__next";

		/// <summary>
		/// "__deferred" header for the non-expanded link in an entry
		/// </summary>
		// Token: 0x0400094C RID: 2380
		internal const string ODataDeferredName = "__deferred";

		/// <summary>
		/// "uri" header for the navigation link URL
		/// </summary>
		// Token: 0x0400094D RID: 2381
		internal const string ODataNavigationLinkUriName = "uri";

		/// <summary>
		/// The name of the property returned for a singleton $links query
		/// </summary>
		// Token: 0x0400094E RID: 2382
		internal const string ODataUriName = "uri";

		/// <summary>"actions" header for entry metadata.</summary>
		// Token: 0x0400094F RID: 2383
		internal const string ODataActionsMetadataName = "actions";

		/// <summary>"functions" header for entry metadata.</summary>
		// Token: 0x04000950 RID: 2384
		internal const string ODataFunctionsMetadataName = "functions";

		/// <summary>"title" header for "actions" and "functions" metadata.</summary>
		// Token: 0x04000951 RID: 2385
		internal const string ODataOperationTitleName = "title";

		/// <summary>"metadata" header for "actions" and "functions" metadata.</summary>
		// Token: 0x04000952 RID: 2386
		internal const string ODataOperationMetadataName = "metadata";

		/// <summary>"target" header for "actions" and "functions" metadata.</summary>
		// Token: 0x04000953 RID: 2387
		internal const string ODataOperationTargetName = "target";

		/// <summary>
		/// "error" header for the error payload
		/// </summary>
		// Token: 0x04000954 RID: 2388
		internal const string ODataErrorName = "error";

		/// <summary>
		/// "code" header for the error code property
		/// </summary>
		// Token: 0x04000955 RID: 2389
		internal const string ODataErrorCodeName = "code";

		/// <summary>
		/// "message" header for the error message property
		/// </summary>
		// Token: 0x04000956 RID: 2390
		internal const string ODataErrorMessageName = "message";

		/// <summary>
		/// "lang" header for the error message language property
		/// </summary>
		// Token: 0x04000957 RID: 2391
		internal const string ODataErrorMessageLanguageName = "lang";

		/// <summary>
		/// "value" header for the error message value property
		/// </summary>
		// Token: 0x04000958 RID: 2392
		internal const string ODataErrorMessageValueName = "value";

		/// <summary>
		/// "innererror" header for the inner error property
		/// </summary>
		// Token: 0x04000959 RID: 2393
		internal const string ODataErrorInnerErrorName = "innererror";

		/// <summary>
		/// "message" header for an inner error (for Astoria compatibility)
		/// </summary>
		// Token: 0x0400095A RID: 2394
		internal const string ODataErrorInnerErrorMessageName = "message";

		/// <summary>
		/// "typename" header for an inner error (for Astoria compatibility)
		/// </summary>
		// Token: 0x0400095B RID: 2395
		internal const string ODataErrorInnerErrorTypeNameName = "type";

		/// <summary>
		/// "stacktrace" header for an inner error (for Astoria compatibility)
		/// </summary>
		// Token: 0x0400095C RID: 2396
		internal const string ODataErrorInnerErrorStackTraceName = "stacktrace";

		/// <summary>
		/// "internalexception" header for an inner, inner error property (for Astoria compatibility)
		/// </summary>
		// Token: 0x0400095D RID: 2397
		internal const string ODataErrorInnerErrorInnerErrorName = "internalexception";

		/// <summary>
		/// JSON datetime format.
		/// </summary>
		// Token: 0x0400095E RID: 2398
		internal const string ODataDateTimeFormat = "\\/Date({0})\\/";

		/// <summary>
		/// JSON datetime offset format.
		/// </summary>
		// Token: 0x0400095F RID: 2399
		internal const string ODataDateTimeOffsetFormat = "\\/Date({0}{1}{2:D4})\\/";

		/// <summary>
		/// A plus sign for the date time offset format.
		/// </summary>
		// Token: 0x04000960 RID: 2400
		internal const string ODataDateTimeOffsetPlusSign = "+";

		/// <summary>
		/// The fixed property name for the entity sets array in a service document payload.
		/// </summary>
		// Token: 0x04000961 RID: 2401
		internal const string ODataServiceDocumentEntitySetsName = "EntitySets";

		/// <summary>
		/// The true value literal.
		/// </summary>
		// Token: 0x04000962 RID: 2402
		internal const string JsonTrueLiteral = "true";

		/// <summary>
		/// The false value literal.
		/// </summary>
		// Token: 0x04000963 RID: 2403
		internal const string JsonFalseLiteral = "false";

		/// <summary>
		/// The null value literal.
		/// </summary>
		// Token: 0x04000964 RID: 2404
		internal const string JsonNullLiteral = "null";

		/// <summary>
		/// Character which starts the object scope.
		/// </summary>
		// Token: 0x04000965 RID: 2405
		internal const string StartObjectScope = "{";

		/// <summary>
		/// Character which ends the object scope.
		/// </summary>
		// Token: 0x04000966 RID: 2406
		internal const string EndObjectScope = "}";

		/// <summary>
		/// Character which starts the array scope.
		/// </summary>
		// Token: 0x04000967 RID: 2407
		internal const string StartArrayScope = "[";

		/// <summary>
		/// Character which ends the array scope.
		/// </summary>
		// Token: 0x04000968 RID: 2408
		internal const string EndArrayScope = "]";

		/// <summary>
		/// "(" Json Padding Function scope open parens.
		/// </summary>
		// Token: 0x04000969 RID: 2409
		internal const string StartPaddingFunctionScope = "(";

		/// <summary>
		/// ")" Json Padding Function scope close parens.
		/// </summary>
		// Token: 0x0400096A RID: 2410
		internal const string EndPaddingFunctionScope = ")";

		/// <summary>
		/// The separator between object members.
		/// </summary>
		// Token: 0x0400096B RID: 2411
		internal const string ObjectMemberSeparator = ",";

		/// <summary>
		/// The separator between array elements.
		/// </summary>
		// Token: 0x0400096C RID: 2412
		internal const string ArrayElementSeparator = ",";

		/// <summary>
		/// The separator between the name and the value.
		/// </summary>
		// Token: 0x0400096D RID: 2413
		internal const string NameValueSeparator = ":";

		/// <summary>
		/// The quote character.
		/// </summary>
		// Token: 0x0400096E RID: 2414
		internal const char QuoteCharacter = '"';
	}
}
