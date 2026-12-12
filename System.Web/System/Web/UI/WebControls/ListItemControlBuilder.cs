using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Interacts with the parser to build a <see cref="T:System.Web.UI.WebControls.ListItem" /> control.</summary>
	// Token: 0x02000454 RID: 1108
	public class ListItemControlBuilder : ControlBuilder
	{
		/// <summary>Determines whether white spaces in the text associated with the <see cref="T:System.Web.UI.WebControls.ListItem" /> are represented by <see cref="T:System.Web.UI.LiteralControl" /> objects.</summary>
		/// <returns>
		///     <see langword="false" /> for all cases.</returns>
		// Token: 0x060035A0 RID: 13728 RVA: 0x00007722 File Offset: 0x00005922
		public override bool AllowWhitespaceLiterals()
		{
			return false;
		}

		/// <summary>Determines whether HTML entities in the text associated with the <see cref="T:System.Web.UI.WebControls.ListItem" /> are converted to their equivalent characters when the text is parsed.</summary>
		/// <returns>
		///     <see langword="true" /> for all cases.</returns>
		// Token: 0x060035A1 RID: 13729 RVA: 0x000097B7 File Offset: 0x000079B7
		public override bool HtmlDecodeLiterals()
		{
			return true;
		}
	}
}
