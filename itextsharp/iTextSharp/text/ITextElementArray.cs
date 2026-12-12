using System;

namespace iTextSharp.text
{
	/// <summary>
	/// Interface for a text element to which other objects can be added.
	/// </summary>
	/// <seealso cref="T:iTextSharp.text.Phrase" />
	/// <seealso cref="T:iTextSharp.text.Paragraph" />
	/// <seealso cref="T:iTextSharp.text.Section" />
	/// <seealso cref="T:iTextSharp.text.ListItem" />
	/// <seealso cref="T:iTextSharp.text.Chapter" />
	/// <seealso cref="T:iTextSharp.text.Anchor" />
	/// <seealso cref="T:iTextSharp.text.Cell" />
	// Token: 0x02000063 RID: 99
	public interface ITextElementArray : IElement
	{
		// Token: 0x06000314 RID: 788
		bool Add(IElement o);
	}
}
