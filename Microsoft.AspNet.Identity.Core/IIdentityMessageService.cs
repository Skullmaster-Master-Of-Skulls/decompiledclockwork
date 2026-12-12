using System;
using System.Threading.Tasks;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     Expose a way to send messages (i.e. email/sms)
	/// </summary>
	// Token: 0x02000007 RID: 7
	public interface IIdentityMessageService
	{
		/// <summary>
		///     This method should send the message
		/// </summary>
		/// <param name="message"></param>
		/// <returns></returns>
		// Token: 0x06000013 RID: 19
		Task SendAsync(IdentityMessage message);
	}
}
