using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Interacts with the parser to build a <see cref="T:System.Web.UI.WebControls.LinkButton" /> control.</summary>
	// Token: 0x02000450 RID: 1104
	public class LinkButtonControlBuilder : ControlBuilder
	{
		/// <summary>Specifies whether white space literals are allowed.</summary>
		/// <returns>
		///     <see langword="false" /> for all cases.</returns>
		// Token: 0x06003536 RID: 13622 RVA: 0x00007722 File Offset: 0x00005922
		public override bool AllowWhitespaceLiterals()
		{
			return false;
		}
	}
}
