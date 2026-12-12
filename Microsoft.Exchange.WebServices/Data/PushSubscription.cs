using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a push subscriptions.
	/// </summary>
	// Token: 0x020002BC RID: 700
	public sealed class PushSubscription : SubscriptionBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.PushSubscription" /> class.
		/// </summary>
		/// <param name="service">The service.</param>
		// Token: 0x060018F2 RID: 6386 RVA: 0x00044026 File Offset: 0x00043026
		internal PushSubscription(ExchangeService service)
			: base(service)
		{
		}
	}
}
