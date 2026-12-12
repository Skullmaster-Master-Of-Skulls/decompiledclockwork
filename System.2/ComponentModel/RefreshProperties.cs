using System;

namespace System.ComponentModel
{
	/// <summary>Defines identifiers that indicate the type of a refresh of the Properties window.</summary>
	// Token: 0x020005C1 RID: 1473
	public enum RefreshProperties
	{
		/// <summary>No refresh is necessary.</summary>
		// Token: 0x04002ABC RID: 10940
		None,
		/// <summary>The properties should be requeried and the view should be refreshed.</summary>
		// Token: 0x04002ABD RID: 10941
		All,
		/// <summary>The view should be refreshed.</summary>
		// Token: 0x04002ABE RID: 10942
		Repaint
	}
}
