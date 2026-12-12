using System;
using System.Collections.Generic;

namespace System.Web.Mvc
{
	/// <summary>Provides an abstract base class for a custom metadata provider.</summary>
	// Token: 0x0200006B RID: 107
	public abstract class ModelMetadataProvider
	{
		/// <summary>Gets a <see cref="T:System.Web.Mvc.ModelMetadata" /> object for each property of a model.</summary>
		/// <returns>A <see cref="T:System.Web.Mvc.ModelMetadata" /> object for each property of a model.</returns>
		/// <param name="container">The container.</param>
		/// <param name="containerType">The type of the container.</param>
		// Token: 0x060002E1 RID: 737
		public abstract IEnumerable<ModelMetadata> GetMetadataForProperties(object container, Type containerType);

		/// <summary>Gets metadata for the specified property.</summary>
		/// <returns>A <see cref="T:System.Web.Mvc.ModelMetadata" /> object for the property.</returns>
		/// <param name="modelAccessor">The model accessor.</param>
		/// <param name="containerType">The type of the container.</param>
		/// <param name="propertyName">The property to get the metadata model for.</param>
		// Token: 0x060002E2 RID: 738
		public abstract ModelMetadata GetMetadataForProperty(Func<object> modelAccessor, Type containerType, string propertyName);

		/// <summary>Gets metadata for the specified model accessor and model type.</summary>
		/// <returns>A <see cref="T:System.Web.Mvc.ModelMetadata" /> object for the specified model accessor and model type.</returns>
		/// <param name="modelAccessor">The model accessor.</param>
		/// <param name="modelType">The type of the model.</param>
		// Token: 0x060002E3 RID: 739
		public abstract ModelMetadata GetMetadataForType(Func<object> modelAccessor, Type modelType);
	}
}
