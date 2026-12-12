using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Interacts with the parser to build a <see cref="T:System.Web.UI.WebControls.HyperLink" /> control.</summary>
	// Token: 0x02000434 RID: 1076
	public class HyperLinkControlBuilder : ControlBuilder
	{
		/// <summary>Gets a value that indicates whether white spaces are allowed in literals for this control.</summary>
		/// <returns>Overloaded to always returns <see langword="false" /> to indicate that white spaces are not allowed.</returns>
		// Token: 0x06003423 RID: 13347 RVA: 0x00007722 File Offset: 0x00005922
		public override bool AllowWhitespaceLiterals()
		{
			return false;
		}
	}
}
