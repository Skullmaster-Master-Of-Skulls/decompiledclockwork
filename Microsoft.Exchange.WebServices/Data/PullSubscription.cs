using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a pull subscription.
	/// </summary>
	// Token: 0x020002BB RID: 699
	public sealed class PullSubscription : SubscriptionBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.PullSubscription" /> class.
		/// </summary>
		/// <param name="service">The service.</param>
		// Token: 0x060018EA RID: 6378 RVA: 0x00043F46 File Offset: 0x00042F46
		internal PullSubscription(ExchangeService service)
			: base(service)
		{
		}

		/// <summary>
		/// Obtains a collection of events that occurred on the subscribed folders since the point
		/// in time defined by the Watermark property. When GetEvents succeeds, Watermark is updated.
		/// </summary>
		/// <returns>Returns a collection of events that occurred since the last watermark.</returns>
		// Token: 0x060018EB RID: 6379 RVA: 0x00043F50 File Offset: 0x00042F50
		public GetEventsResults GetEvents()
		{
			GetEventsResults events = base.Service.GetEvents(base.Id, base.Watermark);
			base.Watermark = events.NewWatermark;
			this.moreEventsAvailable = new bool?(events.MoreEventsAvailable);
			return events;
		}

		/// <summary>
		/// Begins an asynchronous request to obtain a collection of events that occurred on the subscribed 
		/// folders since the point in time defined by the Watermark property.
		/// </summary>
		/// <param name="callback">The AsyncCallback delegate.</param>
		/// <param name="state">An object that contains state information for this request.</param>
		/// <returns>An IAsyncResult that references the asynchronous request.</returns>
		// Token: 0x060018EC RID: 6380 RVA: 0x00043F93 File Offset: 0x00042F93
		public IAsyncResult BeginGetEvents(AsyncCallback callback, object state)
		{
			return base.Service.BeginGetEvents(callback, state, base.Id, base.Watermark);
		}

		/// <summary>
		/// Ends an asynchronous request to obtain a collection of events that occurred on the subscribed 
		/// folders since the point in time defined by the Watermark property. When EndGetEvents succeeds, Watermark is updated.
		/// </summary>
		/// <param name="asyncResult">An IAsyncResult that references the asynchronous request.</param>
		/// <returns>Returns a collection of events that occurred since the last watermark.</returns>
		// Token: 0x060018ED RID: 6381 RVA: 0x00043FB0 File Offset: 0x00042FB0
		public GetEventsResults EndGetEvents(IAsyncResult asyncResult)
		{
			GetEventsResults getEventsResults = base.Service.EndGetEvents(asyncResult);
			base.Watermark = getEventsResults.NewWatermark;
			this.moreEventsAvailable = new bool?(getEventsResults.MoreEventsAvailable);
			return getEventsResults;
		}

		/// <summary>
		/// Unsubscribes from the pull subscription.
		/// </summary>
		// Token: 0x060018EE RID: 6382 RVA: 0x00043FE8 File Offset: 0x00042FE8
		public void Unsubscribe()
		{
			base.Service.Unsubscribe(base.Id);
		}

		/// <summary>
		/// Begins an asynchronous request to unsubscribe from the pull subscription. 
		/// </summary>
		/// <param name="callback">The AsyncCallback delegate.</param>
		/// <param name="state">An object that contains state information for this request.</param>
		/// <returns>An IAsyncResult that references the asynchronous request.</returns>
		// Token: 0x060018EF RID: 6383 RVA: 0x00043FFB File Offset: 0x00042FFB
		public IAsyncResult BeginUnsubscribe(AsyncCallback callback, object state)
		{
			return base.Service.BeginUnsubscribe(callback, state, base.Id);
		}

		/// <summary>
		/// Ends an asynchronous request to unsubscribe from the pull subscription. 
		/// </summary>
		/// <param name="asyncResult">An IAsyncResult that references the asynchronous request.</param>
		// Token: 0x060018F0 RID: 6384 RVA: 0x00044010 File Offset: 0x00043010
		public void EndUnsubscribe(IAsyncResult asyncResult)
		{
			base.Service.EndUnsubscribe(asyncResult);
		}

		/// <summary>
		/// Gets a value indicating whether more events are available on the server.
		/// MoreEventsAvailable is undefined (null) until GetEvents is called.
		/// </summary>
		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x060018F1 RID: 6385 RVA: 0x0004401E File Offset: 0x0004301E
		public bool? MoreEventsAvailable
		{
			get
			{
				return this.moreEventsAvailable;
			}
		}

		// Token: 0x040013E1 RID: 5089
		private bool? moreEventsAvailable;
	}
}
