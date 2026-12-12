using System;
using System.Diagnostics;
using System.Threading;

namespace System.Net
{
	// Token: 0x020001BC RID: 444
	internal class LazyAsyncResult : IAsyncResult
	{
		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06001144 RID: 4420 RVA: 0x0005E360 File Offset: 0x0005C560
		private static LazyAsyncResult.ThreadContext CurrentThreadContext
		{
			get
			{
				LazyAsyncResult.ThreadContext threadContext = LazyAsyncResult.t_ThreadContext;
				if (threadContext == null)
				{
					threadContext = new LazyAsyncResult.ThreadContext();
					LazyAsyncResult.t_ThreadContext = threadContext;
				}
				return threadContext;
			}
		}

		// Token: 0x06001145 RID: 4421 RVA: 0x0005E383 File Offset: 0x0005C583
		internal LazyAsyncResult(object myObject, object myState, AsyncCallback myCallBack)
		{
			this.m_AsyncObject = myObject;
			this.m_AsyncState = myState;
			this.m_AsyncCallback = myCallBack;
			this.m_Result = DBNull.Value;
		}

		// Token: 0x06001146 RID: 4422 RVA: 0x0005E3AB File Offset: 0x0005C5AB
		internal LazyAsyncResult(object myObject, object myState, AsyncCallback myCallBack, object result)
		{
			this.m_AsyncObject = myObject;
			this.m_AsyncState = myState;
			this.m_AsyncCallback = myCallBack;
			this.m_Result = result;
			this.m_IntCompleted = 1;
			if (this.m_AsyncCallback != null)
			{
				this.m_AsyncCallback(this);
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06001147 RID: 4423 RVA: 0x0005E3EB File Offset: 0x0005C5EB
		internal object AsyncObject
		{
			get
			{
				return this.m_AsyncObject;
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06001148 RID: 4424 RVA: 0x0005E3F3 File Offset: 0x0005C5F3
		public object AsyncState
		{
			get
			{
				return this.m_AsyncState;
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06001149 RID: 4425 RVA: 0x0005E3FB File Offset: 0x0005C5FB
		// (set) Token: 0x0600114A RID: 4426 RVA: 0x0005E403 File Offset: 0x0005C603
		protected AsyncCallback AsyncCallback
		{
			get
			{
				return this.m_AsyncCallback;
			}
			set
			{
				this.m_AsyncCallback = value;
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x0600114B RID: 4427 RVA: 0x0005E40C File Offset: 0x0005C60C
		public WaitHandle AsyncWaitHandle
		{
			get
			{
				this.m_UserEvent = true;
				if (this.m_IntCompleted == 0)
				{
					Interlocked.CompareExchange(ref this.m_IntCompleted, int.MinValue, 0);
				}
				ManualResetEvent manualResetEvent = (ManualResetEvent)this.m_Event;
				while (manualResetEvent == null)
				{
					this.LazilyCreateEvent(out manualResetEvent);
				}
				return manualResetEvent;
			}
		}

		// Token: 0x0600114C RID: 4428 RVA: 0x0005E458 File Offset: 0x0005C658
		private bool LazilyCreateEvent(out ManualResetEvent waitHandle)
		{
			waitHandle = new ManualResetEvent(false);
			bool flag;
			try
			{
				if (Interlocked.CompareExchange(ref this.m_Event, waitHandle, null) == null)
				{
					if (this.InternalPeekCompleted)
					{
						waitHandle.Set();
					}
					flag = true;
				}
				else
				{
					waitHandle.Close();
					waitHandle = (ManualResetEvent)this.m_Event;
					flag = false;
				}
			}
			catch
			{
				this.m_Event = null;
				if (waitHandle != null)
				{
					waitHandle.Close();
				}
				throw;
			}
			return flag;
		}

		// Token: 0x0600114D RID: 4429 RVA: 0x0005E4D0 File Offset: 0x0005C6D0
		[Conditional("DEBUG")]
		protected void DebugProtectState(bool protect)
		{
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x0600114E RID: 4430 RVA: 0x0005E4D4 File Offset: 0x0005C6D4
		public bool CompletedSynchronously
		{
			get
			{
				int num = this.m_IntCompleted;
				if (num == 0)
				{
					num = Interlocked.CompareExchange(ref this.m_IntCompleted, int.MinValue, 0);
				}
				return num > 0;
			}
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x0600114F RID: 4431 RVA: 0x0005E504 File Offset: 0x0005C704
		public bool IsCompleted
		{
			get
			{
				int num = this.m_IntCompleted;
				if (num == 0)
				{
					num = Interlocked.CompareExchange(ref this.m_IntCompleted, int.MinValue, 0);
				}
				return (num & int.MaxValue) != 0;
			}
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06001150 RID: 4432 RVA: 0x0005E537 File Offset: 0x0005C737
		internal bool InternalPeekCompleted
		{
			get
			{
				return (this.m_IntCompleted & int.MaxValue) != 0;
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06001151 RID: 4433 RVA: 0x0005E548 File Offset: 0x0005C748
		// (set) Token: 0x06001152 RID: 4434 RVA: 0x0005E55F File Offset: 0x0005C75F
		internal object Result
		{
			get
			{
				if (this.m_Result != DBNull.Value)
				{
					return this.m_Result;
				}
				return null;
			}
			set
			{
				this.m_Result = value;
			}
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06001153 RID: 4435 RVA: 0x0005E568 File Offset: 0x0005C768
		// (set) Token: 0x06001154 RID: 4436 RVA: 0x0005E570 File Offset: 0x0005C770
		internal bool EndCalled
		{
			get
			{
				return this.m_EndCalled;
			}
			set
			{
				this.m_EndCalled = value;
			}
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06001155 RID: 4437 RVA: 0x0005E579 File Offset: 0x0005C779
		// (set) Token: 0x06001156 RID: 4438 RVA: 0x0005E581 File Offset: 0x0005C781
		internal int ErrorCode
		{
			get
			{
				return this.m_ErrorCode;
			}
			set
			{
				this.m_ErrorCode = value;
			}
		}

		// Token: 0x06001157 RID: 4439 RVA: 0x0005E58C File Offset: 0x0005C78C
		protected void ProtectedInvokeCallback(object result, IntPtr userToken)
		{
			if (result == DBNull.Value)
			{
				throw new ArgumentNullException("result");
			}
			if ((this.m_IntCompleted & 2147483647) == 0 && (Interlocked.Increment(ref this.m_IntCompleted) & 2147483647) == 1)
			{
				if (this.m_Result == DBNull.Value)
				{
					this.m_Result = result;
				}
				ManualResetEvent manualResetEvent = (ManualResetEvent)this.m_Event;
				if (manualResetEvent != null)
				{
					try
					{
						manualResetEvent.Set();
					}
					catch (ObjectDisposedException)
					{
					}
				}
				this.Complete(userToken);
			}
		}

		// Token: 0x06001158 RID: 4440 RVA: 0x0005E614 File Offset: 0x0005C814
		internal void InvokeCallback(object result)
		{
			this.ProtectedInvokeCallback(result, IntPtr.Zero);
		}

		// Token: 0x06001159 RID: 4441 RVA: 0x0005E622 File Offset: 0x0005C822
		internal void InvokeCallback()
		{
			this.ProtectedInvokeCallback(null, IntPtr.Zero);
		}

		// Token: 0x0600115A RID: 4442 RVA: 0x0005E630 File Offset: 0x0005C830
		protected virtual void Complete(IntPtr userToken)
		{
			bool flag = false;
			LazyAsyncResult.ThreadContext currentThreadContext = LazyAsyncResult.CurrentThreadContext;
			try
			{
				currentThreadContext.m_NestedIOCount++;
				if (this.m_AsyncCallback != null)
				{
					if (currentThreadContext.m_NestedIOCount >= 50)
					{
						ThreadPool.QueueUserWorkItem(new WaitCallback(this.WorkerThreadComplete));
						flag = true;
					}
					else
					{
						this.m_AsyncCallback(this);
					}
				}
			}
			finally
			{
				currentThreadContext.m_NestedIOCount--;
				if (!flag)
				{
					this.Cleanup();
				}
			}
		}

		// Token: 0x0600115B RID: 4443 RVA: 0x0005E6B4 File Offset: 0x0005C8B4
		private void WorkerThreadComplete(object state)
		{
			try
			{
				this.m_AsyncCallback(this);
			}
			finally
			{
				this.Cleanup();
			}
		}

		// Token: 0x0600115C RID: 4444 RVA: 0x0005E6E8 File Offset: 0x0005C8E8
		protected virtual void Cleanup()
		{
		}

		// Token: 0x0600115D RID: 4445 RVA: 0x0005E6EA File Offset: 0x0005C8EA
		internal object InternalWaitForCompletion()
		{
			return this.WaitForCompletion(true);
		}

		// Token: 0x0600115E RID: 4446 RVA: 0x0005E6F4 File Offset: 0x0005C8F4
		private object WaitForCompletion(bool snap)
		{
			ManualResetEvent manualResetEvent = null;
			bool flag = false;
			if (!(snap ? this.IsCompleted : this.InternalPeekCompleted))
			{
				manualResetEvent = (ManualResetEvent)this.m_Event;
				if (manualResetEvent == null)
				{
					flag = this.LazilyCreateEvent(out manualResetEvent);
				}
			}
			if (manualResetEvent == null)
			{
				goto IL_0075;
			}
			try
			{
				manualResetEvent.WaitOne(-1, false);
				goto IL_0075;
			}
			catch (ObjectDisposedException)
			{
				goto IL_0075;
			}
			finally
			{
				if (flag && !this.m_UserEvent)
				{
					ManualResetEvent manualResetEvent2 = (ManualResetEvent)this.m_Event;
					this.m_Event = null;
					if (!this.m_UserEvent)
					{
						manualResetEvent2.Close();
					}
				}
			}
			IL_006F:
			Thread.SpinWait(1);
			IL_0075:
			if (this.m_Result != DBNull.Value)
			{
				return this.m_Result;
			}
			goto IL_006F;
		}

		// Token: 0x0600115F RID: 4447 RVA: 0x0005E7A8 File Offset: 0x0005C9A8
		internal void InternalCleanup()
		{
			if ((this.m_IntCompleted & 2147483647) == 0 && (Interlocked.Increment(ref this.m_IntCompleted) & 2147483647) == 1)
			{
				this.m_Result = null;
				this.Cleanup();
			}
		}

		// Token: 0x04001435 RID: 5173
		private const int c_HighBit = -2147483648;

		// Token: 0x04001436 RID: 5174
		private const int c_ForceAsyncCount = 50;

		// Token: 0x04001437 RID: 5175
		[ThreadStatic]
		private static LazyAsyncResult.ThreadContext t_ThreadContext;

		// Token: 0x04001438 RID: 5176
		private object m_AsyncObject;

		// Token: 0x04001439 RID: 5177
		private object m_AsyncState;

		// Token: 0x0400143A RID: 5178
		private AsyncCallback m_AsyncCallback;

		// Token: 0x0400143B RID: 5179
		private object m_Result;

		// Token: 0x0400143C RID: 5180
		private int m_ErrorCode;

		// Token: 0x0400143D RID: 5181
		private int m_IntCompleted;

		// Token: 0x0400143E RID: 5182
		private bool m_EndCalled;

		// Token: 0x0400143F RID: 5183
		private bool m_UserEvent;

		// Token: 0x04001440 RID: 5184
		private object m_Event;

		// Token: 0x0200074E RID: 1870
		private class ThreadContext
		{
			// Token: 0x040031E0 RID: 12768
			internal int m_NestedIOCount;
		}
	}
}
