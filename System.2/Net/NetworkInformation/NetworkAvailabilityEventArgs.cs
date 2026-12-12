using System;

namespace System.Net.NetworkInformation
{
	/// <summary>Provides data for the <see cref="E:System.Net.NetworkInformation.NetworkChange.NetworkAvailabilityChanged" /> event.</summary>
	// Token: 0x020002DB RID: 731
	public class NetworkAvailabilityEventArgs : EventArgs
	{
		// Token: 0x060019C9 RID: 6601 RVA: 0x0007DF8F File Offset: 0x0007C18F
		internal NetworkAvailabilityEventArgs(bool isAvailable)
		{
			this.isAvailable = isAvailable;
		}

		/// <summary>Gets the current status of the network connection.</summary>
		/// <returns>
		///   <see langword="true" /> if the network is available; otherwise, <see langword="false" />.</returns>
		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x060019CA RID: 6602 RVA: 0x0007DF9E File Offset: 0x0007C19E
		public bool IsAvailable
		{
			get
			{
				return this.isAvailable;
			}
		}

		// Token: 0x04001A35 RID: 6709
		private bool isAvailable;
	}
}
