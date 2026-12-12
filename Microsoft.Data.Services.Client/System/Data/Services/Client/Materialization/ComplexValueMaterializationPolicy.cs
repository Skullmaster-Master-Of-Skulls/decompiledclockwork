using System;
using System.Data.Services.Client.Metadata;
using Microsoft.Data.OData;

namespace System.Data.Services.Client.Materialization
{
	/// <summary>
	/// Use this class to materialize objects provided from an <see cref="T:System.Data.Services.Client.Materialization.ComplexValueMaterializationPolicy" />.
	/// </summary>
	// Token: 0x02000044 RID: 68
	internal class ComplexValueMaterializationPolicy : StructuralValueMaterializationPolicy
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Services.Client.Materialization.ComplexValueMaterializationPolicy" /> class.
		/// </summary>
		/// <param name="materializerContext">The materializer context.</param>
		/// <param name="lazyPrimitivePropertyConverter">The lazy primitive property converter.</param>
		// Token: 0x0600021F RID: 543 RVA: 0x0000B374 File Offset: 0x00009574
		internal ComplexValueMaterializationPolicy(IODataMaterializerContext materializerContext, SimpleLazy<PrimitivePropertyConverter> lazyPrimitivePropertyConverter)
			: base(materializerContext, lazyPrimitivePropertyConverter)
		{
		}

		/// <summary>Materializes a complex type property.</summary>
		/// <param name="propertyType">Type of the complex type to set.</param>
		/// <param name="complexValue">The OData complex value.</param>
		// Token: 0x06000220 RID: 544 RVA: 0x0000B380 File Offset: 0x00009580
		internal void MaterializeComplexTypeProperty(Type propertyType, ODataComplexValue complexValue)
		{
			if (complexValue == null || complexValue.HasMaterializedValue())
			{
				return;
			}
			ClientTypeAnnotation clientTypeAnnotation;
			if (WebUtil.IsWireTypeCollection(complexValue.TypeName))
			{
				clientTypeAnnotation = base.MaterializerContext.ResolveTypeForMaterialization(propertyType, complexValue.TypeName);
			}
			else
			{
				ClientEdmModel model = base.MaterializerContext.Model;
				clientTypeAnnotation = model.GetClientTypeAnnotation(model.GetOrCreateEdmType(propertyType));
			}
			object obj = this.CreateNewInstance(clientTypeAnnotation.EdmType.ToEdmTypeReference(true), propertyType);
			base.MaterializeDataValues(clientTypeAnnotation, complexValue.Properties, base.MaterializerContext.IgnoreMissingProperties);
			base.ApplyDataValues(clientTypeAnnotation, complexValue.Properties, obj);
			complexValue.SetMaterializedValue(obj);
		}
	}
}
