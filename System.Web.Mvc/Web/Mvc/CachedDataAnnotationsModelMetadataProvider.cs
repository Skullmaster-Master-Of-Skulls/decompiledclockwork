using System;
using System.Collections.Generic;

namespace System.Web.Mvc
{
	/// <summary>Implements the default cached model metadata provider for ASP.NET MVC.</summary>
	// Token: 0x02000072 RID: 114
	public class CachedDataAnnotationsModelMetadataProvider : CachedAssociatedMetadataProvider<CachedDataAnnotationsModelMetadata>
	{
		/// <summary>Returns a container prototype instances of the metadata class.</summary>
		/// <returns>a container prototype instances of the metadata class.</returns>
		/// <param name="attributes">The attributes type.</param>
		/// <param name="containerType">The container type.</param>
		/// <param name="modelType">The model type.</param>
		/// <param name="propertyName">The property name.</param>
		// Token: 0x060003B1 RID: 945 RVA: 0x0000AFD2 File Offset: 0x000091D2
		protected override CachedDataAnnotationsModelMetadata CreateMetadataPrototype(IEnumerable<Attribute> attributes, Type containerType, Type modelType, string propertyName)
		{
			return new CachedDataAnnotationsModelMetadata(this, containerType, modelType, propertyName, attributes);
		}

		/// <summary>Returns a container of real instances of the cached metadata class based on prototype and model accessor.</summary>
		/// <returns>A container of real instances of the cached metadata class.</returns>
		/// <param name="prototype">The prototype.</param>
		/// <param name="modelAccessor">The model accessor.</param>
		// Token: 0x060003B2 RID: 946 RVA: 0x0000AFDF File Offset: 0x000091DF
		protected override CachedDataAnnotationsModelMetadata CreateMetadataFromPrototype(CachedDataAnnotationsModelMetadata prototype, Func<object> modelAccessor)
		{
			return new CachedDataAnnotationsModelMetadata(prototype, modelAccessor);
		}
	}
}
