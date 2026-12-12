using System;

namespace Telerik.Web.UI
{
	// Token: 0x02000F45 RID: 3909
	public enum RibbonBarImageRenderingMode
	{
		/// <summary>
		/// The default value - If only ImageUrl (and not ImageUrlLarge) is set to one RibbonBarClickableItem, then Auto equals to Clip mode, if both or only ImageUrlLarge is set -&gt; it equals Dual mode
		/// </summary>
		// Token: 0x04002AAA RID: 10922
		Auto,
		/// <summary>
		/// RibbonBarClickableItem's small and large images (ImageUrl and ImageUrlLarge) are in two separate image files (they are not part of a sprite)
		/// </summary>
		// Token: 0x04002AAB RID: 10923
		Dual,
		/// <summary>
		/// RibbonBarClickableItem's small and large images are sharing one sprite image (clip) which is assigned to their ImageUrl property
		/// </summary>
		// Token: 0x04002AAC RID: 10924
		Clip
	}
}
