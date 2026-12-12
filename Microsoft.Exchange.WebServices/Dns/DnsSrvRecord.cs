using System;
using System.Runtime.InteropServices;

namespace Microsoft.Exchange.WebServices.Dns
{
	/// <summary>
	/// Represents a DNS SRV Record.
	/// </summary>
	// Token: 0x020001DE RID: 478
	internal class DnsSrvRecord : DnsRecord
	{
		/// <summary>
		/// Initializes a new instance of the DnsSrvRecord class.
		/// </summary>
		/// <param name="header">Dns dnsRecord header</param>
		/// <param name="dataPointer">Pointer to the data portion of the dnsRecord</param>
		// Token: 0x06001576 RID: 5494 RVA: 0x0003C888 File Offset: 0x0003B888
		internal override void Load(DnsRecordHeader header, IntPtr dataPointer)
		{
			base.Load(header, dataPointer);
			DnsSrvRecord.Win32DnsSrvRecord win32DnsSrvRecord = (DnsSrvRecord.Win32DnsSrvRecord)Marshal.PtrToStructure(dataPointer, typeof(DnsSrvRecord.Win32DnsSrvRecord));
			this.target = win32DnsSrvRecord.NameTarget;
			this.priority = (int)win32DnsSrvRecord.Priority;
			this.weight = (int)win32DnsSrvRecord.Weight;
			this.port = (int)win32DnsSrvRecord.Port;
		}

		/// <summary>
		/// Gets the matching type of DNS dnsRecord.
		/// </summary>
		/// <value>The type of the dnsRecord.</value>
		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06001577 RID: 5495 RVA: 0x0003C8E7 File Offset: 0x0003B8E7
		internal override DnsRecordType RecordType
		{
			get
			{
				return DnsRecordType.SRV;
			}
		}

		/// <summary>
		/// Get the name target field of the DNS dnsRecord.
		/// </summary>
		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06001578 RID: 5496 RVA: 0x0003C8EB File Offset: 0x0003B8EB
		internal string NameTarget
		{
			get
			{
				return this.target;
			}
		}

		/// <summary>
		/// Gwet the priority field of this DNS SRV Record.
		/// </summary>
		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06001579 RID: 5497 RVA: 0x0003C8F3 File Offset: 0x0003B8F3
		internal int Priority
		{
			get
			{
				return this.priority;
			}
		}

		/// <summary>
		/// Get the weight field of this DNS SRV Record.
		/// </summary>
		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x0600157A RID: 5498 RVA: 0x0003C8FB File Offset: 0x0003B8FB
		internal int Weight
		{
			get
			{
				return this.weight;
			}
		}

		/// <summary>
		/// Gets the port field of the DNS SRV dnsRecord.
		/// </summary>
		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x0600157B RID: 5499 RVA: 0x0003C903 File Offset: 0x0003B903
		internal int Port
		{
			get
			{
				return this.port;
			}
		}

		/// <summary>The string representing the target host</summary>
		// Token: 0x04000D0D RID: 3341
		private string target;

		/// <summary>priority of the target host specified in the owner name.</summary>
		// Token: 0x04000D0E RID: 3342
		private int priority;

		/// <summary>weight of the target host</summary>
		// Token: 0x04000D0F RID: 3343
		private int weight;

		/// <summary>port used on the target for the service.</summary>
		// Token: 0x04000D10 RID: 3344
		private int port;

		/// <summary>
		///  Win32DnsSrvRecord - native format SRV dnsRecord returned by DNS API
		/// </summary>
		// Token: 0x020001DF RID: 479
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		private struct Win32DnsSrvRecord
		{
			/// <summary>Represents the common DNS record header.</summary>
			// Token: 0x04000D11 RID: 3345
			public DnsRecordHeader Header;

			/// <summary>Represents the target host.</summary>
			// Token: 0x04000D12 RID: 3346
			public string NameTarget;

			/// <summary>Priority of the target host specified in the owner name. Lower numbers imply higher priority.</summary>
			// Token: 0x04000D13 RID: 3347
			public ushort Priority;

			/// <summary>
			/// Weight of the target host. Useful when selecting among hosts with the same priority. 
			/// The chances of using this host should be proportional to its weight
			/// </summary>
			// Token: 0x04000D14 RID: 3348
			public ushort Weight;

			/// <summary>Port used on the target host for the service.</summary>
			// Token: 0x04000D15 RID: 3349
			public ushort Port;

			/// <summary>Reserved. Used to keep pointers DWORD aligned.</summary>
			// Token: 0x04000D16 RID: 3350
			public ushort Pad;
		}
	}
}
