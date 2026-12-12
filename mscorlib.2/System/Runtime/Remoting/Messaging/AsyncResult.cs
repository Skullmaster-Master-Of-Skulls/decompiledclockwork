using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;

namespace System.Runtime.Remoting.Messaging
{
	/// <summary>Encapsulates the results of an asynchronous operation on a delegate.</summary>
	// Token: 0x02000828 RID: 2088
	[ComVisible(true)]
	public class AsyncResult : IAsyncResult, IMessageSink
	{
		// Token: 0x0600593F RID: 22847 RVA: 0x001392CE File Offset: 0x001374CE
		[SecurityCritical]
		internal AsyncResult(Message m)
		{
			m.GetAsyncBeginInfo(out this._acbd, out this._asyncState);
			this._asyncDelegate = (Delegate)m.GetThisPtr();
		}

		/// <summary>Gets a value indicating whether the server has completed the call.</summary>
		/// <returns>
		///   <see langword="true" /> after the server has completed the call; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000F04 RID: 3844
		// (get) Token: 0x06005940 RID: 22848 RVA: 0x001392F9 File Offset: 0x001374F9
		public virtual bool IsCompleted
		{
			get
			{
				return this._isCompleted;
			}
		}

		/// <summary>Gets the delegate object on which the asynchronous call was invoked.</summary>
		/// <returns>The delegate object on which the asynchronous call was invoked.</returns>
		// Token: 0x17000F05 RID: 3845
		// (get) Token: 0x06005941 RID: 22849 RVA: 0x00139301 File Offset: 0x00137501
		public virtual object AsyncDelegate
		{
			get
			{
				return this._asyncDelegate;
			}
		}

		/// <summary>Gets the object provided as the last parameter of a <see langword="BeginInvoke" /> method call.</summary>
		/// <returns>The object provided as the last parameter of a <see langword="BeginInvoke" /> method call.</returns>
		// Token: 0x17000F06 RID: 3846
		// (get) Token: 0x06005942 RID: 22850 RVA: 0x00139309 File Offset: 0x00137509
		public virtual object AsyncState
		{
			get
			{
				return this._asyncState;
			}
		}

		/// <summary>Gets a value indicating whether the <see langword="BeginInvoke" /> call completed synchronously.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see langword="BeginInvoke" /> call completed synchronously; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000F07 RID: 3847
		// (get) Token: 0x06005943 RID: 22851 RVA: 0x00139311 File Offset: 0x00137511
		public virtual bool CompletedSynchronously
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets or sets a value indicating whether <see langword="EndInvoke" /> has been called on the current <see cref="T:System.Runtime.Remoting.Messaging.AsyncResult" />.</summary>
		/// <returns>
		///   <see langword="true" /> if <see langword="EndInvoke" /> has been called on the current <see cref="T:System.Runtime.Remoting.Messaging.AsyncResult" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000F08 RID: 3848
		// (get) Token: 0x06005944 RID: 22852 RVA: 0x00139314 File Offset: 0x00137514
		// (set) Token: 0x06005945 RID: 22853 RVA: 0x0013931C File Offset: 0x0013751C
		public bool EndInvokeCalled
		{
			get
			{
				return this._endInvokeCalled;
			}
			set
			{
				this._endInvokeCalled = value;
			}
		}

		// Token: 0x06005946 RID: 22854 RVA: 0x00139328 File Offset: 0x00137528
		private void FaultInWaitHandle()
		{
			lock (this)
			{
				if (this._AsyncWaitHandle == null)
				{
					this._AsyncWaitHandle = new ManualResetEvent(false);
				}
			}
		}

		/// <summary>Gets a <see cref="T:System.Threading.WaitHandle" /> that encapsulates Win32 synchronization handles, and allows the implementation of various synchronization schemes.</summary>
		/// <returns>A <see cref="T:System.Threading.WaitHandle" /> that encapsulates Win32 synchronization handles, and allows the implementation of various synchronization schemes.</returns>
		// Token: 0x17000F09 RID: 3849
		// (get) Token: 0x06005947 RID: 22855 RVA: 0x00139374 File Offset: 0x00137574
		public virtual WaitHandle AsyncWaitHandle
		{
			get
			{
				this.FaultInWaitHandle();
				return this._AsyncWaitHandle;
			}
		}

		/// <summary>Sets an <see cref="T:System.Runtime.Remoting.Messaging.IMessageCtrl" /> for the current remote method call, which provides a way to control asynchronous messages after they have been dispatched.</summary>
		/// <param name="mc">The <see cref="T:System.Runtime.Remoting.Messaging.IMessageCtrl" /> for the current remote method call.</param>
		// Token: 0x06005948 RID: 22856 RVA: 0x00139382 File Offset: 0x00137582
		public virtual void SetMessageCtrl(IMessageCtrl mc)
		{
			this._mc = mc;
		}

		/// <summary>Synchronously processes a response message returned by a method call on a remote object.</summary>
		/// <param name="msg">A response message to a method call on a remote object.</param>
		/// <returns>Returns <see langword="null" />.</returns>
		// Token: 0x06005949 RID: 22857 RVA: 0x0013938C File Offset: 0x0013758C
		[SecurityCritical]
		public virtual IMessage SyncProcessMessage(IMessage msg)
		{
			if (msg == null)
			{
				this._replyMsg = new ReturnMessage(new RemotingException(Environment.GetResourceString("Remoting_NullMessage")), new ErrorMessage());
			}
			else if (!(msg is IMethodReturnMessage))
			{
				this._replyMsg = new ReturnMessage(new RemotingException(Environment.GetResourceString("Remoting_Message_BadType")), new ErrorMessage());
			}
			else
			{
				this._replyMsg = msg;
			}
			this._isCompleted = true;
			this.FaultInWaitHandle();
			this._AsyncWaitHandle.Set();
			if (this._acbd != null)
			{
				this._acbd(this);
			}
			return null;
		}

		/// <summary>Implements the <see cref="T:System.Runtime.Remoting.Messaging.IMessageSink" /> interface.</summary>
		/// <param name="msg">The request <see cref="T:System.Runtime.Remoting.Messaging.IMessage" /> interface.</param>
		/// <param name="replySink">The response <see cref="T:System.Runtime.Remoting.Messaging.IMessageSink" /> interface.</param>
		/// <returns>No value is returned.</returns>
		// Token: 0x0600594A RID: 22858 RVA: 0x0013941B File Offset: 0x0013761B
		[SecurityCritical]
		public virtual IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_Method"));
		}

		/// <summary>Gets the next message sink in the sink chain.</summary>
		/// <returns>An <see cref="T:System.Runtime.Remoting.Messaging.IMessageSink" /> interface that represents the next message sink in the sink chain.</returns>
		// Token: 0x17000F0A RID: 3850
		// (get) Token: 0x0600594B RID: 22859 RVA: 0x0013942C File Offset: 0x0013762C
		public IMessageSink NextSink
		{
			[SecurityCritical]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the response message for the asynchronous call.</summary>
		/// <returns>A remoting message that should represent a response to a method call on a remote object.</returns>
		// Token: 0x0600594C RID: 22860 RVA: 0x0013942F File Offset: 0x0013762F
		public virtual IMessage GetReplyMessage()
		{
			return this._replyMsg;
		}

		// Token: 0x0400284A RID: 10314
		private IMessageCtrl _mc;

		// Token: 0x0400284B RID: 10315
		private AsyncCallback _acbd;

		// Token: 0x0400284C RID: 10316
		private IMessage _replyMsg;

		// Token: 0x0400284D RID: 10317
		private bool _isCompleted;

		// Token: 0x0400284E RID: 10318
		private bool _endInvokeCalled;

		// Token: 0x0400284F RID: 10319
		private ManualResetEvent _AsyncWaitHandle;

		// Token: 0x04002850 RID: 10320
		private Delegate _asyncDelegate;

		// Token: 0x04002851 RID: 10321
		private object _asyncState;
	}
}
