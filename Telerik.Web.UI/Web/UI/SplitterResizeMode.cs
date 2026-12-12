using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Specifies resize mode options for the RadSplitter object
	/// </summary>
	// Token: 0x02000FC6 RID: 4038
	public enum SplitterResizeMode
	{
		/// <summary>
		/// On resize of a pane the adjacent pane is resized also
		/// </summary>
		/// <value>1</value>
		// Token: 0x04002C23 RID: 11299
		AdjacentPane = 1,
		/// <summary>
		/// On resize of a pane the other panes are resize proportionaly
		/// </summary>
		/// <value>2</value>
		// Token: 0x04002C24 RID: 11300
		Proportional,
		/// <summary>
		/// On resize of a pane the end pane in the splitter is resized also
		/// </summary>
		/// <value>3</value>
		// Token: 0x04002C25 RID: 11301
		EndPane
	}
}
