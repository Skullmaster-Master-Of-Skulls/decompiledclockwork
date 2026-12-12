using System;
using System.Collections.Generic;

namespace System.Web.Http.Metadata.Providers
{
	/// <summary>Represents an empty model metadata provider.</summary>
	// Token: 0x02000139 RID: 313
	public class EmptyModelMetadataProvider : AssociatedMetadataProvider<ModelMetadata>
	{
		/// <summary>Creates a prototype of the metadata provider of the <see cref="T:System.Web.Http.Metadata.Providers.EmptyModelMetadataProvider" />.</summary>
		/// <returns>A prototype of the metadata provider.</returns>
		/// <param name="attributes">The attributes.</param>
		/// <param name="containerType">The type of container.</param>
		/// <param name="modelType">The type of model.</param>
		/// <param name="propertyName">The name of the property.</param>
		// Token: 0x060007D4 RID: 2004 RVA: 0x0001A0FF File Offset: 0x000182FF
		protected override ModelMetadata CreateMetadataPrototype(IEnumerable<Attribute> attributes, Type containerType, Type modelType, string propertyName)
		{
			return new ModelMetadata(this, containerType, null, modelType, propertyName);
		}

		/// <summary>Creates metadata from prototype.</summary>
		/// <returns>The metadata.</returns>
		/// <param name="prototype">The model metadata prototype.</param>
		/// <param name="modelAccessor">The model accessor.</param>
		// Token: 0x060007D5 RID: 2005 RVA: 0x0001A10C File Offset: 0x0001830C
		protected override ModelMetadata CreateMetadataFromPrototype(ModelMetadata prototype, Func<object> modelAccessor)
		{
			return new ModelMetadata(this, prototype.ContainerType, modelAccessor, prototype.ModelType, prototype.PropertyName);
		}
	}
}
