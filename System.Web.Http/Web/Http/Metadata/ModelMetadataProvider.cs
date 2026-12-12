using System;
using System.Collections.Generic;

namespace System.Web.Http.Metadata
{
	/// <summary>Provides an abstract base class for a custom metadata provider.</summary>
	// Token: 0x02000130 RID: 304
	public abstract class ModelMetadataProvider
	{
		/// <summary>Gets a ModelMetadata object for each property of a model.</summary>
		/// <returns>A ModelMetadata object for each property of a model.</returns>
		/// <param name="container">The container.</param>
		/// <param name="containerType">The type of the container.</param>
		// Token: 0x0600077C RID: 1916
		public abstract IEnumerable<ModelMetadata> GetMetadataForProperties(object container, Type containerType);

		/// <summary>Gets a metadata for the specified property.</summary>
		/// <returns>The metadata model for the specified property.</returns>
		/// <param name="modelAccessor">The model accessor.</param>
		/// <param name="containerType">The type of the container.</param>
		/// <param name="propertyName">The property to get the metadata model for.</param>
		// Token: 0x0600077D RID: 1917
		public abstract ModelMetadata GetMetadataForProperty(Func<object> modelAccessor, Type containerType, string propertyName);

		/// <summary>Gets the metadata for the specified model accessor and model type.</summary>
		/// <returns>The metadata.</returns>
		/// <param name="modelAccessor">The model accessor.</param>
		/// <param name="modelType">The type of the mode.</param>
		// Token: 0x0600077E RID: 1918
		public abstract ModelMetadata GetMetadataForType(Func<object> modelAccessor, Type modelType);
	}
}
