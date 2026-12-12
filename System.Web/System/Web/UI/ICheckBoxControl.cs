using System;

namespace System.Web.UI
{
	/// <summary>Defines the property and event a control implements to act as a check box. </summary>
	// Token: 0x0200032E RID: 814
	public interface ICheckBoxControl
	{
		/// <summary>Gets or sets the value of an <see cref="T:System.Web.UI.ICheckBoxControl" /> control that indicates whether the control is selected.</summary>
		/// <returns>
		///     <see langword="true" /> if the check box is selected; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x060025DB RID: 9691
		// (set) Token: 0x060025DC RID: 9692
		bool Checked { get; set; }

		/// <summary>Occurs when the value of the <see cref="P:System.Web.UI.ICheckBoxControl.Checked" /> property changes between posts to the server.</summary>
		// Token: 0x1400003C RID: 60
		// (add) Token: 0x060025DD RID: 9693
		// (remove) Token: 0x060025DE RID: 9694
		event EventHandler CheckedChanged;
	}
}
