using System;

namespace iTextSharp.text
{
	/// Interface implemented by Element objects that can potentially consume
	/// a lot of memory. Objects implementing the LargeElement interface can
	/// be added to a Document more than once. If you have invoked setCompleted(false),
	/// they will be added partially and the content that was added will be
	/// removed until you've invoked setCompleted(true);
	/// @since   iText 2.0.8
	// Token: 0x020000BE RID: 190
	public interface ILargeElement : IElement
	{
		/// If you invoke setCompleted(false), you indicate that the content
		/// of the object isn't complete yet; it can be added to the document
		/// partially, but more will follow. If you invoke setCompleted(true),
		/// you indicate that you won't add any more data to the object.
		/// @since   iText 2.0.8
		/// @param   complete    false if you'll be adding more data after
		///                      adding the object to the document.
		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060005EC RID: 1516
		// (set) Token: 0x060005ED RID: 1517
		bool ElementComplete { get; set; }

		/// Flushes the content that has been added.
		// Token: 0x060005EE RID: 1518
		void FlushContent();
	}
}
