using System;
using System.EnterpriseServices;

namespace System.Web.Util
{
	/// <summary>Provides a way to wrap a callback method within a transaction boundary.</summary>
	// Token: 0x02000227 RID: 551
	public class Transactions
	{
		/// <summary>Wraps a specified transaction support around a callback method.</summary>
		/// <param name="callback">The <see cref="T:System.Web.Util.TransactedCallback" /> to be run under the specified transaction support.</param>
		/// <param name="mode">The <see cref="T:System.EnterpriseServices.TransactionOption" /> that specifies the transaction support for the delegate.</param>
		/// <exception cref="T:System.PlatformNotSupportedException">The operating system is not Windows NT or later.</exception>
		/// <exception cref="T:System.Web.HttpException">The transacted code cannot be executed.</exception>
		// Token: 0x06001A42 RID: 6722 RVA: 0x000522D0 File Offset: 0x000504D0
		public static void InvokeTransacted(TransactedCallback callback, TransactionOption mode)
		{
			bool flag = false;
			Transactions.InvokeTransacted(callback, mode, ref flag);
		}

		/// <summary>Wraps a specified transaction support around a callback method and indicates whether the transaction aborted.</summary>
		/// <param name="callback">The <see cref="T:System.Web.Util.TransactedCallback" /> to be run under the specified transaction support.</param>
		/// <param name="mode">The <see cref="T:System.EnterpriseServices.TransactionOption" /> that specifies the transaction support for the delegate.</param>
		/// <param name="transactionAborted">The reference parameter that returns <see langword="true" /> if the transaction was aborted during the callback method; otherwise, <see langword="false" />. </param>
		/// <exception cref="T:System.PlatformNotSupportedException">The operating system is not Windows NT or later.</exception>
		/// <exception cref="T:System.Web.HttpException">The transacted code cannot be executed.</exception>
		// Token: 0x06001A43 RID: 6723 RVA: 0x000522E8 File Offset: 0x000504E8
		public static void InvokeTransacted(TransactedCallback callback, TransactionOption mode, ref bool transactionAborted)
		{
			HttpRuntime.CheckAspNetHostingPermission(AspNetHostingPermissionLevel.Medium, "Transaction_not_supported_in_low_trust");
			bool flag = false;
			if (Environment.OSVersion.Platform != PlatformID.Win32NT || Environment.OSVersion.Version.Major <= 4)
			{
				throw new PlatformNotSupportedException(SR.GetString("RequiresNT"));
			}
			if (mode == TransactionOption.Disabled)
			{
				flag = true;
			}
			if (flag)
			{
				callback();
				transactionAborted = false;
				return;
			}
			Transactions.TransactedInvocation transactedInvocation = new Transactions.TransactedInvocation(callback);
			TransactedExecCallback transactedExecCallback = new TransactedExecCallback(transactedInvocation.ExecuteTransactedCode);
			PerfCounters.IncrementCounter(AppPerfCounter.TRANSACTIONS_PENDING);
			int num;
			try
			{
				num = UnsafeNativeMethods.TransactManagedCallback(transactedExecCallback, (int)mode);
			}
			finally
			{
				PerfCounters.DecrementCounter(AppPerfCounter.TRANSACTIONS_PENDING);
			}
			if (transactedInvocation.Error != null)
			{
				throw new HttpException(null, transactedInvocation.Error);
			}
			PerfCounters.IncrementCounter(AppPerfCounter.TRANSACTIONS_TOTAL);
			if (num == 1)
			{
				PerfCounters.IncrementCounter(AppPerfCounter.TRANSACTIONS_COMMITTED);
				transactionAborted = false;
				return;
			}
			if (num == 0)
			{
				PerfCounters.IncrementCounter(AppPerfCounter.TRANSACTIONS_ABORTED);
				transactionAborted = true;
				return;
			}
			throw new HttpException(SR.GetString("Cannot_execute_transacted_code"));
		}

		// Token: 0x0200094C RID: 2380
		internal class Utils
		{
			// Token: 0x06006991 RID: 27025 RVA: 0x000030B5 File Offset: 0x000012B5
			private Utils()
			{
			}

			// Token: 0x17001D23 RID: 7459
			// (get) Token: 0x06006992 RID: 27026 RVA: 0x00177438 File Offset: 0x00175638
			internal static bool IsInTransaction
			{
				get
				{
					bool flag = false;
					try
					{
						flag = ContextUtil.IsInTransaction;
					}
					catch
					{
					}
					return flag;
				}
			}

			// Token: 0x17001D24 RID: 7460
			// (get) Token: 0x06006993 RID: 27027 RVA: 0x00177464 File Offset: 0x00175664
			internal static bool AbortPending
			{
				get
				{
					bool flag = false;
					try
					{
						if (ContextUtil.MyTransactionVote == TransactionVote.Abort)
						{
							flag = true;
						}
					}
					catch
					{
					}
					return flag;
				}
			}
		}

		// Token: 0x0200094D RID: 2381
		internal class TransactedInvocation
		{
			// Token: 0x06006994 RID: 27028 RVA: 0x00177494 File Offset: 0x00175694
			internal TransactedInvocation(TransactedCallback callback)
			{
				this._callback = callback;
			}

			// Token: 0x06006995 RID: 27029 RVA: 0x001774A4 File Offset: 0x001756A4
			internal int ExecuteTransactedCode()
			{
				TransactedExecState transactedExecState = TransactedExecState.CommitPending;
				try
				{
					this._callback();
					if (Transactions.Utils.AbortPending)
					{
						transactedExecState = TransactedExecState.AbortPending;
					}
				}
				catch (Exception ex)
				{
					this._error = ex;
					transactedExecState = TransactedExecState.Error;
				}
				return (int)transactedExecState;
			}

			// Token: 0x17001D25 RID: 7461
			// (get) Token: 0x06006996 RID: 27030 RVA: 0x001774E8 File Offset: 0x001756E8
			internal Exception Error
			{
				get
				{
					return this._error;
				}
			}

			// Token: 0x040037CF RID: 14287
			private TransactedCallback _callback;

			// Token: 0x040037D0 RID: 14288
			private Exception _error;
		}
	}
}
