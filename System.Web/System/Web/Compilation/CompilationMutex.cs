using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x02000831 RID: 2097
	internal sealed class CompilationMutex : IDisposable
	{
		// Token: 0x06006403 RID: 25603 RVA: 0x0015EA14 File Offset: 0x0015CC14
		internal CompilationMutex(string name, string comment)
		{
			string text = (string)Misc.GetAspNetRegValue("CompilationMutexName", null, null);
			if (text != null)
			{
				this._name = string.Concat(new string[] { this._name, "Global\\", name, "-", text });
			}
			else
			{
				this._name = this._name + "Local\\" + name;
			}
			this._comment = comment;
			this._mutexHandle = new HandleRef(this, UnsafeNativeMethods.InstrumentedMutexCreate(this._name));
			if (this._mutexHandle.Handle == IntPtr.Zero)
			{
				throw new InvalidOperationException(SR.GetString("CompilationMutex_Create"));
			}
		}

		// Token: 0x06006404 RID: 25604 RVA: 0x0015EACC File Offset: 0x0015CCCC
		~CompilationMutex()
		{
			this.Close();
		}

		// Token: 0x06006405 RID: 25605 RVA: 0x0015EAF8 File Offset: 0x0015CCF8
		void IDisposable.Dispose()
		{
			this.Close();
			GC.SuppressFinalize(this);
		}

		// Token: 0x06006406 RID: 25606 RVA: 0x0015EB06 File Offset: 0x0015CD06
		internal void Close()
		{
			if (this._mutexHandle.Handle != IntPtr.Zero)
			{
				UnsafeNativeMethods.InstrumentedMutexDelete(this._mutexHandle);
				this._mutexHandle = new HandleRef(this, IntPtr.Zero);
			}
		}

		// Token: 0x06006407 RID: 25607 RVA: 0x0015EB3C File Offset: 0x0015CD3C
		internal void WaitOne()
		{
			if (this._mutexHandle.Handle == IntPtr.Zero)
			{
				throw new InvalidOperationException(SR.GetString("CompilationMutex_Null"));
			}
			for (;;)
			{
				int lockStatus = this._lockStatus;
				if (lockStatus == -1 || this._draining)
				{
					break;
				}
				if (Interlocked.CompareExchange(ref this._lockStatus, lockStatus + 1, lockStatus) == lockStatus)
				{
					goto Block_3;
				}
			}
			throw new InvalidOperationException(SR.GetString("CompilationMutex_Drained"));
			Block_3:
			if (UnsafeNativeMethods.InstrumentedMutexGetLock(this._mutexHandle, -1) == -1)
			{
				Interlocked.Decrement(ref this._lockStatus);
				throw new InvalidOperationException(SR.GetString("CompilationMutex_Failed"));
			}
		}

		// Token: 0x06006408 RID: 25608 RVA: 0x0015EBD0 File Offset: 0x0015CDD0
		internal void ReleaseMutex()
		{
			if (this._mutexHandle.Handle == IntPtr.Zero)
			{
				throw new InvalidOperationException(SR.GetString("CompilationMutex_Null"));
			}
			if (UnsafeNativeMethods.InstrumentedMutexReleaseLock(this._mutexHandle) != 0)
			{
				Interlocked.Decrement(ref this._lockStatus);
			}
		}

		// Token: 0x17001C39 RID: 7225
		// (get) Token: 0x06006409 RID: 25609 RVA: 0x0015EC1D File Offset: 0x0015CE1D
		private string MutexDebugName
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x040033CC RID: 13260
		private string _name;

		// Token: 0x040033CD RID: 13261
		private string _comment;

		// Token: 0x040033CE RID: 13262
		private HandleRef _mutexHandle;

		// Token: 0x040033CF RID: 13263
		private int _lockStatus;

		// Token: 0x040033D0 RID: 13264
		private bool _draining;
	}
}
