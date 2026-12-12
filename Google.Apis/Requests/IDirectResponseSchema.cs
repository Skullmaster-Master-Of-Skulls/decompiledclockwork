using System;

namespace Google.Apis.Requests
{
	/// <summary>
	/// Interface containing additional response-properties which will be added to every schema type which is 
	/// a direct response to a request.
	/// </summary>
	// Token: 0x02000017 RID: 23
	public interface IDirectResponseSchema
	{
		/// <summary>
		/// The e-tag of this response.
		/// </summary>
		/// <remarks>
		/// Will be set by the service deserialization method, 
		/// or the by json response parser if implemented on service.
		/// </remarks>
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000D9 RID: 217
		// (set) Token: 0x060000DA RID: 218
		string ETag { get; set; }
	}
}
