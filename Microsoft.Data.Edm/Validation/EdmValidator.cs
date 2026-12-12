using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Edm.Library;
using Microsoft.Data.Edm.Validation.Internal;

namespace Microsoft.Data.Edm.Validation
{
	/// <summary>
	/// Collection of validation methods.
	/// </summary>
	// Token: 0x020001EE RID: 494
	public static class EdmValidator
	{
		/// <summary>
		/// Validate the <see cref="T:Microsoft.Data.Edm.IEdmModel" /> and all of its properties using the current version of the model.
		/// If the model has no version, <see cref="F:Microsoft.Data.Edm.Library.EdmConstants.EdmVersionLatest" /> is used.
		/// </summary>
		/// <param name="root">The root of the model to be validated.</param>
		/// <param name="errors">Errors encountered while validating the model.</param>
		/// <returns>True if model is valid, otherwise false.</returns>
		// Token: 0x06000BE2 RID: 3042 RVA: 0x00022AB4 File Offset: 0x00020CB4
		public static bool Validate(this IEdmModel root, out IEnumerable<EdmError> errors)
		{
			return root.Validate(root.GetEdmVersion() ?? EdmConstants.EdmVersionLatest, out errors);
		}

		/// <summary>
		/// Validate the <see cref="T:Microsoft.Data.Edm.IEdmModel" /> and all of its properties given certain version.
		/// </summary>
		/// <param name="root">The root of the model to be validated.</param>
		/// <param name="version">Version of Edm to validate against.</param>
		/// <param name="errors">Errors encountered while validating the model.</param>
		/// <returns>True if model is valid, otherwise false.</returns>
		// Token: 0x06000BE3 RID: 3043 RVA: 0x00022ACC File Offset: 0x00020CCC
		public static bool Validate(this IEdmModel root, Version version, out IEnumerable<EdmError> errors)
		{
			return root.Validate(ValidationRuleSet.GetEdmModelRuleSet(version), out errors);
		}

		/// <summary>
		/// Validate the <see cref="T:Microsoft.Data.Edm.IEdmModel" /> and all of its properties given certain version.
		/// </summary>
		/// <param name="root">The root of the model to be validated.</param>
		/// <param name="ruleSet">Custom rule set to validate against.</param>
		/// <param name="errors">Errors encountered while validating the model.</param>
		/// <returns>True if model is valid, otherwise false.</returns>
		// Token: 0x06000BE4 RID: 3044 RVA: 0x00022ADB File Offset: 0x00020CDB
		public static bool Validate(this IEdmModel root, ValidationRuleSet ruleSet, out IEnumerable<EdmError> errors)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(root, "root");
			EdmUtil.CheckArgumentNull<ValidationRuleSet>(ruleSet, "ruleSet");
			errors = InterfaceValidator.ValidateModelStructureAndSemantics(root, ruleSet);
			return errors.FirstOrDefault<EdmError>() == null;
		}
	}
}
