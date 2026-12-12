using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Specifies the possible values for the <strong>ButtonType</strong> property of the RadButton control.
	/// </summary>
	// Token: 0x02000A2C RID: 2604
	public enum RadButtonType
	{
		/// <summary>
		/// A standard <strong>INPUT</strong> element with type=submit or type=button is rendered. UseSubmitBehavior property controls the the type of the INPUT.
		/// </summary>
		// Token: 0x04001817 RID: 6167
		StandardButton,
		/// <summary>
		/// An ANCHOR element is rendered. Target and NavigateUrl properties are specific for this button type.
		/// </summary>
		// Token: 0x04001818 RID: 6168
		LinkButton,
		/// <summary>
		/// Use this ButtonType when you want to use the RadButton as RadioButton or CheckBox.
		/// </summary>
		// Token: 0x04001819 RID: 6169
		ToggleButton,
		/// <summary>
		/// Skinned LinkButton with applied rounded corners.
		/// </summary>
		// Token: 0x0400181A RID: 6170
		SkinnedButton = 4
	}
}
