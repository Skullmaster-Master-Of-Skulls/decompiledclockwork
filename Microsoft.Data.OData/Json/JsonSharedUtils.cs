using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Json
{
	/// <summary>
	/// Shared JSON util code for ODataLib and Server.
	/// </summary>
	// Token: 0x02000147 RID: 327
	internal static class JsonSharedUtils
	{
		/// <summary>
		/// Determines if the given double is serialized as a string in JSON.
		/// </summary>
		/// <param name="value">The value to check.</param>
		/// <returns>true if the value should be written as a string, false if should be written as a JSON number.</returns>
		// Token: 0x060008D1 RID: 2257 RVA: 0x0001C614 File Offset: 0x0001A814
		internal static bool IsDoubleValueSerializedAsString(double value)
		{
			return double.IsInfinity(value) || double.IsNaN(value);
		}

		/// <summary>
		/// Determines if the given primitive value is of a basic type where we can rely on just the JSON representation to convey type information.
		/// If so, we don't have to write the type name.
		/// </summary>
		/// <param name="primitiveValue">The primitive value in question.</param>
		/// <param name="valueTypeReference">The type of the primitive value.</param>
		/// <returns>true if the given primitive value is of a basic JSON type, false otherwise.</returns>
		// Token: 0x060008D2 RID: 2258 RVA: 0x0001C628 File Offset: 0x0001A828
		internal static bool ValueTypeMatchesJsonType(ODataPrimitiveValue primitiveValue, IEdmPrimitiveTypeReference valueTypeReference)
		{
			EdmPrimitiveTypeKind edmPrimitiveTypeKind = valueTypeReference.PrimitiveKind();
			if (edmPrimitiveTypeKind <= EdmPrimitiveTypeKind.Double)
			{
				if (edmPrimitiveTypeKind != EdmPrimitiveTypeKind.Boolean)
				{
					if (edmPrimitiveTypeKind != EdmPrimitiveTypeKind.Double)
					{
						return false;
					}
					double num = (double)primitiveValue.Value;
					return !JsonSharedUtils.IsDoubleValueSerializedAsString(num);
				}
			}
			else if (edmPrimitiveTypeKind != EdmPrimitiveTypeKind.Int32 && edmPrimitiveTypeKind != EdmPrimitiveTypeKind.String)
			{
				return false;
			}
			return true;
		}
	}
}
