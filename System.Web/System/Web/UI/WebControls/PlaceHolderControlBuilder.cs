using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Interacts with the parser to build a <see cref="T:System.Web.UI.WebControls.PlaceHolder" /> control.</summary>
	// Token: 0x0200049F RID: 1183
	public class PlaceHolderControlBuilder : ControlBuilder
	{
		/// <summary>Specifies whether white-space literals are allowed.</summary>
		/// <returns>
		///     <see langword="false" /> in all cases.</returns>
		// Token: 0x06003B6C RID: 15212 RVA: 0x00007722 File Offset: 0x00005922
		public override bool AllowWhitespaceLiterals()
		{
			return false;
		}
	}
}
