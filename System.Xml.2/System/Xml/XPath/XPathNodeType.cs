using System;

namespace System.Xml.XPath
{
	/// <summary>Defines the XPath node types that can be returned from the <see cref="T:System.Xml.XPath.XPathNavigator" /> class.</summary>
	// Token: 0x020002F0 RID: 752
	public enum XPathNodeType
	{
		/// <summary>The root node of the XML document or node tree.</summary>
		// Token: 0x0400137C RID: 4988
		Root,
		/// <summary>An element, such as &lt;element&gt;.</summary>
		// Token: 0x0400137D RID: 4989
		Element,
		/// <summary>An attribute, such as id='123'.</summary>
		// Token: 0x0400137E RID: 4990
		Attribute,
		/// <summary>A namespace, such as xmlns="namespace".</summary>
		// Token: 0x0400137F RID: 4991
		Namespace,
		/// <summary>The text content of a node. Equivalent to the Document Object Model (DOM) Text and CDATA node types. Contains at least one character.</summary>
		// Token: 0x04001380 RID: 4992
		Text,
		/// <summary>A node with white space characters and xml:space set to preserve.</summary>
		// Token: 0x04001381 RID: 4993
		SignificantWhitespace,
		/// <summary>A node with only white space characters and no significant white space. White space characters are #x20, #x9, #xD, or #xA.</summary>
		// Token: 0x04001382 RID: 4994
		Whitespace,
		/// <summary>A processing instruction, such as &lt;?pi test?&gt;. This does not include XML declarations, which are not visible to the <see cref="T:System.Xml.XPath.XPathNavigator" /> class. </summary>
		// Token: 0x04001383 RID: 4995
		ProcessingInstruction,
		/// <summary>A comment, such as &lt;!-- my comment --&gt;</summary>
		// Token: 0x04001384 RID: 4996
		Comment,
		/// <summary>Any of the <see cref="T:System.Xml.XPath.XPathNodeType" /> node types.</summary>
		// Token: 0x04001385 RID: 4997
		All
	}
}
