using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Json;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// Defines an interface for a class that can write OData values in Json Light.
	/// This is used internally for mocking.
	/// </summary>
	// Token: 0x0200013E RID: 318
	internal interface IODataJsonLightValueSerializer
	{
		/// <summary>
		/// JsonWriter this value serializer will use.
		/// </summary>
		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000877 RID: 2167
		IJsonWriter JsonWriter { get; }

		/// <summary>
		/// Version of OData being written.
		/// </summary>
		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000878 RID: 2168
		ODataVersion Version { get; }

		/// <summary>
		/// Model to use for type resolution and verification when writing.
		/// </summary>
		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000879 RID: 2169
		IEdmModel Model { get; }

		/// <summary>
		/// The message writer settings to use when writing the message payload.
		/// </summary>
		// Token: 0x17000213 RID: 531
		// (get) Token: 0x0600087A RID: 2170
		ODataMessageWriterSettings Settings { get; }

		/// <summary>
		/// Writes a null value.
		/// </summary>
		// Token: 0x0600087B RID: 2171
		void WriteNullValue();

		/// <summary>
		/// Writes out the value of a complex property.
		/// </summary>
		/// <param name="complexValue">The complex value to write.</param>
		/// <param name="metadataTypeReference">The metadata type for the complex value.</param>
		/// <param name="isTopLevel">true when writing a top-level property; false for nested properties.</param>
		/// <param name="isOpenPropertyType">true if the type name belongs to an open property.</param>
		/// <param name="duplicatePropertyNamesChecker">The checker instance for duplicate property names.</param>
		// Token: 0x0600087C RID: 2172
		void WriteComplexValue(ODataComplexValue complexValue, IEdmTypeReference metadataTypeReference, bool isTopLevel, bool isOpenPropertyType, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker);

		/// <summary>
		/// Writes out the value of a collection property.
		/// </summary>
		/// <param name="collectionValue">The collection value to write.</param>
		/// <param name="metadataTypeReference">The metadata type reference for the collection.</param>
		/// <param name="isTopLevelProperty">Whether or not a top-level property is being written.</param>
		/// <param name="isInUri">Whether or not the value is being written for a URI.</param>
		/// <param name="isOpenPropertyType">true if the type name belongs to an open property.</param>
		// Token: 0x0600087D RID: 2173
		void WriteCollectionValue(ODataCollectionValue collectionValue, IEdmTypeReference metadataTypeReference, bool isTopLevelProperty, bool isInUri, bool isOpenPropertyType);

		/// <summary>
		/// Writes a primitive value.
		/// </summary>
		/// <param name="value">The value to write.</param>
		/// <param name="expectedTypeReference">The expected type reference of the primitive value.</param>
		// Token: 0x0600087E RID: 2174
		void WritePrimitiveValue(object value, IEdmTypeReference expectedTypeReference);

		/// <summary>
		/// Creates a <see cref="T:Microsoft.Data.OData.DuplicatePropertyNamesChecker" /> for checking duplication properties inside complex values.
		/// </summary>
		/// <returns>A new <see cref="T:Microsoft.Data.OData.DuplicatePropertyNamesChecker" /> instance.</returns>
		// Token: 0x0600087F RID: 2175
		DuplicatePropertyNamesChecker CreateDuplicatePropertyNamesChecker();
	}
}
