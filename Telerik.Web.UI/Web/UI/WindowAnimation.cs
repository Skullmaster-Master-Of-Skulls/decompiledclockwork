using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// The enumerator that holds the possible values for the Animation property.
	/// </summary>
	// Token: 0x02001366 RID: 4966
	public enum WindowAnimation
	{
		/// <summary>
		/// No animation. This is the default value.
		/// </summary>
		/// <value>Numeric value: 0</value>
		// Token: 0x0400378F RID: 14223
		None,
		/// <summary>
		/// Shows the RadWindow with a size increase from 0 to the size set in its properties.
		/// </summary>
		/// <value>Numeric value: 1</value>
		// Token: 0x04003790 RID: 14224
		Resize,
		/// <summary>
		/// Shows the RadWindow with a change of the opacity from transparent to opaque.
		/// </summary>
		/// <value>Numeric value: 2</value>
		// Token: 0x04003791 RID: 14225
		Fade,
		/// <summary>
		/// Slides the RadWindow down from its title bar.
		/// </summary>
		/// <value>Numeric value: 4</value>
		// Token: 0x04003792 RID: 14226
		Slide = 4,
		/// <summary>
		/// Shows the RadWindow with a change of position from outside of the viewport to the position specified by its properties.
		/// </summary>
		/// <value>Numeric value: 8</value>
		// Token: 0x04003793 RID: 14227
		FlyIn = 8
	}
}
