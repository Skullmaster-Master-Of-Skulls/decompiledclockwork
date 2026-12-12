using System;

namespace Spire.Doc
{
	/// <summary>
	/// Specifies when line numbering is restarted. 
	/// </summary>
	// Token: 0x020000AD RID: 173
	public enum LineNumberingRestartMode
	{
		/// <summary>
		/// Line numbering restarts at the start of every page
		/// </summary>
		// Token: 0x04000A71 RID: 2673
		RestartPage,
		/// <summary>
		/// Line numbering restarts at the section start. 
		/// </summary>
		// Token: 0x04000A72 RID: 2674
		RestartSection,
		/// <summary>
		/// Line numbering continuous from the previous section. 
		/// </summary>
		// Token: 0x04000A73 RID: 2675
		Continuous,
		/// <summary>
		/// None.
		/// </summary>
		// Token: 0x04000A74 RID: 2676
		None = 255
	}
}
