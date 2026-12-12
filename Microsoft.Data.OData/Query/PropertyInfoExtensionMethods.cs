using System;
using System.Reflection;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Extension methods to make it easier to work with PropertyInfo objects on a type.
	/// </summary>
	// Token: 0x020000BE RID: 190
	internal static class PropertyInfoExtensionMethods
	{
		/// <summary>
		/// Gets the property info for the EDM property on the specified type.
		/// </summary>
		/// <param name="typeReference">The type to get the property on.</param>
		/// <param name="property">Property instance to get the property info for.</param>
		/// <param name="model">Model containing annotations.</param>
		/// <returns>Returns the PropertyInfo object for the specified property.</returns>
		/// <remarks>The method searches this type as well as all its base types for the property.</remarks>
		// Token: 0x060004A0 RID: 1184 RVA: 0x0000FCCC File Offset: 0x0000DECC
		internal static PropertyInfo GetPropertyInfo(this IEdmStructuredTypeReference typeReference, IEdmProperty property, IEdmModel model)
		{
			IEdmStructuredType edmStructuredType = typeReference.StructuredDefinition();
			return PropertyInfoTypeAnnotation.GetPropertyInfoTypeAnnotation(edmStructuredType, model).GetPropertyInfo(edmStructuredType, property, model);
		}
	}
}
