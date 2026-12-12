using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// The enumerator that holds the possible values for the Animation property in TilePeekTemplateSettings.
	/// </summary>
	// Token: 0x020008FD RID: 2301
	public enum ClientTemplateAnimation
	{
		/// <summary>
		/// No animation. This is the default value.
		/// </summary>
		/// <value>Numeric value: 0</value>
		// Token: 0x0400153A RID: 5434
		None,
		/// <summary>
		/// Shows the PeekTemplate container with a size increase from 0 to the size set in its properties.
		/// </summary>
		/// <value>Numeric value: 1</value>
		// Token: 0x0400153B RID: 5435
		Resize,
		/// <summary>
		/// Shows the PeekTemplate container with a change of the opacity from transparent to opaque.
		/// </summary>
		/// <value>Numeric value: 2</value>
		// Token: 0x0400153C RID: 5436
		Fade,
		/// <summary>
		/// Slides the PeekTemplate container down from its titlebar.
		/// </summary>
		/// <value>Numeric value: 4</value>
		// Token: 0x0400153D RID: 5437
		Slide = 4
	}
}
