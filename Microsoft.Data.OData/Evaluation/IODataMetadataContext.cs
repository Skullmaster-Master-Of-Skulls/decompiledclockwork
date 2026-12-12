using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.JsonLight;

namespace Microsoft.Data.OData.Evaluation
{
	/// <summary>
	/// Interface used for substitutability of the metadata-centric responsibilities of <see cref="T:Microsoft.Data.OData.JsonLight.ODataJsonLightDeserializer" />.
	/// </summary>
	// Token: 0x02000108 RID: 264
	internal interface IODataMetadataContext
	{
		/// <summary>
		/// Gets the Edm Model.
		/// </summary>
		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000727 RID: 1831
		IEdmModel Model { get; }

		/// <summary>
		/// Gets the service base Uri.
		/// </summary>
		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000728 RID: 1832
		Uri ServiceBaseUri { get; }

		/// <summary>
		/// Gets the metadata document uri.
		/// </summary>
		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000729 RID: 1833
		Uri MetadataDocumentUri { get; }

		/// <summary>
		/// Gets an entity metadata builder for the given entry.
		/// </summary>
		/// <param name="entryState">Entry state to use as reference for information needed by the builder.</param>
		/// <returns>An entity metadata builder.</returns>
		// Token: 0x0600072A RID: 1834
		ODataEntityMetadataBuilder GetEntityMetadataBuilderForReader(IODataJsonLightReaderEntryState entryState);

		/// <summary>
		/// Gets the list of operations that are always bindable to a type.
		/// </summary>
		/// <param name="bindingType">The binding type in question.</param>
		/// <returns>The list of operations that are always bindable to a type.</returns>
		// Token: 0x0600072B RID: 1835
		IEdmFunctionImport[] GetAlwaysBindableOperationsForType(IEdmType bindingType);

		/// <summary>
		/// Determines whether operations bound to this type must be qualified with the operation they belong to when appearing in a $select clause.
		/// </summary>
		/// <param name="entityType">The entity type the operations are bound to.</param>
		/// <returns>True if the operations must be container qualified, otherwise false.</returns>
		// Token: 0x0600072C RID: 1836
		bool OperationsBoundToEntityTypeMustBeContainerQualified(IEdmEntityType entityType);
	}
}
