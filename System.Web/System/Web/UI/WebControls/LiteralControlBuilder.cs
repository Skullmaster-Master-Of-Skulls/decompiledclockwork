using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Interacts with the parser to build a <see cref="T:System.Web.UI.WebControls.Literal" /> control.</summary>
	// Token: 0x02000459 RID: 1113
	public class LiteralControlBuilder : ControlBuilder
	{
		/// <summary>Determines whether the control builder should process the white space literals that are represented by the <see cref="T:System.Web.UI.WebControls.Literal" /> control.</summary>
		/// <returns>
		///     <see langword="false" />.</returns>
		// Token: 0x060035EE RID: 13806 RVA: 0x00007722 File Offset: 0x00005922
		public override bool AllowWhitespaceLiterals()
		{
			return false;
		}

		/// <summary>Adds the specified literal content to a control. The <see cref="M:System.Web.UI.WebControls.LiteralControlBuilder.AppendLiteralString(System.String)" /> method is called by the ASP.NET page framework.</summary>
		/// <param name="s">The content to add to the control.</param>
		/// <exception cref="T:System.Web.HttpException">The string literal is not well formed. </exception>
		// Token: 0x060035EF RID: 13807 RVA: 0x000AE70F File Offset: 0x000AC90F
		public override void AppendLiteralString(string s)
		{
			if (Util.IsWhiteSpaceString(s))
			{
				base.AppendLiteralString(s);
				return;
			}
			base.PreprocessAttribute(string.Empty, "text", s, false, 0, 0);
		}

		/// <summary>Throws <see cref="T:System.Web.HttpException" />, because adding child control builders does not apply to the <see cref="T:System.Web.UI.WebControls.Literal" /> control.</summary>
		/// <param name="subBuilder">The <see cref="T:System.Web.UI.ControlBuilder" /> object to add the child control builders to. </param>
		/// <exception cref="T:System.Web.HttpException">An attempt is made to use this method. </exception>
		// Token: 0x060035F0 RID: 13808 RVA: 0x000AE735 File Offset: 0x000AC935
		public override void AppendSubBuilder(ControlBuilder subBuilder)
		{
			throw new HttpException(SR.GetString("Control_does_not_allow_children", new object[] { base.ControlType.ToString() }));
		}
	}
}
