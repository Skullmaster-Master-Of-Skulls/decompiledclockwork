using System;
using System.ComponentModel;

namespace Microsoft.Exchange.WebServices.Dns
{
	/// <summary>
	/// Represents an error that occurs when performing a DNS operation.
	/// </summary>
	// Token: 0x0200025C RID: 604
	[Serializable]
	internal class DnsException : Win32Exception
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Dns.DnsException" /> class.
		/// </summary>
		/// <param name="errorCode">The error code.</param>
		// Token: 0x060015AC RID: 5548 RVA: 0x0003CD4A File Offset: 0x0003BD4A
		internal DnsException(int errorCode)
			: base(errorCode)
		{
		}
	}
}
