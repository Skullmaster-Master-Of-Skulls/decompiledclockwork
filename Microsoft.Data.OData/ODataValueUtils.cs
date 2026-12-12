using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class with utility methods to deal with values in ODataLib.
	/// </summary>
	// Token: 0x0200015F RID: 351
	internal static class ODataValueUtils
	{
		/// <summary>
		/// Converts an object to an ODataValue. If the given object is already an ODataValue (such as an ODataCompleValue, ODataCollectionValue, etc.), the original object will be returned.
		/// </summary>
		/// <param name="objectToConvert">The object to convert to an ODataValue</param>
		/// <returns>The given object as an ODataValue.</returns>
		// Token: 0x0600099B RID: 2459 RVA: 0x0001DCD8 File Offset: 0x0001BED8
		internal static ODataValue ToODataValue(this object objectToConvert)
		{
			if (objectToConvert == null)
			{
				return new ODataNullValue();
			}
			ODataValue odataValue = objectToConvert as ODataValue;
			if (odataValue != null)
			{
				return odataValue;
			}
			return new ODataPrimitiveValue(objectToConvert);
		}

		/// <summary>
		/// Converts an ODataValue to the old style of representing values, where null values are null and primitive values are just the direct primitive (no longer wrapped by ODataPrimitiveValue).
		/// All other value types, such as ODataComplexValue and ODataCollectionValue are returned unchanged.
		/// </summary>
		/// <param name="odataValue">The value to convert.</param>
		/// <returns>The value behind the given ODataValue.</returns>
		// Token: 0x0600099C RID: 2460 RVA: 0x0001DD00 File Offset: 0x0001BF00
		internal static object FromODataValue(this ODataValue odataValue)
		{
			if (odataValue is ODataNullValue)
			{
				return null;
			}
			ODataPrimitiveValue odataPrimitiveValue = odataValue as ODataPrimitiveValue;
			if (odataPrimitiveValue != null)
			{
				return odataPrimitiveValue.Value;
			}
			return odataValue;
		}
	}
}
