using System;
using System.Data.Services.Client.Metadata;

namespace System.Data.Services.Client.Materialization
{
	/// <summary>
	/// Creates a policy that is used for materializing Primitive values
	/// </summary>
	// Token: 0x02000049 RID: 73
	internal class PrimitiveValueMaterializationPolicy
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Services.Client.Materialization.PrimitiveValueMaterializationPolicy" /> class.
		/// </summary>
		/// <param name="context">The context.</param>
		/// <param name="lazyPrimitivePropertyConverter">The lazy primitive property converter.</param>
		// Token: 0x06000258 RID: 600 RVA: 0x0000C7E8 File Offset: 0x0000A9E8
		internal PrimitiveValueMaterializationPolicy(IODataMaterializerContext context, SimpleLazy<PrimitivePropertyConverter> lazyPrimitivePropertyConverter)
		{
			this.context = context;
			this.lazyPrimitivePropertyConverter = lazyPrimitivePropertyConverter;
		}

		/// <summary>
		/// Gets the primitive property converter.
		/// </summary>
		/// <value>
		/// The primitive property converter.
		/// </value>
		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000259 RID: 601 RVA: 0x0000C7FE File Offset: 0x0000A9FE
		private PrimitivePropertyConverter PrimitivePropertyConverter
		{
			get
			{
				return this.lazyPrimitivePropertyConverter.Value;
			}
		}

		/// <summary>
		/// Materializes the primitive data value.
		/// </summary>
		/// <param name="collectionItemType">Type of the collection item.</param>
		/// <param name="wireTypeName">Name of the wire type.</param>
		/// <param name="item">The item.</param>
		/// <returns>Materialized primitive data value.</returns>
		// Token: 0x0600025A RID: 602 RVA: 0x0000C814 File Offset: 0x0000AA14
		public object MaterializePrimitiveDataValue(Type collectionItemType, string wireTypeName, object item)
		{
			object obj = null;
			this.MaterializePrimitiveDataValue(collectionItemType, wireTypeName, item, () => "TODO: Is this reachable?", out obj);
			return obj;
		}

		/// <summary>
		/// Materializes the primitive data value collection element.
		/// </summary>
		/// <param name="collectionItemType">The collection item type.</param>
		/// <param name="wireTypeName">Name of the wire type.</param>
		/// <param name="item">The item.</param>
		/// <returns>Materialized primitive collection element value</returns>
		// Token: 0x0600025B RID: 603 RVA: 0x0000C854 File Offset: 0x0000AA54
		public object MaterializePrimitiveDataValueCollectionElement(Type collectionItemType, string wireTypeName, object item)
		{
			object obj = null;
			this.MaterializePrimitiveDataValue(collectionItemType, wireTypeName, item, () => Strings.Collection_NullCollectionItemsNotSupported, out obj);
			return obj;
		}

		/// <summary>Materializes a primitive value. No op or non-primitive values.</summary>
		/// <param name="type">Type of value to set.</param>
		/// <param name="wireTypeName">Type name from the payload.</param>
		/// <param name="value">Value of primitive provided by ODL.</param>
		/// <param name="throwOnNullMessage">The exception message if the value is null.</param>
		/// <param name="materializedValue">The materialized value.</param>
		/// <returns>true if the value was set; false if it wasn't (typically because it's a complex value).</returns>
		// Token: 0x0600025C RID: 604 RVA: 0x0000C890 File Offset: 0x0000AA90
		private bool MaterializePrimitiveDataValue(Type type, string wireTypeName, object value, Func<string> throwOnNullMessage, out object materializedValue)
		{
			Type type2 = Nullable.GetUnderlyingType(type) ?? type;
			PrimitiveType primitiveType;
			bool flag = PrimitiveType.TryGetPrimitiveType(type2, out primitiveType);
			if (!flag)
			{
				ClientTypeAnnotation clientTypeAnnotation = this.context.ResolveTypeForMaterialization(type, wireTypeName);
				flag = PrimitiveType.TryGetPrimitiveType(clientTypeAnnotation.ElementType, out primitiveType);
			}
			if (flag)
			{
				if (value == null)
				{
					if (!ClientTypeUtil.CanAssignNull(type))
					{
						throw new InvalidOperationException(throwOnNullMessage());
					}
					materializedValue = null;
				}
				else
				{
					materializedValue = this.PrimitivePropertyConverter.ConvertPrimitiveValue(value, type2);
				}
				return true;
			}
			materializedValue = null;
			return false;
		}

		/// <summary> MaterializerContext used to resolve types for materialization. </summary>
		// Token: 0x0400023B RID: 571
		private readonly IODataMaterializerContext context;

		/// <summary>
		/// primitive property converter used to convert the property have the value has been materialized. </summary>
		// Token: 0x0400023C RID: 572
		private readonly SimpleLazy<PrimitivePropertyConverter> lazyPrimitivePropertyConverter;
	}
}
