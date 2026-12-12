using System;

namespace System.Web.UI
{
	/// <summary>Specifies the type of the code block.</summary>
	// Token: 0x02000255 RID: 597
	public enum CodeBlockType
	{
		/// <summary>Indicates that the block type is for code. A <see cref="F:System.Web.UI.CodeBlockType.Code" /> block type is contained inside the &lt;%   %&gt; characters.</summary>
		// Token: 0x040018C5 RID: 6341
		Code,
		/// <summary>Indicates that the block type is for data expressions. A <see cref="F:System.Web.UI.CodeBlockType.Expression" /> block type is contained inside the &lt;%=   %&gt; characters.</summary>
		// Token: 0x040018C6 RID: 6342
		Expression,
		/// <summary>Indicates that the block type is for data binding. A <see cref="F:System.Web.UI.CodeBlockType.DataBinding" /> block type is contained inside the &lt;%#   %&gt; characters.</summary>
		// Token: 0x040018C7 RID: 6343
		DataBinding,
		/// <summary>Indicates that the block type is for encoded expressions. A <see cref="F:System.Web.UI.CodeBlockType.EncodedExpression" /> block type is contained inside the &lt;%:   %&gt; characters.</summary>
		// Token: 0x040018C8 RID: 6344
		EncodedExpression
	}
}
