using System;
using System.Collections.Generic;

namespace iTextSharp.text.pdf.hyphenation
{
	// Token: 0x020000E4 RID: 228
	public interface IPatternConsumer
	{
		/// Add a character class.
		/// A character class defines characters that are considered
		/// equivalent for the purpose of hyphenation (e.g. "aA"). It
		/// usually means to ignore case.
		/// @param chargroup character group
		// Token: 0x0600085D RID: 2141
		void AddClass(string chargroup);

		// Token: 0x0600085E RID: 2142
		void AddException(string word, List<object> hyphenatedword);

		/// Add hyphenation patterns.
		/// @param pattern the pattern
		/// @param values interletter values expressed as a string of
		/// digit characters.
		// Token: 0x0600085F RID: 2143
		void AddPattern(string pattern, string values);
	}
}
