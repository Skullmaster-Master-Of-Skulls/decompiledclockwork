using System;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Atom metadata description for a text construct (plain text, html or xhtml).
	/// </summary>
	// Token: 0x02000221 RID: 545
	public sealed class AtomTextConstruct : ODataAnnotatable
	{
		/// <summary>Gets or sets the kind of the text construct (plain text, html, xhtml).</summary>
		/// <returns>The kind of the text construct.</returns>
		// Token: 0x1700039A RID: 922
		// (get) Token: 0x060010F3 RID: 4339 RVA: 0x0003FC2E File Offset: 0x0003DE2E
		// (set) Token: 0x060010F4 RID: 4340 RVA: 0x0003FC36 File Offset: 0x0003DE36
		public AtomTextConstructKind Kind { get; set; }

		/// <summary>Gets or sets the text content.</summary>
		/// <returns>The text content.</returns>
		// Token: 0x1700039B RID: 923
		// (get) Token: 0x060010F5 RID: 4341 RVA: 0x0003FC3F File Offset: 0x0003DE3F
		// (set) Token: 0x060010F6 RID: 4342 RVA: 0x0003FC47 File Offset: 0x0003DE47
		public string Text { get; set; }

		/// <summary> Converts a string to an <see cref="T:Microsoft.Data.OData.Atom.AtomTextConstruct" /> instance. </summary>
		/// <returns>The <see cref="T:Microsoft.Data.OData.Atom.AtomTextConstruct" /> instance created for text.</returns>
		/// <param name="text">The <see cref="T:System.String" /> to convert to an <see cref="T:Microsoft.Data.OData.Atom.AtomTextConstruct" />.</param>
		// Token: 0x060010F7 RID: 4343 RVA: 0x0003FC50 File Offset: 0x0003DE50
		public static AtomTextConstruct ToTextConstruct(string text)
		{
			return new AtomTextConstruct
			{
				Text = text
			};
		}

		/// <summary>
		/// Implicit conversion from string to <see cref="T:Microsoft.Data.OData.Atom.AtomTextConstruct" />.
		/// </summary>
		/// <param name="text">The <see cref="T:System.String" /> to convert to an <see cref="T:Microsoft.Data.OData.Atom.AtomTextConstruct" />.</param>
		/// <returns>The <see cref="T:Microsoft.Data.OData.Atom.AtomTextConstruct" /> result.</returns>
		// Token: 0x060010F8 RID: 4344 RVA: 0x0003FC6B File Offset: 0x0003DE6B
		public static implicit operator AtomTextConstruct(string text)
		{
			return AtomTextConstruct.ToTextConstruct(text);
		}
	}
}
