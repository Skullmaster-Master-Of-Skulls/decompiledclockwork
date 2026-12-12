using System;

namespace HtmlAgilityPack
{
	/// <summary>
	/// Represents the type of a node.
	/// </summary>
	// Token: 0x02000011 RID: 17
	public enum HtmlNodeType
	{
		/// <summary>
		/// The root of a document.
		/// </summary>
		// Token: 0x04000077 RID: 119
		Document,
		/// <summary>
		/// An HTML element.
		/// </summary>
		// Token: 0x04000078 RID: 120
		Element,
		/// <summary>
		/// An HTML comment.
		/// </summary>
		// Token: 0x04000079 RID: 121
		Comment,
		/// <summary>
		/// A text node is always the child of an element or a document node.
		/// </summary>
		// Token: 0x0400007A RID: 122
		Text
	}
}
