using System;
using System.Collections.Generic;

namespace iTextSharp.text.xml.simpleparser
{
	/// The handler for the events fired by <CODE>SimpleXMLParser</CODE>.
	/// @author Paulo Soares (psoares@consiste.pt)
	// Token: 0x0200021C RID: 540
	public interface ISimpleXMLDocHandler
	{
		// Token: 0x06001505 RID: 5381
		void StartElement(string tag, Dictionary<string, string> h);

		/// Called when an end tag is found.
		/// @param tag the tag name
		// Token: 0x06001506 RID: 5382
		void EndElement(string tag);

		/// Called when the document starts to be parsed.
		// Token: 0x06001507 RID: 5383
		void StartDocument();

		/// Called after the document is parsed.
		// Token: 0x06001508 RID: 5384
		void EndDocument();

		/// Called when a text element is found.
		/// @param str the text element, probably a fragment.
		// Token: 0x06001509 RID: 5385
		void Text(string str);
	}
}
