using System;

namespace Telerik.Web.UI.PivotGrid.Core.Filtering
{
	/// <summary>
	/// A list of all possible filtering conditions used in <see cref="T:Telerik.Web.UI.PivotGrid.Core.Filtering.TextComparison" />.
	/// </summary>
	// Token: 0x02000CC0 RID: 3264
	public enum TextComparison
	{
		/// <summary>
		/// <see cref="T:Telerik.Web.UI.PivotGrid.Core.Filtering.TextComparison" /> that checks if a string begins with a specific pattern.
		/// </summary>
		// Token: 0x0400216B RID: 8555
		BeginsWith,
		/// <summary>
		/// <see cref="T:Telerik.Web.UI.PivotGrid.Core.Filtering.TextComparison" /> that checks if a string does not begin with a specific pattern.
		/// </summary>
		// Token: 0x0400216C RID: 8556
		DoesNotBeginWith,
		/// <summary>
		/// <see cref="T:Telerik.Web.UI.PivotGrid.Core.Filtering.TextComparison" /> that checks if a string ends with a specific pattern.
		/// </summary>
		// Token: 0x0400216D RID: 8557
		EndsWith,
		/// <summary>
		/// <see cref="T:Telerik.Web.UI.PivotGrid.Core.Filtering.TextComparison" /> that checks if a string does not end with a specific pattern.
		/// </summary>
		// Token: 0x0400216E RID: 8558
		DoesNotEndWith,
		/// <summary>
		/// <see cref="T:Telerik.Web.UI.PivotGrid.Core.Filtering.TextComparison" /> that checks if a string contains a specific pattern.
		/// </summary>
		// Token: 0x0400216F RID: 8559
		Contains,
		/// <summary>
		/// <see cref="T:Telerik.Web.UI.PivotGrid.Core.Filtering.TextComparison" /> that checks if a string does not contain a specific pattern.
		/// </summary>
		// Token: 0x04002170 RID: 8560
		DoesNotContain
	}
}
