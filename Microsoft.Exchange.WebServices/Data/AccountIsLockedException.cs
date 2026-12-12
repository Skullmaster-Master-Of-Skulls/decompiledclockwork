using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents an error that occurs when the account that is being accessed is locked and requires user interaction to be unlocked.
	/// </summary>
	// Token: 0x02000254 RID: 596
	[Serializable]
	public class AccountIsLockedException : ServiceRemoteException
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.AccountIsLockedException" /> class.
		/// </summary>
		/// <param name="message">Error message text.</param>
		/// <param name="accountUnlockUrl">URL for client to visit to unlock account.</param>
		/// <param name="innerException">Inner exception.</param>
		// Token: 0x06001596 RID: 5526 RVA: 0x0003CC23 File Offset: 0x0003BC23
		public AccountIsLockedException(string message, Uri accountUnlockUrl, Exception innerException)
			: base(message, innerException)
		{
			this.AccountUnlockUrl = accountUnlockUrl;
		}

		/// <summary>
		/// Gets the URL of a web page where the user can navigate to unlock his or her account.
		/// </summary>
		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06001597 RID: 5527 RVA: 0x0003CC34 File Offset: 0x0003BC34
		// (set) Token: 0x06001598 RID: 5528 RVA: 0x0003CC3C File Offset: 0x0003BC3C
		public Uri AccountUnlockUrl { get; private set; }
	}
}
