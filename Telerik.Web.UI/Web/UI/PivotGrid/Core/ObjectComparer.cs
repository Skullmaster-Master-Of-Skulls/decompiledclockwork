using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Telerik.Web.UI.PivotGrid.Core
{
	/// <summary>
	/// Exposes a method that compares two objects.
	/// </summary>
	// Token: 0x02000CBD RID: 3261
	[DataContract]
	public abstract class ObjectComparer : SettingsNode, IComparer
	{
		/// <summary>
		/// Compares two objects and returns a value indicating whether one is less than, equal to, or greater than the other.
		/// </summary>
		/// <param name="x">The first object to compare.</param>
		/// <param name="y">The second object to compare.</param>
		/// <returns>
		/// A signed integer that indicates the relative values of x and y, as shown
		/// in the following table.Value Meaning Less than zero x is less than y. Zero
		/// x equals y. Greater than zero x is greater than y.
		/// </returns>
		// Token: 0x060079E8 RID: 31208
		public abstract int Compare(object x, object y);
	}
}
