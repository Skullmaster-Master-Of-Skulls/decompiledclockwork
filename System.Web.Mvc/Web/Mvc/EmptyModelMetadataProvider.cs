using System;
using System.Collections.Generic;

namespace System.Web.Mvc
{
	/// <summary>Provides an empty metadata provider for data models that do not require metadata.</summary>
	// Token: 0x0200014F RID: 335
	public class EmptyModelMetadataProvider : AssociatedMetadataProvider
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Web.Mvc.ModelMetadata" /> class.</summary>
		/// <returns>A new instance of the <see cref="T:System.Web.Mvc.ModelMetadata" /> class.</returns>
		/// <param name="attributes">The attributes.</param>
		/// <param name="containerType">The type of the container.</param>
		/// <param name="modelAccessor">The model accessor.</param>
		/// <param name="modelType">The type of the model.</param>
		/// <param name="propertyName">The name of the model.</param>
		// Token: 0x06000897 RID: 2199 RVA: 0x00017DC7 File Offset: 0x00015FC7
		protected override ModelMetadata CreateMetadata(IEnumerable<Attribute> attributes, Type containerType, Func<object> modelAccessor, Type modelType, string propertyName)
		{
			return new ModelMetadata(this, containerType, modelAccessor, modelType, propertyName);
		}
	}
}
