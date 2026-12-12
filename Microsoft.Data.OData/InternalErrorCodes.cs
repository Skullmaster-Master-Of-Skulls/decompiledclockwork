using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// An enumeration that lists the internal errors.
	/// </summary>
	// Token: 0x02000293 RID: 659
	internal enum InternalErrorCodes
	{
		/// <summary>Unreachable codepath in ODataWriterCore.WriteEnd</summary>
		// Token: 0x04000872 RID: 2162
		ODataWriterCore_WriteEnd_UnreachableCodePath,
		/// <summary>Unreachable codepath in ODataWriterCore.ValidateTransition</summary>
		// Token: 0x04000873 RID: 2163
		ODataWriterCore_ValidateTransition_UnreachableCodePath,
		/// <summary>Unreachable codepath in ODataWriterCore.Scope.Create</summary>
		// Token: 0x04000874 RID: 2164
		ODataWriterCore_Scope_Create_UnreachableCodePath,
		/// <summary>Unreachable codepath in ODataWriterCore.DuplicatePropertyNamesChecker.</summary>
		// Token: 0x04000875 RID: 2165
		ODataWriterCore_DuplicatePropertyNamesChecker,
		/// <summary>Unreachable codepath in ODataWriterCore.ParentNavigationLinkScope.</summary>
		// Token: 0x04000876 RID: 2166
		ODataWriterCore_ParentNavigationLinkScope,
		/// <summary>Unreachable codepath in ODataUtils.VersionString</summary>
		// Token: 0x04000877 RID: 2167
		ODataUtils_VersionString_UnreachableCodePath,
		/// <summary>Unreachable codepath in ODataUtilsInternal.ToDataServiceVersion</summary>
		// Token: 0x04000878 RID: 2168
		ODataUtilsInternal_ToDataServiceVersion_UnreachableCodePath,
		/// <summary>Unreachable codepath in ODataUtilsInternal.IsPayloadKindSupported</summary>
		// Token: 0x04000879 RID: 2169
		ODataUtilsInternal_IsPayloadKindSupported_UnreachableCodePath,
		/// <summary>Unreachable codepath in ODataUtils.GetDefaultEncoding</summary>
		// Token: 0x0400087A RID: 2170
		ODataUtils_GetDefaultEncoding_UnreachableCodePath,
		/// <summary>Unreachable codepath in ODataUtils.ParseSerializableEpmAnnotations</summary>
		// Token: 0x0400087B RID: 2171
		ODataUtils_ParseSerializableEpmAnnotations_UnreachableCodePath,
		/// <summary>Unreachable codepath in ODataMessageWriter.WriteProperty</summary>
		// Token: 0x0400087C RID: 2172
		ODataMessageWriter_WriteProperty,
		/// <summary>Unreachable codepath in ODataMessageWriter.WriteEntityReferenceLink</summary>
		// Token: 0x0400087D RID: 2173
		ODataMessageWriter_WriteEntityReferenceLink,
		/// <summary>Unreachable codepath in ODataMessageWriter.WriteEntityReferenceLinks</summary>
		// Token: 0x0400087E RID: 2174
		ODataMessageWriter_WriteEntityReferenceLinks,
		/// <summary>Unreachable codepath in ODataMessageWriter.WriteError</summary>
		// Token: 0x0400087F RID: 2175
		ODataMessageWriter_WriteError,
		/// <summary>Unreachable codepath in ODataMessageWriter.WriteServiceDocument</summary>
		// Token: 0x04000880 RID: 2176
		ODataMessageWriter_WriteServiceDocument,
		/// <summary>Unreachable codepath in ODataMessageWriter.WriteMetadataDocument</summary>
		// Token: 0x04000881 RID: 2177
		ODataMessageWriter_WriteMetadataDocument,
		/// <summary>Unreachable codepath in EpmSyndicationWriter.WriteEntryEpm when writing content target.</summary>
		// Token: 0x04000882 RID: 2178
		EpmSyndicationWriter_WriteEntryEpm_ContentTarget,
		/// <summary>Unreachable codepath in EpmSyndicationWriter.CreateAtomTextConstruct when converting text kind from Syndication enumeration.</summary>
		// Token: 0x04000883 RID: 2179
		EpmSyndicationWriter_CreateAtomTextConstruct,
		/// <summary>Unreachable codepath in EpmSyndicationWriter.WritePersonEpm.</summary>
		// Token: 0x04000884 RID: 2180
		EpmSyndicationWriter_WritePersonEpm,
		/// <summary>Unhandled EpmTargetPathSegment.SegmentName in EpmSyndicationWriter.WriteParentSegment.</summary>
		// Token: 0x04000885 RID: 2181
		EpmSyndicationWriter_WriteParentSegment_TargetSegmentName,
		/// <summary>Unreachable codepath in ODataAtomConvert.ToString(AtomTextConstructKind)</summary>
		// Token: 0x04000886 RID: 2182
		ODataAtomConvert_ToString,
		/// <summary>Unreachable codepath in ODataCollectionWriter.CreateCollectionWriter</summary>
		// Token: 0x04000887 RID: 2183
		ODataCollectionWriter_CreateCollectionWriter_UnreachableCodePath,
		/// <summary>Unreachable codepath in ODataCollectionWriterCore.ValidateTransition</summary>
		// Token: 0x04000888 RID: 2184
		ODataCollectionWriterCore_ValidateTransition_UnreachableCodePath,
		/// <summary>Unreachable codepath in ODataCollectionWriterCore.WriteEnd</summary>
		// Token: 0x04000889 RID: 2185
		ODataCollectionWriterCore_WriteEnd_UnreachableCodePath,
		/// <summary>Unreachable codepath in ODataParameterWriter.CreateParameterWriter</summary>
		// Token: 0x0400088A RID: 2186
		ODataParameterWriter_CannotCreateParameterWriterForFormat,
		/// <summary>Unreachable codepath in ODataParameterWriter.ValidateTransition</summary>
		// Token: 0x0400088B RID: 2187
		ODataParameterWriterCore_ValidateTransition_InvalidTransitionFromStart,
		/// <summary>Unreachable codepath in ODataParameterWriter.ValidateTransition</summary>
		// Token: 0x0400088C RID: 2188
		ODataParameterWriterCore_ValidateTransition_InvalidTransitionFromCanWriteParameter,
		/// <summary>Unreachable codepath in ODataParameterWriter.ValidateTransition</summary>
		// Token: 0x0400088D RID: 2189
		ODataParameterWriterCore_ValidateTransition_InvalidTransitionFromActiveSubWriter,
		/// <summary>Unreachable codepath in ODataParameterWriter.ValidateTransition</summary>
		// Token: 0x0400088E RID: 2190
		ODataParameterWriterCore_ValidateTransition_InvalidTransitionFromCompleted,
		/// <summary>Unreachable codepath in ODataParameterWriter.ValidateTransition</summary>
		// Token: 0x0400088F RID: 2191
		ODataParameterWriterCore_ValidateTransition_InvalidTransitionFromError,
		/// <summary>Unreachable codepath in ODataParameterWriter.ValidateTransition</summary>
		// Token: 0x04000890 RID: 2192
		ODataParameterWriterCore_ValidateTransition_UnreachableCodePath,
		/// <summary>Unreachable codepath in ODataParameterWriter.WriteEndImplementation</summary>
		// Token: 0x04000891 RID: 2193
		ODataParameterWriterCore_WriteEndImplementation_UnreachableCodePath,
		/// <summary>Unreachable codepath in ODataPathValidator.ValidateSegment root branch</summary>
		// Token: 0x04000892 RID: 2194
		QueryPathValidator_ValidateSegment_Root,
		/// <summary>Unreachable codepath in ODataPathValidator.ValidateSegment non-root branch</summary>
		// Token: 0x04000893 RID: 2195
		QueryPathValidator_ValidateSegment_NonRoot,
		/// <summary>Unreachable codepath in ODataBatchWriter.ValidateTransition</summary>
		// Token: 0x04000894 RID: 2196
		ODataBatchWriter_ValidateTransition_UnreachableCodePath,
		/// <summary>Unreachable codepath in ODataBatchWriter.ToText(this HttpMethod).</summary>
		// Token: 0x04000895 RID: 2197
		ODataBatchWriterUtils_HttpMethod_ToText_UnreachableCodePath,
		/// <summary>Unreachable codepath in ODataBatchReader.ReadImplementation.</summary>
		// Token: 0x04000896 RID: 2198
		ODataBatchReader_ReadImplementation,
		/// <summary>Unreachable codepath in ODataBatchReader.GetEndBoundary in state Completed.</summary>
		// Token: 0x04000897 RID: 2199
		ODataBatchReader_GetEndBoundary_Completed,
		/// <summary>Unreachable codepath in ODataBatchReader.GetEndBoundary in state Exception.</summary>
		// Token: 0x04000898 RID: 2200
		ODataBatchReader_GetEndBoundary_Exception,
		/// <summary>Unreachable codepath in ODataBatchReader.GetEndBoundary because of invalid enum value.</summary>
		// Token: 0x04000899 RID: 2201
		ODataBatchReader_GetEndBoundary_UnknownValue,
		/// <summary>Unreachable codepath in ODataBatchReaderStream.SkipToBoundary.</summary>
		// Token: 0x0400089A RID: 2202
		ODataBatchReaderStream_SkipToBoundary,
		/// <summary>Unreachable codepath in ODataBatchReaderStream.ReadLine.</summary>
		// Token: 0x0400089B RID: 2203
		ODataBatchReaderStream_ReadLine,
		/// <summary>Unreachable codepath in ODataBatchReaderStream.ReadWithDelimiter.</summary>
		// Token: 0x0400089C RID: 2204
		ODataBatchReaderStream_ReadWithDelimiter,
		/// <summary>Unreachable codepath in ODataBatchReaderStreamBuffer.ScanForBoundary.</summary>
		// Token: 0x0400089D RID: 2205
		ODataBatchReaderStreamBuffer_ScanForBoundary,
		/// <summary>Unreachable codepath in ODataBatchReaderStreamBuffer.ReadWithLength.</summary>
		// Token: 0x0400089E RID: 2206
		ODataBatchReaderStreamBuffer_ReadWithLength,
		/// <summary>Unreachable codepath in JsonReader.Read.</summary>
		// Token: 0x0400089F RID: 2207
		JsonReader_Read,
		/// <summary>Unreachable codepath in ODataReader.CreateReader.</summary>
		// Token: 0x040008A0 RID: 2208
		ODataReader_CreateReader_UnreachableCodePath,
		/// <summary>Unreachable codepath in ODataReaderCore.ReadImplementation.</summary>
		// Token: 0x040008A1 RID: 2209
		ODataReaderCore_ReadImplementation,
		/// <summary>Unreachable codepath in ODataReaderCoreAsync.ReadAsynchronously.</summary>
		// Token: 0x040008A2 RID: 2210
		ODataReaderCoreAsync_ReadAsynchronously,
		/// <summary>Unreachable codepath in ODataVerboseJsonEntryAndFeedDeserializer.ReadFeedProperty.</summary>
		// Token: 0x040008A3 RID: 2211
		ODataVerboseJsonEntryAndFeedDeserializer_ReadFeedProperty,
		/// <summary>Unreachable codepath in ODataVerboseJsonReader.ReadEntryStart.</summary>
		// Token: 0x040008A4 RID: 2212
		ODataVerboseJsonReader_ReadEntryStart,
		/// <summary>Unreachable codepath in ODataVerboseJsonPropertyAndValueDeserializer.ReadPropertyValue.</summary>
		// Token: 0x040008A5 RID: 2213
		ODataVerboseJsonPropertyAndValueDeserializer_ReadPropertyValue,
		/// <summary>Unreachable codepath in ODataCollectionReader.CreateReader.</summary>
		// Token: 0x040008A6 RID: 2214
		ODataCollectionReader_CreateReader_UnreachableCodePath,
		/// <summary>Unreachable codepath in ODataCollectionReaderCore.ReadImplementation.</summary>
		// Token: 0x040008A7 RID: 2215
		ODataCollectionReaderCore_ReadImplementation,
		/// <summary>Unreachable codepath in ODataCollectionReaderCoreAsync.ReadAsynchronously.</summary>
		// Token: 0x040008A8 RID: 2216
		ODataCollectionReaderCoreAsync_ReadAsynchronously,
		/// <summary>Unreachable codepath in ODataParameterReaderCore.ReadImplementation.</summary>
		// Token: 0x040008A9 RID: 2217
		ODataParameterReaderCore_ReadImplementation,
		/// <summary>Unreachable codepath in ODataParameterReaderCoreAsync.ReadAsynchronously.</summary>
		// Token: 0x040008AA RID: 2218
		ODataParameterReaderCoreAsync_ReadAsynchronously,
		/// <summary>The value from the parameter reader must be a primitive value, an ODataComplexValue or null</summary>
		// Token: 0x040008AB RID: 2219
		ODataParameterReaderCore_ValueMustBePrimitiveOrComplexOrNull,
		/// <summary>Unreachable codepath in ODataAtomReader.ReadAtNavigationLinkStartImplementation.</summary>
		// Token: 0x040008AC RID: 2220
		ODataAtomReader_ReadAtNavigationLinkStartImplementation,
		/// <summary>Unreachable codepath in ODataAtomPropertyAndValueDeserializer.ReadNonEntityValue.</summary>
		// Token: 0x040008AD RID: 2221
		ODataAtomPropertyAndValueDeserializer_ReadNonEntityValue,
		/// <summary>Unreachable codepath in AtomValueUtils.ConvertStringToPrimitive.</summary>
		// Token: 0x040008AE RID: 2222
		AtomValueUtils_ConvertStringToPrimitive,
		/// <summary>Unreachable codepath in EdmCoreModel.PrimitiveType (unsupported type).</summary>
		// Token: 0x040008AF RID: 2223
		EdmCoreModel_PrimitiveType,
		/// <summary>Unreachable codepath in EpmSyndicationReader.ReadEntryEpm when reading content target.</summary>
		// Token: 0x040008B0 RID: 2224
		EpmSyndicationReader_ReadEntryEpm_ContentTarget,
		/// <summary>Unreachable codepath in EpmSyndicationReader.ReadParentSegment.</summary>
		// Token: 0x040008B1 RID: 2225
		EpmSyndicationReader_ReadParentSegment_TargetSegmentName,
		/// <summary>Unreachable codepath in EpmSyndicationReader.ReadPersonEpm.</summary>
		// Token: 0x040008B2 RID: 2226
		EpmSyndicationReader_ReadPersonEpm,
		/// <summary>Unreachable codepath in EpmReader.SetEpmValueForSegment when found unexpected type kind.</summary>
		// Token: 0x040008B3 RID: 2227
		EpmReader_SetEpmValueForSegment_TypeKind,
		/// <summary>Unreachable codepath in EpmReader.SetEpmValueForSegment when found EPM for a primitive stream property.</summary>
		// Token: 0x040008B4 RID: 2228
		EpmReader_SetEpmValueForSegment_StreamProperty,
		/// <summary>Unreachable codepath in ReaderValidationUtils.ResolveAndValidateTypeName in the strict branch, unexpected type kind.</summary>
		// Token: 0x040008B5 RID: 2229
		ReaderValidationUtils_ResolveAndValidateTypeName_Strict_TypeKind,
		/// <summary>Unreachable codepath in ReaderValidationUtils.ResolveAndValidateTypeName in the lax branch, unexpected type kind.</summary>
		// Token: 0x040008B6 RID: 2230
		ReaderValidationUtils_ResolveAndValidateTypeName_Lax_TypeKind,
		/// <summary>Unreachable codepath in EpmExtensionMethods.ToAttributeValue(ODataSyndicationItemProperty) when found unexpected type syndication item property kind.</summary>
		// Token: 0x040008B7 RID: 2231
		EpmExtensionMethods_ToAttributeValue_SyndicationItemProperty,
		/// <summary>The ODataMetadataFormat.CreateOutputContextAsync was called, but this method is not yet supported.</summary>
		// Token: 0x040008B8 RID: 2232
		ODataMetadataFormat_CreateOutputContextAsync,
		/// <summary>The ODataMetadataFormat.CreateInputContextAsync was called, but this method is not yet supported.</summary>
		// Token: 0x040008B9 RID: 2233
		ODataMetadataFormat_CreateInputContextAsync,
		/// <summary>An unsupported method or property has been called on the IDictionary implementation of the ODataModelFunctions.</summary>
		// Token: 0x040008BA RID: 2234
		ODataModelFunctions_UnsupportedMethodOrProperty,
		/// <summary>Unreachable codepath in ODataJsonLightPropertyAndValueDeserializer.ReadPropertyValue.</summary>
		// Token: 0x040008BB RID: 2235
		ODataJsonLightPropertyAndValueDeserializer_ReadPropertyValue,
		/// <summary>Unreachable codepath in ODataJsonLightPropertyAndValueDeserializer.GetNonEntityValueKind.</summary>
		// Token: 0x040008BC RID: 2236
		ODataJsonLightPropertyAndValueDeserializer_GetNonEntityValueKind,
		/// <summary>Unreachable codepath in ODataJsonLightEntryAndFeedDeserializer.ReadFeedProperty.</summary>
		// Token: 0x040008BD RID: 2237
		ODataJsonLightEntryAndFeedDeserializer_ReadFeedProperty,
		/// <summary>Unreachable codepath in ODataJsonLightReader.ReadEntryStart.</summary>
		// Token: 0x040008BE RID: 2238
		ODataJsonLightReader_ReadEntryStart,
		/// <summary>Unreachable codepath in ODataJsonLightEntryAndFeedDeserializer_ReadTopLevelFeedAnnotations.ReadTopLevelFeedAnnotations.</summary>
		// Token: 0x040008BF RID: 2239
		ODataJsonLightEntryAndFeedDeserializer_ReadTopLevelFeedAnnotations,
		/// <summary>Unreachable codepath in ODataJsonLightReader.ReadFeedEnd.</summary>
		// Token: 0x040008C0 RID: 2240
		ODataJsonLightReader_ReadFeedEnd,
		/// <summary>Unreachable codepath in ODataJsonLightCollectionDeserializer.ReadCollectionStart.</summary>
		// Token: 0x040008C1 RID: 2241
		ODataJsonLightCollectionDeserializer_ReadCollectionStart,
		/// <summary>Unreachable codepath in ODataJsonLightCollectionDeserializer.ReadCollectionStart.TypeKindFromPayloadFunc.</summary>
		// Token: 0x040008C2 RID: 2242
		ODataJsonLightCollectionDeserializer_ReadCollectionStart_TypeKindFromPayloadFunc,
		/// <summary>Unreachable codepath in ODataJsonLightCollectionDeserializer.ReadCollectionEnd.</summary>
		// Token: 0x040008C3 RID: 2243
		ODataJsonLightCollectionDeserializer_ReadCollectionEnd,
		/// <summary>Unreachable codepath in ODataJsonLightEntityReferenceLinkDeserializer.ReadSingleEntityReferenceLink.</summary>
		// Token: 0x040008C4 RID: 2244
		ODataJsonLightEntityReferenceLinkDeserializer_ReadSingleEntityReferenceLink,
		/// <summary>Unreachable codepath in ODataJsonLightEntityReferenceLinkDeserializer.ReadEntityReferenceLinksAnnotations.</summary>
		// Token: 0x040008C5 RID: 2245
		ODataJsonLightEntityReferenceLinkDeserializer_ReadEntityReferenceLinksAnnotations,
		/// <summary>Unreachable codepath in ODataJsonLightParameterDeserializer.ReadNextParameter.</summary>
		// Token: 0x040008C6 RID: 2246
		ODataJsonLightParameterDeserializer_ReadNextParameter,
		/// <summary>Unreachable codepath in ODataJsonLightAnnotationGroupDeserializer.ReadAnnotationGroupDeclaration.</summary>
		// Token: 0x040008C7 RID: 2247
		ODataJsonLightAnnotationGroupDeserializer_ReadAnnotationGroupDeclaration,
		/// <summary>Unreachable codepath in EdmTypeWriterResolver.GetReturnType for function import group.</summary>
		// Token: 0x040008C8 RID: 2248
		EdmTypeWriterResolver_GetReturnTypeForFunctionImportGroup,
		/// <summary>Unreachable codepath in the indexer of ODataVersionCache for unknown versions.</summary>
		// Token: 0x040008C9 RID: 2249
		ODataVersionCache_UnknownVersion
	}
}
