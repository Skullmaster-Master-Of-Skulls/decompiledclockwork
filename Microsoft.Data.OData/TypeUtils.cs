using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Utility methods for working with CLR types.
	/// </summary>
	// Token: 0x0200027C RID: 636
	internal static class TypeUtils
	{
		/// <summary>Checks whether the specified type is a generic nullable type.</summary>
		/// <param name="type">Type to check.</param>
		/// <returns>true if <paramref name="type" /> is nullable; false otherwise.</returns>
		// Token: 0x060014F9 RID: 5369 RVA: 0x0004E2D0 File Offset: 0x0004C4D0
		internal static bool IsNullableType(Type type)
		{
			return type.IsGenericType() && type.GetGenericTypeDefinition() == typeof(Nullable<>);
		}

		/// <summary>Gets a non-nullable version of the specified type.</summary>
		/// <param name="type">Type to get non-nullable version for.</param>
		/// <returns>
		/// <paramref name="type" /> if type is a reference type or a 
		/// non-nullable type; otherwise, the underlying value type.
		/// </returns>
		// Token: 0x060014FA RID: 5370 RVA: 0x0004E2F1 File Offset: 0x0004C4F1
		internal static Type GetNonNullableType(Type type)
		{
			return Nullable.GetUnderlyingType(type) ?? type;
		}

		/// <summary>
		/// Checks whether the specified <paramref name="type" /> can be assigned null. If it is a non-nullable
		/// value type it creates the corresonding nullable type and returns it.
		/// </summary>
		/// <param name="type">The type to check.</param>
		/// <returns>The <paramref name="type" /> if it allows null or the corresponding nullable type.</returns>
		// Token: 0x060014FB RID: 5371 RVA: 0x0004E300 File Offset: 0x0004C500
		internal static Type GetNullableType(Type type)
		{
			if (!TypeUtils.TypeAllowsNull(type))
			{
				type = typeof(Nullable<>).MakeGenericType(new Type[] { type });
			}
			return type;
		}

		/// <summary>Checks whether the specified <paramref name="type" /> can be assigned null.</summary>
		/// <param name="type">Type to check.</param>
		/// <returns>true if type is a reference type or a Nullable type; false otherwise.</returns>
		// Token: 0x060014FC RID: 5372 RVA: 0x0004E333 File Offset: 0x0004C533
		internal static bool TypeAllowsNull(Type type)
		{
			return !type.IsValueType() || TypeUtils.IsNullableType(type);
		}

		/// <summary>
		/// Determines if two CLR types are equivalent.
		/// </summary>
		/// <param name="typeA">First type to compare.</param>
		/// <param name="typeB">Second type to compare.</param>
		/// <returns>true if the types are equivalent (they both represent the same type), or false otherwise.</returns>
		/// <remarks>This method abstracts away the necessity to call Type.IsEquivalentTo method in .NET 4 and higher but 
		/// use simple reference equality on platforms which don't have that method (like Silverlight).</remarks>
		// Token: 0x060014FD RID: 5373 RVA: 0x0004E345 File Offset: 0x0004C545
		internal static bool AreTypesEquivalent(Type typeA, Type typeB)
		{
			return !(typeA == null) && !(typeB == null) && typeA.IsEquivalentTo(typeB);
		}
	}
}
