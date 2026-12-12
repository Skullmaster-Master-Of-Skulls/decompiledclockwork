using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Controls the animation that is used to make the tooltip initially visible. No animation is used by default.
	/// </summary>
	// Token: 0x0200133B RID: 4923
	public enum ToolTipAnimation
	{
		/// <summary>
		/// No animation is used. This is the default value.
		/// </summary>
		/// <value>The numeric value is 0</value>
		// Token: 0x040036D2 RID: 14034
		None,
		/// <summary>
		/// Shows the tooltip with a size increase from 0 to the size set in its properties.
		/// </summary>
		/// <value>The numeric value is 1</value>
		// Token: 0x040036D3 RID: 14035
		Resize,
		/// <summary>
		/// Shows the tooltip with a change of the opacity from transparent to opaque.
		/// </summary>
		/// <value>The numeric value is 2</value>
		// Token: 0x040036D4 RID: 14036
		Fade,
		/// <summary>
		/// Slides the tooltip down from its top.
		/// </summary>
		/// <value>The numeric value is 4</value>
		// Token: 0x040036D5 RID: 14037
		Slide = 4,
		/// <summary>
		/// Shows the tooltip with a change of position from outside of the viewport to the position specified by its properties.
		/// </summary>
		/// <value>The numeric value is 8</value>
		// Token: 0x040036D6 RID: 14038
		FlyIn = 8
	}
}
