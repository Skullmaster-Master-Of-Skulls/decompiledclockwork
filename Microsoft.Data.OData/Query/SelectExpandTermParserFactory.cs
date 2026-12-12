using System;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Build an ISelectExpandTermParser based on settings.
	/// </summary>
	// Token: 0x0200005E RID: 94
	internal static class SelectExpandTermParserFactory
	{
		/// <summary>
		/// Build a new ISelectExpandTermParser, either with expand options or without, based on the global settings.
		/// </summary>
		/// <param name="clauseToParse">the select or expand text to parse</param>
		/// <param name="settings">pointer to the top level object</param>
		/// <returns>A new ISelectExpandTermParser</returns>
		// Token: 0x06000265 RID: 613 RVA: 0x00009B9A File Offset: 0x00007D9A
		public static ISelectExpandTermParser Create(string clauseToParse, ODataUriParserSettings settings)
		{
			if (settings.SupportExpandOptions)
			{
				return new ExpandOptionSelectExpandTermParser(clauseToParse, settings.SelectExpandLimit);
			}
			return new NonOptionSelectExpandTermParser(clauseToParse, settings.SelectExpandLimit);
		}

		/// <summary>
		/// Build a new ISelectExpandTermParser with default settings
		/// </summary>
		/// <param name="clauseToParse">the clause to parse</param>
		/// <returns>A NonOptionSelectExpandTermParser</returns>
		// Token: 0x06000266 RID: 614 RVA: 0x00009BBD File Offset: 0x00007DBD
		public static ISelectExpandTermParser Create(string clauseToParse)
		{
			return new NonOptionSelectExpandTermParser(clauseToParse, 800);
		}
	}
}
