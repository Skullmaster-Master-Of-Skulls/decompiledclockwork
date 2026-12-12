using System;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Specifies the kind of border that surrounds a Web Parts control.</summary>
	// Token: 0x02000552 RID: 1362
	public enum PartChromeType
	{
		/// <summary>A border setting inherited from the part control's containing zone.</summary>
		// Token: 0x04002652 RID: 9810
		Default,
		/// <summary>A title bar and a border.</summary>
		// Token: 0x04002653 RID: 9811
		TitleAndBorder,
		/// <summary>No border and no title bar.</summary>
		// Token: 0x04002654 RID: 9812
		None,
		/// <summary>A title bar only, without a border.</summary>
		// Token: 0x04002655 RID: 9813
		TitleOnly,
		/// <summary>A border only, without a title bar.</summary>
		// Token: 0x04002656 RID: 9814
		BorderOnly
	}
}
