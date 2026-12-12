using System;

namespace Google.Apis.Util
{
	/// <summary>Strategy interface to control back-off between retry attempts.</summary>
	// Token: 0x02000006 RID: 6
	public interface IBackOff
	{
		/// <summary>
		/// Gets the a time span to wait before next retry. If the current retry reached the maximum number of retries,
		/// the returned value is <see cref="F:System.TimeSpan.MinValue" />.
		/// </summary>
		// Token: 0x06000016 RID: 22
		TimeSpan GetNextBackOff(int currentRetry);

		/// <summary>Gets the maximum number of retries.</summary>
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000017 RID: 23
		int MaxNumOfRetries { get; }
	}
}
