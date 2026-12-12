using System;
using System.IO;
using System.Threading.Tasks;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Interface for asynchronous OData response messages.
	/// </summary>
	// Token: 0x02000263 RID: 611
	public interface IODataResponseMessageAsync : IODataResponseMessage
	{
		/// <summary>Asynchronously get the stream backing for this message.</summary>
		/// <returns>The stream backing for this message.</returns>
		// Token: 0x06001434 RID: 5172
		Task<Stream> GetStreamAsync();
	}
}
