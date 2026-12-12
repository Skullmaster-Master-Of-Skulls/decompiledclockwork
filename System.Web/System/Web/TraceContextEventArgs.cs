using System;
using System.Collections;

namespace System.Web
{
	/// <summary>Provides a collection of trace records to any method that handles the <see cref="E:System.Web.TraceContext.TraceFinished" /> event. This class cannot be inherited.</summary>
	// Token: 0x02000101 RID: 257
	public sealed class TraceContextEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.TraceContextEventArgs" /> class, using the provided collection of trace records.</summary>
		/// <param name="records">A collection of <see cref="T:System.Web.TraceContextRecord" /> objects that represent all the trace records logged for the current request.</param>
		// Token: 0x06000F70 RID: 3952 RVA: 0x0002D63F File Offset: 0x0002B83F
		public TraceContextEventArgs(ICollection records)
		{
			this._records = records;
		}

		/// <summary>Gets a collection of <see cref="T:System.Web.TraceContextRecord" /> messages that are associated with the current request.</summary>
		/// <returns>A collection of trace records that are associated with the current request.</returns>
		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x06000F71 RID: 3953 RVA: 0x0002D64E File Offset: 0x0002B84E
		public ICollection TraceRecords
		{
			get
			{
				return this._records;
			}
		}

		// Token: 0x040005ED RID: 1517
		private ICollection _records;
	}
}
