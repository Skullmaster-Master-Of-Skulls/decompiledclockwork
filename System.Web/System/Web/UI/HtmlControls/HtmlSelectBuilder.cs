using System;
using System.Collections;
using System.Web.UI.WebControls;
using System.Web.Util;

namespace System.Web.UI.HtmlControls
{
	/// <summary>Interacts with the parser to build an <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control.</summary>
	// Token: 0x02000358 RID: 856
	public class HtmlSelectBuilder : ControlBuilder
	{
		/// <summary>Obtains the <see cref="T:System.Type" /> for the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control's child controls.</summary>
		/// <param name="tagName">The tag name of the child control. </param>
		/// <param name="attribs">An array of attributes contained in the child control. </param>
		/// <returns>The <see cref="T:System.Type" /> of the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control's specified child control.</returns>
		// Token: 0x0600275B RID: 10075 RVA: 0x0007FD8C File Offset: 0x0007DF8C
		public override Type GetChildControlType(string tagName, IDictionary attribs)
		{
			if (StringUtil.EqualsIgnoreCase(tagName, "option"))
			{
				return typeof(ListItem);
			}
			return null;
		}

		/// <summary>Determines whether the white space literals in an <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control are to be processed or ignored.</summary>
		/// <returns>This method always returns <see langword="false" />, indicating that white space in the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control is ignored.</returns>
		// Token: 0x0600275C RID: 10076 RVA: 0x00007722 File Offset: 0x00005922
		public override bool AllowWhitespaceLiterals()
		{
			return false;
		}
	}
}
