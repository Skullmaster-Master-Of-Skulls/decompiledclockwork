using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// This enum specifies if the RecurrenceState is NotRecurring, Master, Occurrence or Exception.
	/// </summary>
	// Token: 0x02001A23 RID: 6691
	public enum RecurrenceState
	{
		/// <summary>
		/// RecurrenceState is set to NotRecurring.
		///             </summary>
		///             <value> NotRecurring = 0</value>
		// Token: 0x0400492E RID: 18734
		NotRecurring,
		/// <summary>
		/// RecurrenceState is set to Master.
		///             </summary>
		///             <value> Master = 1</value>
		// Token: 0x0400492F RID: 18735
		Master,
		/// <summary>
		/// RecurrenceState is set to Occurrence.
		///             </summary>
		///             <value> Occurrence = 2</value>
		// Token: 0x04004930 RID: 18736
		Occurrence,
		/// <summary>
		/// RecurrenceState is set to Exception.
		///             </summary>
		///             <value> Exception = 3</value>
		// Token: 0x04004931 RID: 18737
		Exception
	}
}
