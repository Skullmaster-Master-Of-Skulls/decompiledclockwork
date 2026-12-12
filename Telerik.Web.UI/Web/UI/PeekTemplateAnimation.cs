using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// The enumerator that holds the possible values for the Animation property in TilePeekTemplateSettings.
	/// </summary>
	// Token: 0x02000908 RID: 2312
	public enum PeekTemplateAnimation
	{
		/// <summary>
		/// No animation. This is the default value.
		/// </summary>
		/// <value>Numeric value: 0</value>
		// Token: 0x04001554 RID: 5460
		None,
		/// <summary>
		/// Shows the PeekTemplate container with a size increase from 0 to the size set in its properties.
		/// </summary>
		/// <value>Numeric value: 1</value>
		// Token: 0x04001555 RID: 5461
		Resize,
		/// <summary>
		/// Shows the PeekTemplate container with a change of the opacity from transparent to opaque.
		/// </summary>
		/// <value>Numeric value: 2</value>
		// Token: 0x04001556 RID: 5462
		Fade,
		/// <summary>
		/// Slides the PeekTemplate container down from its titlebar.
		/// </summary>
		/// <value>Numeric value: 4</value>
		// Token: 0x04001557 RID: 5463
		Slide = 4
	}
}
