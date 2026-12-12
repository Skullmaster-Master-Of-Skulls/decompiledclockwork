using System;

namespace Microsoft.Exchange.WebServices.Dns
{
	/// <summary>
	/// Represents a DNS Record.
	/// </summary>
	// Token: 0x020001DC RID: 476
	internal abstract class DnsRecord
	{
		/// <summary>
		/// Loads the DNS dnsRecord.
		/// </summary>
		/// <param name="header">The header.</param>
		/// <param name="dataPointer">The data pointer.</param>
		// Token: 0x06001571 RID: 5489 RVA: 0x0003C845 File Offset: 0x0003B845
		internal virtual void Load(DnsRecordHeader header, IntPtr dataPointer)
		{
			this.name = header.Name;
			this.timeToLive = Math.Max(1U, header.Ttl);
		}

		/// <summary>
		/// Gets the type of the DnsRecord.
		/// </summary>
		/// <value>The type of the DnsRecord.</value>
		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06001572 RID: 5490
		internal abstract DnsRecordType RecordType { get; }

		/// <summary>
		/// Name property
		/// </summary>
		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06001573 RID: 5491 RVA: 0x0003C867 File Offset: 0x0003B867
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>
		/// The suggested duration that this dnsRecord is valid
		/// </summary>
		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06001574 RID: 5492 RVA: 0x0003C86F File Offset: 0x0003B86F
		public TimeSpan TimeToLive
		{
			get
			{
				return TimeSpan.FromSeconds(this.timeToLive);
			}
		}

		/// <summary>
		/// Name field of this DNS Record.
		/// </summary>
		// Token: 0x04000D04 RID: 3332
		private string name;

		/// <summary>
		/// The suggested time for this dnsRecord to be valid.
		/// </summary>
		// Token: 0x04000D05 RID: 3333
		private uint timeToLive;
	}
}
