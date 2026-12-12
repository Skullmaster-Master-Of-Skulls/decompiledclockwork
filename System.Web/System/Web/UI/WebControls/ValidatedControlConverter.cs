using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Converts a control on the Web Forms page that can be validated with a validation control to a string containing the control's ID.</summary>
	// Token: 0x02000508 RID: 1288
	public class ValidatedControlConverter : ControlIDConverter
	{
		/// <summary>Returns a value indicating whether the specified control should be added to the list of controls that can be validated.</summary>
		/// <param name="control">The control to check. </param>
		/// <returns>
		///     <see langword="true" /> if the control should be added to the list of controls that can be validated; otherwise, <see langword="false" />.</returns>
		// Token: 0x060040F2 RID: 16626 RVA: 0x000D4538 File Offset: 0x000D2738
		protected override bool FilterControl(Control control)
		{
			ValidationPropertyAttribute validationPropertyAttribute = (ValidationPropertyAttribute)TypeDescriptor.GetAttributes(control)[typeof(ValidationPropertyAttribute)];
			return validationPropertyAttribute != null && validationPropertyAttribute.Name != null;
		}
	}
}
