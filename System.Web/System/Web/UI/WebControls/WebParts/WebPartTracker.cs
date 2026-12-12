using System;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Monitors Web Parts connections for circular connections.</summary>
	// Token: 0x020005AC RID: 1452
	public sealed class WebPartTracker : IDisposable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTracker" /> class. </summary>
		/// <param name="webPart">The control to track for circular connections. </param>
		/// <param name="providerConnectionPoint">The connection point used with <paramref name="webPart" />. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="webPart" /> or <paramref name="providerConnectionPoint" /> is not provided.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="providerConnectionPoint" /> is not a valid type.</exception>
		// Token: 0x0600498B RID: 18827 RVA: 0x000F4758 File Offset: 0x000F2958
		public WebPartTracker(WebPart webPart, ProviderConnectionPoint providerConnectionPoint)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			if (providerConnectionPoint == null)
			{
				throw new ArgumentNullException("providerConnectionPoint");
			}
			if (providerConnectionPoint.ControlType != webPart.GetType())
			{
				throw new ArgumentException(SR.GetString("WebPartManager_InvalidConnectionPoint"), "providerConnectionPoint");
			}
			this._webPart = webPart;
			this._providerConnectionPoint = providerConnectionPoint;
			int num = this.Count + 1;
			this.Count = num;
			if (num > 1)
			{
				webPart.SetConnectErrorMessage(SR.GetString("WebPartTracker_CircularConnection", new object[] { this._providerConnectionPoint.DisplayName }));
			}
		}

		/// <summary>Gets a value indicating whether a provider connection point is involved in more than one connection with a Web Parts control.</summary>
		/// <returns>
		///     <see langword="true" /> if the provider connection point is used in more than one connection with the Web Parts control; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700159A RID: 5530
		// (get) Token: 0x0600498C RID: 18828 RVA: 0x000F47F5 File Offset: 0x000F29F5
		public bool IsCircularConnection
		{
			get
			{
				return this.Count > 1;
			}
		}

		// Token: 0x1700159B RID: 5531
		// (get) Token: 0x0600498D RID: 18829 RVA: 0x000F4800 File Offset: 0x000F2A00
		// (set) Token: 0x0600498E RID: 18830 RVA: 0x000F4827 File Offset: 0x000F2A27
		private int Count
		{
			get
			{
				int num;
				this._webPart.TrackerCounter.TryGetValue(this._providerConnectionPoint, out num);
				return num;
			}
			set
			{
				this._webPart.TrackerCounter[this._providerConnectionPoint] = value;
			}
		}

		/// <summary>Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.</summary>
		// Token: 0x0600498F RID: 18831 RVA: 0x000F4840 File Offset: 0x000F2A40
		void IDisposable.Dispose()
		{
			if (!this._disposed)
			{
				int count = this.Count;
				this.Count = count - 1;
				this._disposed = true;
			}
		}

		// Token: 0x040027AA RID: 10154
		private bool _disposed;

		// Token: 0x040027AB RID: 10155
		private WebPart _webPart;

		// Token: 0x040027AC RID: 10156
		private ProviderConnectionPoint _providerConnectionPoint;
	}
}
