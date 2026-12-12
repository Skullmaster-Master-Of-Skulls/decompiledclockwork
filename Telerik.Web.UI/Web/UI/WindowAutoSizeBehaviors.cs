using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Specifies the automatic resize behavior of a RadWindow.
	/// </summary>
	// Token: 0x02001367 RID: 4967
	[Flags]
	public enum WindowAutoSizeBehaviors
	{
		/// <summary>
		/// Resizes according to the width of the content. The top left corner stays in place.
		/// </summary>
		/// <value>Numeric value: 1</value>
		// Token: 0x04003795 RID: 14229
		Width = 1,
		/// <summary>
		/// Resizes according to the Width of the content. The RadWindow repositions to distribute the size change evenly on both sides.
		/// </summary>
		/// <value>Numeric value: 2</value>
		// Token: 0x04003796 RID: 14230
		WidthProportional = 2,
		/// <summary>
		/// Resizes according to the height of the content. The top left corner stays in place.
		/// </summary>
		/// <value>Numeric value: 4</value>
		// Token: 0x04003797 RID: 14231
		Height = 4,
		/// <summary>
		/// Resizes according to the height of the content. The RadWindow repositions to distribute the size change evenly on both sides.
		/// </summary>
		/// <value>Numeric value: 8</value>
		// Token: 0x04003798 RID: 14232
		HeightProportional = 8,
		/// <summary>
		/// Resizes according to both the width and height of the content. Distributes the size change evenly in all directions. Equivalent to WidthProportional plus HeightProportional.
		/// </summary>
		/// <value>(WidthProportional | HeightProportional)</value>
		// Token: 0x04003799 RID: 14233
		Default = 10
	}
}
