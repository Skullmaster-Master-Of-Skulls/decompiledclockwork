using System;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Util;

namespace System.Web.UI
{
	/// <summary>Contains information about an asynchronous task registered to a page. This class cannot be inherited.</summary>
	// Token: 0x02000236 RID: 566
	public sealed class PageAsyncTask
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.PageAsyncTask" /> class using the default value for executing in parallel. </summary>
		/// <param name="beginHandler">The handler to call when beginning an asynchronous task.</param>
		/// <param name="endHandler">The handler to call when the task is completed successfully within the time-out period.</param>
		/// <param name="timeoutHandler">The handler to call when the task is not completed successfully within the time-out period.</param>
		/// <param name="state">The object that represents the state of the task.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="beginHandler" /> parameter or <paramref name="endHandler" /> parameter is not specified.</exception>
		// Token: 0x06001AA0 RID: 6816 RVA: 0x00053A20 File Offset: 0x00051C20
		public PageAsyncTask(BeginEventHandler beginHandler, EndEventHandler endHandler, EndEventHandler timeoutHandler, object state)
			: this(beginHandler, endHandler, timeoutHandler, state, false)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.PageAsyncTask" /> class using the specified value for executing in parallel. </summary>
		/// <param name="beginHandler">The handler to call when beginning an asynchronous task.</param>
		/// <param name="endHandler">The handler to call when the task is completed successfully within the time-out period.</param>
		/// <param name="timeoutHandler">The handler to call when the task is not completed successfully within the time-out period.</param>
		/// <param name="state">The object that represents the state of the task.</param>
		/// <param name="executeInParallel">The value that indicates whether the task can be processed in parallel with other tasks.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="beginHandler" /> parameter or <paramref name="endHandler" /> parameter is not specified.</exception>
		// Token: 0x06001AA1 RID: 6817 RVA: 0x00053A2E File Offset: 0x00051C2E
		public PageAsyncTask(BeginEventHandler beginHandler, EndEventHandler endHandler, EndEventHandler timeoutHandler, object state, bool executeInParallel)
			: this(beginHandler, endHandler, timeoutHandler, state, executeInParallel, SynchronizationContextUtil.CurrentMode)
		{
		}

		// Token: 0x06001AA2 RID: 6818 RVA: 0x00053A44 File Offset: 0x00051C44
		internal PageAsyncTask(BeginEventHandler beginHandler, EndEventHandler endHandler, EndEventHandler timeoutHandler, object state, bool executeInParallel, SynchronizationContextMode currentMode)
		{
			if (beginHandler == null)
			{
				throw new ArgumentNullException("beginHandler");
			}
			if (endHandler == null)
			{
				throw new ArgumentNullException("endHandler");
			}
			if (timeoutHandler != null || executeInParallel)
			{
				SynchronizationContextUtil.ValidateMode(currentMode, SynchronizationContextMode.Legacy, "SynchronizationContextUtil_PageAsyncTaskTimeoutHandlerParallelNotCompatible");
			}
			this.BeginHandler = beginHandler;
			this.EndHandler = endHandler;
			this.TimeoutHandler = timeoutHandler;
			this.State = state;
			this.ExecuteInParallel = executeInParallel;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.PageAsyncTask" /> class using an event handler that enables the task to be handled.</summary>
		/// <param name="handler">An event handler.</param>
		// Token: 0x06001AA3 RID: 6819 RVA: 0x00053AAE File Offset: 0x00051CAE
		public PageAsyncTask(Func<Task> handler)
			: this(PageAsyncTask.WrapParameterlessTaskHandler(handler))
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.PageAsyncTask" /> class using an event handler that enables the task to be canceled.</summary>
		/// <param name="handler">An event handler.</param>
		// Token: 0x06001AA4 RID: 6820 RVA: 0x00053ABC File Offset: 0x00051CBC
		public PageAsyncTask(Func<CancellationToken, Task> handler)
			: this(handler, SynchronizationContextUtil.CurrentMode)
		{
		}

		// Token: 0x06001AA5 RID: 6821 RVA: 0x00053ACA File Offset: 0x00051CCA
		internal PageAsyncTask(Func<CancellationToken, Task> handler, SynchronizationContextMode currentMode)
		{
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			SynchronizationContextUtil.ValidateMode(currentMode, SynchronizationContextMode.Normal, "SynchronizationContextUtil_TaskReturningPageAsyncMethodsNotCompatible");
			this.TaskHandler = handler;
		}

		/// <summary>Gets the method to call when beginning an asynchronous task.</summary>
		/// <returns>A <see cref="T:System.Web.BeginEventHandler" /> delegate that represents the method to call when beginning the asynchronous task. </returns>
		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x06001AA6 RID: 6822 RVA: 0x00053AF3 File Offset: 0x00051CF3
		// (set) Token: 0x06001AA7 RID: 6823 RVA: 0x00053AFB File Offset: 0x00051CFB
		public BeginEventHandler BeginHandler { get; private set; }

		/// <summary>Gets the method to call when the task completes successfully within the time-out period.</summary>
		/// <returns>An <see cref="T:System.Web.EndEventHandler" /> delegate that represents the method to call when the task completes successfully within the time-out period.</returns>
		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x06001AA8 RID: 6824 RVA: 0x00053B04 File Offset: 0x00051D04
		// (set) Token: 0x06001AA9 RID: 6825 RVA: 0x00053B0C File Offset: 0x00051D0C
		public EndEventHandler EndHandler { get; private set; }

		/// <summary>Gets a value that indicates whether the task can be processed in parallel with other tasks.</summary>
		/// <returns>
		///     <see langword="true" /> if the task should be processed in parallel with other tasks; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x06001AAA RID: 6826 RVA: 0x00053B15 File Offset: 0x00051D15
		// (set) Token: 0x06001AAB RID: 6827 RVA: 0x00053B1D File Offset: 0x00051D1D
		public bool ExecuteInParallel { get; private set; }

		/// <summary>Gets an object that represents the state of the task.</summary>
		/// <returns>An <see cref="T:System.Object" /> that represents the state of the task.</returns>
		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x06001AAC RID: 6828 RVA: 0x00053B26 File Offset: 0x00051D26
		// (set) Token: 0x06001AAD RID: 6829 RVA: 0x00053B2E File Offset: 0x00051D2E
		public object State { get; private set; }

		/// <summary>Gets the method to call when the task does not complete successfully within the time-out period.</summary>
		/// <returns>An <see cref="T:System.Web.EndEventHandler" /> delegate that represents the method to call when the task does not complete successfully within the time-out period.</returns>
		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x06001AAE RID: 6830 RVA: 0x00053B37 File Offset: 0x00051D37
		// (set) Token: 0x06001AAF RID: 6831 RVA: 0x00053B3F File Offset: 0x00051D3F
		public EndEventHandler TimeoutHandler { get; private set; }

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x06001AB0 RID: 6832 RVA: 0x00053B48 File Offset: 0x00051D48
		// (set) Token: 0x06001AB1 RID: 6833 RVA: 0x00053B50 File Offset: 0x00051D50
		internal Func<CancellationToken, Task> TaskHandler { get; private set; }

		// Token: 0x06001AB2 RID: 6834 RVA: 0x00053B5C File Offset: 0x00051D5C
		private static Func<CancellationToken, Task> WrapParameterlessTaskHandler(Func<Task> handler)
		{
			if (handler == null)
			{
				return null;
			}
			return (CancellationToken _) => handler();
		}
	}
}
