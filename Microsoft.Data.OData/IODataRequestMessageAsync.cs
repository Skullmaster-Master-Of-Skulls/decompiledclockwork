using System;
using System.IO;
using System.Threading.Tasks;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Interface for asynchronous OData request messages.
	/// </summary>
	// Token: 0x02000265 RID: 613
	public interface IODataRequestMessageAsync : IODataRequestMessage
	{
		/// <summary>Asynchronously get the stream backing for this message.</summary>
		/// <returns>The stream for this message.</returns>
		// Token: 0x06001441 RID: 5185
		Task<Stream> GetStreamAsync();
	}
}
