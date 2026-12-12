using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Telerik.Web.UI.PivotGrid.Core.Fields
{
	/// <summary>
	/// A <see cref="T:Telerik.Web.UI.PivotGrid.Core.Fields.IPivotFieldInfo" />s provider.
	/// </summary>
	// Token: 0x02000CAB RID: 3243
	public interface IFieldInfoExtractor
	{
		/// <summary>
		/// Gets the <see cref="T:Telerik.Web.UI.PivotGrid.Core.Fields.IPivotFieldInfo" />s.
		/// </summary>
		/// <returns>The <see cref="T:Telerik.Web.UI.PivotGrid.Core.Fields.IPivotFieldInfo" />s.</returns>
		// Token: 0x06007987 RID: 31111
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "Design choice.")]
		IEnumerable<IPivotFieldInfo> GetDescriptions();
	}
}
