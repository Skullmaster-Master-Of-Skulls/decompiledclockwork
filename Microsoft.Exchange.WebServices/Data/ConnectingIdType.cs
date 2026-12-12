using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the type of Id of a ConnectingId object.
	/// </summary>
	// Token: 0x020001F1 RID: 497
	public enum ConnectingIdType
	{
		/// <summary>
		/// The connecting Id is a principal name.
		/// </summary>
		// Token: 0x04000D6E RID: 3438
		PrincipalName,
		/// <summary>
		/// The Id is an SID.
		/// </summary>
		// Token: 0x04000D6F RID: 3439
		SID,
		/// <summary>
		/// The Id is an SMTP address.
		/// </summary>
		// Token: 0x04000D70 RID: 3440
		SmtpAddress
	}
}
