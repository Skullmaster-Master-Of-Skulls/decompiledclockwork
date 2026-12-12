using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Runtime.CompilerServices;
using Dapper;
using Hangfire.Annotations;
using Microsoft.CSharp.RuntimeBinder;

namespace Hangfire.SqlServer
{
	// Token: 0x0200002D RID: 45
	internal class SqlServerJobQueueMonitoringApi : IPersistentJobQueueMonitoringApi
	{
		// Token: 0x06000120 RID: 288 RVA: 0x00006EA8 File Offset: 0x000050A8
		public SqlServerJobQueueMonitoringApi([NotNull] SqlServerStorage storage)
		{
			if (storage == null)
			{
				throw new ArgumentNullException("storage");
			}
			this._storage = storage;
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00006EE0 File Offset: 0x000050E0
		public IEnumerable<string> GetQueues()
		{
			string sqlQuery = string.Format("select distinct(Queue) from [{0}].JobQueue with (nolock)", this._storage.SchemaName);
			object cacheLock = this._cacheLock;
			IEnumerable<string> enumerable;
			lock (cacheLock)
			{
				if (this._queuesCache.Count == 0 || this._cacheUpdated.Add(SqlServerJobQueueMonitoringApi.QueuesCacheTimeout) < DateTime.UtcNow)
				{
					List<string> list = this._storage.UseConnection<List<string>>(null, (DbConnection connection) => connection.Query(sqlQuery, null, null, true, this._storage.CommandTimeout, null).Select<object, string>(delegate(dynamic x)
					{
						if (SqlServerJobQueueMonitoringApi.<>o__6.<>p__1 == null)
						{
							SqlServerJobQueueMonitoringApi.<>o__6.<>p__1 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(SqlServerJobQueueMonitoringApi)));
						}
						Func<CallSite, object, string> target = SqlServerJobQueueMonitoringApi.<>o__6.<>p__1.Target;
						CallSite <>p__ = SqlServerJobQueueMonitoringApi.<>o__6.<>p__1;
						if (SqlServerJobQueueMonitoringApi.<>o__6.<>p__0 == null)
						{
							SqlServerJobQueueMonitoringApi.<>o__6.<>p__0 = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, "Queue", typeof(SqlServerJobQueueMonitoringApi), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
						}
						return target(<>p__, SqlServerJobQueueMonitoringApi.<>o__6.<>p__0.Target(SqlServerJobQueueMonitoringApi.<>o__6.<>p__0, x));
					}).ToList<string>());
					this._queuesCache = list;
					this._cacheUpdated = DateTime.UtcNow;
				}
				enumerable = this._queuesCache.ToList<string>();
			}
			return enumerable;
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00006FB4 File Offset: 0x000051B4
		public IEnumerable<int> GetEnqueuedJobIds(string queue, int from, int perPage)
		{
			string sqlQuery = string.Format("select r.JobId from (\n  select jq.JobId, row_number() over (order by jq.Id) as row_num \n  from [{0}].JobQueue jq with (nolock, forceseek)\n  where jq.Queue = @queue and jq.FetchedAt is null\n) as r\nwhere r.row_num between @start and @end", this._storage.SchemaName);
			return this._storage.UseConnection<List<int>>(null, (DbConnection connection) => (from x in connection.Query<SqlServerJobQueueMonitoringApi.JobIdDto>(sqlQuery, new
				{
					queue = queue,
					start = @from + 1,
					end = @from + perPage
				}, null, true, this._storage.CommandTimeout, null).ToList<SqlServerJobQueueMonitoringApi.JobIdDto>()
				select (int)x.JobId).ToList<int>());
		}

		// Token: 0x06000123 RID: 291 RVA: 0x0000701C File Offset: 0x0000521C
		public IEnumerable<int> GetFetchedJobIds(string queue, int from, int perPage)
		{
			string fetchedJobsSql = string.Format("\nselect r.JobId from (\n  select jq.JobId, jq.FetchedAt, row_number() over (order by jq.Id) as row_num \n  from [{0}].JobQueue jq with (nolock, forceseek)\n  where jq.Queue = @queue and jq.FetchedAt is not null\n) as r\nwhere r.row_num between @start and @end", this._storage.SchemaName);
			return this._storage.UseConnection<List<int>>(null, (DbConnection connection) => (from x in connection.Query<SqlServerJobQueueMonitoringApi.JobIdDto>(fetchedJobsSql, new
				{
					queue = queue,
					start = @from + 1,
					end = @from + perPage
				}, null, true, null, null).ToList<SqlServerJobQueueMonitoringApi.JobIdDto>()
				select (int)x.JobId).ToList<int>());
		}

		// Token: 0x06000124 RID: 292 RVA: 0x0000707C File Offset: 0x0000527C
		public EnqueuedAndFetchedCountDto GetEnqueuedAndFetchedCount(string queue)
		{
			string sqlQuery = string.Format("\nselect sum(Enqueued) as EnqueuedCount, sum(Fetched) as FetchedCount \nfrom (\n    select \n        case when FetchedAt is null then 1 else 0 end as Enqueued,\n        case when FetchedAt is not null then 1 else 0 end as Fetched\n    from [{0}].JobQueue with (nolock, forceseek)\n    where Queue = @queue\n) q", this._storage.SchemaName);
			return this._storage.UseConnection<EnqueuedAndFetchedCountDto>(null, delegate(DbConnection connection)
			{
				object obj = connection.Query(sqlQuery, new { queue }, null, true, null, null).Single<object>();
				EnqueuedAndFetchedCountDto enqueuedAndFetchedCountDto = new EnqueuedAndFetchedCountDto();
				EnqueuedAndFetchedCountDto enqueuedAndFetchedCountDto2 = enqueuedAndFetchedCountDto;
				if (SqlServerJobQueueMonitoringApi.<>o__9.<>p__1 == null)
				{
					SqlServerJobQueueMonitoringApi.<>o__9.<>p__1 = CallSite<Func<CallSite, object, int?>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(int?), typeof(SqlServerJobQueueMonitoringApi)));
				}
				Func<CallSite, object, int?> target = SqlServerJobQueueMonitoringApi.<>o__9.<>p__1.Target;
				CallSite <>p__ = SqlServerJobQueueMonitoringApi.<>o__9.<>p__1;
				if (SqlServerJobQueueMonitoringApi.<>o__9.<>p__0 == null)
				{
					SqlServerJobQueueMonitoringApi.<>o__9.<>p__0 = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, "EnqueuedCount", typeof(SqlServerJobQueueMonitoringApi), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
				}
				enqueuedAndFetchedCountDto2.EnqueuedCount = target(<>p__, SqlServerJobQueueMonitoringApi.<>o__9.<>p__0.Target(SqlServerJobQueueMonitoringApi.<>o__9.<>p__0, obj));
				EnqueuedAndFetchedCountDto enqueuedAndFetchedCountDto3 = enqueuedAndFetchedCountDto;
				if (SqlServerJobQueueMonitoringApi.<>o__9.<>p__3 == null)
				{
					SqlServerJobQueueMonitoringApi.<>o__9.<>p__3 = CallSite<Func<CallSite, object, int?>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(int?), typeof(SqlServerJobQueueMonitoringApi)));
				}
				Func<CallSite, object, int?> target2 = SqlServerJobQueueMonitoringApi.<>o__9.<>p__3.Target;
				CallSite <>p__2 = SqlServerJobQueueMonitoringApi.<>o__9.<>p__3;
				if (SqlServerJobQueueMonitoringApi.<>o__9.<>p__2 == null)
				{
					SqlServerJobQueueMonitoringApi.<>o__9.<>p__2 = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, "FetchedCount", typeof(SqlServerJobQueueMonitoringApi), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
				}
				enqueuedAndFetchedCountDto3.FetchedCount = target2(<>p__2, SqlServerJobQueueMonitoringApi.<>o__9.<>p__2.Target(SqlServerJobQueueMonitoringApi.<>o__9.<>p__2, obj));
				return enqueuedAndFetchedCountDto;
			});
		}

		// Token: 0x0400007C RID: 124
		private static readonly TimeSpan QueuesCacheTimeout = TimeSpan.FromSeconds(5.0);

		// Token: 0x0400007D RID: 125
		private readonly SqlServerStorage _storage;

		// Token: 0x0400007E RID: 126
		private readonly object _cacheLock = new object();

		// Token: 0x0400007F RID: 127
		private List<string> _queuesCache = new List<string>();

		// Token: 0x04000080 RID: 128
		private DateTime _cacheUpdated;

		// Token: 0x02000067 RID: 103
		private class JobIdDto
		{
			// Token: 0x17000095 RID: 149
			// (get) Token: 0x06000379 RID: 889 RVA: 0x00012B0C File Offset: 0x00010D0C
			// (set) Token: 0x0600037A RID: 890 RVA: 0x00012B14 File Offset: 0x00010D14
			[UsedImplicitly]
			public long JobId { get; set; }
		}
	}
}
