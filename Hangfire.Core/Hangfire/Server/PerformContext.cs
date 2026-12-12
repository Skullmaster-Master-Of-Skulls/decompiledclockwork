using System;
using System.Collections.Generic;
using Hangfire.Annotations;
using Hangfire.Common;
using Hangfire.Storage;

namespace Hangfire.Server
{
	/// <summary>
	/// Provides information about the context in which the job
	/// is performed.
	/// </summary>
	// Token: 0x02000087 RID: 135
	public class PerformContext
	{
		// Token: 0x0600040F RID: 1039 RVA: 0x0000A71C File Offset: 0x0000891C
		public PerformContext([NotNull] PerformContext context)
			: this(context.Connection, context.BackgroundJob, context.CancellationToken)
		{
			this.Items = context.Items;
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x0000A754 File Offset: 0x00008954
		public PerformContext([NotNull] IStorageConnection connection, [NotNull] BackgroundJob backgroundJob, [NotNull] IJobCancellationToken cancellationToken)
		{
			if (connection == null)
			{
				throw new ArgumentNullException("connection");
			}
			if (backgroundJob == null)
			{
				throw new ArgumentNullException("backgroundJob");
			}
			if (cancellationToken == null)
			{
				throw new ArgumentNullException("cancellationToken");
			}
			this.Connection = connection;
			this.BackgroundJob = backgroundJob;
			this.CancellationToken = cancellationToken;
			this.Items = new Dictionary<string, object>();
		}

		/// <summary>
		/// Gets an instance of the key-value storage. You can use it
		/// to pass additional information between different client filters
		/// or just between different methods.
		/// </summary>
		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x0000A7C0 File Offset: 0x000089C0
		[NotNull]
		public IDictionary<string, object> Items { get; }

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x0000A7C8 File Offset: 0x000089C8
		[NotNull]
		public BackgroundJob BackgroundJob { get; }

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x0000A7D0 File Offset: 0x000089D0
		[Obsolete("Please use BackgroundJob property instead. Will be removed in 2.0.0.")]
		public string JobId
		{
			get
			{
				return this.BackgroundJob.Id;
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x0000A7E0 File Offset: 0x000089E0
		[Obsolete("Please use BackgroundJob property instead. Will be removed in 2.0.0.")]
		public Job Job
		{
			get
			{
				return this.BackgroundJob.Job;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x0000A7F0 File Offset: 0x000089F0
		[Obsolete("Please use BackgroundJob property instead. Will be removed in 2.0.0.")]
		public DateTime CreatedAt
		{
			get
			{
				return this.BackgroundJob.CreatedAt;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x0000A800 File Offset: 0x00008A00
		[NotNull]
		public IJobCancellationToken CancellationToken { get; }

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x0000A808 File Offset: 0x00008A08
		[NotNull]
		public IStorageConnection Connection { get; }

		// Token: 0x06000418 RID: 1048 RVA: 0x0000A810 File Offset: 0x00008A10
		public void SetJobParameter(string name, object value)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			this.Connection.SetJobParameter(this.BackgroundJob.Id, name, JobHelper.ToJson(value));
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x0000A854 File Offset: 0x00008A54
		public T GetJobParameter<T>(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			T t;
			try
			{
				t = JobHelper.FromJson<T>(this.Connection.GetJobParameter(this.BackgroundJob.Id, name));
			}
			catch (Exception ex)
			{
				throw new InvalidOperationException(string.Format("Could not get a value of the job parameter `{0}`. See inner exception for details.", name), ex);
			}
			return t;
		}
	}
}
