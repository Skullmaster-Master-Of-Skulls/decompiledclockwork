using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Specifies the types of buttons to display for navigating between pages of content in a paginated control.</summary>
	// Token: 0x02000494 RID: 1172
	public enum PagerButtons
	{
		/// <summary>A set of pagination controls consisting of Previous and Next buttons.</summary>
		// Token: 0x040022EF RID: 8943
		NextPrevious,
		/// <summary>A set of pagination controls consisting of numbered link buttons to access pages directly.</summary>
		// Token: 0x040022F0 RID: 8944
		Numeric,
		/// <summary>A set of pagination controls consisting of Previous, Next, First, and Last buttons.</summary>
		// Token: 0x040022F1 RID: 8945
		NextPreviousFirstLast,
		/// <summary>A set of pagination controls consisting of numbered and First and Last link buttons.</summary>
		// Token: 0x040022F2 RID: 8946
		NumericFirstLast
	}
}
