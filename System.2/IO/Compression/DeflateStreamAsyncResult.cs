using System;
using System.Threading;

namespace System.IO.Compression
{
	// Token: 0x02000426 RID: 1062
	internal class DeflateStreamAsyncResult : IAsyncResult
	{
		// Token: 0x060027CC RID: 10188 RVA: 0x000B710A File Offset: 0x000B530A
		public DeflateStreamAsyncResult(object asyncObject, object asyncState, AsyncCallback asyncCallback, byte[] buffer, int offset, int count)
		{
			this.buffer = buffer;
			this.offset = offset;
			this.count = count;
			this.m_CompletedSynchronously = true;
			this.m_AsyncObject = asyncObject;
			this.m_AsyncState = asyncState;
			this.m_AsyncCallback = asyncCallback;
		}

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x060027CD RID: 10189 RVA: 0x000B7146 File Offset: 0x000B5346
		public object AsyncState
		{
			get
			{
				return this.m_AsyncState;
			}
		}

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x060027CE RID: 10190 RVA: 0x000B7150 File Offset: 0x000B5350
		public WaitHandle AsyncWaitHandle
		{
			get
			{
				int completed = this.m_Completed;
				if (this.m_Event == null)
				{
					Interlocked.CompareExchange(ref this.m_Event, new ManualResetEvent(completed != 0), null);
				}
				ManualResetEvent manualResetEvent = (ManualResetEvent)this.m_Event;
				if (completed == 0 && this.m_Completed != 0)
				{
					manualResetEvent.Set();
				}
				return manualResetEvent;
			}
		}

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x060027CF RID: 10191 RVA: 0x000B71A1 File Offset: 0x000B53A1
		public bool CompletedSynchronously
		{
			get
			{
				return this.m_CompletedSynchronously;
			}
		}

		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x060027D0 RID: 10192 RVA: 0x000B71A9 File Offset: 0x000B53A9
		public bool IsCompleted
		{
			get
			{
				return this.m_Completed != 0;
			}
		}

		// Token: 0x170009D1 RID: 2513
		// (get) Token: 0x060027D1 RID: 10193 RVA: 0x000B71B4 File Offset: 0x000B53B4
		internal object Result
		{
			get
			{
				return this.m_Result;
			}
		}

		// Token: 0x060027D2 RID: 10194 RVA: 0x000B71BC File Offset: 0x000B53BC
		internal void Close()
		{
			if (this.m_Event != null)
			{
				((ManualResetEvent)this.m_Event).Close();
			}
		}

		// Token: 0x060027D3 RID: 10195 RVA: 0x000B71D6 File Offset: 0x000B53D6
		internal void InvokeCallback(bool completedSynchronously, object result)
		{
			this.Complete(completedSynchronously, result);
		}

		// Token: 0x060027D4 RID: 10196 RVA: 0x000B71E0 File Offset: 0x000B53E0
		internal void InvokeCallback(object result)
		{
			this.Complete(result);
		}

		// Token: 0x060027D5 RID: 10197 RVA: 0x000B71E9 File Offset: 0x000B53E9
		private void Complete(bool completedSynchronously, object result)
		{
			this.m_CompletedSynchronously = completedSynchronously;
			this.Complete(result);
		}

		// Token: 0x060027D6 RID: 10198 RVA: 0x000B71FC File Offset: 0x000B53FC
		private void Complete(object result)
		{
			this.m_Result = result;
			Interlocked.Increment(ref this.m_Completed);
			if (this.m_Event != null)
			{
				((ManualResetEvent)this.m_Event).Set();
			}
			if (Interlocked.Increment(ref this.m_InvokedCallback) == 1 && this.m_AsyncCallback != null)
			{
				this.m_AsyncCallback(this);
			}
		}

		// Token: 0x04002187 RID: 8583
		public byte[] buffer;

		// Token: 0x04002188 RID: 8584
		public int offset;

		// Token: 0x04002189 RID: 8585
		public int count;

		// Token: 0x0400218A RID: 8586
		public bool isWrite;

		// Token: 0x0400218B RID: 8587
		private object m_AsyncObject;

		// Token: 0x0400218C RID: 8588
		private object m_AsyncState;

		// Token: 0x0400218D RID: 8589
		private AsyncCallback m_AsyncCallback;

		// Token: 0x0400218E RID: 8590
		private object m_Result;

		// Token: 0x0400218F RID: 8591
		internal bool m_CompletedSynchronously;

		// Token: 0x04002190 RID: 8592
		private int m_InvokedCallback;

		// Token: 0x04002191 RID: 8593
		private int m_Completed;

		// Token: 0x04002192 RID: 8594
		private object m_Event;
	}
}
