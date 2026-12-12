using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Hangfire.Annotations;

namespace Hangfire.Client
{
	/// <summary>
	/// Provides the context for the <see cref="M:Hangfire.Client.IClientFilter.OnCreated(Hangfire.Client.CreatedContext)" /> 
	/// method of the <see cref="T:Hangfire.Client.IClientFilter" /> interface.
	/// </summary>
	// Token: 0x02000114 RID: 276
	public class CreatedContext : CreateContext
	{
		// Token: 0x06000714 RID: 1812 RVA: 0x000177F8 File Offset: 0x000159F8
		public CreatedContext([NotNull] CreateContext context, [CanBeNull] BackgroundJob backgroundJob, bool canceled, [CanBeNull] Exception exception)
			: base(context)
		{
			this.BackgroundJob = backgroundJob;
			this.Canceled = canceled;
			this.Exception = exception;
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000715 RID: 1813 RVA: 0x00017818 File Offset: 0x00015A18
		[CanBeNull]
		[Obsolete("Please use `BackgroundJob` property instead. Will be removed in 2.0.0.")]
		public string JobId
		{
			get
			{
				BackgroundJob backgroundJob = this.BackgroundJob;
				if (backgroundJob == null)
				{
					return null;
				}
				return backgroundJob.Id;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000716 RID: 1814 RVA: 0x00017830 File Offset: 0x00015A30
		[CanBeNull]
		public BackgroundJob BackgroundJob { get; }

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000717 RID: 1815 RVA: 0x00017838 File Offset: 0x00015A38
		public override IDictionary<string, object> Parameters
		{
			get
			{
				return new ReadOnlyDictionary<string, object>(base.Parameters);
			}
		}

		/// <summary>
		/// Gets an exception that occurred during the creation of the job.
		/// </summary>
		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000718 RID: 1816 RVA: 0x00017848 File Offset: 0x00015A48
		[CanBeNull]
		public Exception Exception { get; }

		/// <summary>
		/// Gets a value that indicates that this <see cref="T:Hangfire.Client.CreatedContext" />
		/// object was canceled.
		/// </summary>
		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000719 RID: 1817 RVA: 0x00017850 File Offset: 0x00015A50
		public bool Canceled { get; }

		/// <summary>
		/// Gets or sets a value that indicates that this <see cref="T:Hangfire.Client.CreatedContext" />
		/// object handles an exception occurred during the creation of the job.
		/// </summary>
		// Token: 0x17000224 RID: 548
		// (get) Token: 0x0600071A RID: 1818 RVA: 0x00017858 File Offset: 0x00015A58
		// (set) Token: 0x0600071B RID: 1819 RVA: 0x00017860 File Offset: 0x00015A60
		public bool ExceptionHandled { get; set; }

		// Token: 0x0600071C RID: 1820 RVA: 0x0001786C File Offset: 0x00015A6C
		public void SetJobParameter([NotNull] string name, object value)
		{
			if (string.IsNullOrWhiteSpace(name))
			{
				throw new ArgumentNullException("name");
			}
			throw new InvalidOperationException("Could not set parameter for a created job.");
		}
	}
}
