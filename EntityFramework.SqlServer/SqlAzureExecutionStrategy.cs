using System;
using System.Data.Entity.Infrastructure;

namespace System.Data.Entity.SqlServer
{
	/// <summary>
	/// An <see cref="T:System.Data.Entity.Infrastructure.IDbExecutionStrategy" /> that retries actions that throw exceptions caused by SQL Azure transient failures.
	/// </summary>
	/// <remarks>
	/// This execution strategy will retry the operation on <see cref="T:System.TimeoutException" /> and <see cref="T:System.Data.SqlClient.SqlException" />
	/// if the <see cref="P:System.Data.SqlClient.SqlException.Errors" /> contains any of the following error numbers:
	/// 40613, 40501, 40197, 10929, 10928, 10060, 10054, 10053, 233, 64 and 20
	/// </remarks>
	// Token: 0x02000018 RID: 24
	public class SqlAzureExecutionStrategy : DbExecutionStrategy
	{
		/// <summary>
		/// Creates a new instance of <see cref="T:System.Data.Entity.SqlServer.SqlAzureExecutionStrategy" />.
		/// </summary>
		/// <remarks>
		/// The default retry limit is 5, which means that the total amount of time spent between retries is 26 seconds plus the random factor.
		/// </remarks>
		// Token: 0x060000F9 RID: 249 RVA: 0x00004C61 File Offset: 0x00002E61
		public SqlAzureExecutionStrategy()
		{
		}

		/// <summary>
		/// Creates a new instance of <see cref="T:System.Data.Entity.SqlServer.SqlAzureExecutionStrategy" /> with the specified limits for
		/// number of retries and the delay between retries.
		/// </summary>
		/// <param name="maxRetryCount"> The maximum number of retry attempts. </param>
		/// <param name="maxDelay"> The maximum delay in milliseconds between retries. </param>
		// Token: 0x060000FA RID: 250 RVA: 0x00004C69 File Offset: 0x00002E69
		public SqlAzureExecutionStrategy(int maxRetryCount, TimeSpan maxDelay)
			: base(maxRetryCount, maxDelay)
		{
		}

		/// <inheritdoc />
		// Token: 0x060000FB RID: 251 RVA: 0x00004C73 File Offset: 0x00002E73
		protected override bool ShouldRetryOn(Exception exception)
		{
			return SqlAzureRetriableExceptionDetector.ShouldRetryOn(exception);
		}
	}
}
