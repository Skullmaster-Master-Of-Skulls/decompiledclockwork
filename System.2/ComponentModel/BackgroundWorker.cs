using System;
using System.Security.Permissions;
using System.Threading;

namespace System.ComponentModel
{
	/// <summary>Executes an operation on a separate thread.</summary>
	// Token: 0x02000515 RID: 1301
	[SRDescription("BackgroundWorker_Desc")]
	[DefaultEvent("DoWork")]
	[global::__DynamicallyInvokable]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class BackgroundWorker : Component
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.BackgroundWorker" /> class.</summary>
		// Token: 0x0600313B RID: 12603 RVA: 0x000DEBF1 File Offset: 0x000DCDF1
		[global::__DynamicallyInvokable]
		public BackgroundWorker()
		{
			this.threadStart = new BackgroundWorker.WorkerThreadStartDelegate(this.WorkerThreadStart);
			this.operationCompleted = new SendOrPostCallback(this.AsyncOperationCompleted);
			this.progressReporter = new SendOrPostCallback(this.ProgressReporter);
		}

		// Token: 0x0600313C RID: 12604 RVA: 0x000DEC2F File Offset: 0x000DCE2F
		private void AsyncOperationCompleted(object arg)
		{
			this.isRunning = false;
			this.cancellationPending = false;
			this.OnRunWorkerCompleted((RunWorkerCompletedEventArgs)arg);
		}

		/// <summary>Gets a value indicating whether the application has requested cancellation of a background operation.</summary>
		/// <returns>
		///   <see langword="true" /> if the application has requested cancellation of a background operation; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000C0B RID: 3083
		// (get) Token: 0x0600313D RID: 12605 RVA: 0x000DEC4B File Offset: 0x000DCE4B
		[Browsable(false)]
		[SRDescription("BackgroundWorker_CancellationPending")]
		[global::__DynamicallyInvokable]
		public bool CancellationPending
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.cancellationPending;
			}
		}

		/// <summary>Requests cancellation of a pending background operation.</summary>
		/// <exception cref="T:System.InvalidOperationException">
		///   <see cref="P:System.ComponentModel.BackgroundWorker.WorkerSupportsCancellation" /> is <see langword="false" />.</exception>
		// Token: 0x0600313E RID: 12606 RVA: 0x000DEC53 File Offset: 0x000DCE53
		[global::__DynamicallyInvokable]
		public void CancelAsync()
		{
			if (!this.WorkerSupportsCancellation)
			{
				throw new InvalidOperationException(SR.GetString("BackgroundWorker_WorkerDoesntSupportCancellation"));
			}
			this.cancellationPending = true;
		}

		/// <summary>Occurs when <see cref="M:System.ComponentModel.BackgroundWorker.RunWorkerAsync" /> is called.</summary>
		// Token: 0x14000045 RID: 69
		// (add) Token: 0x0600313F RID: 12607 RVA: 0x000DEC74 File Offset: 0x000DCE74
		// (remove) Token: 0x06003140 RID: 12608 RVA: 0x000DEC87 File Offset: 0x000DCE87
		[SRCategory("PropertyCategoryAsynchronous")]
		[SRDescription("BackgroundWorker_DoWork")]
		[global::__DynamicallyInvokable]
		public event DoWorkEventHandler DoWork
		{
			[global::__DynamicallyInvokable]
			add
			{
				base.Events.AddHandler(BackgroundWorker.doWorkKey, value);
			}
			[global::__DynamicallyInvokable]
			remove
			{
				base.Events.RemoveHandler(BackgroundWorker.doWorkKey, value);
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.ComponentModel.BackgroundWorker" /> is running an asynchronous operation.</summary>
		/// <returns>
		///   <see langword="true" />, if the <see cref="T:System.ComponentModel.BackgroundWorker" /> is running an asynchronous operation; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000C0C RID: 3084
		// (get) Token: 0x06003141 RID: 12609 RVA: 0x000DEC9A File Offset: 0x000DCE9A
		[Browsable(false)]
		[SRDescription("BackgroundWorker_IsBusy")]
		[global::__DynamicallyInvokable]
		public bool IsBusy
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.isRunning;
			}
		}

		/// <summary>Raises the <see cref="E:System.ComponentModel.BackgroundWorker.DoWork" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06003142 RID: 12610 RVA: 0x000DECA4 File Offset: 0x000DCEA4
		[global::__DynamicallyInvokable]
		protected virtual void OnDoWork(DoWorkEventArgs e)
		{
			DoWorkEventHandler doWorkEventHandler = (DoWorkEventHandler)base.Events[BackgroundWorker.doWorkKey];
			if (doWorkEventHandler != null)
			{
				doWorkEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.ComponentModel.BackgroundWorker.RunWorkerCompleted" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06003143 RID: 12611 RVA: 0x000DECD4 File Offset: 0x000DCED4
		[global::__DynamicallyInvokable]
		protected virtual void OnRunWorkerCompleted(RunWorkerCompletedEventArgs e)
		{
			RunWorkerCompletedEventHandler runWorkerCompletedEventHandler = (RunWorkerCompletedEventHandler)base.Events[BackgroundWorker.runWorkerCompletedKey];
			if (runWorkerCompletedEventHandler != null)
			{
				runWorkerCompletedEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.ComponentModel.BackgroundWorker.ProgressChanged" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06003144 RID: 12612 RVA: 0x000DED04 File Offset: 0x000DCF04
		[global::__DynamicallyInvokable]
		protected virtual void OnProgressChanged(ProgressChangedEventArgs e)
		{
			ProgressChangedEventHandler progressChangedEventHandler = (ProgressChangedEventHandler)base.Events[BackgroundWorker.progressChangedKey];
			if (progressChangedEventHandler != null)
			{
				progressChangedEventHandler(this, e);
			}
		}

		/// <summary>Occurs when <see cref="M:System.ComponentModel.BackgroundWorker.ReportProgress(System.Int32)" /> is called.</summary>
		// Token: 0x14000046 RID: 70
		// (add) Token: 0x06003145 RID: 12613 RVA: 0x000DED32 File Offset: 0x000DCF32
		// (remove) Token: 0x06003146 RID: 12614 RVA: 0x000DED45 File Offset: 0x000DCF45
		[SRCategory("PropertyCategoryAsynchronous")]
		[SRDescription("BackgroundWorker_ProgressChanged")]
		[global::__DynamicallyInvokable]
		public event ProgressChangedEventHandler ProgressChanged
		{
			[global::__DynamicallyInvokable]
			add
			{
				base.Events.AddHandler(BackgroundWorker.progressChangedKey, value);
			}
			[global::__DynamicallyInvokable]
			remove
			{
				base.Events.RemoveHandler(BackgroundWorker.progressChangedKey, value);
			}
		}

		// Token: 0x06003147 RID: 12615 RVA: 0x000DED58 File Offset: 0x000DCF58
		private void ProgressReporter(object arg)
		{
			this.OnProgressChanged((ProgressChangedEventArgs)arg);
		}

		/// <summary>Raises the <see cref="E:System.ComponentModel.BackgroundWorker.ProgressChanged" /> event.</summary>
		/// <param name="percentProgress">The percentage, from 0 to 100, of the background operation that is complete.</param>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.ComponentModel.BackgroundWorker.WorkerReportsProgress" /> property is set to <see langword="false" />.</exception>
		// Token: 0x06003148 RID: 12616 RVA: 0x000DED66 File Offset: 0x000DCF66
		[global::__DynamicallyInvokable]
		public void ReportProgress(int percentProgress)
		{
			this.ReportProgress(percentProgress, null);
		}

		/// <summary>Raises the <see cref="E:System.ComponentModel.BackgroundWorker.ProgressChanged" /> event.</summary>
		/// <param name="percentProgress">The percentage, from 0 to 100, of the background operation that is complete.</param>
		/// <param name="userState">The state object passed to <see cref="M:System.ComponentModel.BackgroundWorker.RunWorkerAsync(System.Object)" />.</param>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.ComponentModel.BackgroundWorker.WorkerReportsProgress" /> property is set to <see langword="false" />.</exception>
		// Token: 0x06003149 RID: 12617 RVA: 0x000DED70 File Offset: 0x000DCF70
		[global::__DynamicallyInvokable]
		public void ReportProgress(int percentProgress, object userState)
		{
			if (!this.WorkerReportsProgress)
			{
				throw new InvalidOperationException(SR.GetString("BackgroundWorker_WorkerDoesntReportProgress"));
			}
			ProgressChangedEventArgs e = new ProgressChangedEventArgs(percentProgress, userState);
			if (this.asyncOperation != null)
			{
				this.asyncOperation.Post(this.progressReporter, e);
				return;
			}
			this.progressReporter(e);
		}

		/// <summary>Starts execution of a background operation.</summary>
		/// <exception cref="T:System.InvalidOperationException">
		///   <see cref="P:System.ComponentModel.BackgroundWorker.IsBusy" /> is <see langword="true" />.</exception>
		// Token: 0x0600314A RID: 12618 RVA: 0x000DEDC4 File Offset: 0x000DCFC4
		[global::__DynamicallyInvokable]
		public void RunWorkerAsync()
		{
			this.RunWorkerAsync(null);
		}

		/// <summary>Starts execution of a background operation.</summary>
		/// <param name="argument">A parameter for use by the background operation to be executed in the <see cref="E:System.ComponentModel.BackgroundWorker.DoWork" /> event handler.</param>
		/// <exception cref="T:System.InvalidOperationException">
		///   <see cref="P:System.ComponentModel.BackgroundWorker.IsBusy" /> is <see langword="true" />.</exception>
		// Token: 0x0600314B RID: 12619 RVA: 0x000DEDD0 File Offset: 0x000DCFD0
		[global::__DynamicallyInvokable]
		public void RunWorkerAsync(object argument)
		{
			if (this.isRunning)
			{
				throw new InvalidOperationException(SR.GetString("BackgroundWorker_WorkerAlreadyRunning"));
			}
			this.isRunning = true;
			this.cancellationPending = false;
			this.asyncOperation = AsyncOperationManager.CreateOperation(null);
			this.threadStart.BeginInvoke(argument, null, null);
		}

		/// <summary>Occurs when the background operation has completed, has been canceled, or has raised an exception.</summary>
		// Token: 0x14000047 RID: 71
		// (add) Token: 0x0600314C RID: 12620 RVA: 0x000DEE1E File Offset: 0x000DD01E
		// (remove) Token: 0x0600314D RID: 12621 RVA: 0x000DEE31 File Offset: 0x000DD031
		[SRCategory("PropertyCategoryAsynchronous")]
		[SRDescription("BackgroundWorker_RunWorkerCompleted")]
		[global::__DynamicallyInvokable]
		public event RunWorkerCompletedEventHandler RunWorkerCompleted
		{
			[global::__DynamicallyInvokable]
			add
			{
				base.Events.AddHandler(BackgroundWorker.runWorkerCompletedKey, value);
			}
			[global::__DynamicallyInvokable]
			remove
			{
				base.Events.RemoveHandler(BackgroundWorker.runWorkerCompletedKey, value);
			}
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.ComponentModel.BackgroundWorker" /> can report progress updates.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.ComponentModel.BackgroundWorker" /> supports progress updates; otherwise <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000C0D RID: 3085
		// (get) Token: 0x0600314E RID: 12622 RVA: 0x000DEE44 File Offset: 0x000DD044
		// (set) Token: 0x0600314F RID: 12623 RVA: 0x000DEE4C File Offset: 0x000DD04C
		[SRCategory("PropertyCategoryAsynchronous")]
		[SRDescription("BackgroundWorker_WorkerReportsProgress")]
		[DefaultValue(false)]
		[global::__DynamicallyInvokable]
		public bool WorkerReportsProgress
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.workerReportsProgress;
			}
			[global::__DynamicallyInvokable]
			set
			{
				this.workerReportsProgress = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.ComponentModel.BackgroundWorker" /> supports asynchronous cancellation.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.ComponentModel.BackgroundWorker" /> supports cancellation; otherwise <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000C0E RID: 3086
		// (get) Token: 0x06003150 RID: 12624 RVA: 0x000DEE55 File Offset: 0x000DD055
		// (set) Token: 0x06003151 RID: 12625 RVA: 0x000DEE5D File Offset: 0x000DD05D
		[SRCategory("PropertyCategoryAsynchronous")]
		[SRDescription("BackgroundWorker_WorkerSupportsCancellation")]
		[DefaultValue(false)]
		[global::__DynamicallyInvokable]
		public bool WorkerSupportsCancellation
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.canCancelWorker;
			}
			[global::__DynamicallyInvokable]
			set
			{
				this.canCancelWorker = value;
			}
		}

		// Token: 0x06003152 RID: 12626 RVA: 0x000DEE68 File Offset: 0x000DD068
		private void WorkerThreadStart(object argument)
		{
			object obj = null;
			Exception ex = null;
			bool flag = false;
			try
			{
				DoWorkEventArgs e = new DoWorkEventArgs(argument);
				this.OnDoWork(e);
				if (e.Cancel)
				{
					flag = true;
				}
				else
				{
					obj = e.Result;
				}
			}
			catch (Exception ex2)
			{
				ex = ex2;
			}
			RunWorkerCompletedEventArgs e2 = new RunWorkerCompletedEventArgs(obj, ex, flag);
			this.asyncOperation.PostOperationCompleted(this.operationCompleted, e2);
		}

		// Token: 0x040028FC RID: 10492
		private static readonly object doWorkKey = new object();

		// Token: 0x040028FD RID: 10493
		private static readonly object runWorkerCompletedKey = new object();

		// Token: 0x040028FE RID: 10494
		private static readonly object progressChangedKey = new object();

		// Token: 0x040028FF RID: 10495
		private bool canCancelWorker;

		// Token: 0x04002900 RID: 10496
		private bool workerReportsProgress;

		// Token: 0x04002901 RID: 10497
		private bool cancellationPending;

		// Token: 0x04002902 RID: 10498
		private bool isRunning;

		// Token: 0x04002903 RID: 10499
		private AsyncOperation asyncOperation;

		// Token: 0x04002904 RID: 10500
		private readonly BackgroundWorker.WorkerThreadStartDelegate threadStart;

		// Token: 0x04002905 RID: 10501
		private readonly SendOrPostCallback operationCompleted;

		// Token: 0x04002906 RID: 10502
		private readonly SendOrPostCallback progressReporter;

		// Token: 0x0200088B RID: 2187
		// (Invoke) Token: 0x06004555 RID: 17749
		private delegate void WorkerThreadStartDelegate(object argument);
	}
}
