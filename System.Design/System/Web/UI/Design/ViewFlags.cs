using System;

namespace System.Web.UI.Design
{
	/// <summary>Indicates which features are enabled with the <see cref="M:System.Web.UI.Design.ControlDesigner.SetViewFlags(System.Web.UI.Design.ViewFlags,System.Boolean)" /> method of a designer.</summary>
	// Token: 0x02000084 RID: 132
	[Flags]
	public enum ViewFlags
	{
		/// <summary>Enables painting events for displaying a custom control at design time.</summary>
		// Token: 0x040001AB RID: 427
		CustomPaint = 1,
		/// <summary>Postpones all events until after the control is completely loaded.</summary>
		// Token: 0x040001AC RID: 428
		DesignTimeHtmlRequiresLoadComplete = 2,
		/// <summary>Enables template editing at design time.</summary>
		// Token: 0x040001AD RID: 429
		TemplateEditing = 4
	}
}
