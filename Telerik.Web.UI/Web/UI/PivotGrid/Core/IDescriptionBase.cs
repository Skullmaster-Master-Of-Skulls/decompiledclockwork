using System;
using System.Diagnostics.CodeAnalysis;

namespace Telerik.Web.UI.PivotGrid.Core
{
	/// <summary>
	/// Base interface for describing FilterDescription, GroupDescription and AggregateDescription.
	/// </summary>
	// Token: 0x0200067D RID: 1661
	public interface IDescriptionBase : INamed
	{
		/// <summary>
		/// Returns the member name for this description.
		/// </summary>
		// Token: 0x06003CA1 RID: 15521
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "Design choice")]
		string GetUniqueName();

		/// <summary>
		/// Creates a clone of this instance.
		/// </summary>
		// Token: 0x06003CA2 RID: 15522
		IDescriptionBase Clone();
	}
}
