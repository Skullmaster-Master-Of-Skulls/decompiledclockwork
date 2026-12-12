using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Defines the available RadRotator layout and animation types.
	/// </summary>
	// Token: 0x02001A04 RID: 6660
	public enum RotatorType
	{
		/// <summary>
		/// Automatically move the items of the rotator after a specified delay.
		/// </summary>
		// Token: 0x040048FA RID: 18682
		AutomaticAdvance = 1,
		/// <summary>
		/// Move the rotator items when the mouse is over the rotator buttons.
		/// </summary>
		// Token: 0x040048FB RID: 18683
		ButtonsOver,
		/// <summary>
		/// Move the rotator items when the user clicks one of the rotator buttons.
		/// </summary>
		// Token: 0x040048FC RID: 18684
		Buttons,
		/// <summary>
		/// Use a slideshow effect to move the items of the rotator automatically after a specified delay.
		/// </summary>
		// Token: 0x040048FD RID: 18685
		SlideShow,
		/// <summary>
		/// Use a slideshow effect to move the items of the rotator when the user clicks one of the rotator buttons.
		/// </summary>
		// Token: 0x040048FE RID: 18686
		SlideShowButtons,
		/// <summary>
		/// The rotator items will not move automatically. The developer must write JavaScript code to guide the movement of the rotator items.
		/// </summary>
		// Token: 0x040048FF RID: 18687
		FromCode,
		/// <summary>
		/// Use a carousel (items arranged in a ellipse) to move the rotator items automatically after a specified delay.
		/// </summary>
		// Token: 0x04004900 RID: 18688
		Carousel,
		/// <summary>
		/// Use a carousel (items arranged in a ellipse) to move the rotator items when the user clicks one of the rotator buttons.
		/// </summary>
		// Token: 0x04004901 RID: 18689
		CarouselButtons,
		/// <summary>
		/// Use a coverflow ("iTunes" like) to move the rotator items automatically after a specified delay.
		/// </summary>
		// Token: 0x04004902 RID: 18690
		CoverFlow,
		/// <summary>
		/// Use a coverflow ("iTunes" like) to move the rotator items when the user clicks one of the rotator buttons.
		/// </summary>
		// Token: 0x04004903 RID: 18691
		CoverFlowButtons
	}
}
