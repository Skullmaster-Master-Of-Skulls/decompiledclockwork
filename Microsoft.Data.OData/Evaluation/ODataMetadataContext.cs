using System;
using System.Collections.Generic;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.JsonLight;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.Evaluation
{
	/// <summary>
	/// Default implementation of <see cref="T:Microsoft.Data.OData.Evaluation.IODataMetadataContext" />.
	/// </summary>
	// Token: 0x02000109 RID: 265
	internal sealed class ODataMetadataContext : IODataMetadataContext
	{
		/// <summary>
		/// Constructs an ODataMetadataContext.
		/// </summary>
		/// <param name="isResponse">true if we are writing a response payload, false otherwise.</param>
		/// <param name="model">The Edm model.</param>
		/// <param name="metadataDocumentUri">The metadata document uri.</param>
		/// <remarks>This overload should only be used by the writer.</remarks>
		// Token: 0x0600072D RID: 1837 RVA: 0x000188F8 File Offset: 0x00016AF8
		public ODataMetadataContext(bool isResponse, IEdmModel model, Uri metadataDocumentUri)
			: this(isResponse, null, EdmTypeWriterResolver.Instance, model, metadataDocumentUri)
		{
		}

		/// <summary>
		/// Constructs an ODataMetadataContext.
		/// </summary>
		/// <param name="isResponse">true if we are reading a response payload, false otherwise.</param>
		/// <param name="operationsBoundToEntityTypeMustBeContainerQualified">Callback to determine whether operations bound to this type must be qualified with the operation they belong to when appearing in a $select clause.</param>
		/// <param name="edmTypeResolver">EdmTypeResolver instance to resolve entity set base type.</param>
		/// <param name="model">The Edm model.</param>
		/// <param name="metadataDocumentUri">The metadata document Uri.</param>
		/// <remarks>This overload should only be used by the reader.</remarks>
		// Token: 0x0600072E RID: 1838 RVA: 0x0001890C File Offset: 0x00016B0C
		public ODataMetadataContext(bool isResponse, Func<IEdmEntityType, bool> operationsBoundToEntityTypeMustBeContainerQualified, EdmTypeResolver edmTypeResolver, IEdmModel model, Uri metadataDocumentUri)
		{
			this.isResponse = isResponse;
			this.operationsBoundToEntityTypeMustBeContainerQualified = operationsBoundToEntityTypeMustBeContainerQualified ?? new Func<IEdmEntityType, bool>(EdmLibraryExtensions.OperationsBoundToEntityTypeMustBeContainerQualified);
			this.edmTypeResolver = edmTypeResolver;
			this.model = model;
			this.metadataDocumentUri = metadataDocumentUri;
			this.alwaysBindableOperationsCache = new Dictionary<IEdmType, IEdmFunctionImport[]>(ReferenceEqualityComparer<IEdmType>.Instance);
		}

		/// <summary>
		/// Gets the Edm Model.
		/// </summary>
		// Token: 0x170001CA RID: 458
		// (get) Token: 0x0600072F RID: 1839 RVA: 0x00018964 File Offset: 0x00016B64
		public IEdmModel Model
		{
			get
			{
				return this.model;
			}
		}

		/// <summary>
		/// Gets the service base Uri.
		/// </summary>
		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000730 RID: 1840 RVA: 0x0001896C File Offset: 0x00016B6C
		public Uri ServiceBaseUri
		{
			get
			{
				Uri uri;
				if ((uri = this.serviceBaseUri) == null)
				{
					uri = (this.serviceBaseUri = new Uri(this.MetadataDocumentUri, "./"));
				}
				return uri;
			}
		}

		/// <summary>
		/// Gets the metadata document uri.
		/// </summary>
		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000731 RID: 1841 RVA: 0x0001899C File Offset: 0x00016B9C
		public Uri MetadataDocumentUri
		{
			get
			{
				if (this.metadataDocumentUri == null)
				{
					throw new ODataException(Strings.ODataJsonLightEntryMetadataContext_MetadataAnnotationMustBeInPayload("odata.metadata"));
				}
				return this.metadataDocumentUri;
			}
		}

		/// <summary>
		/// Gets an entity metadata builder for the given entry.
		/// </summary>
		/// <param name="entryState">Entry state to use as reference for information needed by the builder.</param>
		/// <returns>An entity metadata builder.</returns>
		// Token: 0x06000732 RID: 1842 RVA: 0x000189C4 File Offset: 0x00016BC4
		public ODataEntityMetadataBuilder GetEntityMetadataBuilderForReader(IODataJsonLightReaderEntryState entryState)
		{
			if (entryState.MetadataBuilder == null)
			{
				ODataEntry entry = entryState.Entry;
				if (this.isResponse)
				{
					ODataTypeAnnotation annotation = entry.GetAnnotation<ODataTypeAnnotation>();
					IEdmEntitySet entitySet = annotation.EntitySet;
					IEdmEntityType elementType = this.edmTypeResolver.GetElementType(entitySet);
					IODataFeedAndEntryTypeContext iodataFeedAndEntryTypeContext = ODataFeedAndEntryTypeContext.Create(null, entitySet, elementType, entryState.EntityType, this.model, true);
					IODataEntryMetadataContext iodataEntryMetadataContext = ODataEntryMetadataContext.Create(entry, iodataFeedAndEntryTypeContext, null, (IEdmEntityType)entry.GetEdmType().Definition, this, entryState.SelectedProperties);
					UrlConvention urlConvention = UrlConvention.ForUserSettingAndTypeContext(null, iodataFeedAndEntryTypeContext);
					ODataConventionalUriBuilder odataConventionalUriBuilder = new ODataConventionalUriBuilder(this.ServiceBaseUri, urlConvention);
					entryState.MetadataBuilder = new ODataConventionalEntityMetadataBuilder(iodataEntryMetadataContext, this, odataConventionalUriBuilder);
				}
				else
				{
					entryState.MetadataBuilder = new NoOpEntityMetadataBuilder(entry);
				}
			}
			return entryState.MetadataBuilder;
		}

		/// <summary>
		/// Gets the list of operations that are always bindable to a type.
		/// </summary>
		/// <param name="bindingType">The binding type in question.</param>
		/// <returns>The list of operations that are always bindable to a type.</returns>
		// Token: 0x06000733 RID: 1843 RVA: 0x00018A88 File Offset: 0x00016C88
		public IEdmFunctionImport[] GetAlwaysBindableOperationsForType(IEdmType bindingType)
		{
			IEdmFunctionImport[] array;
			if (!this.alwaysBindableOperationsCache.TryGetValue(bindingType, out array))
			{
				array = MetadataUtils.CalculateAlwaysBindableOperationsForType(bindingType, this.model, this.edmTypeResolver);
				this.alwaysBindableOperationsCache.Add(bindingType, array);
			}
			return array;
		}

		/// <summary>
		/// Determines whether operations bound to this type must be qualified with the operation they belong to when appearing in a $select clause.
		/// </summary>
		/// <param name="entityType">The entity type the operations are bound to.</param>
		/// <returns>True if the operations must be container qualified, otherwise false.</returns>
		// Token: 0x06000734 RID: 1844 RVA: 0x00018AC6 File Offset: 0x00016CC6
		public bool OperationsBoundToEntityTypeMustBeContainerQualified(IEdmEntityType entityType)
		{
			return this.operationsBoundToEntityTypeMustBeContainerQualified(entityType);
		}

		/// <summary>
		/// The Edm Model.
		/// </summary>
		// Token: 0x040002B7 RID: 695
		private readonly IEdmModel model;

		/// <summary>
		/// EdmTypeResolver instance to resolve entity set base type.
		/// </summary>
		// Token: 0x040002B8 RID: 696
		private readonly EdmTypeResolver edmTypeResolver;

		/// <summary>
		/// Cache of operations that are always bindable to entity types.
		/// </summary>
		// Token: 0x040002B9 RID: 697
		private readonly Dictionary<IEdmType, IEdmFunctionImport[]> alwaysBindableOperationsCache;

		/// <summary>
		/// true if we are reading or writing a response payload, false otherwise.
		/// </summary>
		// Token: 0x040002BA RID: 698
		private readonly bool isResponse;

		/// <summary>
		/// Callback to determine whether operations bound to this type must be qualified with the operation they belong to when appearing in a $select clause.
		/// </summary>
		// Token: 0x040002BB RID: 699
		private readonly Func<IEdmEntityType, bool> operationsBoundToEntityTypeMustBeContainerQualified;

		/// <summary>
		/// The metadata document Uri.
		/// </summary>
		// Token: 0x040002BC RID: 700
		private readonly Uri metadataDocumentUri;

		/// <summary>
		/// The service base Uri.
		/// </summary>
		// Token: 0x040002BD RID: 701
		private Uri serviceBaseUri;
	}
}
