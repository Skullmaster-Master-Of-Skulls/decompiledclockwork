using System;

namespace Telerik.Web.UI.Dictionaries
{
	/// <summary>
	/// A custom interface that defines the access to the custom dictionary.  
	/// It can be used to replace the custom dictionary storage mechanism and store the words in a database or on a remote computer.
	/// </summary>
	// Token: 0x020011D0 RID: 4560
	public interface ICustomDictionarySource
	{
		/// <summary>
		/// The directory that contains the custom dictionary file.
		/// Necessary only for file based storage -- it is set to the physical directory corresponding to RadSpell's DictPath property setting.
		/// </summary>
		// Token: 0x17003CE1 RID: 15585
		// (get) Token: 0x0600BC7F RID: 48255
		// (set) Token: 0x0600BC80 RID: 48256
		string DictionaryPath { get; set; }

		/// <summary>
		/// The language for the custom dictionary.  It is usually a culture name like en-US or de-DE.
		/// </summary>
		// Token: 0x17003CE2 RID: 15586
		// (get) Token: 0x0600BC81 RID: 48257
		// (set) Token: 0x0600BC82 RID: 48258
		string Language { get; set; }

		/// <summary>
		/// A custom appendix string that can be used to distinguish different custom dictionaries.  It is passed the CustomAppendix of the RadSpell object.  This way one can create different dictionaries for John and Mary.
		/// </summary>
		// Token: 0x17003CE3 RID: 15587
		// (get) Token: 0x0600BC83 RID: 48259
		// (set) Token: 0x0600BC84 RID: 48260
		string CustomAppendix { get; set; }

		/// <summary>
		/// Reads a word from the storage.  It should return null if no more words are present.
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600BC85 RID: 48261
		string ReadWord();

		/// <summary>
		/// Adds a new custom word.
		/// </summary>
		/// <param name="word">the new word</param>
		// Token: 0x0600BC86 RID: 48262
		void AddWord(string word);
	}
}
