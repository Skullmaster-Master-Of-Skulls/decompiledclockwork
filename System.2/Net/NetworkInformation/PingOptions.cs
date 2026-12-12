using System;

namespace System.Net.NetworkInformation
{
	/// <summary>Used to control how <see cref="T:System.Net.NetworkInformation.Ping" /> data packets are transmitted.</summary>
	// Token: 0x020002EC RID: 748
	public class PingOptions
	{
		// Token: 0x06001A41 RID: 6721 RVA: 0x0007F8F6 File Offset: 0x0007DAF6
		internal PingOptions(IPOptions options)
		{
			this.ttl = (int)options.ttl;
			this.dontFragment = (options.flags & 2) > 0;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.NetworkInformation.PingOptions" /> class and sets the Time to Live and fragmentation values.</summary>
		/// <param name="ttl">An <see cref="T:System.Int32" /> value greater than zero that specifies the number of times that the <see cref="T:System.Net.NetworkInformation.Ping" /> data packets can be forwarded.</param>
		/// <param name="dontFragment">
		///   <see langword="true" /> to prevent data sent to the remote host from being fragmented; otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="ttl" /> is less than or equal to zero.</exception>
		// Token: 0x06001A42 RID: 6722 RVA: 0x0007F92A File Offset: 0x0007DB2A
		public PingOptions(int ttl, bool dontFragment)
		{
			if (ttl <= 0)
			{
				throw new ArgumentOutOfRangeException("ttl");
			}
			this.ttl = ttl;
			this.dontFragment = dontFragment;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.NetworkInformation.PingOptions" /> class.</summary>
		// Token: 0x06001A43 RID: 6723 RVA: 0x0007F95A File Offset: 0x0007DB5A
		public PingOptions()
		{
		}

		/// <summary>Gets or sets the number of routing nodes that can forward the <see cref="T:System.Net.NetworkInformation.Ping" /> data before it is discarded.</summary>
		/// <returns>An <see cref="T:System.Int32" /> value that specifies the number of times the <see cref="T:System.Net.NetworkInformation.Ping" /> data packets can be forwarded. The default is 128.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value specified for a set operation is less than or equal to zero.</exception>
		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06001A44 RID: 6724 RVA: 0x0007F96D File Offset: 0x0007DB6D
		// (set) Token: 0x06001A45 RID: 6725 RVA: 0x0007F975 File Offset: 0x0007DB75
		public int Ttl
		{
			get
			{
				return this.ttl;
			}
			set
			{
				if (value <= 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ttl = value;
			}
		}

		/// <summary>Gets or sets a <see cref="T:System.Boolean" /> value that controls fragmentation of the data sent to the remote host.</summary>
		/// <returns>
		///   <see langword="true" /> if the data cannot be sent in multiple packets; otherwise <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06001A46 RID: 6726 RVA: 0x0007F98D File Offset: 0x0007DB8D
		// (set) Token: 0x06001A47 RID: 6727 RVA: 0x0007F995 File Offset: 0x0007DB95
		public bool DontFragment
		{
			get
			{
				return this.dontFragment;
			}
			set
			{
				this.dontFragment = value;
			}
		}

		// Token: 0x04001A6E RID: 6766
		private const int DontFragmentFlag = 2;

		// Token: 0x04001A6F RID: 6767
		private int ttl = 128;

		// Token: 0x04001A70 RID: 6768
		private bool dontFragment;
	}
}
