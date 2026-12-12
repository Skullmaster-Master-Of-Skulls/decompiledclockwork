using System;

namespace Google.Apis.Util
{
	/// <summary>
	/// Implementation of <see cref="T:Google.Apis.Util.IBackOff" /> that increases the back-off period for each retry attempt using a 
	/// randomization function that grows exponentially. In addition, it also adds a randomize number of milliseconds 
	/// for each attempt.
	/// </summary>
	// Token: 0x02000005 RID: 5
	public class ExponentialBackOff : IBackOff
	{
		/// <summary>
		/// Gets the delta time span used to generate a random milliseconds to add to the next back-off.
		/// If the value is <see cref="F:System.TimeSpan.Zero" /> then the generated back-off will be exactly 1, 2, 4,
		/// 8, 16, etc. seconds. A valid value is between zero and one second. The default value is 250ms, which means
		/// that the generated back-off will be [0.75-1.25]sec, [1.75-2.25]sec, [3.75-4.25]sec, and so on.
		/// </summary>
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000011 RID: 17 RVA: 0x000020F6 File Offset: 0x000002F6
		public TimeSpan DeltaBackOff
		{
			get
			{
				return this.deltaBackOff;
			}
		}

		/// <summary>Gets the maximum number of retries. Default value is <c>10</c>.</summary>
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000020FE File Offset: 0x000002FE
		public int MaxNumOfRetries
		{
			get
			{
				return this.maxNumOfRetries;
			}
		}

		/// <summary>Constructs a new exponential back-off with default values.</summary>
		// Token: 0x06000013 RID: 19 RVA: 0x00002106 File Offset: 0x00000306
		public ExponentialBackOff()
			: this(TimeSpan.FromMilliseconds(250.0), 10)
		{
		}

		/// <summary>Constructs a new exponential back-off with the given delta and maximum retries.</summary>
		// Token: 0x06000014 RID: 20 RVA: 0x00002120 File Offset: 0x00000320
		public ExponentialBackOff(TimeSpan deltaBackOff, int maximumNumOfRetries = 10)
		{
			if (deltaBackOff < TimeSpan.Zero || deltaBackOff > TimeSpan.FromSeconds(1.0))
			{
				throw new ArgumentOutOfRangeException("deltaBackOff");
			}
			if (maximumNumOfRetries < 0 || maximumNumOfRetries > 20)
			{
				throw new ArgumentOutOfRangeException("deltaBackOff");
			}
			this.deltaBackOff = deltaBackOff;
			this.maxNumOfRetries = maximumNumOfRetries;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002190 File Offset: 0x00000390
		public TimeSpan GetNextBackOff(int currentRetry)
		{
			if (currentRetry <= 0)
			{
				throw new ArgumentOutOfRangeException("currentRetry");
			}
			if (currentRetry > this.MaxNumOfRetries)
			{
				return TimeSpan.MinValue;
			}
			double num = (double)this.random.Next((int)(this.DeltaBackOff.TotalMilliseconds * -1.0), (int)(this.DeltaBackOff.TotalMilliseconds * 1.0));
			return TimeSpan.FromMilliseconds((double)((int)(Math.Pow(2.0, (double)currentRetry - 1.0) * 1000.0 + num)));
		}

		/// <summary>The maximum allowed number of retries.</summary>
		// Token: 0x04000005 RID: 5
		private const int MaxAllowedNumRetries = 20;

		// Token: 0x04000006 RID: 6
		private readonly TimeSpan deltaBackOff;

		// Token: 0x04000007 RID: 7
		private readonly int maxNumOfRetries;

		/// <summary>The random instance which generates a random number to add the to next back-off.</summary>
		// Token: 0x04000008 RID: 8
		private Random random = new Random();
	}
}
