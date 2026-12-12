using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.WebParts.WebPartManager.WebPartsConnecting" /> and <see cref="E:System.Web.UI.WebControls.WebParts.WebPartManager.WebPartsDisconnecting" /> events. </summary>
	// Token: 0x02000585 RID: 1413
	public class WebPartConnectionsCancelEventArgs : CancelEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnectionsCancelEventArgs" /> class without a specified connection. </summary>
		/// <param name="provider">The Web Parts control providing data in the connection. </param>
		/// <param name="providerConnectionPoint">The connection point for providing data. </param>
		/// <param name="consumer">The Web Parts control consuming data in the connection. </param>
		/// <param name="consumerConnectionPoint">The connection point for consuming data. </param>
		// Token: 0x060047AD RID: 18349 RVA: 0x000EC297 File Offset: 0x000EA497
		public WebPartConnectionsCancelEventArgs(WebPart provider, ProviderConnectionPoint providerConnectionPoint, WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint)
		{
			this._provider = provider;
			this._providerConnectionPoint = providerConnectionPoint;
			this._consumer = consumer;
			this._consumerConnectionPoint = consumerConnectionPoint;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnectionsCancelEventArgs" /> class with the specified connection. </summary>
		/// <param name="provider">The Web Parts control providing data in the connection. </param>
		/// <param name="providerConnectionPoint">The connection point for providing data. </param>
		/// <param name="consumer">The Web Parts control consuming data in the connection. </param>
		/// <param name="consumerConnectionPoint">The connection point for consuming data. </param>
		/// <param name="connection">The Web Parts connection involved in the <see cref="E:System.Web.UI.WebControls.WebParts.WebPartManager.WebPartsConnecting" /> or <see cref="E:System.Web.UI.WebControls.WebParts.WebPartManager.WebPartsDisconnecting" /> event. </param>
		// Token: 0x060047AE RID: 18350 RVA: 0x000EC2BC File Offset: 0x000EA4BC
		public WebPartConnectionsCancelEventArgs(WebPart provider, ProviderConnectionPoint providerConnectionPoint, WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint, WebPartConnection connection)
			: this(provider, providerConnectionPoint, consumer, consumerConnectionPoint)
		{
			this._connection = connection;
		}

		/// <summary>Gets the Web Parts connection involved in the event.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> involved in the <see cref="E:System.Web.UI.WebControls.WebParts.WebPartManager.WebPartsConnecting" /> or <see cref="E:System.Web.UI.WebControls.WebParts.WebPartManager.WebPartsDisconnecting" /> event.</returns>
		// Token: 0x17001524 RID: 5412
		// (get) Token: 0x060047AF RID: 18351 RVA: 0x000EC2D1 File Offset: 0x000EA4D1
		public WebPartConnection Connection
		{
			get
			{
				return this._connection;
			}
		}

		/// <summary>Gets the Web Parts control acting as the consumer in the connection.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> acting as the consumer in the connection.</returns>
		// Token: 0x17001525 RID: 5413
		// (get) Token: 0x060047B0 RID: 18352 RVA: 0x000EC2D9 File Offset: 0x000EA4D9
		public WebPart Consumer
		{
			get
			{
				return this._consumer;
			}
		}

		/// <summary>Gets the connection point that consumes data in the Web Parts connection.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.ConsumerConnectionPoint" />.</returns>
		// Token: 0x17001526 RID: 5414
		// (get) Token: 0x060047B1 RID: 18353 RVA: 0x000EC2E1 File Offset: 0x000EA4E1
		public ConsumerConnectionPoint ConsumerConnectionPoint
		{
			get
			{
				return this._consumerConnectionPoint;
			}
		}

		/// <summary>Gets the Web Parts control acting as the provider in the connection.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> acting as the provider in the connection.</returns>
		// Token: 0x17001527 RID: 5415
		// (get) Token: 0x060047B2 RID: 18354 RVA: 0x000EC2E9 File Offset: 0x000EA4E9
		public WebPart Provider
		{
			get
			{
				return this._provider;
			}
		}

		/// <summary>Gets the connection point that provides data in the Web Parts connection.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.ProviderConnectionPoint" />.</returns>
		// Token: 0x17001528 RID: 5416
		// (get) Token: 0x060047B3 RID: 18355 RVA: 0x000EC2F1 File Offset: 0x000EA4F1
		public ProviderConnectionPoint ProviderConnectionPoint
		{
			get
			{
				return this._providerConnectionPoint;
			}
		}

		// Token: 0x04002705 RID: 9989
		private WebPart _provider;

		// Token: 0x04002706 RID: 9990
		private ProviderConnectionPoint _providerConnectionPoint;

		// Token: 0x04002707 RID: 9991
		private WebPart _consumer;

		// Token: 0x04002708 RID: 9992
		private ConsumerConnectionPoint _consumerConnectionPoint;

		// Token: 0x04002709 RID: 9993
		private WebPartConnection _connection;
	}
}
