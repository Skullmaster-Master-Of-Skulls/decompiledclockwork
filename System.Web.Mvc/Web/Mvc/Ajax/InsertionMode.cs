using System;

namespace System.Web.Mvc.Ajax
{
	/// <summary>Enumerates the AJAX script insertion modes.</summary>
	// Token: 0x020001C5 RID: 453
	public enum InsertionMode
	{
		/// <summary>Replace the element.</summary>
		// Token: 0x04000370 RID: 880
		Replace,
		/// <summary>Insert before the element.</summary>
		// Token: 0x04000371 RID: 881
		InsertBefore,
		/// <summary>Insert after the element.</summary>
		// Token: 0x04000372 RID: 882
		InsertAfter,
		/// <summary>Replace the entire element.</summary>
		// Token: 0x04000373 RID: 883
		ReplaceWith
	}
}
