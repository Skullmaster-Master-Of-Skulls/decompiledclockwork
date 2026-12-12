using System;
using System.Transactions;

namespace Hangfire.SqlServer
{
	// Token: 0x0200002F RID: 47
	public class SqlServerStorageOptions
	{
		// Token: 0x06000144 RID: 324 RVA: 0x000077E4 File Offset: 0x000059E4
		public SqlServerStorageOptions()
		{
			this.TransactionIsolationLevel = null;
			this.QueuePollInterval = TimeSpan.FromSeconds(15.0);
			this.SlidingInvisibilityTimeout = null;
			this.InvisibilityTimeout = TimeSpan.FromMinutes(30.0);
			this.JobExpirationCheckInterval = TimeSpan.FromMinutes(30.0);
			this.CountersAggregateInterval = TimeSpan.FromMinutes(5.0);
			this.PrepareSchemaIfNecessary = true;
			this.DashboardJobListLimit = new int?(10000);
			this._schemaName = Constants.DefaultSchema;
			this.TransactionTimeout = TimeSpan.FromMinutes(1.0);
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000145 RID: 325 RVA: 0x000078A0 File Offset: 0x00005AA0
		// (set) Token: 0x06000146 RID: 326 RVA: 0x000078A8 File Offset: 0x00005AA8
		public IsolationLevel? TransactionIsolationLevel { get; set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000147 RID: 327 RVA: 0x000078B4 File Offset: 0x00005AB4
		// (set) Token: 0x06000148 RID: 328 RVA: 0x000078BC File Offset: 0x00005ABC
		public TimeSpan QueuePollInterval
		{
			get
			{
				return this._queuePollInterval;
			}
			set
			{
				string text = string.Format("The QueuePollInterval property value should be positive. Given: {0}.", value);
				if (value == TimeSpan.Zero)
				{
					throw new ArgumentException(text, "value");
				}
				if (value != value.Duration())
				{
					throw new ArgumentException(text, "value");
				}
				this._queuePollInterval = value;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000149 RID: 329 RVA: 0x00007920 File Offset: 0x00005B20
		// (set) Token: 0x0600014A RID: 330 RVA: 0x00007928 File Offset: 0x00005B28
		[Obsolete("Does not make sense anymore. Background jobs re-queued instantly even after ungraceful shutdown now. Will be removed in 2.0.0.")]
		public TimeSpan InvisibilityTimeout { get; set; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600014B RID: 331 RVA: 0x00007934 File Offset: 0x00005B34
		// (set) Token: 0x0600014C RID: 332 RVA: 0x0000793C File Offset: 0x00005B3C
		public TimeSpan? SlidingInvisibilityTimeout
		{
			get
			{
				return this._slidingInvisibilityTimeout;
			}
			set
			{
				if (value <= TimeSpan.Zero)
				{
					throw new ArgumentOutOfRangeException("Sliding timeout should be greater than zero");
				}
				this._slidingInvisibilityTimeout = value;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600014D RID: 333 RVA: 0x0000798C File Offset: 0x00005B8C
		// (set) Token: 0x0600014E RID: 334 RVA: 0x00007994 File Offset: 0x00005B94
		public bool PrepareSchemaIfNecessary { get; set; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600014F RID: 335 RVA: 0x000079A0 File Offset: 0x00005BA0
		// (set) Token: 0x06000150 RID: 336 RVA: 0x000079A8 File Offset: 0x00005BA8
		public TimeSpan JobExpirationCheckInterval { get; set; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000151 RID: 337 RVA: 0x000079B4 File Offset: 0x00005BB4
		// (set) Token: 0x06000152 RID: 338 RVA: 0x000079BC File Offset: 0x00005BBC
		public TimeSpan CountersAggregateInterval { get; set; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000153 RID: 339 RVA: 0x000079C8 File Offset: 0x00005BC8
		// (set) Token: 0x06000154 RID: 340 RVA: 0x000079D0 File Offset: 0x00005BD0
		public int? DashboardJobListLimit { get; set; }

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000155 RID: 341 RVA: 0x000079DC File Offset: 0x00005BDC
		// (set) Token: 0x06000156 RID: 342 RVA: 0x000079E4 File Offset: 0x00005BE4
		public TimeSpan TransactionTimeout { get; set; }

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000157 RID: 343 RVA: 0x000079F0 File Offset: 0x00005BF0
		// (set) Token: 0x06000158 RID: 344 RVA: 0x000079F8 File Offset: 0x00005BF8
		public TimeSpan? CommandTimeout { get; set; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000159 RID: 345 RVA: 0x00007A04 File Offset: 0x00005C04
		// (set) Token: 0x0600015A RID: 346 RVA: 0x00007A0C File Offset: 0x00005C0C
		public TimeSpan? CommandBatchMaxTimeout { get; set; }

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600015B RID: 347 RVA: 0x00007A18 File Offset: 0x00005C18
		// (set) Token: 0x0600015C RID: 348 RVA: 0x00007A20 File Offset: 0x00005C20
		public string SchemaName
		{
			get
			{
				return this._schemaName;
			}
			set
			{
				if (string.IsNullOrWhiteSpace(this._schemaName))
				{
					throw new ArgumentException(this._schemaName, "value");
				}
				this._schemaName = value;
			}
		}

		// Token: 0x04000087 RID: 135
		private TimeSpan _queuePollInterval;

		// Token: 0x04000088 RID: 136
		private string _schemaName;

		// Token: 0x04000089 RID: 137
		private TimeSpan? _slidingInvisibilityTimeout;
	}
}
