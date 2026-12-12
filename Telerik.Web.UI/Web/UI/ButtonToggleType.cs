using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Specifies the possible values for the <strong>ToggleType</strong> property of the RadButton control.
	/// This property is valid when <see cref="P:Telerik.Web.UI.RadButton.ButtonType">ButtonType</see> property is set
	/// to ToggleButton.
	/// </summary>
	// Token: 0x02000A2B RID: 2603
	public enum ButtonToggleType
	{
		/// <summary>
		/// The toggle button behavior is disabled. RadButton behaves as a standard push button.
		/// </summary>
		// Token: 0x04001812 RID: 6162
		None,
		/// <summary>
		/// The RadButton control behaves as a standard ASP.NET CheckBox.
		/// </summary>
		// Token: 0x04001813 RID: 6163
		CheckBox,
		/// <summary>
		/// The RadButton control behaves as a standard ASP.NET RadioButton.
		/// </summary>
		// Token: 0x04001814 RID: 6164
		Radio,
		/// <summary>
		/// The RadButton control behaves as a  custom ToggleButton. 
		/// Use the ToggleStates collection to set custom states of the RadButton control.
		/// </summary>
		// Token: 0x04001815 RID: 6165
		CustomToggle
	}
}
