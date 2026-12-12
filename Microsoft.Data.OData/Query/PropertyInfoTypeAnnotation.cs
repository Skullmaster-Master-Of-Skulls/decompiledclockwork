using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Annotation stored on a type to hold PropertyInfo objects for its properties.
	/// </summary>
	// Token: 0x020000BF RID: 191
	internal sealed class PropertyInfoTypeAnnotation
	{
		/// <summary>
		/// Gets the property info annotation for the specified type or creates a new one if it doesn't exist.
		/// </summary>
		/// <param name="structuredType">The type to get the annotation for.</param>
		/// <param name="model">The model containing annotations.</param>
		/// <returns>The property info annotation.</returns>
		// Token: 0x060004A1 RID: 1185 RVA: 0x0000FCF0 File Offset: 0x0000DEF0
		internal static PropertyInfoTypeAnnotation GetPropertyInfoTypeAnnotation(IEdmStructuredType structuredType, IEdmModel model)
		{
			PropertyInfoTypeAnnotation propertyInfoTypeAnnotation = model.GetAnnotationValue<PropertyInfoTypeAnnotation>(structuredType);
			if (propertyInfoTypeAnnotation == null)
			{
				propertyInfoTypeAnnotation = new PropertyInfoTypeAnnotation();
				model.SetAnnotationValue(structuredType, propertyInfoTypeAnnotation);
			}
			return propertyInfoTypeAnnotation;
		}

		/// <summary>
		/// Gets the property info for the EDM property declared on this type.
		/// </summary>
		/// <param name="structuredType">The structured type to get the property on.</param>
		/// <param name="property">Property instance to get the property info for.</param>
		/// <param name="model">The model containing annotations.</param>
		/// <returns>Returns the PropertyInfo object for the specified EDM property.</returns>
		// Token: 0x060004A2 RID: 1186 RVA: 0x0000FD18 File Offset: 0x0000DF18
		internal PropertyInfo GetPropertyInfo(IEdmStructuredType structuredType, IEdmProperty property, IEdmModel model)
		{
			if (this.propertyInfosDeclaredOnThisType == null)
			{
				this.propertyInfosDeclaredOnThisType = new Dictionary<IEdmProperty, PropertyInfo>(ReferenceEqualityComparer<IEdmProperty>.Instance);
			}
			PropertyInfo property2;
			if (!this.propertyInfosDeclaredOnThisType.TryGetValue(property, out property2))
			{
				BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Public;
				property2 = structuredType.GetInstanceType(model).GetProperty(property.Name, bindingFlags);
				if (property2 == null)
				{
					throw new ODataException(Strings.PropertyInfoTypeAnnotation_CannotFindProperty(structuredType.ODataFullName(), structuredType.GetInstanceType(model), property.Name));
				}
				this.propertyInfosDeclaredOnThisType.Add(property, property2);
			}
			return property2;
		}

		/// <summary>
		/// Cache of property info objects already created for properties on the type the annotation is on.
		/// </summary>
		// Token: 0x04000193 RID: 403
		private Dictionary<IEdmProperty, PropertyInfo> propertyInfosDeclaredOnThisType;
	}
}
