using System;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x02000040 RID: 64
	public class PreparingEnlistment : Enlistment
	{
		// Token: 0x060001E3 RID: 483 RVA: 0x00030704 File Offset: 0x0002FB04
		internal PreparingEnlistment(InternalEnlistment enlistment)
			: base(enlistment)
		{
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00030724 File Offset: 0x0002FB24
		public void Prepared()
		{
			if (global::System.Transactions.Diagnostics.DiagnosticTrace.Verbose)
			{
				global::System.Transactions.Diagnostics.MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "PreparingEnlistment.Prepared");
				global::System.Transactions.Diagnostics.EnlistmentCallbackPositiveTraceRecord.Trace(SR.GetString("TraceSourceLtm"), this.internalEnlistment.EnlistmentTraceId, global::System.Transactions.Diagnostics.EnlistmentCallback.Prepared);
			}
			lock (this.internalEnlistment.SyncRoot)
			{
				this.internalEnlistment.State.Prepared(this.internalEnlistment);
			}
			if (global::System.Transactions.Diagnostics.DiagnosticTrace.Verbose)
			{
				global::System.Transactions.Diagnostics.MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "PreparingEnlistment.Prepared");
			}
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x000307D4 File Offset: 0x0002FBD4
		public void ForceRollback()
		{
			if (global::System.Transactions.Diagnostics.DiagnosticTrace.Verbose)
			{
				global::System.Transactions.Diagnostics.MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "PreparingEnlistment.ForceRollback");
			}
			if (global::System.Transactions.Diagnostics.DiagnosticTrace.Warning)
			{
				global::System.Transactions.Diagnostics.EnlistmentCallbackNegativeTraceRecord.Trace(SR.GetString("TraceSourceLtm"), this.internalEnlistment.EnlistmentTraceId, global::System.Transactions.Diagnostics.EnlistmentCallback.ForceRollback);
			}
			lock (this.internalEnlistment.SyncRoot)
			{
				this.internalEnlistment.State.ForceRollback(this.internalEnlistment, null);
			}
			if (global::System.Transactions.Diagnostics.DiagnosticTrace.Verbose)
			{
				global::System.Transactions.Diagnostics.MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "PreparingEnlistment.ForceRollback");
			}
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00030894 File Offset: 0x0002FC94
		public void ForceRollback(Exception e)
		{
			if (global::System.Transactions.Diagnostics.DiagnosticTrace.Verbose)
			{
				global::System.Transactions.Diagnostics.MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "PreparingEnlistment.ForceRollback");
			}
			if (global::System.Transactions.Diagnostics.DiagnosticTrace.Warning)
			{
				global::System.Transactions.Diagnostics.EnlistmentCallbackNegativeTraceRecord.Trace(SR.GetString("TraceSourceLtm"), this.internalEnlistment.EnlistmentTraceId, global::System.Transactions.Diagnostics.EnlistmentCallback.ForceRollback);
			}
			lock (this.internalEnlistment.SyncRoot)
			{
				this.internalEnlistment.State.ForceRollback(this.internalEnlistment, e);
			}
			if (global::System.Transactions.Diagnostics.DiagnosticTrace.Verbose)
			{
				global::System.Transactions.Diagnostics.MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "PreparingEnlistment.ForceRollback");
			}
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00030954 File Offset: 0x0002FD54
		public byte[] RecoveryInformation()
		{
			if (global::System.Transactions.Diagnostics.DiagnosticTrace.Verbose)
			{
				global::System.Transactions.Diagnostics.MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "PreparingEnlistment.RecoveryInformation");
			}
			byte[] array;
			try
			{
				lock (this.internalEnlistment.SyncRoot)
				{
					array = this.internalEnlistment.State.RecoveryInformation(this.internalEnlistment);
				}
			}
			finally
			{
				if (global::System.Transactions.Diagnostics.DiagnosticTrace.Verbose)
				{
					global::System.Transactions.Diagnostics.MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "PreparingEnlistment.RecoveryInformation");
				}
			}
			return array;
		}
	}
}
