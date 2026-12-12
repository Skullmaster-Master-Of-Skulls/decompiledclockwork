using System;
using System.Collections.Generic;

namespace System.Web.ModelBinding
{
	/// <summary>Provides an empty metadata provider for data models that do not require metadata.</summary>
	// Token: 0x0200064D RID: 1613
	public class EmptyModelMetadataProvider : AssociatedMetadataProvider
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Web.ModelBinding.ModelMetadata" /> class.</summary>
		/// <param name="attributes">The attributes.</param>
		/// <param name="containerType">The type of the container, or <see langword="null" /> if there is no container.</param>
		/// <param name="modelAccessor">The model accessor.</param>
		/// <param name="modelType">The type of the model.</param>
		/// <param name="propertyName">The name of the property or <see langword="null" /> if the model is not a property.</param>
		/// <returns>An empty metadata object.</returns>
		// Token: 0x06004F8D RID: 20365 RVA: 0x001143DF File Offset: 0x001125DF
		protected override ModelMetadata CreateMetadata(IEnumerable<Attribute> attributes, Type containerType, Func<object> modelAccessor, Type modelType, string propertyName)
		{
			return new ModelMetadata(this, containerType, modelAccessor, modelType, propertyName);
		}
	}
}
