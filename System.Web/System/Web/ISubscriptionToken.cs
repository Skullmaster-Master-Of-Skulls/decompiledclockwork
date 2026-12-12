using System;

namespace System.Web
{
	/// <summary>
	///     Represents an interface that is implemented by an object and that can be used to unsubscribe listeners.</summary>
	// Token: 0x02000021 RID: 33
	public interface ISubscriptionToken
	{
		/// <summary>Returns a value that indicates whether the subscription is currently active.</summary>
		/// <returns>
		///     <see langword="true" /> if the subscription is currently active; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000ED RID: 237
		bool IsActive { get; }

		/// <summary>Unsubscribes a listener from the event.</summary>
		// Token: 0x060000EE RID: 238
		void Unsubscribe();
	}
}
