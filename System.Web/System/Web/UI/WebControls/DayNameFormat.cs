using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Specifies the display format for the days of the week on a <see cref="T:System.Web.UI.WebControls.Calendar" /> control.</summary>
	// Token: 0x020003D2 RID: 978
	public enum DayNameFormat
	{
		/// <summary>The days of the week displayed in full format. For example, Monday.</summary>
		// Token: 0x04002027 RID: 8231
		Full,
		/// <summary>The days of the week displayed in abbreviated format. For example, Mon represents Monday.</summary>
		// Token: 0x04002028 RID: 8232
		Short,
		/// <summary>The days of the week displayed with just the first letter. For example, M represents Monday.</summary>
		// Token: 0x04002029 RID: 8233
		FirstLetter,
		/// <summary>The days of the week displayed with just the first two letters. For example, Mo represents Monday.</summary>
		// Token: 0x0400202A RID: 8234
		FirstTwoLetters,
		/// <summary>The days of the week displayed in the shortest abbreviation format possible for the current culture.</summary>
		// Token: 0x0400202B RID: 8235
		Shortest
	}
}
