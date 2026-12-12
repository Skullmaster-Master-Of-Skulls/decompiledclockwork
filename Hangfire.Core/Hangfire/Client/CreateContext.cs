using System;
using System.Collections.Generic;
using Hangfire.Annotations;
using Hangfire.Common;
using Hangfire.States;
using Hangfire.Storage;

namespace Hangfire.Client
{
	/// <summary>
	/// Provides information about the context in which the job is created.
	/// </summary>
	// Token: 0x02000111 RID: 273
	public class CreateContext
	{
		// Token: 0x06000707 RID: 1799 RVA: 0x000176C0 File Offset: 0x000158C0
		public CreateContext([NotNull] CreateContext context)
			: this(context.Storage, context.Connection, context.Job, context.InitialState)
		{
			this.Items = context.Items;
			this.Parameters = context.Parameters;
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x00017708 File Offset: 0x00015908
		public CreateContext([NotNull] JobStorage storage, [NotNull] IStorageConnection connection, [NotNull] Job job, [CanBeNull] IState initialState)
		{
			if (storage == null)
			{
				throw new ArgumentNullException("storage");
			}
			if (connection == null)
			{
				throw new ArgumentNullException("connection");
			}
			if (job == null)
			{
				throw new ArgumentNullException("job");
			}
			this.Storage = storage;
			this.Connection = connection;
			this.Job = job;
			this.InitialState = initialState;
			this.Items = new Dictionary<string, object>();
			this.Parameters = new Dictionary<string, object>();
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000709 RID: 1801 RVA: 0x00017788 File Offset: 0x00015988
		[NotNull]
		public JobStorage Storage { get; }

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x0600070A RID: 1802 RVA: 0x00017790 File Offset: 0x00015990
		[NotNull]
		public IStorageConnection Connection { get; }

		/// <summary>
		/// Gets an instance of the key-value storage. You can use it
		/// to pass additional information between different client filters
		/// or just between different methods.
		/// </summary>
		// Token: 0x17000219 RID: 537
		// (get) Token: 0x0600070B RID: 1803 RVA: 0x00017798 File Offset: 0x00015998
		[NotNull]
		public IDictionary<string, object> Items { get; }

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x0600070C RID: 1804 RVA: 0x000177A0 File Offset: 0x000159A0
		[NotNull]
		public virtual IDictionary<string, object> Parameters { get; }

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x0600070D RID: 1805 RVA: 0x000177A8 File Offset: 0x000159A8
		[NotNull]
		public Job Job { get; }

		/// <summary>
		/// Gets the initial state of the creating job. Note, that
		/// the final state of the created job could be changed after 
		/// the registered instances of the <see cref="T:Hangfire.States.IElectStateFilter" />
		/// class are doing their job.
		/// </summary>
		// Token: 0x1700021C RID: 540
		// (get) Token: 0x0600070E RID: 1806 RVA: 0x000177B0 File Offset: 0x000159B0
		[CanBeNull]
		public IState InitialState { get; }
	}
}
