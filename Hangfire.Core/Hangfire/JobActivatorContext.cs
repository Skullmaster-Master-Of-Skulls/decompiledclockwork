using System;
using Hangfire.Annotations;
using Hangfire.Common;
using Hangfire.Storage;

namespace Hangfire
{
	// Token: 0x02000018 RID: 24
	public class JobActivatorContext
	{
		// Token: 0x060000C6 RID: 198 RVA: 0x00004454 File Offset: 0x00002654
		public JobActivatorContext([NotNull] IStorageConnection connection, [NotNull] BackgroundJob backgroundJob, [NotNull] IJobCancellationToken cancellationToken)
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
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x000044B4 File Offset: 0x000026B4
		[NotNull]
		public BackgroundJob BackgroundJob { get; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x000044BC File Offset: 0x000026BC
		[NotNull]
		public IJobCancellationToken CancellationToken { get; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x000044C4 File Offset: 0x000026C4
		[NotNull]
		public IStorageConnection Connection { get; }

		// Token: 0x060000CA RID: 202 RVA: 0x000044CC File Offset: 0x000026CC
		public void SetJobParameter(string name, object value)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			this.Connection.SetJobParameter(this.BackgroundJob.Id, name, JobHelper.ToJson(value));
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00004510 File Offset: 0x00002710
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
