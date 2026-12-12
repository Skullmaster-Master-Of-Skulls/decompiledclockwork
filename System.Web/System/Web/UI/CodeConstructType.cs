using System;

namespace System.Web.UI
{
	/// <summary>Specifies the code constructs that can be parsed in the <see cref="M:System.Web.UI.PageParserFilter.ProcessCodeConstruct(System.Web.UI.CodeConstructType,System.String)" /> method of the <see cref="T:System.Web.UI.PageParserFilter" /> class.</summary>
	// Token: 0x020002DB RID: 731
	public enum CodeConstructType
	{
		/// <summary>An expression in <see langword="&lt;% ..." /> <see langword="%&gt;" /> tags.</summary>
		// Token: 0x04001C1F RID: 7199
		CodeSnippet,
		/// <summary>An expression in <see langword="&lt;%# ... %&gt;" /> tags.</summary>
		// Token: 0x04001C20 RID: 7200
		ExpressionSnippet,
		/// <summary>An expression in <see langword="&lt;%= ... %&gt;" /> tags.</summary>
		// Token: 0x04001C21 RID: 7201
		DataBindingSnippet,
		/// <summary>An expression in a <see langword="script" /> element that contains the <see langword="runat=&quot;server&quot;" /> attribute.</summary>
		// Token: 0x04001C22 RID: 7202
		ScriptTag,
		/// <summary>An expression in <see langword="&lt;%: ... %&gt;" /> tags.</summary>
		// Token: 0x04001C23 RID: 7203
		EncodedExpressionSnippet
	}
}
