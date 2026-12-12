using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the result of a call to an EWS method. Values in this enumeration have to
	/// be ordered from lowest to highest severity.
	/// </summary>
	// Token: 0x02000242 RID: 578
	public enum ServiceResult
	{
		/// <summary>
		/// The call was successful
		/// </summary>
		// Token: 0x040011C7 RID: 4551
		Success,
		/// <summary>
		/// The call triggered at least one warning
		/// </summary>
		// Token: 0x040011C8 RID: 4552
		Warning,
		/// <summary>
		/// The call triggered at least one error
		/// </summary>
		// Token: 0x040011C9 RID: 4553
		Error
	}
}
