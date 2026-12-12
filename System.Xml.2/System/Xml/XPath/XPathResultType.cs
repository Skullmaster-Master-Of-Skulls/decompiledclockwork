using System;

namespace System.Xml.XPath
{
	/// <summary>Specifies the return type of the XPath expression.</summary>
	// Token: 0x020002E6 RID: 742
	public enum XPathResultType
	{
		/// <summary>A numeric value.</summary>
		// Token: 0x0400135A RID: 4954
		Number,
		/// <summary>A <see cref="T:System.String" /> value.</summary>
		// Token: 0x0400135B RID: 4955
		String,
		/// <summary>A <see cref="T:System.Boolean" /><see langword="true" /> or <see langword="false" /> value.</summary>
		// Token: 0x0400135C RID: 4956
		Boolean,
		/// <summary>A node collection.</summary>
		// Token: 0x0400135D RID: 4957
		NodeSet,
		/// <summary>A tree fragment.</summary>
		// Token: 0x0400135E RID: 4958
		Navigator = 1,
		/// <summary>Any of the XPath node types.</summary>
		// Token: 0x0400135F RID: 4959
		Any = 5,
		/// <summary>The expression does not evaluate to the correct XPath type.</summary>
		// Token: 0x04001360 RID: 4960
		Error
	}
}
