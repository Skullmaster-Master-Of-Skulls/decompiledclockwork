using System;
using System.IO;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// EwsTraceListener logs request/responses to a text writer.
	/// </summary>
	// Token: 0x02000293 RID: 659
	internal class EwsTraceListener : ITraceListener
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.EwsTraceListener" /> class.
		/// Uses Console.Out as output.
		/// </summary>
		// Token: 0x06001743 RID: 5955 RVA: 0x0003F6AA File Offset: 0x0003E6AA
		internal EwsTraceListener()
			: this(Console.Out)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.EwsTraceListener" /> class.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06001744 RID: 5956 RVA: 0x0003F6B7 File Offset: 0x0003E6B7
		internal EwsTraceListener(TextWriter writer)
		{
			this.writer = writer;
		}

		/// <summary>
		/// Handles a trace message
		/// </summary>
		/// <param name="traceType">Type of trace message.</param>
		/// <param name="traceMessage">The trace message.</param>
		// Token: 0x06001745 RID: 5957 RVA: 0x0003F6C6 File Offset: 0x0003E6C6
		public void Trace(string traceType, string traceMessage)
		{
			this.writer.Write(traceMessage);
		}

		// Token: 0x0400134D RID: 4941
		private TextWriter writer;
	}
}
