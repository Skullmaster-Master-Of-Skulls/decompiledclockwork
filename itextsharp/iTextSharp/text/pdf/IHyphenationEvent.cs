using System;

namespace iTextSharp.text.pdf
{
	/// Called by <code>Chunk</code> to hyphenate a word.
	///
	///  @author Paulo Soares (psoares@consiste.pt)
	// Token: 0x02000285 RID: 645
	public interface IHyphenationEvent
	{
		/// Gets the hyphen symbol.
		/// @return the hyphen symbol
		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x0600185C RID: 6236
		string HyphenSymbol { get; }

		/// Hyphenates a word and returns the first part of it. To get
		/// the second part of the hyphenated word call <CODE>getHyphenatedWordPost()</CODE>.
		/// @param word the word to hyphenate
		/// @param font the font used by this word
		/// @param fontSize the font size used by this word
		/// @param remainingWidth the width available to fit this word in
		/// @return the first part of the hyphenated word including
		/// the hyphen symbol, if any
		// Token: 0x0600185D RID: 6237
		string GetHyphenatedWordPre(string word, BaseFont font, float fontSize, float remainingWidth);

		/// Gets the second part of the hyphenated word. Must be called
		/// after <CODE>getHyphenatedWordPre()</CODE>.
		/// @return the second part of the hyphenated word
		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x0600185E RID: 6238
		string HyphenatedWordPost { get; }
	}
}
