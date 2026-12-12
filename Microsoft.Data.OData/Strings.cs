using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	///    Strongly-typed and parameterized string resources.
	/// </summary>
	// Token: 0x020002B6 RID: 694
	internal static class Strings
	{
		/// <summary>
		/// A string like "Value cannot be empty."
		/// </summary>
		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x060017B8 RID: 6072 RVA: 0x000550F3 File Offset: 0x000532F3
		internal static string ExceptionUtils_ArgumentStringEmpty
		{
			get
			{
				return TextRes.GetString("ExceptionUtils_ArgumentStringEmpty");
			}
		}

		/// <summary>
		/// A string like "An asynchronous operation was requested on an IODataRequestMessage instance. For asynchronous operations to succeed, the request message instance must implement IODataRequestMessageAsync."
		/// </summary>
		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x060017B9 RID: 6073 RVA: 0x000550FF File Offset: 0x000532FF
		internal static string ODataRequestMessage_AsyncNotAvailable
		{
			get
			{
				return TextRes.GetString("ODataRequestMessage_AsyncNotAvailable");
			}
		}

		/// <summary>
		/// A string like "The IODataRequestMessageAsync.GetStreamAsync method returned null. An asynchronous method that returns a task can never return null."
		/// </summary>
		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x060017BA RID: 6074 RVA: 0x0005510B File Offset: 0x0005330B
		internal static string ODataRequestMessage_StreamTaskIsNull
		{
			get
			{
				return TextRes.GetString("ODataRequestMessage_StreamTaskIsNull");
			}
		}

		/// <summary>
		/// A string like "The IODataRequestMessage.GetStream or IODataRequestMessageAsync.GetStreamAsync method returned a null stream value. The message can never return a null stream."
		/// </summary>
		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x060017BB RID: 6075 RVA: 0x00055117 File Offset: 0x00053317
		internal static string ODataRequestMessage_MessageStreamIsNull
		{
			get
			{
				return TextRes.GetString("ODataRequestMessage_MessageStreamIsNull");
			}
		}

		/// <summary>
		/// A string like "An asynchronous operation was requested on an IODataResponseMessage instance. For asynchronous operations to succeed, the response message instance must implement IODataResponseMessageAsync."
		/// </summary>
		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x060017BC RID: 6076 RVA: 0x00055123 File Offset: 0x00053323
		internal static string ODataResponseMessage_AsyncNotAvailable
		{
			get
			{
				return TextRes.GetString("ODataResponseMessage_AsyncNotAvailable");
			}
		}

		/// <summary>
		/// A string like "The IODataResponseMessageAsync.GetStreamAsync method returned null. An asynchronous method that returns a task can never return null."
		/// </summary>
		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x060017BD RID: 6077 RVA: 0x0005512F File Offset: 0x0005332F
		internal static string ODataResponseMessage_StreamTaskIsNull
		{
			get
			{
				return TextRes.GetString("ODataResponseMessage_StreamTaskIsNull");
			}
		}

		/// <summary>
		/// A string like "The IODataResponseMessage.GetStream or IODataResponseMessageAsync.GetStreamAsync method returned a null stream value. The message can never return a null stream."
		/// </summary>
		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x060017BE RID: 6078 RVA: 0x0005513B File Offset: 0x0005333B
		internal static string ODataResponseMessage_MessageStreamIsNull
		{
			get
			{
				return TextRes.GetString("ODataResponseMessage_MessageStreamIsNull");
			}
		}

		/// <summary>
		/// A string like "A writer or stream has been disposed with data still in the buffer. You must call Flush or FlushAsync before calling Dispose when some data has already been written."
		/// </summary>
		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x060017BF RID: 6079 RVA: 0x00055147 File Offset: 0x00053347
		internal static string AsyncBufferedStream_WriterDisposedWithoutFlush
		{
			get
			{
				return TextRes.GetString("AsyncBufferedStream_WriterDisposedWithoutFlush");
			}
		}

		/// <summary>
		/// A string like "The format '{0}' does not support writing a payload of kind '{1}'."
		/// </summary>
		// Token: 0x060017C0 RID: 6080 RVA: 0x00055154 File Offset: 0x00053354
		internal static string ODataOutputContext_UnsupportedPayloadKindForFormat(object p0, object p1)
		{
			return TextRes.GetString("ODataOutputContext_UnsupportedPayloadKindForFormat", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The format '{0}' does not support writing custom instance annotations."
		/// </summary>
		// Token: 0x060017C1 RID: 6081 RVA: 0x0005517C File Offset: 0x0005337C
		internal static string ODataOutputContext_CustomInstanceAnnotationsNotSupportedForFormat(object p0)
		{
			return TextRes.GetString("ODataOutputContext_CustomInstanceAnnotationsNotSupportedForFormat", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The format '{0}' does not support reading a payload of kind '{1}'."
		/// </summary>
		// Token: 0x060017C2 RID: 6082 RVA: 0x000551A0 File Offset: 0x000533A0
		internal static string ODataInputContext_UnsupportedPayloadKindForFormat(object p0, object p1)
		{
			return TextRes.GetString("ODataInputContext_UnsupportedPayloadKindForFormat", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "A relative URI value '{0}' was specified in the data to write, but the metadata document URI or the metadata for the item to be written was not specified for the writer. The metadata document URI and the metadata for the item to be written must be provided to the writer when using relative URI values."
		/// </summary>
		// Token: 0x060017C3 RID: 6083 RVA: 0x000551C8 File Offset: 0x000533C8
		internal static string ODataJsonLightSerializer_RelativeUriUsedWithoutMetadataDocumentUriOrMetadata(object p0)
		{
			return TextRes.GetString("ODataJsonLightSerializer_RelativeUriUsedWithoutMetadataDocumentUriOrMetadata", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A relative URI value '{0}' was specified in the data to write, but a base URI was not specified for the writer. A base URI must be set when using relative URI values."
		/// </summary>
		// Token: 0x060017C4 RID: 6084 RVA: 0x000551EC File Offset: 0x000533EC
		internal static string ODataWriter_RelativeUriUsedWithoutBaseUriSpecified(object p0)
		{
			return TextRes.GetString("ODataWriter_RelativeUriUsedWithoutBaseUriSpecified", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The property '{0}' is a stream property, but it is not a property of an ODataEntry instance. In OData, stream properties must be properties of ODataEntry instances."
		/// </summary>
		// Token: 0x060017C5 RID: 6085 RVA: 0x00055210 File Offset: 0x00053410
		internal static string ODataWriter_StreamPropertiesMustBePropertiesOfODataEntry(object p0)
		{
			return TextRes.GetString("ODataWriter_StreamPropertiesMustBePropertiesOfODataEntry", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An invalid state transition has been detected in an OData writer. Cannot transition from state '{0}' to state '{1}'."
		/// </summary>
		// Token: 0x060017C6 RID: 6086 RVA: 0x00055234 File Offset: 0x00053434
		internal static string ODataWriterCore_InvalidStateTransition(object p0, object p1)
		{
			return TextRes.GetString("ODataWriterCore_InvalidStateTransition", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Cannot transition from state '{0}' to state '{1}'. The only valid actions in state '{0}' are to write an entry or a feed."
		/// </summary>
		// Token: 0x060017C7 RID: 6087 RVA: 0x0005525C File Offset: 0x0005345C
		internal static string ODataWriterCore_InvalidTransitionFromStart(object p0, object p1)
		{
			return TextRes.GetString("ODataWriterCore_InvalidTransitionFromStart", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Cannot transition from state '{0}' to state '{1}'. The only valid action in state '{0}' is to write a navigation link."
		/// </summary>
		// Token: 0x060017C8 RID: 6088 RVA: 0x00055284 File Offset: 0x00053484
		internal static string ODataWriterCore_InvalidTransitionFromEntry(object p0, object p1)
		{
			return TextRes.GetString("ODataWriterCore_InvalidTransitionFromEntry", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Cannot transition from state '{0}' to state '{1}'. You must first call ODataWriter.WriteEnd to finish writing a null ODataEntry."
		/// </summary>
		// Token: 0x060017C9 RID: 6089 RVA: 0x000552AC File Offset: 0x000534AC
		internal static string ODataWriterCore_InvalidTransitionFromNullEntry(object p0, object p1)
		{
			return TextRes.GetString("ODataWriterCore_InvalidTransitionFromNullEntry", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Cannot transition from state '{0}' to state '{1}'. The only valid action in state '{0}' is to write an entry."
		/// </summary>
		// Token: 0x060017CA RID: 6090 RVA: 0x000552D4 File Offset: 0x000534D4
		internal static string ODataWriterCore_InvalidTransitionFromFeed(object p0, object p1)
		{
			return TextRes.GetString("ODataWriterCore_InvalidTransitionFromFeed", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Cannot transition from state '{0}' to state '{1}'. The only valid actions in state '{0}' are to write an entry or a feed."
		/// </summary>
		// Token: 0x060017CB RID: 6091 RVA: 0x000552FC File Offset: 0x000534FC
		internal static string ODataWriterCore_InvalidTransitionFromExpandedLink(object p0, object p1)
		{
			return TextRes.GetString("ODataWriterCore_InvalidTransitionFromExpandedLink", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Cannot transition from state '{0}' to state '{1}'. Nothing further can be written once the writer has completed."
		/// </summary>
		// Token: 0x060017CC RID: 6092 RVA: 0x00055324 File Offset: 0x00053524
		internal static string ODataWriterCore_InvalidTransitionFromCompleted(object p0, object p1)
		{
			return TextRes.GetString("ODataWriterCore_InvalidTransitionFromCompleted", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Cannot transition from state '{0}' to state '{1}'. Nothing can be written once the writer entered the error state."
		/// </summary>
		// Token: 0x060017CD RID: 6093 RVA: 0x0005534C File Offset: 0x0005354C
		internal static string ODataWriterCore_InvalidTransitionFromError(object p0, object p1)
		{
			return TextRes.GetString("ODataWriterCore_InvalidTransitionFromError", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "ODataWriter.WriteEnd was called in an invalid state ('{0}'); WriteEnd is only supported in states 'Entry', 'Feed', 'NavigationLink', and 'NavigationLinkWithContent'."
		/// </summary>
		// Token: 0x060017CE RID: 6094 RVA: 0x00055374 File Offset: 0x00053574
		internal static string ODataWriterCore_WriteEndCalledInInvalidState(object p0)
		{
			return TextRes.GetString("ODataWriterCore_WriteEndCalledInInvalidState", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Only a top-level feed can have the 'ODataFeed.Count' property value specified. Expanded links do not support inline counts."
		/// </summary>
		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x060017CF RID: 6095 RVA: 0x00055397 File Offset: 0x00053597
		internal static string ODataWriterCore_OnlyTopLevelFeedsSupportInlineCount
		{
			get
			{
				return TextRes.GetString("ODataWriterCore_OnlyTopLevelFeedsSupportInlineCount");
			}
		}

		/// <summary>
		/// A string like "The ODataFeed.Count must be null for request payloads. Inline counts are only supported in responses."
		/// </summary>
		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x060017D0 RID: 6096 RVA: 0x000553A3 File Offset: 0x000535A3
		internal static string ODataWriterCore_InlineCountInRequest
		{
			get
			{
				return TextRes.GetString("ODataWriterCore_InlineCountInRequest");
			}
		}

		/// <summary>
		/// A string like "Cannot write a top-level feed with a writer that was created to write a top-level entry."
		/// </summary>
		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x060017D1 RID: 6097 RVA: 0x000553AF File Offset: 0x000535AF
		internal static string ODataWriterCore_CannotWriteTopLevelFeedWithEntryWriter
		{
			get
			{
				return TextRes.GetString("ODataWriterCore_CannotWriteTopLevelFeedWithEntryWriter");
			}
		}

		/// <summary>
		/// A string like "Cannot write a top-level entry with a writer that was created to write a top-level feed."
		/// </summary>
		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x060017D2 RID: 6098 RVA: 0x000553BB File Offset: 0x000535BB
		internal static string ODataWriterCore_CannotWriteTopLevelEntryWithFeedWriter
		{
			get
			{
				return TextRes.GetString("ODataWriterCore_CannotWriteTopLevelEntryWithFeedWriter");
			}
		}

		/// <summary>
		/// A string like "A synchronous operation was called on an asynchronous writer. Calls on a writer instance must be either all synchronous or all asynchronous."
		/// </summary>
		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x060017D3 RID: 6099 RVA: 0x000553C7 File Offset: 0x000535C7
		internal static string ODataWriterCore_SyncCallOnAsyncWriter
		{
			get
			{
				return TextRes.GetString("ODataWriterCore_SyncCallOnAsyncWriter");
			}
		}

		/// <summary>
		/// A string like "An asynchronous operation was called on a synchronous writer. Calls on a writer instance must be either all synchronous or all asynchronous."
		/// </summary>
		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x060017D4 RID: 6100 RVA: 0x000553D3 File Offset: 0x000535D3
		internal static string ODataWriterCore_AsyncCallOnSyncWriter
		{
			get
			{
				return TextRes.GetString("ODataWriterCore_AsyncCallOnSyncWriter");
			}
		}

		/// <summary>
		/// A string like "An entity reference link was written without a surrounding navigation link. The WriteEntityReferenceLink or WriteEntityReferenceLinkAsync methods can only be used when writing the content of a navigation link."
		/// </summary>
		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x060017D5 RID: 6101 RVA: 0x000553DF File Offset: 0x000535DF
		internal static string ODataWriterCore_EntityReferenceLinkWithoutNavigationLink
		{
			get
			{
				return TextRes.GetString("ODataWriterCore_EntityReferenceLinkWithoutNavigationLink");
			}
		}

		/// <summary>
		/// A string like "An entity reference link was written into a response. The WriteEntityReferenceLink or WriteEntityReferenceLinkAsync methods can only be used when writing a request."
		/// </summary>
		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x060017D6 RID: 6102 RVA: 0x000553EB File Offset: 0x000535EB
		internal static string ODataWriterCore_EntityReferenceLinkInResponse
		{
			get
			{
				return TextRes.GetString("ODataWriterCore_EntityReferenceLinkInResponse");
			}
		}

		/// <summary>
		/// A string like "A deferred link was written into a request. In requests, each navigation link must have a feed, entry, or entity reference link written into it."
		/// </summary>
		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x060017D7 RID: 6103 RVA: 0x000553F7 File Offset: 0x000535F7
		internal static string ODataWriterCore_DeferredLinkInRequest
		{
			get
			{
				return TextRes.GetString("ODataWriterCore_DeferredLinkInRequest");
			}
		}

		/// <summary>
		/// A string like "More than one item was written into the content of a navigation link. In OData, a navigation link can only contain more than one item in its content when it is a navigation link, ODataNavigationLink.IsCollection set to true, and the writer is writing a request."
		/// </summary>
		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x060017D8 RID: 6104 RVA: 0x00055403 File Offset: 0x00053603
		internal static string ODataWriterCore_MultipleItemsInNavigationLinkContent
		{
			get
			{
				return TextRes.GetString("ODataWriterCore_MultipleItemsInNavigationLinkContent");
			}
		}

		/// <summary>
		/// A string like "The ODataFeed.DeltaLink property must be null for expanded feeds. Delta link is not supported on expanded feeds."
		/// </summary>
		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x060017D9 RID: 6105 RVA: 0x0005540F File Offset: 0x0005360F
		internal static string ODataWriterCore_DeltaLinkNotSupportedOnExpandedFeed
		{
			get
			{
				return TextRes.GetString("ODataWriterCore_DeltaLinkNotSupportedOnExpandedFeed");
			}
		}

		/// <summary>
		/// A string like "Multiple properties with the name '{0}' were detected in an entry or a complex value. In OData, duplicate property names are not allowed."
		/// </summary>
		// Token: 0x060017DA RID: 6106 RVA: 0x0005541C File Offset: 0x0005361C
		internal static string DuplicatePropertyNamesChecker_DuplicatePropertyNamesNotAllowed(object p0)
		{
			return TextRes.GetString("DuplicatePropertyNamesChecker_DuplicatePropertyNamesNotAllowed", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Multiple navigation links with the same name '{0}' for a singleton navigation property were detected on an entry. In OData, a singleton navigation property can have only one navigation link."
		/// </summary>
		// Token: 0x060017DB RID: 6107 RVA: 0x00055440 File Offset: 0x00053640
		internal static string DuplicatePropertyNamesChecker_MultipleLinksForSingleton(object p0)
		{
			return TextRes.GetString("DuplicatePropertyNamesChecker_MultipleLinksForSingleton", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Multiple annotations with the name '{0}' were detected. In OData, duplicate annotations are not allowed."
		/// </summary>
		// Token: 0x060017DC RID: 6108 RVA: 0x00055464 File Offset: 0x00053664
		internal static string DuplicatePropertyNamesChecker_DuplicateAnnotationNotAllowed(object p0)
		{
			return TextRes.GetString("DuplicatePropertyNamesChecker_DuplicateAnnotationNotAllowed", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Multiple annotations with the name '{0}' were detected for the property with name '{1}'. In OData, duplicate annotations are not allowed."
		/// </summary>
		// Token: 0x060017DD RID: 6109 RVA: 0x00055488 File Offset: 0x00053688
		internal static string DuplicatePropertyNamesChecker_DuplicateAnnotationForPropertyNotAllowed(object p0, object p1)
		{
			return TextRes.GetString("DuplicatePropertyNamesChecker_DuplicateAnnotationForPropertyNotAllowed", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Multiple annotations with the name '{0}' were detected for the instance annotation with name '{1}'. In OData, duplicate annotations are not allowed."
		/// </summary>
		// Token: 0x060017DE RID: 6110 RVA: 0x000554B0 File Offset: 0x000536B0
		internal static string DuplicatePropertyNamesChecker_DuplicateAnnotationForInstanceAnnotationNotAllowed(object p0, object p1)
		{
			return TextRes.GetString("DuplicatePropertyNamesChecker_DuplicateAnnotationForInstanceAnnotationNotAllowed", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "An annotation with name '{0}' for property '{1}' was detected after the property, or after an annotation for another property. In OData, annotations for a property must be in a single group and must appear before the property they annotate."
		/// </summary>
		// Token: 0x060017DF RID: 6111 RVA: 0x000554D8 File Offset: 0x000536D8
		internal static string DuplicatePropertyNamesChecker_PropertyAnnotationAfterTheProperty(object p0, object p1)
		{
			return TextRes.GetString("DuplicatePropertyNamesChecker_PropertyAnnotationAfterTheProperty", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Cannot convert a value of type '{0}' to the string representation of an Atom primitive value."
		/// </summary>
		// Token: 0x060017E0 RID: 6112 RVA: 0x00055500 File Offset: 0x00053700
		internal static string AtomValueUtils_CannotConvertValueToAtomPrimitive(object p0)
		{
			return TextRes.GetString("AtomValueUtils_CannotConvertValueToAtomPrimitive", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The value of type '{0}' is not supported and cannot be converted to a JSON representation."
		/// </summary>
		// Token: 0x060017E1 RID: 6113 RVA: 0x00055524 File Offset: 0x00053724
		internal static string ODataJsonWriter_UnsupportedValueType(object p0)
		{
			return TextRes.GetString("ODataJsonWriter_UnsupportedValueType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An error occurred while processing the OData message."
		/// </summary>
		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x060017E2 RID: 6114 RVA: 0x00055547 File Offset: 0x00053747
		internal static string ODataException_GeneralError
		{
			get
			{
				return TextRes.GetString("ODataException_GeneralError");
			}
		}

		/// <summary>
		/// A string like "An error was read from the payload. See the 'Error' property for more details."
		/// </summary>
		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x060017E3 RID: 6115 RVA: 0x00055553 File Offset: 0x00053753
		internal static string ODataErrorException_GeneralError
		{
			get
			{
				return TextRes.GetString("ODataErrorException_GeneralError");
			}
		}

		/// <summary>
		/// A string like "An error occurred while parsing part of the URI."
		/// </summary>
		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x060017E4 RID: 6116 RVA: 0x0005555F File Offset: 0x0005375F
		internal static string ODataUriParserException_GeneralError
		{
			get
			{
				return TextRes.GetString("ODataUriParserException_GeneralError");
			}
		}

		/// <summary>
		/// A string like "The version '{0}' specified by the payload is higher than the maximum protocol version '{1}' specified by the ODataMessageReaderSettings.MaxProtocolVersion property."
		/// </summary>
		// Token: 0x060017E5 RID: 6117 RVA: 0x0005556C File Offset: 0x0005376C
		internal static string ODataVersionChecker_MaxProtocolVersionExceeded(object p0, object p1)
		{
			return TextRes.GetString("ODataVersionChecker_MaxProtocolVersionExceeded", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The property '{0}' is not supported when ODataVersion is greater than '{1}'."
		/// </summary>
		// Token: 0x060017E6 RID: 6118 RVA: 0x00055594 File Offset: 0x00053794
		internal static string ODataVersionChecker_PropertyNotSupportedForODataVersionGreaterThanX(object p0, object p1)
		{
			return TextRes.GetString("ODataVersionChecker_PropertyNotSupportedForODataVersionGreaterThanX", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Parameters in the payload are only supported in version 3.0 of the OData protocol and higher versions. They are not supported in version {0}."
		/// </summary>
		// Token: 0x060017E7 RID: 6119 RVA: 0x000555BC File Offset: 0x000537BC
		internal static string ODataVersionChecker_ParameterPayloadNotSupported(object p0)
		{
			return TextRes.GetString("ODataVersionChecker_ParameterPayloadNotSupported", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Association links are only supported in version 3.0 of the OData protocol and higher versions. They are not supported in version {0}."
		/// </summary>
		// Token: 0x060017E8 RID: 6120 RVA: 0x000555E0 File Offset: 0x000537E0
		internal static string ODataVersionChecker_AssociationLinksNotSupported(object p0)
		{
			return TextRes.GetString("ODataVersionChecker_AssociationLinksNotSupported", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The inline count feature is only supported in version 2.0 of the OData protocol and higher versions. It is not supported in version {0}."
		/// </summary>
		// Token: 0x060017E9 RID: 6121 RVA: 0x00055604 File Offset: 0x00053804
		internal static string ODataVersionChecker_InlineCountNotSupported(object p0)
		{
			return TextRes.GetString("ODataVersionChecker_InlineCountNotSupported", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The next link feature is only supported in version 2.0 of the OData protocol and higher versions. It is not supported in version {0}."
		/// </summary>
		// Token: 0x060017EA RID: 6122 RVA: 0x00055628 File Offset: 0x00053828
		internal static string ODataVersionChecker_NextLinkNotSupported(object p0)
		{
			return TextRes.GetString("ODataVersionChecker_NextLinkNotSupported", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The delta link feature is only supported in version 3.0 of the OData protocol and higher versions. It is not supported in version {0}."
		/// </summary>
		// Token: 0x060017EB RID: 6123 RVA: 0x0005564C File Offset: 0x0005384C
		internal static string ODataVersionChecker_DeltaLinkNotSupported(object p0)
		{
			return TextRes.GetString("ODataVersionChecker_DeltaLinkNotSupported", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A collection property '{0}' was detected; Collection properties are only supported in version 3.0 of the OData protocol and higher versions. They are not supported in version {1}."
		/// </summary>
		// Token: 0x060017EC RID: 6124 RVA: 0x00055670 File Offset: 0x00053870
		internal static string ODataVersionChecker_CollectionPropertiesNotSupported(object p0, object p1)
		{
			return TextRes.GetString("ODataVersionChecker_CollectionPropertiesNotSupported", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Collection types are only supported in version 3.0 of the OData protocol and higher versions. They are not supported in version {0}."
		/// </summary>
		// Token: 0x060017ED RID: 6125 RVA: 0x00055698 File Offset: 0x00053898
		internal static string ODataVersionChecker_CollectionNotSupported(object p0)
		{
			return TextRes.GetString("ODataVersionChecker_CollectionNotSupported", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Stream properties are only supported in version 3.0 of the OData protocol and higher versions. They are not supported in version {0}."
		/// </summary>
		// Token: 0x060017EE RID: 6126 RVA: 0x000556BC File Offset: 0x000538BC
		internal static string ODataVersionChecker_StreamPropertiesNotSupported(object p0)
		{
			return TextRes.GetString("ODataVersionChecker_StreamPropertiesNotSupported", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The entity property mapping specified on type '{0}' is only supported in version {1} of the OData protocol and higher versions. It is not supported in version {2}."
		/// </summary>
		// Token: 0x060017EF RID: 6127 RVA: 0x000556E0 File Offset: 0x000538E0
		internal static string ODataVersionChecker_EpmVersionNotSupported(object p0, object p1, object p2)
		{
			return TextRes.GetString("ODataVersionChecker_EpmVersionNotSupported", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "Version 3.0 of the OData protocol is not supported by this library. Please use version 1.0 or 2.0 instead."
		/// </summary>
		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x060017F0 RID: 6128 RVA: 0x0005570B File Offset: 0x0005390B
		internal static string ODataVersionChecker_ProtocolVersion3IsNotSupported
		{
			get
			{
				return TextRes.GetString("ODataVersionChecker_ProtocolVersion3IsNotSupported");
			}
		}

		/// <summary>
		/// A string like "Geography and Geometry types are only supported in version 3.0 of the OData protocol and higher versions. They are not supported in version {0}."
		/// </summary>
		// Token: 0x060017F1 RID: 6129 RVA: 0x00055718 File Offset: 0x00053918
		internal static string ODataVersionChecker_GeographyAndGeometryNotSupported(object p0)
		{
			return TextRes.GetString("ODataVersionChecker_GeographyAndGeometryNotSupported", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An ODataCollectionStart with a 'null' name was passed to the ATOM collection writer. In ATOM, an ODataCollectionStart cannot have a 'null' name."
		/// </summary>
		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x060017F2 RID: 6130 RVA: 0x0005573B File Offset: 0x0005393B
		internal static string ODataAtomCollectionWriter_CollectionNameMustNotBeNull
		{
			get
			{
				return TextRes.GetString("ODataAtomCollectionWriter_CollectionNameMustNotBeNull");
			}
		}

		/// <summary>
		/// A string like "The startEntryXmlCustomizationCallback set in ODataMessageWriterSettings.EnableWcfDataServicesClientBehavior can never return the same XmlWriter instance that was provided in its parameter."
		/// </summary>
		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x060017F3 RID: 6131 RVA: 0x00055747 File Offset: 0x00053947
		internal static string ODataAtomWriter_StartEntryXmlCustomizationCallbackReturnedSameInstance
		{
			get
			{
				return TextRes.GetString("ODataAtomWriter_StartEntryXmlCustomizationCallbackReturnedSameInstance");
			}
		}

		/// <summary>
		/// A string like "A null value was detected in the 'AtomEntryMetadata.Authors' enumerable; the author metadata does not support null values."
		/// </summary>
		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x060017F4 RID: 6132 RVA: 0x00055753 File Offset: 0x00053953
		internal static string ODataAtomWriterMetadataUtils_AuthorMetadataMustNotContainNull
		{
			get
			{
				return TextRes.GetString("ODataAtomWriterMetadataUtils_AuthorMetadataMustNotContainNull");
			}
		}

		/// <summary>
		/// A string like "A null value was detected in the 'AtomEntryMetadata.Categories' enumerable; the category metadata does not support null values."
		/// </summary>
		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x060017F5 RID: 6133 RVA: 0x0005575F File Offset: 0x0005395F
		internal static string ODataAtomWriterMetadataUtils_CategoryMetadataMustNotContainNull
		{
			get
			{
				return TextRes.GetString("ODataAtomWriterMetadataUtils_CategoryMetadataMustNotContainNull");
			}
		}

		/// <summary>
		/// A string like "A null value was detected in the 'AtomEntryMetadata.Contributors' enumerable; the contributor metadata does not support null values."
		/// </summary>
		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x060017F6 RID: 6134 RVA: 0x0005576B File Offset: 0x0005396B
		internal static string ODataAtomWriterMetadataUtils_ContributorMetadataMustNotContainNull
		{
			get
			{
				return TextRes.GetString("ODataAtomWriterMetadataUtils_ContributorMetadataMustNotContainNull");
			}
		}

		/// <summary>
		/// A string like "A null value was detected in the 'AtomEntryMetadata.Links' enumerable; the link metadata does not support null values."
		/// </summary>
		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x060017F7 RID: 6135 RVA: 0x00055777 File Offset: 0x00053977
		internal static string ODataAtomWriterMetadataUtils_LinkMetadataMustNotContainNull
		{
			get
			{
				return TextRes.GetString("ODataAtomWriterMetadataUtils_LinkMetadataMustNotContainNull");
			}
		}

		/// <summary>
		/// A string like "The 'AtomLinkMetadata.Href' property is required and cannot be null."
		/// </summary>
		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x060017F8 RID: 6136 RVA: 0x00055783 File Offset: 0x00053983
		internal static string ODataAtomWriterMetadataUtils_LinkMustSpecifyHref
		{
			get
			{
				return TextRes.GetString("ODataAtomWriterMetadataUtils_LinkMustSpecifyHref");
			}
		}

		/// <summary>
		/// A string like "The 'AtomCategoryMetadata.Term' property is required and cannot be null."
		/// </summary>
		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x060017F9 RID: 6137 RVA: 0x0005578F File Offset: 0x0005398F
		internal static string ODataAtomWriterMetadataUtils_CategoryMustSpecifyTerm
		{
			get
			{
				return TextRes.GetString("ODataAtomWriterMetadataUtils_CategoryMustSpecifyTerm");
			}
		}

		/// <summary>
		/// A string like "The '{0}' value for the href of a link, which was either specified or computed, does not match the '{1}' value specified in the metadata of the link. When an href is specified in metadata, the href values must match."
		/// </summary>
		// Token: 0x060017FA RID: 6138 RVA: 0x0005579C File Offset: 0x0005399C
		internal static string ODataAtomWriterMetadataUtils_LinkHrefsMustMatch(object p0, object p1)
		{
			return TextRes.GetString("ODataAtomWriterMetadataUtils_LinkHrefsMustMatch", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The '{0}' value for the title of a link, which was either specified or computed, does not match the '{1}' value specified in the metadata of the link. When a title is specified in metadata, the titles must match."
		/// </summary>
		// Token: 0x060017FB RID: 6139 RVA: 0x000557C4 File Offset: 0x000539C4
		internal static string ODataAtomWriterMetadataUtils_LinkTitlesMustMatch(object p0, object p1)
		{
			return TextRes.GetString("ODataAtomWriterMetadataUtils_LinkTitlesMustMatch", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The '{0}' value for the relation of a link, which was either specified or computed, does not match the '{1}' value specified in the metadata of the link. When a relation is specified in metadata, the relations must match."
		/// </summary>
		// Token: 0x060017FC RID: 6140 RVA: 0x000557EC File Offset: 0x000539EC
		internal static string ODataAtomWriterMetadataUtils_LinkRelationsMustMatch(object p0, object p1)
		{
			return TextRes.GetString("ODataAtomWriterMetadataUtils_LinkRelationsMustMatch", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The '{0}' value for the media type of a link, which was either specified or computed, does not match the '{1}' value specified in the metadata of the link. If a media type is specified in metadata, the media types must match."
		/// </summary>
		// Token: 0x060017FD RID: 6141 RVA: 0x00055814 File Offset: 0x00053A14
		internal static string ODataAtomWriterMetadataUtils_LinkMediaTypesMustMatch(object p0, object p1)
		{
			return TextRes.GetString("ODataAtomWriterMetadataUtils_LinkMediaTypesMustMatch", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "An annotation of type string was expected for the '{{http://schemas.microsoft.com/ado/2007/08/dataservices/metadata}}:{0}' annotation, but an annotation of type '{1}' was found."
		/// </summary>
		// Token: 0x060017FE RID: 6142 RVA: 0x0005583C File Offset: 0x00053A3C
		internal static string ODataAtomWriterMetadataUtils_InvalidAnnotationValue(object p0, object p1)
		{
			return TextRes.GetString("ODataAtomWriterMetadataUtils_InvalidAnnotationValue", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The 'AtomCategoriesMetadata.Href' property can only be set when no other property is set. When the 'Href' property is not null, the categories cannot have any 'Fixed' or 'Scheme' values, and the 'Categories' collection must be null or empty."
		/// </summary>
		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x060017FF RID: 6143 RVA: 0x00055863 File Offset: 0x00053A63
		internal static string ODataAtomWriterMetadataUtils_CategoriesHrefWithOtherValues
		{
			get
			{
				return TextRes.GetString("ODataAtomWriterMetadataUtils_CategoriesHrefWithOtherValues");
			}
		}

		/// <summary>
		/// A string like "The '{0}' value for the term of a category, which was either specified or computed, does not match the value '{1}' specified in the ATOM metadata of the category. When a term is specified in Atom metadata, the terms must match."
		/// </summary>
		// Token: 0x06001800 RID: 6144 RVA: 0x00055870 File Offset: 0x00053A70
		internal static string ODataAtomWriterMetadataUtils_CategoryTermsMustMatch(object p0, object p1)
		{
			return TextRes.GetString("ODataAtomWriterMetadataUtils_CategoryTermsMustMatch", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The '{0}' value for the scheme of a category, which was either specified or computed, does not match the value '{1}' specified in the ATOM metadata of the category. When a scheme is specified in Atom metadata, the schemes must match."
		/// </summary>
		// Token: 0x06001801 RID: 6145 RVA: 0x00055898 File Offset: 0x00053A98
		internal static string ODataAtomWriterMetadataUtils_CategorySchemesMustMatch(object p0, object p1)
		{
			return TextRes.GetString("ODataAtomWriterMetadataUtils_CategorySchemesMustMatch", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The text kind '{1}' specified by the atom metadata property '{0}' conflicts with the text kind '{2}' mapped to this property by using entity property mapping. When both the metadata and the entity property mapping specify text kinds, those text kinds must be equal."
		/// </summary>
		// Token: 0x06001802 RID: 6146 RVA: 0x000558C0 File Offset: 0x00053AC0
		internal static string ODataAtomMetadataEpmMerge_TextKindConflict(object p0, object p1, object p2)
		{
			return TextRes.GetString("ODataAtomMetadataEpmMerge_TextKindConflict", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "The value '{1}' specified by the atom metadata property '{0}' conflicts with the value '{2}' mapped to this property by using entity property mapping. When both the metadata and the entity property mapping specify a value, these values must be equal."
		/// </summary>
		// Token: 0x06001803 RID: 6147 RVA: 0x000558EC File Offset: 0x00053AEC
		internal static string ODataAtomMetadataEpmMerge_TextValueConflict(object p0, object p1, object p2)
		{
			return TextRes.GetString("ODataAtomMetadataEpmMerge_TextValueConflict", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "The ODataMessageWriter has already been used to write a message payload. An ODataMessageWriter can only be used once to write a payload for a given message."
		/// </summary>
		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06001804 RID: 6148 RVA: 0x00055917 File Offset: 0x00053B17
		internal static string ODataMessageWriter_WriterAlreadyUsed
		{
			get
			{
				return TextRes.GetString("ODataMessageWriter_WriterAlreadyUsed");
			}
		}

		/// <summary>
		/// A string like "The content type '{0}' is not supported when writing raw values."
		/// </summary>
		// Token: 0x06001805 RID: 6149 RVA: 0x00055924 File Offset: 0x00053B24
		internal static string ODataMessageWriter_InvalidContentTypeForWritingRawValue(object p0)
		{
			return TextRes.GetString("ODataMessageWriter_InvalidContentTypeForWritingRawValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Top-level entity reference link collection payloads are not allowed in requests."
		/// </summary>
		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06001806 RID: 6150 RVA: 0x00055947 File Offset: 0x00053B47
		internal static string ODataMessageWriter_EntityReferenceLinksInRequestNotAllowed
		{
			get
			{
				return TextRes.GetString("ODataMessageWriter_EntityReferenceLinksInRequestNotAllowed");
			}
		}

		/// <summary>
		/// A string like "An error cannot be written to a request payload. Errors are only supported in responses."
		/// </summary>
		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x06001807 RID: 6151 RVA: 0x00055953 File Offset: 0x00053B53
		internal static string ODataMessageWriter_ErrorPayloadInRequest
		{
			get
			{
				return TextRes.GetString("ODataMessageWriter_ErrorPayloadInRequest");
			}
		}

		/// <summary>
		/// A string like "A service document cannot be written to request payloads. Service documents are only supported in responses."
		/// </summary>
		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06001808 RID: 6152 RVA: 0x0005595F File Offset: 0x00053B5F
		internal static string ODataMessageWriter_ServiceDocumentInRequest
		{
			get
			{
				return TextRes.GetString("ODataMessageWriter_ServiceDocumentInRequest");
			}
		}

		/// <summary>
		/// A string like "A metadata document cannot be written to request payloads. Metadata documents are only supported in responses."
		/// </summary>
		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06001809 RID: 6153 RVA: 0x0005596B File Offset: 0x00053B6B
		internal static string ODataMessageWriter_MetadataDocumentInRequest
		{
			get
			{
				return TextRes.GetString("ODataMessageWriter_MetadataDocumentInRequest");
			}
		}

		/// <summary>
		/// A string like "Cannot write the value 'null' in raw format."
		/// </summary>
		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x0600180A RID: 6154 RVA: 0x00055977 File Offset: 0x00053B77
		internal static string ODataMessageWriter_CannotWriteNullInRawFormat
		{
			get
			{
				return TextRes.GetString("ODataMessageWriter_CannotWriteNullInRawFormat");
			}
		}

		/// <summary>
		/// A string like "Cannot set message headers for the invalid payload kind '{0}'."
		/// </summary>
		// Token: 0x0600180B RID: 6155 RVA: 0x00055984 File Offset: 0x00053B84
		internal static string ODataMessageWriter_CannotSetHeadersWithInvalidPayloadKind(object p0)
		{
			return TextRes.GetString("ODataMessageWriter_CannotSetHeadersWithInvalidPayloadKind", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The payload kind '{0}' used in the last call to ODataUtils.SetHeadersForPayload is incompatible with the payload being written, which is of kind '{1}'."
		/// </summary>
		// Token: 0x0600180C RID: 6156 RVA: 0x000559A8 File Offset: 0x00053BA8
		internal static string ODataMessageWriter_IncompatiblePayloadKinds(object p0, object p1)
		{
			return TextRes.GetString("ODataMessageWriter_IncompatiblePayloadKinds", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The stream property '{0}' cannot be written to the payload as a top level property."
		/// </summary>
		// Token: 0x0600180D RID: 6157 RVA: 0x000559D0 File Offset: 0x00053BD0
		internal static string ODataMessageWriter_CannotWriteStreamPropertyAsTopLevelProperty(object p0)
		{
			return TextRes.GetString("ODataMessageWriter_CannotWriteStreamPropertyAsTopLevelProperty", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The ODataMessageWriter.WriteProperty method was called with an owning type '{0}' of kind '{1}'. The owning type of a property can only be of kind Complex or Entity."
		/// </summary>
		// Token: 0x0600180E RID: 6158 RVA: 0x000559F4 File Offset: 0x00053BF4
		internal static string ODataMessageWriter_InvalidPropertyOwningType(object p0, object p1)
		{
			return TextRes.GetString("ODataMessageWriter_InvalidPropertyOwningType", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The ODataMessageWriter.WriteProperty method was called with a producing function import with return type '{0}'. The producing function import for property payloads must return type which is either a primitive, complex, primitive collection of complex collection type."
		/// </summary>
		// Token: 0x0600180F RID: 6159 RVA: 0x00055A1C File Offset: 0x00053C1C
		internal static string ODataMessageWriter_InvalidPropertyProducingFunctionImport(object p0)
		{
			return TextRes.GetString("ODataMessageWriter_InvalidPropertyProducingFunctionImport", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The WriteError method or the WriteErrorAsync method on the ODataMessageWriter has already been called to write an error payload. Only a single error payload can be written with each ODataMessageWriter instance."
		/// </summary>
		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06001810 RID: 6160 RVA: 0x00055A3F File Offset: 0x00053C3F
		internal static string ODataMessageWriter_WriteErrorAlreadyCalled
		{
			get
			{
				return TextRes.GetString("ODataMessageWriter_WriteErrorAlreadyCalled");
			}
		}

		/// <summary>
		/// A string like "The WriteError method or the WriteErrorAsync method on ODataMessageWriter cannot be called after the WriteValue method or the WriteValueAsync method is called. In OData, writing an in-stream error for raw values is not supported."
		/// </summary>
		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06001811 RID: 6161 RVA: 0x00055A4B File Offset: 0x00053C4B
		internal static string ODataMessageWriter_CannotWriteInStreamErrorForRawValues
		{
			get
			{
				return TextRes.GetString("ODataMessageWriter_CannotWriteInStreamErrorForRawValues");
			}
		}

		/// <summary>
		/// A string like "No model was specified in the ODataMessageWriterSettings; a model has to be provided in the ODataMessageWriterSettings in order to write a metadata document."
		/// </summary>
		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06001812 RID: 6162 RVA: 0x00055A57 File Offset: 0x00053C57
		internal static string ODataMessageWriter_CannotWriteMetadataWithoutModel
		{
			get
			{
				return TextRes.GetString("ODataMessageWriter_CannotWriteMetadataWithoutModel");
			}
		}

		/// <summary>
		/// A string like "No model was specified in the ODataMessageWriterSettings; a model has to be provided in the ODataMessageWriterSettings when CreateODataParameterWriter is called with a non-null function import."
		/// </summary>
		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06001813 RID: 6163 RVA: 0x00055A63 File Offset: 0x00053C63
		internal static string ODataMessageWriter_CannotSpecifyFunctionImportWithoutModel
		{
			get
			{
				return TextRes.GetString("ODataMessageWriter_CannotSpecifyFunctionImportWithoutModel");
			}
		}

		/// <summary>
		/// A string like "The navigation property named '{0}' given to ODataMessageWriter.WriteEntityReferenceLinks represents a singleton property. When writing multiple entity reference links, the navigation property must be a collection."
		/// </summary>
		// Token: 0x06001814 RID: 6164 RVA: 0x00055A70 File Offset: 0x00053C70
		internal static string ODataMessageWriter_EntityReferenceLinksWithSingletonNavPropNotAllowed(object p0)
		{
			return TextRes.GetString("ODataMessageWriter_EntityReferenceLinksWithSingletonNavPropNotAllowed", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A JsonPaddingFunctionName was specified, but the content-type '{0}' is not supported with Json Padding."
		/// </summary>
		// Token: 0x06001815 RID: 6165 RVA: 0x00055A94 File Offset: 0x00053C94
		internal static string ODataMessageWriter_JsonPaddingOnInvalidContentType(object p0)
		{
			return TextRes.GetString("ODataMessageWriter_JsonPaddingOnInvalidContentType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The type '{0}' specified as the collection's item type is not primitive or complex. An ODataCollectionWriter can only write collections of primitive or complex values."
		/// </summary>
		// Token: 0x06001816 RID: 6166 RVA: 0x00055AB8 File Offset: 0x00053CB8
		internal static string ODataMessageWriter_NonCollectionType(object p0)
		{
			return TextRes.GetString("ODataMessageWriter_NonCollectionType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Both startEntryXmlCustomizationCallback and endEntryXmlCustomizationCallback must be either null or non-null."
		/// </summary>
		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06001817 RID: 6167 RVA: 0x00055ADB File Offset: 0x00053CDB
		internal static string ODataMessageWriterSettings_MessageWriterSettingsXmlCustomizationCallbacksMustBeSpecifiedBoth
		{
			get
			{
				return TextRes.GetString("ODataMessageWriterSettings_MessageWriterSettingsXmlCustomizationCallbacksMustBeSpecifiedBoth");
			}
		}

		/// <summary>
		/// A string like "Cannot create an ODataCollectionWriter for ODataFormat.{0}. Only ODataFormat.PlainXml and ODataFormat.Json are supported."
		/// </summary>
		// Token: 0x06001818 RID: 6168 RVA: 0x00055AE8 File Offset: 0x00053CE8
		internal static string ODataCollectionWriter_CannotCreateCollectionWriterForFormat(object p0)
		{
			return TextRes.GetString("ODataCollectionWriter_CannotCreateCollectionWriterForFormat", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Cannot transition from state '{0}' to state '{1}'. The only valid actions in state '{0}' are to write the collection or to write nothing at all."
		/// </summary>
		// Token: 0x06001819 RID: 6169 RVA: 0x00055B0C File Offset: 0x00053D0C
		internal static string ODataCollectionWriterCore_InvalidTransitionFromStart(object p0, object p1)
		{
			return TextRes.GetString("ODataCollectionWriterCore_InvalidTransitionFromStart", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Cannot transition from state '{0}' to state '{1}'. The only valid actions in state '{0}' are to write an item or to write the end of the collection."
		/// </summary>
		// Token: 0x0600181A RID: 6170 RVA: 0x00055B34 File Offset: 0x00053D34
		internal static string ODataCollectionWriterCore_InvalidTransitionFromCollection(object p0, object p1)
		{
			return TextRes.GetString("ODataCollectionWriterCore_InvalidTransitionFromCollection", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Cannot transition from state '{0}' to state '{1}'. The only valid actions in state '{0}' are to write an item or the end of the collection."
		/// </summary>
		// Token: 0x0600181B RID: 6171 RVA: 0x00055B5C File Offset: 0x00053D5C
		internal static string ODataCollectionWriterCore_InvalidTransitionFromItem(object p0, object p1)
		{
			return TextRes.GetString("ODataCollectionWriterCore_InvalidTransitionFromItem", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "ODataCollectionWriter.WriteEnd was called in an invalid state ('{0}'); WriteEnd is only supported in states 'Start', 'Collection', and 'Item'."
		/// </summary>
		// Token: 0x0600181C RID: 6172 RVA: 0x00055B84 File Offset: 0x00053D84
		internal static string ODataCollectionWriterCore_WriteEndCalledInInvalidState(object p0)
		{
			return TextRes.GetString("ODataCollectionWriterCore_WriteEndCalledInInvalidState", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A synchronous operation was called on an asynchronous collection writer. All calls on a collection writer instance must be either synchronous or asynchronous."
		/// </summary>
		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x0600181D RID: 6173 RVA: 0x00055BA7 File Offset: 0x00053DA7
		internal static string ODataCollectionWriterCore_SyncCallOnAsyncWriter
		{
			get
			{
				return TextRes.GetString("ODataCollectionWriterCore_SyncCallOnAsyncWriter");
			}
		}

		/// <summary>
		/// A string like "An asynchronous operation was called on a synchronous collection writer. All calls on a collection writer instance must be either synchronous or asynchronous."
		/// </summary>
		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x0600181E RID: 6174 RVA: 0x00055BB3 File Offset: 0x00053DB3
		internal static string ODataCollectionWriterCore_AsyncCallOnSyncWriter
		{
			get
			{
				return TextRes.GetString("ODataCollectionWriterCore_AsyncCallOnSyncWriter");
			}
		}

		/// <summary>
		/// A string like "An ODataCollectionStart with an empty name was passed to the collection writer. An ODataCollectionStart cannot have an empty name."
		/// </summary>
		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x0600181F RID: 6175 RVA: 0x00055BBF File Offset: 0x00053DBF
		internal static string ODataCollectionWriterCore_CollectionsMustNotHaveEmptyName
		{
			get
			{
				return TextRes.GetString("ODataCollectionWriterCore_CollectionsMustNotHaveEmptyName");
			}
		}

		/// <summary>
		/// A string like "A collection with name '{0}' is being written with producing function import name '{1}'. If the producing function import is specified the collection name must be either null or match the name of the function import."
		/// </summary>
		// Token: 0x06001820 RID: 6176 RVA: 0x00055BCC File Offset: 0x00053DCC
		internal static string ODataCollectionWriterCore_CollectionNameDoesntMatchFunctionImportName(object p0, object p1)
		{
			return TextRes.GetString("ODataCollectionWriterCore_CollectionNameDoesntMatchFunctionImportName", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The producing function import '{0}' specified for the collection writer returns type '{1}' which is not a collection of primitive or complex values. An ODataCollectionWriter can only write collections of primitive or complex values."
		/// </summary>
		// Token: 0x06001821 RID: 6177 RVA: 0x00055BF4 File Offset: 0x00053DF4
		internal static string ODataCollectionWriterCore_NonCollectionType(object p0, object p1)
		{
			return TextRes.GetString("ODataCollectionWriterCore_NonCollectionType", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "An invalid HTTP method '{0}' was detected for a query operation. Query operations only support the HTTP 'GET' method."
		/// </summary>
		// Token: 0x06001822 RID: 6178 RVA: 0x00055C1C File Offset: 0x00053E1C
		internal static string ODataBatch_InvalidHttpMethodForQueryOperation(object p0)
		{
			return TextRes.GetString("ODataBatch_InvalidHttpMethodForQueryOperation", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An invalid HTTP method '{0}' was detected for a request in a change set. Requests in change sets only support the HTTP methods 'POST', 'PUT', 'DELETE', 'MERGE', and 'PATCH'."
		/// </summary>
		// Token: 0x06001823 RID: 6179 RVA: 0x00055C40 File Offset: 0x00053E40
		internal static string ODataBatch_InvalidHttpMethodForChangeSetRequest(object p0)
		{
			return TextRes.GetString("ODataBatch_InvalidHttpMethodForChangeSetRequest", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The header with name '{0}' was not present in the header collection of the batch operation."
		/// </summary>
		// Token: 0x06001824 RID: 6180 RVA: 0x00055C64 File Offset: 0x00053E64
		internal static string ODataBatchOperationHeaderDictionary_KeyNotFound(object p0)
		{
			return TextRes.GetString("ODataBatchOperationHeaderDictionary_KeyNotFound", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Multiple headers with names that match '{0}', when using a case insensitive comparison, have been added. When case-insensitive header names are used, at most one header can be added for each name."
		/// </summary>
		// Token: 0x06001825 RID: 6181 RVA: 0x00055C88 File Offset: 0x00053E88
		internal static string ODataBatchOperationHeaderDictionary_DuplicateCaseInsensitiveKeys(object p0)
		{
			return TextRes.GetString("ODataBatchOperationHeaderDictionary_DuplicateCaseInsensitiveKeys", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Writing an in-stream error is not supported when writing a parameter payload."
		/// </summary>
		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06001826 RID: 6182 RVA: 0x00055CAB File Offset: 0x00053EAB
		internal static string ODataParameterWriter_InStreamErrorNotSupported
		{
			get
			{
				return TextRes.GetString("ODataParameterWriter_InStreamErrorNotSupported");
			}
		}

		/// <summary>
		/// A string like "CreateParameterWriter was called on a response message. A parameter payload is only allowed in a request message."
		/// </summary>
		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06001827 RID: 6183 RVA: 0x00055CB7 File Offset: 0x00053EB7
		internal static string ODataParameterWriter_CannotCreateParameterWriterOnResponseMessage
		{
			get
			{
				return TextRes.GetString("ODataParameterWriter_CannotCreateParameterWriterOnResponseMessage");
			}
		}

		/// <summary>
		/// A string like "A synchronous operation was called on an asynchronous parameter writer. All calls on a parameter writer instance must be either synchronous or asynchronous."
		/// </summary>
		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06001828 RID: 6184 RVA: 0x00055CC3 File Offset: 0x00053EC3
		internal static string ODataParameterWriterCore_SyncCallOnAsyncWriter
		{
			get
			{
				return TextRes.GetString("ODataParameterWriterCore_SyncCallOnAsyncWriter");
			}
		}

		/// <summary>
		/// A string like "An asynchronous operation was called on a synchronous parameter writer. All calls on a parameter writer instance must be either synchronous or asynchronous."
		/// </summary>
		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06001829 RID: 6185 RVA: 0x00055CCF File Offset: 0x00053ECF
		internal static string ODataParameterWriterCore_AsyncCallOnSyncWriter
		{
			get
			{
				return TextRes.GetString("ODataParameterWriterCore_AsyncCallOnSyncWriter");
			}
		}

		/// <summary>
		/// A string like "WriteStart can only be called once, and it must be called before writing anything else."
		/// </summary>
		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x0600182A RID: 6186 RVA: 0x00055CDB File Offset: 0x00053EDB
		internal static string ODataParameterWriterCore_CannotWriteStart
		{
			get
			{
				return TextRes.GetString("ODataParameterWriterCore_CannotWriteStart");
			}
		}

		/// <summary>
		/// A string like "WriteValue and CreateCollectionWriter can only be called after WriteStart and before WriteEnd; they cannot be called until the previously created sub-writer is completed."
		/// </summary>
		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x0600182B RID: 6187 RVA: 0x00055CE7 File Offset: 0x00053EE7
		internal static string ODataParameterWriterCore_CannotWriteParameter
		{
			get
			{
				return TextRes.GetString("ODataParameterWriterCore_CannotWriteParameter");
			}
		}

		/// <summary>
		/// A string like "WriteEnd can only be called after WriteStart and after the previously created sub-writer has completed."
		/// </summary>
		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x0600182C RID: 6188 RVA: 0x00055CF3 File Offset: 0x00053EF3
		internal static string ODataParameterWriterCore_CannotWriteEnd
		{
			get
			{
				return TextRes.GetString("ODataParameterWriterCore_CannotWriteEnd");
			}
		}

		/// <summary>
		/// A string like "The writer is in either the 'Error' or 'Completed' state. No further writes can be performed on this writer."
		/// </summary>
		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x0600182D RID: 6189 RVA: 0x00055CFF File Offset: 0x00053EFF
		internal static string ODataParameterWriterCore_CannotWriteInErrorOrCompletedState
		{
			get
			{
				return TextRes.GetString("ODataParameterWriterCore_CannotWriteInErrorOrCompletedState");
			}
		}

		/// <summary>
		/// A string like "The parameter '{0}' has already been written. Duplicate parameter names are not allowed in the parameter payload."
		/// </summary>
		// Token: 0x0600182E RID: 6190 RVA: 0x00055D0C File Offset: 0x00053F0C
		internal static string ODataParameterWriterCore_DuplicatedParameterNameNotAllowed(object p0)
		{
			return TextRes.GetString("ODataParameterWriterCore_DuplicatedParameterNameNotAllowed", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The parameter '{0}' is of Edm type kind '{1}'. You cannot call WriteValue on a parameter that is not of Edm type kinds 'Primitive' or 'Complex'."
		/// </summary>
		// Token: 0x0600182F RID: 6191 RVA: 0x00055D30 File Offset: 0x00053F30
		internal static string ODataParameterWriterCore_CannotWriteValueOnNonValueTypeKind(object p0, object p1)
		{
			return TextRes.GetString("ODataParameterWriterCore_CannotWriteValueOnNonValueTypeKind", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The value for parameter '{0}' is of type '{1}'. WriteValue can only write null, ODataComplexValue and primitive types that are not Stream type."
		/// </summary>
		// Token: 0x06001830 RID: 6192 RVA: 0x00055D58 File Offset: 0x00053F58
		internal static string ODataParameterWriterCore_CannotWriteValueOnNonSupportedValueType(object p0, object p1)
		{
			return TextRes.GetString("ODataParameterWriterCore_CannotWriteValueOnNonSupportedValueType", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The parameter '{0}' is of Edm type kind '{1}'. You cannot call CreateCollectionWriter on a parameter that is not of Edm type kind 'Collection'."
		/// </summary>
		// Token: 0x06001831 RID: 6193 RVA: 0x00055D80 File Offset: 0x00053F80
		internal static string ODataParameterWriterCore_CannotCreateCollectionWriterOnNonCollectionTypeKind(object p0, object p1)
		{
			return TextRes.GetString("ODataParameterWriterCore_CannotCreateCollectionWriterOnNonCollectionTypeKind", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The name '{0}' is not a recognized parameter name for function import '{1}'."
		/// </summary>
		// Token: 0x06001832 RID: 6194 RVA: 0x00055DA8 File Offset: 0x00053FA8
		internal static string ODataParameterWriterCore_ParameterNameNotFoundInFunctionImport(object p0, object p1)
		{
			return TextRes.GetString("ODataParameterWriterCore_ParameterNameNotFoundInFunctionImport", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The parameters {0} of the function import '{1}' could not be found when writing the parameter payload. All parameters present in the function import must be written to the parameter payload."
		/// </summary>
		// Token: 0x06001833 RID: 6195 RVA: 0x00055DD0 File Offset: 0x00053FD0
		internal static string ODataParameterWriterCore_MissingParameterInParameterPayload(object p0, object p1)
		{
			return TextRes.GetString("ODataParameterWriterCore_MissingParameterInParameterPayload", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "ODataBatchWriter.Flush or ODataBatchWriter.FlushAsync was called while a stream being used to write operation content, obtained from the operation message by using GetStream or GetStreamAsync, was still active. This is not allowed. ODataBatchWriter.Flush or ODataBatchWriter.FlushAsync can only be called when an active stream for the operation content does not exist."
		/// </summary>
		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06001834 RID: 6196 RVA: 0x00055DF7 File Offset: 0x00053FF7
		internal static string ODataBatchWriter_FlushOrFlushAsyncCalledInStreamRequestedState
		{
			get
			{
				return TextRes.GetString("ODataBatchWriter_FlushOrFlushAsyncCalledInStreamRequestedState");
			}
		}

		/// <summary>
		/// A string like "An invalid method call on ODataBatchWriter was detected. You cannot call ODataBatchWriter.WriteEndBatch with an active change set; you must first call ODataBatchWriter.WriteEndChangeset."
		/// </summary>
		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06001835 RID: 6197 RVA: 0x00055E03 File Offset: 0x00054003
		internal static string ODataBatchWriter_CannotCompleteBatchWithActiveChangeSet
		{
			get
			{
				return TextRes.GetString("ODataBatchWriter_CannotCompleteBatchWithActiveChangeSet");
			}
		}

		/// <summary>
		/// A string like "An invalid method call on ODataBatchWriter was detected. You cannot call ODataBatchWriter.WriteStartChangeset with an active change set; you must first call ODataBatchWriter.WriteEndChangeset."
		/// </summary>
		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06001836 RID: 6198 RVA: 0x00055E0F File Offset: 0x0005400F
		internal static string ODataBatchWriter_CannotStartChangeSetWithActiveChangeSet
		{
			get
			{
				return TextRes.GetString("ODataBatchWriter_CannotStartChangeSetWithActiveChangeSet");
			}
		}

		/// <summary>
		/// A string like "An invalid method call on ODataBatchWriter was detected. You cannot call ODataBatchWriter.WriteEndChangeset without an active change set; you must first call ODataBatchWriter.WriteStartChangeset."
		/// </summary>
		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06001837 RID: 6199 RVA: 0x00055E1B File Offset: 0x0005401B
		internal static string ODataBatchWriter_CannotCompleteChangeSetWithoutActiveChangeSet
		{
			get
			{
				return TextRes.GetString("ODataBatchWriter_CannotCompleteChangeSetWithoutActiveChangeSet");
			}
		}

		/// <summary>
		/// A string like "An invalid method call on ODataBatchWriter was detected. After creating the writer, the only valid methods are ODataBatchWriter.WriteStartBatch and ODataBatchWriter.FlushAsync."
		/// </summary>
		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06001838 RID: 6200 RVA: 0x00055E27 File Offset: 0x00054027
		internal static string ODataBatchWriter_InvalidTransitionFromStart
		{
			get
			{
				return TextRes.GetString("ODataBatchWriter_InvalidTransitionFromStart");
			}
		}

		/// <summary>
		/// A string like "An invalid method call on ODataBatchWriter was detected. After calling WriteStartBatch, the only valid methods on ODataBatchWriter are WriteStartChangeset, CreateOperationRequestMessage, CreateOperationResponseMessage, WriteEndBatch, and FlushAsync."
		/// </summary>
		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06001839 RID: 6201 RVA: 0x00055E33 File Offset: 0x00054033
		internal static string ODataBatchWriter_InvalidTransitionFromBatchStarted
		{
			get
			{
				return TextRes.GetString("ODataBatchWriter_InvalidTransitionFromBatchStarted");
			}
		}

		/// <summary>
		/// A string like "An invalid method call on ODataBatchWriter was detected. After calling WriteStartChangeset, the only valid methods on ODataBatchWriter are CreateOperationRequestMessage, CreateOperationResponseMessage, WriteEndChangeset, and FlushAsync."
		/// </summary>
		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x0600183A RID: 6202 RVA: 0x00055E3F File Offset: 0x0005403F
		internal static string ODataBatchWriter_InvalidTransitionFromChangeSetStarted
		{
			get
			{
				return TextRes.GetString("ODataBatchWriter_InvalidTransitionFromChangeSetStarted");
			}
		}

		/// <summary>
		/// A string like "An invalid method call on ODataBatchWriter was detected. After calling CreateOperationRequestMessage or CreateOperationResponseMessage, the only valid methods on ODataBatchWriter are WriteStartChangeset, WriteEndChangeset, WriteEndBatch, and FlushAsync."
		/// </summary>
		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x0600183B RID: 6203 RVA: 0x00055E4B File Offset: 0x0005404B
		internal static string ODataBatchWriter_InvalidTransitionFromOperationCreated
		{
			get
			{
				return TextRes.GetString("ODataBatchWriter_InvalidTransitionFromOperationCreated");
			}
		}

		/// <summary>
		/// A string like "An invalid method call on ODataBatchWriter was detected. You cannot use the batch writer while another writer is writing the content of an operation. Dispose the stream for the operation before continuing to use the ODataBatchWriter."
		/// </summary>
		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x0600183C RID: 6204 RVA: 0x00055E57 File Offset: 0x00054057
		internal static string ODataBatchWriter_InvalidTransitionFromOperationContentStreamRequested
		{
			get
			{
				return TextRes.GetString("ODataBatchWriter_InvalidTransitionFromOperationContentStreamRequested");
			}
		}

		/// <summary>
		/// A string like "An invalid method call on ODataBatchWriter was detected. After writing the content of an operation, the only valid methods on ODataBatchWriter are CreateOperationRequestMessage, CreateOperationResponseMessage, WriteStartChangeset, WriteEndChangeset, WriteEndBatch and FlushAsync."
		/// </summary>
		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x0600183D RID: 6205 RVA: 0x00055E63 File Offset: 0x00054063
		internal static string ODataBatchWriter_InvalidTransitionFromOperationContentStreamDisposed
		{
			get
			{
				return TextRes.GetString("ODataBatchWriter_InvalidTransitionFromOperationContentStreamDisposed");
			}
		}

		/// <summary>
		/// A string like "An invalid method call on ODataBatchWriter was detected. After calling WriteEndChangeset, the only valid methods on ODataBatchWriter are CreateOperationRequestMessage, CreateOperationResponseMessage, WriteStartChangeset, WriteEndBatch, and FlushAsync."
		/// </summary>
		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x0600183E RID: 6206 RVA: 0x00055E6F File Offset: 0x0005406F
		internal static string ODataBatchWriter_InvalidTransitionFromChangeSetCompleted
		{
			get
			{
				return TextRes.GetString("ODataBatchWriter_InvalidTransitionFromChangeSetCompleted");
			}
		}

		/// <summary>
		/// A string like "An invalid method call on ODataBatchWriter was detected. You can only call ODataBatchWriter.FlushAsync after ODataBatchWriter.WriteEndBatch has been called."
		/// </summary>
		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x0600183F RID: 6207 RVA: 0x00055E7B File Offset: 0x0005407B
		internal static string ODataBatchWriter_InvalidTransitionFromBatchCompleted
		{
			get
			{
				return TextRes.GetString("ODataBatchWriter_InvalidTransitionFromBatchCompleted");
			}
		}

		/// <summary>
		/// A string like "When writing a batch response, you cannot create a batch operation request message."
		/// </summary>
		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06001840 RID: 6208 RVA: 0x00055E87 File Offset: 0x00054087
		internal static string ODataBatchWriter_CannotCreateRequestOperationWhenWritingResponse
		{
			get
			{
				return TextRes.GetString("ODataBatchWriter_CannotCreateRequestOperationWhenWritingResponse");
			}
		}

		/// <summary>
		/// A string like "When writing a batch request, you cannot create a batch operation response message."
		/// </summary>
		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06001841 RID: 6209 RVA: 0x00055E93 File Offset: 0x00054093
		internal static string ODataBatchWriter_CannotCreateResponseOperationWhenWritingRequest
		{
			get
			{
				return TextRes.GetString("ODataBatchWriter_CannotCreateResponseOperationWhenWritingRequest");
			}
		}

		/// <summary>
		/// A string like "The current batch message contains too many parts. Only batch messages with a maximum number of '{0}' query operations and change sets are allowed."
		/// </summary>
		// Token: 0x06001842 RID: 6210 RVA: 0x00055EA0 File Offset: 0x000540A0
		internal static string ODataBatchWriter_MaxBatchSizeExceeded(object p0)
		{
			return TextRes.GetString("ODataBatchWriter_MaxBatchSizeExceeded", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The current change set contains too many operations. Only change sets with a maximum number of '{0}' operations are allowed."
		/// </summary>
		// Token: 0x06001843 RID: 6211 RVA: 0x00055EC4 File Offset: 0x000540C4
		internal static string ODataBatchWriter_MaxChangeSetSizeExceeded(object p0)
		{
			return TextRes.GetString("ODataBatchWriter_MaxChangeSetSizeExceeded", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A synchronous operation was called on an asynchronous batch writer. Calls on a batch writer instance must be either all synchronous or all asynchronous."
		/// </summary>
		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06001844 RID: 6212 RVA: 0x00055EE7 File Offset: 0x000540E7
		internal static string ODataBatchWriter_SyncCallOnAsyncWriter
		{
			get
			{
				return TextRes.GetString("ODataBatchWriter_SyncCallOnAsyncWriter");
			}
		}

		/// <summary>
		/// A string like "An asynchronous operation was called on a synchronous batch writer. Calls on a batch writer instance must be either all synchronous or all asynchronous."
		/// </summary>
		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06001845 RID: 6213 RVA: 0x00055EF3 File Offset: 0x000540F3
		internal static string ODataBatchWriter_AsyncCallOnSyncWriter
		{
			get
			{
				return TextRes.GetString("ODataBatchWriter_AsyncCallOnSyncWriter");
			}
		}

		/// <summary>
		/// A string like "The content ID '{0}' was found more than once in the same change set. Content IDs have to be unique across all operations of a change set."
		/// </summary>
		// Token: 0x06001846 RID: 6214 RVA: 0x00055F00 File Offset: 0x00054100
		internal static string ODataBatchWriter_DuplicateContentIDsNotAllowed(object p0)
		{
			return TextRes.GetString("ODataBatchWriter_DuplicateContentIDsNotAllowed", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The WriteError and WriteErrorAsync methods on ODataMessageWriter cannot be called when a batch is being written by using ODataBatchWriter. In OData, writing an in-stream error for a batch payload is not supported."
		/// </summary>
		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06001847 RID: 6215 RVA: 0x00055F23 File Offset: 0x00054123
		internal static string ODataBatchWriter_CannotWriteInStreamErrorForBatch
		{
			get
			{
				return TextRes.GetString("ODataBatchWriter_CannotWriteInStreamErrorForBatch");
			}
		}

		/// <summary>
		/// A string like "The relative URI '{0}' was specified in a batch operation, but a base URI was not specified for the batch writer or batch reader."
		/// </summary>
		// Token: 0x06001848 RID: 6216 RVA: 0x00055F30 File Offset: 0x00054130
		internal static string ODataBatchUtils_RelativeUriUsedWithoutBaseUriSpecified(object p0)
		{
			return TextRes.GetString("ODataBatchUtils_RelativeUriUsedWithoutBaseUriSpecified", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The relative URI '{0}' was specified in a batch operation, but a base URI was not specified for the batch writer or batch reader. When the relative URI is a reference to a content ID, the content ID does not exist in the current change set."
		/// </summary>
		// Token: 0x06001849 RID: 6217 RVA: 0x00055F54 File Offset: 0x00054154
		internal static string ODataBatchUtils_RelativeUriStartingWithDollarUsedWithoutBaseUriSpecified(object p0)
		{
			return TextRes.GetString("ODataBatchUtils_RelativeUriStartingWithDollarUsedWithoutBaseUriSpecified", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An attempt to change the properties of the message or to retrieve the payload stream for the message has failed. Either the payload stream has already been requested or the processing of the message has been completed. In both cases, no more changes can be made to the message."
		/// </summary>
		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x0600184A RID: 6218 RVA: 0x00055F77 File Offset: 0x00054177
		internal static string ODataBatchOperationMessage_VerifyNotCompleted
		{
			get
			{
				return TextRes.GetString("ODataBatchOperationMessage_VerifyNotCompleted");
			}
		}

		/// <summary>
		/// A string like "Cannot access a closed stream."
		/// </summary>
		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x0600184B RID: 6219 RVA: 0x00055F83 File Offset: 0x00054183
		internal static string ODataBatchOperationStream_Disposed
		{
			get
			{
				return TextRes.GetString("ODataBatchOperationStream_Disposed");
			}
		}

		/// <summary>
		/// A string like "When reading a batch response, you cannot create a batch operation request message."
		/// </summary>
		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x0600184C RID: 6220 RVA: 0x00055F8F File Offset: 0x0005418F
		internal static string ODataBatchReader_CannotCreateRequestOperationWhenReadingResponse
		{
			get
			{
				return TextRes.GetString("ODataBatchReader_CannotCreateRequestOperationWhenReadingResponse");
			}
		}

		/// <summary>
		/// A string like "When reading a batch request, you cannot create a batch operation response message."
		/// </summary>
		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x0600184D RID: 6221 RVA: 0x00055F9B File Offset: 0x0005419B
		internal static string ODataBatchReader_CannotCreateResponseOperationWhenReadingRequest
		{
			get
			{
				return TextRes.GetString("ODataBatchReader_CannotCreateResponseOperationWhenReadingRequest");
			}
		}

		/// <summary>
		/// A string like "The method CreateOperationRequestMessage was called in state '{0}', which is not allowed. CreateOperationRequestMessage can only be called in state 'Operation'."
		/// </summary>
		// Token: 0x0600184E RID: 6222 RVA: 0x00055FA8 File Offset: 0x000541A8
		internal static string ODataBatchReader_InvalidStateForCreateOperationRequestMessage(object p0)
		{
			return TextRes.GetString("ODataBatchReader_InvalidStateForCreateOperationRequestMessage", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A request message for the operation has already been created. You cannot create a request message for the same operation multiple times."
		/// </summary>
		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x0600184F RID: 6223 RVA: 0x00055FCB File Offset: 0x000541CB
		internal static string ODataBatchReader_OperationRequestMessageAlreadyCreated
		{
			get
			{
				return TextRes.GetString("ODataBatchReader_OperationRequestMessageAlreadyCreated");
			}
		}

		/// <summary>
		/// A string like "A response message for the operation has already been created. You cannot create a response message for the same operation multiple times."
		/// </summary>
		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06001850 RID: 6224 RVA: 0x00055FD7 File Offset: 0x000541D7
		internal static string ODataBatchReader_OperationResponseMessageAlreadyCreated
		{
			get
			{
				return TextRes.GetString("ODataBatchReader_OperationResponseMessageAlreadyCreated");
			}
		}

		/// <summary>
		/// A string like "The method CreateOperationResponseMessage was called in state '{0}', which is not allowed. CreateOperationResponseMessage can only be called in state 'Operation'."
		/// </summary>
		// Token: 0x06001851 RID: 6225 RVA: 0x00055FE4 File Offset: 0x000541E4
		internal static string ODataBatchReader_InvalidStateForCreateOperationResponseMessage(object p0)
		{
			return TextRes.GetString("ODataBatchReader_InvalidStateForCreateOperationResponseMessage", new object[] { p0 });
		}

		/// <summary>
		/// A string like "You cannot use a batch reader while the stream for the content of an operation is still active. You must first dispose the operation stream before further calls to the batch reader are made."
		/// </summary>
		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06001852 RID: 6226 RVA: 0x00056007 File Offset: 0x00054207
		internal static string ODataBatchReader_CannotUseReaderWhileOperationStreamActive
		{
			get
			{
				return TextRes.GetString("ODataBatchReader_CannotUseReaderWhileOperationStreamActive");
			}
		}

		/// <summary>
		/// A string like "A synchronous operation was called on an asynchronous batch reader. Calls on a batch reader instance must be either all synchronous or all asynchronous."
		/// </summary>
		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06001853 RID: 6227 RVA: 0x00056013 File Offset: 0x00054213
		internal static string ODataBatchReader_SyncCallOnAsyncReader
		{
			get
			{
				return TextRes.GetString("ODataBatchReader_SyncCallOnAsyncReader");
			}
		}

		/// <summary>
		/// A string like "An asynchronous operation was called on a synchronous batch reader. Calls on a batch reader instance must be either all synchronous or all asynchronous."
		/// </summary>
		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06001854 RID: 6228 RVA: 0x0005601F File Offset: 0x0005421F
		internal static string ODataBatchReader_AsyncCallOnSyncReader
		{
			get
			{
				return TextRes.GetString("ODataBatchReader_AsyncCallOnSyncReader");
			}
		}

		/// <summary>
		/// A string like "ODataBatchReader.ReadAsync or ODataBatchReader.Read was called in an invalid state. No further calls can be made to the reader in state '{0}'."
		/// </summary>
		// Token: 0x06001855 RID: 6229 RVA: 0x0005602C File Offset: 0x0005422C
		internal static string ODataBatchReader_ReadOrReadAsyncCalledInInvalidState(object p0)
		{
			return TextRes.GetString("ODataBatchReader_ReadOrReadAsyncCalledInInvalidState", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The current batch message contains too many parts. A maximum number of '{0}' query operations and change sets are allowed in a batch message."
		/// </summary>
		// Token: 0x06001856 RID: 6230 RVA: 0x00056050 File Offset: 0x00054250
		internal static string ODataBatchReader_MaxBatchSizeExceeded(object p0)
		{
			return TextRes.GetString("ODataBatchReader_MaxBatchSizeExceeded", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The current change set contains too many operations. A maximum number of '{0}' operations are allowed in a change set."
		/// </summary>
		// Token: 0x06001857 RID: 6231 RVA: 0x00056074 File Offset: 0x00054274
		internal static string ODataBatchReader_MaxChangeSetSizeExceeded(object p0)
		{
			return TextRes.GetString("ODataBatchReader_MaxChangeSetSizeExceeded", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An operation was detected, but no message was created for it. You must create a message for every operation found in a batch or change set."
		/// </summary>
		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06001858 RID: 6232 RVA: 0x00056097 File Offset: 0x00054297
		internal static string ODataBatchReader_NoMessageWasCreatedForOperation
		{
			get
			{
				return TextRes.GetString("ODataBatchReader_NoMessageWasCreatedForOperation");
			}
		}

		/// <summary>
		/// A string like "The content ID '{0}' was found more than once in the same change set. Content IDs have to be unique across all operations of a change set."
		/// </summary>
		// Token: 0x06001859 RID: 6233 RVA: 0x000560A4 File Offset: 0x000542A4
		internal static string ODataBatchReader_DuplicateContentIDsNotAllowed(object p0)
		{
			return TextRes.GetString("ODataBatchReader_DuplicateContentIDsNotAllowed", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The message header '{0}' is invalid. The header value must be of the format '&lt;header name&gt;: &lt;header value&gt;'."
		/// </summary>
		// Token: 0x0600185A RID: 6234 RVA: 0x000560C8 File Offset: 0x000542C8
		internal static string ODataBatchReaderStream_InvalidHeaderSpecified(object p0)
		{
			return TextRes.GetString("ODataBatchReaderStream_InvalidHeaderSpecified", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The request line '{0}' is invalid. The request line at the start of each operation must be of the format 'HttpMethod RequestUrl HttpVersion'."
		/// </summary>
		// Token: 0x0600185B RID: 6235 RVA: 0x000560EC File Offset: 0x000542EC
		internal static string ODataBatchReaderStream_InvalidRequestLine(object p0)
		{
			return TextRes.GetString("ODataBatchReaderStream_InvalidRequestLine", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The response line '{0}' is invalid. The response line at the start of each operation must be of the format 'HttpVersion StatusCode StatusCodeString'."
		/// </summary>
		// Token: 0x0600185C RID: 6236 RVA: 0x00056110 File Offset: 0x00054310
		internal static string ODataBatchReaderStream_InvalidResponseLine(object p0)
		{
			return TextRes.GetString("ODataBatchReaderStream_InvalidResponseLine", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The HTTP version '{0}' used in a batch operation request or response is not valid. The value must be '{1}'."
		/// </summary>
		// Token: 0x0600185D RID: 6237 RVA: 0x00056134 File Offset: 0x00054334
		internal static string ODataBatchReaderStream_InvalidHttpVersionSpecified(object p0, object p1)
		{
			return TextRes.GetString("ODataBatchReaderStream_InvalidHttpVersionSpecified", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like " The HTTP status code '{0}' is invalid. An HTTP status code must be an integer value."
		/// </summary>
		// Token: 0x0600185E RID: 6238 RVA: 0x0005615C File Offset: 0x0005435C
		internal static string ODataBatchReaderStream_NonIntegerHttpStatusCode(object p0)
		{
			return TextRes.GetString("ODataBatchReaderStream_NonIntegerHttpStatusCode", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The 'Content-Type' header is missing. The 'Content-Type' header must be specified for each MIME part of a batch message."
		/// </summary>
		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x0600185F RID: 6239 RVA: 0x0005617F File Offset: 0x0005437F
		internal static string ODataBatchReaderStream_MissingContentTypeHeader
		{
			get
			{
				return TextRes.GetString("ODataBatchReaderStream_MissingContentTypeHeader");
			}
		}

		/// <summary>
		/// A string like "A missing or invalid '{0}' header was found. The '{0}' header must be specified for each batch operation, and its value must be '{1}'."
		/// </summary>
		// Token: 0x06001860 RID: 6240 RVA: 0x0005618C File Offset: 0x0005438C
		internal static string ODataBatchReaderStream_MissingOrInvalidContentEncodingHeader(object p0, object p1)
		{
			return TextRes.GetString("ODataBatchReaderStream_MissingOrInvalidContentEncodingHeader", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The '{0}' header value '{1}' is invalid. When this is the start of the change set, the value must be '{2}'; otherwise it must be '{3}'."
		/// </summary>
		// Token: 0x06001861 RID: 6241 RVA: 0x000561B4 File Offset: 0x000543B4
		internal static string ODataBatchReaderStream_InvalidContentTypeSpecified(object p0, object p1, object p2, object p3)
		{
			return TextRes.GetString("ODataBatchReaderStream_InvalidContentTypeSpecified", new object[] { p0, p1, p2, p3 });
		}

		/// <summary>
		/// A string like "The content length header '{0}' is not valid. The content length header must be a valid Int32 literal and must be greater than or equal to 0."
		/// </summary>
		// Token: 0x06001862 RID: 6242 RVA: 0x000561E4 File Offset: 0x000543E4
		internal static string ODataBatchReaderStream_InvalidContentLengthSpecified(object p0)
		{
			return TextRes.GetString("ODataBatchReaderStream_InvalidContentLengthSpecified", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The header '{0}' was specified multiple times. Each header must appear only once in a batch part."
		/// </summary>
		// Token: 0x06001863 RID: 6243 RVA: 0x00056208 File Offset: 0x00054408
		internal static string ODataBatchReaderStream_DuplicateHeaderFound(object p0)
		{
			return TextRes.GetString("ODataBatchReaderStream_DuplicateHeaderFound", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Nested change sets in a batch payload are not supported."
		/// </summary>
		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06001864 RID: 6244 RVA: 0x0005622B File Offset: 0x0005442B
		internal static string ODataBatchReaderStream_NestedChangesetsAreNotSupported
		{
			get
			{
				return TextRes.GetString("ODataBatchReaderStream_NestedChangesetsAreNotSupported");
			}
		}

		/// <summary>
		/// A string like "Invalid multi-byte encoding '{0}' detected. Multi-byte encodings other than UTF-8 are only supported for operation payloads. They are not supported in batch or change set parts."
		/// </summary>
		// Token: 0x06001865 RID: 6245 RVA: 0x00056238 File Offset: 0x00054438
		internal static string ODataBatchReaderStream_MultiByteEncodingsNotSupported(object p0)
		{
			return TextRes.GetString("ODataBatchReaderStream_MultiByteEncodingsNotSupported", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Encountered an unexpected end of input while reading the batch payload."
		/// </summary>
		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06001866 RID: 6246 RVA: 0x0005625B File Offset: 0x0005445B
		internal static string ODataBatchReaderStream_UnexpectedEndOfInput
		{
			get
			{
				return TextRes.GetString("ODataBatchReaderStream_UnexpectedEndOfInput");
			}
		}

		/// <summary>
		/// A string like "Too many white spaces after a boundary delimiter and before the terminating line feed. For security reasons, the total number of characters for a boundary including white spaces must not exceed {0}."
		/// </summary>
		// Token: 0x06001867 RID: 6247 RVA: 0x00056268 File Offset: 0x00054468
		internal static string ODataBatchReaderStreamBuffer_BoundaryLineSecurityLimitReached(object p0)
		{
			return TextRes.GetString("ODataBatchReaderStreamBuffer_BoundaryLineSecurityLimitReached", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The MIME type '{0}' is invalid or unspecified."
		/// </summary>
		// Token: 0x06001868 RID: 6248 RVA: 0x0005628C File Offset: 0x0005448C
		internal static string HttpUtils_MediaTypeUnspecified(object p0)
		{
			return TextRes.GetString("HttpUtils_MediaTypeUnspecified", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The MIME type '{0}' requires a '/' character between type and subtype, such as 'text/plain'."
		/// </summary>
		// Token: 0x06001869 RID: 6249 RVA: 0x000562B0 File Offset: 0x000544B0
		internal static string HttpUtils_MediaTypeRequiresSlash(object p0)
		{
			return TextRes.GetString("HttpUtils_MediaTypeRequiresSlash", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The MIME type '{0}' requires a subtype definition."
		/// </summary>
		// Token: 0x0600186A RID: 6250 RVA: 0x000562D4 File Offset: 0x000544D4
		internal static string HttpUtils_MediaTypeRequiresSubType(object p0)
		{
			return TextRes.GetString("HttpUtils_MediaTypeRequiresSubType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The MIME type is missing a parameter value for a parameter with the name '{0}'."
		/// </summary>
		// Token: 0x0600186B RID: 6251 RVA: 0x000562F8 File Offset: 0x000544F8
		internal static string HttpUtils_MediaTypeMissingParameterValue(object p0)
		{
			return TextRes.GetString("HttpUtils_MediaTypeMissingParameterValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The MIME type is missing a parameter name for a parameter definition."
		/// </summary>
		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x0600186C RID: 6252 RVA: 0x0005631B File Offset: 0x0005451B
		internal static string HttpUtils_MediaTypeMissingParameterName
		{
			get
			{
				return TextRes.GetString("HttpUtils_MediaTypeMissingParameterName");
			}
		}

		/// <summary>
		/// A string like "An error occurred when parsing the HTTP header '{0}'. The header value '{1}' is incorrect at position '{2}' because the escape character '{3}' is not inside a quoted-string."
		/// </summary>
		// Token: 0x0600186D RID: 6253 RVA: 0x00056328 File Offset: 0x00054528
		internal static string HttpUtils_EscapeCharWithoutQuotes(object p0, object p1, object p2, object p3)
		{
			return TextRes.GetString("HttpUtils_EscapeCharWithoutQuotes", new object[] { p0, p1, p2, p3 });
		}

		/// <summary>
		/// A string like "An error occurred when parsing the HTTP header '{0}'. The header value '{1}' is incorrect at position '{2}' because it terminates with the escape character '{3}'. In a quoted-string, the escape characters must always be followed by a character."
		/// </summary>
		// Token: 0x0600186E RID: 6254 RVA: 0x00056358 File Offset: 0x00054558
		internal static string HttpUtils_EscapeCharAtEnd(object p0, object p1, object p2, object p3)
		{
			return TextRes.GetString("HttpUtils_EscapeCharAtEnd", new object[] { p0, p1, p2, p3 });
		}

		/// <summary>
		/// A string like "An error occurred when parsing the HTTP header '{0}'. The header value '{1}' is incorrect at position '{2}' because the closing quote character was not found for the quoted-string."
		/// </summary>
		// Token: 0x0600186F RID: 6255 RVA: 0x00056388 File Offset: 0x00054588
		internal static string HttpUtils_ClosingQuoteNotFound(object p0, object p1, object p2)
		{
			return TextRes.GetString("HttpUtils_ClosingQuoteNotFound", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "An error occurred when parsing the HTTP header '{0}'. The header value '{1}' is incorrect at position '{2}' because the character '{3}' is not allowed in a quoted-string. For more information, see RFC 2616, Sections 3.6 and 2.2."
		/// </summary>
		// Token: 0x06001870 RID: 6256 RVA: 0x000563B4 File Offset: 0x000545B4
		internal static string HttpUtils_InvalidCharacterInQuotedParameterValue(object p0, object p1, object p2, object p3)
		{
			return TextRes.GetString("HttpUtils_InvalidCharacterInQuotedParameterValue", new object[] { p0, p1, p2, p3 });
		}

		/// <summary>
		/// A string like "The value for the Content-Type header is missing."
		/// </summary>
		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06001871 RID: 6257 RVA: 0x000563E3 File Offset: 0x000545E3
		internal static string HttpUtils_ContentTypeMissing
		{
			get
			{
				return TextRes.GetString("HttpUtils_ContentTypeMissing");
			}
		}

		/// <summary>
		/// A string like "The MIME type '{0}' requires a semi-colon character (';') before a parameter definition."
		/// </summary>
		// Token: 0x06001872 RID: 6258 RVA: 0x000563F0 File Offset: 0x000545F0
		internal static string HttpUtils_MediaTypeRequiresSemicolonBeforeParameter(object p0)
		{
			return TextRes.GetString("HttpUtils_MediaTypeRequiresSemicolonBeforeParameter", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An invalid quality value was detected in the header string '{0}'; quality values must start with '0' or '1' but not with '{1}'."
		/// </summary>
		// Token: 0x06001873 RID: 6259 RVA: 0x00056414 File Offset: 0x00054614
		internal static string HttpUtils_InvalidQualityValueStartChar(object p0, object p1)
		{
			return TextRes.GetString("HttpUtils_InvalidQualityValueStartChar", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "An invalid quality value '{0}' was detected in the header string '{1}'; quality values must be in the range [0, 1]."
		/// </summary>
		// Token: 0x06001874 RID: 6260 RVA: 0x0005643C File Offset: 0x0005463C
		internal static string HttpUtils_InvalidQualityValue(object p0, object p1)
		{
			return TextRes.GetString("HttpUtils_InvalidQualityValue", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "An error occurred when converting the character '{0}' to an integer."
		/// </summary>
		// Token: 0x06001875 RID: 6261 RVA: 0x00056464 File Offset: 0x00054664
		internal static string HttpUtils_CannotConvertCharToInt(object p0)
		{
			return TextRes.GetString("HttpUtils_CannotConvertCharToInt", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The separator ',' was missing between charset values in the header '{0}'."
		/// </summary>
		// Token: 0x06001876 RID: 6262 RVA: 0x00056488 File Offset: 0x00054688
		internal static string HttpUtils_MissingSeparatorBetweenCharsets(object p0)
		{
			return TextRes.GetString("HttpUtils_MissingSeparatorBetweenCharsets", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A separator character was missing between charset values in the header '{0}'."
		/// </summary>
		// Token: 0x06001877 RID: 6263 RVA: 0x000564AC File Offset: 0x000546AC
		internal static string HttpUtils_InvalidSeparatorBetweenCharsets(object p0)
		{
			return TextRes.GetString("HttpUtils_InvalidSeparatorBetweenCharsets", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An invalid (empty) charset name found in the header '{0}'."
		/// </summary>
		// Token: 0x06001878 RID: 6264 RVA: 0x000564D0 File Offset: 0x000546D0
		internal static string HttpUtils_InvalidCharsetName(object p0)
		{
			return TextRes.GetString("HttpUtils_InvalidCharsetName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An unexpected end of the q-Value was detected in the header '{0}'."
		/// </summary>
		// Token: 0x06001879 RID: 6265 RVA: 0x000564F4 File Offset: 0x000546F4
		internal static string HttpUtils_UnexpectedEndOfQValue(object p0)
		{
			return TextRes.GetString("HttpUtils_UnexpectedEndOfQValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The expected literal '{0}' was not found at position '{1}' in the string '{2}'."
		/// </summary>
		// Token: 0x0600187A RID: 6266 RVA: 0x00056518 File Offset: 0x00054718
		internal static string HttpUtils_ExpectedLiteralNotFoundInString(object p0, object p1, object p2)
		{
			return TextRes.GetString("HttpUtils_ExpectedLiteralNotFoundInString", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "The string '{0}' cannot be converted into a supported HTTP method. The only supported HTTP methods are GET, DELETE, PUT, POST, PATCH and MERGE."
		/// </summary>
		// Token: 0x0600187B RID: 6267 RVA: 0x00056544 File Offset: 0x00054744
		internal static string HttpUtils_InvalidHttpMethodString(object p0)
		{
			return TextRes.GetString("HttpUtils_InvalidHttpMethodString", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The specified content type '{0}' contains either no media type or more than one media type, which is not allowed. You must specify exactly one media type as the content type."
		/// </summary>
		// Token: 0x0600187C RID: 6268 RVA: 0x00056568 File Offset: 0x00054768
		internal static string HttpUtils_NoOrMoreThanOneContentTypeSpecified(object p0)
		{
			return TextRes.GetString("HttpUtils_NoOrMoreThanOneContentTypeSpecified", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An error occurred when parsing the HTTP header '{0}'. The header value '{1}' is incorrect at position '{2}' because '{3}' is not a recognized separator. The supported separators are ',', ';', and '='."
		/// </summary>
		// Token: 0x0600187D RID: 6269 RVA: 0x0005658C File Offset: 0x0005478C
		internal static string HttpHeaderValueLexer_UnrecognizedSeparator(object p0, object p1, object p2, object p3)
		{
			return TextRes.GetString("HttpHeaderValueLexer_UnrecognizedSeparator", new object[] { p0, p1, p2, p3 });
		}

		/// <summary>
		/// A string like "An error occurred when parsing the HTTP header '{0}'. The header value '{1}' is incorrect at position '{2}' because a token is expected but a quoted-string is found instead."
		/// </summary>
		// Token: 0x0600187E RID: 6270 RVA: 0x000565BC File Offset: 0x000547BC
		internal static string HttpHeaderValueLexer_TokenExpectedButFoundQuotedString(object p0, object p1, object p2)
		{
			return TextRes.GetString("HttpHeaderValueLexer_TokenExpectedButFoundQuotedString", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "An error occurred when parsing the HTTP header '{0}'. The header value '{1}' is incorrect at position '{2}' because a token or a quoted-string is expected at this position but were not found."
		/// </summary>
		// Token: 0x0600187F RID: 6271 RVA: 0x000565E8 File Offset: 0x000547E8
		internal static string HttpHeaderValueLexer_FailedToReadTokenOrQuotedString(object p0, object p1, object p2)
		{
			return TextRes.GetString("HttpHeaderValueLexer_FailedToReadTokenOrQuotedString", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "An error occurred when parsing the HTTP header '{0}'. The header value '{1}' is incorrect at position '{2}' because '{3}' is not a valid separator after a quoted-string."
		/// </summary>
		// Token: 0x06001880 RID: 6272 RVA: 0x00056614 File Offset: 0x00054814
		internal static string HttpHeaderValueLexer_InvalidSeparatorAfterQuotedString(object p0, object p1, object p2, object p3)
		{
			return TextRes.GetString("HttpHeaderValueLexer_InvalidSeparatorAfterQuotedString", new object[] { p0, p1, p2, p3 });
		}

		/// <summary>
		/// A string like "An error occurred when parsing the HTTP header '{0}'. The header value '{1}' is incorrect at position '{2}' because the header value should not end with the separator '{3}'."
		/// </summary>
		// Token: 0x06001881 RID: 6273 RVA: 0x00056644 File Offset: 0x00054844
		internal static string HttpHeaderValueLexer_EndOfFileAfterSeparator(object p0, object p1, object p2, object p3)
		{
			return TextRes.GetString("HttpHeaderValueLexer_EndOfFileAfterSeparator", new object[] { p0, p1, p2, p3 });
		}

		/// <summary>
		/// A string like "The character set '{0}' is not supported."
		/// </summary>
		// Token: 0x06001882 RID: 6274 RVA: 0x00056674 File Offset: 0x00054874
		internal static string MediaType_EncodingNotSupported(object p0)
		{
			return TextRes.GetString("MediaType_EncodingNotSupported", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A supported MIME type could not be found that matches the acceptable MIME types for the request. The supported type(s) '{0}' do not match any of the acceptable MIME types '{1}'."
		/// </summary>
		// Token: 0x06001883 RID: 6275 RVA: 0x00056698 File Offset: 0x00054898
		internal static string MediaTypeUtils_DidNotFindMatchingMediaType(object p0, object p1)
		{
			return TextRes.GetString("MediaTypeUtils_DidNotFindMatchingMediaType", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "A supported MIME type could not be found that matches the content type of the response. None of the supported type(s) '{0}' matches the content type '{1}'."
		/// </summary>
		// Token: 0x06001884 RID: 6276 RVA: 0x000566C0 File Offset: 0x000548C0
		internal static string MediaTypeUtils_CannotDetermineFormatFromContentType(object p0, object p1)
		{
			return TextRes.GetString("MediaTypeUtils_CannotDetermineFormatFromContentType", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The specified content type '{0}' contains either no media type or more than one media type, which is not allowed. You must specify exactly one media type as the content type."
		/// </summary>
		// Token: 0x06001885 RID: 6277 RVA: 0x000566E8 File Offset: 0x000548E8
		internal static string MediaTypeUtils_NoOrMoreThanOneContentTypeSpecified(object p0)
		{
			return TextRes.GetString("MediaTypeUtils_NoOrMoreThanOneContentTypeSpecified", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The content type '{0}' specifies a batch payload; however, the payload either does not include a batch boundary or includes more than one boundary. In OData, batch payload content types must specify exactly one batch boundary in the '{1}' parameter of the content type."
		/// </summary>
		// Token: 0x06001886 RID: 6278 RVA: 0x0005670C File Offset: 0x0005490C
		internal static string MediaTypeUtils_BoundaryMustBeSpecifiedForBatchPayloads(object p0, object p1)
		{
			return TextRes.GetString("MediaTypeUtils_BoundaryMustBeSpecifiedForBatchPayloads", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The '{0}' value provided for the EntityPropertyMappingAttribute is not valid."
		/// </summary>
		// Token: 0x06001887 RID: 6279 RVA: 0x00056734 File Offset: 0x00054934
		internal static string EntityPropertyMapping_EpmAttribute(object p0)
		{
			return TextRes.GetString("EntityPropertyMapping_EpmAttribute", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The TargetName property path '{0}' set in the EntityPropertyMappingAttribute is not valid."
		/// </summary>
		// Token: 0x06001888 RID: 6280 RVA: 0x00056758 File Offset: 0x00054958
		internal static string EntityPropertyMapping_InvalidTargetPath(object p0)
		{
			return TextRes.GetString("EntityPropertyMapping_InvalidTargetPath", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The value '{0}' of the targetNamespaceUri parameter provided to the EntityPropertyMappingAttribute does not have a valid URI format."
		/// </summary>
		// Token: 0x06001889 RID: 6281 RVA: 0x0005677C File Offset: 0x0005497C
		internal static string EntityPropertyMapping_TargetNamespaceUriNotValid(object p0)
		{
			return TextRes.GetString("EntityPropertyMapping_TargetNamespaceUriNotValid", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The PropertyName property value '{1}' set in the EntityPropertyMappingAttribute on type '{0}' is not valid."
		/// </summary>
		// Token: 0x0600188A RID: 6282 RVA: 0x000567A0 File Offset: 0x000549A0
		internal static string EpmSourceTree_InvalidSourcePath(object p0, object p1)
		{
			return TextRes.GetString("EpmSourceTree_InvalidSourcePath", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The property '{0}' provided at the end of the PropertyName property of the EntityPropertyMappingAttribute on a type is not a primitive type or a collection type."
		/// </summary>
		// Token: 0x0600188B RID: 6283 RVA: 0x000567C8 File Offset: 0x000549C8
		internal static string EpmSourceTree_EndsWithNonPrimitiveType(object p0)
		{
			return TextRes.GetString("EpmSourceTree_EndsWithNonPrimitiveType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The property '{0}' provided in the middle of the PropertyName property of the EntityPropertyMappingAttribute on a type is not a complex type."
		/// </summary>
		// Token: 0x0600188C RID: 6284 RVA: 0x000567EC File Offset: 0x000549EC
		internal static string EpmSourceTree_TraversalOfNonComplexType(object p0)
		{
			return TextRes.GetString("EpmSourceTree_TraversalOfNonComplexType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "More than one EntityPropertyMappingAttribute on type '{0}' have a 'PropertyName' value '{1}'. In OData, an entity property cannot be mapped more than once."
		/// </summary>
		// Token: 0x0600188D RID: 6285 RVA: 0x00056810 File Offset: 0x00054A10
		internal static string EpmSourceTree_DuplicateEpmAttributesWithSameSourceName(object p0, object p1)
		{
			return TextRes.GetString("EpmSourceTree_DuplicateEpmAttributesWithSameSourceName", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The property '{0}' on type '{1}' is not present."
		/// </summary>
		// Token: 0x0600188E RID: 6286 RVA: 0x00056838 File Offset: 0x00054A38
		internal static string EpmSourceTree_MissingPropertyOnType(object p0, object p1)
		{
			return TextRes.GetString("EpmSourceTree_MissingPropertyOnType", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The property '{0}' defined on type '{1}' is not present in the instance of the type."
		/// </summary>
		// Token: 0x0600188F RID: 6287 RVA: 0x00056860 File Offset: 0x00054A60
		internal static string EpmSourceTree_MissingPropertyOnInstance(object p0, object p1)
		{
			return TextRes.GetString("EpmSourceTree_MissingPropertyOnInstance", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The property '{0}' on the type '{1}' is of the type 'Edm.Stream'. Stream properties cannot be mapped with an entity property mapping."
		/// </summary>
		// Token: 0x06001890 RID: 6288 RVA: 0x00056888 File Offset: 0x00054A88
		internal static string EpmSourceTree_StreamPropertyCannotBeMapped(object p0, object p1)
		{
			return TextRes.GetString("EpmSourceTree_StreamPropertyCannotBeMapped", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The property '{0}' on the type '{1}' is a spatial type. Spatial type properties cannot be mapped with an entity property mapping."
		/// </summary>
		// Token: 0x06001891 RID: 6289 RVA: 0x000568B0 File Offset: 0x00054AB0
		internal static string EpmSourceTree_SpatialTypeCannotBeMapped(object p0, object p1)
		{
			return TextRes.GetString("EpmSourceTree_SpatialTypeCannotBeMapped", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The open property '{0}' on the type '{1}' is a spatial type. Spatial type properties cannot be mapped with an entity property mapping."
		/// </summary>
		// Token: 0x06001892 RID: 6290 RVA: 0x000568D8 File Offset: 0x00054AD8
		internal static string EpmSourceTree_OpenPropertySpatialTypeCannotBeMapped(object p0, object p1)
		{
			return TextRes.GetString("EpmSourceTree_OpenPropertySpatialTypeCannotBeMapped", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The open property '{0}' on the type '{1}' does not have a primitive type. Only open primitive properties can be mapped with an entity property mapping."
		/// </summary>
		// Token: 0x06001893 RID: 6291 RVA: 0x00056900 File Offset: 0x00054B00
		internal static string EpmSourceTree_OpenComplexPropertyCannotBeMapped(object p0, object p1)
		{
			return TextRes.GetString("EpmSourceTree_OpenComplexPropertyCannotBeMapped", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The property '{0}' on the type '{1}' is a collection. Collection properties cannot be mapped with an entity property mapping."
		/// </summary>
		// Token: 0x06001894 RID: 6292 RVA: 0x00056928 File Offset: 0x00054B28
		internal static string EpmSourceTree_CollectionPropertyCannotBeMapped(object p0, object p1)
		{
			return TextRes.GetString("EpmSourceTree_CollectionPropertyCannotBeMapped", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The TargetName property path '{0}' set in the EntityPropertyMappingAttribute is not valid because it contains an empty segment."
		/// </summary>
		// Token: 0x06001895 RID: 6293 RVA: 0x00056950 File Offset: 0x00054B50
		internal static string EpmTargetTree_InvalidTargetPath_EmptySegment(object p0)
		{
			return TextRes.GetString("EpmTargetTree_InvalidTargetPath_EmptySegment", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The TargetName property paths '{0}' and '{1}' set in two EntityPropertyMappingAttribute instances are invalid because they would result in mixed content. Mixed content produced by entity property mappings is not supported."
		/// </summary>
		// Token: 0x06001896 RID: 6294 RVA: 0x00056974 File Offset: 0x00054B74
		internal static string EpmTargetTree_InvalidTargetPath_MixedContent(object p0, object p1)
		{
			return TextRes.GetString("EpmTargetTree_InvalidTargetPath_MixedContent", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The attribute identifier '{0}' is provided in the middle of the 'TargetName' property of EntityPropertyMappingAttribute."
		/// </summary>
		// Token: 0x06001897 RID: 6295 RVA: 0x0005699C File Offset: 0x00054B9C
		internal static string EpmTargetTree_AttributeInMiddle(object p0)
		{
			return TextRes.GetString("EpmTargetTree_AttributeInMiddle", new object[] { p0 });
		}

		/// <summary>
		/// A string like "More than one EntityPropertyMappingAttribute on the type '{0}' have the same 'TargetName' value '{1}'. The conflicting properties are '{2}' and '{3}'. In OData, target names of entity property mappings must be unique on a given type."
		/// </summary>
		// Token: 0x06001898 RID: 6296 RVA: 0x000569C0 File Offset: 0x00054BC0
		internal static string EpmTargetTree_DuplicateEpmAttributesWithSameTargetName(object p0, object p1, object p2, object p3)
		{
			return TextRes.GetString("EpmTargetTree_DuplicateEpmAttributesWithSameTargetName", new object[] { p0, p1, p2, p3 });
		}

		/// <summary>
		/// A string like "The property value corresponding to '{0}' property in SyndicationItemProperty could not be converted to the type DateTimeOffset."
		/// </summary>
		// Token: 0x06001899 RID: 6297 RVA: 0x000569F0 File Offset: 0x00054BF0
		internal static string EpmSyndicationWriter_DateTimePropertyCanNotBeConverted(object p0)
		{
			return TextRes.GetString("EpmSyndicationWriter_DateTimePropertyCanNotBeConverted", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The collection property '{0}' has no items but is mapped to the author element. Only non-empty collection properties can be mapped to the author element in an entry."
		/// </summary>
		// Token: 0x0600189A RID: 6298 RVA: 0x00056A14 File Offset: 0x00054C14
		internal static string EpmSyndicationWriter_EmptyCollectionMappedToAuthor(object p0)
		{
			return TextRes.GetString("EpmSyndicationWriter_EmptyCollectionMappedToAuthor", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The property '{0}' on type '{1}' that is mapped to '{2}' has a 'null' value. Properties that are mapped to attributes cannot be null."
		/// </summary>
		// Token: 0x0600189B RID: 6299 RVA: 0x00056A38 File Offset: 0x00054C38
		internal static string EpmSyndicationWriter_NullValueForAttributeTarget(object p0, object p1, object p2)
		{
			return TextRes.GetString("EpmSyndicationWriter_NullValueForAttributeTarget", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "'{0}' is not a valid value for 'atom:link/@length' attribute. "
		/// </summary>
		// Token: 0x0600189C RID: 6300 RVA: 0x00056A64 File Offset: 0x00054C64
		internal static string EpmSyndicationWriter_InvalidLinkLengthValue(object p0)
		{
			return TextRes.GetString("EpmSyndicationWriter_InvalidLinkLengthValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The value '{0}' for the property '{1}' on type '{2}' that is mapped to 'link/@rel' is not valid. Properties that are mapped to 'link/@rel' cannot have values that are Atom-defined simple identifiers, such as alternate, related, self, enclosure, via, describedby, service, edit, or edit-media; cannot be an Atom-defined simple identifier following the IANA namespace, such as 'http://www.iana.org/assignments/relation/edit'; and cannot begin with the namespace 'http://schemas.microsoft.com/ado/2007/08/dataservices'."
		/// </summary>
		// Token: 0x0600189D RID: 6301 RVA: 0x00056A88 File Offset: 0x00054C88
		internal static string EpmSyndicationWriter_InvalidValueForLinkRelCriteriaAttribute(object p0, object p1, object p2)
		{
			return TextRes.GetString("EpmSyndicationWriter_InvalidValueForLinkRelCriteriaAttribute", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "The value '{0}' for the property '{1}' on type '{2}' that is mapped to 'category/@scheme' is not valid. Properties that are mapped to 'category/@scheme' must have values that are URIs and cannot begin with the namespace 'http://schemas.microsoft.com/ado/2007/08/dataservices'."
		/// </summary>
		// Token: 0x0600189E RID: 6302 RVA: 0x00056AB4 File Offset: 0x00054CB4
		internal static string EpmSyndicationWriter_InvalidValueForCategorySchemeCriteriaAttribute(object p0, object p1, object p2)
		{
			return TextRes.GetString("EpmSyndicationWriter_InvalidValueForCategorySchemeCriteriaAttribute", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "Expected literal type token but found token '{0}'."
		/// </summary>
		// Token: 0x0600189F RID: 6303 RVA: 0x00056AE0 File Offset: 0x00054CE0
		internal static string ExpressionLexer_ExpectedLiteralToken(object p0)
		{
			return TextRes.GetString("ExpressionLexer_ExpectedLiteralToken", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The relative URI '{0}' cannot be escaped because it starts with '{1}' and a base URI is not available. Relative URIs without a base URI cannot start with '/', '\\' or '..'."
		/// </summary>
		// Token: 0x060018A0 RID: 6304 RVA: 0x00056B04 File Offset: 0x00054D04
		internal static string UriUtils_InvalidRelativeUriForEscaping(object p0, object p1)
		{
			return TextRes.GetString("UriUtils_InvalidRelativeUriForEscaping", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The type '{0}' is not supported when converting to a URI literal."
		/// </summary>
		// Token: 0x060018A1 RID: 6305 RVA: 0x00056B2C File Offset: 0x00054D2C
		internal static string ODataUriUtils_ConvertToUriLiteralUnsupportedType(object p0)
		{
			return TextRes.GetString("ODataUriUtils_ConvertToUriLiteralUnsupportedType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The format '{0}' is not supported when converting to a URI literal. The supported formats are ODataFormat.JsonLight and ODataFormat.VerboseJson."
		/// </summary>
		// Token: 0x060018A2 RID: 6306 RVA: 0x00056B50 File Offset: 0x00054D50
		internal static string ODataUriUtils_ConvertToUriLiteralUnsupportedFormat(object p0)
		{
			return TextRes.GetString("ODataUriUtils_ConvertToUriLiteralUnsupportedFormat", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An IEdmTypeReference must be provided with a matching IEdmModel. No model was provided."
		/// </summary>
		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x060018A3 RID: 6307 RVA: 0x00056B73 File Offset: 0x00054D73
		internal static string ODataUriUtils_ConvertFromUriLiteralTypeRefWithoutModel
		{
			get
			{
				return TextRes.GetString("ODataUriUtils_ConvertFromUriLiteralTypeRefWithoutModel");
			}
		}

		/// <summary>
		/// A string like "Type verification failed. Expected type '{0}' but received the value '{1}'."
		/// </summary>
		// Token: 0x060018A4 RID: 6308 RVA: 0x00056B80 File Offset: 0x00054D80
		internal static string ODataUriUtils_ConvertFromUriLiteralTypeVerificationFailure(object p0, object p1)
		{
			return TextRes.GetString("ODataUriUtils_ConvertFromUriLiteralTypeVerificationFailure", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Type verification failed. Expected type '{0}' but received non-matching null value with associated type '{1}'."
		/// </summary>
		// Token: 0x060018A5 RID: 6309 RVA: 0x00056BA8 File Offset: 0x00054DA8
		internal static string ODataUriUtils_ConvertFromUriLiteralNullTypeVerificationFailure(object p0, object p1)
		{
			return TextRes.GetString("ODataUriUtils_ConvertFromUriLiteralNullTypeVerificationFailure", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Type verification failed. Expected non-nullable type '{0}' but received a null value."
		/// </summary>
		// Token: 0x060018A6 RID: 6310 RVA: 0x00056BD0 File Offset: 0x00054DD0
		internal static string ODataUriUtils_ConvertFromUriLiteralNullOnNonNullableType(object p0)
		{
			return TextRes.GetString("ODataUriUtils_ConvertFromUriLiteralNullOnNonNullableType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The value of type '{0}' could not be converted to the string representation of a raw primitive value."
		/// </summary>
		// Token: 0x060018A7 RID: 6311 RVA: 0x00056BF4 File Offset: 0x00054DF4
		internal static string ODataUtils_CannotConvertValueToRawPrimitive(object p0)
		{
			return TextRes.GetString("ODataUtils_CannotConvertValueToRawPrimitive", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A default MIME type could not be found for the requested payload in format '{0}'."
		/// </summary>
		// Token: 0x060018A8 RID: 6312 RVA: 0x00056C18 File Offset: 0x00054E18
		internal static string ODataUtils_DidNotFindDefaultMediaType(object p0)
		{
			return TextRes.GetString("ODataUtils_DidNotFindDefaultMediaType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A built-in model was detected when trying to save annotations. Annotations can only be saved to a user-defined model."
		/// </summary>
		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x060018A9 RID: 6313 RVA: 0x00056C3B File Offset: 0x00054E3B
		internal static string ODataUtils_CannotSaveAnnotationsToBuiltInModel
		{
			get
			{
				return TextRes.GetString("ODataUtils_CannotSaveAnnotationsToBuiltInModel");
			}
		}

		/// <summary>
		/// A string like "The value '{0}' of the DataServiceVersion HTTP header is invalid. Only '1.0', '2.0' and '3.0' are supported as values for the DataServiceVersion header."
		/// </summary>
		// Token: 0x060018AA RID: 6314 RVA: 0x00056C48 File Offset: 0x00054E48
		internal static string ODataUtils_UnsupportedVersionHeader(object p0)
		{
			return TextRes.GetString("ODataUtils_UnsupportedVersionHeader", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An invalid enum value was specified for the version number."
		/// </summary>
		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x060018AB RID: 6315 RVA: 0x00056C6B File Offset: 0x00054E6B
		internal static string ODataUtils_UnsupportedVersionNumber
		{
			get
			{
				return TextRes.GetString("ODataUtils_UnsupportedVersionNumber");
			}
		}

		/// <summary>
		/// A string like "The MIME type annotation must not have a null value."
		/// </summary>
		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x060018AC RID: 6316 RVA: 0x00056C77 File Offset: 0x00054E77
		internal static string ODataUtils_NullValueForMimeTypeAnnotation
		{
			get
			{
				return TextRes.GetString("ODataUtils_NullValueForMimeTypeAnnotation");
			}
		}

		/// <summary>
		/// A string like "The HTTP method annotation must not have a null value."
		/// </summary>
		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x060018AD RID: 6317 RVA: 0x00056C83 File Offset: 0x00054E83
		internal static string ODataUtils_NullValueForHttpMethodAnnotation
		{
			get
			{
				return TextRes.GetString("ODataUtils_NullValueForHttpMethodAnnotation");
			}
		}

		/// <summary>
		/// A string like "The 'IsAlwaysBindable' annotation cannot be set to 'true' for a non-bindable function import."
		/// </summary>
		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x060018AE RID: 6318 RVA: 0x00056C8F File Offset: 0x00054E8F
		internal static string ODataUtils_IsAlwaysBindableAnnotationSetForANonBindableFunctionImport
		{
			get
			{
				return TextRes.GetString("ODataUtils_IsAlwaysBindableAnnotationSetForANonBindableFunctionImport");
			}
		}

		/// <summary>
		/// A string like "The 'IsAlwaysBindable' annotation was found with a 'true' value in a non-bindable function import. The 'IsAlwaysBindable' annotation cannot be 'true' for a non-bindable function import."
		/// </summary>
		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x060018AF RID: 6319 RVA: 0x00056C9B File Offset: 0x00054E9B
		internal static string ODataUtils_UnexpectedIsAlwaysBindableAnnotationInANonBindableFunctionImport
		{
			get
			{
				return TextRes.GetString("ODataUtils_UnexpectedIsAlwaysBindableAnnotationInANonBindableFunctionImport");
			}
		}

		/// <summary>
		/// A string like "The value returned by the '{0}' property cannot be modified until the end of the owning entry is reported by the reader."
		/// </summary>
		// Token: 0x060018B0 RID: 6320 RVA: 0x00056CA8 File Offset: 0x00054EA8
		internal static string ReaderUtils_EnumerableModified(object p0)
		{
			return TextRes.GetString("ReaderUtils_EnumerableModified", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A null value was found with the expected type '{0}[Nullable=False]'. The expected type '{0}[Nullable=False]' does not allow null values."
		/// </summary>
		// Token: 0x060018B1 RID: 6321 RVA: 0x00056CCC File Offset: 0x00054ECC
		internal static string ReaderValidationUtils_NullValueForNonNullableType(object p0)
		{
			return TextRes.GetString("ReaderValidationUtils_NullValueForNonNullableType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A null value was found for the property named '{0}', which has the expected type '{1}[Nullable=False]'. The expected type '{1}[Nullable=False]' does not allow null values."
		/// </summary>
		// Token: 0x060018B2 RID: 6322 RVA: 0x00056CF0 File Offset: 0x00054EF0
		internal static string ReaderValidationUtils_NullNamedValueForNonNullableType(object p0, object p1)
		{
			return TextRes.GetString("ReaderValidationUtils_NullNamedValueForNonNullableType", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "No URI value was found for an entity reference link. A single URI value was expected."
		/// </summary>
		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x060018B3 RID: 6323 RVA: 0x00056D17 File Offset: 0x00054F17
		internal static string ReaderValidationUtils_EntityReferenceLinkMissingUri
		{
			get
			{
				return TextRes.GetString("ReaderValidationUtils_EntityReferenceLinkMissingUri");
			}
		}

		/// <summary>
		/// A string like "A value without a type name was found and no expected type is available. When the model is specified, each value in the payload must have a type which can be either specified in the payload, explicitly by the caller or implicitly inferred from the parent value."
		/// </summary>
		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x060018B4 RID: 6324 RVA: 0x00056D23 File Offset: 0x00054F23
		internal static string ReaderValidationUtils_ValueWithoutType
		{
			get
			{
				return TextRes.GetString("ReaderValidationUtils_ValueWithoutType");
			}
		}

		/// <summary>
		/// A string like "An entry without a type name was found, but no expected type was specified. To allow entries without type information, the expected type must also be specified when the model is specified."
		/// </summary>
		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x060018B5 RID: 6325 RVA: 0x00056D2F File Offset: 0x00054F2F
		internal static string ReaderValidationUtils_EntryWithoutType
		{
			get
			{
				return TextRes.GetString("ReaderValidationUtils_EntryWithoutType");
			}
		}

		/// <summary>
		/// A string like "Complex type '{1}' is a subtype of a base type '{0}'. Derived complex types are not supported."
		/// </summary>
		// Token: 0x060018B6 RID: 6326 RVA: 0x00056D3C File Offset: 0x00054F3C
		internal static string ReaderValidationUtils_DerivedComplexTypesAreNotAllowed(object p0, object p1)
		{
			return TextRes.GetString("ReaderValidationUtils_DerivedComplexTypesAreNotAllowed", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Cannot convert a primitive value to the expected type '{0}'. See the inner exception for more details."
		/// </summary>
		// Token: 0x060018B7 RID: 6327 RVA: 0x00056D64 File Offset: 0x00054F64
		internal static string ReaderValidationUtils_CannotConvertPrimitiveValue(object p0)
		{
			return TextRes.GetString("ReaderValidationUtils_CannotConvertPrimitiveValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The base URI '{0}' specified in ODataMessageReaderSettings.BaseUri is invalid; it must be either null or an absolute URI."
		/// </summary>
		// Token: 0x060018B8 RID: 6328 RVA: 0x00056D88 File Offset: 0x00054F88
		internal static string ReaderValidationUtils_MessageReaderSettingsBaseUriMustBeNullOrAbsolute(object p0)
		{
			return TextRes.GetString("ReaderValidationUtils_MessageReaderSettingsBaseUriMustBeNullOrAbsolute", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The ODataMessageReaderSettings.UndeclaredPropertyBehaviorKinds is not set to ODataUndeclaredPropertyBehaviorKinds.None. When reading request payloads, the ODataMessageReaderSettings.UndeclaredPropertyBehaviorKinds property must be set to ODataUndeclaredPropertyBehaviorKinds.None; other values are not supported."
		/// </summary>
		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x060018B9 RID: 6329 RVA: 0x00056DAB File Offset: 0x00054FAB
		internal static string ReaderValidationUtils_UndeclaredPropertyBehaviorKindSpecifiedOnRequest
		{
			get
			{
				return TextRes.GetString("ReaderValidationUtils_UndeclaredPropertyBehaviorKindSpecifiedOnRequest");
			}
		}

		/// <summary>
		/// A string like "An undeclared property '{0}' was found on type '{1}', which is marked as open; however, either the ODataUndeclaredPropertyBehaviorKinds.IgnoreUndeclaredValueProperty or the ODataUndeclaredPropertyBehaviorKinds.ReportUndeclaredLinkProperty setting is used. The ODataUndeclaredPropertyBehaviorKinds.IgnoreUndeclaredValueProperty or ODataUndeclaredPropertyBehaviorKinds.ReportUndeclaredLinkProperty setting cannot be used with open types."
		/// </summary>
		// Token: 0x060018BA RID: 6330 RVA: 0x00056DB8 File Offset: 0x00054FB8
		internal static string ReaderValidationUtils_UndeclaredPropertyBehaviorKindSpecifiedForOpenType(object p0, object p1)
		{
			return TextRes.GetString("ReaderValidationUtils_UndeclaredPropertyBehaviorKindSpecifiedForOpenType", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The metadata URI '{0}' references the entity set with name '{1}'; however, the name of the expected entity set is '{2}' and does not match the entity set referenced in the metadata URI."
		/// </summary>
		// Token: 0x060018BB RID: 6331 RVA: 0x00056DE0 File Offset: 0x00054FE0
		internal static string ReaderValidationUtils_MetadataUriValidationInvalidExpectedEntitySet(object p0, object p1, object p2)
		{
			return TextRes.GetString("ReaderValidationUtils_MetadataUriValidationInvalidExpectedEntitySet", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "The metadata URI '{0}' references the entity type with name '{1}'; however, the name of the expected entity type is '{2}' which is not compatible with the entity type with name '{1}'."
		/// </summary>
		// Token: 0x060018BC RID: 6332 RVA: 0x00056E0C File Offset: 0x0005500C
		internal static string ReaderValidationUtils_MetadataUriValidationInvalidExpectedEntityType(object p0, object p1, object p2)
		{
			return TextRes.GetString("ReaderValidationUtils_MetadataUriValidationInvalidExpectedEntityType", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "The metadata URI '{0}' references the property with name '{1}' on type '{2}'; however, the name of the expected property is '{3}'."
		/// </summary>
		// Token: 0x060018BD RID: 6333 RVA: 0x00056E38 File Offset: 0x00055038
		internal static string ReaderValidationUtils_MetadataUriValidationNonMatchingPropertyNames(object p0, object p1, object p2, object p3)
		{
			return TextRes.GetString("ReaderValidationUtils_MetadataUriValidationNonMatchingPropertyNames", new object[] { p0, p1, p2, p3 });
		}

		/// <summary>
		/// A string like "The metadata URI '{0}' references the property with name '{1}' on type '{2}'; however, the declaring type of the expected property is '{3}'."
		/// </summary>
		// Token: 0x060018BE RID: 6334 RVA: 0x00056E68 File Offset: 0x00055068
		internal static string ReaderValidationUtils_MetadataUriValidationNonMatchingDeclaringTypes(object p0, object p1, object p2, object p3)
		{
			return TextRes.GetString("ReaderValidationUtils_MetadataUriValidationNonMatchingDeclaringTypes", new object[] { p0, p1, p2, p3 });
		}

		/// <summary>
		/// A string like "The metadata URI '{0}' references the function import with name '{1}'; however, the name of the expected producing function import is '{2}'."
		/// </summary>
		// Token: 0x060018BF RID: 6335 RVA: 0x00056E98 File Offset: 0x00055098
		internal static string ReaderValidationUtils_MetadataUriValidationNonMatchingCollectionNames(object p0, object p1, object p2)
		{
			return TextRes.GetString("ReaderValidationUtils_MetadataUriValidationNonMatchingCollectionNames", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "The metadata URI '{0}' references the function import with name '{1}' which returns a collection with item type '{2}'; however, the item type of the collection returned by the expected producing function import is '{3}'."
		/// </summary>
		// Token: 0x060018C0 RID: 6336 RVA: 0x00056EC4 File Offset: 0x000550C4
		internal static string ReaderValidationUtils_MetadataUriValidationNonMatchingCollectionItemTypes(object p0, object p1, object p2, object p3)
		{
			return TextRes.GetString("ReaderValidationUtils_MetadataUriValidationNonMatchingCollectionItemTypes", new object[] { p0, p1, p2, p3 });
		}

		/// <summary>
		/// A string like "The metadata URI '{0}' references a property with name '{1}' on type '{2}'; however, a producing function import with name '{3}' was specified."
		/// </summary>
		// Token: 0x060018C1 RID: 6337 RVA: 0x00056EF4 File Offset: 0x000550F4
		internal static string ReaderValidationUtils_MetadataUriValidationPropertyWithExpectedFunctionImport(object p0, object p1, object p2, object p3)
		{
			return TextRes.GetString("ReaderValidationUtils_MetadataUriValidationPropertyWithExpectedFunctionImport", new object[] { p0, p1, p2, p3 });
		}

		/// <summary>
		/// A string like "The metadata URI '{0}' references a function import with name '{1}'; however, an expected structural property with name '{2}' on type '{3}' was specified."
		/// </summary>
		// Token: 0x060018C2 RID: 6338 RVA: 0x00056F24 File Offset: 0x00055124
		internal static string ReaderValidationUtils_MetadataUriValidationFunctionImportWithExpectedProperty(object p0, object p1, object p2, object p3)
		{
			return TextRes.GetString("ReaderValidationUtils_MetadataUriValidationFunctionImportWithExpectedProperty", new object[] { p0, p1, p2, p3 });
		}

		/// <summary>
		/// A string like "The collection name '{0}' was read from the payload; however, the name of the expected producing function import is '{1}'."
		/// </summary>
		// Token: 0x060018C3 RID: 6339 RVA: 0x00056F54 File Offset: 0x00055154
		internal static string ReaderValidationUtils_NonMatchingCollectionNames(object p0, object p1)
		{
			return TextRes.GetString("ReaderValidationUtils_NonMatchingCollectionNames", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The property or function import name '{0}' was read from the payload; however, the name of the expected property or function import is '{1}'."
		/// </summary>
		// Token: 0x060018C4 RID: 6340 RVA: 0x00056F7C File Offset: 0x0005517C
		internal static string ReaderValidationUtils_NonMatchingPropertyNames(object p0, object p1)
		{
			return TextRes.GetString("ReaderValidationUtils_NonMatchingPropertyNames", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The metadata URI '{0}' references the property with name '{1}' on type '{2}'; however, the expected property with the same name is declared on type '{3}'."
		/// </summary>
		// Token: 0x060018C5 RID: 6341 RVA: 0x00056FA4 File Offset: 0x000551A4
		internal static string ReaderValidationUtils_MetadataUriValidationNonMatchingPropertyDeclaringTypes(object p0, object p1, object p2, object p3)
		{
			return TextRes.GetString("ReaderValidationUtils_MetadataUriValidationNonMatchingPropertyDeclaringTypes", new object[] { p0, p1, p2, p3 });
		}

		/// <summary>
		/// A string like "The metadata URI '{0}' references the property with name '{1}' and type '{2}' on declaring type '{3}'; however, the expected property type is '{4}'."
		/// </summary>
		// Token: 0x060018C6 RID: 6342 RVA: 0x00056FD4 File Offset: 0x000551D4
		internal static string ReaderValidationUtils_MetadataUriValidationNonMatchingPropertyTypes(object p0, object p1, object p2, object p3, object p4)
		{
			return TextRes.GetString("ReaderValidationUtils_MetadataUriValidationNonMatchingPropertyTypes", new object[] { p0, p1, p2, p3, p4 });
		}

		/// <summary>
		/// A string like "The metadata URI '{0}' references the function import with name '{1}'; however, the name of the expected function import is '{2}'."
		/// </summary>
		// Token: 0x060018C7 RID: 6343 RVA: 0x00057008 File Offset: 0x00055208
		internal static string ReaderValidationUtils_MetadataUriValidationNonMatchingFunctionImportNames(object p0, object p1, object p2)
		{
			return TextRes.GetString("ReaderValidationUtils_MetadataUriValidationNonMatchingFunctionImportNames", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "The metadata URI '{0}' references the function import with name '{1}' and return type '{2}'; however, the expected return type is '{3}'."
		/// </summary>
		// Token: 0x060018C8 RID: 6344 RVA: 0x00057034 File Offset: 0x00055234
		internal static string ReaderValidationUtils_MetadataUriValidationNonMatchingFunctionImportReturnTypes(object p0, object p1, object p2, object p3)
		{
			return TextRes.GetString("ReaderValidationUtils_MetadataUriValidationNonMatchingFunctionImportReturnTypes", new object[] { p0, p1, p2, p3 });
		}

		/// <summary>
		/// A string like "The metadata URI '{0}' references the type '{1}'; however the expected type is '{2}'."
		/// </summary>
		// Token: 0x060018C9 RID: 6345 RVA: 0x00057064 File Offset: 0x00055264
		internal static string ReaderValidationUtils_TypeInMetadataUriDoesNotMatchExpectedType(object p0, object p1, object p2)
		{
			return TextRes.GetString("ReaderValidationUtils_TypeInMetadataUriDoesNotMatchExpectedType", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "The metadata URI '{0}' refers to the item type '{1}' which is not assignable to the expected item type '{2}'."
		/// </summary>
		// Token: 0x060018CA RID: 6346 RVA: 0x00057090 File Offset: 0x00055290
		internal static string ReaderValidationUtils_MetadataUriDoesNotReferTypeAssignableToExpectedType(object p0, object p1, object p2)
		{
			return TextRes.GetString("ReaderValidationUtils_MetadataUriDoesNotReferTypeAssignableToExpectedType", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "The ODataMessageReader has already been used to read a message payload. An ODataMessageReader can only be used once to read a payload for a given message."
		/// </summary>
		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x060018CB RID: 6347 RVA: 0x000570BB File Offset: 0x000552BB
		internal static string ODataMessageReader_ReaderAlreadyUsed
		{
			get
			{
				return TextRes.GetString("ODataMessageReader_ReaderAlreadyUsed");
			}
		}

		/// <summary>
		/// A string like "A top-level error cannot be read from request payloads. Top-level errors are only supported in responses."
		/// </summary>
		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x060018CC RID: 6348 RVA: 0x000570C7 File Offset: 0x000552C7
		internal static string ODataMessageReader_ErrorPayloadInRequest
		{
			get
			{
				return TextRes.GetString("ODataMessageReader_ErrorPayloadInRequest");
			}
		}

		/// <summary>
		/// A string like "A service document cannot be read from request payloads. Service documents are only supported in responses."
		/// </summary>
		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x060018CD RID: 6349 RVA: 0x000570D3 File Offset: 0x000552D3
		internal static string ODataMessageReader_ServiceDocumentInRequest
		{
			get
			{
				return TextRes.GetString("ODataMessageReader_ServiceDocumentInRequest");
			}
		}

		/// <summary>
		/// A string like "A metadata document cannot be read from request payloads. Metadata documents are only supported in responses."
		/// </summary>
		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x060018CE RID: 6350 RVA: 0x000570DF File Offset: 0x000552DF
		internal static string ODataMessageReader_MetadataDocumentInRequest
		{
			get
			{
				return TextRes.GetString("ODataMessageReader_MetadataDocumentInRequest");
			}
		}

		/// <summary>
		/// A string like "The parameter '{0}' is specified with a non-null value, but no metadata is available for the reader. The expected type can only be specified if metadata is made available to the reader."
		/// </summary>
		// Token: 0x060018CF RID: 6351 RVA: 0x000570EC File Offset: 0x000552EC
		internal static string ODataMessageReader_ExpectedTypeSpecifiedWithoutMetadata(object p0)
		{
			return TextRes.GetString("ODataMessageReader_ExpectedTypeSpecifiedWithoutMetadata", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The parameter '{0}' is specified with a non-null value, but no metadata is available for the reader. The entity set can only be specified if metadata is made available to the reader."
		/// </summary>
		// Token: 0x060018D0 RID: 6352 RVA: 0x00057110 File Offset: 0x00055310
		internal static string ODataMessageReader_EntitySetSpecifiedWithoutMetadata(object p0)
		{
			return TextRes.GetString("ODataMessageReader_EntitySetSpecifiedWithoutMetadata", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The parameter '{0}' is specified with a non-null value, but no metadata is available for the reader. The function import can only be specified if metadata is made available to the reader."
		/// </summary>
		// Token: 0x060018D1 RID: 6353 RVA: 0x00057134 File Offset: 0x00055334
		internal static string ODataMessageReader_FunctionImportSpecifiedWithoutMetadata(object p0)
		{
			return TextRes.GetString("ODataMessageReader_FunctionImportSpecifiedWithoutMetadata", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The producing function import '{0}' for a collection reader has the return type '{1}'. Only function imports returning collections of primitive or complex values can be specified as the producing function import for a collection reader."
		/// </summary>
		// Token: 0x060018D2 RID: 6354 RVA: 0x00057158 File Offset: 0x00055358
		internal static string ODataMessageReader_ProducingFunctionImportNonCollectionType(object p0, object p1)
		{
			return TextRes.GetString("ODataMessageReader_ProducingFunctionImportNonCollectionType", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The expected type for a collection reader is of kind '{0}'. Only types of Primitive or ComplexType kind can be specified as the expected type for a collection reader."
		/// </summary>
		// Token: 0x060018D3 RID: 6355 RVA: 0x00057180 File Offset: 0x00055380
		internal static string ODataMessageReader_ExpectedCollectionTypeWrongKind(object p0)
		{
			return TextRes.GetString("ODataMessageReader_ExpectedCollectionTypeWrongKind", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The expected type for property reading is of entity collection kind. Top-level properties can only be of primitive, complex, primitive collection or complex collection kind."
		/// </summary>
		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x060018D4 RID: 6356 RVA: 0x000571A3 File Offset: 0x000553A3
		internal static string ODataMessageReader_ExpectedPropertyTypeEntityCollectionKind
		{
			get
			{
				return TextRes.GetString("ODataMessageReader_ExpectedPropertyTypeEntityCollectionKind");
			}
		}

		/// <summary>
		/// A string like "The expected type for property reading is of entity kind. Top-level properties cannot be of entity type."
		/// </summary>
		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x060018D5 RID: 6357 RVA: 0x000571AF File Offset: 0x000553AF
		internal static string ODataMessageReader_ExpectedPropertyTypeEntityKind
		{
			get
			{
				return TextRes.GetString("ODataMessageReader_ExpectedPropertyTypeEntityKind");
			}
		}

		/// <summary>
		/// A string like "The expected type for property reading is Edm.Stream. Top-level properties cannot be of stream type."
		/// </summary>
		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x060018D6 RID: 6358 RVA: 0x000571BB File Offset: 0x000553BB
		internal static string ODataMessageReader_ExpectedPropertyTypeStream
		{
			get
			{
				return TextRes.GetString("ODataMessageReader_ExpectedPropertyTypeStream");
			}
		}

		/// <summary>
		/// A string like "The expected type for a value is of kind '{0}'. Only types of Primitive kind can be specified as the expected type for reading a value."
		/// </summary>
		// Token: 0x060018D7 RID: 6359 RVA: 0x000571C8 File Offset: 0x000553C8
		internal static string ODataMessageReader_ExpectedValueTypeWrongKind(object p0)
		{
			return TextRes.GetString("ODataMessageReader_ExpectedValueTypeWrongKind", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A missing or empty content type header was found when trying to read a message. The content type header is required."
		/// </summary>
		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x060018D8 RID: 6360 RVA: 0x000571EB File Offset: 0x000553EB
		internal static string ODataMessageReader_NoneOrEmptyContentTypeHeader
		{
			get
			{
				return TextRes.GetString("ODataMessageReader_NoneOrEmptyContentTypeHeader");
			}
		}

		/// <summary>
		/// A string like "The wildcard '*' was detected in the value '{0}' of the content type header. The value of the content type header cannot contain wildcards."
		/// </summary>
		// Token: 0x060018D9 RID: 6361 RVA: 0x000571F8 File Offset: 0x000553F8
		internal static string ODataMessageReader_WildcardInContentType(object p0)
		{
			return TextRes.GetString("ODataMessageReader_WildcardInContentType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Top-level entity reference link collection payloads are not allowed in requests."
		/// </summary>
		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x060018DA RID: 6362 RVA: 0x0005721B File Offset: 0x0005541B
		internal static string ODataMessageReader_EntityReferenceLinksInRequestNotAllowed
		{
			get
			{
				return TextRes.GetString("ODataMessageReader_EntityReferenceLinksInRequestNotAllowed");
			}
		}

		/// <summary>
		/// A string like "GetFormat was called before reading was started. GetFormat can only be called after a read method was called or a reader was created."
		/// </summary>
		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x060018DB RID: 6363 RVA: 0x00057227 File Offset: 0x00055427
		internal static string ODataMessageReader_GetFormatCalledBeforeReadingStarted
		{
			get
			{
				return TextRes.GetString("ODataMessageReader_GetFormatCalledBeforeReadingStarted");
			}
		}

		/// <summary>
		/// A string like "DetectPayloadKind or DetectPayloadKindAsync was called more than once; DetectPayloadKind or DetectPayloadKindAsync can only be called once."
		/// </summary>
		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x060018DC RID: 6364 RVA: 0x00057233 File Offset: 0x00055433
		internal static string ODataMessageReader_DetectPayloadKindMultipleTimes
		{
			get
			{
				return TextRes.GetString("ODataMessageReader_DetectPayloadKindMultipleTimes");
			}
		}

		/// <summary>
		/// A string like "Payload kind detection has not completed. Read or create methods cannot be called on the ODataMessageReader before payload kind detection is complete."
		/// </summary>
		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x060018DD RID: 6365 RVA: 0x0005723F File Offset: 0x0005543F
		internal static string ODataMessageReader_PayloadKindDetectionRunning
		{
			get
			{
				return TextRes.GetString("ODataMessageReader_PayloadKindDetectionRunning");
			}
		}

		/// <summary>
		/// A string like "The ODataMessageReader is using the server behavior for WCF Data Services, as specified in its settings. Payload kind detection is not supported when using the WCF Data services server behavior."
		/// </summary>
		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x060018DE RID: 6366 RVA: 0x0005724B File Offset: 0x0005544B
		internal static string ODataMessageReader_PayloadKindDetectionInServerMode
		{
			get
			{
				return TextRes.GetString("ODataMessageReader_PayloadKindDetectionInServerMode");
			}
		}

		/// <summary>
		/// A string like "A parameter payload cannot be read from a response payload. Parameter payloads are only supported in requests."
		/// </summary>
		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x060018DF RID: 6367 RVA: 0x00057257 File Offset: 0x00055457
		internal static string ODataMessageReader_ParameterPayloadInResponse
		{
			get
			{
				return TextRes.GetString("ODataMessageReader_ParameterPayloadInResponse");
			}
		}

		/// <summary>
		/// A string like "The navigation property '{0}' with singleton cardinality on type '{1}' was specified for reading a collection of entity reference links. A navigation property with collection cardinality has to be provided."
		/// </summary>
		// Token: 0x060018E0 RID: 6368 RVA: 0x00057264 File Offset: 0x00055464
		internal static string ODataMessageReader_SingletonNavigationPropertyForEntityReferenceLinks(object p0, object p1)
		{
			return TextRes.GetString("ODataMessageReader_SingletonNavigationPropertyForEntityReferenceLinks", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "An attempt was made to modify the message. The message cannot be modified."
		/// </summary>
		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x060018E1 RID: 6369 RVA: 0x0005728B File Offset: 0x0005548B
		internal static string ODataMessage_MustNotModifyMessage
		{
			get
			{
				return TextRes.GetString("ODataMessage_MustNotModifyMessage");
			}
		}

		/// <summary>
		/// A string like "The content type '{0}' specifies a batch payload but does not include a batch boundary. In OData, batch payload content types must specify a batch boundary in the '{1}' parameter of the content type."
		/// </summary>
		// Token: 0x060018E2 RID: 6370 RVA: 0x00057298 File Offset: 0x00055498
		internal static string ODataMediaTypeUtils_BoundaryMustBeSpecifiedForBatchPayloads(object p0, object p1)
		{
			return TextRes.GetString("ODataMediaTypeUtils_BoundaryMustBeSpecifiedForBatchPayloads", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "A synchronous operation was called on an asynchronous reader. Calls on a reader instance must be either all synchronous or all asynchronous."
		/// </summary>
		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x060018E3 RID: 6371 RVA: 0x000572BF File Offset: 0x000554BF
		internal static string ODataReaderCore_SyncCallOnAsyncReader
		{
			get
			{
				return TextRes.GetString("ODataReaderCore_SyncCallOnAsyncReader");
			}
		}

		/// <summary>
		/// A string like "An asynchronous operation was called on a synchronous reader. Calls on a reader instance must be either all synchronous or all asynchronous."
		/// </summary>
		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x060018E4 RID: 6372 RVA: 0x000572CB File Offset: 0x000554CB
		internal static string ODataReaderCore_AsyncCallOnSyncReader
		{
			get
			{
				return TextRes.GetString("ODataReaderCore_AsyncCallOnSyncReader");
			}
		}

		/// <summary>
		/// A string like "ODataReader.ReadAsync or ODataReader.Read was called in an invalid state. No further calls can be made to the reader in state '{0}'."
		/// </summary>
		// Token: 0x060018E5 RID: 6373 RVA: 0x000572D8 File Offset: 0x000554D8
		internal static string ODataReaderCore_ReadOrReadAsyncCalledInInvalidState(object p0)
		{
			return TextRes.GetString("ODataReaderCore_ReadOrReadAsyncCalledInInvalidState", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Calling Read or ReadAsync on an ODataReader instance is not allowed in state '{0}'."
		/// </summary>
		// Token: 0x060018E6 RID: 6374 RVA: 0x000572FC File Offset: 0x000554FC
		internal static string ODataReaderCore_NoReadCallsAllowed(object p0)
		{
			return TextRes.GetString("ODataReaderCore_NoReadCallsAllowed", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A node of type '{0}' was read from the JSON reader when trying to read the entries of a feed. A 'StartObject' or 'EndArray' node was expected."
		/// </summary>
		// Token: 0x060018E7 RID: 6375 RVA: 0x00057320 File Offset: 0x00055520
		internal static string ODataJsonReader_CannotReadEntriesOfFeed(object p0)
		{
			return TextRes.GetString("ODataJsonReader_CannotReadEntriesOfFeed", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A node of type '{0}' was read from the JSON reader when trying to read the start of a feed. A 'StartObject' or 'StartArray' node was expected."
		/// </summary>
		// Token: 0x060018E8 RID: 6376 RVA: 0x00057344 File Offset: 0x00055544
		internal static string ODataJsonReader_CannotReadFeedStart(object p0)
		{
			return TextRes.GetString("ODataJsonReader_CannotReadFeedStart", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A node of type '{0}' was read from the JSON reader when trying to read the start of an entry. A 'StartObject' node was expected."
		/// </summary>
		// Token: 0x060018E9 RID: 6377 RVA: 0x00057368 File Offset: 0x00055568
		internal static string ODataJsonReader_CannotReadEntryStart(object p0)
		{
			return TextRes.GetString("ODataJsonReader_CannotReadEntryStart", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Parsing JSON feeds or entries without model is not supported."
		/// </summary>
		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x060018EA RID: 6378 RVA: 0x0005738B File Offset: 0x0005558B
		internal static string ODataJsonReader_ParsingWithoutMetadata
		{
			get
			{
				return TextRes.GetString("ODataJsonReader_ParsingWithoutMetadata");
			}
		}

		/// <summary>
		/// A string like "Primitive values of type 'Edm.Decimal' and 'Edm.Int64' must be quoted in the payload. Make sure the value is quoted."
		/// </summary>
		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x060018EB RID: 6379 RVA: 0x00057397 File Offset: 0x00055597
		internal static string ODataJsonReaderUtils_CannotConvertInt64OrDecimal
		{
			get
			{
				return TextRes.GetString("ODataJsonReaderUtils_CannotConvertInt64OrDecimal");
			}
		}

		/// <summary>
		/// A string like "Cannot convert a value of type 'Edm.Int32' to the expected target type '{0}'."
		/// </summary>
		// Token: 0x060018EC RID: 6380 RVA: 0x000573A4 File Offset: 0x000555A4
		internal static string ODataJsonReaderUtils_CannotConvertInt32(object p0)
		{
			return TextRes.GetString("ODataJsonReaderUtils_CannotConvertInt32", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Cannot convert a value of type 'Edm.Double' to the expected target type '{0}'."
		/// </summary>
		// Token: 0x060018ED RID: 6381 RVA: 0x000573C8 File Offset: 0x000555C8
		internal static string ODataJsonReaderUtils_CannotConvertDouble(object p0)
		{
			return TextRes.GetString("ODataJsonReaderUtils_CannotConvertDouble", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Cannot convert a value of type 'Edm.Boolean' to the expected target type '{0}'."
		/// </summary>
		// Token: 0x060018EE RID: 6382 RVA: 0x000573EC File Offset: 0x000555EC
		internal static string ODataJsonReaderUtils_CannotConvertBoolean(object p0)
		{
			return TextRes.GetString("ODataJsonReaderUtils_CannotConvertBoolean", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Cannot convert a value of type 'Edm.DateTime' to the expected target type '{0}'."
		/// </summary>
		// Token: 0x060018EF RID: 6383 RVA: 0x00057410 File Offset: 0x00055610
		internal static string ODataJsonReaderUtils_CannotConvertDateTime(object p0)
		{
			return TextRes.GetString("ODataJsonReaderUtils_CannotConvertDateTime", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Cannot convert a value of type 'Edm.DateTimeOffset' to the expected target type '{0}'."
		/// </summary>
		// Token: 0x060018F0 RID: 6384 RVA: 0x00057434 File Offset: 0x00055634
		internal static string ODataJsonReaderUtils_CannotConvertDateTimeOffset(object p0)
		{
			return TextRes.GetString("ODataJsonReaderUtils_CannotConvertDateTimeOffset", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Multiple '{0}' properties were found in the value of the '__metadata' property. In OData, the value of the '__metadata' property must have at most one '{0}' property."
		/// </summary>
		// Token: 0x060018F1 RID: 6385 RVA: 0x00057458 File Offset: 0x00055658
		internal static string ODataJsonReaderUtils_MultipleMetadataPropertiesWithSameName(object p0)
		{
			return TextRes.GetString("ODataJsonReaderUtils_MultipleMetadataPropertiesWithSameName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Multiple '{0}' properties were found in an entity reference link wrapper object. In OData, an entity reference link wrapper must have at most one '{0}' property."
		/// </summary>
		// Token: 0x060018F2 RID: 6386 RVA: 0x0005747C File Offset: 0x0005567C
		internal static string ODataJsonReaderUtils_MultipleEntityReferenceLinksWrapperPropertiesWithSameName(object p0)
		{
			return TextRes.GetString("ODataJsonReaderUtils_MultipleEntityReferenceLinksWrapperPropertiesWithSameName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Multiple '{0}' properties were found in an error or inner error object. In OData, an error or inner error must have at most one '{0}' property."
		/// </summary>
		// Token: 0x060018F3 RID: 6387 RVA: 0x000574A0 File Offset: 0x000556A0
		internal static string ODataJsonReaderUtils_MultipleErrorPropertiesWithSameName(object p0)
		{
			return TextRes.GetString("ODataJsonReaderUtils_MultipleErrorPropertiesWithSameName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The '{0}' property in a feed wrapper has a null value. In OData, the '{0}' property must have a non-null value."
		/// </summary>
		// Token: 0x060018F4 RID: 6388 RVA: 0x000574C4 File Offset: 0x000556C4
		internal static string ODataJsonReaderUtils_FeedPropertyWithNullValue(object p0)
		{
			return TextRes.GetString("ODataJsonReaderUtils_FeedPropertyWithNullValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The '{0}' property in the value of the '__mediaresource' property has a null value. In OData, the '{0}' property must have a string value."
		/// </summary>
		// Token: 0x060018F5 RID: 6389 RVA: 0x000574E8 File Offset: 0x000556E8
		internal static string ODataJsonReaderUtils_MediaResourcePropertyWithNullValue(object p0)
		{
			return TextRes.GetString("ODataJsonReaderUtils_MediaResourcePropertyWithNullValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The '{0}' property for a collection of entity reference links has a null value. In OData, the '{0}' property must have a non-null string value."
		/// </summary>
		// Token: 0x060018F6 RID: 6390 RVA: 0x0005750C File Offset: 0x0005570C
		internal static string ODataJsonReaderUtils_EntityReferenceLinksInlineCountWithNullValue(object p0)
		{
			return TextRes.GetString("ODataJsonReaderUtils_EntityReferenceLinksInlineCountWithNullValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The '{0}' property in a collection of entity reference links has a null value. In OData, the '{0}' property must have a non-null string value."
		/// </summary>
		// Token: 0x060018F7 RID: 6391 RVA: 0x00057530 File Offset: 0x00055730
		internal static string ODataJsonReaderUtils_EntityReferenceLinksPropertyWithNullValue(object p0)
		{
			return TextRes.GetString("ODataJsonReaderUtils_EntityReferenceLinksPropertyWithNullValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The '{0}' property in the value of the '__metadata' property has a null value. In OData, the '{0}' property must have a non-null string value."
		/// </summary>
		// Token: 0x060018F8 RID: 6392 RVA: 0x00057554 File Offset: 0x00055754
		internal static string ODataJsonReaderUtils_MetadataPropertyWithNullValue(object p0)
		{
			return TextRes.GetString("ODataJsonReaderUtils_MetadataPropertyWithNullValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The top-level data wrapper object does not have a property 'd'. In JSON responses, a top-level data wrapper object with a 'd' property is expected."
		/// </summary>
		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x060018F9 RID: 6393 RVA: 0x00057577 File Offset: 0x00055777
		internal static string ODataJsonDeserializer_DataWrapperPropertyNotFound
		{
			get
			{
				return TextRes.GetString("ODataJsonDeserializer_DataWrapperPropertyNotFound");
			}
		}

		/// <summary>
		/// A string like "Multiple 'd' properties were found in the top-level data wrapper object. In JSON, the top-level data wrapper object is expected to have a single 'd' property."
		/// </summary>
		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x060018FA RID: 6394 RVA: 0x00057583 File Offset: 0x00055783
		internal static string ODataJsonDeserializer_DataWrapperMultipleProperties
		{
			get
			{
				return TextRes.GetString("ODataJsonDeserializer_DataWrapperMultipleProperties");
			}
		}

		/// <summary>
		/// A string like "A relative URI value '{0}' was specified in the payload, but no base URI for it was found. If the payload contains a relative URI a base URI must be specified on the reader settings."
		/// </summary>
		// Token: 0x060018FB RID: 6395 RVA: 0x00057590 File Offset: 0x00055790
		internal static string ODataJsonDeserializer_RelativeUriUsedWithoutBaseUriSpecified(object p0)
		{
			return TextRes.GetString("ODataJsonDeserializer_RelativeUriUsedWithoutBaseUriSpecified", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Did not find the required 'results' property on the object wrapping a collection in protocol version 2.0 and greater."
		/// </summary>
		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x060018FC RID: 6396 RVA: 0x000575B3 File Offset: 0x000557B3
		internal static string ODataJsonCollectionDeserializer_MissingResultsPropertyForCollection
		{
			get
			{
				return TextRes.GetString("ODataJsonCollectionDeserializer_MissingResultsPropertyForCollection");
			}
		}

		/// <summary>
		/// A string like "A node of type '{0}' was read from the JSON reader when trying to read the items of a collection; however, a 'StartArray' node was expected."
		/// </summary>
		// Token: 0x060018FD RID: 6397 RVA: 0x000575C0 File Offset: 0x000557C0
		internal static string ODataJsonCollectionDeserializer_CannotReadCollectionContentStart(object p0)
		{
			return TextRes.GetString("ODataJsonCollectionDeserializer_CannotReadCollectionContentStart", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Multiple 'results' properties were found for a collection. In OData, a collection cannot have more than one 'results' property."
		/// </summary>
		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x060018FE RID: 6398 RVA: 0x000575E3 File Offset: 0x000557E3
		internal static string ODataJsonCollectionDeserializer_MultipleResultsPropertiesForCollection
		{
			get
			{
				return TextRes.GetString("ODataJsonCollectionDeserializer_MultipleResultsPropertiesForCollection");
			}
		}

		/// <summary>
		/// A string like "Did not find the required 'results' property on the object wrapping an entity reference link in protocol version 2.0 and greater."
		/// </summary>
		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x060018FF RID: 6399 RVA: 0x000575EF File Offset: 0x000557EF
		internal static string ODataJsonEntityReferenceLinkDeserializer_ExpectedEntityReferenceLinksResultsPropertyNotFound
		{
			get
			{
				return TextRes.GetString("ODataJsonEntityReferenceLinkDeserializer_ExpectedEntityReferenceLinksResultsPropertyNotFound");
			}
		}

		/// <summary>
		/// A string like "A node of type '{0}' was read from the JSON reader when trying to read the start of an entity reference link. In OData, entity reference links must be objects."
		/// </summary>
		// Token: 0x06001900 RID: 6400 RVA: 0x000575FC File Offset: 0x000557FC
		internal static string ODataJsonEntityReferenceLinkDeserializer_EntityReferenceLinkMustBeObjectValue(object p0)
		{
			return TextRes.GetString("ODataJsonEntityReferenceLinkDeserializer_EntityReferenceLinkMustBeObjectValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Multiple 'uri' properties were found in an entity reference link object; however, a single 'uri' property was expected."
		/// </summary>
		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x06001901 RID: 6401 RVA: 0x0005761F File Offset: 0x0005581F
		internal static string ODataJsonEntityReferenceLinkDeserializer_MultipleUriPropertiesInEntityReferenceLink
		{
			get
			{
				return TextRes.GetString("ODataJsonEntityReferenceLinkDeserializer_MultipleUriPropertiesInEntityReferenceLink");
			}
		}

		/// <summary>
		/// A string like "The 'uri' property of an entity reference link object cannot have a null value."
		/// </summary>
		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x06001902 RID: 6402 RVA: 0x0005762B File Offset: 0x0005582B
		internal static string ODataJsonEntityReferenceLinkDeserializer_EntityReferenceLinkUriCannotBeNull
		{
			get
			{
				return TextRes.GetString("ODataJsonEntityReferenceLinkDeserializer_EntityReferenceLinkUriCannotBeNull");
			}
		}

		/// <summary>
		/// A string like "Did not find the required 'results' property on the object wrapping a feed."
		/// </summary>
		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x06001903 RID: 6403 RVA: 0x00057637 File Offset: 0x00055837
		internal static string ODataJsonEntryAndFeedDeserializer_ExpectedFeedResultsPropertyNotFound
		{
			get
			{
				return TextRes.GetString("ODataJsonEntryAndFeedDeserializer_ExpectedFeedResultsPropertyNotFound");
			}
		}

		/// <summary>
		/// A string like "A node of type '{0}' was read from the JSON reader when trying to read the entries of a feed; however, a 'StartArray' node was expected."
		/// </summary>
		// Token: 0x06001904 RID: 6404 RVA: 0x00057644 File Offset: 0x00055844
		internal static string ODataJsonEntryAndFeedDeserializer_CannotReadFeedContentStart(object p0)
		{
			return TextRes.GetString("ODataJsonEntryAndFeedDeserializer_CannotReadFeedContentStart", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Multiple '__metadata' properties were found in an entry. In OData, an entry can only contain one '__metadata' property."
		/// </summary>
		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x06001905 RID: 6405 RVA: 0x00057667 File Offset: 0x00055867
		internal static string ODataJsonEntryAndFeedDeserializer_MultipleMetadataPropertiesInEntryValue
		{
			get
			{
				return TextRes.GetString("ODataJsonEntryAndFeedDeserializer_MultipleMetadataPropertiesInEntryValue");
			}
		}

		/// <summary>
		/// A string like "Multiple 'uri' properties were found in the deferred link object; however, a single 'uri' property was expected."
		/// </summary>
		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x06001906 RID: 6406 RVA: 0x00057673 File Offset: 0x00055873
		internal static string ODataJsonEntryAndFeedDeserializer_MultipleUriPropertiesInDeferredLink
		{
			get
			{
				return TextRes.GetString("ODataJsonEntryAndFeedDeserializer_MultipleUriPropertiesInDeferredLink");
			}
		}

		/// <summary>
		/// A string like "The 'uri' property of a deferred link object cannot have a null value."
		/// </summary>
		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x06001907 RID: 6407 RVA: 0x0005767F File Offset: 0x0005587F
		internal static string ODataJsonEntryAndFeedDeserializer_DeferredLinkUriCannotBeNull
		{
			get
			{
				return TextRes.GetString("ODataJsonEntryAndFeedDeserializer_DeferredLinkUriCannotBeNull");
			}
		}

		/// <summary>
		/// A string like "The 'uri' property was not found in a deferred link object. A single 'uri' property is expected."
		/// </summary>
		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x06001908 RID: 6408 RVA: 0x0005768B File Offset: 0x0005588B
		internal static string ODataJsonEntryAndFeedDeserializer_DeferredLinkMissingUri
		{
			get
			{
				return TextRes.GetString("ODataJsonEntryAndFeedDeserializer_DeferredLinkMissingUri");
			}
		}

		/// <summary>
		/// A string like "A 'PrimitiveValue' node with non-null value was found when trying to read the value of a navigation property; however, a 'StartArray' node, a 'StartObject' node, or a 'PrimitiveValue' node with null value was expected."
		/// </summary>
		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x06001909 RID: 6409 RVA: 0x00057697 File Offset: 0x00055897
		internal static string ODataJsonEntryAndFeedDeserializer_CannotReadNavigationPropertyValue
		{
			get
			{
				return TextRes.GetString("ODataJsonEntryAndFeedDeserializer_CannotReadNavigationPropertyValue");
			}
		}

		/// <summary>
		/// A string like "Found multiple 'results' properties in the object wrapping a feed in protocol version 2.0 and greater. In OData, the feed wrapping object can only contain a single 'results' property."
		/// </summary>
		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x0600190A RID: 6410 RVA: 0x000576A3 File Offset: 0x000558A3
		internal static string ODataJsonEntryAndFeedDeserializer_MultipleFeedResultsPropertiesFound
		{
			get
			{
				return TextRes.GetString("ODataJsonEntryAndFeedDeserializer_MultipleFeedResultsPropertiesFound");
			}
		}

		/// <summary>
		/// A string like "Multiple '{0}' properties were found for a stream reference value. In OData, a stream reference value can only contain one '{0}' property."
		/// </summary>
		// Token: 0x0600190B RID: 6411 RVA: 0x000576B0 File Offset: 0x000558B0
		internal static string ODataJsonEntryAndFeedDeserializer_MultipleMetadataPropertiesForStreamProperty(object p0)
		{
			return TextRes.GetString("ODataJsonEntryAndFeedDeserializer_MultipleMetadataPropertiesForStreamProperty", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Could not parse an expected stream reference value. In OData, a stream reference value must be a JSON object with a single property called '__mediaresource'."
		/// </summary>
		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x0600190C RID: 6412 RVA: 0x000576D3 File Offset: 0x000558D3
		internal static string ODataJsonEntryAndFeedDeserializer_CannotParseStreamReference
		{
			get
			{
				return TextRes.GetString("ODataJsonEntryAndFeedDeserializer_CannotParseStreamReference");
			}
		}

		/// <summary>
		/// A string like "Found a node of type '{1}' when starting to read the property value, however a node of type 'StartObject' was expected. The '{0}' property of an entry metadata must have an object value. "
		/// </summary>
		// Token: 0x0600190D RID: 6413 RVA: 0x000576E0 File Offset: 0x000558E0
		internal static string ODataJsonEntryAndFeedDeserializer_PropertyInEntryMustHaveObjectValue(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonEntryAndFeedDeserializer_PropertyInEntryMustHaveObjectValue", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "A node of type '{0}' was read from the JSON reader when trying to read the contents of a resource reference navigation link; however, a 'StartObject' node or 'PrimitiveValue' node with null value was expected."
		/// </summary>
		// Token: 0x0600190E RID: 6414 RVA: 0x00057708 File Offset: 0x00055908
		internal static string ODataJsonEntryAndFeedDeserializer_CannotReadSingletonNavigationPropertyValue(object p0)
		{
			return TextRes.GetString("ODataJsonEntryAndFeedDeserializer_CannotReadSingletonNavigationPropertyValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A node of type '{0}' was read from the JSON reader when trying to read the contents of an entity set reference navigation link; however, a 'StartObject' or 'StartArray' node was expected."
		/// </summary>
		// Token: 0x0600190F RID: 6415 RVA: 0x0005772C File Offset: 0x0005592C
		internal static string ODataJsonEntryAndFeedDeserializer_CannotReadCollectionNavigationPropertyValue(object p0)
		{
			return TextRes.GetString("ODataJsonEntryAndFeedDeserializer_CannotReadCollectionNavigationPropertyValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A stream property was found in a JSON request payload. Stream properties are only supported in responses."
		/// </summary>
		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x06001910 RID: 6416 RVA: 0x0005774F File Offset: 0x0005594F
		internal static string ODataJsonEntryAndFeedDeserializer_StreamPropertyInRequest
		{
			get
			{
				return TextRes.GetString("ODataJsonEntryAndFeedDeserializer_StreamPropertyInRequest");
			}
		}

		/// <summary>
		/// A string like "An annotation group with a null or empty name was found for an entry. In OData, annotation groups must have a non-null, non-empty name that is unique across the entire payload."
		/// </summary>
		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x06001911 RID: 6417 RVA: 0x0005775B File Offset: 0x0005595B
		internal static string ODataJsonLightEntryAndFeedSerializer_AnnotationGroupWithoutName
		{
			get
			{
				return TextRes.GetString("ODataJsonLightEntryAndFeedSerializer_AnnotationGroupWithoutName");
			}
		}

		/// <summary>
		/// A string like "An annotation group member with an empty name was found for the annotation group with name '{0}'. In OData, annotation group members must have a non-null, non-empty names."
		/// </summary>
		// Token: 0x06001912 RID: 6418 RVA: 0x00057768 File Offset: 0x00055968
		internal static string ODataJsonLightEntryAndFeedSerializer_AnnotationGroupMemberWithoutName(object p0)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedSerializer_AnnotationGroupMemberWithoutName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An annotation group member with name '{0}' in annotation group '{1}' has an invalid value. In OData, annotation group member values must be strings; values of type '{2}' are not supported."
		/// </summary>
		// Token: 0x06001913 RID: 6419 RVA: 0x0005778C File Offset: 0x0005598C
		internal static string ODataJsonLightEntryAndFeedSerializer_AnnotationGroupMemberWithInvalidValue(object p0, object p1, object p2)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedSerializer_AnnotationGroupMemberWithInvalidValue", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "A JSON Light annotation group was detected when writing a request payload. In OData, JSON Light annotation groups are only supported in responses."
		/// </summary>
		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x06001914 RID: 6420 RVA: 0x000577B7 File Offset: 0x000559B7
		internal static string ODataJsonLightEntryAndFeedSerializer_AnnotationGroupInRequest
		{
			get
			{
				return TextRes.GetString("ODataJsonLightEntryAndFeedSerializer_AnnotationGroupInRequest");
			}
		}

		/// <summary>
		/// A string like "An annotation group member with name '{0}' in annotation group '{1}' is not an annotation. In OData, JSON Light annotation groups can only contain instance and property annotations."
		/// </summary>
		// Token: 0x06001915 RID: 6421 RVA: 0x000577C4 File Offset: 0x000559C4
		internal static string ODataJsonLightEntryAndFeedSerializer_AnnotationGroupMemberMustBeAnnotation(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedSerializer_AnnotationGroupMemberMustBeAnnotation", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Multiple annotation groups with name '{0}' were found in the payload. In OData, annotation group names must be unique for the entire payload and the same annotation group instance has to be used for its declaration and when referencing it."
		/// </summary>
		// Token: 0x06001916 RID: 6422 RVA: 0x000577EC File Offset: 0x000559EC
		internal static string ODataJsonLightEntryAndFeedSerializer_DuplicateAnnotationGroup(object p0)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedSerializer_DuplicateAnnotationGroup", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Multiple operations have the same 'Metadata' property value of '{0}'. The 'Target' property value of these operations must be set to a non-null value."
		/// </summary>
		// Token: 0x06001917 RID: 6423 RVA: 0x00057810 File Offset: 0x00055A10
		internal static string ODataJsonLightEntryAndFeedSerializer_ActionsAndFunctionsGroupMustSpecifyTarget(object p0)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedSerializer_ActionsAndFunctionsGroupMustSpecifyTarget", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Multiple operations have the same 'Metadata' property value of '{0}' and the same 'Target' property value of '{1}'. When multiple operations have the same 'Metadata' property value, their 'Target' property values must be unique."
		/// </summary>
		// Token: 0x06001918 RID: 6424 RVA: 0x00057834 File Offset: 0x00055A34
		internal static string ODataJsonLightEntryAndFeedSerializer_ActionsAndFunctionsGroupMustNotHaveDuplicateTarget(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedSerializer_ActionsAndFunctionsGroupMustNotHaveDuplicateTarget", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "A property with name '{0}' was found in the error object when reading a top-level error. In OData, a top-level error object must have exactly one property with name 'error'."
		/// </summary>
		// Token: 0x06001919 RID: 6425 RVA: 0x0005785C File Offset: 0x00055A5C
		internal static string ODataJsonErrorDeserializer_TopLevelErrorWithInvalidProperty(object p0)
		{
			return TextRes.GetString("ODataJsonErrorDeserializer_TopLevelErrorWithInvalidProperty", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A property with name '{0}' was found in the message value of a top-level error. In OData, the message value of a top-level error value can only have properties with name 'lang' or 'value'."
		/// </summary>
		// Token: 0x0600191A RID: 6426 RVA: 0x00057880 File Offset: 0x00055A80
		internal static string ODataJsonErrorDeserializer_TopLevelErrorMessageValueWithInvalidProperty(object p0)
		{
			return TextRes.GetString("ODataJsonErrorDeserializer_TopLevelErrorMessageValueWithInvalidProperty", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A property with name '{0}' was found in the error value of a top-level error. In OData, a top-level error value can only have properties with name 'code', 'message', or 'innererror'."
		/// </summary>
		// Token: 0x0600191B RID: 6427 RVA: 0x000578A4 File Offset: 0x00055AA4
		internal static string ODataVerboseJsonErrorDeserializer_TopLevelErrorValueWithInvalidProperty(object p0)
		{
			return TextRes.GetString("ODataVerboseJsonErrorDeserializer_TopLevelErrorValueWithInvalidProperty", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Parsing a JSON top-level property without a model is not supported."
		/// </summary>
		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x0600191C RID: 6428 RVA: 0x000578C7 File Offset: 0x00055AC7
		internal static string ODataJsonPropertyAndValueDeserializer_TopLevelPropertyWithoutMetadata
		{
			get
			{
				return TextRes.GetString("ODataJsonPropertyAndValueDeserializer_TopLevelPropertyWithoutMetadata");
			}
		}

		/// <summary>
		/// A string like "Either zero or more than one top-level properties were found. A top-level property must be represented as a JSON object with exactly one property."
		/// </summary>
		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x0600191D RID: 6429 RVA: 0x000578D3 File Offset: 0x00055AD3
		internal static string ODataJsonPropertyAndValueDeserializer_InvalidTopLevelPropertyPayload
		{
			get
			{
				return TextRes.GetString("ODataJsonPropertyAndValueDeserializer_InvalidTopLevelPropertyPayload");
			}
		}

		/// <summary>
		/// A string like "A node of type '{0}' was read from the JSON reader when trying to read a value of a property; however, a 'PrimitiveValue' or 'StartObject' node was expected."
		/// </summary>
		// Token: 0x0600191E RID: 6430 RVA: 0x000578E0 File Offset: 0x00055AE0
		internal static string ODataJsonPropertyAndValueDeserializer_CannotReadPropertyValue(object p0)
		{
			return TextRes.GetString("ODataJsonPropertyAndValueDeserializer_CannotReadPropertyValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Multiple '__metadata' properties were found in a complex value. In OData, a complex value can only have one '__metadata' property."
		/// </summary>
		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x0600191F RID: 6431 RVA: 0x00057903 File Offset: 0x00055B03
		internal static string ODataJsonPropertyAndValueDeserializer_MultipleMetadataPropertiesInComplexValue
		{
			get
			{
				return TextRes.GetString("ODataJsonPropertyAndValueDeserializer_MultipleMetadataPropertiesInComplexValue");
			}
		}

		/// <summary>
		/// A string like "Multiple '{0}' properties were found in a collection. In OData, a collection can only have one '{0}' property."
		/// </summary>
		// Token: 0x06001920 RID: 6432 RVA: 0x00057910 File Offset: 0x00055B10
		internal static string ODataJsonPropertyAndValueDeserializer_MultiplePropertiesInCollectionWrapper(object p0)
		{
			return TextRes.GetString("ODataJsonPropertyAndValueDeserializer_MultiplePropertiesInCollectionWrapper", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A collection was found without the 'results' property. In OData, each collection must be represented as a JSON object with a property 'results'."
		/// </summary>
		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x06001921 RID: 6433 RVA: 0x00057933 File Offset: 0x00055B33
		internal static string ODataJsonPropertyAndValueDeserializer_CollectionWithoutResults
		{
			get
			{
				return TextRes.GetString("ODataJsonPropertyAndValueDeserializer_CollectionWithoutResults");
			}
		}

		/// <summary>
		/// A string like "The 'type' property value '{0}' is not a valid type name. The value of the 'type' property must be a non-empty string."
		/// </summary>
		// Token: 0x06001922 RID: 6434 RVA: 0x00057940 File Offset: 0x00055B40
		internal static string ODataJsonPropertyAndValueDeserializer_InvalidTypeName(object p0)
		{
			return TextRes.GetString("ODataJsonPropertyAndValueDeserializer_InvalidTypeName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The 'type' property value '{0}' is not valid. The type name can only be specified when the primitive property is a spatial property. Please make sure that the type name is either a spatial type name or a non-primitive type name."
		/// </summary>
		// Token: 0x06001923 RID: 6435 RVA: 0x00057964 File Offset: 0x00055B64
		internal static string ODataJsonPropertyAndValueDeserializer_InvalidPrimitiveTypeName(object p0)
		{
			return TextRes.GetString("ODataJsonPropertyAndValueDeserializer_InvalidPrimitiveTypeName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Found a node of type '{0}' when starting to read the property value; however, a node of type 'StartObject' was expected. The '__metadata' property must have an object value."
		/// </summary>
		// Token: 0x06001924 RID: 6436 RVA: 0x00057988 File Offset: 0x00055B88
		internal static string ODataJsonPropertyAndValueDeserializer_MetadataPropertyMustHaveObjectValue(object p0)
		{
			return TextRes.GetString("ODataJsonPropertyAndValueDeserializer_MetadataPropertyMustHaveObjectValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Multiple 'EntitySets' properties were found for a service document. In OData, a service document must have exactly one 'EntitySets' property."
		/// </summary>
		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x06001925 RID: 6437 RVA: 0x000579AB File Offset: 0x00055BAB
		internal static string ODataJsonServiceDocumentDeserializer_MultipleEntitySetsPropertiesForServiceDocument
		{
			get
			{
				return TextRes.GetString("ODataJsonServiceDocumentDeserializer_MultipleEntitySetsPropertiesForServiceDocument");
			}
		}

		/// <summary>
		/// A string like "No 'EntitySets' property was found for a service document. In OData, a service document must have exactly one 'EntitySets' property."
		/// </summary>
		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x06001926 RID: 6438 RVA: 0x000579B7 File Offset: 0x00055BB7
		internal static string ODataJsonServiceDocumentDeserializer_NoEntitySetsPropertyForServiceDocument
		{
			get
			{
				return TextRes.GetString("ODataJsonServiceDocumentDeserializer_NoEntitySetsPropertyForServiceDocument");
			}
		}

		/// <summary>
		/// A string like "ODataCollectionReader.ReadAsync or ODataCollectionReader.Read was called in an invalid state. No further calls can be made to the reader in state '{0}'."
		/// </summary>
		// Token: 0x06001927 RID: 6439 RVA: 0x000579C4 File Offset: 0x00055BC4
		internal static string ODataCollectionReaderCore_ReadOrReadAsyncCalledInInvalidState(object p0)
		{
			return TextRes.GetString("ODataCollectionReaderCore_ReadOrReadAsyncCalledInInvalidState", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A synchronous operation was called on an asynchronous collection reader. All calls on a collection reader instance must be either synchronous or asynchronous."
		/// </summary>
		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x06001928 RID: 6440 RVA: 0x000579E7 File Offset: 0x00055BE7
		internal static string ODataCollectionReaderCore_SyncCallOnAsyncReader
		{
			get
			{
				return TextRes.GetString("ODataCollectionReaderCore_SyncCallOnAsyncReader");
			}
		}

		/// <summary>
		/// A string like "An asynchronous operation was called on a synchronous collection reader. All calls on a collection reader instance must be either synchronous or asynchronous."
		/// </summary>
		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x06001929 RID: 6441 RVA: 0x000579F3 File Offset: 0x00055BF3
		internal static string ODataCollectionReaderCore_AsyncCallOnSyncReader
		{
			get
			{
				return TextRes.GetString("ODataCollectionReaderCore_AsyncCallOnSyncReader");
			}
		}

		/// <summary>
		/// A string like "The current state of the collection reader is '{0}'; however, the expected item type of a collection reader can only be set in state '{1}'."
		/// </summary>
		// Token: 0x0600192A RID: 6442 RVA: 0x00057A00 File Offset: 0x00055C00
		internal static string ODataCollectionReaderCore_ExpectedItemTypeSetInInvalidState(object p0, object p1)
		{
			return TextRes.GetString("ODataCollectionReaderCore_ExpectedItemTypeSetInInvalidState", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "ODataParameterReader.ReadAsync or ODataParameterReader.Read was called in an invalid state. No further calls can be made to the reader in state '{0}'."
		/// </summary>
		// Token: 0x0600192B RID: 6443 RVA: 0x00057A28 File Offset: 0x00055C28
		internal static string ODataParameterReaderCore_ReadOrReadAsyncCalledInInvalidState(object p0)
		{
			return TextRes.GetString("ODataParameterReaderCore_ReadOrReadAsyncCalledInInvalidState", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A synchronous operation was called on an asynchronous parameter reader. All calls on a parameter reader instance must be either synchronous or asynchronous."
		/// </summary>
		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x0600192C RID: 6444 RVA: 0x00057A4B File Offset: 0x00055C4B
		internal static string ODataParameterReaderCore_SyncCallOnAsyncReader
		{
			get
			{
				return TextRes.GetString("ODataParameterReaderCore_SyncCallOnAsyncReader");
			}
		}

		/// <summary>
		/// A string like "An asynchronous operation was called on a synchronous parameter reader. All calls on a parameter reader instance must be either synchronous or asynchronous."
		/// </summary>
		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x0600192D RID: 6445 RVA: 0x00057A57 File Offset: 0x00055C57
		internal static string ODataParameterReaderCore_AsyncCallOnSyncReader
		{
			get
			{
				return TextRes.GetString("ODataParameterReaderCore_AsyncCallOnSyncReader");
			}
		}

		/// <summary>
		/// A string like "ODataParameterReader.ReadAsync or ODataParameterReader.Read was called in the '{0}' state. '{1}' must be called in this state, and the created reader must be in the 'Completed' state before the next ODataParameterReader.ReadAsync or ODataParameterReader.Read can be called."
		/// </summary>
		// Token: 0x0600192E RID: 6446 RVA: 0x00057A64 File Offset: 0x00055C64
		internal static string ODataParameterReaderCore_SubReaderMustBeCreatedAndReadToCompletionBeforeTheNextReadOrReadAsyncCall(object p0, object p1)
		{
			return TextRes.GetString("ODataParameterReaderCore_SubReaderMustBeCreatedAndReadToCompletionBeforeTheNextReadOrReadAsyncCall", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "ODataParameterReader.ReadAsync or ODataParameterReader.Read was called in the '{0}' state and '{1}' was called but the created reader is not in the 'Completed' state. The created reader must be in 'Completed' state before the next ODataParameterReader.ReadAsync or ODataParameterReader.Read can be called."
		/// </summary>
		// Token: 0x0600192F RID: 6447 RVA: 0x00057A8C File Offset: 0x00055C8C
		internal static string ODataParameterReaderCore_SubReaderMustBeInCompletedStateBeforeTheNextReadOrReadAsyncCall(object p0, object p1)
		{
			return TextRes.GetString("ODataParameterReaderCore_SubReaderMustBeInCompletedStateBeforeTheNextReadOrReadAsyncCall", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "You cannot call the method '{0}' in state '{1}'."
		/// </summary>
		// Token: 0x06001930 RID: 6448 RVA: 0x00057AB4 File Offset: 0x00055CB4
		internal static string ODataParameterReaderCore_InvalidCreateReaderMethodCalledForState(object p0, object p1)
		{
			return TextRes.GetString("ODataParameterReaderCore_InvalidCreateReaderMethodCalledForState", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The '{0}' method has already been called for the parameter '{1}'. Only one create reader method call is allowed for each entry, feed, or collection parameter."
		/// </summary>
		// Token: 0x06001931 RID: 6449 RVA: 0x00057ADC File Offset: 0x00055CDC
		internal static string ODataParameterReaderCore_CreateReaderAlreadyCalled(object p0, object p1)
		{
			return TextRes.GetString("ODataParameterReaderCore_CreateReaderAlreadyCalled", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The parameter '{0}' in the request payload is not a valid parameter for the function import '{1}'."
		/// </summary>
		// Token: 0x06001932 RID: 6450 RVA: 0x00057B04 File Offset: 0x00055D04
		internal static string ODataParameterReaderCore_ParameterNameNotInMetadata(object p0, object p1)
		{
			return TextRes.GetString("ODataParameterReaderCore_ParameterNameNotInMetadata", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Multiple parameters with the name '{0}' were found in the request payload."
		/// </summary>
		// Token: 0x06001933 RID: 6451 RVA: 0x00057B2C File Offset: 0x00055D2C
		internal static string ODataParameterReaderCore_DuplicateParametersInPayload(object p0)
		{
			return TextRes.GetString("ODataParameterReaderCore_DuplicateParametersInPayload", new object[] { p0 });
		}

		/// <summary>
		/// A string like "One or more parameters of the function import '{0}' are missing from the request payload. The missing parameters are: {1}."
		/// </summary>
		// Token: 0x06001934 RID: 6452 RVA: 0x00057B50 File Offset: 0x00055D50
		internal static string ODataParameterReaderCore_ParametersMissingInPayload(object p0, object p1)
		{
			return TextRes.GetString("ODataParameterReaderCore_ParametersMissingInPayload", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The parameter '{0}' is of the '{1}' primitive type, which is not supported."
		/// </summary>
		// Token: 0x06001935 RID: 6453 RVA: 0x00057B78 File Offset: 0x00055D78
		internal static string ODataJsonParameterReader_UnsupportedPrimitiveParameterType(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonParameterReader_UnsupportedPrimitiveParameterType", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The parameter '{0}' is of an unsupported type kind '{1}'. The supported type kinds are Primitive, Complex, Primitive Collection and Complex Collection."
		/// </summary>
		// Token: 0x06001936 RID: 6454 RVA: 0x00057BA0 File Offset: 0x00055DA0
		internal static string ODataJsonParameterReader_UnsupportedParameterTypeKind(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonParameterReader_UnsupportedParameterTypeKind", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "When trying to read a null collection parameter value in verbose JSON, a node of type '{0}' with the value '{1}' was read from the JSON reader; however, a 'null' value was expected."
		/// </summary>
		// Token: 0x06001937 RID: 6455 RVA: 0x00057BC8 File Offset: 0x00055DC8
		internal static string ODataJsonParameterReader_NullCollectionExpected(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonParameterReader_NullCollectionExpected", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The parameter '{0}' is specified with a null value. For JSON, the '{0}' argument to the 'CreateParameterReader' method cannot be null."
		/// </summary>
		// Token: 0x06001938 RID: 6456 RVA: 0x00057BF0 File Offset: 0x00055DF0
		internal static string ODataJsonInputContext_FunctionImportCannotBeNullForCreateParameterReader(object p0)
		{
			return TextRes.GetString("ODataJsonInputContext_FunctionImportCannotBeNullForCreateParameterReader", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A node of type '{0}' was read from the JSON reader when trying to read the start of a collection with a collection wrapper object. A 'StartObject' node was expected."
		/// </summary>
		// Token: 0x06001939 RID: 6457 RVA: 0x00057C14 File Offset: 0x00055E14
		internal static string ODataJsonCollectionReader_CannotReadWrappedCollectionStart(object p0)
		{
			return TextRes.GetString("ODataJsonCollectionReader_CannotReadWrappedCollectionStart", new object[] { p0 });
		}

		/// <summary>
		/// A string like "When trying to read the start of a collection without a collection wrapper object, a node of type '{0}' was read from the JSON reader; however, a 'StartArray' node was expected."
		/// </summary>
		// Token: 0x0600193A RID: 6458 RVA: 0x00057C38 File Offset: 0x00055E38
		internal static string ODataJsonCollectionReader_CannotReadCollectionStart(object p0)
		{
			return TextRes.GetString("ODataJsonCollectionReader_CannotReadCollectionStart", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Parsing JSON collections without model is not supported."
		/// </summary>
		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x0600193B RID: 6459 RVA: 0x00057C5B File Offset: 0x00055E5B
		internal static string ODataJsonCollectionReader_ParsingWithoutMetadata
		{
			get
			{
				return TextRes.GetString("ODataJsonCollectionReader_ParsingWithoutMetadata");
			}
		}

		/// <summary>
		/// A string like "The 'Metadata' property on an {0} must be set to a non-null value."
		/// </summary>
		// Token: 0x0600193C RID: 6460 RVA: 0x00057C68 File Offset: 0x00055E68
		internal static string ValidationUtils_ActionsAndFunctionsMustSpecifyMetadata(object p0)
		{
			return TextRes.GetString("ValidationUtils_ActionsAndFunctionsMustSpecifyMetadata", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The 'Target' property on an {0} must be set to a non-null value."
		/// </summary>
		// Token: 0x0600193D RID: 6461 RVA: 0x00057C8C File Offset: 0x00055E8C
		internal static string ValidationUtils_ActionsAndFunctionsMustSpecifyTarget(object p0)
		{
			return TextRes.GetString("ValidationUtils_ActionsAndFunctionsMustSpecifyTarget", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The '{0}' enumerable contains a null item. This enumerable cannot contain null items."
		/// </summary>
		// Token: 0x0600193E RID: 6462 RVA: 0x00057CB0 File Offset: 0x00055EB0
		internal static string ValidationUtils_EnumerableContainsANullItem(object p0)
		{
			return TextRes.GetString("ValidationUtils_EnumerableContainsANullItem", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The 'Name' property on an ODataAssociationLink must be set to a non-empty string."
		/// </summary>
		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x0600193F RID: 6463 RVA: 0x00057CD3 File Offset: 0x00055ED3
		internal static string ValidationUtils_AssociationLinkMustSpecifyName
		{
			get
			{
				return TextRes.GetString("ValidationUtils_AssociationLinkMustSpecifyName");
			}
		}

		/// <summary>
		/// A string like "The 'Url' property on an ODataAssociationLink must be set to a non-null value that represents the association or associations the link references."
		/// </summary>
		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x06001940 RID: 6464 RVA: 0x00057CDF File Offset: 0x00055EDF
		internal static string ValidationUtils_AssociationLinkMustSpecifyUrl
		{
			get
			{
				return TextRes.GetString("ValidationUtils_AssociationLinkMustSpecifyUrl");
			}
		}

		/// <summary>
		/// A string like "An empty type name was found; the name of a type cannot be an empty string."
		/// </summary>
		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x06001941 RID: 6465 RVA: 0x00057CEB File Offset: 0x00055EEB
		internal static string ValidationUtils_TypeNameMustNotBeEmpty
		{
			get
			{
				return TextRes.GetString("ValidationUtils_TypeNameMustNotBeEmpty");
			}
		}

		/// <summary>
		/// A string like "The property '{0}' does not exist on type '{1}'. Make sure to only use property names that are defined by the type."
		/// </summary>
		// Token: 0x06001942 RID: 6466 RVA: 0x00057CF8 File Offset: 0x00055EF8
		internal static string ValidationUtils_PropertyDoesNotExistOnType(object p0, object p1)
		{
			return TextRes.GetString("ValidationUtils_PropertyDoesNotExistOnType", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The 'Url' property on a resource collection must be set to a non-null value."
		/// </summary>
		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x06001943 RID: 6467 RVA: 0x00057D1F File Offset: 0x00055F1F
		internal static string ValidationUtils_ResourceCollectionMustSpecifyUrl
		{
			get
			{
				return TextRes.GetString("ValidationUtils_ResourceCollectionMustSpecifyUrl");
			}
		}

		/// <summary>
		/// A string like "A resource collection without a Url was detected; a resource collection must have a non-null Url value."
		/// </summary>
		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x06001944 RID: 6468 RVA: 0x00057D2B File Offset: 0x00055F2B
		internal static string ValidationUtils_ResourceCollectionUrlMustNotBeNull
		{
			get
			{
				return TextRes.GetString("ValidationUtils_ResourceCollectionUrlMustNotBeNull");
			}
		}

		/// <summary>
		/// A string like "A primitive value was specified; however, a value of the non-primitive type '{0}' was expected."
		/// </summary>
		// Token: 0x06001945 RID: 6469 RVA: 0x00057D38 File Offset: 0x00055F38
		internal static string ValidationUtils_NonPrimitiveTypeForPrimitiveValue(object p0)
		{
			return TextRes.GetString("ValidationUtils_NonPrimitiveTypeForPrimitiveValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Unsupported primitive type. A primitive type could not be determined for an instance of type '{0}'."
		/// </summary>
		// Token: 0x06001946 RID: 6470 RVA: 0x00057D5C File Offset: 0x00055F5C
		internal static string ValidationUtils_UnsupportedPrimitiveType(object p0)
		{
			return TextRes.GetString("ValidationUtils_UnsupportedPrimitiveType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An incompatible primitive type '{0}[Nullable={1}]' was found for an item that was expected to be of type '{2}[Nullable={3}]'."
		/// </summary>
		// Token: 0x06001947 RID: 6471 RVA: 0x00057D80 File Offset: 0x00055F80
		internal static string ValidationUtils_IncompatiblePrimitiveItemType(object p0, object p1, object p2, object p3)
		{
			return TextRes.GetString("ValidationUtils_IncompatiblePrimitiveItemType", new object[] { p0, p1, p2, p3 });
		}

		/// <summary>
		/// A string like "A null value was detected in the items of a collection property value; non-streaming instances of collection types do not support null values as items."
		/// </summary>
		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x06001948 RID: 6472 RVA: 0x00057DAF File Offset: 0x00055FAF
		internal static string ValidationUtils_NonStreamingCollectionElementsMustNotBeNull
		{
			get
			{
				return TextRes.GetString("ValidationUtils_NonStreamingCollectionElementsMustNotBeNull");
			}
		}

		/// <summary>
		/// A string like "Type name '{0}' is an invalid collection type name; a collection type name must be in the format 'Collection(&lt;itemTypeName&gt;)'."
		/// </summary>
		// Token: 0x06001949 RID: 6473 RVA: 0x00057DBC File Offset: 0x00055FBC
		internal static string ValidationUtils_InvalidCollectionTypeName(object p0)
		{
			return TextRes.GetString("ValidationUtils_InvalidCollectionTypeName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A type named '{0}' could not be resolved by the model. When a model is available, each type name must resolve to a valid type."
		/// </summary>
		// Token: 0x0600194A RID: 6474 RVA: 0x00057DE0 File Offset: 0x00055FE0
		internal static string ValidationUtils_UnrecognizedTypeName(object p0)
		{
			return TextRes.GetString("ValidationUtils_UnrecognizedTypeName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Incompatible type kinds were found. The type '{0}' was found to be of kind '{2}' instead of the expected kind '{1}'."
		/// </summary>
		// Token: 0x0600194B RID: 6475 RVA: 0x00057E04 File Offset: 0x00056004
		internal static string ValidationUtils_IncorrectTypeKind(object p0, object p1, object p2)
		{
			return TextRes.GetString("ValidationUtils_IncorrectTypeKind", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "Incompatible type kinds were found. Found type kind '{0}' instead of the expected kind '{1}'."
		/// </summary>
		// Token: 0x0600194C RID: 6476 RVA: 0x00057E30 File Offset: 0x00056030
		internal static string ValidationUtils_IncorrectTypeKindNoTypeName(object p0, object p1)
		{
			return TextRes.GetString("ValidationUtils_IncorrectTypeKindNoTypeName", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "A value with type '{0}' was found, which is of kind '{1}'. Value can only be of kind 'Primitive', 'Complex' or 'Collection'."
		/// </summary>
		// Token: 0x0600194D RID: 6477 RVA: 0x00057E58 File Offset: 0x00056058
		internal static string ValidationUtils_IncorrectValueTypeKind(object p0, object p1)
		{
			return TextRes.GetString("ValidationUtils_IncorrectValueTypeKind", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The 'Name' property on an ODataNavigationLink must be set to a non-empty string."
		/// </summary>
		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x0600194E RID: 6478 RVA: 0x00057E7F File Offset: 0x0005607F
		internal static string ValidationUtils_LinkMustSpecifyName
		{
			get
			{
				return TextRes.GetString("ValidationUtils_LinkMustSpecifyName");
			}
		}

		/// <summary>
		/// A string like "The property '{0}' cannot be a stream property because it is not of kind EdmPrimitiveTypeKind.Stream."
		/// </summary>
		// Token: 0x0600194F RID: 6479 RVA: 0x00057E8C File Offset: 0x0005608C
		internal static string ValidationUtils_MismatchPropertyKindForStreamProperty(object p0)
		{
			return TextRes.GetString("ValidationUtils_MismatchPropertyKindForStreamProperty", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The ETag value '{0}' is not valid. An ETag value must be a quoted string or 'W/' followed by a quoted string. Refer to HTTP RFC 2616 for details on valid ETag formats."
		/// </summary>
		// Token: 0x06001950 RID: 6480 RVA: 0x00057EB0 File Offset: 0x000560B0
		internal static string ValidationUtils_InvalidEtagValue(object p0)
		{
			return TextRes.GetString("ValidationUtils_InvalidEtagValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Nested collection instances are not allowed."
		/// </summary>
		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x06001951 RID: 6481 RVA: 0x00057ED3 File Offset: 0x000560D3
		internal static string ValidationUtils_NestedCollectionsAreNotSupported
		{
			get
			{
				return TextRes.GetString("ValidationUtils_NestedCollectionsAreNotSupported");
			}
		}

		/// <summary>
		/// A string like "An ODataStreamReferenceValue item was found in a collection property value, which is not allowed. Collection properties can only have primitive and complex values as items."
		/// </summary>
		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x06001952 RID: 6482 RVA: 0x00057EDF File Offset: 0x000560DF
		internal static string ValidationUtils_StreamReferenceValuesNotSupportedInCollections
		{
			get
			{
				return TextRes.GetString("ValidationUtils_StreamReferenceValuesNotSupportedInCollections");
			}
		}

		/// <summary>
		/// A string like "A value was encountered that has a type name that is incompatible with the metadata. The value specified its type as '{0}', but the type specified in the metadata is '{1}'."
		/// </summary>
		// Token: 0x06001953 RID: 6483 RVA: 0x00057EEC File Offset: 0x000560EC
		internal static string ValidationUtils_IncompatibleType(object p0, object p1)
		{
			return TextRes.GetString("ValidationUtils_IncompatibleType", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "An open collection property '{0}' was found. In OData, open collection properties are not supported."
		/// </summary>
		// Token: 0x06001954 RID: 6484 RVA: 0x00057F14 File Offset: 0x00056114
		internal static string ValidationUtils_OpenCollectionProperty(object p0)
		{
			return TextRes.GetString("ValidationUtils_OpenCollectionProperty", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An open stream property '{0}' was found. In OData, open stream properties are not supported."
		/// </summary>
		// Token: 0x06001955 RID: 6485 RVA: 0x00057F38 File Offset: 0x00056138
		internal static string ValidationUtils_OpenStreamProperty(object p0)
		{
			return TextRes.GetString("ValidationUtils_OpenStreamProperty", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An invalid collection type kind '{0}' was found. In OData, collection types must be of kind 'Collection'."
		/// </summary>
		// Token: 0x06001956 RID: 6486 RVA: 0x00057F5C File Offset: 0x0005615C
		internal static string ValidationUtils_InvalidCollectionTypeReference(object p0)
		{
			return TextRes.GetString("ValidationUtils_InvalidCollectionTypeReference", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An entry with type '{0}' was found with a media resource, but this entity type is not a media link entry (MLE). When the type is not an MLE entity, the entry cannot have a media resource."
		/// </summary>
		// Token: 0x06001957 RID: 6487 RVA: 0x00057F80 File Offset: 0x00056180
		internal static string ValidationUtils_EntryWithMediaResourceAndNonMLEType(object p0)
		{
			return TextRes.GetString("ValidationUtils_EntryWithMediaResourceAndNonMLEType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An entry with type '{0}' was found without a media resource, but this entity type is a media link entry (MLE). When the type is an MLE entity, the entry must have a media resource."
		/// </summary>
		// Token: 0x06001958 RID: 6488 RVA: 0x00057FA4 File Offset: 0x000561A4
		internal static string ValidationUtils_EntryWithoutMediaResourceAndMLEType(object p0)
		{
			return TextRes.GetString("ValidationUtils_EntryWithoutMediaResourceAndMLEType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An entry with type '{0}' was found, but it is not assignable to the expected type '{1}'. The type specified in the entry must be equal to either the expected type or a derived type."
		/// </summary>
		// Token: 0x06001959 RID: 6489 RVA: 0x00057FC8 File Offset: 0x000561C8
		internal static string ValidationUtils_EntryTypeNotAssignableToExpectedType(object p0, object p1)
		{
			return TextRes.GetString("ValidationUtils_EntryTypeNotAssignableToExpectedType", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "A navigation property with name '{0}' was found on type '{1}', however this property was not declared. Open navigation properties are not supported; all navigation properties must be declared in metadata."
		/// </summary>
		// Token: 0x0600195A RID: 6490 RVA: 0x00057FF0 File Offset: 0x000561F0
		internal static string ValidationUtils_OpenNavigationProperty(object p0, object p1)
		{
			return TextRes.GetString("ValidationUtils_OpenNavigationProperty", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "A property with name '{0}' on type '{1}' has kind '{2}', but it is expected to be of kind 'Navigation'."
		/// </summary>
		// Token: 0x0600195B RID: 6491 RVA: 0x00058018 File Offset: 0x00056218
		internal static string ValidationUtils_NavigationPropertyExpected(object p0, object p1, object p2)
		{
			return TextRes.GetString("ValidationUtils_NavigationPropertyExpected", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "The boundary delimiter '{0}' is invalid. A boundary delimiter must be non-null, be non-empty, and have a maximum of {1} characters."
		/// </summary>
		// Token: 0x0600195C RID: 6492 RVA: 0x00058044 File Offset: 0x00056244
		internal static string ValidationUtils_InvalidBatchBoundaryDelimiterLength(object p0, object p1)
		{
			return TextRes.GetString("ValidationUtils_InvalidBatchBoundaryDelimiterLength", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The maximum recursion depth limit was reached. The depth of nested values in a single property cannot exceed {0}."
		/// </summary>
		// Token: 0x0600195D RID: 6493 RVA: 0x0005806C File Offset: 0x0005626C
		internal static string ValidationUtils_RecursionDepthLimitReached(object p0)
		{
			return TextRes.GetString("ValidationUtils_RecursionDepthLimitReached", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The depth limit for entries in nested expanded navigation links was reached. The number of nested expanded entries cannot exceed {0}."
		/// </summary>
		// Token: 0x0600195E RID: 6494 RVA: 0x00058090 File Offset: 0x00056290
		internal static string ValidationUtils_MaxDepthOfNestedEntriesExceeded(object p0)
		{
			return TextRes.GetString("ValidationUtils_MaxDepthOfNestedEntriesExceeded", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A null value was found in a collection, but the expected collection item type '{0}' does not allow null values."
		/// </summary>
		// Token: 0x0600195F RID: 6495 RVA: 0x000580B4 File Offset: 0x000562B4
		internal static string ValidationUtils_NullCollectionItemForNonNullableType(object p0)
		{
			return TextRes.GetString("ValidationUtils_NullCollectionItemForNonNullableType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The property name '{0}' is invalid; property names must not contain any of the reserved characters {1}."
		/// </summary>
		// Token: 0x06001960 RID: 6496 RVA: 0x000580D8 File Offset: 0x000562D8
		internal static string ValidationUtils_PropertiesMustNotContainReservedChars(object p0, object p1)
		{
			return TextRes.GetString("ValidationUtils_PropertiesMustNotContainReservedChars", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The maximum number of entity property mappings allowed on an entity type and all its base types has been exceeded. A total of {0} entity property mappings were found, but a maximum of {1} entity property mappings are allowed."
		/// </summary>
		// Token: 0x06001961 RID: 6497 RVA: 0x00058100 File Offset: 0x00056300
		internal static string ValidationUtils_MaxNumberOfEntityPropertyMappingsExceeded(object p0, object p1)
		{
			return TextRes.GetString("ValidationUtils_MaxNumberOfEntityPropertyMappingsExceeded", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "A null value was detected when enumerating the collections in a workspace. Workspace collections cannot be null."
		/// </summary>
		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x06001962 RID: 6498 RVA: 0x00058127 File Offset: 0x00056327
		internal static string ValidationUtils_WorkspaceCollectionsMustNotContainNullItem
		{
			get
			{
				return TextRes.GetString("ValidationUtils_WorkspaceCollectionsMustNotContainNullItem");
			}
		}

		/// <summary>
		/// A string like "Encountered a property '{0}' that was expected to be a reference to a location in the $metadata document but does not contain a '#' character or is otherwise not a valid metadata reference property. A metadata reference property must contain a '#' and be a valid absolute URI or begin with a '#' and be a valid URI fragment."
		/// </summary>
		// Token: 0x06001963 RID: 6499 RVA: 0x00058134 File Offset: 0x00056334
		internal static string ValidationUtils_InvalidMetadataReferenceProperty(object p0)
		{
			return TextRes.GetString("ValidationUtils_InvalidMetadataReferenceProperty", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An ODataFeed without an ID was detected; in OData, a Feed must have a non-null, non-empty ID value."
		/// </summary>
		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x06001964 RID: 6500 RVA: 0x00058157 File Offset: 0x00056357
		internal static string ODataAtomWriter_FeedsMustHaveNonEmptyId
		{
			get
			{
				return TextRes.GetString("ODataAtomWriter_FeedsMustHaveNonEmptyId");
			}
		}

		/// <summary>
		/// A string like "The 'ODataEntry.Properties' enumerable contains a null item. This enumerable cannot contain null items."
		/// </summary>
		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06001965 RID: 6501 RVA: 0x00058163 File Offset: 0x00056363
		internal static string WriterValidationUtils_PropertyMustNotBeNull
		{
			get
			{
				return TextRes.GetString("WriterValidationUtils_PropertyMustNotBeNull");
			}
		}

		/// <summary>
		/// A string like "An ODataProperty instance without a name was detected; an ODataProperty must have a non-null, non-empty name."
		/// </summary>
		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x06001966 RID: 6502 RVA: 0x0005816F File Offset: 0x0005636F
		internal static string WriterValidationUtils_PropertiesMustHaveNonEmptyName
		{
			get
			{
				return TextRes.GetString("WriterValidationUtils_PropertiesMustHaveNonEmptyName");
			}
		}

		/// <summary>
		/// A string like "A top level property with name '{0}' and a producing function import with name '{1}' is being written. If the producing function import is specified the property name must be either null or must match the function import name."
		/// </summary>
		// Token: 0x06001967 RID: 6503 RVA: 0x0005817C File Offset: 0x0005637C
		internal static string WriterValidationUtils_PropertyNameDoesntMatchFunctionImportName(object p0, object p1)
		{
			return TextRes.GetString("WriterValidationUtils_PropertyNameDoesntMatchFunctionImportName", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "No TypeName was found for an ODataComplexValue of an open property, ODataEntry or custom instance annotation, even though metadata was specified. If a model is passed to the writer, each complex value on an open property, entry or custom instance annotation must have a type name."
		/// </summary>
		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x06001968 RID: 6504 RVA: 0x000581A3 File Offset: 0x000563A3
		internal static string WriterValidationUtils_MissingTypeNameWithMetadata
		{
			get
			{
				return TextRes.GetString("WriterValidationUtils_MissingTypeNameWithMetadata");
			}
		}

		/// <summary>
		/// A string like "The ODataFeed.NextPageLink must be null for request payloads. A next link is only supported in responses."
		/// </summary>
		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x06001969 RID: 6505 RVA: 0x000581AF File Offset: 0x000563AF
		internal static string WriterValidationUtils_NextPageLinkInRequest
		{
			get
			{
				return TextRes.GetString("WriterValidationUtils_NextPageLinkInRequest");
			}
		}

		/// <summary>
		/// A string like "A duplicate value '{0}' was detected as the name of a resource collection. Resource collections must have unique names in a given workspace."
		/// </summary>
		// Token: 0x0600196A RID: 6506 RVA: 0x000581BC File Offset: 0x000563BC
		internal static string WriterValidationUtils_ResourceCollectionMustHaveUniqueName(object p0)
		{
			return TextRes.GetString("WriterValidationUtils_ResourceCollectionMustHaveUniqueName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A default stream ODataStreamReferenceValue was detected with a 'ContentType' property but without a ReadLink value. In OData, a default stream must either have both a content type and a read link, or neither of them."
		/// </summary>
		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x0600196B RID: 6507 RVA: 0x000581DF File Offset: 0x000563DF
		internal static string WriterValidationUtils_DefaultStreamWithContentTypeWithoutReadLink
		{
			get
			{
				return TextRes.GetString("WriterValidationUtils_DefaultStreamWithContentTypeWithoutReadLink");
			}
		}

		/// <summary>
		/// A string like "A default stream ODataStreamReferenceValue was detected with a 'ReadLink' property but without a ContentType value. In OData, a default stream must either have both a content type and a read link, or neither of them."
		/// </summary>
		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x0600196C RID: 6508 RVA: 0x000581EB File Offset: 0x000563EB
		internal static string WriterValidationUtils_DefaultStreamWithReadLinkWithoutContentType
		{
			get
			{
				return TextRes.GetString("WriterValidationUtils_DefaultStreamWithReadLinkWithoutContentType");
			}
		}

		/// <summary>
		/// A string like "An ODataStreamReferenceValue was detected with null values for both EditLink and ReadLink. In OData, a stream resource must have at least an edit link or a read link."
		/// </summary>
		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x0600196D RID: 6509 RVA: 0x000581F7 File Offset: 0x000563F7
		internal static string WriterValidationUtils_StreamReferenceValueMustHaveEditLinkOrReadLink
		{
			get
			{
				return TextRes.GetString("WriterValidationUtils_StreamReferenceValueMustHaveEditLinkOrReadLink");
			}
		}

		/// <summary>
		/// A string like "An ODataStreamReferenceValue was detected with an ETag but without an edit link. In OData, a stream resource must have an edit link to have an ETag."
		/// </summary>
		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x0600196E RID: 6510 RVA: 0x00058203 File Offset: 0x00056403
		internal static string WriterValidationUtils_StreamReferenceValueMustHaveEditLinkToHaveETag
		{
			get
			{
				return TextRes.GetString("WriterValidationUtils_StreamReferenceValueMustHaveEditLinkToHaveETag");
			}
		}

		/// <summary>
		/// A string like "An ODataStreamReferenceValue was detected with an empty string 'ContentType' property. In OData, a stream resource must either have a non-empty content type or it must be null."
		/// </summary>
		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x0600196F RID: 6511 RVA: 0x0005820F File Offset: 0x0005640F
		internal static string WriterValidationUtils_StreamReferenceValueEmptyContentType
		{
			get
			{
				return TextRes.GetString("WriterValidationUtils_StreamReferenceValueEmptyContentType");
			}
		}

		/// <summary>
		/// A string like "An entry with an empty ID value was detected. In OData, an entry must either a non-empty ID value or no ID value."
		/// </summary>
		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06001970 RID: 6512 RVA: 0x0005821B File Offset: 0x0005641B
		internal static string WriterValidationUtils_EntriesMustHaveNonEmptyId
		{
			get
			{
				return TextRes.GetString("WriterValidationUtils_EntriesMustHaveNonEmptyId");
			}
		}

		/// <summary>
		/// A string like "The base URI '{0}' specified in ODataMessageWriterSettings.BaseUri is invalid; it must either be null or an absolute URI."
		/// </summary>
		// Token: 0x06001971 RID: 6513 RVA: 0x00058228 File Offset: 0x00056428
		internal static string WriterValidationUtils_MessageWriterSettingsBaseUriMustBeNullOrAbsolute(object p0)
		{
			return TextRes.GetString("WriterValidationUtils_MessageWriterSettingsBaseUriMustBeNullOrAbsolute", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An ODataEntityReferenceLink with a null Url was detected; an ODataEntityReferenceLink must have a non-null Url."
		/// </summary>
		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x06001972 RID: 6514 RVA: 0x0005824B File Offset: 0x0005644B
		internal static string WriterValidationUtils_EntityReferenceLinkUrlMustNotBeNull
		{
			get
			{
				return TextRes.GetString("WriterValidationUtils_EntityReferenceLinkUrlMustNotBeNull");
			}
		}

		/// <summary>
		/// A string like "The 'ODataEntityReferenceLinks.Links' enumerable contains a null item. This enumerable cannot contain null items."
		/// </summary>
		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06001973 RID: 6515 RVA: 0x00058257 File Offset: 0x00056457
		internal static string WriterValidationUtils_EntityReferenceLinksLinkMustNotBeNull
		{
			get
			{
				return TextRes.GetString("WriterValidationUtils_EntityReferenceLinksLinkMustNotBeNull");
			}
		}

		/// <summary>
		/// A string like "The type '{0}' of an entry in an expanded link is not compatible with the element type '{1}' of the expanded link. Entries in an expanded link must have entity types that are assignable to the element type of the expanded link."
		/// </summary>
		// Token: 0x06001974 RID: 6516 RVA: 0x00058264 File Offset: 0x00056464
		internal static string WriterValidationUtils_EntryTypeInExpandedLinkNotCompatibleWithNavigationPropertyType(object p0, object p1)
		{
			return TextRes.GetString("WriterValidationUtils_EntryTypeInExpandedLinkNotCompatibleWithNavigationPropertyType", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The ODataNavigationLink with the URL value '{0}' specifies in its 'IsCollection' property that its payload is a feed, but the actual payload is an entry."
		/// </summary>
		// Token: 0x06001975 RID: 6517 RVA: 0x0005828C File Offset: 0x0005648C
		internal static string WriterValidationUtils_ExpandedLinkIsCollectionTrueWithEntryContent(object p0)
		{
			return TextRes.GetString("WriterValidationUtils_ExpandedLinkIsCollectionTrueWithEntryContent", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The ODataNavigationLink with the URL value '{0}' specifies in its 'IsCollection' property that its payload is an entry, but the actual payload is a feed."
		/// </summary>
		// Token: 0x06001976 RID: 6518 RVA: 0x000582B0 File Offset: 0x000564B0
		internal static string WriterValidationUtils_ExpandedLinkIsCollectionFalseWithFeedContent(object p0)
		{
			return TextRes.GetString("WriterValidationUtils_ExpandedLinkIsCollectionFalseWithFeedContent", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The ODataNavigationLink with the URL value '{0}' specifies in its 'IsCollection' property that its payload is a feed, but the metadata declares it as an entry."
		/// </summary>
		// Token: 0x06001977 RID: 6519 RVA: 0x000582D4 File Offset: 0x000564D4
		internal static string WriterValidationUtils_ExpandedLinkIsCollectionTrueWithEntryMetadata(object p0)
		{
			return TextRes.GetString("WriterValidationUtils_ExpandedLinkIsCollectionTrueWithEntryMetadata", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The ODataNavigationLink with the URL value '{0}' specifies in its 'IsCollection' property that its payload is an entry, but the metadata declares it as feed."
		/// </summary>
		// Token: 0x06001978 RID: 6520 RVA: 0x000582F8 File Offset: 0x000564F8
		internal static string WriterValidationUtils_ExpandedLinkIsCollectionFalseWithFeedMetadata(object p0)
		{
			return TextRes.GetString("WriterValidationUtils_ExpandedLinkIsCollectionFalseWithFeedMetadata", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The content of the ODataNavigationLink with the URL value '{0}' is a feed, but the metadata declares it as an entry."
		/// </summary>
		// Token: 0x06001979 RID: 6521 RVA: 0x0005831C File Offset: 0x0005651C
		internal static string WriterValidationUtils_ExpandedLinkWithFeedPayloadAndEntryMetadata(object p0)
		{
			return TextRes.GetString("WriterValidationUtils_ExpandedLinkWithFeedPayloadAndEntryMetadata", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The content of the ODataNavigationLink with the URL value '{0}' is an entry, but the metadata declares it as feed."
		/// </summary>
		// Token: 0x0600197A RID: 6522 RVA: 0x00058340 File Offset: 0x00056540
		internal static string WriterValidationUtils_ExpandedLinkWithEntryPayloadAndFeedMetadata(object p0)
		{
			return TextRes.GetString("WriterValidationUtils_ExpandedLinkWithEntryPayloadAndFeedMetadata", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The collection property '{0}' has a null value, which is not allowed. In OData, collection properties cannot have null values."
		/// </summary>
		// Token: 0x0600197B RID: 6523 RVA: 0x00058364 File Offset: 0x00056564
		internal static string WriterValidationUtils_CollectionPropertiesMustNotHaveNullValue(object p0)
		{
			return TextRes.GetString("WriterValidationUtils_CollectionPropertiesMustNotHaveNullValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The property '{0}[Nullable=False]' of type '{1}' has a null value, which is not allowed."
		/// </summary>
		// Token: 0x0600197C RID: 6524 RVA: 0x00058388 File Offset: 0x00056588
		internal static string WriterValidationUtils_NonNullablePropertiesMustNotHaveNullValue(object p0, object p1)
		{
			return TextRes.GetString("WriterValidationUtils_NonNullablePropertiesMustNotHaveNullValue", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The stream property '{0}' has a null value, which is not allowed. In OData, stream properties cannot have null values."
		/// </summary>
		// Token: 0x0600197D RID: 6525 RVA: 0x000583B0 File Offset: 0x000565B0
		internal static string WriterValidationUtils_StreamPropertiesMustNotHaveNullValue(object p0)
		{
			return TextRes.GetString("WriterValidationUtils_StreamPropertiesMustNotHaveNullValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An action or a function with metadata '{0}' was detected when writing a request; actions and functions are only supported in responses."
		/// </summary>
		// Token: 0x0600197E RID: 6526 RVA: 0x000583D4 File Offset: 0x000565D4
		internal static string WriterValidationUtils_OperationInRequest(object p0)
		{
			return TextRes.GetString("WriterValidationUtils_OperationInRequest", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An association link with name '{0}' could not be written to the request payload. Association links are only supported in responses."
		/// </summary>
		// Token: 0x0600197F RID: 6527 RVA: 0x000583F8 File Offset: 0x000565F8
		internal static string WriterValidationUtils_AssociationLinkInRequest(object p0)
		{
			return TextRes.GetString("WriterValidationUtils_AssociationLinkInRequest", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An stream property with name '{0}' could not be written to the request payload. Stream properties are only supported in responses."
		/// </summary>
		// Token: 0x06001980 RID: 6528 RVA: 0x0005841C File Offset: 0x0005661C
		internal static string WriterValidationUtils_StreamPropertyInRequest(object p0)
		{
			return TextRes.GetString("WriterValidationUtils_StreamPropertyInRequest", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The metadata document URI '{0}' specified in ODataMessageWriterSettings.MetadataDocumentUri is invalid; it must be either null or an absolute URI."
		/// </summary>
		// Token: 0x06001981 RID: 6529 RVA: 0x00058440 File Offset: 0x00056640
		internal static string WriterValidationUtils_MessageWriterSettingsMetadataDocumentUriMustBeNullOrAbsolute(object p0)
		{
			return TextRes.GetString("WriterValidationUtils_MessageWriterSettingsMetadataDocumentUriMustBeNullOrAbsolute", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The ODataNavigationLink.Url property on an navigation link '{0}' is null. The ODataNavigationLink.Url property must be set to a non-null value that represents the entity or entities the navigation link references."
		/// </summary>
		// Token: 0x06001982 RID: 6530 RVA: 0x00058464 File Offset: 0x00056664
		internal static string WriterValidationUtils_NavigationLinkMustSpecifyUrl(object p0)
		{
			return TextRes.GetString("WriterValidationUtils_NavigationLinkMustSpecifyUrl", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The ODataNavigationLink.IsCollection property on a navigation link '{0}' is null. The ODataNavigationLink.IsCollection property must be specified when writing a link into a request."
		/// </summary>
		// Token: 0x06001983 RID: 6531 RVA: 0x00058488 File Offset: 0x00056688
		internal static string WriterValidationUtils_NavigationLinkMustSpecifyIsCollection(object p0)
		{
			return TextRes.GetString("WriterValidationUtils_NavigationLinkMustSpecifyIsCollection", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A JSON Padding function was specified on ODataMessageWriterSettings when trying to write a request message. JSON Padding is only for writing responses."
		/// </summary>
		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06001984 RID: 6532 RVA: 0x000584AB File Offset: 0x000566AB
		internal static string WriterValidationUtils_MessageWriterSettingsJsonPaddingOnRequestMessage
		{
			get
			{
				return TextRes.GetString("WriterValidationUtils_MessageWriterSettingsJsonPaddingOnRequestMessage");
			}
		}

		/// <summary>
		/// A string like "An XML node of type '{0}' was found in a string value. An element with a string value can only contain Text, CDATA, SignificantWhitespace, Whitespace or Comment nodes."
		/// </summary>
		// Token: 0x06001985 RID: 6533 RVA: 0x000584B8 File Offset: 0x000566B8
		internal static string XmlReaderExtension_InvalidNodeInStringValue(object p0)
		{
			return TextRes.GetString("XmlReaderExtension_InvalidNodeInStringValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An XML node of type '{0}' was found at the root level. The root level of an OData payload must contain a single XML element and no text nodes."
		/// </summary>
		// Token: 0x06001986 RID: 6534 RVA: 0x000584DC File Offset: 0x000566DC
		internal static string XmlReaderExtension_InvalidRootNode(object p0)
		{
			return TextRes.GetString("XmlReaderExtension_InvalidRootNode", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The element '{0}' has non-empty content, an attribute with name {{http://schemas.microsoft.com/ado/2007/08/dataservices/metadata}}:null, and value of 'true'. When an element has an attribute with name {{http://schemas.microsoft.com/ado/2007/08/dataservices/metadata}}:null and value 'true', it must be empty."
		/// </summary>
		// Token: 0x06001987 RID: 6535 RVA: 0x00058500 File Offset: 0x00056700
		internal static string ODataAtomInputContext_NonEmptyElementWithNullAttribute(object p0)
		{
			return TextRes.GetString("ODataAtomInputContext_NonEmptyElementWithNullAttribute", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The metadata document could not be read from the message content.\r\n{0}"
		/// </summary>
		// Token: 0x06001988 RID: 6536 RVA: 0x00058524 File Offset: 0x00056724
		internal static string ODataMetadataInputContext_ErrorReadingMetadata(object p0)
		{
			return TextRes.GetString("ODataMetadataInputContext_ErrorReadingMetadata", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The metadata document could not be written as specified.\r\n{0}"
		/// </summary>
		// Token: 0x06001989 RID: 6537 RVA: 0x00058548 File Offset: 0x00056748
		internal static string ODataMetadataOutputContext_ErrorWritingMetadata(object p0)
		{
			return TextRes.GetString("ODataMetadataOutputContext_ErrorWritingMetadata", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The value of the '{0}' attribute on type '{1}' is not allowed. Supported values are 'true' or 'false'."
		/// </summary>
		// Token: 0x0600198A RID: 6538 RVA: 0x0005856C File Offset: 0x0005676C
		internal static string EpmExtensionMethods_InvalidKeepInContentOnType(object p0, object p1)
		{
			return TextRes.GetString("EpmExtensionMethods_InvalidKeepInContentOnType", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The value of the '{0}' attribute on property '{1}' of type '{2}' is not allowed. Supported values are 'true' or 'false'."
		/// </summary>
		// Token: 0x0600198B RID: 6539 RVA: 0x00058594 File Offset: 0x00056794
		internal static string EpmExtensionMethods_InvalidKeepInContentOnProperty(object p0, object p1, object p2)
		{
			return TextRes.GetString("EpmExtensionMethods_InvalidKeepInContentOnProperty", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "The value of the '{0}' attribute on type '{1}' is not allowed. Supported values are 'text', 'html' and 'xhtml'."
		/// </summary>
		// Token: 0x0600198C RID: 6540 RVA: 0x000585C0 File Offset: 0x000567C0
		internal static string EpmExtensionMethods_InvalidTargetTextContentKindOnType(object p0, object p1)
		{
			return TextRes.GetString("EpmExtensionMethods_InvalidTargetTextContentKindOnType", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The value of the '{0}' attribute on property '{1}' of type '{2}' is not allowed. Supported values are 'text', 'html' and 'xhtml'."
		/// </summary>
		// Token: 0x0600198D RID: 6541 RVA: 0x000585E8 File Offset: 0x000567E8
		internal static string EpmExtensionMethods_InvalidTargetTextContentKindOnProperty(object p0, object p1, object p2)
		{
			return TextRes.GetString("EpmExtensionMethods_InvalidTargetTextContentKindOnProperty", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "The required '{0}' attribute is missing on type '{1}'."
		/// </summary>
		// Token: 0x0600198E RID: 6542 RVA: 0x00058614 File Offset: 0x00056814
		internal static string EpmExtensionMethods_MissingAttributeOnType(object p0, object p1)
		{
			return TextRes.GetString("EpmExtensionMethods_MissingAttributeOnType", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The required '{0}' attribute is missing on property '{1}' on type '{2}'."
		/// </summary>
		// Token: 0x0600198F RID: 6543 RVA: 0x0005863C File Offset: 0x0005683C
		internal static string EpmExtensionMethods_MissingAttributeOnProperty(object p0, object p1, object p2)
		{
			return TextRes.GetString("EpmExtensionMethods_MissingAttributeOnProperty", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "The '{0}' attribute is not allowed on type '{1}' when a property is mapped to a non-AtomPub element."
		/// </summary>
		// Token: 0x06001990 RID: 6544 RVA: 0x00058668 File Offset: 0x00056868
		internal static string EpmExtensionMethods_AttributeNotAllowedForCustomMappingOnType(object p0, object p1)
		{
			return TextRes.GetString("EpmExtensionMethods_AttributeNotAllowedForCustomMappingOnType", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The '{0}' attribute is not allowed on property '{1}' on type '{2}' when the property is mapped to a non-AtomPub element."
		/// </summary>
		// Token: 0x06001991 RID: 6545 RVA: 0x00058690 File Offset: 0x00056890
		internal static string EpmExtensionMethods_AttributeNotAllowedForCustomMappingOnProperty(object p0, object p1, object p2)
		{
			return TextRes.GetString("EpmExtensionMethods_AttributeNotAllowedForCustomMappingOnProperty", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "The '{0}' attribute is not allowed on type '{1}' when a property is mapped to an AtomPub element."
		/// </summary>
		// Token: 0x06001992 RID: 6546 RVA: 0x000586BC File Offset: 0x000568BC
		internal static string EpmExtensionMethods_AttributeNotAllowedForAtomPubMappingOnType(object p0, object p1)
		{
			return TextRes.GetString("EpmExtensionMethods_AttributeNotAllowedForAtomPubMappingOnType", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The '{0}' attribute is not allowed on property '{1}' on type '{2}' when the property is mapped to an AtomPub element."
		/// </summary>
		// Token: 0x06001993 RID: 6547 RVA: 0x000586E4 File Offset: 0x000568E4
		internal static string EpmExtensionMethods_AttributeNotAllowedForAtomPubMappingOnProperty(object p0, object p1, object p2)
		{
			return TextRes.GetString("EpmExtensionMethods_AttributeNotAllowedForAtomPubMappingOnProperty", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "The value for the annotation with namespace '{0}' and local name '{1}' is of type '{2}'. Only string values are supported."
		/// </summary>
		// Token: 0x06001994 RID: 6548 RVA: 0x00058710 File Offset: 0x00056910
		internal static string EpmExtensionMethods_CannotConvertEdmAnnotationValue(object p0, object p1, object p2)
		{
			return TextRes.GetString("EpmExtensionMethods_CannotConvertEdmAnnotationValue", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "An Atom entry can be either a regular entry or a media link entry (MLE). This means that there cannot be data in both the {http://www.w3.org/2005/Atom}:content element, which indicates a regular entry, and the {http://schemas.microsoft.com/ado/2007/08/dataservices/metadata}:properties element, which indicates an MLE. "
		/// </summary>
		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x06001995 RID: 6549 RVA: 0x0005873B File Offset: 0x0005693B
		internal static string ODataAtomReader_MediaLinkEntryMismatch
		{
			get
			{
				return TextRes.GetString("ODataAtomReader_MediaLinkEntryMismatch");
			}
		}

		/// <summary>
		/// A string like "A navigation link '{0}' was found with type 'feed', but its matching navigation property is of kind EntityReference. A navigation link with type 'feed' must match a navigation property of kind EntitySetReference."
		/// </summary>
		// Token: 0x06001996 RID: 6550 RVA: 0x00058748 File Offset: 0x00056948
		internal static string ODataAtomReader_FeedNavigationLinkForResourceReferenceProperty(object p0)
		{
			return TextRes.GetString("ODataAtomReader_FeedNavigationLinkForResourceReferenceProperty", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An expanded feed was found in a navigation link of type entry; however, only an expanded entry can occur in a navigation link of type entry."
		/// </summary>
		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x06001997 RID: 6551 RVA: 0x0005876B File Offset: 0x0005696B
		internal static string ODataAtomReader_ExpandedFeedInEntryNavigationLink
		{
			get
			{
				return TextRes.GetString("ODataAtomReader_ExpandedFeedInEntryNavigationLink");
			}
		}

		/// <summary>
		/// A string like "An expanded entry was found in a navigation link of type feed; however, only an expanded feed can occur in a navigation link of type feed."
		/// </summary>
		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x06001998 RID: 6552 RVA: 0x00058777 File Offset: 0x00056977
		internal static string ODataAtomReader_ExpandedEntryInFeedNavigationLink
		{
			get
			{
				return TextRes.GetString("ODataAtomReader_ExpandedEntryInFeedNavigationLink");
			}
		}

		/// <summary>
		/// A string like "A deferred entry was found in a navigation link of type feed; however, only a deferred feed can occur in a navigation link of type feed."
		/// </summary>
		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06001999 RID: 6553 RVA: 0x00058783 File Offset: 0x00056983
		internal static string ODataAtomReader_DeferredEntryInFeedNavigationLink
		{
			get
			{
				return TextRes.GetString("ODataAtomReader_DeferredEntryInFeedNavigationLink");
			}
		}

		/// <summary>
		/// A string like "The entryXmlCustomizationCallback set in ODataMessageReaderSettings.EnableWcfDataServicesClientBehavior can never return the same XmlReader instance that was provided in its parameter."
		/// </summary>
		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x0600199A RID: 6554 RVA: 0x0005878F File Offset: 0x0005698F
		internal static string ODataAtomReader_EntryXmlCustomizationCallbackReturnedSameInstance
		{
			get
			{
				return TextRes.GetString("ODataAtomReader_EntryXmlCustomizationCallbackReturnedSameInstance");
			}
		}

		/// <summary>
		/// A string like "Found a value with type name ''. Type name cannot be an empty string."
		/// </summary>
		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x0600199B RID: 6555 RVA: 0x0005879B File Offset: 0x0005699B
		internal static string ODataAtomReaderUtils_InvalidTypeName
		{
			get
			{
				return TextRes.GetString("ODataAtomReaderUtils_InvalidTypeName");
			}
		}

		/// <summary>
		/// A string like "A relative URI value '{0}' was specified in the payload, but no base URI for it was found. When the payload contains a relative URI, there must be an xml:base in the payload or else a base URI must specified in the reader settings."
		/// </summary>
		// Token: 0x0600199C RID: 6556 RVA: 0x000587A8 File Offset: 0x000569A8
		internal static string ODataAtomDeserializer_RelativeUriUsedWithoutBaseUriSpecified(object p0)
		{
			return TextRes.GetString("ODataAtomDeserializer_RelativeUriUsedWithoutBaseUriSpecified", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The root element of the collection cannot contain the {http://schemas.microsoft.com/ado/2007/08/dataservices/metadata}:type attribute or the {http://schemas.microsoft.com/ado/2007/08/dataservices/metadata}:null attribute."
		/// </summary>
		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x0600199D RID: 6557 RVA: 0x000587CB File Offset: 0x000569CB
		internal static string ODataAtomCollectionDeserializer_TypeOrNullAttributeNotAllowed
		{
			get
			{
				return TextRes.GetString("ODataAtomCollectionDeserializer_TypeOrNullAttributeNotAllowed");
			}
		}

		/// <summary>
		/// A string like "A child element of the collection was named '{0}'. Each child element representing the value of the collection must be named 'element', and each must belong to the '{1}' namespace."
		/// </summary>
		// Token: 0x0600199E RID: 6558 RVA: 0x000587D8 File Offset: 0x000569D8
		internal static string ODataAtomCollectionDeserializer_WrongCollectionItemElementName(object p0, object p1)
		{
			return TextRes.GetString("ODataAtomCollectionDeserializer_WrongCollectionItemElementName", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "A root element in namespace '{0}' was found. A top-level collection must have the root element in the '{1}' namespace."
		/// </summary>
		// Token: 0x0600199F RID: 6559 RVA: 0x00058800 File Offset: 0x00056A00
		internal static string ODataAtomCollectionDeserializer_TopLevelCollectionElementWrongNamespace(object p0, object p1)
		{
			return TextRes.GetString("ODataAtomCollectionDeserializer_TopLevelCollectionElementWrongNamespace", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "A root element in namespace '{0}' was found. A top-level property payload must have the root element in the '{1}' namespace."
		/// </summary>
		// Token: 0x060019A0 RID: 6560 RVA: 0x00058828 File Offset: 0x00056A28
		internal static string ODataAtomPropertyAndValueDeserializer_TopLevelPropertyElementWrongNamespace(object p0, object p1)
		{
			return TextRes.GetString("ODataAtomPropertyAndValueDeserializer_TopLevelPropertyElementWrongNamespace", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The element '{0}' has non-empty content, an attribute with name {{http://schemas.microsoft.com/ado/2007/08/dataservices/metadata}}:null, and value of 'true'. When an element has an attribute with name {{http://schemas.microsoft.com/ado/2007/08/dataservices/metadata}}:null and a value of 'true', it must be empty."
		/// </summary>
		// Token: 0x060019A1 RID: 6561 RVA: 0x00058850 File Offset: 0x00056A50
		internal static string ODataAtomPropertyAndValueDeserializer_NonEmptyElementWithNullAttribute(object p0)
		{
			return TextRes.GetString("ODataAtomPropertyAndValueDeserializer_NonEmptyElementWithNullAttribute", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The element with name '{0}' is not a valid collection item. The name of the collection item element must be 'element' and it must belong to the '{1}' namespace."
		/// </summary>
		// Token: 0x060019A2 RID: 6562 RVA: 0x00058874 File Offset: 0x00056A74
		internal static string ODataAtomPropertyAndValueDeserializer_InvalidCollectionElement(object p0, object p1)
		{
			return TextRes.GetString("ODataAtomPropertyAndValueDeserializer_InvalidCollectionElement", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The property '{0}' on type '{1}' was found in the {{http://schemas.microsoft.com/ado/2007/08/dataservices/metadata}}:properties element, and it is declared as a navigation property. Navigation properties in ATOM must be represented as {{http://www.w3.org/2005/Atom}}:link elements."
		/// </summary>
		// Token: 0x060019A3 RID: 6563 RVA: 0x0005889C File Offset: 0x00056A9C
		internal static string ODataAtomPropertyAndValueDeserializer_NavigationPropertyInProperties(object p0, object p1)
		{
			return TextRes.GetString("ODataAtomPropertyAndValueDeserializer_NavigationPropertyInProperties", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Writing null value for the instance annotation '{0}' is not allowed. The instance annotation '{0}' has the expected type '{1}[Nullable=False]'."
		/// </summary>
		// Token: 0x060019A4 RID: 6564 RVA: 0x000588C4 File Offset: 0x00056AC4
		internal static string ODataAtomPropertyAndValueSerializer_NullValueNotAllowedForInstanceAnnotation(object p0, object p1)
		{
			return TextRes.GetString("ODataAtomPropertyAndValueSerializer_NullValueNotAllowedForInstanceAnnotation", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Only collection properties that contain primitive types or complex types are supported."
		/// </summary>
		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x060019A5 RID: 6565 RVA: 0x000588EB File Offset: 0x00056AEB
		internal static string EdmLibraryExtensions_CollectionItemCanBeOnlyPrimitiveOrComplex
		{
			get
			{
				return TextRes.GetString("EdmLibraryExtensions_CollectionItemCanBeOnlyPrimitiveOrComplex");
			}
		}

		/// <summary>
		/// A string like "A node of type '{0}' was found where a node of type 'Element' was expected. An entry must be represented as an XML element."
		/// </summary>
		// Token: 0x060019A6 RID: 6566 RVA: 0x000588F8 File Offset: 0x00056AF8
		internal static string ODataAtomEntryAndFeedDeserializer_ElementExpected(object p0)
		{
			return TextRes.GetString("ODataAtomEntryAndFeedDeserializer_ElementExpected", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An element with name '{0}' in namespace '{1}' was found; however, an entry was expected. An entry must be represented as an {{http://www.w3.org/2005/Atom}}:entry element."
		/// </summary>
		// Token: 0x060019A7 RID: 6567 RVA: 0x0005891C File Offset: 0x00056B1C
		internal static string ODataAtomEntryAndFeedDeserializer_EntryElementWrongName(object p0, object p1)
		{
			return TextRes.GetString("ODataAtomEntryAndFeedDeserializer_EntryElementWrongName", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The element {http://www.w3.org/2005/Atom}:content has non-empty content, and it has an attribute with name 'src'. When the {http://www.w3.org/2005/Atom}:content element has the 'src' attribute, it cannot also have content."
		/// </summary>
		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x060019A8 RID: 6568 RVA: 0x00058943 File Offset: 0x00056B43
		internal static string ODataAtomEntryAndFeedDeserializer_ContentWithSourceLinkIsNotEmpty
		{
			get
			{
				return TextRes.GetString("ODataAtomEntryAndFeedDeserializer_ContentWithSourceLinkIsNotEmpty");
			}
		}

		/// <summary>
		/// A string like "The 'type' attribute on element {{http://www.w3.org/2005/Atom}}:content is either missing or has an invalid value '{0}'. Only 'application/xml' and 'application/atom+xml' are supported as the value of the 'type' attribute on the {{http://www.w3.org/2005/Atom}}:content element."
		/// </summary>
		// Token: 0x060019A9 RID: 6569 RVA: 0x00058950 File Offset: 0x00056B50
		internal static string ODataAtomEntryAndFeedDeserializer_ContentWithWrongType(object p0)
		{
			return TextRes.GetString("ODataAtomEntryAndFeedDeserializer_ContentWithWrongType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An XML node '{0}' was found in the {{http://www.w3.org/2005/Atom}}:content element. The only valid child nodes of the {{http://www.w3.org/2005/Atom}}:content element are insignificant nodes and the {{http://schemas.microsoft.com/ado/2007/08/dataservices/metadata}}:properties element."
		/// </summary>
		// Token: 0x060019AA RID: 6570 RVA: 0x00058974 File Offset: 0x00056B74
		internal static string ODataAtomEntryAndFeedDeserializer_ContentWithInvalidNode(object p0)
		{
			return TextRes.GetString("ODataAtomEntryAndFeedDeserializer_ContentWithInvalidNode", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An element with name '{0}' in namespace '{1}' was found; however, a feed was expected. A feed must be represented as a {{http://www.w3.org/2005/Atom}}:feed element."
		/// </summary>
		// Token: 0x060019AB RID: 6571 RVA: 0x00058998 File Offset: 0x00056B98
		internal static string ODataAtomEntryAndFeedDeserializer_FeedElementWrongName(object p0, object p1)
		{
			return TextRes.GetString("ODataAtomEntryAndFeedDeserializer_FeedElementWrongName", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "An element with name '{0}' in namespace 'http://www.w3.org/2005/Atom' was found inside the {{http://schemas.microsoft.com/ado/2007/08/dataservices/metadata}}:inline element. Only 'entry' and 'feed' elements from the 'http://www.w3.org/2005/Atom' namespace, or elements from other namespaces are allowed inside the {{http://schemas.microsoft.com/ado/2007/08/dataservices/metadata}}:inline element."
		/// </summary>
		// Token: 0x060019AC RID: 6572 RVA: 0x000589C0 File Offset: 0x00056BC0
		internal static string ODataAtomEntryAndFeedDeserializer_UnknownElementInInline(object p0)
		{
			return TextRes.GetString("ODataAtomEntryAndFeedDeserializer_UnknownElementInInline", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Another expanded '{0}' was found in {{http://schemas.microsoft.com/ado/2007/08/dataservices/metadata}}:inline, but it already contains an expanded feed or entry. Only one expanded feed or expanded entry is allowed in the {{http://schemas.microsoft.com/ado/2007/08/dataservices/metadata}}:inline element."
		/// </summary>
		// Token: 0x060019AD RID: 6573 RVA: 0x000589E4 File Offset: 0x00056BE4
		internal static string ODataAtomEntryAndFeedDeserializer_MultipleExpansionsInInline(object p0)
		{
			return TextRes.GetString("ODataAtomEntryAndFeedDeserializer_MultipleExpansionsInInline", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Multiple {http://schemas.microsoft.com/ado/2007/08/dataservices/metadata}:inline elements were found in a {http://www.w3.org/2005/Atom}:link element. Each {http://www.w3.org/2005/Atom}:link element can contain no more than one {http://schemas.microsoft.com/ado/2007/08/dataservices/metadata}:inline child element."
		/// </summary>
		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x060019AE RID: 6574 RVA: 0x00058A07 File Offset: 0x00056C07
		internal static string ODataAtomEntryAndFeedDeserializer_MultipleInlineElementsInLink
		{
			get
			{
				return TextRes.GetString("ODataAtomEntryAndFeedDeserializer_MultipleInlineElementsInLink");
			}
		}

		/// <summary>
		/// A string like "Multiple edit links were found for the stream property '{0}'. Only one edit link is allowed for a given stream property."
		/// </summary>
		// Token: 0x060019AF RID: 6575 RVA: 0x00058A14 File Offset: 0x00056C14
		internal static string ODataAtomEntryAndFeedDeserializer_StreamPropertyWithMultipleEditLinks(object p0)
		{
			return TextRes.GetString("ODataAtomEntryAndFeedDeserializer_StreamPropertyWithMultipleEditLinks", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Multiple read links were found for the stream property '{0}'. Only one read link is allowed for a given stream property."
		/// </summary>
		// Token: 0x060019B0 RID: 6576 RVA: 0x00058A38 File Offset: 0x00056C38
		internal static string ODataAtomEntryAndFeedDeserializer_StreamPropertyWithMultipleReadLinks(object p0)
		{
			return TextRes.GetString("ODataAtomEntryAndFeedDeserializer_StreamPropertyWithMultipleReadLinks", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Multiple content type values were found for the stream property '{0}'. When a stream property is represented as two {{http://www.w3.org/2005/Atom}}:link elements that both have the 'type' attribute, then both values must be the same."
		/// </summary>
		// Token: 0x060019B1 RID: 6577 RVA: 0x00058A5C File Offset: 0x00056C5C
		internal static string ODataAtomEntryAndFeedDeserializer_StreamPropertyWithMultipleContentTypes(object p0)
		{
			return TextRes.GetString("ODataAtomEntryAndFeedDeserializer_StreamPropertyWithMultipleContentTypes", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Found a stream property '{0}', but there is already another property with the same name on the entity. The stream property name cannot conflict with the name of another property."
		/// </summary>
		// Token: 0x060019B2 RID: 6578 RVA: 0x00058A80 File Offset: 0x00056C80
		internal static string ODataAtomEntryAndFeedDeserializer_StreamPropertyDuplicatePropertyName(object p0)
		{
			return TextRes.GetString("ODataAtomEntryAndFeedDeserializer_StreamPropertyDuplicatePropertyName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Found a stream property link with empty name. In OData, a stream property must have a non-empty name."
		/// </summary>
		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x060019B3 RID: 6579 RVA: 0x00058AA3 File Offset: 0x00056CA3
		internal static string ODataAtomEntryAndFeedDeserializer_StreamPropertyWithEmptyName
		{
			get
			{
				return TextRes.GetString("ODataAtomEntryAndFeedDeserializer_StreamPropertyWithEmptyName");
			}
		}

		/// <summary>
		/// A string like "The 'metadata' attribute on the {{http://schemas.microsoft.com/ado/2007/08/dataservices/metadata}}:{0} element is missing."
		/// </summary>
		// Token: 0x060019B4 RID: 6580 RVA: 0x00058AB0 File Offset: 0x00056CB0
		internal static string ODataAtomEntryAndFeedDeserializer_OperationMissingMetadataAttribute(object p0)
		{
			return TextRes.GetString("ODataAtomEntryAndFeedDeserializer_OperationMissingMetadataAttribute", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The 'target' attribute on the {{http://schemas.microsoft.com/ado/2007/08/dataservices/metadata}}:{0} element is missing."
		/// </summary>
		// Token: 0x060019B5 RID: 6581 RVA: 0x00058AD4 File Offset: 0x00056CD4
		internal static string ODataAtomEntryAndFeedDeserializer_OperationMissingTargetAttribute(object p0)
		{
			return TextRes.GetString("ODataAtomEntryAndFeedDeserializer_OperationMissingTargetAttribute", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Multiple 'link' elements with a relation of '{0}' were found on an entry. In OData, at most one link element with a '{0}' relation is allowed."
		/// </summary>
		// Token: 0x060019B6 RID: 6582 RVA: 0x00058AF8 File Offset: 0x00056CF8
		internal static string ODataAtomEntryAndFeedDeserializer_MultipleLinksInEntry(object p0)
		{
			return TextRes.GetString("ODataAtomEntryAndFeedDeserializer_MultipleLinksInEntry", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Multiple 'link' elements with a relation of '{0}' were found on a feed. In OData, at most one link element with a '{0}' relation is allowed."
		/// </summary>
		// Token: 0x060019B7 RID: 6583 RVA: 0x00058B1C File Offset: 0x00056D1C
		internal static string ODataAtomEntryAndFeedDeserializer_MultipleLinksInFeed(object p0)
		{
			return TextRes.GetString("ODataAtomEntryAndFeedDeserializer_MultipleLinksInFeed", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Duplicate '{{{0}}}:{1}' elements were found. In OData, at most one '{{{0}}}:{1}' element is allowed."
		/// </summary>
		// Token: 0x060019B8 RID: 6584 RVA: 0x00058B40 File Offset: 0x00056D40
		internal static string ODataAtomEntryAndFeedDeserializer_DuplicateElements(object p0, object p1)
		{
			return TextRes.GetString("ODataAtomEntryAndFeedDeserializer_DuplicateElements", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The value of the 'type' attribute on the association link for the navigation property '{0}' is invalid. The value of the 'type' attribute on an association link must be 'application/xml'. "
		/// </summary>
		// Token: 0x060019B9 RID: 6585 RVA: 0x00058B68 File Offset: 0x00056D68
		internal static string ODataAtomEntryAndFeedDeserializer_InvalidTypeAttributeOnAssociationLink(object p0)
		{
			return TextRes.GetString("ODataAtomEntryAndFeedDeserializer_InvalidTypeAttributeOnAssociationLink", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Encountered an 'annotation' element inside a nested feed. Annotations are not currently supported for nested feeds."
		/// </summary>
		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x060019BA RID: 6586 RVA: 0x00058B8B File Offset: 0x00056D8B
		internal static string ODataAtomEntryAndFeedDeserializer_EncounteredAnnotationInNestedFeed
		{
			get
			{
				return TextRes.GetString("ODataAtomEntryAndFeedDeserializer_EncounteredAnnotationInNestedFeed");
			}
		}

		/// <summary>
		/// A string like "Encountered a 'Delta Link' element inside a nested feed. Delta Links are not supported for nested feeds."
		/// </summary>
		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x060019BB RID: 6587 RVA: 0x00058B97 File Offset: 0x00056D97
		internal static string ODataAtomEntryAndFeedDeserializer_EncounteredDeltaLinkInNestedFeed
		{
			get
			{
				return TextRes.GetString("ODataAtomEntryAndFeedDeserializer_EncounteredDeltaLinkInNestedFeed");
			}
		}

		/// <summary>
		/// A string like "Encountered an 'annotation' element with a 'target' attribute value of '{0}' and a term name of '{1}'. When an 'annotation' element occurs as a direct child of an 'entry' or 'feed' element, it must have either no 'target' attribute or a 'target' attribute with a value of '.'."
		/// </summary>
		// Token: 0x060019BC RID: 6588 RVA: 0x00058BA4 File Offset: 0x00056DA4
		internal static string ODataAtomEntryAndFeedDeserializer_AnnotationWithNonDotTarget(object p0, object p1)
		{
			return TextRes.GetString("ODataAtomEntryAndFeedDeserializer_AnnotationWithNonDotTarget", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "A root element with name '{0}' was found in namespace '{1}'. The root element of a service document must be named 'service' and it must belong to the 'http://www.w3.org/2007/app' namespace."
		/// </summary>
		// Token: 0x060019BD RID: 6589 RVA: 0x00058BCC File Offset: 0x00056DCC
		internal static string ODataAtomServiceDocumentDeserializer_ServiceDocumentRootElementWrongNameOrNamespace(object p0, object p1)
		{
			return TextRes.GetString("ODataAtomServiceDocumentDeserializer_ServiceDocumentRootElementWrongNameOrNamespace", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The service document is missing the 'workspace' element. A service document must contain a single {http://www.w3.org/2007/app}:workspace element."
		/// </summary>
		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x060019BE RID: 6590 RVA: 0x00058BF3 File Offset: 0x00056DF3
		internal static string ODataAtomServiceDocumentDeserializer_MissingWorkspaceElement
		{
			get
			{
				return TextRes.GetString("ODataAtomServiceDocumentDeserializer_MissingWorkspaceElement");
			}
		}

		/// <summary>
		/// A string like "Multiple 'workspace' elements were found inside the service document. A service document must contain a single {http://www.w3.org/2007/app}:workspace element."
		/// </summary>
		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x060019BF RID: 6591 RVA: 0x00058BFF File Offset: 0x00056DFF
		internal static string ODataAtomServiceDocumentDeserializer_MultipleWorkspaceElementsFound
		{
			get
			{
				return TextRes.GetString("ODataAtomServiceDocumentDeserializer_MultipleWorkspaceElementsFound");
			}
		}

		/// <summary>
		/// A string like "An element with name '{0}' was found in namespace 'http://www.w3.org/2007/app'. With the exception of extension elements, a service document can contain only a single {{http://www.w3.org/2007/app}}:workspace element."
		/// </summary>
		// Token: 0x060019C0 RID: 6592 RVA: 0x00058C0C File Offset: 0x00056E0C
		internal static string ODataAtomServiceDocumentDeserializer_UnexpectedElementInServiceDocument(object p0)
		{
			return TextRes.GetString("ODataAtomServiceDocumentDeserializer_UnexpectedElementInServiceDocument", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An element with name '{0}' was found in namespace 'http://www.w3.org/2007/app'. A workspace element can only contain the {{http://www.w3.org/2005/Atom}}:title element, extension elements, and the {{http://www.w3.org/2007/app}}:collection element."
		/// </summary>
		// Token: 0x060019C1 RID: 6593 RVA: 0x00058C30 File Offset: 0x00056E30
		internal static string ODataAtomServiceDocumentDeserializer_UnexpectedElementInWorkspace(object p0)
		{
			return TextRes.GetString("ODataAtomServiceDocumentDeserializer_UnexpectedElementInWorkspace", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An element with name '{0}' was fond in namespace 'http://www.w3.org/2007/app'. A {{http://www.w3.org/2007/app}}:collection element can only contain the {{http://www.w3.org/2005/Atom}}:title element, extension elements, and the {{http://www.w3.org/2007/app}}:accept or {{http://www.w3.org/2007/app}}:categories element."
		/// </summary>
		// Token: 0x060019C2 RID: 6594 RVA: 0x00058C54 File Offset: 0x00056E54
		internal static string ODataAtomServiceDocumentDeserializer_UnexpectedElementInResourceCollection(object p0)
		{
			return TextRes.GetString("ODataAtomServiceDocumentDeserializer_UnexpectedElementInResourceCollection", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The type attribute with value '{0}' was fond on an Atom text construct element with local name '{1}'. The type attribute must be missing or else it must have a value 'text', 'html' or 'xhtml'."
		/// </summary>
		// Token: 0x060019C3 RID: 6595 RVA: 0x00058C78 File Offset: 0x00056E78
		internal static string ODataAtomEntryMetadataDeserializer_InvalidTextConstructKind(object p0, object p1)
		{
			return TextRes.GetString("ODataAtomEntryMetadataDeserializer_InvalidTextConstructKind", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Multiple '{0}' elements were found inside a '{1}' element. A '{1}' element cannot contain more than one '{0}' element."
		/// </summary>
		// Token: 0x060019C4 RID: 6596 RVA: 0x00058CA0 File Offset: 0x00056EA0
		internal static string ODataAtomMetadataDeserializer_MultipleSingletonMetadataElements(object p0, object p1)
		{
			return TextRes.GetString("ODataAtomMetadataDeserializer_MultipleSingletonMetadataElements", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The element with name '{0}' in namespace '{1}' is not a valid root element for an error. The root element of an error must be 'error' and must belong to the 'http://schemas.microsoft.com/ado/2007/08/dataservices/metadata' namespace."
		/// </summary>
		// Token: 0x060019C5 RID: 6597 RVA: 0x00058CC8 File Offset: 0x00056EC8
		internal static string ODataAtomErrorDeserializer_InvalidRootElement(object p0, object p1)
		{
			return TextRes.GetString("ODataAtomErrorDeserializer_InvalidRootElement", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Multiple '{{http://schemas.microsoft.com/ado/2007/08/dataservices/metadata}}:{0}' elements were found in a top-level error value. In OData, the value of a top-level error value can have no more than one '{{http://schemas.microsoft.com/ado/2007/08/dataservices/metadata}}:{0}' element"
		/// </summary>
		// Token: 0x060019C6 RID: 6598 RVA: 0x00058CF0 File Offset: 0x00056EF0
		internal static string ODataAtomErrorDeserializer_MultipleErrorElementsWithSameName(object p0)
		{
			return TextRes.GetString("ODataAtomErrorDeserializer_MultipleErrorElementsWithSameName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Multiple '{{http://schemas.microsoft.com/ado/2007/08/dataservices/metadata}}:{0}' elements were found in an inner error value. In OData, the value of an inner error value can have at most one '{{http://schemas.microsoft.com/ado/2007/08/dataservices/metadata}}:{0}' element."
		/// </summary>
		// Token: 0x060019C7 RID: 6599 RVA: 0x00058D14 File Offset: 0x00056F14
		internal static string ODataAtomErrorDeserializer_MultipleInnerErrorElementsWithSameName(object p0)
		{
			return TextRes.GetString("ODataAtomErrorDeserializer_MultipleInnerErrorElementsWithSameName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The element with name '{0}' in namespace '{1}' is not a valid start element for an entity reference link. The start element of an entity reference link must be 'uri' and it must belong to the 'http://schemas.microsoft.com/ado/2007/08/dataservices' namespace."
		/// </summary>
		// Token: 0x060019C8 RID: 6600 RVA: 0x00058D38 File Offset: 0x00056F38
		internal static string ODataAtomEntityReferenceLinkDeserializer_InvalidEntityReferenceLinkStartElement(object p0, object p1)
		{
			return TextRes.GetString("ODataAtomEntityReferenceLinkDeserializer_InvalidEntityReferenceLinkStartElement", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The element with name '{0}' in namespace '{1}' is not a valid start element for entity reference links. The start element of entity reference links must be 'links' and it must belong to the 'http://schemas.microsoft.com/ado/2007/08/dataservices' namespace."
		/// </summary>
		// Token: 0x060019C9 RID: 6601 RVA: 0x00058D60 File Offset: 0x00056F60
		internal static string ODataAtomEntityReferenceLinkDeserializer_InvalidEntityReferenceLinksStartElement(object p0, object p1)
		{
			return TextRes.GetString("ODataAtomEntityReferenceLinkDeserializer_InvalidEntityReferenceLinksStartElement", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Multiple '{{{0}}}:{1}' elements were found in an entity reference links element. In OData, the value of an entity reference links element must have at most one '{{{0}}}:{1}' element."
		/// </summary>
		// Token: 0x060019CA RID: 6602 RVA: 0x00058D88 File Offset: 0x00056F88
		internal static string ODataAtomEntityReferenceLinkDeserializer_MultipleEntityReferenceLinksElementsWithSameName(object p0, object p1)
		{
			return TextRes.GetString("ODataAtomEntityReferenceLinkDeserializer_MultipleEntityReferenceLinksElementsWithSameName", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The entity property mapping with source path '{0}' uses an open complex or collection property. Open complex or collection properties cannot be read through entity property mapping."
		/// </summary>
		// Token: 0x060019CB RID: 6603 RVA: 0x00058DB0 File Offset: 0x00056FB0
		internal static string EpmReader_OpenComplexOrCollectionEpmProperty(object p0)
		{
			return TextRes.GetString("EpmReader_OpenComplexOrCollectionEpmProperty", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Multiple values were found for the non-collection property '{0}' on type '{1}' that is mapped to '{2}'."
		/// </summary>
		// Token: 0x060019CC RID: 6604 RVA: 0x00058DD4 File Offset: 0x00056FD4
		internal static string EpmSyndicationReader_MultipleValuesForNonCollectionProperty(object p0, object p1, object p2)
		{
			return TextRes.GetString("EpmSyndicationReader_MultipleValuesForNonCollectionProperty", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "A 'fixed' attribute with the value '{0}' was found on a 'categories' element.  When the 'fixed' attribute is not missing, it must have a value of either 'yes' or 'no'."
		/// </summary>
		// Token: 0x060019CD RID: 6605 RVA: 0x00058E00 File Offset: 0x00057000
		internal static string ODataAtomServiceDocumentMetadataDeserializer_InvalidFixedAttributeValue(object p0)
		{
			return TextRes.GetString("ODataAtomServiceDocumentMetadataDeserializer_InvalidFixedAttributeValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Multiple 'title' elements were found inside a '{0}' element. A '{0}' element can only contain a single {{http://www.w3.org/2005/Atom}}:title element."
		/// </summary>
		// Token: 0x060019CE RID: 6606 RVA: 0x00058E24 File Offset: 0x00057024
		internal static string ODataAtomServiceDocumentMetadataDeserializer_MultipleTitleElementsFound(object p0)
		{
			return TextRes.GetString("ODataAtomServiceDocumentMetadataDeserializer_MultipleTitleElementsFound", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Multiple 'accept' elements were found inside a 'collection' element. A 'collection' element can only contain a single {http://www.w3.org/2007/app}:accept element."
		/// </summary>
		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x060019CF RID: 6607 RVA: 0x00058E47 File Offset: 0x00057047
		internal static string ODataAtomServiceDocumentMetadataDeserializer_MultipleAcceptElementsFoundInCollection
		{
			get
			{
				return TextRes.GetString("ODataAtomServiceDocumentMetadataDeserializer_MultipleAcceptElementsFoundInCollection");
			}
		}

		/// <summary>
		/// A string like "The specified resource collection name '{0}' does not match the specified title '{1}' as set in AtomResourceCollectionMetadata.Title."
		/// </summary>
		// Token: 0x060019D0 RID: 6608 RVA: 0x00058E54 File Offset: 0x00057054
		internal static string ODataAtomServiceDocumentMetadataSerializer_ResourceCollectionNameAndTitleMismatch(object p0, object p1)
		{
			return TextRes.GetString("ODataAtomServiceDocumentMetadataSerializer_ResourceCollectionNameAndTitleMismatch", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "An invalid item type kind '{0}' was found. Items in a collection can only be of type kind 'Primitive' or 'Complex', but not of type kind '{0}'."
		/// </summary>
		// Token: 0x060019D1 RID: 6609 RVA: 0x00058E7C File Offset: 0x0005707C
		internal static string CollectionWithoutExpectedTypeValidator_InvalidItemTypeKind(object p0)
		{
			return TextRes.GetString("CollectionWithoutExpectedTypeValidator_InvalidItemTypeKind", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An item of type kind '{0}' was found in a collection that otherwise has items of type kind '{1}'. In OData, all items in a collection must have the same type kind."
		/// </summary>
		// Token: 0x060019D2 RID: 6610 RVA: 0x00058EA0 File Offset: 0x000570A0
		internal static string CollectionWithoutExpectedTypeValidator_IncompatibleItemTypeKind(object p0, object p1)
		{
			return TextRes.GetString("CollectionWithoutExpectedTypeValidator_IncompatibleItemTypeKind", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "An item with type name '{0}' was found in a collection of items with type name '{1}'. In OData, all items in a collection must have the same type name."
		/// </summary>
		// Token: 0x060019D3 RID: 6611 RVA: 0x00058EC8 File Offset: 0x000570C8
		internal static string CollectionWithoutExpectedTypeValidator_IncompatibleItemTypeName(object p0, object p1)
		{
			return TextRes.GetString("CollectionWithoutExpectedTypeValidator_IncompatibleItemTypeName", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "An entry of type '{0}' was found in a feed that otherwise has entries of type '{1}'. In OData, all entries in a feed must have a common base type."
		/// </summary>
		// Token: 0x060019D4 RID: 6612 RVA: 0x00058EF0 File Offset: 0x000570F0
		internal static string FeedWithoutExpectedTypeValidator_IncompatibleTypes(object p0, object p1)
		{
			return TextRes.GetString("FeedWithoutExpectedTypeValidator_IncompatibleTypes", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The maximum number of bytes allowed to be read from the stream has been exceeded. After the last read operation, a total of {0} bytes has been read from the stream; however a maximum of {1} bytes is allowed."
		/// </summary>
		// Token: 0x060019D5 RID: 6613 RVA: 0x00058F18 File Offset: 0x00057118
		internal static string MessageStreamWrappingStream_ByteLimitExceeded(object p0, object p1)
		{
			return TextRes.GetString("MessageStreamWrappingStream_ByteLimitExceeded", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The custom type resolver set in ODataMessageWriterSettings.EnableWcfDataServicesClientBehavior returned 'null' when resolving the type '{0}'. When a custom type resolver is specified, it cannot return null."
		/// </summary>
		// Token: 0x060019D6 RID: 6614 RVA: 0x00058F40 File Offset: 0x00057140
		internal static string MetadataUtils_ResolveTypeName(object p0)
		{
			return TextRes.GetString("MetadataUtils_ResolveTypeName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The type '{0}' was found for a primitive value. In OData, the type '{0}' is not a supported primitive type."
		/// </summary>
		// Token: 0x060019D7 RID: 6615 RVA: 0x00058F64 File Offset: 0x00057164
		internal static string EdmValueUtils_UnsupportedPrimitiveType(object p0)
		{
			return TextRes.GetString("EdmValueUtils_UnsupportedPrimitiveType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Incompatible primitive type kinds were found. The type '{0}' was found to be of kind '{2}' instead of the expected kind '{1}'."
		/// </summary>
		// Token: 0x060019D8 RID: 6616 RVA: 0x00058F88 File Offset: 0x00057188
		internal static string EdmValueUtils_IncorrectPrimitiveTypeKind(object p0, object p1, object p2)
		{
			return TextRes.GetString("EdmValueUtils_IncorrectPrimitiveTypeKind", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "Incompatible primitive type kinds were found. Found type kind '{0}' instead of the expected kind '{1}'."
		/// </summary>
		// Token: 0x060019D9 RID: 6617 RVA: 0x00058FB4 File Offset: 0x000571B4
		internal static string EdmValueUtils_IncorrectPrimitiveTypeKindNoTypeName(object p0, object p1)
		{
			return TextRes.GetString("EdmValueUtils_IncorrectPrimitiveTypeKindNoTypeName", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "A value with primitive kind '{0}' cannot be converted into a primitive object value."
		/// </summary>
		// Token: 0x060019DA RID: 6618 RVA: 0x00058FDC File Offset: 0x000571DC
		internal static string EdmValueUtils_CannotConvertTypeToClrValue(object p0)
		{
			return TextRes.GetString("EdmValueUtils_CannotConvertTypeToClrValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The property '{0}' is not declared on the non-open type '{1}'."
		/// </summary>
		// Token: 0x060019DB RID: 6619 RVA: 0x00059000 File Offset: 0x00057200
		internal static string ODataEdmStructuredValue_UndeclaredProperty(object p0, object p1)
		{
			return TextRes.GetString("ODataEdmStructuredValue_UndeclaredProperty", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Multiple annotations for term '{0}' were found on element '{1}'. Only a single annotation for the term '{0}' can be specified."
		/// </summary>
		// Token: 0x060019DC RID: 6620 RVA: 0x00059028 File Offset: 0x00057228
		internal static string ODataModelAnnotationEvaluator_AmbiguousAnnotationTerm(object p0, object p1)
		{
			return TextRes.GetString("ODataModelAnnotationEvaluator_AmbiguousAnnotationTerm", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Multiple annotations for term '{0}' with qualifier '{1}' were found on element '{2}'. Only a single annotation for the term '{0}' with the qualifier '{1}' can be specified."
		/// </summary>
		// Token: 0x060019DD RID: 6621 RVA: 0x00059050 File Offset: 0x00057250
		internal static string ODataModelAnnotationEvaluator_AmbiguousAnnotationTermWithQualifier(object p0, object p1, object p2)
		{
			return TextRes.GetString("ODataModelAnnotationEvaluator_AmbiguousAnnotationTermWithQualifier", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "An annotation for term '{0}' with an invalid qualifier '{1}' was found on element '{2}'. Only a single annotation for the term '{0}' without any qualifier can be specified."
		/// </summary>
		// Token: 0x060019DE RID: 6622 RVA: 0x0005907C File Offset: 0x0005727C
		internal static string ODataModelAnnotationEvaluator_AnnotationTermWithInvalidQualifier(object p0, object p1, object p2)
		{
			return TextRes.GetString("ODataModelAnnotationEvaluator_AnnotationTermWithInvalidQualifier", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "An annotation for term '{0}' with an invalid qualifier '{1}' was found on element '{2}'. A single annotation for the term '{0}' with the qualifier '{3}' is expected."
		/// </summary>
		// Token: 0x060019DF RID: 6623 RVA: 0x000590A8 File Offset: 0x000572A8
		internal static string ODataModelAnnotationEvaluator_AnnotationTermWithUnsupportedQualifier(object p0, object p1, object p2, object p3)
		{
			return TextRes.GetString("ODataModelAnnotationEvaluator_AnnotationTermWithUnsupportedQualifier", new object[] { p0, p1, p2, p3 });
		}

		/// <summary>
		/// A string like "The entity set '{0}' doesn't have the 'OData.EntitySetUri' annotation. This annotation is required."
		/// </summary>
		// Token: 0x060019E0 RID: 6624 RVA: 0x000590D8 File Offset: 0x000572D8
		internal static string ODataMetadataBuilder_MissingEntitySetUri(object p0)
		{
			return TextRes.GetString("ODataMetadataBuilder_MissingEntitySetUri", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The entity set '{0}' has a URI '{1}' which has no path segments. An entity set URI suffix cannot be appended to a URI without path segments."
		/// </summary>
		// Token: 0x060019E1 RID: 6625 RVA: 0x000590FC File Offset: 0x000572FC
		internal static string ODataMetadataBuilder_MissingSegmentForEntitySetUriSuffix(object p0, object p1)
		{
			return TextRes.GetString("ODataMetadataBuilder_MissingSegmentForEntitySetUriSuffix", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Neither the 'OData.EntityInstanceUri' nor the 'OData.EntitySetUriSuffix' annotation was found for entity set '{0}'. One of these annotations is required."
		/// </summary>
		// Token: 0x060019E2 RID: 6626 RVA: 0x00059124 File Offset: 0x00057324
		internal static string ODataMetadataBuilder_MissingEntityInstanceUri(object p0)
		{
			return TextRes.GetString("ODataMetadataBuilder_MissingEntityInstanceUri", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The entity type '{0}' is not compatible with the base type '{1}' of the provided entity set '{2}'. When an entity type is specified for an OData feed or entry reader, it has to be the same or a subtype of the base type of the specified entity set."
		/// </summary>
		// Token: 0x060019E3 RID: 6627 RVA: 0x00059148 File Offset: 0x00057348
		internal static string ODataJsonLightInputContext_EntityTypeMustBeCompatibleWithEntitySetBaseType(object p0, object p1, object p2)
		{
			return TextRes.GetString("ODataJsonLightInputContext_EntityTypeMustBeCompatibleWithEntitySetBaseType", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "The ODataMessageReaderSettings used to read a JSON Light payload do not specify a metadata document URI. For reading JSON Light payloads a metadata document URI is required."
		/// </summary>
		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x060019E4 RID: 6628 RVA: 0x00059173 File Offset: 0x00057373
		internal static string ODataJsonLightInputContext_MetadataDocumentUriMissing
		{
			get
			{
				return TextRes.GetString("ODataJsonLightInputContext_MetadataDocumentUriMissing");
			}
		}

		/// <summary>
		/// A string like "ODataMessageReader.DetectPayloadKind was called for a request payload. Payload kind detection is only supported for responses in JSON Light."
		/// </summary>
		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x060019E5 RID: 6629 RVA: 0x0005917F File Offset: 0x0005737F
		internal static string ODataJsonLightInputContext_PayloadKindDetectionForRequest
		{
			get
			{
				return TextRes.GetString("ODataJsonLightInputContext_PayloadKindDetectionForRequest");
			}
		}

		/// <summary>
		/// A string like "The parameter '{0}' is specified with a null value. For JSON Light, the '{0}' argument to the 'CreateParameterReader' method cannot be null."
		/// </summary>
		// Token: 0x060019E6 RID: 6630 RVA: 0x0005918C File Offset: 0x0005738C
		internal static string ODataJsonLightInputContext_FunctionImportCannotBeNullForCreateParameterReader(object p0)
		{
			return TextRes.GetString("ODataJsonLightInputContext_FunctionImportCannotBeNullForCreateParameterReader", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Parsing JSON Light feeds or entries in requests without entity set is not supported. Pass in the entity set as a parameter to ODataMessageReader.CreateODataEntryReader or ODataMessageReader.CreateODataFeedReader method."
		/// </summary>
		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x060019E7 RID: 6631 RVA: 0x000591AF File Offset: 0x000573AF
		internal static string ODataJsonLightInputContext_NoEntitySetForRequest
		{
			get
			{
				return TextRes.GetString("ODataJsonLightInputContext_NoEntitySetForRequest");
			}
		}

		/// <summary>
		/// A string like "An attempt to read a collection request payload without specifying a producing function import or collection item type was detected. When reading collection payloads in requests, a producing function import or expected item type has to be provided."
		/// </summary>
		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x060019E8 RID: 6632 RVA: 0x000591BB File Offset: 0x000573BB
		internal static string ODataJsonLightInputContext_FunctionImportOrItemTypeRequiredForCollectionReaderInRequests
		{
			get
			{
				return TextRes.GetString("ODataJsonLightInputContext_FunctionImportOrItemTypeRequiredForCollectionReaderInRequests");
			}
		}

		/// <summary>
		/// A string like "An attempt to read an entity reference link in a request without specifying a navigation property was detected. When reading entity reference link payloads in requests, a navigation property has to be provided."
		/// </summary>
		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x060019E9 RID: 6633 RVA: 0x000591C7 File Offset: 0x000573C7
		internal static string ODataJsonLightInputContext_NavigationPropertyRequiredForReadEntityReferenceLinkInRequests
		{
			get
			{
				return TextRes.GetString("ODataJsonLightInputContext_NavigationPropertyRequiredForReadEntityReferenceLinkInRequests");
			}
		}

		/// <summary>
		/// A string like "Parsing JSON Light payloads without a model is only supported for error payloads."
		/// </summary>
		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x060019EA RID: 6634 RVA: 0x000591D3 File Offset: 0x000573D3
		internal static string ODataJsonLightInputContext_ModelRequiredForReading
		{
			get
			{
				return TextRes.GetString("ODataJsonLightInputContext_ModelRequiredForReading");
			}
		}

		/// <summary>
		/// A string like "The 'BaseUri' on the 'ODataMessageReaderSettings' must be set to a non-null absolute URI to read JSON Light format."
		/// </summary>
		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x060019EB RID: 6635 RVA: 0x000591DF File Offset: 0x000573DF
		internal static string ODataJsonLightInputContext_BaseUriMustBeNonNullAndAbsolute
		{
			get
			{
				return TextRes.GetString("ODataJsonLightInputContext_BaseUriMustBeNonNullAndAbsolute");
			}
		}

		/// <summary>
		/// A string like "An attempt to read a collection request payload without specifying a collection item type was detected. When reading collection payloads in requests, an expected item type has to be provided."
		/// </summary>
		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x060019EC RID: 6636 RVA: 0x000591EB File Offset: 0x000573EB
		internal static string ODataJsonLightInputContext_ItemTypeRequiredForCollectionReaderInRequests
		{
			get
			{
				return TextRes.GetString("ODataJsonLightInputContext_ItemTypeRequiredForCollectionReaderInRequests");
			}
		}

		/// <summary>
		/// A string like "In JSON the item type must be specified when creating a collection writer."
		/// </summary>
		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x060019ED RID: 6637 RVA: 0x000591F7 File Offset: 0x000573F7
		internal static string ODataJsonLightInputContext_NoItemTypeSpecified
		{
			get
			{
				return TextRes.GetString("ODataJsonLightInputContext_NoItemTypeSpecified");
			}
		}

		/// <summary>
		/// A string like "The required instance annotation 'odata.metadata' was not found at the beginning of a response payload."
		/// </summary>
		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x060019EE RID: 6638 RVA: 0x00059203 File Offset: 0x00057403
		internal static string ODataJsonLightDeserializer_MetadataLinkNotFoundAsFirstProperty
		{
			get
			{
				return TextRes.GetString("ODataJsonLightDeserializer_MetadataLinkNotFoundAsFirstProperty");
			}
		}

		/// <summary>
		/// A string like "The required property '{0}' was not found at the expected position in the payload. Instead, found a property named '{1}'."
		/// </summary>
		// Token: 0x060019EF RID: 6639 RVA: 0x00059210 File Offset: 0x00057410
		internal static string ODataJsonLightDeserializer_RequiredPropertyNotFound(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightDeserializer_RequiredPropertyNotFound", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The annotation '{0}' was targeting the instance annotation '{1}'. Only the '{2}' annotation is allowed to target an instance annotation."
		/// </summary>
		// Token: 0x060019F0 RID: 6640 RVA: 0x00059238 File Offset: 0x00057438
		internal static string ODataJsonLightDeserializer_OnlyODataTypeAnnotationCanTargetInstanceAnnotation(object p0, object p1, object p2)
		{
			return TextRes.GetString("ODataJsonLightDeserializer_OnlyODataTypeAnnotationCanTargetInstanceAnnotation", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "The annotation '{0}' is found targeting the instance annotation '{1}'. However the value for the instance annotation '{1}' is not found immediately after. In JSON Light, an annotation targeting an instance annotation must be immediately followed by the value of the targeted instance annotation."
		/// </summary>
		// Token: 0x060019F1 RID: 6641 RVA: 0x00059264 File Offset: 0x00057464
		internal static string ODataJsonLightDeserializer_AnnotationTargetingInstanceAnnotationWithoutValue(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightDeserializer_AnnotationTargetingInstanceAnnotationWithoutValue", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "An attempt to write an entity reference link inside a navigation link after a feed has been written inside the same navigation link in a request was detected. In JSON Light requests, all entity reference links inside a navigation link have to be written before all feeds inside the same navigation link."
		/// </summary>
		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x060019F2 RID: 6642 RVA: 0x0005928B File Offset: 0x0005748B
		internal static string ODataJsonLightWriter_EntityReferenceLinkAfterFeedInRequest
		{
			get
			{
				return TextRes.GetString("ODataJsonLightWriter_EntityReferenceLinkAfterFeedInRequest");
			}
		}

		/// <summary>
		/// A string like "The ODataFeed.InstanceAnnotations collection must be empty for expanded feeds. Custom instance annotations are not supported on expanded feeds."
		/// </summary>
		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x060019F3 RID: 6643 RVA: 0x00059297 File Offset: 0x00057497
		internal static string ODataJsonLightWriter_InstanceAnnotationNotSupportedOnExpandedFeed
		{
			get
			{
				return TextRes.GetString("ODataJsonLightWriter_InstanceAnnotationNotSupportedOnExpandedFeed");
			}
		}

		/// <summary>
		/// A string like "The ODataMessageWriterSettings used to write a JSON Light payload do not specify a metadata document URI. For writing JSON Light payloads a metadata document URI is required."
		/// </summary>
		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x060019F4 RID: 6644 RVA: 0x000592A3 File Offset: 0x000574A3
		internal static string ODataJsonLightOutputContext_MetadataDocumentUriMissing
		{
			get
			{
				return TextRes.GetString("ODataJsonLightOutputContext_MetadataDocumentUriMissing");
			}
		}

		/// <summary>
		/// A string like "Neither an expected type nor a type name in the OData object model was provided for a complex value. When writing a request payload, either an expected type or a type name has to be specified."
		/// </summary>
		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x060019F5 RID: 6645 RVA: 0x000592AF File Offset: 0x000574AF
		internal static string ODataJsonLightPropertyAndValueSerializer_NoExpectedTypeOrTypeNameSpecifiedForComplexValueRequest
		{
			get
			{
				return TextRes.GetString("ODataJsonLightPropertyAndValueSerializer_NoExpectedTypeOrTypeNameSpecifiedForComplexValueRequest");
			}
		}

		/// <summary>
		/// A string like "Neither an expected type nor a type name in the OData object model was provided for a collection property. When writing a request payload, either an expected type or a type name has to be specified."
		/// </summary>
		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x060019F6 RID: 6646 RVA: 0x000592BB File Offset: 0x000574BB
		internal static string ODataJsonLightPropertyAndValueSerializer_NoExpectedTypeOrTypeNameSpecifiedForCollectionValueInRequest
		{
			get
			{
				return TextRes.GetString("ODataJsonLightPropertyAndValueSerializer_NoExpectedTypeOrTypeNameSpecifiedForCollectionValueInRequest");
			}
		}

		/// <summary>
		/// A string like "Found a resource collection without a name. When writing a service document in JSON Light, the Name property of a resource collection must not be null or empty."
		/// </summary>
		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x060019F7 RID: 6647 RVA: 0x000592C7 File Offset: 0x000574C7
		internal static string ODataJsonLightServiceDocumentSerializer_ResourceCollectionMustSpecifyName
		{
			get
			{
				return TextRes.GetString("ODataJsonLightServiceDocumentSerializer_ResourceCollectionMustSpecifyName");
			}
		}

		/// <summary>
		/// A string like "When writing a JSON response, a user model must be specified and the entity set and entity type must be passed to the ODataMessageWriter.CreateEntryWriter method or the ODataFeedAndEntrySerializationInfo must be set on the ODataEntry or ODataFeed that is being writen."
		/// </summary>
		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x060019F8 RID: 6648 RVA: 0x000592D3 File Offset: 0x000574D3
		internal static string ODataFeedAndEntryTypeContext_MetadataOrSerializationInfoMissing
		{
			get
			{
				return TextRes.GetString("ODataFeedAndEntryTypeContext_MetadataOrSerializationInfoMissing");
			}
		}

		/// <summary>
		/// A string like "When writing a JSON response in full metadata mode with ODataMessageWriterSettings.AutoComputePayloadMetadataInJson set to true, a user model must be specified and the entity set and entity type must be passed to the ODataMessageWriter.CreateEntryWriter method or the ODataEntry.TypeName must be set."
		/// </summary>
		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x060019F9 RID: 6649 RVA: 0x000592DF File Offset: 0x000574DF
		internal static string ODataFeedAndEntryTypeContext_ODataEntryTypeNameMissing
		{
			get
			{
				return TextRes.GetString("ODataFeedAndEntryTypeContext_ODataEntryTypeNameMissing");
			}
		}

		/// <summary>
		/// A string like "The base type '{0}' of the entity set specified for writing a JSON Light payload is not assignable from the specified entity type '{1}'. When an entity type is specified it has to be the same or derived from the base type of the entity set."
		/// </summary>
		// Token: 0x060019FA RID: 6650 RVA: 0x000592EC File Offset: 0x000574EC
		internal static string ODataJsonLightMetadataUriBuilder_ValidateDerivedType(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightMetadataUriBuilder_ValidateDerivedType", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The collection type name for the top level collection is unknown. When writing a JSON response, the item type must be passed to the ODataMessageWriter.CreateCollectionWriter method or the ODataCollectionStartSerializationInfo must be set on the ODataCollectionStart."
		/// </summary>
		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x060019FB RID: 6651 RVA: 0x00059313 File Offset: 0x00057513
		internal static string ODataJsonLightMetadataUriBuilder_TypeNameMissingForTopLevelCollectionWhenWritingResponsePayload
		{
			get
			{
				return TextRes.GetString("ODataJsonLightMetadataUriBuilder_TypeNameMissingForTopLevelCollectionWhenWritingResponsePayload");
			}
		}

		/// <summary>
		/// A string like "The entity set name or navigation property name for the top level entity reference link is unknown. When writing a JSON response, the entity set and navigation property must be passed to the ODataMessageWriter.WriteEntityReferenceLink method or the ODataEntityReferenceLinkSerializationInfo must be set on the ODataEntityReferenceLink."
		/// </summary>
		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x060019FC RID: 6652 RVA: 0x0005931F File Offset: 0x0005751F
		internal static string ODataJsonLightMetadataUriBuilder_EntitySetOrNavigationPropertyMissingForTopLevelEntityReferenceLinkResponse
		{
			get
			{
				return TextRes.GetString("ODataJsonLightMetadataUriBuilder_EntitySetOrNavigationPropertyMissingForTopLevelEntityReferenceLinkResponse");
			}
		}

		/// <summary>
		/// A string like "The entity set name or navigation property name for the top level entity reference link collection is unknown. When writing a JSON response, the entity set and navigation property must be passed to the ODataMessageWriter.WriteEntityReferenceLinks method or the ODataEntityReferenceLinksSerializationInfo must be set on the ODataEntityReferenceLinks."
		/// </summary>
		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x060019FD RID: 6653 RVA: 0x0005932B File Offset: 0x0005752B
		internal static string ODataJsonLightMetadataUriBuilder_EntitySetOrNavigationPropertyMissingForTopLevelEntityReferenceLinksResponse
		{
			get
			{
				return TextRes.GetString("ODataJsonLightMetadataUriBuilder_EntitySetOrNavigationPropertyMissingForTopLevelEntityReferenceLinksResponse");
			}
		}

		/// <summary>
		/// A string like "The annotation '{0}' was found. This annotation is either not recognized or not expected at the current position."
		/// </summary>
		// Token: 0x060019FE RID: 6654 RVA: 0x00059338 File Offset: 0x00057538
		internal static string ODataJsonLightPropertyAndValueDeserializer_UnexpectedAnnotationProperties(object p0)
		{
			return TextRes.GetString("ODataJsonLightPropertyAndValueDeserializer_UnexpectedAnnotationProperties", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The property '{0}' has a property annotation '{1}'. This annotation is either not recognized or not expected at the current position."
		/// </summary>
		// Token: 0x060019FF RID: 6655 RVA: 0x0005935C File Offset: 0x0005755C
		internal static string ODataJsonLightPropertyAndValueDeserializer_UnexpectedPropertyAnnotation(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightPropertyAndValueDeserializer_UnexpectedPropertyAnnotation", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "An OData property annotation '{0}' was found. This property annotation is either not recognized or not expected at the current position."
		/// </summary>
		// Token: 0x06001A00 RID: 6656 RVA: 0x00059384 File Offset: 0x00057584
		internal static string ODataJsonLightPropertyAndValueDeserializer_UnexpectedODataPropertyAnnotation(object p0)
		{
			return TextRes.GetString("ODataJsonLightPropertyAndValueDeserializer_UnexpectedODataPropertyAnnotation", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A property with name '{0}' was found. This property is either not recognized or not expected at the current position."
		/// </summary>
		// Token: 0x06001A01 RID: 6657 RVA: 0x000593A8 File Offset: 0x000575A8
		internal static string ODataJsonLightPropertyAndValueDeserializer_UnexpectedProperty(object p0)
		{
			return TextRes.GetString("ODataJsonLightPropertyAndValueDeserializer_UnexpectedProperty", new object[] { p0 });
		}

		/// <summary>
		/// A string like "No top-level properties were found. A top-level property or collection in JSON Light must be represented as a JSON object with exactly one property which is not an annotation."
		/// </summary>
		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x06001A02 RID: 6658 RVA: 0x000593CB File Offset: 0x000575CB
		internal static string ODataJsonLightPropertyAndValueDeserializer_InvalidTopLevelPropertyPayload
		{
			get
			{
				return TextRes.GetString("ODataJsonLightPropertyAndValueDeserializer_InvalidTopLevelPropertyPayload");
			}
		}

		/// <summary>
		/// A string like "A top-level property with name '{0}' was found in the payload; however, property and collection payloads must always have a top-level property with name '{1}'."
		/// </summary>
		// Token: 0x06001A03 RID: 6659 RVA: 0x000593D8 File Offset: 0x000575D8
		internal static string ODataJsonLightPropertyAndValueDeserializer_InvalidTopLevelPropertyName(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightPropertyAndValueDeserializer_InvalidTopLevelPropertyName", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The 'odata.type' instance annotation value '{0}' is not a valid type name. The value of the 'odata.type' instance annotation must be a non-empty string."
		/// </summary>
		// Token: 0x06001A04 RID: 6660 RVA: 0x00059400 File Offset: 0x00057600
		internal static string ODataJsonLightPropertyAndValueDeserializer_InvalidTypeName(object p0)
		{
			return TextRes.GetString("ODataJsonLightPropertyAndValueDeserializer_InvalidTypeName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The 'odata.type' instance annotation value '{0}' is not valid. The type name can only be specified when the primitive property is a spatial property. Please make sure that the type name is either a spatial type name or a non-primitive type name."
		/// </summary>
		// Token: 0x06001A05 RID: 6661 RVA: 0x00059424 File Offset: 0x00057624
		internal static string ODataJsonLightPropertyAndValueDeserializer_InvalidPrimitiveTypeName(object p0)
		{
			return TextRes.GetString("ODataJsonLightPropertyAndValueDeserializer_InvalidPrimitiveTypeName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "One or more property annotations for property '{0}' were found in the top-level property or collection payload without the property to annotate. Top-level property and collection payloads must contain a single property, with optional annotations for this property."
		/// </summary>
		// Token: 0x06001A06 RID: 6662 RVA: 0x00059448 File Offset: 0x00057648
		internal static string ODataJsonLightPropertyAndValueDeserializer_TopLevelPropertyAnnotationWithoutProperty(object p0)
		{
			return TextRes.GetString("ODataJsonLightPropertyAndValueDeserializer_TopLevelPropertyAnnotationWithoutProperty", new object[] { p0 });
		}

		/// <summary>
		/// A string like "One or more property annotations for property '{0}' were found in the complex value without the property to annotate. Complex values must only contain property annotations for existing properties."
		/// </summary>
		// Token: 0x06001A07 RID: 6663 RVA: 0x0005946C File Offset: 0x0005766C
		internal static string ODataJsonLightPropertyAndValueDeserializer_ComplexValuePropertyAnnotationWithoutProperty(object p0)
		{
			return TextRes.GetString("ODataJsonLightPropertyAndValueDeserializer_ComplexValuePropertyAnnotationWithoutProperty", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A complex property with an '{0}' property annotation was found. Complex properties must not have the '{0}' property annotation, instead the '{0}' should be specified as an instance annotation in the complex value."
		/// </summary>
		// Token: 0x06001A08 RID: 6664 RVA: 0x00059490 File Offset: 0x00057690
		internal static string ODataJsonLightPropertyAndValueDeserializer_ComplexValueWithPropertyTypeAnnotation(object p0)
		{
			return TextRes.GetString("ODataJsonLightPropertyAndValueDeserializer_ComplexValueWithPropertyTypeAnnotation", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The 'odata.type' instance annotation in a complex object is not the first property of the object. In OData, the 'odata.type' instance annotation must be the first property of the complex object."
		/// </summary>
		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x06001A09 RID: 6665 RVA: 0x000594B3 File Offset: 0x000576B3
		internal static string ODataJsonLightPropertyAndValueDeserializer_ComplexTypeAnnotationNotFirst
		{
			get
			{
				return TextRes.GetString("ODataJsonLightPropertyAndValueDeserializer_ComplexTypeAnnotationNotFirst");
			}
		}

		/// <summary>
		/// A string like "The property '{0}' has a property annotation '{1}'. Primitive, complex, collection or open properties can only have an 'odata.type' property annotation."
		/// </summary>
		// Token: 0x06001A0A RID: 6666 RVA: 0x000594C0 File Offset: 0x000576C0
		internal static string ODataJsonLightPropertyAndValueDeserializer_UnexpectedDataPropertyAnnotation(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightPropertyAndValueDeserializer_UnexpectedDataPropertyAnnotation", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The property with name '{0}' was found after the data property with name '{1}'. If a type is specified for a data property, it must appear before the data property."
		/// </summary>
		// Token: 0x06001A0B RID: 6667 RVA: 0x000594E8 File Offset: 0x000576E8
		internal static string ODataJsonLightPropertyAndValueDeserializer_TypePropertyAfterValueProperty(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightPropertyAndValueDeserializer_TypePropertyAfterValueProperty", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "An '{0}' annotation was read inside a JSON object representing a primitive value; type annotations for primitive values have to be property annotations of the owning property."
		/// </summary>
		// Token: 0x06001A0C RID: 6668 RVA: 0x00059510 File Offset: 0x00057710
		internal static string ODataJsonLightPropertyAndValueDeserializer_ODataTypeAnnotationInPrimitiveValue(object p0)
		{
			return TextRes.GetString("ODataJsonLightPropertyAndValueDeserializer_ODataTypeAnnotationInPrimitiveValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A top-level property with an invalid primitive null value was found. In OData, top-level properties with null value have to be serialized as JSON object with an '{0}' annotation that has the value '{1}'."
		/// </summary>
		// Token: 0x06001A0D RID: 6669 RVA: 0x00059534 File Offset: 0x00057734
		internal static string ODataJsonLightPropertyAndValueDeserializer_TopLevelPropertyWithPrimitiveNullValue(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightPropertyAndValueDeserializer_TopLevelPropertyWithPrimitiveNullValue", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Encountered a metadata reference property '{0}' in a scope other than an entry. In OData, a property name with a '#' character indicates a reference into the metadata and is only supported for describing operations bound to an entry."
		/// </summary>
		// Token: 0x06001A0E RID: 6670 RVA: 0x0005955C File Offset: 0x0005775C
		internal static string ODataJsonLightPropertyAndValueDeserializer_UnexpectedMetadataReferenceProperty(object p0)
		{
			return TextRes.GetString("ODataJsonLightPropertyAndValueDeserializer_UnexpectedMetadataReferenceProperty", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The property with name '{0}' was found in a null payload. In OData, no properties or OData annotations can appear in a null payload."
		/// </summary>
		// Token: 0x06001A0F RID: 6671 RVA: 0x00059580 File Offset: 0x00057780
		internal static string ODataJsonLightPropertyAndValueDeserializer_NoPropertyAndAnnotationAllowedInNullPayload(object p0)
		{
			return TextRes.GetString("ODataJsonLightPropertyAndValueDeserializer_NoPropertyAndAnnotationAllowedInNullPayload", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The metadata URI '{0}' references the null value; however the payload is not a null value payload."
		/// </summary>
		// Token: 0x06001A10 RID: 6672 RVA: 0x000595A4 File Offset: 0x000577A4
		internal static string ODataJsonLightPropertyAndValueDeserializer_EdmNullInMetadataUriWithoutNullValueInPayload(object p0)
		{
			return TextRes.GetString("ODataJsonLightPropertyAndValueDeserializer_EdmNullInMetadataUriWithoutNullValueInPayload", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The value specified for the spatial property was not valid. You must specify a valid spatial value."
		/// </summary>
		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x06001A11 RID: 6673 RVA: 0x000595C7 File Offset: 0x000577C7
		internal static string ODataJsonReaderCoreUtils_CannotReadSpatialPropertyValue
		{
			get
			{
				return TextRes.GetString("ODataJsonReaderCoreUtils_CannotReadSpatialPropertyValue");
			}
		}

		/// <summary>
		/// A string like "The '{0}' instance or property annotation has a null value. In OData, the '{0}' instance or property annotation must have a non-null string value."
		/// </summary>
		// Token: 0x06001A12 RID: 6674 RVA: 0x000595D4 File Offset: 0x000577D4
		internal static string ODataJsonLightReaderUtils_AnnotationWithNullValue(object p0)
		{
			return TextRes.GetString("ODataJsonLightReaderUtils_AnnotationWithNullValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An '{0}' annotation was found with an invalid value. In OData, the only valid value for the '{0}' annotation is '{1}'."
		/// </summary>
		// Token: 0x06001A13 RID: 6675 RVA: 0x000595F8 File Offset: 0x000577F8
		internal static string ODataJsonLightReaderUtils_InvalidValueForODataNullAnnotation(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightReaderUtils_InvalidValueForODataNullAnnotation", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The InstanceAnnotations collection has more than one instance annotations with the name '{0}'. All instance annotation names must be unique within the collection."
		/// </summary>
		// Token: 0x06001A14 RID: 6676 RVA: 0x00059620 File Offset: 0x00057820
		internal static string JsonLightInstanceAnnotationWriter_DuplicateAnnotationNameInCollection(object p0)
		{
			return TextRes.GetString("JsonLightInstanceAnnotationWriter_DuplicateAnnotationNameInCollection", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The metadata URI '{0}' was found in a service document payload. Metadata URIs for service documents must not have a fragment."
		/// </summary>
		// Token: 0x06001A15 RID: 6677 RVA: 0x00059644 File Offset: 0x00057844
		internal static string ODataJsonLightMetadataUriParser_ServiceDocumentUriMustNotHaveFragment(object p0)
		{
			return TextRes.GetString("ODataJsonLightMetadataUriParser_ServiceDocumentUriMustNotHaveFragment", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A null metadata URI was found in the payload. Metadata URIs must not be null."
		/// </summary>
		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x06001A16 RID: 6678 RVA: 0x00059667 File Offset: 0x00057867
		internal static string ODataJsonLightMetadataUriParser_NullMetadataDocumentUri
		{
			get
			{
				return TextRes.GetString("ODataJsonLightMetadataUriParser_NullMetadataDocumentUri");
			}
		}

		/// <summary>
		/// A string like "The metadata URI '{0}' is not valid for the expected payload kind '{1}'."
		/// </summary>
		// Token: 0x06001A17 RID: 6679 RVA: 0x00059674 File Offset: 0x00057874
		internal static string ODataJsonLightMetadataUriParser_MetadataUriDoesNotMatchExpectedPayloadKind(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightMetadataUriParser_MetadataUriDoesNotMatchExpectedPayloadKind", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The metadata URI '{0}' references the entity set or type '{1}'. However, no entity set or type with name '{1}' is declared in the metadata."
		/// </summary>
		// Token: 0x06001A18 RID: 6680 RVA: 0x0005969C File Offset: 0x0005789C
		internal static string ODataJsonLightMetadataUriParser_InvalidEntitySetNameOrTypeName(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightMetadataUriParser_InvalidEntitySetNameOrTypeName", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The metadata URI '{0}' references the property '{1}' on type '{2}'. However, type '{2}' does not declare a property with name '{1}' and is not an open type. "
		/// </summary>
		// Token: 0x06001A19 RID: 6681 RVA: 0x000596C4 File Offset: 0x000578C4
		internal static string ODataJsonLightMetadataUriParser_InvalidPropertyName(object p0, object p1, object p2)
		{
			return TextRes.GetString("ODataJsonLightMetadataUriParser_InvalidPropertyName", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "The metadata URI '{0}' ends with the suffix '{1}'. However, a metadata URI containing an entity set and type cast must either have no suffix or end in '{2}'."
		/// </summary>
		// Token: 0x06001A1A RID: 6682 RVA: 0x000596F0 File Offset: 0x000578F0
		internal static string ODataJsonLightMetadataUriParser_InvalidEntityWithTypeCastUriSuffix(object p0, object p1, object p2)
		{
			return TextRes.GetString("ODataJsonLightMetadataUriParser_InvalidEntityWithTypeCastUriSuffix", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "The metadata URI '{0}' includes a type cast to entity type '{1}'. However, no entity type '{1}' is declared in the metadata."
		/// </summary>
		// Token: 0x06001A1B RID: 6683 RVA: 0x0005971C File Offset: 0x0005791C
		internal static string ODataJsonLightMetadataUriParser_InvalidEntityTypeInTypeCast(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightMetadataUriParser_InvalidEntityTypeInTypeCast", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The metadata URI '{0}' includes a type cast to entity type '{1}'. However, the entity type '{1}' is not a subtype of the entity type '{2}' which is the base type of the entity set with name '{3}'."
		/// </summary>
		// Token: 0x06001A1C RID: 6684 RVA: 0x00059744 File Offset: 0x00057944
		internal static string ODataJsonLightMetadataUriParser_IncompatibleEntityTypeInTypeCast(object p0, object p1, object p2, object p3)
		{
			return TextRes.GetString("ODataJsonLightMetadataUriParser_IncompatibleEntityTypeInTypeCast", new object[] { p0, p1, p2, p3 });
		}

		/// <summary>
		/// A string like "The metadata URI '{0}' ends with the suffix '{1}'. However, a metadata URI for an entity reference link containing a collection navigation property must end in '{2}'."
		/// </summary>
		// Token: 0x06001A1D RID: 6685 RVA: 0x00059774 File Offset: 0x00057974
		internal static string ODataJsonLightMetadataUriParser_InvalidEntityReferenceLinkUriSuffix(object p0, object p1, object p2)
		{
			return TextRes.GetString("ODataJsonLightMetadataUriParser_InvalidEntityReferenceLinkUriSuffix", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "The metadata URI '{0}' references the property with name '{1}'. However, a metadata URI for an entity reference link must reference a navigation property which '{1}' is not."
		/// </summary>
		// Token: 0x06001A1E RID: 6686 RVA: 0x000597A0 File Offset: 0x000579A0
		internal static string ODataJsonLightMetadataUriParser_InvalidPropertyForEntityReferenceLinkUri(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightMetadataUriParser_InvalidPropertyForEntityReferenceLinkUri", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The metadata URI '{0}' references the singleton navigation property with name '{1}'. However, when a metadata URI for an entity reference link ends in '{2}' it must reference a collection navigation property."
		/// </summary>
		// Token: 0x06001A1F RID: 6687 RVA: 0x000597C8 File Offset: 0x000579C8
		internal static string ODataJsonLightMetadataUriParser_InvalidSingletonNavPropertyForEntityReferenceLinkUri(object p0, object p1, object p2)
		{
			return TextRes.GetString("ODataJsonLightMetadataUriParser_InvalidSingletonNavPropertyForEntityReferenceLinkUri", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "The metadata URI '{0}' has a fragment with '{1}' parts. However, valid metadata URIs must have at most '{2}' parts."
		/// </summary>
		// Token: 0x06001A20 RID: 6688 RVA: 0x000597F4 File Offset: 0x000579F4
		internal static string ODataJsonLightMetadataUriParser_FragmentWithInvalidNumberOfParts(object p0, object p1, object p2)
		{
			return TextRes.GetString("ODataJsonLightMetadataUriParser_FragmentWithInvalidNumberOfParts", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "The metadata URI '{0}' references the entity set or function import '{1}'. However, no entity set or function import with name '{1}' is declared in the metadata."
		/// </summary>
		// Token: 0x06001A21 RID: 6689 RVA: 0x00059820 File Offset: 0x00057A20
		internal static string ODataJsonLightMetadataUriParser_InvalidEntitySetOrFunctionImportName(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightMetadataUriParser_InvalidEntitySetOrFunctionImportName", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "A '$select' query option was found for the payload kind '{0}'. In OData, a '$select' query option is only supported for payload kinds 'Entry' and 'Feed'."
		/// </summary>
		// Token: 0x06001A22 RID: 6690 RVA: 0x00059848 File Offset: 0x00057A48
		internal static string ODataJsonLightMetadataUriParser_InvalidPayloadKindWithSelectQueryOption(object p0)
		{
			return TextRes.GetString("ODataJsonLightMetadataUriParser_InvalidPayloadKindWithSelectQueryOption", new object[] { p0 });
		}

		/// <summary>
		/// A string like "No model was specified for the ODataMessageReader. A message reader requires a model for JSON Light payload to be specified in the ODataMessageReader constructor."
		/// </summary>
		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06001A23 RID: 6691 RVA: 0x0005986B File Offset: 0x00057A6B
		internal static string ODataJsonLightMetadataUriParser_NoModel
		{
			get
			{
				return TextRes.GetString("ODataJsonLightMetadataUriParser_NoModel");
			}
		}

		/// <summary>
		/// A string like "The IODataJsonLightModelResolver or IODataJsonLightModelResolverAsync returned a null or a core model. The model resolver must return a valid user model."
		/// </summary>
		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06001A24 RID: 6692 RVA: 0x00059877 File Offset: 0x00057A77
		internal static string ODataJsonLightMetadataUriParser_ModelResolverReturnedNull
		{
			get
			{
				return TextRes.GetString("ODataJsonLightMetadataUriParser_ModelResolverReturnedNull");
			}
		}

		/// <summary>
		/// A string like "The metadata URI '{0}' has $links in an invalid position. The Metadata URI must specify the entity set, optional type segment, $links, a navigation property."
		/// </summary>
		// Token: 0x06001A25 RID: 6693 RVA: 0x00059884 File Offset: 0x00057A84
		internal static string ODataJsonLightMetadataUriParser_InvalidAssociationLink(object p0)
		{
			return TextRes.GetString("ODataJsonLightMetadataUriParser_InvalidAssociationLink", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The metadata URI '{0}' references the entity set '{1}'. However, no entity set name '{1}' is declared in the metadata."
		/// </summary>
		// Token: 0x06001A26 RID: 6694 RVA: 0x000598A8 File Offset: 0x00057AA8
		internal static string ODataJsonLightMetadataUriParser_InvalidEntitySetName(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightMetadataUriParser_InvalidEntitySetName", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The 'odata.type' instance annotation in an entry object is preceded by an invalid property. In OData, the 'odata.type' instance annotation must be either the first property in the JSON object or the second if the 'odata.metadata' instance annotation is present."
		/// </summary>
		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x06001A27 RID: 6695 RVA: 0x000598CF File Offset: 0x00057ACF
		internal static string ODataJsonLightEntryAndFeedDeserializer_EntryTypeAnnotationNotFirst
		{
			get
			{
				return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_EntryTypeAnnotationNotFirst");
			}
		}

		/// <summary>
		/// A string like "The '{0}' instance annotation in an entry object is preceded by a property or property annotation. In OData, the '{0}' instance annotation must be before any property or property annotation in an entry object."
		/// </summary>
		// Token: 0x06001A28 RID: 6696 RVA: 0x000598DC File Offset: 0x00057ADC
		internal static string ODataJsonLightEntryAndFeedDeserializer_EntryInstanceAnnotationPrecededByProperty(object p0)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_EntryInstanceAnnotationPrecededByProperty", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A node of type '{0}' was read from the JSON reader when trying to read the start of the content of a feed; however, a node of type 'StartArray' was expected."
		/// </summary>
		// Token: 0x06001A29 RID: 6697 RVA: 0x00059900 File Offset: 0x00057B00
		internal static string ODataJsonLightEntryAndFeedDeserializer_CannotReadFeedContentStart(object p0)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_CannotReadFeedContentStart", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Did not find the required '{0}' property for the expected feed."
		/// </summary>
		// Token: 0x06001A2A RID: 6698 RVA: 0x00059924 File Offset: 0x00057B24
		internal static string ODataJsonLightEntryAndFeedDeserializer_ExpectedFeedPropertyNotFound(object p0)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_ExpectedFeedPropertyNotFound", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A node of type '{0}' was read from the JSON reader when trying to read the entries of a feed; however, a node of type 'StartObject' or 'EndArray' was expected."
		/// </summary>
		// Token: 0x06001A2B RID: 6699 RVA: 0x00059948 File Offset: 0x00057B48
		internal static string ODataJsonLightEntryAndFeedDeserializer_InvalidNodeTypeForItemsInFeed(object p0)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_InvalidNodeTypeForItemsInFeed", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A property annotation for a property with name '{0}' was found when reading a top-level feed. No property annotations, only instance annotations are allowed when reading top-level feeds."
		/// </summary>
		// Token: 0x06001A2C RID: 6700 RVA: 0x0005996C File Offset: 0x00057B6C
		internal static string ODataJsonLightEntryAndFeedDeserializer_InvalidPropertyAnnotationInTopLevelFeed(object p0)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_InvalidPropertyAnnotationInTopLevelFeed", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A property with name '{0}' was found when reading a top-level feed. No properties other than the feed property with name '{1}' are allowed."
		/// </summary>
		// Token: 0x06001A2D RID: 6701 RVA: 0x00059990 File Offset: 0x00057B90
		internal static string ODataJsonLightEntryAndFeedDeserializer_InvalidPropertyInTopLevelFeed(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_InvalidPropertyInTopLevelFeed", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "A property annotation was found for a top-level feed; however, top-level feeds only support instance annotations."
		/// </summary>
		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x06001A2E RID: 6702 RVA: 0x000599B7 File Offset: 0x00057BB7
		internal static string ODataJsonLightEntryAndFeedDeserializer_FeedPropertyAnnotationForTopLevelFeed
		{
			get
			{
				return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_FeedPropertyAnnotationForTopLevelFeed");
			}
		}

		/// <summary>
		/// A string like "A property '{0}' which only has property annotations in the payload but no property value is declared to be of type '{1}'. In OData, only navigation properties and named streams can be represented as properties without values."
		/// </summary>
		// Token: 0x06001A2F RID: 6703 RVA: 0x000599C4 File Offset: 0x00057BC4
		internal static string ODataJsonLightEntryAndFeedDeserializer_PropertyWithoutValueWithWrongType(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_PropertyWithoutValueWithWrongType", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "A property '{0}' which only has property annotations in the payload but no property value is an open property. In OData, open property must be represented as a property with value."
		/// </summary>
		// Token: 0x06001A30 RID: 6704 RVA: 0x000599EC File Offset: 0x00057BEC
		internal static string ODataJsonLightEntryAndFeedDeserializer_OpenPropertyWithoutValue(object p0)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_OpenPropertyWithoutValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A stream property was found in a JSON Light request payload. Stream properties are only supported in responses."
		/// </summary>
		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06001A31 RID: 6705 RVA: 0x00059A0F File Offset: 0x00057C0F
		internal static string ODataJsonLightEntryAndFeedDeserializer_StreamPropertyInRequest
		{
			get
			{
				return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_StreamPropertyInRequest");
			}
		}

		/// <summary>
		/// A string like "The stream property '{0}' has a property annotation '{1}'. Stream property can only have the 'odata.mediaEditLink', 'odata.mediaReadLink', 'odata.mediaETag' and 'odata.mediaContentType' property annotations."
		/// </summary>
		// Token: 0x06001A32 RID: 6706 RVA: 0x00059A1C File Offset: 0x00057C1C
		internal static string ODataJsonLightEntryAndFeedDeserializer_UnexpectedStreamPropertyAnnotation(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_UnexpectedStreamPropertyAnnotation", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "A stream property '{0}' has a value in the payload. In OData, stream property must not have a value, it must only use property annotations."
		/// </summary>
		// Token: 0x06001A33 RID: 6707 RVA: 0x00059A44 File Offset: 0x00057C44
		internal static string ODataJsonLightEntryAndFeedDeserializer_StreamPropertyWithValue(object p0)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_StreamPropertyWithValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The navigation property '{0}' has a property annotation '{1}'. Deferred navigation links can only have the 'odata.navigationLinkUrl' and 'odata.associationLinkUrl' property annotations."
		/// </summary>
		// Token: 0x06001A34 RID: 6708 RVA: 0x00059A68 File Offset: 0x00057C68
		internal static string ODataJsonLightEntryAndFeedDeserializer_UnexpectedDeferredLinkPropertyAnnotation(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_UnexpectedDeferredLinkPropertyAnnotation", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "A node of type '{0}' was read from the JSON reader when trying to read the contents of a resource reference navigation link; however, a 'StartObject' node or 'PrimitiveValue' node with null value was expected."
		/// </summary>
		// Token: 0x06001A35 RID: 6709 RVA: 0x00059A90 File Offset: 0x00057C90
		internal static string ODataJsonLightEntryAndFeedDeserializer_CannotReadSingletonNavigationPropertyValue(object p0)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_CannotReadSingletonNavigationPropertyValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A node of type '{0}' was read from the JSON reader when trying to read the contents of an entity set reference navigation link; however, a 'StartArray' node was expected."
		/// </summary>
		// Token: 0x06001A36 RID: 6710 RVA: 0x00059AB4 File Offset: 0x00057CB4
		internal static string ODataJsonLightEntryAndFeedDeserializer_CannotReadCollectionNavigationPropertyValue(object p0)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_CannotReadCollectionNavigationPropertyValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A 'PrimitiveValue' node with non-null value was found when trying to read the value of a navigation property; however, a 'StartArray' node, a 'StartObject' node, or a 'PrimitiveValue' node with null value was expected."
		/// </summary>
		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x06001A37 RID: 6711 RVA: 0x00059AD7 File Offset: 0x00057CD7
		internal static string ODataJsonLightEntryAndFeedDeserializer_CannotReadNavigationPropertyValue
		{
			get
			{
				return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_CannotReadNavigationPropertyValue");
			}
		}

		/// <summary>
		/// A string like "The navigation property '{0}' has a property annotation '{1}'. Expanded entry navigation links can only have the 'odata.navigationLinkUrl' and 'odata.associationLinkUrl' property annotations."
		/// </summary>
		// Token: 0x06001A38 RID: 6712 RVA: 0x00059AE4 File Offset: 0x00057CE4
		internal static string ODataJsonLightEntryAndFeedDeserializer_UnexpectedExpandedSingletonNavigationLinkPropertyAnnotation(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_UnexpectedExpandedSingletonNavigationLinkPropertyAnnotation", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The navigation property '{0}' has a property annotation '{1}'. Expanded feed navigation links can only have the 'odata.navigationLinkUrl', 'odata.associationLinkUrl' and 'odata.nextLink' property annotations."
		/// </summary>
		// Token: 0x06001A39 RID: 6713 RVA: 0x00059B0C File Offset: 0x00057D0C
		internal static string ODataJsonLightEntryAndFeedDeserializer_UnexpectedExpandedCollectionNavigationLinkPropertyAnnotation(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_UnexpectedExpandedCollectionNavigationLinkPropertyAnnotation", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Multiple property annotations '{0}' were found when reading the expanded navigation link '{1}'. Only a single property annotation '{0}' can be specified for an expanded navigation link."
		/// </summary>
		// Token: 0x06001A3A RID: 6714 RVA: 0x00059B34 File Offset: 0x00057D34
		internal static string ODataJsonLightEntryAndFeedDeserializer_DuplicateExpandedFeedAnnotation(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_DuplicateExpandedFeedAnnotation", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "A property annotation '{0}' was found after the property '{1}' it is annotating. Only the 'odata.nextLink' property annotation can be used after the property it is annotating."
		/// </summary>
		// Token: 0x06001A3B RID: 6715 RVA: 0x00059B5C File Offset: 0x00057D5C
		internal static string ODataJsonLightEntryAndFeedDeserializer_UnexpectedPropertyAnnotationAfterExpandedFeed(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_UnexpectedPropertyAnnotationAfterExpandedFeed", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "An annotation group with a null or empty name was found for an entry. In OData, annotation groups must have a non-null, non-empty name that is unique across the whole payload."
		/// </summary>
		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x06001A3C RID: 6716 RVA: 0x00059B83 File Offset: 0x00057D83
		internal static string ODataJsonLightEntryAndFeedDeserializer_AnnotationGroupWithoutName
		{
			get
			{
				return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_AnnotationGroupWithoutName");
			}
		}

		/// <summary>
		/// A string like "An annotation group member with an empty name was found for the annotation group with name '{0}'. In OData, annotation group members must have a non-null, non-empty names."
		/// </summary>
		// Token: 0x06001A3D RID: 6717 RVA: 0x00059B90 File Offset: 0x00057D90
		internal static string ODataJsonLightEntryAndFeedDeserializer_AnnotationGroupMemberWithoutName(object p0)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_AnnotationGroupMemberWithoutName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An annotation group member with name '{0}' in annotation group '{1}' has an invalid value. In OData, annotation group member values must be strings; values of type '{2}' are not supported."
		/// </summary>
		// Token: 0x06001A3E RID: 6718 RVA: 0x00059BB4 File Offset: 0x00057DB4
		internal static string ODataJsonLightEntryAndFeedDeserializer_AnnotationGroupMemberWithInvalidValue(object p0, object p1, object p2)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_AnnotationGroupMemberWithInvalidValue", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "A JSON Light annotation group was detected when writing a request payload. In OData, JSON Light annotation groups are only supported in responses."
		/// </summary>
		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06001A3F RID: 6719 RVA: 0x00059BDF File Offset: 0x00057DDF
		internal static string ODataJsonLightEntryAndFeedDeserializer_AnnotationGroupInRequest
		{
			get
			{
				return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_AnnotationGroupInRequest");
			}
		}

		/// <summary>
		/// A string like "The navigation property '{0}' has a property annotation '{1}'. Navigation links in request payloads can only have the '{2}' property annotation."
		/// </summary>
		// Token: 0x06001A40 RID: 6720 RVA: 0x00059BEC File Offset: 0x00057DEC
		internal static string ODataJsonLightEntryAndFeedDeserializer_UnexpectedNavigationLinkInRequestPropertyAnnotation(object p0, object p1, object p2)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_UnexpectedNavigationLinkInRequestPropertyAnnotation", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "The resource reference navigation property '{0}' has a property annotation '{1}' with an array value. Resource reference navigation properties can only have a property annotation '{1}' with a string value."
		/// </summary>
		// Token: 0x06001A41 RID: 6721 RVA: 0x00059C18 File Offset: 0x00057E18
		internal static string ODataJsonLightEntryAndFeedDeserializer_ArrayValueForSingletonBindPropertyAnnotation(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_ArrayValueForSingletonBindPropertyAnnotation", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The resource set reference navigation property '{0}' has a property annotation '{1}' with a string value. Resource set reference navigation properties can only have a property annotation '{1}' with an array value."
		/// </summary>
		// Token: 0x06001A42 RID: 6722 RVA: 0x00059C40 File Offset: 0x00057E40
		internal static string ODataJsonLightEntryAndFeedDeserializer_StringValueForCollectionBindPropertyAnnotation(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_StringValueForCollectionBindPropertyAnnotation", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The value of '{0}' property annotation is an empty array. The '{0}' property annotation must have a non-empty array as its value."
		/// </summary>
		// Token: 0x06001A43 RID: 6723 RVA: 0x00059C68 File Offset: 0x00057E68
		internal static string ODataJsonLightEntryAndFeedDeserializer_EmptyBindArray(object p0)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_EmptyBindArray", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The navigation property '{0}' has no expanded value and no '{1}' property annotation. Navigation property in request without expanded value must have the '{1}' property annotation."
		/// </summary>
		// Token: 0x06001A44 RID: 6724 RVA: 0x00059C8C File Offset: 0x00057E8C
		internal static string ODataJsonLightEntryAndFeedDeserializer_NavigationPropertyWithoutValueAndEntityReferenceLink(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_NavigationPropertyWithoutValueAndEntityReferenceLink", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The resource reference navigation property '{0}' has both the '{1}' property annotation as well as a value. Resource reference navigation properties can have either '{1}' property annotations or values, but not both."
		/// </summary>
		// Token: 0x06001A45 RID: 6725 RVA: 0x00059CB4 File Offset: 0x00057EB4
		internal static string ODataJsonLightEntryAndFeedDeserializer_SingletonNavigationPropertyWithBindingAndValue(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_SingletonNavigationPropertyWithBindingAndValue", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "An undeclared property '{0}' which only has property annotations in the payload but no property value was found in the payload. In OData, only declared navigation properties and declared named streams can be represented as properties without values."
		/// </summary>
		// Token: 0x06001A46 RID: 6726 RVA: 0x00059CDC File Offset: 0x00057EDC
		internal static string ODataJsonLightEntryAndFeedDeserializer_PropertyWithoutValueWithUnknownType(object p0)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_PropertyWithoutValueWithUnknownType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Encountered the function import '{0}' which can not be resolved to an ODataAction or ODataFunction."
		/// </summary>
		// Token: 0x06001A47 RID: 6727 RVA: 0x00059D00 File Offset: 0x00057F00
		internal static string ODataJsonLightEntryAndFeedDeserializer_FunctionImportIsNotActionOrFunction(object p0)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_FunctionImportIsNotActionOrFunction", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Multiple '{0}' properties were found for an operation '{1}'. In OData, an operation can have at most one '{0}' property."
		/// </summary>
		// Token: 0x06001A48 RID: 6728 RVA: 0x00059D24 File Offset: 0x00057F24
		internal static string ODataJsonLightEntryAndFeedDeserializer_MultipleOptionalPropertiesInOperation(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_MultipleOptionalPropertiesInOperation", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Multiple 'target' properties were found for an operation '{0}'. In OData, an operation must have exactly one 'target' property."
		/// </summary>
		// Token: 0x06001A49 RID: 6729 RVA: 0x00059D4C File Offset: 0x00057F4C
		internal static string ODataJsonLightEntryAndFeedDeserializer_MultipleTargetPropertiesInOperation(object p0)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_MultipleTargetPropertiesInOperation", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Multiple target bindings encountered for the operation '{0}' but the 'target' property was not found in an operation value. To differentiate between multiple target bindings, each operation value must have exactly one 'target' property."
		/// </summary>
		// Token: 0x06001A4A RID: 6730 RVA: 0x00059D70 File Offset: 0x00057F70
		internal static string ODataJsonLightEntryAndFeedDeserializer_OperationMissingTargetProperty(object p0)
		{
			return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_OperationMissingTargetProperty", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A metadata reference property was found in a JSON Light request payload. Metadata reference properties are only supported in responses."
		/// </summary>
		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06001A4B RID: 6731 RVA: 0x00059D93 File Offset: 0x00057F93
		internal static string ODataJsonLightEntryAndFeedDeserializer_MetadataReferencePropertyInRequest
		{
			get
			{
				return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_MetadataReferencePropertyInRequest");
			}
		}

		/// <summary>
		/// A string like "An annotation group was found at an unexpected position in the payload. Annotation groups must be the first property of the object they are annotating and may not be nested."
		/// </summary>
		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06001A4C RID: 6732 RVA: 0x00059D9F File Offset: 0x00057F9F
		internal static string ODataJsonLightEntryAndFeedDeserializer_EncounteredAnnotationGroupInUnexpectedPosition
		{
			get
			{
				return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_EncounteredAnnotationGroupInUnexpectedPosition");
			}
		}

		/// <summary>
		/// A string like "Encountered an entry with a type defined in an annotation group and in the entry body. The type of an entry may only be specified once."
		/// </summary>
		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06001A4D RID: 6733 RVA: 0x00059DAB File Offset: 0x00057FAB
		internal static string ODataJsonLightEntryAndFeedDeserializer_EntryTypeAlreadySpecified
		{
			get
			{
				return TextRes.GetString("ODataJsonLightEntryAndFeedDeserializer_EntryTypeAlreadySpecified");
			}
		}

		/// <summary>
		/// A string like "The '{0}' property of the operation '{1}' cannot have a null value."
		/// </summary>
		// Token: 0x06001A4E RID: 6734 RVA: 0x00059DB8 File Offset: 0x00057FB8
		internal static string ODataJsonLightValidationUtils_OperationPropertyCannotBeNull(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightValidationUtils_OperationPropertyCannotBeNull", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Encountered a reference into metadata '{0}' which does not refer to the known metadata url '{1}'. Open metadata reference properties are not supported."
		/// </summary>
		// Token: 0x06001A4F RID: 6735 RVA: 0x00059DE0 File Offset: 0x00057FE0
		internal static string ODataJsonLightValidationUtils_OpenMetadataReferencePropertyNotSupported(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightValidationUtils_OpenMetadataReferencePropertyNotSupported", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "A relative URI value '{0}' was specified in the payload, but the {1} annotation is missing from the payload. The payload must only contain absolute URIs or the {1} annotation must be on the payload."
		/// </summary>
		// Token: 0x06001A50 RID: 6736 RVA: 0x00059E08 File Offset: 0x00058008
		internal static string ODataJsonLightDeserializer_RelativeUriUsedWithouODataMetadataAnnotation(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightDeserializer_RelativeUriUsedWithouODataMetadataAnnotation", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The {0} annotation is missing from the payload."
		/// </summary>
		// Token: 0x06001A51 RID: 6737 RVA: 0x00059E30 File Offset: 0x00058030
		internal static string ODataJsonLightEntryMetadataContext_MetadataAnnotationMustBeInPayload(object p0)
		{
			return TextRes.GetString("ODataJsonLightEntryMetadataContext_MetadataAnnotationMustBeInPayload", new object[] { p0 });
		}

		/// <summary>
		/// A string like "When trying to read the start of a collection, the expected collection property with name '{0}' was not found."
		/// </summary>
		// Token: 0x06001A52 RID: 6738 RVA: 0x00059E54 File Offset: 0x00058054
		internal static string ODataJsonLightCollectionDeserializer_ExpectedCollectionPropertyNotFound(object p0)
		{
			return TextRes.GetString("ODataJsonLightCollectionDeserializer_ExpectedCollectionPropertyNotFound", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A node of type '{0}' was read from the JSON reader when trying to read the items of a collection; however, a 'StartArray' node was expected."
		/// </summary>
		// Token: 0x06001A53 RID: 6739 RVA: 0x00059E78 File Offset: 0x00058078
		internal static string ODataJsonLightCollectionDeserializer_CannotReadCollectionContentStart(object p0)
		{
			return TextRes.GetString("ODataJsonLightCollectionDeserializer_CannotReadCollectionContentStart", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A property or annotation for a property with name '{0}' or an instance annotation with name '{0}' was found after reading the items of a top-level collection. No additional properties or annotations are allowed after the collection property."
		/// </summary>
		// Token: 0x06001A54 RID: 6740 RVA: 0x00059E9C File Offset: 0x0005809C
		internal static string ODataJsonLightCollectionDeserializer_CannotReadCollectionEnd(object p0)
		{
			return TextRes.GetString("ODataJsonLightCollectionDeserializer_CannotReadCollectionEnd", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An 'odata.type' annotation with value '{0}' was found for a top-level collection payload; however, top-level collections must specify a collection type."
		/// </summary>
		// Token: 0x06001A55 RID: 6741 RVA: 0x00059EC0 File Offset: 0x000580C0
		internal static string ODataJsonLightCollectionDeserializer_InvalidCollectionTypeName(object p0)
		{
			return TextRes.GetString("ODataJsonLightCollectionDeserializer_InvalidCollectionTypeName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A node of type '{0}' was read from the JSON reader when trying to read the start of an entity reference link. In JSON Light, entity reference links must be objects."
		/// </summary>
		// Token: 0x06001A56 RID: 6742 RVA: 0x00059EE4 File Offset: 0x000580E4
		internal static string ODataJsonLightEntityReferenceLinkDeserializer_EntityReferenceLinkMustBeObjectValue(object p0)
		{
			return TextRes.GetString("ODataJsonLightEntityReferenceLinkDeserializer_EntityReferenceLinkMustBeObjectValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A property annotation with name '{0}' was detected when reading an entity reference link; entity reference links do not support property annotations."
		/// </summary>
		// Token: 0x06001A57 RID: 6743 RVA: 0x00059F08 File Offset: 0x00058108
		internal static string ODataJsonLightEntityReferenceLinkDeserializer_PropertyAnnotationForEntityReferenceLink(object p0)
		{
			return TextRes.GetString("ODataJsonLightEntityReferenceLinkDeserializer_PropertyAnnotationForEntityReferenceLink", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An instance annotation with name '{0}' or a property annotation for the property with name '{0}' was found when reading an entity reference link. No OData property or instance annotations are allowed when reading entity reference links."
		/// </summary>
		// Token: 0x06001A58 RID: 6744 RVA: 0x00059F2C File Offset: 0x0005812C
		internal static string ODataJsonLightEntityReferenceLinkDeserializer_InvalidAnnotationInEntityReferenceLink(object p0)
		{
			return TextRes.GetString("ODataJsonLightEntityReferenceLinkDeserializer_InvalidAnnotationInEntityReferenceLink", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A property with name '{0}' was found when reading an entity reference link. No properties other than the entity reference link property with name '{1}' are allowed."
		/// </summary>
		// Token: 0x06001A59 RID: 6745 RVA: 0x00059F50 File Offset: 0x00058150
		internal static string ODataJsonLightEntityReferenceLinkDeserializer_InvalidPropertyInEntityReferenceLink(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightEntityReferenceLinkDeserializer_InvalidPropertyInEntityReferenceLink", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The required property '{0}' for an entity reference link was not found."
		/// </summary>
		// Token: 0x06001A5A RID: 6746 RVA: 0x00059F78 File Offset: 0x00058178
		internal static string ODataJsonLightEntityReferenceLinkDeserializer_MissingEntityReferenceLinkProperty(object p0)
		{
			return TextRes.GetString("ODataJsonLightEntityReferenceLinkDeserializer_MissingEntityReferenceLinkProperty", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Multiple '{0}' properties were found in an entity reference link object; however, a single '{0}' property was expected."
		/// </summary>
		// Token: 0x06001A5B RID: 6747 RVA: 0x00059F9C File Offset: 0x0005819C
		internal static string ODataJsonLightEntityReferenceLinkDeserializer_MultipleUriPropertiesInEntityReferenceLink(object p0)
		{
			return TextRes.GetString("ODataJsonLightEntityReferenceLinkDeserializer_MultipleUriPropertiesInEntityReferenceLink", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The '{0}' property of an entity reference link object cannot have a null value."
		/// </summary>
		// Token: 0x06001A5C RID: 6748 RVA: 0x00059FC0 File Offset: 0x000581C0
		internal static string ODataJsonLightEntityReferenceLinkDeserializer_EntityReferenceLinkUrlCannotBeNull(object p0)
		{
			return TextRes.GetString("ODataJsonLightEntityReferenceLinkDeserializer_EntityReferenceLinkUrlCannotBeNull", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A property annotation was found for entity reference links; however, entity reference links only support instance annotations."
		/// </summary>
		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x06001A5D RID: 6749 RVA: 0x00059FE3 File Offset: 0x000581E3
		internal static string ODataJsonLightEntityReferenceLinkDeserializer_PropertyAnnotationForEntityReferenceLinks
		{
			get
			{
				return TextRes.GetString("ODataJsonLightEntityReferenceLinkDeserializer_PropertyAnnotationForEntityReferenceLinks");
			}
		}

		/// <summary>
		/// A string like "A property with name '{0}' or a property annotation for a property with name '{0}' was found when trying to read a collection of entity reference links; however, a property with name '{1}' was expected."
		/// </summary>
		// Token: 0x06001A5E RID: 6750 RVA: 0x00059FF0 File Offset: 0x000581F0
		internal static string ODataJsonLightEntityReferenceLinkDeserializer_InvalidEntityReferenceLinksPropertyFound(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightEntityReferenceLinkDeserializer_InvalidEntityReferenceLinksPropertyFound", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "A property annotation for a property with name '{0}' was found when reading an entity reference links payload. No property annotations, only instance annotations are allowed when reading entity reference links."
		/// </summary>
		// Token: 0x06001A5F RID: 6751 RVA: 0x0005A018 File Offset: 0x00058218
		internal static string ODataJsonLightEntityReferenceLinkDeserializer_InvalidPropertyAnnotationInEntityReferenceLinks(object p0)
		{
			return TextRes.GetString("ODataJsonLightEntityReferenceLinkDeserializer_InvalidPropertyAnnotationInEntityReferenceLinks", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Did not find the required '{0}' property for an entity reference links payload."
		/// </summary>
		// Token: 0x06001A60 RID: 6752 RVA: 0x0005A03C File Offset: 0x0005823C
		internal static string ODataJsonLightEntityReferenceLinkDeserializer_ExpectedEntityReferenceLinksPropertyNotFound(object p0)
		{
			return TextRes.GetString("ODataJsonLightEntityReferenceLinkDeserializer_ExpectedEntityReferenceLinksPropertyNotFound", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The '{0}' property of an operation '{1}' in '{2}' cannot have a null value."
		/// </summary>
		// Token: 0x06001A61 RID: 6753 RVA: 0x0005A060 File Offset: 0x00058260
		internal static string ODataJsonOperationsDeserializerUtils_OperationPropertyCannotBeNull(object p0, object p1, object p2)
		{
			return TextRes.GetString("ODataJsonOperationsDeserializerUtils_OperationPropertyCannotBeNull", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "Found a node of type '{1}' when starting to read the '{0}' operations value, however a node of type 'StartObject' was expected. The '{0}' operations value must have an object value. "
		/// </summary>
		// Token: 0x06001A62 RID: 6754 RVA: 0x0005A08C File Offset: 0x0005828C
		internal static string ODataJsonOperationsDeserializerUtils_OperationsPropertyMustHaveObjectValue(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonOperationsDeserializerUtils_OperationsPropertyMustHaveObjectValue", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The '{0}' operations object can only have one property for each distinct metadata; however, a duplicate of metadata '{1}' was found."
		/// </summary>
		// Token: 0x06001A63 RID: 6755 RVA: 0x0005A0B4 File Offset: 0x000582B4
		internal static string ODataJsonOperationsDeserializerUtils_RepeatMetadataValue(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonOperationsDeserializerUtils_RepeatMetadataValue", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Found a node of type '{1}' when starting to read the value of the '{0}' property in '{2}'; however, a node of type 'StartArray' was expected. The value of each property in the '{2}' operations object must be an array value."
		/// </summary>
		// Token: 0x06001A64 RID: 6756 RVA: 0x0005A0DC File Offset: 0x000582DC
		internal static string ODataJsonOperationsDeserializerUtils_MetadataMustHaveArrayValue(object p0, object p1, object p2)
		{
			return TextRes.GetString("ODataJsonOperationsDeserializerUtils_MetadataMustHaveArrayValue", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "Found a node of type '{1}' when reading an item in the array value of the '{0}' property; however, a node of type 'StartObject' was expected. The items in the array value for the '{0}' property in the '{2}' operations object must be object values."
		/// </summary>
		// Token: 0x06001A65 RID: 6757 RVA: 0x0005A108 File Offset: 0x00058308
		internal static string ODataJsonOperationsDeserializerUtils_OperationMetadataArrayExpectedAnObject(object p0, object p1, object p2)
		{
			return TextRes.GetString("ODataJsonOperationsDeserializerUtils_OperationMetadataArrayExpectedAnObject", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "Multiple '{0}' properties were found for an operation '{1}' in '{2}'. In OData, an operation can have at most one '{0}' property."
		/// </summary>
		// Token: 0x06001A66 RID: 6758 RVA: 0x0005A134 File Offset: 0x00058334
		internal static string ODataJsonOperationsDeserializerUtils_MultipleOptionalPropertiesInOperation(object p0, object p1, object p2)
		{
			return TextRes.GetString("ODataJsonOperationsDeserializerUtils_MultipleOptionalPropertiesInOperation", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "Multiple 'target' properties were found for an operation '{0}' in '{1}'. In OData, an operation must have exactly one 'target' property."
		/// </summary>
		// Token: 0x06001A67 RID: 6759 RVA: 0x0005A160 File Offset: 0x00058360
		internal static string ODataJsonOperationsDeserializerUtils_MultipleTargetPropertiesInOperation(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonOperationsDeserializerUtils_MultipleTargetPropertiesInOperation", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The 'target' property was not found in an operation '{0}' in '{1}'. In OData, an operation must have exactly one 'target' property."
		/// </summary>
		// Token: 0x06001A68 RID: 6760 RVA: 0x0005A188 File Offset: 0x00058388
		internal static string ODataJsonOperationsDeserializerUtils_OperationMissingTargetProperty(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonOperationsDeserializerUtils_OperationMissingTargetProperty", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Multiple '{0}' properties were found in a service document. In OData, a service document must have exactly one '{0}' property."
		/// </summary>
		// Token: 0x06001A69 RID: 6761 RVA: 0x0005A1B0 File Offset: 0x000583B0
		internal static string ODataJsonLightServiceDocumentDeserializer_DuplicatePropertiesInServiceDocument(object p0)
		{
			return TextRes.GetString("ODataJsonLightServiceDocumentDeserializer_DuplicatePropertiesInServiceDocument", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Multiple '{0}' properties were found in a resource collection in a service document. In OData, a resource collection must have exactly one '{0}' property."
		/// </summary>
		// Token: 0x06001A6A RID: 6762 RVA: 0x0005A1D4 File Offset: 0x000583D4
		internal static string ODataJsonLightServiceDocumentDeserializer_DuplicatePropertiesInResourceCollection(object p0)
		{
			return TextRes.GetString("ODataJsonLightServiceDocumentDeserializer_DuplicatePropertiesInResourceCollection", new object[] { p0 });
		}

		/// <summary>
		/// A string like "No '{0}' property was found for a service document. In OData, a service document must have exactly one '{0}' property."
		/// </summary>
		// Token: 0x06001A6B RID: 6763 RVA: 0x0005A1F8 File Offset: 0x000583F8
		internal static string ODataJsonLightServiceDocumentDeserializer_MissingValuePropertyInServiceDocument(object p0)
		{
			return TextRes.GetString("ODataJsonLightServiceDocumentDeserializer_MissingValuePropertyInServiceDocument", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Encountered a resource collection without a '{0}' property. In service documents, resource collections must contain a '{0}' property."
		/// </summary>
		// Token: 0x06001A6C RID: 6764 RVA: 0x0005A21C File Offset: 0x0005841C
		internal static string ODataJsonLightServiceDocumentDeserializer_MissingRequiredPropertyInResourceCollection(object p0)
		{
			return TextRes.GetString("ODataJsonLightServiceDocumentDeserializer_MissingRequiredPropertyInResourceCollection", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An unrecognized property annotation '{0}' was found in a '{1}' object in a service document. OData property annotations are not allowed in workspaces."
		/// </summary>
		// Token: 0x06001A6D RID: 6765 RVA: 0x0005A240 File Offset: 0x00058440
		internal static string ODataJsonLightServiceDocumentDeserializer_PropertyAnnotationInServiceDocument(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightServiceDocumentDeserializer_PropertyAnnotationInServiceDocument", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "An unrecognized instance annotation '{0}' was found in a '{1}' object in a service document. OData instance annotations are not allowed in workspaces."
		/// </summary>
		// Token: 0x06001A6E RID: 6766 RVA: 0x0005A268 File Offset: 0x00058468
		internal static string ODataJsonLightServiceDocumentDeserializer_InstanceAnnotationInServiceDocument(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightServiceDocumentDeserializer_InstanceAnnotationInServiceDocument", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "An unrecognized property annotation '{0}' was found in a resource collection in a service document. OData property annotations are not allowed in resource collections."
		/// </summary>
		// Token: 0x06001A6F RID: 6767 RVA: 0x0005A290 File Offset: 0x00058490
		internal static string ODataJsonLightServiceDocumentDeserializer_PropertyAnnotationInResourceCollection(object p0)
		{
			return TextRes.GetString("ODataJsonLightServiceDocumentDeserializer_PropertyAnnotationInResourceCollection", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An unrecognized instance annotation '{0}' was found in a resource collection in a service document. OData instance annotations are not allowed in resource collections."
		/// </summary>
		// Token: 0x06001A70 RID: 6768 RVA: 0x0005A2B4 File Offset: 0x000584B4
		internal static string ODataJsonLightServiceDocumentDeserializer_InstanceAnnotationInResourceCollection(object p0)
		{
			return TextRes.GetString("ODataJsonLightServiceDocumentDeserializer_InstanceAnnotationInResourceCollection", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Encountered unexpected property '{0}' in a resource collection. In service documents, resource collections may only have '{1}' and '{2}' properties."
		/// </summary>
		// Token: 0x06001A71 RID: 6769 RVA: 0x0005A2D8 File Offset: 0x000584D8
		internal static string ODataJsonLightServiceDocumentDeserializer_UnexpectedPropertyInResourceCollection(object p0, object p1, object p2)
		{
			return TextRes.GetString("ODataJsonLightServiceDocumentDeserializer_UnexpectedPropertyInResourceCollection", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "Encountered unexpected property '{0}' in a service document. The top level object of a service document may only have a '{1}' property."
		/// </summary>
		// Token: 0x06001A72 RID: 6770 RVA: 0x0005A304 File Offset: 0x00058504
		internal static string ODataJsonLightServiceDocumentDeserializer_UnexpectedPropertyInServiceDocument(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightServiceDocumentDeserializer_UnexpectedPropertyInServiceDocument", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Encountered a property annotation for the property '{0}' which wasn't immediately followed by the property. Property annotations must occur directly before the property being annotated."
		/// </summary>
		// Token: 0x06001A73 RID: 6771 RVA: 0x0005A32C File Offset: 0x0005852C
		internal static string ODataJsonLightServiceDocumentDeserializer_PropertyAnnotationWithoutProperty(object p0)
		{
			return TextRes.GetString("ODataJsonLightServiceDocumentDeserializer_PropertyAnnotationWithoutProperty", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An OData property annotation was found for a parameter payload; however, parameter payloads do not support OData property annotations."
		/// </summary>
		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x06001A74 RID: 6772 RVA: 0x0005A34F File Offset: 0x0005854F
		internal static string ODataJsonLightParameterDeserializer_PropertyAnnotationForParameters
		{
			get
			{
				return TextRes.GetString("ODataJsonLightParameterDeserializer_PropertyAnnotationForParameters");
			}
		}

		/// <summary>
		/// A string like "One or more property annotations for property '{0}' were found in a parameter payload without the property to annotate. Parameter payloads must not contain property annotations for properties that are not in the payload."
		/// </summary>
		// Token: 0x06001A75 RID: 6773 RVA: 0x0005A35C File Offset: 0x0005855C
		internal static string ODataJsonLightParameterDeserializer_PropertyAnnotationWithoutPropertyForParameters(object p0)
		{
			return TextRes.GetString("ODataJsonLightParameterDeserializer_PropertyAnnotationWithoutPropertyForParameters", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The parameter '{0}' is of the '{1}' primitive type, which is not supported in JSON Light."
		/// </summary>
		// Token: 0x06001A76 RID: 6774 RVA: 0x0005A380 File Offset: 0x00058580
		internal static string ODataJsonLightParameterDeserializer_UnsupportedPrimitiveParameterType(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightParameterDeserializer_UnsupportedPrimitiveParameterType", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "When trying to read a null collection parameter value in JSON Light, a node of type '{0}' with the value '{1}' was read from the JSON reader; however, a primitive 'null' value was expected."
		/// </summary>
		// Token: 0x06001A77 RID: 6775 RVA: 0x0005A3A8 File Offset: 0x000585A8
		internal static string ODataJsonLightParameterDeserializer_NullCollectionExpected(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightParameterDeserializer_NullCollectionExpected", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The parameter '{0}' is of an unsupported type kind '{1}'. Only primitive, complex, primitive collection and complex collection types are supported."
		/// </summary>
		// Token: 0x06001A78 RID: 6776 RVA: 0x0005A3D0 File Offset: 0x000585D0
		internal static string ODataJsonLightParameterDeserializer_UnsupportedParameterTypeKind(object p0, object p1)
		{
			return TextRes.GetString("ODataJsonLightParameterDeserializer_UnsupportedParameterTypeKind", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "When parsing a select clause a '*' segment was found before last segment of a property path. In OData, a '*' segment can only appear as last segment of a property path."
		/// </summary>
		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x06001A79 RID: 6777 RVA: 0x0005A3F7 File Offset: 0x000585F7
		internal static string SelectedPropertiesNode_StarSegmentNotLastSegment
		{
			get
			{
				return TextRes.GetString("SelectedPropertiesNode_StarSegmentNotLastSegment");
			}
		}

		/// <summary>
		/// A string like "When parsing a select clause a '*' segment was found immediately after a type segment in a property path. In OData, a '*' segment cannot appear following a type segment."
		/// </summary>
		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x06001A7A RID: 6778 RVA: 0x0005A403 File Offset: 0x00058603
		internal static string SelectedPropertiesNode_StarSegmentAfterTypeSegment
		{
			get
			{
				return TextRes.GetString("SelectedPropertiesNode_StarSegmentAfterTypeSegment");
			}
		}

		/// <summary>
		/// A string like "An OData property annotation '{0}' was found in an error payload; however, error payloads do not support OData property annotations."
		/// </summary>
		// Token: 0x06001A7B RID: 6779 RVA: 0x0005A410 File Offset: 0x00058610
		internal static string ODataJsonLightErrorDeserializer_PropertyAnnotationNotAllowedInErrorPayload(object p0)
		{
			return TextRes.GetString("ODataJsonLightErrorDeserializer_PropertyAnnotationNotAllowedInErrorPayload", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An OData instance annotation '{0}' was found in an error payload; however, error payloads do not support OData instance annotations."
		/// </summary>
		// Token: 0x06001A7C RID: 6780 RVA: 0x0005A434 File Offset: 0x00058634
		internal static string ODataJsonLightErrorDeserializer_InstanceAnnotationNotAllowedInErrorPayload(object p0)
		{
			return TextRes.GetString("ODataJsonLightErrorDeserializer_InstanceAnnotationNotAllowedInErrorPayload", new object[] { p0 });
		}

		/// <summary>
		/// A string like "One or more property annotations for property '{0}' were found in an error payload without the property to annotate. Error payloads must not contain property annotations for properties that are not in the payload."
		/// </summary>
		// Token: 0x06001A7D RID: 6781 RVA: 0x0005A458 File Offset: 0x00058658
		internal static string ODataJsonLightErrorDeserializer_PropertyAnnotationWithoutPropertyForError(object p0)
		{
			return TextRes.GetString("ODataJsonLightErrorDeserializer_PropertyAnnotationWithoutPropertyForError", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A property with name '{0}' was found in the error value of a top-level error. In OData, a top-level error value can only have properties with name 'code', 'message', or 'innererror', or custom instance annotations."
		/// </summary>
		// Token: 0x06001A7E RID: 6782 RVA: 0x0005A47C File Offset: 0x0005867C
		internal static string ODataJsonLightErrorDeserializer_TopLevelErrorValueWithInvalidProperty(object p0)
		{
			return TextRes.GetString("ODataJsonLightErrorDeserializer_TopLevelErrorValueWithInvalidProperty", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The entity type '{0}' has no key properties. Entity types must define at least one key property."
		/// </summary>
		// Token: 0x06001A7F RID: 6783 RVA: 0x0005A4A0 File Offset: 0x000586A0
		internal static string ODataConventionalUriBuilder_EntityTypeWithNoKeyProperties(object p0)
		{
			return TextRes.GetString("ODataConventionalUriBuilder_EntityTypeWithNoKeyProperties", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The key property '{0}' on type '{1}' has a null value. Key properties must not have null values."
		/// </summary>
		// Token: 0x06001A80 RID: 6784 RVA: 0x0005A4C4 File Offset: 0x000586C4
		internal static string ODataConventionalUriBuilder_NullKeyValue(object p0, object p1)
		{
			return TextRes.GetString("ODataConventionalUriBuilder_NullKeyValue", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "An ODataEntry of type '{0}' is found without key properties. When writing without a user model, each entry must contain at least one property whose 'ODataProperty.SerializationInfo.PropertyKind' set to 'ODataPropertyKind.Key'. When writing with a user model, the entity type '{0}' defined in the model must define at least one key property."
		/// </summary>
		// Token: 0x06001A81 RID: 6785 RVA: 0x0005A4EC File Offset: 0x000586EC
		internal static string ODataEntryMetadataContext_EntityTypeWithNoKeyProperties(object p0)
		{
			return TextRes.GetString("ODataEntryMetadataContext_EntityTypeWithNoKeyProperties", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The key property '{0}' on type '{1}' has a null value. Key properties must not have null values."
		/// </summary>
		// Token: 0x06001A82 RID: 6786 RVA: 0x0005A510 File Offset: 0x00058710
		internal static string ODataEntryMetadataContext_NullKeyValue(object p0, object p1)
		{
			return TextRes.GetString("ODataEntryMetadataContext_NullKeyValue", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The property '{0}' on type '{1}' is a non-primitive value. All key and etag properties must be of primitive types."
		/// </summary>
		// Token: 0x06001A83 RID: 6787 RVA: 0x0005A538 File Offset: 0x00058738
		internal static string ODataEntryMetadataContext_KeyOrETagValuesMustBePrimitiveValues(object p0, object p1)
		{
			return TextRes.GetString("ODataEntryMetadataContext_KeyOrETagValuesMustBePrimitiveValues", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The primitive property '{0}' on type '{1}' has a value which is not a primitive value."
		/// </summary>
		// Token: 0x06001A84 RID: 6788 RVA: 0x0005A560 File Offset: 0x00058760
		internal static string EdmValueUtils_NonPrimitiveValue(object p0, object p1)
		{
			return TextRes.GetString("EdmValueUtils_NonPrimitiveValue", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The entity instance value of type '{0}' doesn't have a value for property '{1}'. To compute an entity's metadata, its key and concurrency-token property values must be provided."
		/// </summary>
		// Token: 0x06001A85 RID: 6789 RVA: 0x0005A588 File Offset: 0x00058788
		internal static string EdmValueUtils_PropertyDoesntExist(object p0, object p1)
		{
			return TextRes.GetString("EdmValueUtils_PropertyDoesntExist", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Encountered an annotation group declaration for which there was no 'name' property. All annotation group declarations must specify a non-empty name in the 'name' property."
		/// </summary>
		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x06001A86 RID: 6790 RVA: 0x0005A5AF File Offset: 0x000587AF
		internal static string JsonLightAnnotationGroupDeserializer_AnnotationGroupDeclarationWithoutName
		{
			get
			{
				return TextRes.GetString("JsonLightAnnotationGroupDeserializer_AnnotationGroupDeclarationWithoutName");
			}
		}

		/// <summary>
		/// A string like "Encountered an annotation group containing a property '{0}' which is not a valid annotation name."
		/// </summary>
		// Token: 0x06001A87 RID: 6791 RVA: 0x0005A5BC File Offset: 0x000587BC
		internal static string JsonLightAnnotationGroupDeserializer_InvalidAnnotationFoundInsideAnnotationGroup(object p0)
		{
			return TextRes.GetString("JsonLightAnnotationGroupDeserializer_InvalidAnnotationFoundInsideAnnotationGroup", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Encountered an annotation group named '{0}' containing a property '{1}' which is not a valid annotation name."
		/// </summary>
		// Token: 0x06001A88 RID: 6792 RVA: 0x0005A5E0 File Offset: 0x000587E0
		internal static string JsonLightAnnotationGroupDeserializer_InvalidAnnotationFoundInsideNamedAnnotationGroup(object p0, object p1)
		{
			return TextRes.GetString("JsonLightAnnotationGroupDeserializer_InvalidAnnotationFoundInsideNamedAnnotationGroup", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Encountered multiple 'name' properties within a single annotation group declaration. An annotation group must contain exactly one 'name' property."
		/// </summary>
		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x06001A89 RID: 6793 RVA: 0x0005A607 File Offset: 0x00058807
		internal static string JsonLightAnnotationGroupDeserializer_EncounteredMultipleNameProperties
		{
			get
			{
				return TextRes.GetString("JsonLightAnnotationGroupDeserializer_EncounteredMultipleNameProperties");
			}
		}

		/// <summary>
		/// A string like "Encountered a reference to an annotation group named '{0}', but no annotation group with that name has been defined at this point in the payload."
		/// </summary>
		// Token: 0x06001A8A RID: 6794 RVA: 0x0005A614 File Offset: 0x00058814
		internal static string JsonLightAnnotationGroupDeserializer_UndefinedAnnotationGroupReference(object p0)
		{
			return TextRes.GetString("JsonLightAnnotationGroupDeserializer_UndefinedAnnotationGroupReference", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Encountered multiple annotation group named '{0}'. Annotation group names must be unique within a payload."
		/// </summary>
		// Token: 0x06001A8B RID: 6795 RVA: 0x0005A638 File Offset: 0x00058838
		internal static string JsonLightAnnotationGroupDeserializer_MultipleAnnotationGroupsWithSameName(object p0)
		{
			return TextRes.GetString("JsonLightAnnotationGroupDeserializer_MultipleAnnotationGroupsWithSameName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Cannot create an ODataPrimitiveValue from null; use ODataNullValue instead."
		/// </summary>
		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x06001A8C RID: 6796 RVA: 0x0005A65B File Offset: 0x0005885B
		internal static string ODataPrimitiveValue_CannotCreateODataPrimitiveValueFromNull
		{
			get
			{
				return TextRes.GetString("ODataPrimitiveValue_CannotCreateODataPrimitiveValueFromNull");
			}
		}

		/// <summary>
		/// A string like "An ODataPrimitiveValue was instantiated with a value of type '{0}'. ODataPrimitiveValue can only wrap values which can be represented as primitive EDM types."
		/// </summary>
		// Token: 0x06001A8D RID: 6797 RVA: 0x0005A668 File Offset: 0x00058868
		internal static string ODataPrimitiveValue_CannotCreateODataPrimitiveValueFromUnsupportedValueType(object p0)
		{
			return TextRes.GetString("ODataPrimitiveValue_CannotCreateODataPrimitiveValueFromUnsupportedValueType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An InstanceAnnotationCollection was set on an object other than ODataError. Currently, instance annotations are only supported on ODataError."
		/// </summary>
		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x06001A8E RID: 6798 RVA: 0x0005A68B File Offset: 0x0005888B
		internal static string ODataAnnotatable_InstanceAnnotationsOnlyOnODataError
		{
			get
			{
				return TextRes.GetString("ODataAnnotatable_InstanceAnnotationsOnlyOnODataError");
			}
		}

		/// <summary>
		/// A string like "'{0}' is an invalid instance annotation name. An instance annotation name must contain a period that is not at the start or end of the name."
		/// </summary>
		// Token: 0x06001A8F RID: 6799 RVA: 0x0005A698 File Offset: 0x00058898
		internal static string ODataInstanceAnnotation_NeedPeriodInName(object p0)
		{
			return TextRes.GetString("ODataInstanceAnnotation_NeedPeriodInName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "'{0}' is a reserved instance annotation name because it starts with '{1}'. Reserved names are not allowed for custom instance annotations."
		/// </summary>
		// Token: 0x06001A90 RID: 6800 RVA: 0x0005A6BC File Offset: 0x000588BC
		internal static string ODataInstanceAnnotation_ReservedNamesNotAllowed(object p0, object p1)
		{
			return TextRes.GetString("ODataInstanceAnnotation_ReservedNamesNotAllowed", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "'{0}' is an invalid instance annotation name."
		/// </summary>
		// Token: 0x06001A91 RID: 6801 RVA: 0x0005A6E4 File Offset: 0x000588E4
		internal static string ODataInstanceAnnotation_BadTermName(object p0)
		{
			return TextRes.GetString("ODataInstanceAnnotation_BadTermName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The value of an instance annotation cannot be of type ODataStreamReferenceValue."
		/// </summary>
		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x06001A92 RID: 6802 RVA: 0x0005A707 File Offset: 0x00058907
		internal static string ODataInstanceAnnotation_ValueCannotBeODataStreamReferenceValue
		{
			get
			{
				return TextRes.GetString("ODataInstanceAnnotation_ValueCannotBeODataStreamReferenceValue");
			}
		}

		/// <summary>
		/// A string like "A type name was not provided for an instance of ODataComplexValue."
		/// </summary>
		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x06001A93 RID: 6803 RVA: 0x0005A713 File Offset: 0x00058913
		internal static string ODataJsonLightValueSerializer_MissingTypeNameOnComplex
		{
			get
			{
				return TextRes.GetString("ODataJsonLightValueSerializer_MissingTypeNameOnComplex");
			}
		}

		/// <summary>
		/// A string like "A type name was not provided for an instance of ODataCollectionValue."
		/// </summary>
		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x06001A94 RID: 6804 RVA: 0x0005A71F File Offset: 0x0005891F
		internal static string ODataJsonLightValueSerializer_MissingTypeNameOnCollection
		{
			get
			{
				return TextRes.GetString("ODataJsonLightValueSerializer_MissingTypeNameOnCollection");
			}
		}

		/// <summary>
		/// A string like "Encountered an 'annotation' element without a 'term' attribute. All 'annotation' elements must have a 'term' attribute."
		/// </summary>
		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x06001A95 RID: 6805 RVA: 0x0005A72B File Offset: 0x0005892B
		internal static string AtomInstanceAnnotation_MissingTermAttributeOnAnnotationElement
		{
			get
			{
				return TextRes.GetString("AtomInstanceAnnotation_MissingTermAttributeOnAnnotationElement");
			}
		}

		/// <summary>
		/// A string like "The value of the 'type' attribute on an 'annotation' element was '{0}', which is incompatible with the '{1}' attribute."
		/// </summary>
		// Token: 0x06001A96 RID: 6806 RVA: 0x0005A738 File Offset: 0x00058938
		internal static string AtomInstanceAnnotation_AttributeValueNotationUsedWithIncompatibleType(object p0, object p1)
		{
			return TextRes.GetString("AtomInstanceAnnotation_AttributeValueNotationUsedWithIncompatibleType", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Encountered the attribute '{0}' on a non-empty 'annotation' element. If attribute value notation is used to specify the annotation's value, then there can be no body to the element."
		/// </summary>
		// Token: 0x06001A97 RID: 6807 RVA: 0x0005A760 File Offset: 0x00058960
		internal static string AtomInstanceAnnotation_AttributeValueNotationUsedOnNonEmptyElement(object p0)
		{
			return TextRes.GetString("AtomInstanceAnnotation_AttributeValueNotationUsedOnNonEmptyElement", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Encountered an 'annotation' element with more than one attribute from following set: 'int', 'string', 'decimal', 'float', and 'bool'. Only one such attribute may appear on an 'annotation' element."
		/// </summary>
		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x06001A98 RID: 6808 RVA: 0x0005A783 File Offset: 0x00058983
		internal static string AtomInstanceAnnotation_MultipleAttributeValueNotationAttributes
		{
			get
			{
				return TextRes.GetString("AtomInstanceAnnotation_MultipleAttributeValueNotationAttributes");
			}
		}

		/// <summary>
		/// A string like "The pattern '{0}' is not a valid pattern to match an annotation. It must contain at least one '.' separating the namespace and the name segments of an annotation."
		/// </summary>
		// Token: 0x06001A99 RID: 6809 RVA: 0x0005A790 File Offset: 0x00058990
		internal static string AnnotationFilterPattern_InvalidPatternMissingDot(object p0)
		{
			return TextRes.GetString("AnnotationFilterPattern_InvalidPatternMissingDot", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The pattern '{0}' is not a valid pattern to match an annotation. It must not contain a namespace or name segment that is empty."
		/// </summary>
		// Token: 0x06001A9A RID: 6810 RVA: 0x0005A7B4 File Offset: 0x000589B4
		internal static string AnnotationFilterPattern_InvalidPatternEmptySegment(object p0)
		{
			return TextRes.GetString("AnnotationFilterPattern_InvalidPatternEmptySegment", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The pattern '{0}' is not a supported pattern to match an annotation. It must not contain '*' as part of a segment."
		/// </summary>
		// Token: 0x06001A9B RID: 6811 RVA: 0x0005A7D8 File Offset: 0x000589D8
		internal static string AnnotationFilterPattern_InvalidPatternWildCardInSegment(object p0)
		{
			return TextRes.GetString("AnnotationFilterPattern_InvalidPatternWildCardInSegment", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The pattern '{0}' is not a supported pattern to match an annotation. '*' must be the last segment of the pattern."
		/// </summary>
		// Token: 0x06001A9C RID: 6812 RVA: 0x0005A7FC File Offset: 0x000589FC
		internal static string AnnotationFilterPattern_InvalidPatternWildCardMustBeInLastSegment(object p0)
		{
			return TextRes.GetString("AnnotationFilterPattern_InvalidPatternWildCardMustBeInLastSegment", new object[] { p0 });
		}

		/// <summary>
		/// A string like "If ODataMessageWriterSettings.AutoComputePayloadMetadataInJson is set to true, the entity set must be specified when writing JSON with full metadata."
		/// </summary>
		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x06001A9D RID: 6813 RVA: 0x0005A81F File Offset: 0x00058A1F
		internal static string JsonFullMetadataLevel_MissingEntitySet
		{
			get
			{
				return TextRes.GetString("JsonFullMetadataLevel_MissingEntitySet");
			}
		}

		/// <summary>
		/// A string like "A service operation with name '{0}' could not be found in the provided model."
		/// </summary>
		// Token: 0x06001A9E RID: 6814 RVA: 0x0005A82C File Offset: 0x00058A2C
		internal static string ODataQueryUtils_DidNotFindServiceOperation(object p0)
		{
			return TextRes.GetString("ODataQueryUtils_DidNotFindServiceOperation", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Found multiple service operations with name '{0}' in a single entity container. Service operation overloads are not supported."
		/// </summary>
		// Token: 0x06001A9F RID: 6815 RVA: 0x0005A850 File Offset: 0x00058A50
		internal static string ODataQueryUtils_FoundMultipleServiceOperations(object p0)
		{
			return TextRes.GetString("ODataQueryUtils_FoundMultipleServiceOperations", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Setting a metadata annotation on a primitive type is not supported."
		/// </summary>
		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x06001AA0 RID: 6816 RVA: 0x0005A873 File Offset: 0x00058A73
		internal static string ODataQueryUtils_CannotSetMetadataAnnotationOnPrimitiveType
		{
			get
			{
				return TextRes.GetString("ODataQueryUtils_CannotSetMetadataAnnotationOnPrimitiveType");
			}
		}

		/// <summary>
		/// A string like "An entity set with name '{0}' could not be found in the provided model."
		/// </summary>
		// Token: 0x06001AA1 RID: 6817 RVA: 0x0005A880 File Offset: 0x00058A80
		internal static string ODataQueryUtils_DidNotFindEntitySet(object p0)
		{
			return TextRes.GetString("ODataQueryUtils_DidNotFindEntitySet", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Only operands with primitive types are allowed in binary operators. Found operand types '{0}' and '{1}'."
		/// </summary>
		// Token: 0x06001AA2 RID: 6818 RVA: 0x0005A8A4 File Offset: 0x00058AA4
		internal static string BinaryOperatorQueryNode_InvalidOperandType(object p0, object p1)
		{
			return TextRes.GetString("BinaryOperatorQueryNode_InvalidOperandType", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Both operands of a binary operators must have the same type. Found different operand types '{0}' and '{1}'."
		/// </summary>
		// Token: 0x06001AA3 RID: 6819 RVA: 0x0005A8CC File Offset: 0x00058ACC
		internal static string BinaryOperatorQueryNode_OperandsMustHaveSameTypes(object p0, object p1)
		{
			return TextRes.GetString("BinaryOperatorQueryNode_OperandsMustHaveSameTypes", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The specified URI '{0}' must be absolute."
		/// </summary>
		// Token: 0x06001AA4 RID: 6820 RVA: 0x0005A8F4 File Offset: 0x00058AF4
		internal static string SyntacticTree_UriMustBeAbsolute(object p0)
		{
			return TextRes.GetString("SyntacticTree_UriMustBeAbsolute", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The maximum depth setting must be a number greater than zero."
		/// </summary>
		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x06001AA5 RID: 6821 RVA: 0x0005A917 File Offset: 0x00058B17
		internal static string SyntacticTree_MaxDepthInvalid
		{
			get
			{
				return TextRes.GetString("SyntacticTree_MaxDepthInvalid");
			}
		}

		/// <summary>
		/// A string like "Invalid value '{0}' for $skip query option found. The $skip query option requires a non-negative integer value."
		/// </summary>
		// Token: 0x06001AA6 RID: 6822 RVA: 0x0005A924 File Offset: 0x00058B24
		internal static string SyntacticTree_InvalidSkipQueryOptionValue(object p0)
		{
			return TextRes.GetString("SyntacticTree_InvalidSkipQueryOptionValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Invalid value '{0}' for $top query option found. The $top query option requires a non-negative integer value."
		/// </summary>
		// Token: 0x06001AA7 RID: 6823 RVA: 0x0005A948 File Offset: 0x00058B48
		internal static string SyntacticTree_InvalidTopQueryOptionValue(object p0)
		{
			return TextRes.GetString("SyntacticTree_InvalidTopQueryOptionValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Invalid value '{0}' for $inlinecount query option found. Valid values are '{1}'."
		/// </summary>
		// Token: 0x06001AA8 RID: 6824 RVA: 0x0005A96C File Offset: 0x00058B6C
		internal static string SyntacticTree_InvalidInlineCountQueryOptionValue(object p0, object p1)
		{
			return TextRes.GetString("SyntacticTree_InvalidInlineCountQueryOptionValue", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Query option '{0}' was specified more than once, but it must be specified at most once."
		/// </summary>
		// Token: 0x06001AA9 RID: 6825 RVA: 0x0005A994 File Offset: 0x00058B94
		internal static string QueryOptionUtils_QueryParameterMustBeSpecifiedOnce(object p0)
		{
			return TextRes.GetString("QueryOptionUtils_QueryParameterMustBeSpecifiedOnce", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The CLR literal of type '{0}' is not supported to be written as a Uri part."
		/// </summary>
		// Token: 0x06001AAA RID: 6826 RVA: 0x0005A9B8 File Offset: 0x00058BB8
		internal static string UriBuilder_NotSupportedClrLiteral(object p0)
		{
			return TextRes.GetString("UriBuilder_NotSupportedClrLiteral", new object[] { p0 });
		}

		/// <summary>
		/// A string like "QueryToken '{0}' is not supported to be written as a Uri part."
		/// </summary>
		// Token: 0x06001AAB RID: 6827 RVA: 0x0005A9DC File Offset: 0x00058BDC
		internal static string UriBuilder_NotSupportedQueryToken(object p0)
		{
			return TextRes.GetString("UriBuilder_NotSupportedQueryToken", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Recursion depth exceeded allowed limit."
		/// </summary>
		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x06001AAC RID: 6828 RVA: 0x0005A9FF File Offset: 0x00058BFF
		internal static string UriQueryExpressionParser_TooDeep
		{
			get
			{
				return TextRes.GetString("UriQueryExpressionParser_TooDeep");
			}
		}

		/// <summary>
		/// A string like "Expression expected at position {0} in '{1}'."
		/// </summary>
		// Token: 0x06001AAD RID: 6829 RVA: 0x0005AA0C File Offset: 0x00058C0C
		internal static string UriQueryExpressionParser_ExpressionExpected(object p0, object p1)
		{
			return TextRes.GetString("UriQueryExpressionParser_ExpressionExpected", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "'(' expected at position {0} in '{1}'."
		/// </summary>
		// Token: 0x06001AAE RID: 6830 RVA: 0x0005AA34 File Offset: 0x00058C34
		internal static string UriQueryExpressionParser_OpenParenExpected(object p0, object p1)
		{
			return TextRes.GetString("UriQueryExpressionParser_OpenParenExpected", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "')' or ',' expected at position {0} in '{1}'."
		/// </summary>
		// Token: 0x06001AAF RID: 6831 RVA: 0x0005AA5C File Offset: 0x00058C5C
		internal static string UriQueryExpressionParser_CloseParenOrCommaExpected(object p0, object p1)
		{
			return TextRes.GetString("UriQueryExpressionParser_CloseParenOrCommaExpected", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "')' or operator expected at position {0} in '{1}'."
		/// </summary>
		// Token: 0x06001AB0 RID: 6832 RVA: 0x0005AA84 File Offset: 0x00058C84
		internal static string UriQueryExpressionParser_CloseParenOrOperatorExpected(object p0, object p1)
		{
			return TextRes.GetString("UriQueryExpressionParser_CloseParenOrOperatorExpected", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Invalid to redefine visitor in nested Any/All queries."
		/// </summary>
		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x06001AB1 RID: 6833 RVA: 0x0005AAAB File Offset: 0x00058CAB
		internal static string UriQueryExpressionParser_RepeatedVisitor
		{
			get
			{
				return TextRes.GetString("UriQueryExpressionParser_RepeatedVisitor");
			}
		}

		/// <summary>
		/// A string like "Expecting a Star token but got: '{0}'."
		/// </summary>
		// Token: 0x06001AB2 RID: 6834 RVA: 0x0005AAB8 File Offset: 0x00058CB8
		internal static string UriQueryExpressionParser_CannotCreateStarTokenFromNonStar(object p0)
		{
			return TextRes.GetString("UriQueryExpressionParser_CannotCreateStarTokenFromNonStar", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The range variable '{0}' has already been declared."
		/// </summary>
		// Token: 0x06001AB3 RID: 6835 RVA: 0x0005AADC File Offset: 0x00058CDC
		internal static string UriQueryExpressionParser_RangeVariableAlreadyDeclared(object p0)
		{
			return TextRes.GetString("UriQueryExpressionParser_RangeVariableAlreadyDeclared", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The URI '{0}' is not valid because it is not based on '{1}'."
		/// </summary>
		// Token: 0x06001AB4 RID: 6836 RVA: 0x0005AB00 File Offset: 0x00058D00
		internal static string UriQueryPathParser_RequestUriDoesNotHaveTheCorrectBaseUri(object p0, object p1)
		{
			return TextRes.GetString("UriQueryPathParser_RequestUriDoesNotHaveTheCorrectBaseUri", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Bad Request: there was an error in the query syntax."
		/// </summary>
		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x06001AB5 RID: 6837 RVA: 0x0005AB27 File Offset: 0x00058D27
		internal static string UriQueryPathParser_SyntaxError
		{
			get
			{
				return TextRes.GetString("UriQueryPathParser_SyntaxError");
			}
		}

		/// <summary>
		/// A string like "Too many segments in URI."
		/// </summary>
		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x06001AB6 RID: 6838 RVA: 0x0005AB33 File Offset: 0x00058D33
		internal static string UriQueryPathParser_TooManySegments
		{
			get
			{
				return TextRes.GetString("UriQueryPathParser_TooManySegments");
			}
		}

		/// <summary>
		/// A string like "The key value '{0}' was not recognized as a valid literal."
		/// </summary>
		// Token: 0x06001AB7 RID: 6839 RVA: 0x0005AB40 File Offset: 0x00058D40
		internal static string UriQueryPathParser_InvalidKeyValueLiteral(object p0)
		{
			return TextRes.GetString("UriQueryPathParser_InvalidKeyValueLiteral", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Unable to find property '{2}' on the instance type '{1}' of the structured type '{0}'."
		/// </summary>
		// Token: 0x06001AB8 RID: 6840 RVA: 0x0005AB64 File Offset: 0x00058D64
		internal static string PropertyInfoTypeAnnotation_CannotFindProperty(object p0, object p1, object p2)
		{
			return TextRes.GetString("PropertyInfoTypeAnnotation_CannotFindProperty", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "Inner or start path segments must be navigation properties in $select."
		/// </summary>
		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x06001AB9 RID: 6841 RVA: 0x0005AB8F File Offset: 0x00058D8F
		internal static string SelectionItemBinder_NonNavigationPathToken
		{
			get
			{
				return TextRes.GetString("SelectionItemBinder_NonNavigationPathToken");
			}
		}

		/// <summary>
		/// A string like "Found a non-path property in a select token."
		/// </summary>
		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06001ABA RID: 6842 RVA: 0x0005AB9B File Offset: 0x00058D9B
		internal static string SelectTreeNormalizer_NonPathProperty
		{
			get
			{
				return TextRes.GetString("SelectTreeNormalizer_NonPathProperty");
			}
		}

		/// <summary>
		/// A string like "Cannot construct an ExpandItem from a navigation property whose type is not an entity."
		/// </summary>
		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x06001ABB RID: 6843 RVA: 0x0005ABA7 File Offset: 0x00058DA7
		internal static string ExpandItem_NonEntityNavProp
		{
			get
			{
				return TextRes.GetString("ExpandItem_NonEntityNavProp");
			}
		}

		/// <summary>
		/// A string like "An unsupported query token kind '{0}' was found."
		/// </summary>
		// Token: 0x06001ABC RID: 6844 RVA: 0x0005ABB4 File Offset: 0x00058DB4
		internal static string MetadataBinder_UnsupportedQueryTokenKind(object p0)
		{
			return TextRes.GetString("MetadataBinder_UnsupportedQueryTokenKind", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An unsupported extension query token was found."
		/// </summary>
		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06001ABD RID: 6845 RVA: 0x0005ABD7 File Offset: 0x00058DD7
		internal static string MetadataBinder_UnsupportedExtensionToken
		{
			get
			{
				return TextRes.GetString("MetadataBinder_UnsupportedExtensionToken");
			}
		}

		/// <summary>
		/// A string like "Could not find an entity set for root segment '{0}'."
		/// </summary>
		// Token: 0x06001ABE RID: 6846 RVA: 0x0005ABE4 File Offset: 0x00058DE4
		internal static string MetadataBinder_RootSegmentResourceNotFound(object p0)
		{
			return TextRes.GetString("MetadataBinder_RootSegmentResourceNotFound", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Type '{0}' is not an entity type. Key value can only be applied to an entity type."
		/// </summary>
		// Token: 0x06001ABF RID: 6847 RVA: 0x0005AC08 File Offset: 0x00058E08
		internal static string MetadataBinder_KeyValueApplicableOnlyToEntityType(object p0)
		{
			return TextRes.GetString("MetadataBinder_KeyValueApplicableOnlyToEntityType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Could not find a property named '{1}' on type '{0}'."
		/// </summary>
		// Token: 0x06001AC0 RID: 6848 RVA: 0x0005AC2C File Offset: 0x00058E2C
		internal static string MetadataBinder_PropertyNotDeclared(object p0, object p1)
		{
			return TextRes.GetString("MetadataBinder_PropertyNotDeclared", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Property '{0}' is not declared on type '{1}' or is not a key property. Only key properties can be used in key lookups."
		/// </summary>
		// Token: 0x06001AC1 RID: 6849 RVA: 0x0005AC54 File Offset: 0x00058E54
		internal static string MetadataBinder_PropertyNotDeclaredOrNotKeyInKeyValue(object p0, object p1)
		{
			return TextRes.GetString("MetadataBinder_PropertyNotDeclaredOrNotKeyInKeyValue", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "An unnamed key value was used in a key lookup on a type '{0}' which has more than one key property. Unnamed key value can only be used on a type with one key property."
		/// </summary>
		// Token: 0x06001AC2 RID: 6850 RVA: 0x0005AC7C File Offset: 0x00058E7C
		internal static string MetadataBinder_UnnamedKeyValueOnTypeWithMultipleKeyProperties(object p0)
		{
			return TextRes.GetString("MetadataBinder_UnnamedKeyValueOnTypeWithMultipleKeyProperties", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A key property '{0}' was found twice in a key lookup. Each key property can be specified just once in a key lookup."
		/// </summary>
		// Token: 0x06001AC3 RID: 6851 RVA: 0x0005ACA0 File Offset: 0x00058EA0
		internal static string MetadataBinder_DuplicitKeyPropertyInKeyValues(object p0)
		{
			return TextRes.GetString("MetadataBinder_DuplicitKeyPropertyInKeyValues", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A key lookup on type '{0}' didn't specify values for all key properties. All key properties must be specified in a key lookup."
		/// </summary>
		// Token: 0x06001AC4 RID: 6852 RVA: 0x0005ACC4 File Offset: 0x00058EC4
		internal static string MetadataBinder_NotAllKeyPropertiesSpecifiedInKeyValues(object p0)
		{
			return TextRes.GetString("MetadataBinder_NotAllKeyPropertiesSpecifiedInKeyValues", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Expression of type '{0}' cannot be converted to type '{1}'."
		/// </summary>
		// Token: 0x06001AC5 RID: 6853 RVA: 0x0005ACE8 File Offset: 0x00058EE8
		internal static string MetadataBinder_CannotConvertToType(object p0, object p1)
		{
			return TextRes.GetString("MetadataBinder_CannotConvertToType", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Segment '{0}' which is a service operation returning non-queryable result has a key lookup. Only service operations returning queryable results can have a key lookup applied to them."
		/// </summary>
		// Token: 0x06001AC6 RID: 6854 RVA: 0x0005AD10 File Offset: 0x00058F10
		internal static string MetadataBinder_NonQueryableServiceOperationWithKeyLookup(object p0)
		{
			return TextRes.GetString("MetadataBinder_NonQueryableServiceOperationWithKeyLookup", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Service operation '{0}' of kind '{1}' returns type '{2}' which is not an entity type. Service operations of kind QueryWithMultipleResults or QueryWithSingleResult can only return entity types."
		/// </summary>
		// Token: 0x06001AC7 RID: 6855 RVA: 0x0005AD34 File Offset: 0x00058F34
		internal static string MetadataBinder_QueryServiceOperationOfNonEntityType(object p0, object p1, object p2)
		{
			return TextRes.GetString("MetadataBinder_QueryServiceOperationOfNonEntityType", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "Service operation '{0}' is missing the required parameter '{1}'."
		/// </summary>
		// Token: 0x06001AC8 RID: 6856 RVA: 0x0005AD60 File Offset: 0x00058F60
		internal static string MetadataBinder_ServiceOperationParameterMissing(object p0, object p1)
		{
			return TextRes.GetString("MetadataBinder_ServiceOperationParameterMissing", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The parameter '{0}' with value '{1}' for the service operation '{2}' is not a valid literal of type '{3}'."
		/// </summary>
		// Token: 0x06001AC9 RID: 6857 RVA: 0x0005AD88 File Offset: 0x00058F88
		internal static string MetadataBinder_ServiceOperationParameterInvalidType(object p0, object p1, object p2, object p3)
		{
			return TextRes.GetString("MetadataBinder_ServiceOperationParameterInvalidType", new object[] { p0, p1, p2, p3 });
		}

		/// <summary>
		/// A string like "The $filter expression must evaluate to a single boolean value."
		/// </summary>
		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06001ACA RID: 6858 RVA: 0x0005ADB7 File Offset: 0x00058FB7
		internal static string MetadataBinder_FilterExpressionNotSingleValue
		{
			get
			{
				return TextRes.GetString("MetadataBinder_FilterExpressionNotSingleValue");
			}
		}

		/// <summary>
		/// A string like "The $orderby expression must evaluate to a single value of primitive type."
		/// </summary>
		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06001ACB RID: 6859 RVA: 0x0005ADC3 File Offset: 0x00058FC3
		internal static string MetadataBinder_OrderByExpressionNotSingleValue
		{
			get
			{
				return TextRes.GetString("MetadataBinder_OrderByExpressionNotSingleValue");
			}
		}

		/// <summary>
		/// A string like "A PropertyAccessQueryToken without a parent was encountered outside of $filter or $orderby expression. The PropertyAccessQueryToken without a parent token is only allowed inside $filter or $orderby expressions."
		/// </summary>
		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06001ACC RID: 6860 RVA: 0x0005ADCF File Offset: 0x00058FCF
		internal static string MetadataBinder_PropertyAccessWithoutParentParameter
		{
			get
			{
				return TextRes.GetString("MetadataBinder_PropertyAccessWithoutParentParameter");
			}
		}

		/// <summary>
		/// A string like "The MultiValue property '{0}' cannot be used in $filter or $orderby query expression. MultiValue properties are not supported with these query options."
		/// </summary>
		// Token: 0x06001ACD RID: 6861 RVA: 0x0005ADDC File Offset: 0x00058FDC
		internal static string MetadataBinder_MultiValuePropertyNotSupportedInExpression(object p0)
		{
			return TextRes.GetString("MetadataBinder_MultiValuePropertyNotSupportedInExpression", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The operand for a binary operator '{0}' is not a single value. Binary operators require both operands to be single values."
		/// </summary>
		// Token: 0x06001ACE RID: 6862 RVA: 0x0005AE00 File Offset: 0x00059000
		internal static string MetadataBinder_BinaryOperatorOperandNotSingleValue(object p0)
		{
			return TextRes.GetString("MetadataBinder_BinaryOperatorOperandNotSingleValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The operand for a unary operator '{0}' is not a single value. Unary operators require the operand to be a single value."
		/// </summary>
		// Token: 0x06001ACF RID: 6863 RVA: 0x0005AE24 File Offset: 0x00059024
		internal static string MetadataBinder_UnaryOperatorOperandNotSingleValue(object p0)
		{
			return TextRes.GetString("MetadataBinder_UnaryOperatorOperandNotSingleValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The parent value for a property access of a property '{0}' is not a single value. Property access can only be applied to a single value."
		/// </summary>
		// Token: 0x06001AD0 RID: 6864 RVA: 0x0005AE48 File Offset: 0x00059048
		internal static string MetadataBinder_PropertyAccessSourceNotSingleValue(object p0)
		{
			return TextRes.GetString("MetadataBinder_PropertyAccessSourceNotSingleValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A binary operator with incompatible types was detected. Found operand types '{0}' and '{1}' for operator kind '{2}'."
		/// </summary>
		// Token: 0x06001AD1 RID: 6865 RVA: 0x0005AE6C File Offset: 0x0005906C
		internal static string MetadataBinder_IncompatibleOperandsError(object p0, object p1, object p2)
		{
			return TextRes.GetString("MetadataBinder_IncompatibleOperandsError", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "A unary operator with an incompatible type was detected. Found operand type '{0}' for operator kind '{1}'."
		/// </summary>
		// Token: 0x06001AD2 RID: 6866 RVA: 0x0005AE98 File Offset: 0x00059098
		internal static string MetadataBinder_IncompatibleOperandError(object p0, object p1)
		{
			return TextRes.GetString("MetadataBinder_IncompatibleOperandError", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "An unknown function with name '{0}' was found. This may also be a key lookup on a navigation property, which is not allowed."
		/// </summary>
		// Token: 0x06001AD3 RID: 6867 RVA: 0x0005AEC0 File Offset: 0x000590C0
		internal static string MetadataBinder_UnknownFunction(object p0)
		{
			return TextRes.GetString("MetadataBinder_UnknownFunction", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The argument for an invocation of a function with name '{0}' is not a single value. All arguments for this function must be single values."
		/// </summary>
		// Token: 0x06001AD4 RID: 6868 RVA: 0x0005AEE4 File Offset: 0x000590E4
		internal static string MetadataBinder_FunctionArgumentNotSingleValue(object p0)
		{
			return TextRes.GetString("MetadataBinder_FunctionArgumentNotSingleValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "No function signature for the function with name '{0}' matches the specified arguments. The function signatures considered are: {1}."
		/// </summary>
		// Token: 0x06001AD5 RID: 6869 RVA: 0x0005AF08 File Offset: 0x00059108
		internal static string MetadataBinder_NoApplicableFunctionFound(object p0, object p1)
		{
			return TextRes.GetString("MetadataBinder_NoApplicableFunctionFound", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Found a Built in function without a Function Signature."
		/// </summary>
		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x06001AD6 RID: 6870 RVA: 0x0005AF2F File Offset: 0x0005912F
		internal static string MetadataBinder_BuiltInFunctionSignatureWithoutAReturnType
		{
			get
			{
				return TextRes.GetString("MetadataBinder_BuiltInFunctionSignatureWithoutAReturnType");
			}
		}

		/// <summary>
		/// A string like "The system query option '{0}' is not supported."
		/// </summary>
		// Token: 0x06001AD7 RID: 6871 RVA: 0x0005AF3C File Offset: 0x0005913C
		internal static string MetadataBinder_UnsupportedSystemQueryOption(object p0)
		{
			return TextRes.GetString("MetadataBinder_UnsupportedSystemQueryOption", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A token of kind '{0}' was bound to the value null; this is invalid. A query token must always be bound to a non-null query node."
		/// </summary>
		// Token: 0x06001AD8 RID: 6872 RVA: 0x0005AF60 File Offset: 0x00059160
		internal static string MetadataBinder_BoundNodeCannotBeNull(object p0)
		{
			return TextRes.GetString("MetadataBinder_BoundNodeCannotBeNull", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The value '{0}' is not a non-negative integer value. In OData, the $top query option must specify a non-negative integer value."
		/// </summary>
		// Token: 0x06001AD9 RID: 6873 RVA: 0x0005AF84 File Offset: 0x00059184
		internal static string MetadataBinder_TopRequiresNonNegativeInteger(object p0)
		{
			return TextRes.GetString("MetadataBinder_TopRequiresNonNegativeInteger", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The value '{0}' is not a non-negative integer value. In OData, the $skip query option must specify a non-negative integer value."
		/// </summary>
		// Token: 0x06001ADA RID: 6874 RVA: 0x0005AFA8 File Offset: 0x000591A8
		internal static string MetadataBinder_SkipRequiresNonNegativeInteger(object p0)
		{
			return TextRes.GetString("MetadataBinder_SkipRequiresNonNegativeInteger", new object[] { p0 });
		}

		/// <summary>
		/// A string like " The service operation '{0}' does not have an associated result kind. Without a result kind, a service operation cannot be bound."
		/// </summary>
		// Token: 0x06001ADB RID: 6875 RVA: 0x0005AFCC File Offset: 0x000591CC
		internal static string MetadataBinder_ServiceOperationWithoutResultKind(object p0)
		{
			return TextRes.GetString("MetadataBinder_ServiceOperationWithoutResultKind", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Encountered invalid type cast. '{0}' is not assignable from '{1}'."
		/// </summary>
		// Token: 0x06001ADC RID: 6876 RVA: 0x0005AFF0 File Offset: 0x000591F0
		internal static string MetadataBinder_HierarchyNotFollowed(object p0, object p1)
		{
			return TextRes.GetString("MetadataBinder_HierarchyNotFollowed", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Encountered Root segment in non-root location."
		/// </summary>
		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x06001ADD RID: 6877 RVA: 0x0005B017 File Offset: 0x00059217
		internal static string MetadataBinder_MustBeCalledOnRoot
		{
			get
			{
				return TextRes.GetString("MetadataBinder_MustBeCalledOnRoot");
			}
		}

		/// <summary>
		/// A string like "A segment without an associated type was given as input."
		/// </summary>
		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x06001ADE RID: 6878 RVA: 0x0005B023 File Offset: 0x00059223
		internal static string MetadataBinder_NoTypeSupported
		{
			get
			{
				return TextRes.GetString("MetadataBinder_NoTypeSupported");
			}
		}

		/// <summary>
		/// A string like "Any/All may only be used following a collection."
		/// </summary>
		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x06001ADF RID: 6879 RVA: 0x0005B02F File Offset: 0x0005922F
		internal static string MetadataBinder_LambdaParentMustBeCollection
		{
			get
			{
				return TextRes.GetString("MetadataBinder_LambdaParentMustBeCollection");
			}
		}

		/// <summary>
		/// A string like "The parameter '{0}' is not in scope."
		/// </summary>
		// Token: 0x06001AE0 RID: 6880 RVA: 0x0005B03C File Offset: 0x0005923C
		internal static string MetadataBinder_ParameterNotInScope(object p0)
		{
			return TextRes.GetString("MetadataBinder_ParameterNotInScope", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The navigation property must not be null."
		/// </summary>
		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x06001AE1 RID: 6881 RVA: 0x0005B05F File Offset: 0x0005925F
		internal static string MetadataBinder_NullNavigationProperty
		{
			get
			{
				return TextRes.GetString("MetadataBinder_NullNavigationProperty");
			}
		}

		/// <summary>
		/// A string like "A navigation property can only follow single entity nodes."
		/// </summary>
		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x06001AE2 RID: 6882 RVA: 0x0005B06B File Offset: 0x0005926B
		internal static string MetadataBinder_NavigationPropertyNotFollowingSingleEntityType
		{
			get
			{
				return TextRes.GetString("MetadataBinder_NavigationPropertyNotFollowingSingleEntityType");
			}
		}

		/// <summary>
		/// A string like "The Any/All query expression must evaluate to a single boolean value."
		/// </summary>
		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x06001AE3 RID: 6883 RVA: 0x0005B077 File Offset: 0x00059277
		internal static string MetadataBinder_AnyAllExpressionNotSingleValue
		{
			get
			{
				return TextRes.GetString("MetadataBinder_AnyAllExpressionNotSingleValue");
			}
		}

		/// <summary>
		/// A string like "The Cast or IsOf expression has an invalid number of operands: number of operands is '{0}' and it should be 1 or 2."
		/// </summary>
		// Token: 0x06001AE4 RID: 6884 RVA: 0x0005B084 File Offset: 0x00059284
		internal static string MetadataBinder_CastOrIsOfExpressionWithWrongNumberOfOperands(object p0)
		{
			return TextRes.GetString("MetadataBinder_CastOrIsOfExpressionWithWrongNumberOfOperands", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Cast or IsOf Function must have a type in its arguments."
		/// </summary>
		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x06001AE5 RID: 6885 RVA: 0x0005B0A7 File Offset: 0x000592A7
		internal static string MetadataBinder_CastOrIsOfFunctionWithoutATypeArgument
		{
			get
			{
				return TextRes.GetString("MetadataBinder_CastOrIsOfFunctionWithoutATypeArgument");
			}
		}

		/// <summary>
		/// A string like "The Cast and IsOf functions do not support collection arguments or types."
		/// </summary>
		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x06001AE6 RID: 6886 RVA: 0x0005B0B3 File Offset: 0x000592B3
		internal static string MetadataBinder_CastOrIsOfCollectionsNotSupported
		{
			get
			{
				return TextRes.GetString("MetadataBinder_CastOrIsOfCollectionsNotSupported");
			}
		}

		/// <summary>
		/// A string like "The geo.length function has an invalid number of operands: number of operands is '{0}' and it should be 1."
		/// </summary>
		// Token: 0x06001AE7 RID: 6887 RVA: 0x0005B0C0 File Offset: 0x000592C0
		internal static string MetadataBinder_SpatialLengthFunctionWithInvalidArgs(object p0)
		{
			return TextRes.GetString("MetadataBinder_SpatialLengthFunctionWithInvalidArgs", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The geo.length function was called with a non-single-value operand."
		/// </summary>
		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06001AE8 RID: 6888 RVA: 0x0005B0E3 File Offset: 0x000592E3
		internal static string MetadataBinder_SpatialLengthFunctionWithoutASingleValueArg
		{
			get
			{
				return TextRes.GetString("MetadataBinder_SpatialLengthFunctionWithoutASingleValueArg");
			}
		}

		/// <summary>
		/// A string like "The geo.length function was called with a non-LineString operand."
		/// </summary>
		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06001AE9 RID: 6889 RVA: 0x0005B0EF File Offset: 0x000592EF
		internal static string MetadataBinder_SpatialLengthFunctionWithOutLineStringArg
		{
			get
			{
				return TextRes.GetString("MetadataBinder_SpatialLengthFunctionWithOutLineStringArg");
			}
		}

		/// <summary>
		/// A string like "The geo.intersects function has an invalid number of operands: number of operands is '{0}' and it should be 2."
		/// </summary>
		// Token: 0x06001AEA RID: 6890 RVA: 0x0005B0FC File Offset: 0x000592FC
		internal static string MetadataBinder_SpatialIntersectsFunctionWithInvalidArgs(object p0)
		{
			return TextRes.GetString("MetadataBinder_SpatialIntersectsFunctionWithInvalidArgs", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The geo.intersects function was called with a non-single-value operand."
		/// </summary>
		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06001AEB RID: 6891 RVA: 0x0005B11F File Offset: 0x0005931F
		internal static string MetadataBinder_SpatialIntersectsFunctionWithoutASingleValueArg
		{
			get
			{
				return TextRes.GetString("MetadataBinder_SpatialIntersectsFunctionWithoutASingleValueArg");
			}
		}

		/// <summary>
		/// A string like "The geo.intersects function was called with invalid arg types."
		/// </summary>
		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x06001AEC RID: 6892 RVA: 0x0005B12B File Offset: 0x0005932B
		internal static string MetadataBinder_SpatialIntersectsFunctionWithInvalidArgTypes
		{
			get
			{
				return TextRes.GetString("MetadataBinder_SpatialIntersectsFunctionWithInvalidArgTypes");
			}
		}

		/// <summary>
		/// A string like "Type argument with an invalid type name."
		/// </summary>
		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06001AED RID: 6893 RVA: 0x0005B137 File Offset: 0x00059337
		internal static string MetadataBinder_NonValidTypeArgument
		{
			get
			{
				return TextRes.GetString("MetadataBinder_NonValidTypeArgument");
			}
		}

		/// <summary>
		/// A string like "The operator '{0}' is not supported in this release. "
		/// </summary>
		// Token: 0x06001AEE RID: 6894 RVA: 0x0005B144 File Offset: 0x00059344
		internal static string MetadataBinder_OperatorNotSupportedInThisVersion(object p0)
		{
			return TextRes.GetString("MetadataBinder_OperatorNotSupportedInThisVersion", new object[] { p0 });
		}

		/// <summary>
		/// A string like "'{0}' queries are not supported in this release."
		/// </summary>
		// Token: 0x06001AEF RID: 6895 RVA: 0x0005B168 File Offset: 0x00059368
		internal static string MetadataBinder_KeywordNotSupportedInThisRelease(object p0)
		{
			return TextRes.GetString("MetadataBinder_KeywordNotSupportedInThisRelease", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Collection open properties are not supported in this release."
		/// </summary>
		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06001AF0 RID: 6896 RVA: 0x0005B18B File Offset: 0x0005938B
		internal static string MetadataBinder_CollectionOpenPropertiesNotSupportedInThisRelease
		{
			get
			{
				return TextRes.GetString("MetadataBinder_CollectionOpenPropertiesNotSupportedInThisRelease");
			}
		}

		/// <summary>
		/// A string like "Can only bind segments that are Navigation, Structural, Complex, or Collections. We found a segment '{0}' that isn't any of those. Please revise the query."
		/// </summary>
		// Token: 0x06001AF1 RID: 6897 RVA: 0x0005B198 File Offset: 0x00059398
		internal static string MetadataBinder_IllegalSegmentType(object p0)
		{
			return TextRes.GetString("MetadataBinder_IllegalSegmentType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The '{0}' option cannot be applied to the query path. '{0}' can only be applied to a collection of entities. "
		/// </summary>
		// Token: 0x06001AF2 RID: 6898 RVA: 0x0005B1BC File Offset: 0x000593BC
		internal static string MetadataBinder_QueryOptionNotApplicable(object p0)
		{
			return TextRes.GetString("MetadataBinder_QueryOptionNotApplicable", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Cannot find a suitable overload for function '{0}' that takes '{1}' arguments."
		/// </summary>
		// Token: 0x06001AF3 RID: 6899 RVA: 0x0005B1E0 File Offset: 0x000593E0
		internal static string FunctionCallBinder_CannotFindASuitableOverload(object p0, object p1)
		{
			return TextRes.GetString("FunctionCallBinder_CannotFindASuitableOverload", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Cannot compose function '{0}' to a parent doesn't represent a single value."
		/// </summary>
		// Token: 0x06001AF4 RID: 6900 RVA: 0x0005B208 File Offset: 0x00059408
		internal static string FunctionCallBinder_NonSingleValueParent(object p0)
		{
			return TextRes.GetString("FunctionCallBinder_NonSingleValueParent", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Found a function import for '{0}', but it is invalid for Filter/Orderby."
		/// </summary>
		// Token: 0x06001AF5 RID: 6901 RVA: 0x0005B22C File Offset: 0x0005942C
		internal static string FunctionCallBinder_FoundInvalidFunctionImports(object p0)
		{
			return TextRes.GetString("FunctionCallBinder_FoundInvalidFunctionImports", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Found a built-in function '{0}' with a parent token. Built-in functions cannot have parent tokens. "
		/// </summary>
		// Token: 0x06001AF6 RID: 6902 RVA: 0x0005B250 File Offset: 0x00059450
		internal static string FunctionCallBinder_BuiltInFunctionMustHaveHaveNullParent(object p0)
		{
			return TextRes.GetString("FunctionCallBinder_BuiltInFunctionMustHaveHaveNullParent", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Found a function '{0}' on an open property. Functions on open properties are not supported."
		/// </summary>
		// Token: 0x06001AF7 RID: 6903 RVA: 0x0005B274 File Offset: 0x00059474
		internal static string FunctionCallBinder_CallingFunctionOnOpenProperty(object p0)
		{
			return TextRes.GetString("FunctionCallBinder_CallingFunctionOnOpenProperty", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Parameter names must be unique. There is most likely an error in the model."
		/// </summary>
		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06001AF8 RID: 6904 RVA: 0x0005B297 File Offset: 0x00059497
		internal static string FunctionCallParser_DuplicateParameterName
		{
			get
			{
				return TextRes.GetString("FunctionCallParser_DuplicateParameterName");
			}
		}

		/// <summary>
		/// A string like "'{0}' is not a valid InlineCount option."
		/// </summary>
		// Token: 0x06001AF9 RID: 6905 RVA: 0x0005B2A4 File Offset: 0x000594A4
		internal static string ODataUriParser_InvalidInlineCount(object p0)
		{
			return TextRes.GetString("ODataUriParser_InvalidInlineCount", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The child type '{0}' in a cast was not an entity type. Casts can only be performed on entity types."
		/// </summary>
		// Token: 0x06001AFA RID: 6906 RVA: 0x0005B2C8 File Offset: 0x000594C8
		internal static string CastBinder_ChildTypeIsNotEntity(object p0)
		{
			return TextRes.GetString("CastBinder_ChildTypeIsNotEntity", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Invalid content-id '{0}' for batch reference segment."
		/// </summary>
		// Token: 0x06001AFB RID: 6907 RVA: 0x0005B2EC File Offset: 0x000594EC
		internal static string BatchReferenceSegment_InvalidContentID(object p0)
		{
			return TextRes.GetString("BatchReferenceSegment_InvalidContentID", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Property '{0}' is of an unrecognized EdmPropertyKind."
		/// </summary>
		// Token: 0x06001AFC RID: 6908 RVA: 0x0005B310 File Offset: 0x00059510
		internal static string SelectExpandBinder_UnknownPropertyType(object p0)
		{
			return TextRes.GetString("SelectExpandBinder_UnknownPropertyType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Cant find the property '{0}' in the model."
		/// </summary>
		// Token: 0x06001AFD RID: 6909 RVA: 0x0005B334 File Offset: 0x00059534
		internal static string SelectExpandBinder_CantFindProperty(object p0)
		{
			return TextRes.GetString("SelectExpandBinder_CantFindProperty", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Only properties specified in $expand can be traversed in $select query options. Selected item was '{0}'."
		/// </summary>
		// Token: 0x06001AFE RID: 6910 RVA: 0x0005B358 File Offset: 0x00059558
		internal static string SelectionItemBinder_NoExpandForSelectedProperty(object p0)
		{
			return TextRes.GetString("SelectionItemBinder_NoExpandForSelectedProperty", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Found a property token that isn't a path in the select syntactic tree."
		/// </summary>
		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06001AFF RID: 6911 RVA: 0x0005B37B File Offset: 0x0005957B
		internal static string SelectionItemBinder_NonPathSelectToken
		{
			get
			{
				return TextRes.GetString("SelectionItemBinder_NonPathSelectToken");
			}
		}

		/// <summary>
		/// A string like "Found a type segment '{0}' that isn't an entity type."
		/// </summary>
		// Token: 0x06001B00 RID: 6912 RVA: 0x0005B388 File Offset: 0x00059588
		internal static string SelectionItemBinder_NonEntityTypeSegment(object p0)
		{
			return TextRes.GetString("SelectionItemBinder_NonEntityTypeSegment", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Trying to follow type segments on a segment that isn't a type. Segment was '{0}'."
		/// </summary>
		// Token: 0x06001B01 RID: 6913 RVA: 0x0005B3AC File Offset: 0x000595AC
		internal static string SelectExpandPathBinder_FollowNonTypeSegment(object p0)
		{
			return TextRes.GetString("SelectExpandPathBinder_FollowNonTypeSegment", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Found a system token, '{0}', while parsing a select clause."
		/// </summary>
		// Token: 0x06001B02 RID: 6914 RVA: 0x0005B3D0 File Offset: 0x000595D0
		internal static string SelectPropertyVisitor_SystemTokenInSelect(object p0)
		{
			return TextRes.GetString("SelectPropertyVisitor_SystemTokenInSelect", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Found an invalid segment, '{0}', while parsing a select clause."
		/// </summary>
		// Token: 0x06001B03 RID: 6915 RVA: 0x0005B3F4 File Offset: 0x000595F4
		internal static string SelectPropertyVisitor_InvalidSegmentInSelectPath(object p0)
		{
			return TextRes.GetString("SelectPropertyVisitor_InvalidSegmentInSelectPath", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Any selection that is expanded must have the same type qualifier on both selection and expansion."
		/// </summary>
		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06001B04 RID: 6916 RVA: 0x0005B417 File Offset: 0x00059617
		internal static string SelectPropertyVisitor_DisparateTypeSegmentsInSelectExpand
		{
			get
			{
				return TextRes.GetString("SelectPropertyVisitor_DisparateTypeSegmentsInSelectExpand");
			}
		}

		/// <summary>
		/// A string like "Cannot delete selection items from an AllSelection, please create the SelectExpandClause with a Partial Selection instead."
		/// </summary>
		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06001B05 RID: 6917 RVA: 0x0005B423 File Offset: 0x00059623
		internal static string SelectExpandClause_CannotDeleteFromAllSelection
		{
			get
			{
				return TextRes.GetString("SelectExpandClause_CannotDeleteFromAllSelection");
			}
		}

		/// <summary>
		/// A string like "Links segments must always be followed by a navigation property."
		/// </summary>
		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06001B06 RID: 6918 RVA: 0x0005B42F File Offset: 0x0005962F
		internal static string SegmentFactory_LinksSegmentNotFollowedByNavProp
		{
			get
			{
				return TextRes.GetString("SegmentFactory_LinksSegmentNotFollowedByNavProp");
			}
		}

		/// <summary>
		/// A string like "Trying to traverse a non-normalized expand tree."
		/// </summary>
		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06001B07 RID: 6919 RVA: 0x0005B43B File Offset: 0x0005963B
		internal static string ExpandItemBinder_TraversingANonNormalizedTree
		{
			get
			{
				return TextRes.GetString("ExpandItemBinder_TraversingANonNormalizedTree");
			}
		}

		/// <summary>
		/// A string like "The type '{0}' is not defined in the model."
		/// </summary>
		// Token: 0x06001B08 RID: 6920 RVA: 0x0005B448 File Offset: 0x00059648
		internal static string ExpandItemBinder_CannotFindType(object p0)
		{
			return TextRes.GetString("ExpandItemBinder_CannotFindType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Property '{0}' on type '{1}' is not a navigation property. Only navigation properties can be expanded."
		/// </summary>
		// Token: 0x06001B09 RID: 6921 RVA: 0x0005B46C File Offset: 0x0005966C
		internal static string ExpandItemBinder_PropertyIsNotANavigationProperty(object p0, object p1)
		{
			return TextRes.GetString("ExpandItemBinder_PropertyIsNotANavigationProperty", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Found a path within a select or expand query option that isn't ended by a non-type segment."
		/// </summary>
		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06001B0A RID: 6922 RVA: 0x0005B493 File Offset: 0x00059693
		internal static string ExpandItemBinder_TypeSegmentNotFollowedByPath
		{
			get
			{
				return TextRes.GetString("ExpandItemBinder_TypeSegmentNotFollowedByPath");
			}
		}

		/// <summary>
		/// A string like "Trying to parse a type segment path that is too long."
		/// </summary>
		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06001B0B RID: 6923 RVA: 0x0005B49F File Offset: 0x0005969F
		internal static string ExpandItemBinder_PathTooDeep
		{
			get
			{
				return TextRes.GetString("ExpandItemBinder_PathTooDeep");
			}
		}

		/// <summary>
		/// A string like "The navigation property must have a target multiplicity of 'One' or 'ZeroOrOne' to create a SingleNavigationNode."
		/// </summary>
		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06001B0C RID: 6924 RVA: 0x0005B4AB File Offset: 0x000596AB
		internal static string Nodes_CollectionNavigationNode_MustHaveSingleMultiplicity
		{
			get
			{
				return TextRes.GetString("Nodes_CollectionNavigationNode_MustHaveSingleMultiplicity");
			}
		}

		/// <summary>
		/// A string like "An entity type '{0}' was given to NonEntityParameterQueryNode. Use EntityParameterQueryNode instead."
		/// </summary>
		// Token: 0x06001B0D RID: 6925 RVA: 0x0005B4B8 File Offset: 0x000596B8
		internal static string Nodes_NonentityParameterQueryNodeWithEntityType(object p0)
		{
			return TextRes.GetString("Nodes_NonentityParameterQueryNodeWithEntityType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An EntityCollectionServiceOperationQueryNode was provided with a IEdmFunctionImport with return type '{0}', which is not an entity type."
		/// </summary>
		// Token: 0x06001B0E RID: 6926 RVA: 0x0005B4DC File Offset: 0x000596DC
		internal static string Nodes_EntityCollectionServiceOperationRequiresEntityReturnType(object p0)
		{
			return TextRes.GetString("Nodes_EntityCollectionServiceOperationRequiresEntityReturnType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The navigation property must have a target multiplicity of 'Many' to create a CollectionNavigationNode."
		/// </summary>
		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06001B0F RID: 6927 RVA: 0x0005B4FF File Offset: 0x000596FF
		internal static string Nodes_CollectionNavigationNode_MustHaveManyMultiplicity
		{
			get
			{
				return TextRes.GetString("Nodes_CollectionNavigationNode_MustHaveManyMultiplicity");
			}
		}

		/// <summary>
		/// A string like "A node of this kind requires the associated property to be a structural, non-collection type, but property '{0}' is not structural."
		/// </summary>
		// Token: 0x06001B10 RID: 6928 RVA: 0x0005B50C File Offset: 0x0005970C
		internal static string Nodes_PropertyAccessShouldBeNonEntityProperty(object p0)
		{
			return TextRes.GetString("Nodes_PropertyAccessShouldBeNonEntityProperty", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A node of this kind requires the associated property to be a structural, non-collection type, but property '{0}' is a collection."
		/// </summary>
		// Token: 0x06001B11 RID: 6929 RVA: 0x0005B530 File Offset: 0x00059730
		internal static string Nodes_PropertyAccessTypeShouldNotBeCollection(object p0)
		{
			return TextRes.GetString("Nodes_PropertyAccessTypeShouldNotBeCollection", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A node of this kind requires the associated property to be a structural, collection type, but property '{0}' is not a collection."
		/// </summary>
		// Token: 0x06001B12 RID: 6930 RVA: 0x0005B554 File Offset: 0x00059754
		internal static string Nodes_PropertyAccessTypeMustBeCollection(object p0)
		{
			return TextRes.GetString("Nodes_PropertyAccessTypeMustBeCollection", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Only static Entity Set reference expressions are supported currently."
		/// </summary>
		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06001B13 RID: 6931 RVA: 0x0005B577 File Offset: 0x00059777
		internal static string Nodes_NonStaticEntitySetExpressionsAreNotSupportedInThisRelease
		{
			get
			{
				return TextRes.GetString("Nodes_NonStaticEntitySetExpressionsAreNotSupportedInThisRelease");
			}
		}

		/// <summary>
		/// A string like "An instance of CollectionFunctionCallNode can only be created with a primitive or complex collection type. For functions returning a collection of entities, use EntityCollectionFunctionCallNode instead."
		/// </summary>
		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x06001B14 RID: 6932 RVA: 0x0005B583 File Offset: 0x00059783
		internal static string Nodes_CollectionFunctionCallNode_ItemTypeMustBePrimitiveOrComplex
		{
			get
			{
				return TextRes.GetString("Nodes_CollectionFunctionCallNode_ItemTypeMustBePrimitiveOrComplex");
			}
		}

		/// <summary>
		/// A string like "An instance of EntityCollectionFunctionCallNode can only be created with an entity collection type. For functions returning a collection of primitive or complex values, use CollectionFunctionCallNode instead."
		/// </summary>
		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x06001B15 RID: 6933 RVA: 0x0005B58F File Offset: 0x0005978F
		internal static string Nodes_EntityCollectionFunctionCallNode_ItemTypeMustBeAnEntity
		{
			get
			{
				return TextRes.GetString("Nodes_EntityCollectionFunctionCallNode_ItemTypeMustBeAnEntity");
			}
		}

		/// <summary>
		/// A string like "Only call AddTerms on ExpandTermTokens that have already been expanded by ExpandTerm."
		/// </summary>
		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x06001B16 RID: 6934 RVA: 0x0005B59B File Offset: 0x0005979B
		internal static string ExpandTreeNormalizer_CallAddTermsOnUnexpandedTerms
		{
			get
			{
				return TextRes.GetString("ExpandTreeNormalizer_CallAddTermsOnUnexpandedTerms");
			}
		}

		/// <summary>
		/// A string like "Found a segment that isn't a path while parsing the path within a select or expand query option."
		/// </summary>
		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x06001B17 RID: 6935 RVA: 0x0005B5A7 File Offset: 0x000597A7
		internal static string ExpandTreeNormalizer_NonPathInPropertyChain
		{
			get
			{
				return TextRes.GetString("ExpandTreeNormalizer_NonPathInPropertyChain");
			}
		}

		/// <summary>
		/// A string like "Term '{0}' is not valid in a $select or $expand expression."
		/// </summary>
		// Token: 0x06001B18 RID: 6936 RVA: 0x0005B5B4 File Offset: 0x000597B4
		internal static string UriSelectParser_TermIsNotValid(object p0)
		{
			return TextRes.GetString("UriSelectParser_TermIsNotValid", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Functions are not allowed in a $select expression, but one was found in the expression '{0}'."
		/// </summary>
		// Token: 0x06001B19 RID: 6937 RVA: 0x0005B5D8 File Offset: 0x000597D8
		internal static string UriSelectParser_FunctionsAreNotAllowed(object p0)
		{
			return TextRes.GetString("UriSelectParser_FunctionsAreNotAllowed", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Top option must be an integer, its set to '{0}' instead."
		/// </summary>
		// Token: 0x06001B1A RID: 6938 RVA: 0x0005B5FC File Offset: 0x000597FC
		internal static string UriSelectParser_InvalidTopOption(object p0)
		{
			return TextRes.GetString("UriSelectParser_InvalidTopOption", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Skip option must be an integer, its set to '{0}' instead."
		/// </summary>
		// Token: 0x06001B1B RID: 6939 RVA: 0x0005B620 File Offset: 0x00059820
		internal static string UriSelectParser_InvalidSkipOption(object p0)
		{
			return TextRes.GetString("UriSelectParser_InvalidSkipOption", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Found system token '{0}' in select or expand clause '{1}'."
		/// </summary>
		// Token: 0x06001B1C RID: 6940 RVA: 0x0005B644 File Offset: 0x00059844
		internal static string UriSelectParser_SystemTokenInSelectExpand(object p0, object p1)
		{
			return TextRes.GetString("UriSelectParser_SystemTokenInSelectExpand", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "A service root URI must be provided to the ODataUriParser in order to use this method."
		/// </summary>
		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06001B1D RID: 6941 RVA: 0x0005B66B File Offset: 0x0005986B
		internal static string UriParser_NeedServiceRootForThisOverload
		{
			get
			{
				return TextRes.GetString("UriParser_NeedServiceRootForThisOverload");
			}
		}

		/// <summary>
		/// A string like "The URI '{0}' must be an absolute URI."
		/// </summary>
		// Token: 0x06001B1E RID: 6942 RVA: 0x0005B678 File Offset: 0x00059878
		internal static string UriParser_UriMustBeAbsolute(object p0)
		{
			return TextRes.GetString("UriParser_UriMustBeAbsolute", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The limit must be greater than or equal to zero"
		/// </summary>
		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06001B1F RID: 6943 RVA: 0x0005B69B File Offset: 0x0005989B
		internal static string UriParser_NegativeLimit
		{
			get
			{
				return TextRes.GetString("UriParser_NegativeLimit");
			}
		}

		/// <summary>
		/// A string like "The result of parsing $expand contained at least {0} items, but the maximum allowed is {1}."
		/// </summary>
		// Token: 0x06001B20 RID: 6944 RVA: 0x0005B6A8 File Offset: 0x000598A8
		internal static string UriParser_ExpandCountExceeded(object p0, object p1)
		{
			return TextRes.GetString("UriParser_ExpandCountExceeded", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The result of parsing $expand was at least {0} items deep, but the maximum allowed is {1}."
		/// </summary>
		// Token: 0x06001B21 RID: 6945 RVA: 0x0005B6D0 File Offset: 0x000598D0
		internal static string UriParser_ExpandDepthExceeded(object p0, object p1)
		{
			return TextRes.GetString("UriParser_ExpandDepthExceeded", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The service operation '{0}' is missing a ODataServiceOperationResultKind attribute."
		/// </summary>
		// Token: 0x06001B22 RID: 6946 RVA: 0x0005B6F8 File Offset: 0x000598F8
		internal static string PathParser_ServiceOperationWithoutResultKindAttribute(object p0)
		{
			return TextRes.GetString("PathParser_ServiceOperationWithoutResultKindAttribute", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Functions are not supported in this version. Only Actions and Service Operations are supported."
		/// </summary>
		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06001B23 RID: 6947 RVA: 0x0005B71B File Offset: 0x0005991B
		internal static string PathParser_FunctionsAreNotSupported
		{
			get
			{
				return TextRes.GetString("PathParser_FunctionsAreNotSupported");
			}
		}

		/// <summary>
		/// A string like "Multiple Service Operations with the name '{0}' were found. There can only be one Service Operation with a given name in a model."
		/// </summary>
		// Token: 0x06001B24 RID: 6948 RVA: 0x0005B728 File Offset: 0x00059928
		internal static string PathParser_ServiceOperationsWithSameName(object p0)
		{
			return TextRes.GetString("PathParser_ServiceOperationsWithSameName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The request URI is not valid. $links cannot be applied to the segment '{0}' since $links can only follow an entity segment."
		/// </summary>
		// Token: 0x06001B25 RID: 6949 RVA: 0x0005B74C File Offset: 0x0005994C
		internal static string PathParser_LinksNotSupported(object p0)
		{
			return TextRes.GetString("PathParser_LinksNotSupported", new object[] { p0 });
		}

		/// <summary>
		/// A string like "$value cannot be applied to a collection."
		/// </summary>
		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06001B26 RID: 6950 RVA: 0x0005B76F File Offset: 0x0005996F
		internal static string PathParser_CannotUseValueOnCollection
		{
			get
			{
				return TextRes.GetString("PathParser_CannotUseValueOnCollection");
			}
		}

		/// <summary>
		/// A string like "The type '{0}' does not inherit from and is not a base type of '{1}'. The type of '{2}' must be related to the Type of the EntitySet."
		/// </summary>
		// Token: 0x06001B27 RID: 6951 RVA: 0x0005B77C File Offset: 0x0005997C
		internal static string PathParser_TypeMustBeRelatedToSet(object p0, object p1, object p2)
		{
			return TextRes.GetString("PathParser_TypeMustBeRelatedToSet", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "A feed may contain a next page link, a delta link or neither, but must not contain both."
		/// </summary>
		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06001B28 RID: 6952 RVA: 0x0005B7A7 File Offset: 0x000599A7
		internal static string ODataFeed_MustNotContainBothNextPageLinkAndDeltaLink
		{
			get
			{
				return TextRes.GetString("ODataFeed_MustNotContainBothNextPageLinkAndDeltaLink");
			}
		}

		/// <summary>
		/// A string like "The last segment, and only the last segment, must be a navigation property in $expand."
		/// </summary>
		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x06001B29 RID: 6953 RVA: 0x0005B7B3 File Offset: 0x000599B3
		internal static string ODataExpandPath_OnlyLastSegmentMustBeNavigationProperty
		{
			get
			{
				return TextRes.GetString("ODataExpandPath_OnlyLastSegmentMustBeNavigationProperty");
			}
		}

		/// <summary>
		/// A string like "Found a segment of type '{0} in an expand path, but only NavigationProperty and Type segments are allowed."
		/// </summary>
		// Token: 0x06001B2A RID: 6954 RVA: 0x0005B7C0 File Offset: 0x000599C0
		internal static string ODataExpandPath_InvalidExpandPathSegment(object p0)
		{
			return TextRes.GetString("ODataExpandPath_InvalidExpandPathSegment", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The last segment in a $select cannot be a TypeSegment."
		/// </summary>
		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06001B2B RID: 6955 RVA: 0x0005B7E3 File Offset: 0x000599E3
		internal static string ODataSelectPath_CannotEndInTypeSegment
		{
			get
			{
				return TextRes.GetString("ODataSelectPath_CannotEndInTypeSegment");
			}
		}

		/// <summary>
		/// A string like "Found a segment of type '{0} in a select path, but only TypeSegment, NavigationPropertySegment, PropertySegment, OperationSegment or OpenPropertySegments are allowed."
		/// </summary>
		// Token: 0x06001B2C RID: 6956 RVA: 0x0005B7F0 File Offset: 0x000599F0
		internal static string ODataSelectPath_InvalidSelectPathSegmentType(object p0)
		{
			return TextRes.GetString("ODataSelectPath_InvalidSelectPathSegmentType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An operation can only be the last segment in $select."
		/// </summary>
		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06001B2D RID: 6957 RVA: 0x0005B813 File Offset: 0x00059A13
		internal static string ODataSelectPath_OperationSegmentCanOnlyBeLastSegment
		{
			get
			{
				return TextRes.GetString("ODataSelectPath_OperationSegmentCanOnlyBeLastSegment");
			}
		}

		/// <summary>
		/// A string like "A navigation property can only be the last segment in $select."
		/// </summary>
		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06001B2E RID: 6958 RVA: 0x0005B81F File Offset: 0x00059A1F
		internal static string ODataSelectPath_NavPropSegmentCanOnlyBeLastSegment
		{
			get
			{
				return TextRes.GetString("ODataSelectPath_NavPropSegmentCanOnlyBeLastSegment");
			}
		}

		/// <summary>
		/// A string like "The Entity Set of the operation '{0}' is not specified. This is most likely an error in the IEdmModel."
		/// </summary>
		// Token: 0x06001B2F RID: 6959 RVA: 0x0005B82C File Offset: 0x00059A2C
		internal static string RequestUriProcessor_EntitySetNotSpecified(object p0)
		{
			return TextRes.GetString("RequestUriProcessor_EntitySetNotSpecified", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The target Entity Set of Navigation Property '{0}' could not be found. This is most likely an error in the IEdmModel."
		/// </summary>
		// Token: 0x06001B30 RID: 6960 RVA: 0x0005B850 File Offset: 0x00059A50
		internal static string RequestUriProcessor_TargetEntitySetNotFound(object p0)
		{
			return TextRes.GetString("RequestUriProcessor_TargetEntitySetNotFound", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The function overloads matching '{0}' are invalid. This is most likely an error in the IEdmModel."
		/// </summary>
		// Token: 0x06001B31 RID: 6961 RVA: 0x0005B874 File Offset: 0x00059A74
		internal static string RequestUriProcessor_FoundInvalidFunctionImport(object p0)
		{
			return TextRes.GetString("RequestUriProcessor_FoundInvalidFunctionImport", new object[] { p0 });
		}

		/// <summary>
		/// A string like "No type could be computed for this Segment since there were multiple possible operations with varying return types."
		/// </summary>
		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06001B32 RID: 6962 RVA: 0x0005B897 File Offset: 0x00059A97
		internal static string OperationSegment_ReturnTypeForMultipleOverloads
		{
			get
			{
				return TextRes.GetString("OperationSegment_ReturnTypeForMultipleOverloads");
			}
		}

		/// <summary>
		/// A string like "The return type from the operation is not possible with the given entity set."
		/// </summary>
		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06001B33 RID: 6963 RVA: 0x0005B8A3 File Offset: 0x00059AA3
		internal static string OperationSegment_CannotReturnNull
		{
			get
			{
				return TextRes.GetString("OperationSegment_CannotReturnNull");
			}
		}

		/// <summary>
		/// A string like "Please construct this SingleValueFunctionCallNode using the IEnumerable&lt;IEdmFunctionImport&gt; overload before accessing FunctionImports."
		/// </summary>
		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06001B34 RID: 6964 RVA: 0x0005B8AF File Offset: 0x00059AAF
		internal static string SingleValueFunctionCallNode_FunctionImportsWithLegacyConstructor
		{
			get
			{
				return TextRes.GetString("SingleValueFunctionCallNode_FunctionImportsWithLegacyConstructor");
			}
		}

		/// <summary>
		/// A string like "Please construct this SingleEntityFunctionCallNode using the IEnumerable&lt;IEdmFunctionImport&gt; overload before accessing FunctionImports."
		/// </summary>
		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06001B35 RID: 6965 RVA: 0x0005B8BB File Offset: 0x00059ABB
		internal static string SingleEntityFunctionCallNode_CallFunctionImportsUsingLegacyConstructor
		{
			get
			{
				return TextRes.GetString("SingleEntityFunctionCallNode_CallFunctionImportsUsingLegacyConstructor");
			}
		}

		/// <summary>
		/// A string like "Calling the wrong overload to convert named values to type."
		/// </summary>
		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06001B36 RID: 6966 RVA: 0x0005B8C7 File Offset: 0x00059AC7
		internal static string SegmentArgumentParser_TryConvertValuesForNamedValues
		{
			get
			{
				return TextRes.GetString("SegmentArgumentParser_TryConvertValuesForNamedValues");
			}
		}

		/// <summary>
		/// A string like "Cannot use a non-primitive type as a parameter."
		/// </summary>
		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x06001B37 RID: 6967 RVA: 0x0005B8D3 File Offset: 0x00059AD3
		internal static string SegmentArgumentParser_TryConvertValuesToNonPrimitive
		{
			get
			{
				return TextRes.GetString("SegmentArgumentParser_TryConvertValuesToNonPrimitive");
			}
		}

		/// <summary>
		/// A string like "Calling the wrong overload to convert positional values to type."
		/// </summary>
		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x06001B38 RID: 6968 RVA: 0x0005B8DF File Offset: 0x00059ADF
		internal static string SegmentArgumentParser_TryConvertValuesForPositionalValues
		{
			get
			{
				return TextRes.GetString("SegmentArgumentParser_TryConvertValuesForPositionalValues");
			}
		}

		/// <summary>
		/// A string like "Unable to resolve function overloads to a single function. There was more than one function in the model with name '{0}' and parameter names '{1}'."
		/// </summary>
		// Token: 0x06001B39 RID: 6969 RVA: 0x0005B8EC File Offset: 0x00059AEC
		internal static string FunctionOverloadResolver_NoSingleMatchFound(object p0, object p1)
		{
			return TextRes.GetString("FunctionOverloadResolver_NoSingleMatchFound", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Multiple action overloads were found with the same binding parameter for '{0}'."
		/// </summary>
		// Token: 0x06001B3A RID: 6970 RVA: 0x0005B914 File Offset: 0x00059B14
		internal static string FunctionOverloadResolver_MultipleActionOverloads(object p0)
		{
			return TextRes.GetString("FunctionOverloadResolver_MultipleActionOverloads", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Empty segment encountered in request URL. Please make sure that a valid request URL is specified."
		/// </summary>
		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x06001B3B RID: 6971 RVA: 0x0005B937 File Offset: 0x00059B37
		internal static string RequestUriProcessor_EmptySegmentInRequestUrl
		{
			get
			{
				return TextRes.GetString("RequestUriProcessor_EmptySegmentInRequestUrl");
			}
		}

		/// <summary>
		/// A string like "Bad Request - Error in query syntax."
		/// </summary>
		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x06001B3C RID: 6972 RVA: 0x0005B943 File Offset: 0x00059B43
		internal static string RequestUriProcessor_SyntaxError
		{
			get
			{
				return TextRes.GetString("RequestUriProcessor_SyntaxError");
			}
		}

		/// <summary>
		/// A string like "The request URI is not valid. The segment '{0}' is not valid. Since the uri contains the '{1}' segment, there must be only one segment specified after that."
		/// </summary>
		// Token: 0x06001B3D RID: 6973 RVA: 0x0005B950 File Offset: 0x00059B50
		internal static string RequestUriProcessor_CannotSpecifyAfterPostLinkSegment(object p0, object p1)
		{
			return TextRes.GetString("RequestUriProcessor_CannotSpecifyAfterPostLinkSegment", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The request URI is not valid, the segment $count cannot be applied to the root of the service."
		/// </summary>
		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06001B3E RID: 6974 RVA: 0x0005B977 File Offset: 0x00059B77
		internal static string RequestUriProcessor_CountOnRoot
		{
			get
			{
				return TextRes.GetString("RequestUriProcessor_CountOnRoot");
			}
		}

		/// <summary>
		/// A string like "The request URI is not valid. The segment '{0}' must be the last segment in the URI because it is one of the following: $batch, $value, $metadata, a collection property, a named media resource, a service operation that does not return a value, or a service action."
		/// </summary>
		// Token: 0x06001B3F RID: 6975 RVA: 0x0005B984 File Offset: 0x00059B84
		internal static string RequestUriProcessor_MustBeLeafSegment(object p0)
		{
			return TextRes.GetString("RequestUriProcessor_MustBeLeafSegment", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The request URI is not valid. The segment '{0}' must refer to a navigation property since the previous segment identifier is '{1}'."
		/// </summary>
		// Token: 0x06001B40 RID: 6976 RVA: 0x0005B9A8 File Offset: 0x00059BA8
		internal static string RequestUriProcessor_LinkSegmentMustBeFollowedByEntitySegment(object p0, object p1)
		{
			return TextRes.GetString("RequestUriProcessor_LinkSegmentMustBeFollowedByEntitySegment", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The request URI is not valid. There must a segment specified after the '{0}' segment and the segment must refer to a entity resource."
		/// </summary>
		// Token: 0x06001B41 RID: 6977 RVA: 0x0005B9D0 File Offset: 0x00059BD0
		internal static string RequestUriProcessor_MissingSegmentAfterLink(object p0)
		{
			return TextRes.GetString("RequestUriProcessor_MissingSegmentAfterLink", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The request URI is not valid, $count cannot be applied to the segment '{0}' since $count can only follow a resource segment."
		/// </summary>
		// Token: 0x06001B42 RID: 6978 RVA: 0x0005B9F4 File Offset: 0x00059BF4
		internal static string RequestUriProcessor_CountNotSupported(object p0)
		{
			return TextRes.GetString("RequestUriProcessor_CountNotSupported", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The request URI is not valid, since the segment '{0}' refers to a singleton, and the segment '{1}' can only follow a resource collection."
		/// </summary>
		// Token: 0x06001B43 RID: 6979 RVA: 0x0005BA18 File Offset: 0x00059C18
		internal static string RequestUriProcessor_CannotQuerySingletons(object p0, object p1)
		{
			return TextRes.GetString("RequestUriProcessor_CannotQuerySingletons", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The request URI is not valid. Since the segment '{0}' refers to a collection, this must be the last segment in the request URI. All intermediate segments must refer to a single resource."
		/// </summary>
		// Token: 0x06001B44 RID: 6980 RVA: 0x0005BA40 File Offset: 0x00059C40
		internal static string RequestUriProcessor_CannotQueryCollections(object p0)
		{
			return TextRes.GetString("RequestUriProcessor_CannotQueryCollections", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The request URI is not valid. The segment '{0}' cannot include key predicates, however it may end with empty parenthesis."
		/// </summary>
		// Token: 0x06001B45 RID: 6981 RVA: 0x0005BA64 File Offset: 0x00059C64
		internal static string RequestUriProcessor_SegmentDoesNotSupportKeyPredicates(object p0)
		{
			return TextRes.GetString("RequestUriProcessor_SegmentDoesNotSupportKeyPredicates", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The segment '{1}' in the request URI is not valid. The segment '{0}' refers to a primitive property, function, or service operation, so the only supported value from the next segment is '$value'."
		/// </summary>
		// Token: 0x06001B46 RID: 6982 RVA: 0x0005BA88 File Offset: 0x00059C88
		internal static string RequestUriProcessor_ValueSegmentAfterScalarPropertySegment(object p0, object p1)
		{
			return TextRes.GetString("RequestUriProcessor_ValueSegmentAfterScalarPropertySegment", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The type '{0}' specified in the URI is neither a base type nor a sub-type of the previously-specified type '{1}'."
		/// </summary>
		// Token: 0x06001B47 RID: 6983 RVA: 0x0005BAB0 File Offset: 0x00059CB0
		internal static string RequestUriProcessor_InvalidTypeIdentifier_UnrelatedType(object p0, object p1)
		{
			return TextRes.GetString("RequestUriProcessor_InvalidTypeIdentifier_UnrelatedType", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Complex types can not be marked as 'Open'. Error occurred for type '{0}'."
		/// </summary>
		// Token: 0x06001B48 RID: 6984 RVA: 0x0005BAD8 File Offset: 0x00059CD8
		internal static string ResourceType_ComplexTypeCannotBeOpen(object p0)
		{
			return TextRes.GetString("ResourceType_ComplexTypeCannotBeOpen", new object[] { p0 });
		}

		/// <summary>
		/// A string like "$value must not be specified for spatial values."
		/// </summary>
		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06001B49 RID: 6985 RVA: 0x0005BAFB File Offset: 0x00059CFB
		internal static string BadRequest_ValuesCannotBeReturnedForSpatialTypes
		{
			get
			{
				return TextRes.GetString("BadRequest_ValuesCannotBeReturnedForSpatialTypes");
			}
		}

		/// <summary>
		/// A string like "Open navigation properties are not supported on OpenTypes. Property name: '{0}'."
		/// </summary>
		// Token: 0x06001B4A RID: 6986 RVA: 0x0005BB08 File Offset: 0x00059D08
		internal static string OpenNavigationPropertiesNotSupportedOnOpenTypes(object p0)
		{
			return TextRes.GetString("OpenNavigationPropertiesNotSupportedOnOpenTypes", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Error processing request stream. In batch mode, a resource can be cross-referenced only for bind/unbind operations. "
		/// </summary>
		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06001B4B RID: 6987 RVA: 0x0005BB2B File Offset: 0x00059D2B
		internal static string BadRequest_ResourceCanBeCrossReferencedOnlyForBindOperation
		{
			get
			{
				return TextRes.GetString("BadRequest_ResourceCanBeCrossReferencedOnlyForBindOperation");
			}
		}

		/// <summary>
		/// A string like "The response requires that version {0} of the protocol be used, but the MaxProtocolVersion of the data service is set to {1}."
		/// </summary>
		// Token: 0x06001B4C RID: 6988 RVA: 0x0005BB38 File Offset: 0x00059D38
		internal static string DataServiceConfiguration_ResponseVersionIsBiggerThanProtocolVersion(object p0, object p1)
		{
			return TextRes.GetString("DataServiceConfiguration_ResponseVersionIsBiggerThanProtocolVersion", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The number of keys specified in the URI does not match number of key properties for the resource '{0}'."
		/// </summary>
		// Token: 0x06001B4D RID: 6989 RVA: 0x0005BB60 File Offset: 0x00059D60
		internal static string BadRequest_KeyCountMismatch(object p0)
		{
			return TextRes.GetString("BadRequest_KeyCountMismatch", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Segments with multiple key values must specify them in 'name=value' form."
		/// </summary>
		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x06001B4E RID: 6990 RVA: 0x0005BB83 File Offset: 0x00059D83
		internal static string RequestUriProcessor_KeysMustBeNamed
		{
			get
			{
				return TextRes.GetString("RequestUriProcessor_KeysMustBeNamed");
			}
		}

		/// <summary>
		/// A string like "Resource not found for the segment '{0}'."
		/// </summary>
		// Token: 0x06001B4F RID: 6991 RVA: 0x0005BB90 File Offset: 0x00059D90
		internal static string RequestUriProcessor_ResourceNotFound(object p0)
		{
			return TextRes.GetString("RequestUriProcessor_ResourceNotFound", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Batched service action '{0}' cannot be invoked because it was bound to an entity created in the same changeset."
		/// </summary>
		// Token: 0x06001B50 RID: 6992 RVA: 0x0005BBB4 File Offset: 0x00059DB4
		internal static string RequestUriProcessor_BatchedActionOnEntityCreatedInSameChangeset(object p0)
		{
			return TextRes.GetString("RequestUriProcessor_BatchedActionOnEntityCreatedInSameChangeset", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Resource Not Found - '{0}' refers to a service operation or function which does not allow further composition."
		/// </summary>
		// Token: 0x06001B51 RID: 6993 RVA: 0x0005BBD8 File Offset: 0x00059DD8
		internal static string RequestUriProcessor_IEnumerableServiceOperationsCannotBeFurtherComposed(object p0)
		{
			return TextRes.GetString("RequestUriProcessor_IEnumerableServiceOperationsCannotBeFurtherComposed", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Forbidden"
		/// </summary>
		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x06001B52 RID: 6994 RVA: 0x0005BBFB File Offset: 0x00059DFB
		internal static string RequestUriProcessor_Forbidden
		{
			get
			{
				return TextRes.GetString("RequestUriProcessor_Forbidden");
			}
		}

		/// <summary>
		/// A string like "Found an operation bound to a non-entity type."
		/// </summary>
		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x06001B53 RID: 6995 RVA: 0x0005BC07 File Offset: 0x00059E07
		internal static string RequestUriProcessor_OperationSegmentBoundToANonEntityType
		{
			get
			{
				return TextRes.GetString("RequestUriProcessor_OperationSegmentBoundToANonEntityType");
			}
		}

		/// <summary>
		/// A string like "An internal error '{0}' occurred."
		/// </summary>
		// Token: 0x06001B54 RID: 6996 RVA: 0x0005BC14 File Offset: 0x00059E14
		internal static string General_InternalError(object p0)
		{
			return TextRes.GetString("General_InternalError", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A non-negative integer value was expected, but the value '{0}' is not a valid non-negative integer."
		/// </summary>
		// Token: 0x06001B55 RID: 6997 RVA: 0x0005BC38 File Offset: 0x00059E38
		internal static string ExceptionUtils_CheckIntegerNotNegative(object p0)
		{
			return TextRes.GetString("ExceptionUtils_CheckIntegerNotNegative", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A positive integer value was expected, but the value '{0}' is not a valid positive integer."
		/// </summary>
		// Token: 0x06001B56 RID: 6998 RVA: 0x0005BC5C File Offset: 0x00059E5C
		internal static string ExceptionUtils_CheckIntegerPositive(object p0)
		{
			return TextRes.GetString("ExceptionUtils_CheckIntegerPositive", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A positive long value was expected; however, the value '{0}' is not a valid positive long value."
		/// </summary>
		// Token: 0x06001B57 RID: 6999 RVA: 0x0005BC80 File Offset: 0x00059E80
		internal static string ExceptionUtils_CheckLongPositive(object p0)
		{
			return TextRes.GetString("ExceptionUtils_CheckLongPositive", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Value cannot be null or empty."
		/// </summary>
		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x06001B58 RID: 7000 RVA: 0x0005BCA3 File Offset: 0x00059EA3
		internal static string ExceptionUtils_ArgumentStringNullOrEmpty
		{
			get
			{
				return TextRes.GetString("ExceptionUtils_ArgumentStringNullOrEmpty");
			}
		}

		/// <summary>
		/// A string like "An identifier was expected at position {0}."
		/// </summary>
		// Token: 0x06001B59 RID: 7001 RVA: 0x0005BCB0 File Offset: 0x00059EB0
		internal static string ExpressionToken_IdentifierExpected(object p0)
		{
			return TextRes.GetString("ExpressionToken_IdentifierExpected", new object[] { p0 });
		}

		/// <summary>
		/// A string like "There is an unterminated string literal at position {0} in '{1}'."
		/// </summary>
		// Token: 0x06001B5A RID: 7002 RVA: 0x0005BCD4 File Offset: 0x00059ED4
		internal static string ExpressionLexer_UnterminatedStringLiteral(object p0, object p1)
		{
			return TextRes.GetString("ExpressionLexer_UnterminatedStringLiteral", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Syntax error: character '{0}' is not valid at position {1} in '{2}'."
		/// </summary>
		// Token: 0x06001B5B RID: 7003 RVA: 0x0005BCFC File Offset: 0x00059EFC
		internal static string ExpressionLexer_InvalidCharacter(object p0, object p1, object p2)
		{
			return TextRes.GetString("ExpressionLexer_InvalidCharacter", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "Syntax error at position {0} in '{1}'."
		/// </summary>
		// Token: 0x06001B5C RID: 7004 RVA: 0x0005BD28 File Offset: 0x00059F28
		internal static string ExpressionLexer_SyntaxError(object p0, object p1)
		{
			return TextRes.GetString("ExpressionLexer_SyntaxError", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "There is an unterminated literal at position {0} in '{1}'."
		/// </summary>
		// Token: 0x06001B5D RID: 7005 RVA: 0x0005BD50 File Offset: 0x00059F50
		internal static string ExpressionLexer_UnterminatedLiteral(object p0, object p1)
		{
			return TextRes.GetString("ExpressionLexer_UnterminatedLiteral", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "A digit was expected at position {0} in '{1}'."
		/// </summary>
		// Token: 0x06001B5E RID: 7006 RVA: 0x0005BD78 File Offset: 0x00059F78
		internal static string ExpressionLexer_DigitExpected(object p0, object p1)
		{
			return TextRes.GetString("ExpressionLexer_DigitExpected", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Found an unbalanced bracket expression."
		/// </summary>
		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x06001B5F RID: 7007 RVA: 0x0005BD9F File Offset: 0x00059F9F
		internal static string ExpressionLexer_UnbalancedBracketExpression
		{
			get
			{
				return TextRes.GetString("ExpressionLexer_UnbalancedBracketExpression");
			}
		}

		/// <summary>
		/// A string like "Unrecognized '{0}' literal '{1}' at '{2}' in '{3}'."
		/// </summary>
		// Token: 0x06001B60 RID: 7008 RVA: 0x0005BDAC File Offset: 0x00059FAC
		internal static string UriQueryExpressionParser_UnrecognizedLiteral(object p0, object p1, object p2, object p3)
		{
			return TextRes.GetString("UriQueryExpressionParser_UnrecognizedLiteral", new object[] { p0, p1, p2, p3 });
		}

		/// <summary>
		/// A string like "Invalid JSON. An unexpected comma was found in scope '{0}'. A comma is only valid between properties of an object or between elements of an array."
		/// </summary>
		// Token: 0x06001B61 RID: 7009 RVA: 0x0005BDDC File Offset: 0x00059FDC
		internal static string JsonReader_UnexpectedComma(object p0)
		{
			return TextRes.GetString("JsonReader_UnexpectedComma", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Invalid JSON. More than one value was found at the root of the JSON content. JSON content can only have one value at the root level, which is an array, an object or a primitive value."
		/// </summary>
		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x06001B62 RID: 7010 RVA: 0x0005BDFF File Offset: 0x00059FFF
		internal static string JsonReader_MultipleTopLevelValues
		{
			get
			{
				return TextRes.GetString("JsonReader_MultipleTopLevelValues");
			}
		}

		/// <summary>
		/// A string like "Invalid JSON. Unexpected end of input was found in JSON content. Not all object and array scopes were closed."
		/// </summary>
		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x06001B63 RID: 7011 RVA: 0x0005BE0B File Offset: 0x0005A00B
		internal static string JsonReader_EndOfInputWithOpenScope
		{
			get
			{
				return TextRes.GetString("JsonReader_EndOfInputWithOpenScope");
			}
		}

		/// <summary>
		/// A string like "Invalid JSON. Unexpected token '{0}'."
		/// </summary>
		// Token: 0x06001B64 RID: 7012 RVA: 0x0005BE18 File Offset: 0x0005A018
		internal static string JsonReader_UnexpectedToken(object p0)
		{
			return TextRes.GetString("JsonReader_UnexpectedToken", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Invalid JSON. A token was not recognized in the JSON content."
		/// </summary>
		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x06001B65 RID: 7013 RVA: 0x0005BE3B File Offset: 0x0005A03B
		internal static string JsonReader_UnrecognizedToken
		{
			get
			{
				return TextRes.GetString("JsonReader_UnrecognizedToken");
			}
		}

		/// <summary>
		/// A string like "Invalid JSON. A colon character ':' is expected after the property name '{0}', but none was found."
		/// </summary>
		// Token: 0x06001B66 RID: 7014 RVA: 0x0005BE48 File Offset: 0x0005A048
		internal static string JsonReader_MissingColon(object p0)
		{
			return TextRes.GetString("JsonReader_MissingColon", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Invalid JSON. An unrecognized escape sequence '{0}' was found in a JSON string value."
		/// </summary>
		// Token: 0x06001B67 RID: 7015 RVA: 0x0005BE6C File Offset: 0x0005A06C
		internal static string JsonReader_UnrecognizedEscapeSequence(object p0)
		{
			return TextRes.GetString("JsonReader_UnrecognizedEscapeSequence", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Invalid JSON. Unexpected end of input reached while processing a JSON string value."
		/// </summary>
		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x06001B68 RID: 7016 RVA: 0x0005BE8F File Offset: 0x0005A08F
		internal static string JsonReader_UnexpectedEndOfString
		{
			get
			{
				return TextRes.GetString("JsonReader_UnexpectedEndOfString");
			}
		}

		/// <summary>
		/// A string like "Invalid JSON. The value '{0}' is not a valid number."
		/// </summary>
		// Token: 0x06001B69 RID: 7017 RVA: 0x0005BE9C File Offset: 0x0005A09C
		internal static string JsonReader_InvalidNumberFormat(object p0)
		{
			return TextRes.GetString("JsonReader_InvalidNumberFormat", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Invalid JSON. A comma character ',' was expected in scope '{0}'. Every two elements in an array and properties of an object must be separated by commas."
		/// </summary>
		// Token: 0x06001B6A RID: 7018 RVA: 0x0005BEC0 File Offset: 0x0005A0C0
		internal static string JsonReader_MissingComma(object p0)
		{
			return TextRes.GetString("JsonReader_MissingComma", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Invalid JSON. The property name '{0}' is not valid. The name of a property cannot be empty."
		/// </summary>
		// Token: 0x06001B6B RID: 7019 RVA: 0x0005BEE4 File Offset: 0x0005A0E4
		internal static string JsonReader_InvalidPropertyNameOrUnexpectedComma(object p0)
		{
			return TextRes.GetString("JsonReader_InvalidPropertyNameOrUnexpectedComma", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An unexpected '{1}' node was found when reading from the JSON reader. A '{0}' node was expected."
		/// </summary>
		// Token: 0x06001B6C RID: 7020 RVA: 0x0005BF08 File Offset: 0x0005A108
		internal static string JsonReaderExtensions_UnexpectedNodeDetected(object p0, object p1)
		{
			return TextRes.GetString("JsonReaderExtensions_UnexpectedNodeDetected", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Cannot read the value '{0}' for the property '{1}' as a quoted JSON string value."
		/// </summary>
		// Token: 0x06001B6D RID: 7021 RVA: 0x0005BF30 File Offset: 0x0005A130
		internal static string JsonReaderExtensions_CannotReadPropertyValueAsString(object p0, object p1)
		{
			return TextRes.GetString("JsonReaderExtensions_CannotReadPropertyValueAsString", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Cannot read the value '{0}' as a quoted JSON string value."
		/// </summary>
		// Token: 0x06001B6E RID: 7022 RVA: 0x0005BF58 File Offset: 0x0005A158
		internal static string JsonReaderExtensions_CannotReadValueAsString(object p0)
		{
			return TextRes.GetString("JsonReaderExtensions_CannotReadValueAsString", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Cannot read the value '{0}' as a double numeric value."
		/// </summary>
		// Token: 0x06001B6F RID: 7023 RVA: 0x0005BF7C File Offset: 0x0005A17C
		internal static string JsonReaderExtensions_CannotReadValueAsDouble(object p0)
		{
			return TextRes.GetString("JsonReaderExtensions_CannotReadValueAsDouble", new object[] { p0 });
		}
	}
}
