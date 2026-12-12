using System;

namespace System.Xml
{
	/// <summary>Specifies the type of node.</summary>
	// Token: 0x02000093 RID: 147
	[__DynamicallyInvokable]
	public enum XmlNodeType
	{
		/// <summary>This is returned by the <see cref="T:System.Xml.XmlReader" /> if a <see langword="Read" /> method has not been called.</summary>
		// Token: 0x04000214 RID: 532
		[__DynamicallyInvokable]
		None,
		/// <summary>An element (for example, &lt;item&gt; ).</summary>
		// Token: 0x04000215 RID: 533
		[__DynamicallyInvokable]
		Element,
		/// <summary>An attribute (for example, id='123' ).</summary>
		// Token: 0x04000216 RID: 534
		[__DynamicallyInvokable]
		Attribute,
		/// <summary>The text content of a node.</summary>
		// Token: 0x04000217 RID: 535
		[__DynamicallyInvokable]
		Text,
		/// <summary>A CDATA section (for example, &lt;![CDATA[my escaped text]]&gt; ).</summary>
		// Token: 0x04000218 RID: 536
		[__DynamicallyInvokable]
		CDATA,
		/// <summary>A reference to an entity (for example, &amp;num; ).</summary>
		// Token: 0x04000219 RID: 537
		[__DynamicallyInvokable]
		EntityReference,
		/// <summary>An entity declaration (for example, &lt;!ENTITY...&gt; ).</summary>
		// Token: 0x0400021A RID: 538
		[__DynamicallyInvokable]
		Entity,
		/// <summary>A processing instruction (for example, &lt;?pi test?&gt; ).</summary>
		// Token: 0x0400021B RID: 539
		[__DynamicallyInvokable]
		ProcessingInstruction,
		/// <summary>A comment (for example, &lt;!-- my comment --&gt; ).</summary>
		// Token: 0x0400021C RID: 540
		[__DynamicallyInvokable]
		Comment,
		/// <summary>A document object that, as the root of the document tree, provides access to the entire XML document.</summary>
		// Token: 0x0400021D RID: 541
		[__DynamicallyInvokable]
		Document,
		/// <summary>The document type declaration, indicated by the following tag (for example, &lt;!DOCTYPE...&gt; ).</summary>
		// Token: 0x0400021E RID: 542
		[__DynamicallyInvokable]
		DocumentType,
		/// <summary>A document fragment.</summary>
		// Token: 0x0400021F RID: 543
		[__DynamicallyInvokable]
		DocumentFragment,
		/// <summary>A notation in the document type declaration (for example, &lt;!NOTATION...&gt; ).</summary>
		// Token: 0x04000220 RID: 544
		[__DynamicallyInvokable]
		Notation,
		/// <summary>White space between markup.</summary>
		// Token: 0x04000221 RID: 545
		[__DynamicallyInvokable]
		Whitespace,
		/// <summary>White space between markup in a mixed content model or white space within the xml:space="preserve" scope.</summary>
		// Token: 0x04000222 RID: 546
		[__DynamicallyInvokable]
		SignificantWhitespace,
		/// <summary>An end element tag (for example, &lt;/item&gt; ).</summary>
		// Token: 0x04000223 RID: 547
		[__DynamicallyInvokable]
		EndElement,
		/// <summary>Returned when <see langword="XmlReader" /> gets to the end of the entity replacement as a result of a call to <see cref="M:System.Xml.XmlReader.ResolveEntity" />.</summary>
		// Token: 0x04000224 RID: 548
		[__DynamicallyInvokable]
		EndEntity,
		/// <summary>The XML declaration (for example, &lt;?xml version='1.0'?&gt; ).</summary>
		// Token: 0x04000225 RID: 549
		[__DynamicallyInvokable]
		XmlDeclaration
	}
}
