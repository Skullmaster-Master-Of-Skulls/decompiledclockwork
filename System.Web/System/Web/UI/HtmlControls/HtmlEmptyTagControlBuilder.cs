using System;

namespace System.Web.UI.HtmlControls
{
	/// <summary>Interacts with the page parser to build HTML server controls that do not have a body or closing tag. This class cannot be inherited.</summary>
	// Token: 0x02000345 RID: 837
	public sealed class HtmlEmptyTagControlBuilder : ControlBuilder
	{
		/// <summary>Indicates that the controls built with the <see cref="T:System.Web.UI.HtmlControls.HtmlEmptyTagControlBuilder" /> control do not have closing tags.</summary>
		/// <returns>
		///     <see langword="false" /> in all cases.</returns>
		// Token: 0x0600269A RID: 9882 RVA: 0x00007722 File Offset: 0x00005922
		public override bool HasBody()
		{
			return false;
		}
	}
}
