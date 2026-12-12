using System;
using System.Collections.Generic;

namespace System.Web.ModelBinding
{
	/// <summary>Provides an abstract base class for a custom metadata provider.</summary>
	// Token: 0x0200065A RID: 1626
	public abstract class ModelMetadataProvider
	{
		/// <summary>Returns a <see cref="T:System.Web.ModelBinding.ModelMetadata" /> object for all properties of a model.</summary>
		/// <param name="container">The container object.</param>
		/// <param name="containerType">The type of the container object.</param>
		/// <returns>A collection of <see cref="T:System.Web.ModelBinding.ModelMetadata" /> objects.</returns>
		// Token: 0x06004FF6 RID: 20470
		public abstract IEnumerable<ModelMetadata> GetMetadataForProperties(object container, Type containerType);

		/// <summary>Returns metadata for the specified property.</summary>
		/// <param name="modelAccessor">The model accessor.</param>
		/// <param name="containerType">The type of the container.</param>
		/// <param name="propertyName">The name of the property.</param>
		/// <returns>Metadata for the specified property.</returns>
		// Token: 0x06004FF7 RID: 20471
		public abstract ModelMetadata GetMetadataForProperty(Func<object> modelAccessor, Type containerType, string propertyName);

		/// <summary>Returns metadata for the specified model type.</summary>
		/// <param name="modelAccessor">The model accessor.</param>
		/// <param name="modelType">The type of the model.</param>
		/// <returns>Metadata for the specified model type.</returns>
		// Token: 0x06004FF8 RID: 20472
		public abstract ModelMetadata GetMetadataForType(Func<object> modelAccessor, Type modelType);
	}
}
