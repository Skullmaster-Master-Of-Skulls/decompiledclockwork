using System;

namespace Telerik.Web.UI.Gantt
{
	// Token: 0x020004A2 RID: 1186
	public enum DependencyType
	{
		/// <summary>
		/// The task cannot end before its predecessor task ends, although it may end later.
		/// </summary>
		// Token: 0x04000AD4 RID: 2772
		FinishFinish,
		/// <summary>
		/// The task cannot start before its predecessor task ends, although it may start later.
		/// </summary>
		// Token: 0x04000AD5 RID: 2773
		FinishStart,
		/// <summary>
		/// The task cannot end before its predecessor task starts, although it may end later.
		/// </summary>
		// Token: 0x04000AD6 RID: 2774
		StartFinish,
		/// <summary>
		/// The task cannot start until the predecessor tasks starts, although it may start later.
		/// </summary>
		// Token: 0x04000AD7 RID: 2775
		StartStart
	}
}
