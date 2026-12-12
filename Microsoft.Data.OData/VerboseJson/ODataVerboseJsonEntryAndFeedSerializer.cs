using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.VerboseJson
{
	/// <summary>
	/// OData Verbose JSON serializer for entries and feeds.
	/// </summary>
	// Token: 0x020001C7 RID: 455
	internal sealed class ODataVerboseJsonEntryAndFeedSerializer : ODataVerboseJsonPropertyAndValueSerializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="verboseJsonOutputContext">The output context to write to.</param>
		// Token: 0x06000E0E RID: 3598 RVA: 0x000319F0 File Offset: 0x0002FBF0
		internal ODataVerboseJsonEntryAndFeedSerializer(ODataVerboseJsonOutputContext verboseJsonOutputContext)
			: base(verboseJsonOutputContext)
		{
		}

		/// <summary>
		/// Writes the __metadata property and its content for an entry
		/// </summary>
		/// <param name="entry">The entry for which to write the metadata.</param>
		/// <param name="projectedProperties">Set of projected properties, or null if all properties should be written.</param>
		/// <param name="entryEntityType">The entity type of the entry to write.</param>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker to use.</param>
		// Token: 0x06000E0F RID: 3599 RVA: 0x000319FC File Offset: 0x0002FBFC
		internal void WriteEntryMetadata(ODataEntry entry, ProjectedPropertiesAnnotation projectedProperties, IEdmEntityType entryEntityType, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker)
		{
			base.JsonWriter.WriteName("__metadata");
			base.JsonWriter.StartObjectScope();
			string id = entry.Id;
			if (id != null)
			{
				base.JsonWriter.WriteName("id");
				base.JsonWriter.WriteValue(id);
			}
			Uri uri = entry.EditLink ?? entry.ReadLink;
			if (uri != null)
			{
				base.JsonWriter.WriteName("uri");
				base.JsonWriter.WriteValue(base.UriToAbsoluteUriString(uri));
			}
			string etag = entry.ETag;
			if (etag != null)
			{
				base.WriteETag("etag", etag);
			}
			string entryTypeNameForWriting = base.VerboseJsonOutputContext.TypeNameOracle.GetEntryTypeNameForWriting(entry);
			if (entryTypeNameForWriting != null)
			{
				base.JsonWriter.WriteName("type");
				base.JsonWriter.WriteValue(entryTypeNameForWriting);
			}
			ODataStreamReferenceValue mediaResource = entry.MediaResource;
			if (mediaResource != null)
			{
				WriterValidationUtils.ValidateStreamReferenceValue(mediaResource, true);
				base.WriteStreamReferenceValueContent(mediaResource);
			}
			IEnumerable<ODataAction> actions = entry.Actions;
			if (actions != null)
			{
				this.WriteOperations(actions.Cast<ODataOperation>(), "actions", true, false);
			}
			IEnumerable<ODataFunction> functions = entry.Functions;
			if (functions != null)
			{
				this.WriteOperations(functions.Cast<ODataOperation>(), "functions", false, false);
			}
			IEnumerable<ODataAssociationLink> associationLinks = entry.AssociationLinks;
			if (associationLinks != null)
			{
				bool flag = true;
				foreach (ODataAssociationLink odataAssociationLink in associationLinks)
				{
					ValidationUtils.ValidateAssociationLinkNotNull(odataAssociationLink);
					if (!projectedProperties.ShouldSkipProperty(odataAssociationLink.Name))
					{
						if (flag)
						{
							base.JsonWriter.WriteName("properties");
							base.JsonWriter.StartObjectScope();
							flag = false;
						}
						base.ValidateAssociationLink(odataAssociationLink, entryEntityType);
						this.WriteAssociationLink(odataAssociationLink, duplicatePropertyNamesChecker);
					}
				}
				if (!flag)
				{
					base.JsonWriter.EndObjectScope();
				}
			}
			base.JsonWriter.EndObjectScope();
		}

		/// <summary>
		/// Writes "actions" or "functions" metadata.
		/// </summary>
		/// <param name="operations">The operations to write.</param>
		/// <param name="operationName">The name of the property used for the operations.</param>
		/// <param name="isAction">true when writing the entry's actions; false when writing the entry's functions.</param>
		/// <param name="writingJsonLight">true if we're writing JSON lite, false if we're writing verbose JSON.</param>
		// Token: 0x06000E10 RID: 3600 RVA: 0x00031C3C File Offset: 0x0002FE3C
		internal void WriteOperations(IEnumerable<ODataOperation> operations, string operationName, bool isAction, bool writingJsonLight)
		{
			bool flag = true;
			IEnumerable<IGrouping<string, ODataOperation>> enumerable = operations.GroupBy<ODataOperation, string>(delegate(ODataOperation o)
			{
				ValidationUtils.ValidateOperationNotNull(o, isAction);
				WriterValidationUtils.ValidateCanWriteOperation(o, this.VerboseJsonOutputContext.WritingResponse);
				ValidationUtils.ValidateOperationMetadataNotNull(o);
				if (!writingJsonLight)
				{
					ValidationUtils.ValidateOperationTargetNotNull(o);
				}
				return this.UriToUriString(o.Metadata, false);
			});
			foreach (IGrouping<string, ODataOperation> grouping in enumerable)
			{
				if (flag)
				{
					base.VerboseJsonOutputContext.JsonWriter.WriteName(operationName);
					base.VerboseJsonOutputContext.JsonWriter.StartObjectScope();
					flag = false;
				}
				this.WriteOperationMetadataGroup(grouping);
			}
			if (!flag)
			{
				base.VerboseJsonOutputContext.JsonWriter.EndObjectScope();
			}
		}

		/// <summary>
		/// Writes the metadata content for an association link
		/// </summary>
		/// <param name="associationLink">The association link to write.</param>
		/// <param name="duplicatePropertyNamesChecker">The checker instance for duplicate property names.</param>
		// Token: 0x06000E11 RID: 3601 RVA: 0x00031CF4 File Offset: 0x0002FEF4
		private void WriteAssociationLink(ODataAssociationLink associationLink, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker)
		{
			duplicatePropertyNamesChecker.CheckForDuplicateAssociationLinkNames(associationLink);
			base.JsonWriter.WriteName(associationLink.Name);
			base.JsonWriter.StartObjectScope();
			base.JsonWriter.WriteName("associationuri");
			base.JsonWriter.WriteValue(base.UriToAbsoluteUriString(associationLink.Url));
			base.JsonWriter.EndObjectScope();
		}

		/// <summary>
		/// Writes a group of operation (all actions or all functions) that have the same "metadata".
		/// </summary>
		/// <remarks>
		/// Expects the actions or functions scope to already be open.
		/// </remarks>
		/// <param name="operations">A grouping of operations that are all actions or all functions and share the same "metadata".</param>
		// Token: 0x06000E12 RID: 3602 RVA: 0x00031D58 File Offset: 0x0002FF58
		private void WriteOperationMetadataGroup(IGrouping<string, ODataOperation> operations)
		{
			bool flag = true;
			foreach (ODataOperation odataOperation in operations)
			{
				if (flag)
				{
					base.VerboseJsonOutputContext.JsonWriter.WriteName(operations.Key);
					base.VerboseJsonOutputContext.JsonWriter.StartArrayScope();
					flag = false;
				}
				this.WriteOperation(odataOperation);
			}
			base.VerboseJsonOutputContext.JsonWriter.EndArrayScope();
		}

		/// <summary>
		/// Writes an operation (an action or a function).
		/// </summary>
		/// <remarks>
		/// Expects the write to already have written the "rel value" and opened an array.
		/// </remarks>
		/// <param name="operation">The operation to write.</param>
		// Token: 0x06000E13 RID: 3603 RVA: 0x00031DE0 File Offset: 0x0002FFE0
		private void WriteOperation(ODataOperation operation)
		{
			base.VerboseJsonOutputContext.JsonWriter.StartObjectScope();
			if (operation.Title != null)
			{
				base.VerboseJsonOutputContext.JsonWriter.WriteName("title");
				base.VerboseJsonOutputContext.JsonWriter.WriteValue(operation.Title);
			}
			if (operation.Target != null)
			{
				string text = base.UriToAbsoluteUriString(operation.Target);
				base.VerboseJsonOutputContext.JsonWriter.WriteName("target");
				base.VerboseJsonOutputContext.JsonWriter.WriteValue(text);
			}
			base.VerboseJsonOutputContext.JsonWriter.EndObjectScope();
		}
	}
}
