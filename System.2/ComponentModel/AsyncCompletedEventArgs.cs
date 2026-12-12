using System;
using System.Reflection;
using System.Security.Permissions;

namespace System.ComponentModel
{
	/// <summary>Provides data for the MethodName<see langword="Completed" /> event.</summary>
	// Token: 0x0200050F RID: 1295
	[global::__DynamicallyInvokable]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class AsyncCompletedEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.AsyncCompletedEventArgs" /> class.</summary>
		// Token: 0x0600310B RID: 12555 RVA: 0x000DE497 File Offset: 0x000DC697
		[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", true)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public AsyncCompletedEventArgs()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.AsyncCompletedEventArgs" /> class.</summary>
		/// <param name="error">Any error that occurred during the asynchronous operation.</param>
		/// <param name="cancelled">A value indicating whether the asynchronous operation was canceled.</param>
		/// <param name="userState">The optional user-supplied state object passed to the <see cref="M:System.ComponentModel.BackgroundWorker.RunWorkerAsync(System.Object)" /> method.</param>
		// Token: 0x0600310C RID: 12556 RVA: 0x000DE49F File Offset: 0x000DC69F
		[global::__DynamicallyInvokable]
		public AsyncCompletedEventArgs(Exception error, bool cancelled, object userState)
		{
			this.error = error;
			this.cancelled = cancelled;
			this.userState = userState;
		}

		/// <summary>Gets a value indicating whether an asynchronous operation has been canceled.</summary>
		/// <returns>
		///   <see langword="true" /> if the background operation has been canceled; otherwise <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000BFC RID: 3068
		// (get) Token: 0x0600310D RID: 12557 RVA: 0x000DE4BC File Offset: 0x000DC6BC
		[SRDescription("Async_AsyncEventArgs_Cancelled")]
		[global::__DynamicallyInvokable]
		public bool Cancelled
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.cancelled;
			}
		}

		/// <summary>Gets a value indicating which error occurred during an asynchronous operation.</summary>
		/// <returns>An <see cref="T:System.Exception" /> instance, if an error occurred during an asynchronous operation; otherwise <see langword="null" />.</returns>
		// Token: 0x17000BFD RID: 3069
		// (get) Token: 0x0600310E RID: 12558 RVA: 0x000DE4C4 File Offset: 0x000DC6C4
		[SRDescription("Async_AsyncEventArgs_Error")]
		[global::__DynamicallyInvokable]
		public Exception Error
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.error;
			}
		}

		/// <summary>Gets the unique identifier for the asynchronous task.</summary>
		/// <returns>An object reference that uniquely identifies the asynchronous task; otherwise, <see langword="null" /> if no value has been set.</returns>
		// Token: 0x17000BFE RID: 3070
		// (get) Token: 0x0600310F RID: 12559 RVA: 0x000DE4CC File Offset: 0x000DC6CC
		[SRDescription("Async_AsyncEventArgs_UserState")]
		[global::__DynamicallyInvokable]
		public object UserState
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.userState;
			}
		}

		/// <summary>Raises a user-supplied exception if an asynchronous operation failed.</summary>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.ComponentModel.AsyncCompletedEventArgs.Cancelled" /> property is <see langword="true" />.</exception>
		/// <exception cref="T:System.Reflection.TargetInvocationException">The <see cref="P:System.ComponentModel.AsyncCompletedEventArgs.Error" /> property has been set by the asynchronous operation. The <see cref="P:System.Exception.InnerException" /> property holds a reference to <see cref="P:System.ComponentModel.AsyncCompletedEventArgs.Error" />.</exception>
		// Token: 0x06003110 RID: 12560 RVA: 0x000DE4D4 File Offset: 0x000DC6D4
		[global::__DynamicallyInvokable]
		protected void RaiseExceptionIfNecessary()
		{
			if (this.Error != null)
			{
				throw new TargetInvocationException(SR.GetString("Async_ExceptionOccurred"), this.Error);
			}
			if (this.Cancelled)
			{
				throw new InvalidOperationException(SR.GetString("Async_OperationCancelled"));
			}
		}

		// Token: 0x040028ED RID: 10477
		private readonly Exception error;

		// Token: 0x040028EE RID: 10478
		private readonly bool cancelled;

		// Token: 0x040028EF RID: 10479
		private readonly object userState;
	}
}
