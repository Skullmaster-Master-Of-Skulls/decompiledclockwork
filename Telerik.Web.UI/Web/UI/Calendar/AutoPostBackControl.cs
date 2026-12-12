using System;

namespace Telerik.Web.UI.Calendar
{
	/// <summary>
	/// Summary description for AutoPostBackControl.
	/// </summary>
	// Token: 0x02000FEE RID: 4078
	public enum AutoPostBackControl
	{
		/// <summary>
		/// Without AutoPostBack 
		/// </summary>
		/// <value>0</value>
		// Token: 0x04002C9D RID: 11421
		None,
		/// <summary>
		/// Automatically postback to the server after the Date or Time is modified.
		/// </summary>
		/// <value>1</value>
		// Token: 0x04002C9E RID: 11422
		Both,
		/// <summary>
		/// Automatically postback to the server after the Time is modified.
		/// </summary>
		/// <value>2</value>
		// Token: 0x04002C9F RID: 11423
		TimeView,
		/// <summary>
		/// Automatically postback to the server after the Date is modified.
		/// </summary>
		/// <value>3</value>
		// Token: 0x04002CA0 RID: 11424
		Calendar
	}
}
