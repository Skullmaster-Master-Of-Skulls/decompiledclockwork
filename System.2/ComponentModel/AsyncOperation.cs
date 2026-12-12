using System;
using System.Security.Permissions;
using System.Threading;

namespace System.ComponentModel
{
	/// <summary>Tracks the lifetime of an asynchronous operation.</summary>
	// Token: 0x02000511 RID: 1297
	[global::__DynamicallyInvokable]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public sealed class AsyncOperation
	{
		// Token: 0x06003115 RID: 12565 RVA: 0x000DE50C File Offset: 0x000DC70C
		private AsyncOperation(object userSuppliedState, SynchronizationContext syncContext)
		{
			this.userSuppliedState = userSuppliedState;
			this.syncContext = syncContext;
			this.alreadyCompleted = false;
			this.syncContext.OperationStarted();
		}

		// Token: 0x06003116 RID: 12566 RVA: 0x000DE534 File Offset: 0x000DC734
		~AsyncOperation()
		{
			if (!this.alreadyCompleted && this.syncContext != null)
			{
				this.syncContext.OperationCompleted();
			}
		}

		/// <summary>Gets or sets an object used to uniquely identify an asynchronous operation.</summary>
		/// <returns>The state object passed to the asynchronous method invocation.</returns>
		// Token: 0x17000BFF RID: 3071
		// (get) Token: 0x06003117 RID: 12567 RVA: 0x000DE578 File Offset: 0x000DC778
		[global::__DynamicallyInvokable]
		public object UserSuppliedState
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.userSuppliedState;
			}
		}

		/// <summary>Gets the <see cref="T:System.Threading.SynchronizationContext" /> object that was passed to the constructor.</summary>
		/// <returns>The <see cref="T:System.Threading.SynchronizationContext" /> object that was passed to the constructor.</returns>
		// Token: 0x17000C00 RID: 3072
		// (get) Token: 0x06003118 RID: 12568 RVA: 0x000DE580 File Offset: 0x000DC780
		[global::__DynamicallyInvokable]
		public SynchronizationContext SynchronizationContext
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.syncContext;
			}
		}

		/// <summary>Invokes a delegate on the thread or context appropriate for the application model.</summary>
		/// <param name="d">A <see cref="T:System.Threading.SendOrPostCallback" /> object that wraps the delegate to be called when the operation ends.</param>
		/// <param name="arg">An argument for the delegate contained in the <paramref name="d" /> parameter.</param>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="M:System.ComponentModel.AsyncOperation.PostOperationCompleted(System.Threading.SendOrPostCallback,System.Object)" /> method has been called previously for this task.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="d" /> is <see langword="null" />.</exception>
		// Token: 0x06003119 RID: 12569 RVA: 0x000DE588 File Offset: 0x000DC788
		[global::__DynamicallyInvokable]
		public void Post(SendOrPostCallback d, object arg)
		{
			this.VerifyNotCompleted();
			this.VerifyDelegateNotNull(d);
			this.syncContext.Post(d, arg);
		}

		/// <summary>Ends the lifetime of an asynchronous operation.</summary>
		/// <param name="d">A <see cref="T:System.Threading.SendOrPostCallback" /> object that wraps the delegate to be called when the operation ends.</param>
		/// <param name="arg">An argument for the delegate contained in the <paramref name="d" /> parameter.</param>
		/// <exception cref="T:System.InvalidOperationException">
		///   <see cref="M:System.ComponentModel.AsyncOperation.OperationCompleted" /> has been called previously for this task.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="d" /> is <see langword="null" />.</exception>
		// Token: 0x0600311A RID: 12570 RVA: 0x000DE5A4 File Offset: 0x000DC7A4
		[global::__DynamicallyInvokable]
		public void PostOperationCompleted(SendOrPostCallback d, object arg)
		{
			this.Post(d, arg);
			this.OperationCompletedCore();
		}

		/// <summary>Ends the lifetime of an asynchronous operation.</summary>
		/// <exception cref="T:System.InvalidOperationException">
		///   <see cref="M:System.ComponentModel.AsyncOperation.OperationCompleted" /> has been called previously for this task.</exception>
		// Token: 0x0600311B RID: 12571 RVA: 0x000DE5B4 File Offset: 0x000DC7B4
		[global::__DynamicallyInvokable]
		public void OperationCompleted()
		{
			this.VerifyNotCompleted();
			this.OperationCompletedCore();
		}

		// Token: 0x0600311C RID: 12572 RVA: 0x000DE5C4 File Offset: 0x000DC7C4
		private void OperationCompletedCore()
		{
			try
			{
				this.syncContext.OperationCompleted();
			}
			finally
			{
				this.alreadyCompleted = true;
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x0600311D RID: 12573 RVA: 0x000DE5FC File Offset: 0x000DC7FC
		private void VerifyNotCompleted()
		{
			if (this.alreadyCompleted)
			{
				throw new InvalidOperationException(SR.GetString("Async_OperationAlreadyCompleted"));
			}
		}

		// Token: 0x0600311E RID: 12574 RVA: 0x000DE616 File Offset: 0x000DC816
		private void VerifyDelegateNotNull(SendOrPostCallback d)
		{
			if (d == null)
			{
				throw new ArgumentNullException(SR.GetString("Async_NullDelegate"), "d");
			}
		}

		// Token: 0x0600311F RID: 12575 RVA: 0x000DE630 File Offset: 0x000DC830
		internal static AsyncOperation CreateOperation(object userSuppliedState, SynchronizationContext syncContext)
		{
			return new AsyncOperation(userSuppliedState, syncContext);
		}

		// Token: 0x040028F0 RID: 10480
		private SynchronizationContext syncContext;

		// Token: 0x040028F1 RID: 10481
		private object userSuppliedState;

		// Token: 0x040028F2 RID: 10482
		private bool alreadyCompleted;
	}
}
