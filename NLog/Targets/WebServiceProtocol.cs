using System;

namespace NLog.Targets
{
	/// <summary>
	/// Web service protocol.
	/// </summary>
	// Token: 0x02000170 RID: 368
	public enum WebServiceProtocol
	{
		/// <summary>
		/// Use SOAP 1.1 Protocol.
		/// </summary>
		// Token: 0x040003CE RID: 974
		Soap11,
		/// <summary>
		/// Use SOAP 1.2 Protocol.
		/// </summary>
		// Token: 0x040003CF RID: 975
		Soap12,
		/// <summary>
		/// Use HTTP POST Protocol.
		/// </summary>
		// Token: 0x040003D0 RID: 976
		HttpPost,
		/// <summary>
		/// Use HTTP GET Protocol.
		/// </summary>
		// Token: 0x040003D1 RID: 977
		HttpGet
	}
}
