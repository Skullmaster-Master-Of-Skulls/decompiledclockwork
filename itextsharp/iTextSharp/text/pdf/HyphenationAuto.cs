using System;
using iTextSharp.text.pdf.hyphenation;

namespace iTextSharp.text.pdf
{
	/// Hyphenates words automatically accordingly to the language and country.
	///  The hyphenator engine was taken from FOP and uses the TEX patterns. If a language
	///  is not provided and a TEX pattern for it exists, it can be easily adapted.
	///
	///  @author Paulo Soares (psoares@consiste.pt)
	// Token: 0x02000286 RID: 646
	public class HyphenationAuto : IHyphenationEvent
	{
		/// Creates a new hyphenation instance usable in <CODE>Chunk</CODE>.
		/// @param lang the language ("en" for english, for example)
		/// @param country the country ("GB" for Great-Britain or "none" for no country, for example)
		/// @param leftMin the minimun number of letters before the hyphen
		/// @param rightMin the minimun number of letters after the hyphen
		// Token: 0x0600185F RID: 6239 RVA: 0x0008D37C File Offset: 0x0008C37C
		public HyphenationAuto(string lang, string country, int leftMin, int rightMin)
		{
			this.hyphenator = new Hyphenator(lang, country, leftMin, rightMin);
		}

		/// Gets the hyphen symbol.
		/// @return the hyphen symbol
		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06001860 RID: 6240 RVA: 0x0008D394 File Offset: 0x0008C394
		public string HyphenSymbol
		{
			get
			{
				return "-";
			}
		}

		/// Hyphenates a word and returns the first part of it. To get
		/// the second part of the hyphenated word call <CODE>getHyphenatedWordPost()</CODE>.
		/// @param word the word to hyphenate
		/// @param font the font used by this word
		/// @param fontSize the font size used by this word
		/// @param remainingWidth the width available to fit this word in
		/// @return the first part of the hyphenated word including
		/// the hyphen symbol, if any
		// Token: 0x06001861 RID: 6241 RVA: 0x0008D39C File Offset: 0x0008C39C
		public string GetHyphenatedWordPre(string word, BaseFont font, float fontSize, float remainingWidth)
		{
			this.post = word;
			string hyphenSymbol = this.HyphenSymbol;
			float widthPoint = font.GetWidthPoint(hyphenSymbol, fontSize);
			if (widthPoint > remainingWidth)
			{
				return "";
			}
			Hyphenation hyphenation = this.hyphenator.Hyphenate(word);
			if (hyphenation == null)
			{
				return "";
			}
			int length = hyphenation.Length;
			int num = 0;
			while (num < length && font.GetWidthPoint(hyphenation.GetPreHyphenText(num), fontSize) + widthPoint <= remainingWidth)
			{
				num++;
			}
			num--;
			if (num < 0)
			{
				return "";
			}
			this.post = hyphenation.GetPostHyphenText(num);
			return hyphenation.GetPreHyphenText(num) + hyphenSymbol;
		}

		/// Gets the second part of the hyphenated word. Must be called
		/// after <CODE>getHyphenatedWordPre()</CODE>.
		/// @return the second part of the hyphenated word
		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06001862 RID: 6242 RVA: 0x0008D43A File Offset: 0x0008C43A
		public string HyphenatedWordPost
		{
			get
			{
				return this.post;
			}
		}

		/// The hyphenator engine.
		// Token: 0x04001062 RID: 4194
		protected Hyphenator hyphenator;

		/// The second part of the hyphenated word.
		// Token: 0x04001063 RID: 4195
		protected string post;
	}
}
