using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.OData.Json;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// OData JsonLight serializer for entries and feeds.
	/// </summary>
	// Token: 0x02000190 RID: 400
	internal sealed class ODataJsonLightEntryAndFeedSerializer : ODataJsonLightPropertySerializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="jsonLightOutputContext">The output context to write to.</param>
		// Token: 0x06000B77 RID: 2935 RVA: 0x00028097 File Offset: 0x00026297
		internal ODataJsonLightEntryAndFeedSerializer(ODataJsonLightOutputContext jsonLightOutputContext)
			: base(jsonLightOutputContext)
		{
			this.annotationGroups = new Dictionary<string, ODataJsonLightAnnotationGroup>(StringComparer.Ordinal);
			this.metadataUriBuilder = jsonLightOutputContext.CreateMetadataUriBuilder();
		}

		/// <summary>
		/// Gets the base Uri of the metadata document uri, if it has been set.
		/// </summary>
		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000B78 RID: 2936 RVA: 0x000280BC File Offset: 0x000262BC
		private Uri MetadataDocumentBaseUri
		{
			get
			{
				return this.metadataUriBuilder.BaseUri;
			}
		}

		/// <summary>
		/// Writes an annotation group declaration or annotation group reference if specified for the entry.
		/// </summary>
		/// <param name="entry">The entry to write the annotation group declaration or reference for.</param>
		// Token: 0x06000B79 RID: 2937 RVA: 0x000280CC File Offset: 0x000262CC
		internal void WriteAnnotationGroup(ODataEntry entry)
		{
			ODataJsonLightAnnotationGroup annotation = entry.GetAnnotation<ODataJsonLightAnnotationGroup>();
			if (annotation == null)
			{
				return;
			}
			if (!base.JsonLightOutputContext.WritingResponse)
			{
				throw new ODataException(Strings.ODataJsonLightEntryAndFeedSerializer_AnnotationGroupInRequest);
			}
			string name = annotation.Name;
			if (string.IsNullOrEmpty(name))
			{
				throw new ODataException(Strings.ODataJsonLightEntryAndFeedSerializer_AnnotationGroupWithoutName);
			}
			ODataJsonLightAnnotationGroup odataJsonLightAnnotationGroup;
			if (!this.annotationGroups.TryGetValue(name, out odataJsonLightAnnotationGroup))
			{
				base.JsonWriter.WriteName("odata.annotationGroup");
				base.JsonWriter.StartObjectScope();
				base.JsonWriter.WriteName("name");
				base.JsonWriter.WritePrimitiveValue(name, base.JsonLightOutputContext.Version);
				if (annotation.Annotations != null)
				{
					foreach (KeyValuePair<string, object> keyValuePair in annotation.Annotations)
					{
						string key = keyValuePair.Key;
						if (key.Length == 0)
						{
							throw new ODataException(Strings.ODataJsonLightEntryAndFeedSerializer_AnnotationGroupMemberWithoutName(annotation.Name));
						}
						if (!ODataJsonLightReaderUtils.IsAnnotationProperty(key))
						{
							throw new ODataException(Strings.ODataJsonLightEntryAndFeedSerializer_AnnotationGroupMemberMustBeAnnotation(key, annotation.Name));
						}
						base.JsonWriter.WriteName(key);
						object value = keyValuePair.Value;
						string text = value as string;
						if (text == null && value != null)
						{
							throw new ODataException(Strings.ODataJsonLightEntryAndFeedSerializer_AnnotationGroupMemberWithInvalidValue(key, annotation.Name, value.GetType().FullName));
						}
						base.JsonWriter.WritePrimitiveValue(text, base.JsonLightOutputContext.Version);
					}
				}
				base.JsonWriter.EndObjectScope();
				this.annotationGroups.Add(name, annotation);
				return;
			}
			if (!object.ReferenceEquals(odataJsonLightAnnotationGroup, annotation))
			{
				throw new ODataException(Strings.ODataJsonLightEntryAndFeedSerializer_DuplicateAnnotationGroup(name));
			}
			base.JsonWriter.WriteName("odata.annotationGroupReference");
			base.JsonWriter.WritePrimitiveValue(name, base.JsonLightOutputContext.Version);
		}

		/// <summary>
		/// Writes the metadata properties for an entry which can only occur at the start.
		/// </summary>
		/// <param name="entryState">The entry state for which to write the metadata properties.</param>
		// Token: 0x06000B7A RID: 2938 RVA: 0x000282AC File Offset: 0x000264AC
		internal void WriteEntryStartMetadataProperties(IODataJsonLightWriterEntryState entryState)
		{
			ODataEntry entry = entryState.Entry;
			string entryTypeNameForWriting = base.JsonLightOutputContext.TypeNameOracle.GetEntryTypeNameForWriting(entryState.GetOrCreateTypeContext(base.Model, base.WritingResponse).ExpectedEntityTypeName, entry);
			if (entryTypeNameForWriting != null)
			{
				base.JsonWriter.WriteName("odata.type");
				base.JsonWriter.WriteValue(entryTypeNameForWriting);
			}
			string id = entry.Id;
			if (id != null)
			{
				base.JsonWriter.WriteName("odata.id");
				base.JsonWriter.WriteValue(id);
			}
			string etag = entry.ETag;
			if (etag != null)
			{
				base.JsonWriter.WriteName("odata.etag");
				base.JsonWriter.WriteValue(etag);
			}
		}

		/// <summary>
		/// Writes the metadata properties for an entry which can occur both at the start or at the end.
		/// </summary>
		/// <param name="entryState">The entry state for which to write the metadata properties.</param>
		/// <remarks>
		/// This method will only write properties which were not written yet.
		/// </remarks>
		// Token: 0x06000B7B RID: 2939 RVA: 0x00028354 File Offset: 0x00026554
		internal void WriteEntryMetadataProperties(IODataJsonLightWriterEntryState entryState)
		{
			ODataEntry entry = entryState.Entry;
			Uri editLink = entry.EditLink;
			if (editLink != null && !entryState.EditLinkWritten)
			{
				base.JsonWriter.WriteName("odata.editLink");
				base.JsonWriter.WriteValue(base.UriToString(editLink));
				entryState.EditLinkWritten = true;
			}
			Uri readLink = entry.ReadLink;
			if (readLink != null && !entryState.ReadLinkWritten)
			{
				base.JsonWriter.WriteName("odata.readLink");
				base.JsonWriter.WriteValue(base.UriToString(readLink));
				entryState.ReadLinkWritten = true;
			}
			ODataStreamReferenceValue mediaResource = entry.MediaResource;
			if (mediaResource != null)
			{
				Uri editLink2 = mediaResource.EditLink;
				if (editLink2 != null && !entryState.MediaEditLinkWritten)
				{
					base.JsonWriter.WriteName("odata.mediaEditLink");
					base.JsonWriter.WriteValue(base.UriToString(editLink2));
					entryState.MediaEditLinkWritten = true;
				}
				Uri readLink2 = mediaResource.ReadLink;
				if (readLink2 != null && !entryState.MediaReadLinkWritten)
				{
					base.JsonWriter.WriteName("odata.mediaReadLink");
					base.JsonWriter.WriteValue(base.UriToString(readLink2));
					entryState.MediaReadLinkWritten = true;
				}
				string contentType = mediaResource.ContentType;
				if (contentType != null && !entryState.MediaContentTypeWritten)
				{
					base.JsonWriter.WriteName("odata.mediaContentType");
					base.JsonWriter.WriteValue(contentType);
					entryState.MediaContentTypeWritten = true;
				}
				string etag = mediaResource.ETag;
				if (etag != null && !entryState.MediaETagWritten)
				{
					base.JsonWriter.WriteName("odata.mediaETag");
					base.JsonWriter.WriteValue(etag);
					entryState.MediaETagWritten = true;
				}
			}
		}

		/// <summary>
		/// Writes the metadata properties for an entry which can only occur at the end.
		/// </summary>
		/// <param name="entryState">The entry state for which to write the metadata properties.</param>
		/// <param name="duplicatePropertyNamesChecker">The duplicate names checker for properties of this entry.</param>
		// Token: 0x06000B7C RID: 2940 RVA: 0x000284F0 File Offset: 0x000266F0
		internal void WriteEntryEndMetadataProperties(IODataJsonLightWriterEntryState entryState, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker)
		{
			ODataEntry entry = entryState.Entry;
			for (ODataJsonLightReaderNavigationLinkInfo odataJsonLightReaderNavigationLinkInfo = entry.MetadataBuilder.GetNextUnprocessedNavigationLink(); odataJsonLightReaderNavigationLinkInfo != null; odataJsonLightReaderNavigationLinkInfo = entry.MetadataBuilder.GetNextUnprocessedNavigationLink())
			{
				odataJsonLightReaderNavigationLinkInfo.NavigationLink.SetMetadataBuilder(entry.MetadataBuilder);
				this.WriteNavigationLinkMetadata(odataJsonLightReaderNavigationLinkInfo.NavigationLink, duplicatePropertyNamesChecker);
			}
			IEnumerable<ODataAction> actions = entry.Actions;
			if (actions != null)
			{
				this.WriteOperations(actions.Cast<ODataOperation>(), true);
			}
			IEnumerable<ODataFunction> functions = entry.Functions;
			if (functions != null)
			{
				this.WriteOperations(functions.Cast<ODataOperation>(), false);
			}
		}

		/// <summary>
		/// Writes the navigation link metadata.
		/// </summary>
		/// <param name="navigationLink">The navigation link to write the metadata for.</param>
		/// <param name="duplicatePropertyNamesChecker">The checker instance for duplicate property names.</param>
		// Token: 0x06000B7D RID: 2941 RVA: 0x00028570 File Offset: 0x00026770
		internal void WriteNavigationLinkMetadata(ODataNavigationLink navigationLink, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker)
		{
			Uri url = navigationLink.Url;
			string name = navigationLink.Name;
			if (url != null)
			{
				base.JsonWriter.WritePropertyAnnotationName(name, "odata.navigationLinkUrl");
				base.JsonWriter.WriteValue(base.UriToString(url));
			}
			Uri associationLinkUrl = navigationLink.AssociationLinkUrl;
			if (associationLinkUrl != null)
			{
				duplicatePropertyNamesChecker.CheckForDuplicateAssociationLinkNames(new ODataAssociationLink
				{
					Name = name
				});
				this.WriteAssociationLink(navigationLink.Name, associationLinkUrl);
			}
		}

		/// <summary>
		/// Writes "actions" or "functions" metadata.
		/// </summary>
		/// <param name="operations">The operations to write.</param>
		/// <param name="isAction">true when writing the entry's actions; false when writing the entry's functions.</param>
		// Token: 0x06000B7E RID: 2942 RVA: 0x00028640 File Offset: 0x00026840
		internal void WriteOperations(IEnumerable<ODataOperation> operations, bool isAction)
		{
			IEnumerable<IGrouping<string, ODataOperation>> enumerable = operations.GroupBy<ODataOperation, string>(delegate(ODataOperation o)
			{
				ValidationUtils.ValidateOperationNotNull(o, isAction);
				WriterValidationUtils.ValidateCanWriteOperation(o, this.JsonLightOutputContext.WritingResponse);
				ODataJsonLightValidationUtils.ValidateOperation(this.MetadataDocumentBaseUri, o);
				return this.GetOperationMetadataString(o);
			});
			foreach (IGrouping<string, ODataOperation> grouping in enumerable)
			{
				this.WriteOperationMetadataGroup(grouping);
			}
		}

		/// <summary>
		/// Tries to writes the metadata URI property for an entry into the payload if one is available.
		/// </summary>
		/// <param name="typeContext">The context object to answer basic questions regarding the type of the entry.</param>
		// Token: 0x06000B7F RID: 2943 RVA: 0x000286B0 File Offset: 0x000268B0
		internal void TryWriteEntryMetadataUri(ODataFeedAndEntryTypeContext typeContext)
		{
			Uri uri;
			if (this.metadataUriBuilder.TryBuildEntryMetadataUri(typeContext, out uri))
			{
				base.WriteMetadataUriProperty(uri);
			}
		}

		/// <summary>
		/// Tries to writes the metadata URI property for a feed into the payload if one is available.
		/// </summary>
		/// <param name="typeContext">The context object to answer basic questions regarding the type of the feed.</param>
		// Token: 0x06000B80 RID: 2944 RVA: 0x000286D4 File Offset: 0x000268D4
		internal void TryWriteFeedMetadataUri(ODataFeedAndEntryTypeContext typeContext)
		{
			Uri uri;
			if (this.metadataUriBuilder.TryBuildFeedMetadataUri(typeContext, out uri))
			{
				base.WriteMetadataUriProperty(uri);
			}
		}

		/// <summary>
		/// Writes an association link property annotation.
		/// </summary>
		/// <param name="propertyName">The name of the navigation property for which to write the association link.</param>
		/// <param name="associationLinkUrl">The association link URL to write.</param>
		// Token: 0x06000B81 RID: 2945 RVA: 0x000286F8 File Offset: 0x000268F8
		private void WriteAssociationLink(string propertyName, Uri associationLinkUrl)
		{
			base.JsonWriter.WritePropertyAnnotationName(propertyName, "odata.associationLinkUrl");
			base.JsonWriter.WriteValue(base.UriToString(associationLinkUrl));
		}

		/// <summary>
		/// Gets the metadata reference fragment from the operation metadata uri.
		/// i.e. if the operation metadata uri is {absolute metadata document uri}#{container-qualified-operation-name},
		/// this method will return #{container-qualified-operation-name}.
		/// </summary>
		/// <param name="operation">Operation in question.</param>
		/// <returns>The metadata reference fragment from the operation metadata uri.</returns>
		// Token: 0x06000B82 RID: 2946 RVA: 0x00028720 File Offset: 0x00026920
		private string GetOperationMetadataString(ODataOperation operation)
		{
			string text = UriUtilsCommon.UriToString(operation.Metadata);
			if (this.MetadataDocumentBaseUri == null)
			{
				return operation.Metadata.Fragment;
			}
			return '#' + ODataJsonLightUtils.GetUriFragmentFromMetadataReferencePropertyName(this.MetadataDocumentBaseUri, text);
		}

		/// <summary>
		/// Returns the target uri string from the given operation.
		/// </summary>
		/// <param name="operation">Operation in question.</param>
		/// <returns>Returns the target uri string from the given operation.</returns>
		// Token: 0x06000B83 RID: 2947 RVA: 0x0002876B File Offset: 0x0002696B
		private string GetOperationTargetUriString(ODataOperation operation)
		{
			if (!(operation.Target == null))
			{
				return base.UriToString(operation.Target);
			}
			return null;
		}

		/// <summary>
		/// Validates a group of operations with the same Metadata Uri.
		/// </summary>
		/// <param name="operations">Operations to validate.</param>
		// Token: 0x06000B84 RID: 2948 RVA: 0x00028798 File Offset: 0x00026998
		private void ValidateOperationMetadataGroup(IGrouping<string, ODataOperation> operations)
		{
			if (operations.Count<ODataOperation>() > 1)
			{
				if (operations.Any<ODataOperation>((ODataOperation o) => o.Target == null))
				{
					throw new ODataException(Strings.ODataJsonLightEntryAndFeedSerializer_ActionsAndFunctionsGroupMustSpecifyTarget(operations.Key));
				}
			}
			foreach (IGrouping<string, ODataOperation> grouping in operations.GroupBy<ODataOperation, string>(new Func<ODataOperation, string>(this.GetOperationTargetUriString)))
			{
				if (grouping.Count<ODataOperation>() > 1)
				{
					throw new ODataException(Strings.ODataJsonLightEntryAndFeedSerializer_ActionsAndFunctionsGroupMustNotHaveDuplicateTarget(operations.Key, grouping.Key));
				}
			}
		}

		/// <summary>
		/// Writes a group of operation (all actions or all functions) that have the same "metadata".
		/// </summary>
		/// <remarks>
		/// Expects the actions or functions scope to already be open.
		/// </remarks>
		/// <param name="operations">A grouping of operations that are all actions or all functions and share the same "metadata".</param>
		// Token: 0x06000B85 RID: 2949 RVA: 0x0002884C File Offset: 0x00026A4C
		private void WriteOperationMetadataGroup(IGrouping<string, ODataOperation> operations)
		{
			this.ValidateOperationMetadataGroup(operations);
			base.JsonLightOutputContext.JsonWriter.WriteName(operations.Key);
			bool flag = operations.Count<ODataOperation>() > 1;
			if (flag)
			{
				base.JsonLightOutputContext.JsonWriter.StartArrayScope();
			}
			foreach (ODataOperation odataOperation in operations)
			{
				this.WriteOperation(odataOperation);
			}
			if (flag)
			{
				base.JsonLightOutputContext.JsonWriter.EndArrayScope();
			}
		}

		/// <summary>
		/// Writes an operation (an action or a function).
		/// </summary>
		/// <remarks>
		/// Expects the write to already have written the "rel value" and opened an array.
		/// </remarks>
		/// <param name="operation">The operation to write.</param>
		// Token: 0x06000B86 RID: 2950 RVA: 0x000288E4 File Offset: 0x00026AE4
		private void WriteOperation(ODataOperation operation)
		{
			base.JsonLightOutputContext.JsonWriter.StartObjectScope();
			if (operation.Title != null)
			{
				base.JsonLightOutputContext.JsonWriter.WriteName("title");
				base.JsonLightOutputContext.JsonWriter.WriteValue(operation.Title);
			}
			if (operation.Target != null)
			{
				string operationTargetUriString = this.GetOperationTargetUriString(operation);
				base.JsonLightOutputContext.JsonWriter.WriteName("target");
				base.JsonLightOutputContext.JsonWriter.WriteValue(operationTargetUriString);
			}
			base.JsonLightOutputContext.JsonWriter.EndObjectScope();
		}

		/// <summary>A map from annotation group name to annotation group for all annotation groups
		/// encountered so far in this payload.</summary>
		// Token: 0x0400041D RID: 1053
		private readonly Dictionary<string, ODataJsonLightAnnotationGroup> annotationGroups;

		/// <summary>The metadata uri builder to use.</summary>
		// Token: 0x0400041E RID: 1054
		private readonly ODataJsonLightMetadataUriBuilder metadataUriBuilder;
	}
}
