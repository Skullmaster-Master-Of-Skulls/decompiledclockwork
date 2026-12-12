using System;

namespace System.Web.UI
{
	/// <summary>Determines how ASP.NET data source controls handle data conflicts when updating or deleting data.</summary>
	// Token: 0x0200025A RID: 602
	public enum ConflictOptions
	{
		/// <summary>A data source control overwrites all values in a data row with its own values for the row.</summary>
		// Token: 0x040018CE RID: 6350
		OverwriteChanges,
		/// <summary>A data source control uses the <paramref name="oldValues" /> collection of the <see langword="Update" /> and <see langword="Delete" /> methods to determine whether the data has been changed by another process.</summary>
		// Token: 0x040018CF RID: 6351
		CompareAllValues
	}
}
