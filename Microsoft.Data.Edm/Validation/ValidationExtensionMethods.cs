using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Edm.Validation.Internal;

namespace Microsoft.Data.Edm.Validation
{
	/// <summary>
	/// Contains IsBad() and Errors() extension methods.
	/// </summary>
	// Token: 0x02000239 RID: 569
	public static class ValidationExtensionMethods
	{
		/// <summary>
		/// Returns true if this element contains errors returned by the <see cref="M:Microsoft.Data.Edm.Validation.ValidationExtensionMethods.Errors(Microsoft.Data.Edm.IEdmElement)" /> method.
		/// </summary>
		/// <param name="element">Reference to the calling object.</param>
		/// <returns>This element is an invalid element.</returns>
		// Token: 0x06000C9A RID: 3226 RVA: 0x0002548D File Offset: 0x0002368D
		public static bool IsBad(this IEdmElement element)
		{
			EdmUtil.CheckArgumentNull<IEdmElement>(element, "element");
			return element.Errors().FirstOrDefault<EdmError>() != null;
		}

		/// <summary>
		/// Gets the errors, if any, that belong to this element or elements that this element contains. For example errors for a structural type include the errors of the type itself and errors of its declared properties.
		/// The method does not analyze elements referenced by this element. For example errors of a property do not include errors from its type.
		/// </summary>
		/// <param name="element">Reference to the calling object.</param>
		/// <returns>Any errors that belong to this element or elements that element contains.</returns>
		// Token: 0x06000C9B RID: 3227 RVA: 0x000254AC File Offset: 0x000236AC
		public static IEnumerable<EdmError> Errors(this IEdmElement element)
		{
			EdmUtil.CheckArgumentNull<IEdmElement>(element, "element");
			return InterfaceValidator.GetStructuralErrors(element);
		}

		/// <summary>
		/// Gets the errors, if any, that belong to this type reference or its definition.
		/// </summary>
		/// <param name="type">The type reference.</param>
		/// <returns>Any errors that belong to this type reference or its definition.</returns>
		// Token: 0x06000C9C RID: 3228 RVA: 0x000254C0 File Offset: 0x000236C0
		public static IEnumerable<EdmError> TypeErrors(this IEdmTypeReference type)
		{
			EdmUtil.CheckArgumentNull<IEdmTypeReference>(type, "type");
			return InterfaceValidator.GetStructuralErrors(type).Concat<EdmError>(InterfaceValidator.GetStructuralErrors(type.Definition));
		}
	}
}
