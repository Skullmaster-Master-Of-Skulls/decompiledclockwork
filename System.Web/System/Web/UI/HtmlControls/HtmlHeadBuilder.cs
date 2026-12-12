using System;
using System.Collections;

namespace System.Web.UI.HtmlControls
{
	/// <summary>Interacts with the parser to build an <see cref="T:System.Web.UI.HtmlControls.HtmlHead" /> control.</summary>
	// Token: 0x02000347 RID: 839
	public class HtmlHeadBuilder : ControlBuilder
	{
		/// <summary>Obtains the <see cref="T:System.Type" /> for the <see cref="T:System.Web.UI.HtmlControls.HtmlHead" /> control's child controls. </summary>
		/// <param name="tagName">The tag name of the child control.</param>
		/// <param name="attribs">An array of attributes contained in the child control.</param>
		/// <returns>The <see cref="T:System.Type" /> of the specified control's child control.</returns>
		// Token: 0x060026A0 RID: 9888 RVA: 0x0007E72C File Offset: 0x0007C92C
		public override Type GetChildControlType(string tagName, IDictionary attribs)
		{
			if (string.Equals(tagName, "title", StringComparison.OrdinalIgnoreCase))
			{
				return typeof(HtmlTitle);
			}
			if (string.Equals(tagName, "link", StringComparison.OrdinalIgnoreCase))
			{
				return typeof(HtmlLink);
			}
			if (string.Equals(tagName, "meta", StringComparison.OrdinalIgnoreCase))
			{
				return typeof(HtmlMeta);
			}
			return null;
		}

		/// <summary>Determines whether the literal white space characters in the control must be processed or ignored.</summary>
		/// <returns>
		///     <see langword="false" /> in all cases.</returns>
		// Token: 0x060026A1 RID: 9889 RVA: 0x00007722 File Offset: 0x00005922
		public override bool AllowWhitespaceLiterals()
		{
			return false;
		}
	}
}
