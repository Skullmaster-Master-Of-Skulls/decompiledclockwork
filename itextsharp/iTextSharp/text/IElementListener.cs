using System;

namespace iTextSharp.text
{
	/// <summary>
	/// A class that implements ElementListener will perform some
	/// actions when an Element is added.
	/// </summary>
	// Token: 0x020000D0 RID: 208
	public interface IElementListener
	{
		/// <summary>
		/// Signals that an Element was added to the Document.
		/// </summary>
		/// <param name="element">Element added</param>
		/// <returns>true if the element was added, false if not.</returns>
		// Token: 0x06000737 RID: 1847
		bool Add(IElement element);
	}
}
