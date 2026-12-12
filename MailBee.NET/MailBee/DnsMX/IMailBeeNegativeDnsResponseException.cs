using System;

namespace MailBee.DnsMX
{
	/// <summary>
	/// Defines properties which provide additional information regarding the negative response from the DNS server.
	/// </summary>
	// Token: 0x0200056F RID: 1391
	public interface IMailBeeNegativeDnsResponseException : IMailBeeNegativeResponseException
	{
		/// <summary>
		/// Gets a value of the DNS response ID as returned by the DNS server.
		/// </summary>
		/// <value>ID of the DNS response.</value>
		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x06002E31 RID: 11825
		short ID { get; }

		/// <summary>
		/// Gets a value of the entire DNS response data.
		/// </summary>
		/// <value>DNS response data.</value>
		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x06002E32 RID: 11826
		byte[] ResponseData { get; }

		/// <summary>
		/// Gets a value of the DNS response code.
		/// </summary>
		/// <value>DNS response code.</value>
		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x06002E33 RID: 11827
		DnsReplyCode ResponseCode { get; }
	}
}
