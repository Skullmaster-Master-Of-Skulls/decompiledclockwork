using System;

namespace System.Web.UI.Design
{
	/// <summary>Specifies the possible locations for adding a control in a container.</summary>
	// Token: 0x0200001B RID: 27
	public enum ControlLocation
	{
		/// <summary>Adds the control before the current selection or current control.</summary>
		// Token: 0x040000DD RID: 221
		Before,
		/// <summary>Adds the control after the current selection or current control.</summary>
		// Token: 0x040000DE RID: 222
		After,
		/// <summary>Adds the control at the start of the document.</summary>
		// Token: 0x040000DF RID: 223
		First,
		/// <summary>Adds the control at the end of the document.</summary>
		// Token: 0x040000E0 RID: 224
		Last,
		/// <summary>Adds the control as the first child of the selected control, if the selected control is a container control.</summary>
		// Token: 0x040000E1 RID: 225
		FirstChild,
		/// <summary>Adds the control as the last child of the selected control, if the selected control is a container control.</summary>
		// Token: 0x040000E2 RID: 226
		LastChild
	}
}
