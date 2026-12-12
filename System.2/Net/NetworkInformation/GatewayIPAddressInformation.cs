using System;

namespace System.Net.NetworkInformation
{
	/// <summary>Represents the IP address of the network gateway. This class cannot be instantiated.</summary>
	// Token: 0x020002B0 RID: 688
	[global::__DynamicallyInvokable]
	public abstract class GatewayIPAddressInformation
	{
		/// <summary>Gets the IP address of the gateway.</summary>
		/// <returns>An <see cref="T:System.Net.IPAddress" /> object that contains the IP address of the gateway.</returns>
		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x0600198E RID: 6542
		[global::__DynamicallyInvokable]
		public abstract IPAddress Address
		{
			[global::__DynamicallyInvokable]
			get;
		}

		/// <summary>Initializes the members of this class.</summary>
		// Token: 0x0600198F RID: 6543 RVA: 0x0007DD6C File Offset: 0x0007BF6C
		[global::__DynamicallyInvokable]
		protected GatewayIPAddressInformation()
		{
		}
	}
}
