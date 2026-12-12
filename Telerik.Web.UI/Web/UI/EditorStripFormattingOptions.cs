using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// 	<para>Provides enumerated values to be used to set format cleaning options on
	///     paste.</para>
	/// 	<para>This enumeration has a <strong>FlagsAttribute</strong> attribute that allows
	///     a bitwise combination of its member values.</para>
	/// </summary>
	// Token: 0x0200029A RID: 666
	[Flags]
	public enum EditorStripFormattingOptions
	{
		/// <summary>Doesn't strip anything on paste, asks a question when MS Word formatting detected.</summary>
		// Token: 0x04000649 RID: 1609
		None = 0,
		/// <summary>Doesn't strip anything on paste and does not ask a question.</summary>
		// Token: 0x0400064A RID: 1610
		NoneSupressCleanMessage = 1,
		/// <summary>Strips only MSWord related attributes and tags on paste.</summary>
		// Token: 0x0400064B RID: 1611
		MSWord = 2,
		/// <summary>Strips the MSWord related attributes and tags and font tags on paste.</summary>
		// Token: 0x0400064C RID: 1612
		MSWordNoFonts = 4,
		/// <summary>Strips MSWord related attributes and tags, font tags and font size attributes on paste.</summary>
		// Token: 0x0400064D RID: 1613
		MSWordRemoveAll = 8,
		/// <summary>Removes style attributes on paste.</summary>
		// Token: 0x0400064E RID: 1614
		Css = 16,
		/// <summary>Removes Font tags on paste.</summary>
		// Token: 0x0400064F RID: 1615
		Font = 32,
		/// <summary>Clears Span tags on paste.</summary>
		// Token: 0x04000650 RID: 1616
		Span = 64,
		/// <summary>Clears all tags except "br" and new lines (\n) on paste.</summary>
		// Token: 0x04000651 RID: 1617
		AllExceptNewLines = 128,
		/// <summary>Converts Word ordered/unordered lists to HTML tags.</summary>
		// Token: 0x04000652 RID: 1618
		ConvertWordLists = 256,
		/// <summary>Remove all HTML formatting on paste.</summary>
		// Token: 0x04000653 RID: 1619
		All = 512,
		/// <summary>Strips MSWord related attributes and tags, margin attributes on paste.</summary>
		// Token: 0x04000654 RID: 1620
		MSWordNoMargins = 1024
	}
}
