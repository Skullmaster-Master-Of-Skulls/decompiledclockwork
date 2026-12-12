using System;

namespace System.Web.Helpers
{
	/// <summary>Specifies flags that describe the methods that are provided for moving between the pages of a <see cref="T:System.Web.Helpers.WebGrid" /> instance.This enumeration has a <see cref="T:System.FlagsAttribute" /> attribute that allows a bitwise combination of its member values.</summary>
	// Token: 0x02000020 RID: 32
	[Flags]
	public enum WebGridPagerModes
	{
		/// <summary>Indicates that methods for moving to a nearby <see cref="F:System.Web.Helpers.WebGrid" /> page by using a page number are provided.</summary>
		// Token: 0x04000082 RID: 130
		Numeric = 1,
		/// <summary>Indicates that methods for moving to the next or previous <see cref="F:System.Web.Helpers.WebGrid" /> page are provided.</summary>
		// Token: 0x04000083 RID: 131
		NextPrevious = 2,
		/// <summary>Indicates that methods for moving directly to the first or last <see cref="F:System.Web.Helpers.WebGrid" /> page are provided.</summary>
		// Token: 0x04000084 RID: 132
		FirstLast = 4,
		/// <summary>Indicates that all methods for moving between <see cref="T:System.Web.Helpers.WebGrid" /> pages are provided.</summary>
		// Token: 0x04000085 RID: 133
		All = 7
	}
}
