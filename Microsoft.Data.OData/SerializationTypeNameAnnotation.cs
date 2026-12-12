using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Annotation which stores the type name to serialize.
	/// </summary>
	/// <remarks>
	/// This annotation will be recognized on ODataEntry, ODataComplexValue, ODataCollectionValue and ODataPrimitiveValue.
	/// </remarks>
	// Token: 0x02000247 RID: 583
	public sealed class SerializationTypeNameAnnotation
	{
		/// <summary> Gets or sets the type name to serialize, for the annotated item. </summary>
		/// <returns>The type name to serialize, for the annotated item.</returns>
		/// <remarks>
		/// If this property is null, no type name will be written.
		/// If this property is non-null, the property value will be used as the type name written to the payload.
		/// If this annotation is present, it always overrides the type name specified on the annotated item.
		/// If this annotation is not present, the value of the TypeName property on the ODataEntry, ODataComplexValue or ODataCollectionValue
		/// is used as the type name in the payload.
		/// </remarks>
		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x060012B1 RID: 4785 RVA: 0x00046771 File Offset: 0x00044971
		// (set) Token: 0x060012B2 RID: 4786 RVA: 0x00046779 File Offset: 0x00044979
		public string TypeName { get; set; }
	}
}
