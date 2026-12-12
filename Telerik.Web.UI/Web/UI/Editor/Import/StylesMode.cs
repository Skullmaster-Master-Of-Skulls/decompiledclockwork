using System;

namespace Telerik.Web.UI.Editor.Import
{
	/// <summary>
	/// Describes styles export mode.
	/// </summary>
	// Token: 0x020002B9 RID: 697
	public enum StylesMode
	{
		/// <summary> 
		/// Styles are exported to an external file. 
		/// </summary> 
		// Token: 0x04000679 RID: 1657
		External,
		/// <summary> 
		/// Styles are exported in 'style' element in the main file. 
		/// </summary> 
		// Token: 0x0400067A RID: 1658
		Embedded,
		/// <summary> 
		/// Styles are exported in 'style' attribute of the HTML elements. 
		/// </summary> 
		// Token: 0x0400067B RID: 1659
		Inline,
		/// <summary> 
		/// Styles are not exported. 
		/// </summary> 
		// Token: 0x0400067C RID: 1660
		None
	}
}
