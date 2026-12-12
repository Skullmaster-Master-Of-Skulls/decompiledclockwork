using System;
using Renci.SshNet.Common;

namespace Renci.SshNet
{
	/// <summary>
	/// Provides additional information for asynchronous command execution
	/// </summary>
	// Token: 0x02000017 RID: 23
	public class ExpectAsyncResult : AsyncResult<string>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.ExpectAsyncResult" /> class.
		/// </summary>
		/// <param name="asyncCallback">The async callback.</param>
		/// <param name="state">The state.</param>
		// Token: 0x06000108 RID: 264 RVA: 0x00003E88 File Offset: 0x00002088
		internal ExpectAsyncResult(AsyncCallback asyncCallback, object state)
			: base(asyncCallback, state)
		{
		}
	}
}
