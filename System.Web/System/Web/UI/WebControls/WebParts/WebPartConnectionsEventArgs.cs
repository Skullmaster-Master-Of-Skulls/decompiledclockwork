using System;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Provides the event data for the <see cref="E:System.Web.UI.WebControls.WebParts.WebPartManager.WebPartsConnected" /> and <see cref="E:System.Web.UI.WebControls.WebParts.WebPartManager.WebPartsDisconnected" /> events of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control.</summary>
	// Token: 0x0200058C RID: 1420
	public class WebPartConnectionsEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnectionsEventArgs" /> class without requiring a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> object.</summary>
		/// <param name="provider">The control acting as the provider.</param>
		/// <param name="providerConnectionPoint">The provider connection point.</param>
		/// <param name="consumer">The control acting as the consumer.</param>
		/// <param name="consumerConnectionPoint">The consumer connection point.</param>
		// Token: 0x060047D1 RID: 18385 RVA: 0x000EC502 File Offset: 0x000EA702
		public WebPartConnectionsEventArgs(WebPart provider, ProviderConnectionPoint providerConnectionPoint, WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint)
		{
			this._provider = provider;
			this._providerConnectionPoint = providerConnectionPoint;
			this._consumer = consumer;
			this._consumerConnectionPoint = consumerConnectionPoint;
		}

		/// <summary>Initializes a new instance of the class using the specified <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> object.</summary>
		/// <param name="provider">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> or server control acting as the provider.</param>
		/// <param name="providerConnectionPoint">The <see cref="T:System.Web.UI.WebControls.WebParts.ProviderConnectionPoint" /> for the connection.</param>
		/// <param name="consumer">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> or server control acting as the consumer.</param>
		/// <param name="consumerConnectionPoint">The <see cref="T:System.Web.UI.WebControls.WebParts.ConsumerConnectionPoint" />  for the connection.</param>
		/// <param name="connection">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> object.</param>
		// Token: 0x060047D2 RID: 18386 RVA: 0x000EC527 File Offset: 0x000EA727
		public WebPartConnectionsEventArgs(WebPart provider, ProviderConnectionPoint providerConnectionPoint, WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint, WebPartConnection connection)
			: this(provider, providerConnectionPoint, consumer, consumerConnectionPoint)
		{
			this._connection = connection;
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> object of the current connection.</summary>
		/// <returns>The current <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" />.</returns>
		// Token: 0x17001533 RID: 5427
		// (get) Token: 0x060047D3 RID: 18387 RVA: 0x000EC53C File Offset: 0x000EA73C
		public WebPartConnection Connection
		{
			get
			{
				return this._connection;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control that is acting as the consumer in the connection.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> acting as the consumer.</returns>
		// Token: 0x17001534 RID: 5428
		// (get) Token: 0x060047D4 RID: 18388 RVA: 0x000EC544 File Offset: 0x000EA744
		public WebPart Consumer
		{
			get
			{
				return this._consumer;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.WebControls.WebParts.ConsumerConnectionPoint" /> object of the current connection.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.WebParts.ConsumerConnectionPoint" /> of the current connection.</returns>
		// Token: 0x17001535 RID: 5429
		// (get) Token: 0x060047D5 RID: 18389 RVA: 0x000EC54C File Offset: 0x000EA74C
		public ConsumerConnectionPoint ConsumerConnectionPoint
		{
			get
			{
				return this._consumerConnectionPoint;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control that is acting as the provider in the connection.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> acting as the provider.</returns>
		// Token: 0x17001536 RID: 5430
		// (get) Token: 0x060047D6 RID: 18390 RVA: 0x000EC554 File Offset: 0x000EA754
		public WebPart Provider
		{
			get
			{
				return this._provider;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.WebControls.WebParts.ProviderConnectionPoint" /> object of the current connection.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.WebParts.ProviderConnectionPoint" /> of the current connection.</returns>
		// Token: 0x17001537 RID: 5431
		// (get) Token: 0x060047D7 RID: 18391 RVA: 0x000EC55C File Offset: 0x000EA75C
		public ProviderConnectionPoint ProviderConnectionPoint
		{
			get
			{
				return this._providerConnectionPoint;
			}
		}

		// Token: 0x0400270A RID: 9994
		private WebPart _provider;

		// Token: 0x0400270B RID: 9995
		private ProviderConnectionPoint _providerConnectionPoint;

		// Token: 0x0400270C RID: 9996
		private WebPart _consumer;

		// Token: 0x0400270D RID: 9997
		private ConsumerConnectionPoint _consumerConnectionPoint;

		// Token: 0x0400270E RID: 9998
		private WebPartConnection _connection;
	}
}
