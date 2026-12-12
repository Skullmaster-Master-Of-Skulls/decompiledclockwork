using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the type of an EmailAddress object.
	/// </summary>
	// Token: 0x0200021B RID: 539
	public enum MailboxType
	{
		/// <summary>
		/// Unknown mailbox type (Exchange 2010 or later).
		/// </summary>
		// Token: 0x04000EA6 RID: 3750
		[RequiredServerVersion(ExchangeVersion.Exchange2010)]
		Unknown,
		/// <summary>
		/// The EmailAddress represents a one-off contact (Exchange 2010 or later).
		/// </summary>
		// Token: 0x04000EA7 RID: 3751
		[RequiredServerVersion(ExchangeVersion.Exchange2010)]
		OneOff,
		/// <summary>
		/// The EmailAddress represents a mailbox.
		/// </summary>
		// Token: 0x04000EA8 RID: 3752
		Mailbox,
		/// <summary>
		/// The EmailAddress represents a public folder.
		/// </summary>
		// Token: 0x04000EA9 RID: 3753
		[RequiredServerVersion(ExchangeVersion.Exchange2007_SP1)]
		PublicFolder,
		/// <summary>
		/// The EmailAddress represents a Public Group.
		/// </summary>
		// Token: 0x04000EAA RID: 3754
		[EwsEnum("PublicDL")]
		PublicGroup,
		/// <summary>
		/// The EmailAddress represents a Contact Group.
		/// </summary>
		// Token: 0x04000EAB RID: 3755
		[EwsEnum("PrivateDL")]
		ContactGroup,
		/// <summary>
		/// The EmailAddress represents a store contact or AD mail contact.
		/// </summary>
		// Token: 0x04000EAC RID: 3756
		Contact
	}
}
