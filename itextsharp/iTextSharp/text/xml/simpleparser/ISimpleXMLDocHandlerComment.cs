using System;

namespace iTextSharp.text.xml.simpleparser
{
	/// The handler for the events fired by <CODE>SimpleXMLParser</CODE>.
	/// @author Paulo Soares (psoares@consiste.pt)
	// Token: 0x02000395 RID: 917
	public interface ISimpleXMLDocHandlerComment
	{
		/// Called when a comment is found.
		/// @param text the comment text
		// Token: 0x06001FD3 RID: 8147
		void Comment(string text);
	}
}
