using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// The spellcheck provider enumeration.
	/// </summary>
	// Token: 0x020011E9 RID: 4585
	public enum SpellCheckProvider
	{
		/// <summary>
		/// The default provider.  The same as PhoneticProvider
		/// </summary>
		// Token: 0x040031D3 RID: 12755
		[Obsolete("This value is obsolete. Please, use PhoneticProvider instead.", false)]
		TelerikProvider,
		/// <summary>
		/// This provider uses the edit distance algorithm. It will work for non-western
		/// languages.
		/// </summary>
		// Token: 0x040031D4 RID: 12756
		EditDistanceProvider,
		/// <summary>
		/// This provider uses phonetic codes to provide "sounds like" word suggestions.  Really effective for English, and less so for other languages.
		/// </summary>
		// Token: 0x040031D5 RID: 12757
		PhoneticProvider,
		/// <summary>
		/// This provider automates Microsoft Word via its COM Interop interface.
		/// </summary>
		// Token: 0x040031D6 RID: 12758
		MicrosoftWordProvider
	}
}
