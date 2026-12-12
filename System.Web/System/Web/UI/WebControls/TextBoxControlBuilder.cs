using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Interacts with the parser to build a <see cref="T:System.Web.UI.WebControls.TextBox" /> control.</summary>
	// Token: 0x020004F5 RID: 1269
	public class TextBoxControlBuilder : ControlBuilder
	{
		/// <summary>Specifies whether white-space literals are allowed.</summary>
		/// <returns>
		///     <see langword="false" /> in all cases.</returns>
		// Token: 0x06003F2B RID: 16171 RVA: 0x00007722 File Offset: 0x00005922
		public override bool AllowWhitespaceLiterals()
		{
			return false;
		}

		/// <summary>Determines whether the literal string of the <see cref="T:System.Web.UI.WebControls.TextBox" /> control must be HTML decoded.</summary>
		/// <returns>
		///     <see langword="true" /> in all cases.</returns>
		// Token: 0x06003F2C RID: 16172 RVA: 0x000097B7 File Offset: 0x000079B7
		public override bool HtmlDecodeLiterals()
		{
			return true;
		}
	}
}
