using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Runtime.CompilerServices;
using Dapper;
using Hangfire.Annotations;
using Hangfire.Common;
using Hangfire.SqlServer.Entities;
using Hangfire.States;
using Hangfire.Storage;
using Hangfire.Storage.Monitoring;
using Microsoft.CSharp.RuntimeBinder;

namespace Hangfire.SqlServer
{
	// Token: 0x0200002B RID: 43
	internal class SqlServerMonitoringApi : IMonitoringApi
	{
		// Token: 0x060000EF RID: 239 RVA: 0x00005ED8 File Offset: 0x000040D8
		public SqlServerMonitoringApi([NotNull] SqlServerStorage storage, int? jobListLimit)
		{
			if (storage == null)
			{
				throw new ArgumentNullException("storage");
			}
			this._storage = storage;
			this._jobListLimit = jobListLimit;
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00005F00 File Offset: 0x00004100
		public long ScheduledCount()
		{
			return this.UseConnection<long>((DbConnection connection) => this.GetNumberOfJobsByStateName(connection, ScheduledState.StateName));
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00005F14 File Offset: 0x00004114
		public long EnqueuedCount(string queue)
		{
			return (long)(this.GetQueueApi(queue).GetEnqueuedAndFetchedCount(queue).EnqueuedCount ?? 0);
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00005F54 File Offset: 0x00004154
		public long FetchedCount(string queue)
		{
			return (long)(this.GetQueueApi(queue).GetEnqueuedAndFetchedCount(queue).FetchedCount ?? 0);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00005F94 File Offset: 0x00004194
		public long FailedCount()
		{
			return this.UseConnection<long>((DbConnection connection) => this.GetNumberOfJobsByStateName(connection, FailedState.StateName));
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00005FA8 File Offset: 0x000041A8
		public long ProcessingCount()
		{
			return this.UseConnection<long>((DbConnection connection) => this.GetNumberOfJobsByStateName(connection, ProcessingState.StateName));
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00005FBC File Offset: 0x000041BC
		public JobList<ProcessingJobDto> ProcessingJobs(int from, int count)
		{
			return this.UseConnection<JobList<ProcessingJobDto>>((DbConnection connection) => this.GetJobs<ProcessingJobDto>(connection, from, count, ProcessingState.StateName, (SqlJob sqlJob, Job job, SqlServerMonitoringApi.SafeDictionary<string, string> stateData) => new ProcessingJobDto
			{
				Job = job,
				InProcessingState = ProcessingState.StateName.Equals(sqlJob.StateName, StringComparison.OrdinalIgnoreCase),
				ServerId = (stateData.ContainsKey("ServerId") ? stateData["ServerId"] : stateData["ServerName"]),
				StartedAt = JobHelper.DeserializeNullableDateTime(stateData["StartedAt"])
			}));
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00005FFC File Offset: 0x000041FC
		public JobList<ScheduledJobDto> ScheduledJobs(int from, int count)
		{
			return this.UseConnection<JobList<ScheduledJobDto>>((DbConnection connection) => this.GetJobs<ScheduledJobDto>(connection, from, count, ScheduledState.StateName, (SqlJob sqlJob, Job job, SqlServerMonitoringApi.SafeDictionary<string, string> stateData) => new ScheduledJobDto
			{
				Job = job,
				InScheduledState = ScheduledState.StateName.Equals(sqlJob.StateName, StringComparison.OrdinalIgnoreCase),
				EnqueueAt = (JobHelper.DeserializeNullableDateTime(stateData["EnqueueAt"]) ?? DateTime.MinValue),
				ScheduledAt = JobHelper.DeserializeNullableDateTime(stateData["ScheduledAt"])
			}));
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0000603C File Offset: 0x0000423C
		public IDictionary<DateTime, long> SucceededByDatesCount()
		{
			return this.UseConnection<Dictionary<DateTime, long>>((DbConnection connection) => this.GetTimelineStats(connection, "succeeded"));
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00006050 File Offset: 0x00004250
		public IDictionary<DateTime, long> FailedByDatesCount()
		{
			return this.UseConnection<Dictionary<DateTime, long>>((DbConnection connection) => this.GetTimelineStats(connection, "failed"));
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00006064 File Offset: 0x00004264
		public IList<ServerDto> Servers()
		{
			return this.UseConnection<IList<ServerDto>>(delegate(DbConnection connection)
			{
				List<Server> list = connection.Query<Server>(string.Format("select * from [{0}].Server with (nolock)", this._storage.SchemaName), null, null, true, this._storage.CommandTimeout, null).ToList<Server>();
				List<ServerDto> list2 = new List<ServerDto>();
				foreach (Server server in list)
				{
					ServerData serverData = JobHelper.FromJson<ServerData>(server.Data);
					list2.Add(new ServerDto
					{
						Name = server.Id,
						Heartbeat = new DateTime?(server.LastHeartbeat),
						Queues = serverData.Queues,
						StartedAt = (serverData.StartedAt ?? DateTime.MinValue),
						WorkersCount = serverData.WorkerCount
					});
				}
				return list2;
			});
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00006078 File Offset: 0x00004278
		public JobList<FailedJobDto> FailedJobs(int from, int count)
		{
			return this.UseConnection<JobList<FailedJobDto>>((DbConnection connection) => this.GetJobs<FailedJobDto>(connection, from, count, FailedState.StateName, (SqlJob sqlJob, Job job, SqlServerMonitoringApi.SafeDictionary<string, string> stateData) => new FailedJobDto
			{
				Job = job,
				InFailedState = FailedState.StateName.Equals(sqlJob.StateName, StringComparison.OrdinalIgnoreCase),
				Reason = sqlJob.StateReason,
				ExceptionDetails = stateData["ExceptionDetails"],
				ExceptionMessage = stateData["ExceptionMessage"],
				ExceptionType = stateData["ExceptionType"],
				FailedAt = JobHelper.DeserializeNullableDateTime(stateData["FailedAt"])
			}));
		}

		// Token: 0x060000FB RID: 251 RVA: 0x000060B8 File Offset: 0x000042B8
		public JobList<SucceededJobDto> SucceededJobs(int from, int count)
		{
			return this.UseConnection<JobList<SucceededJobDto>>((DbConnection connection) => this.GetJobs<SucceededJobDto>(connection, from, count, SucceededState.StateName, (SqlJob sqlJob, Job job, SqlServerMonitoringApi.SafeDictionary<string, string> stateData) => new SucceededJobDto
			{
				Job = job,
				InSucceededState = SucceededState.StateName.Equals(sqlJob.StateName, StringComparison.OrdinalIgnoreCase),
				Result = stateData["Result"],
				TotalDuration = ((stateData.ContainsKey("PerformanceDuration") && stateData.ContainsKey("Latency")) ? new long?(long.Parse(stateData["PerformanceDuration"]) + long.Parse(stateData["Latency"])) : null),
				SucceededAt = JobHelper.DeserializeNullableDateTime(stateData["SucceededAt"])
			}));
		}

		// Token: 0x060000FC RID: 252 RVA: 0x000060F8 File Offset: 0x000042F8
		public JobList<DeletedJobDto> DeletedJobs(int from, int count)
		{
			return this.UseConnection<JobList<DeletedJobDto>>((DbConnection connection) => this.GetJobs<DeletedJobDto>(connection, from, count, DeletedState.StateName, (SqlJob sqlJob, Job job, SqlServerMonitoringApi.SafeDictionary<string, string> stateData) => new DeletedJobDto
			{
				Job = job,
				InDeletedState = DeletedState.StateName.Equals(sqlJob.StateName, StringComparison.OrdinalIgnoreCase),
				DeletedAt = JobHelper.DeserializeNullableDateTime(stateData["DeletedAt"])
			}));
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00006138 File Offset: 0x00004338
		public IList<QueueWithTopEnqueuedJobsDto> Queues()
		{
			var anon = (from x in this._storage.QueueProviders.Select<IPersistentJobQueueProvider, IPersistentJobQueueMonitoringApi>((IPersistentJobQueueProvider x) => x.GetJobQueueMonitoringApi()).SelectMany((IPersistentJobQueueMonitoringApi x) => x.GetQueues(), (IPersistentJobQueueMonitoringApi monitoring, string queue) => new
				{
					Monitoring = monitoring,
					Queue = queue
				})
				orderby x.Queue
				select x).ToArray();
			List<QueueWithTopEnqueuedJobsDto> list = new List<QueueWithTopEnqueuedJobsDto>(anon.Length);
			var anon2 = anon;
			for (int i = 0; i < anon2.Length; i++)
			{
				var anon3 = anon2[i];
				IEnumerable<int> enqueuedJobIds = anon3.Monitoring.GetEnqueuedJobIds(anon3.Queue, 0, 5);
				EnqueuedAndFetchedCountDto enqueuedAndFetchedCount = anon3.Monitoring.GetEnqueuedAndFetchedCount(anon3.Queue);
				JobList<EnqueuedJobDto> jobList = this.UseConnection<JobList<EnqueuedJobDto>>((DbConnection connection) => this.EnqueuedJobs(connection, enqueuedJobIds.Select<int, long>((int x) => (long)x).ToArray<long>()));
				List<QueueWithTopEnqueuedJobsDto> list2 = list;
				QueueWithTopEnqueuedJobsDto queueWithTopEnqueuedJobsDto = new QueueWithTopEnqueuedJobsDto();
				queueWithTopEnqueuedJobsDto.Name = anon3.Queue;
				queueWithTopEnqueuedJobsDto.Length = (long)(enqueuedAndFetchedCount.EnqueuedCount ?? 0);
				int? fetchedCount = enqueuedAndFetchedCount.FetchedCount;
				queueWithTopEnqueuedJobsDto.Fetched = ((fetchedCount != null) ? new long?((long)fetchedCount.GetValueOrDefault()) : null);
				queueWithTopEnqueuedJobsDto.FirstJobs = jobList;
				list2.Add(queueWithTopEnqueuedJobsDto);
			}
			return list;
		}

		// Token: 0x060000FE RID: 254 RVA: 0x000062E8 File Offset: 0x000044E8
		public JobList<EnqueuedJobDto> EnqueuedJobs(string queue, int from, int perPage)
		{
			IPersistentJobQueueMonitoringApi queueApi = this.GetQueueApi(queue);
			IEnumerable<int> enqueuedJobIds = queueApi.GetEnqueuedJobIds(queue, from, perPage);
			return this.UseConnection<JobList<EnqueuedJobDto>>((DbConnection connection) => this.EnqueuedJobs(connection, enqueuedJobIds.Select<int, long>((int x) => (long)x).ToArray<long>()));
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00006330 File Offset: 0x00004530
		public JobList<FetchedJobDto> FetchedJobs(string queue, int from, int perPage)
		{
			IPersistentJobQueueMonitoringApi queueApi = this.GetQueueApi(queue);
			IEnumerable<int> fetchedJobIds = queueApi.GetFetchedJobIds(queue, from, perPage);
			return this.UseConnection<JobList<FetchedJobDto>>((DbConnection connection) => this.FetchedJobs(connection, fetchedJobIds.Select<int, long>((int x) => (long)x).ToArray<long>()));
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00006378 File Offset: 0x00004578
		public IDictionary<DateTime, long> HourlySucceededJobs()
		{
			return this.UseConnection<Dictionary<DateTime, long>>((DbConnection connection) => this.GetHourlyTimelineStats(connection, "succeeded"));
		}

		// Token: 0x06000101 RID: 257 RVA: 0x0000638C File Offset: 0x0000458C
		public IDictionary<DateTime, long> HourlyFailedJobs()
		{
			return this.UseConnection<Dictionary<DateTime, long>>((DbConnection connection) => this.GetHourlyTimelineStats(connection, "failed"));
		}

		// Token: 0x06000102 RID: 258 RVA: 0x000063A0 File Offset: 0x000045A0
		public JobDetailsDto JobDetails(string jobId)
		{
			return this.UseConnection<JobDetailsDto>(delegate(DbConnection connection)
			{
				string text = string.Format("\nselect * from [{0}].Job with (nolock) where Id = @id\nselect * from [{1}].JobParameter with (nolock) where JobId = @id\nselect * from [{2}].State with (nolock) where JobId = @id order by Id desc", this._storage.SchemaName, this._storage.SchemaName, this._storage.SchemaName);
				JobDetailsDto jobDetailsDto;
				using (SqlMapper.GridReader gridReader = connection.QueryMultiple(text, new
				{
					id = jobId
				}, null, this._storage.CommandTimeout, null))
				{
					SqlJob sqlJob = gridReader.Read<SqlJob>(true).SingleOrDefault<SqlJob>();
					if (sqlJob == null)
					{
						jobDetailsDto = null;
					}
					else
					{
						Dictionary<string, string> dictionary = gridReader.Read<JobParameter>(true).ToDictionary<JobParameter, string, string>((JobParameter x) => x.Name, (JobParameter x) => x.Value);
						List<StateHistoryDto> list = (from x in gridReader.Read<SqlState>(true).ToList<SqlState>()
							select new StateHistoryDto
							{
								StateName = x.Name,
								CreatedAt = x.CreatedAt,
								Reason = x.Reason,
								Data = new SqlServerMonitoringApi.SafeDictionary<string, string>(JobHelper.FromJson<Dictionary<string, string>>(x.Data), StringComparer.OrdinalIgnoreCase)
							}).ToList<StateHistoryDto>();
						jobDetailsDto = new JobDetailsDto
						{
							CreatedAt = new DateTime?(sqlJob.CreatedAt),
							ExpireAt = sqlJob.ExpireAt,
							Job = SqlServerMonitoringApi.DeserializeJob(sqlJob.InvocationData, sqlJob.Arguments),
							History = list,
							Properties = dictionary
						};
					}
				}
				return jobDetailsDto;
			});
		}

		// Token: 0x06000103 RID: 259 RVA: 0x000063D8 File Offset: 0x000045D8
		public long SucceededListCount()
		{
			return this.UseConnection<long>((DbConnection connection) => this.GetNumberOfJobsByStateName(connection, SucceededState.StateName));
		}

		// Token: 0x06000104 RID: 260 RVA: 0x000063EC File Offset: 0x000045EC
		public long DeletedListCount()
		{
			return this.UseConnection<long>((DbConnection connection) => this.GetNumberOfJobsByStateName(connection, DeletedState.StateName));
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00006400 File Offset: 0x00004600
		public StatisticsDto GetStatistics()
		{
			string sql = string.Format("\nset transaction isolation level read committed;\nselect count(Id) from [{0}].Job with (nolock) where StateName = N'Enqueued';\nselect count(Id) from [{0}].Job with (nolock) where StateName = N'Failed';\nselect count(Id) from [{0}].Job with (nolock) where StateName = N'Processing';\nselect count(Id) from [{0}].Job with (nolock) where StateName = N'Scheduled';\nselect count(Id) from [{0}].Server with (nolock);\nselect sum(s.[Value]) from (\n    select sum([Value]) as [Value] from [{0}].Counter with (readpast) where [Key] = N'stats:succeeded'\n    union all\n    select [Value] from [{0}].AggregatedCounter with (nolock) where [Key] = N'stats:succeeded'\n) as s;\nselect sum(s.[Value]) from (\n    select sum([Value]) as [Value] from [{0}].Counter with (readpast) where [Key] = N'stats:deleted'\n    union all\n    select [Value] from [{0}].AggregatedCounter with (nolock) where [Key] = N'stats:deleted'\n) as s;\n\nselect count(*) from [{0}].[Set] with (nolock) where [Key] = N'recurring-jobs';\n                ", this._storage.SchemaName);
			StatisticsDto statisticsDto = this.UseConnection<StatisticsDto>(delegate(DbConnection connection)
			{
				StatisticsDto statisticsDto2 = new StatisticsDto();
				using (SqlMapper.GridReader gridReader = connection.QueryMultiple(sql, null, null, this._storage.CommandTimeout, null))
				{
					statisticsDto2.Enqueued = (long)gridReader.ReadSingle<int>();
					statisticsDto2.Failed = (long)gridReader.ReadSingle<int>();
					statisticsDto2.Processing = (long)gridReader.ReadSingle<int>();
					statisticsDto2.Scheduled = (long)gridReader.ReadSingle<int>();
					statisticsDto2.Servers = (long)gridReader.ReadSingle<int>();
					statisticsDto2.Succeeded = gridReader.ReadSingleOrDefault<long?>() ?? 0L;
					statisticsDto2.Deleted = gridReader.ReadSingleOrDefault<long?>() ?? 0L;
					statisticsDto2.Recurring = (long)gridReader.ReadSingle<int>();
				}
				return statisticsDto2;
			});
			statisticsDto.Queues = (long)this._storage.QueueProviders.SelectMany<IPersistentJobQueueProvider, string>((IPersistentJobQueueProvider x) => x.GetJobQueueMonitoringApi().GetQueues()).Count<string>();
			return statisticsDto;
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0000648C File Offset: 0x0000468C
		private Dictionary<DateTime, long> GetHourlyTimelineStats(DbConnection connection, string type)
		{
			DateTime dateTime = DateTime.UtcNow;
			List<DateTime> list = new List<DateTime>();
			for (int i = 0; i < 24; i++)
			{
				list.Add(dateTime);
				dateTime = dateTime.AddHours(-1.0);
			}
			Dictionary<string, DateTime> dictionary = list.ToDictionary<DateTime, string, DateTime>((DateTime x) => string.Format("stats:{0}:{1}", type, x.ToString("yyyy-MM-dd-HH")), (DateTime x) => x);
			return this.GetTimelineStats(connection, dictionary);
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00006520 File Offset: 0x00004720
		private Dictionary<DateTime, long> GetTimelineStats(DbConnection connection, string type)
		{
			DateTime dateTime = DateTime.UtcNow.Date;
			List<DateTime> list = new List<DateTime>();
			for (int i = 0; i < 7; i++)
			{
				list.Add(dateTime);
				dateTime = dateTime.AddDays(-1.0);
			}
			Dictionary<string, DateTime> dictionary = list.ToDictionary<DateTime, string, DateTime>((DateTime x) => string.Format("stats:{0}:{1}", type, x.ToString("yyyy-MM-dd")), (DateTime x) => x);
			return this.GetTimelineStats(connection, dictionary);
		}

		// Token: 0x06000108 RID: 264 RVA: 0x000065BC File Offset: 0x000047BC
		private Dictionary<DateTime, long> GetTimelineStats(DbConnection connection, IDictionary<string, DateTime> keyMaps)
		{
			string text = string.Format("select [Key], [Value] as [Count] from [{0}].AggregatedCounter with (nolock)\nwhere [Key] in @keys", this._storage.SchemaName);
			Dictionary<string, long> dictionary = connection.Query(text, new
			{
				keys = keyMaps.Keys
			}, null, true, this._storage.CommandTimeout, null).ToDictionary<object, string, long>(delegate(dynamic x)
			{
				if (SqlServerMonitoringApi.<>o__27.<>p__1 == null)
				{
					SqlServerMonitoringApi.<>o__27.<>p__1 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(SqlServerMonitoringApi)));
				}
				Func<CallSite, object, string> target = SqlServerMonitoringApi.<>o__27.<>p__1.Target;
				CallSite <>p__ = SqlServerMonitoringApi.<>o__27.<>p__1;
				if (SqlServerMonitoringApi.<>o__27.<>p__0 == null)
				{
					SqlServerMonitoringApi.<>o__27.<>p__0 = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, "Key", typeof(SqlServerMonitoringApi), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
				}
				return target(<>p__, SqlServerMonitoringApi.<>o__27.<>p__0.Target(SqlServerMonitoringApi.<>o__27.<>p__0, x));
			}, delegate(dynamic x)
			{
				if (SqlServerMonitoringApi.<>o__27.<>p__3 == null)
				{
					SqlServerMonitoringApi.<>o__27.<>p__3 = CallSite<Func<CallSite, object, long>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(long), typeof(SqlServerMonitoringApi)));
				}
				Func<CallSite, object, long> target2 = SqlServerMonitoringApi.<>o__27.<>p__3.Target;
				CallSite <>p__2 = SqlServerMonitoringApi.<>o__27.<>p__3;
				if (SqlServerMonitoringApi.<>o__27.<>p__2 == null)
				{
					SqlServerMonitoringApi.<>o__27.<>p__2 = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, "Count", typeof(SqlServerMonitoringApi), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
				}
				return target2(<>p__2, SqlServerMonitoringApi.<>o__27.<>p__2.Target(SqlServerMonitoringApi.<>o__27.<>p__2, x));
			});
			foreach (string text2 in keyMaps.Keys)
			{
				if (!dictionary.ContainsKey(text2))
				{
					dictionary.Add(text2, 0L);
				}
			}
			Dictionary<DateTime, long> dictionary2 = new Dictionary<DateTime, long>();
			for (int i = 0; i < keyMaps.Count; i++)
			{
				long num = dictionary[keyMaps.ElementAt<KeyValuePair<string, DateTime>>(i).Key];
				dictionary2.Add(keyMaps.ElementAt<KeyValuePair<string, DateTime>>(i).Value, num);
			}
			return dictionary2;
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00006700 File Offset: 0x00004900
		private IPersistentJobQueueMonitoringApi GetQueueApi(string queueName)
		{
			return this._storage.QueueProviders.GetProvider(queueName).GetJobQueueMonitoringApi();
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00006718 File Offset: 0x00004918
		private T UseConnection<T>(Func<DbConnection, T> action)
		{
			return this._storage.UseConnection<T>(null, action);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00006728 File Offset: 0x00004928
		private JobList<EnqueuedJobDto> EnqueuedJobs(DbConnection connection, long[] jobIds)
		{
			string text = string.Format("select j.*, s.Reason as StateReason, s.Data as StateData \nfrom [{0}].Job j with (nolock)\nleft join [{1}].State s with (nolock) on s.Id = j.StateId\nwhere j.Id in @jobIds", this._storage.SchemaName, this._storage.SchemaName);
			Dictionary<long, SqlJob> jobs = connection.Query<SqlJob>(text, new { jobIds }, null, true, this._storage.CommandTimeout, null).ToDictionary<SqlJob, long, SqlJob>((SqlJob x) => x.Id, (SqlJob x) => x);
			return SqlServerMonitoringApi.DeserializeJobs<EnqueuedJobDto>(jobIds.Select<long, SqlJob>(delegate(long jobId)
			{
				if (!jobs.ContainsKey(jobId))
				{
					return new SqlJob
					{
						Id = jobId
					};
				}
				return jobs[jobId];
			}).ToList<SqlJob>(), (SqlJob sqlJob, Job job, SqlServerMonitoringApi.SafeDictionary<string, string> stateData) => new EnqueuedJobDto
			{
				Job = job,
				State = sqlJob.StateName,
				InEnqueuedState = EnqueuedState.StateName.Equals(sqlJob.StateName, StringComparison.OrdinalIgnoreCase),
				EnqueuedAt = (EnqueuedState.StateName.Equals(sqlJob.StateName, StringComparison.OrdinalIgnoreCase) ? JobHelper.DeserializeNullableDateTime(stateData["EnqueuedAt"]) : null)
			});
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00006810 File Offset: 0x00004A10
		private long GetNumberOfJobsByStateName(DbConnection connection, string stateName)
		{
			string text = ((this._jobListLimit != null) ? string.Format("select count(j.Id) from (select top (@limit) Id from [{0}].Job with (nolock) where StateName = @state) as j", this._storage.SchemaName) : string.Format("select count(Id) from [{0}].Job with (nolock) where StateName = @state", this._storage.SchemaName));
			return (long)connection.ExecuteScalar<int>(text, new
			{
				state = stateName,
				limit = this._jobListLimit
			}, null, this._storage.CommandTimeout, null);
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00006890 File Offset: 0x00004A90
		private static Job DeserializeJob(string invocationData, string arguments)
		{
			InvocationData invocationData2 = JobHelper.FromJson<InvocationData>(invocationData);
			invocationData2.Arguments = arguments;
			Job job;
			try
			{
				job = invocationData2.Deserialize();
			}
			catch (JobLoadException)
			{
				job = null;
			}
			return job;
		}

		// Token: 0x0600010E RID: 270 RVA: 0x000068D0 File Offset: 0x00004AD0
		private JobList<TDto> GetJobs<TDto>(DbConnection connection, int from, int count, string stateName, Func<SqlJob, Job, SqlServerMonitoringApi.SafeDictionary<string, string>, TDto> selector)
		{
			string text = string.Format(";with cte as \n(\n  select j.Id, row_number() over (order by j.Id desc) as row_num\n  from [{0}].Job j with (nolock, forceseek)\n  where j.StateName = @stateName\n)\nselect j.*, s.Reason as StateReason, s.Data as StateData\nfrom [{1}].Job j with (nolock)\ninner join cte on cte.Id = j.Id \nleft join [{2}].State s with (nolock) on j.StateId = s.Id\nwhere cte.row_num between @start and @end\norder by j.Id desc", this._storage.SchemaName, this._storage.SchemaName, this._storage.SchemaName);
			return SqlServerMonitoringApi.DeserializeJobs<TDto>(connection.Query<SqlJob>(text, new
			{
				stateName = stateName,
				start = from + 1,
				end = from + count
			}, null, true, this._storage.CommandTimeout, null).ToList<SqlJob>(), selector);
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00006944 File Offset: 0x00004B44
		private static JobList<TDto> DeserializeJobs<TDto>(ICollection<SqlJob> jobs, Func<SqlJob, Job, SqlServerMonitoringApi.SafeDictionary<string, string>, TDto> selector)
		{
			List<KeyValuePair<string, TDto>> list = new List<KeyValuePair<string, TDto>>(jobs.Count);
			foreach (SqlJob sqlJob in jobs)
			{
				TDto tdto = default(TDto);
				if (sqlJob.InvocationData != null)
				{
					Dictionary<string, string> dictionary = JobHelper.FromJson<Dictionary<string, string>>(sqlJob.StateData);
					SqlServerMonitoringApi.SafeDictionary<string, string> safeDictionary = ((dictionary != null) ? new SqlServerMonitoringApi.SafeDictionary<string, string>(dictionary, StringComparer.OrdinalIgnoreCase) : null);
					tdto = selector(sqlJob, SqlServerMonitoringApi.DeserializeJob(sqlJob.InvocationData, sqlJob.Arguments), safeDictionary);
				}
				list.Add(new KeyValuePair<string, TDto>(sqlJob.Id.ToString(), tdto));
			}
			return new JobList<TDto>(list);
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00006A14 File Offset: 0x00004C14
		private JobList<FetchedJobDto> FetchedJobs(DbConnection connection, IEnumerable<long> jobIds)
		{
			string text = string.Format("select j.*, s.Reason as StateReason, s.Data as StateData \nfrom [{0}].Job j with (nolock)\nleft join [{1}].State s with (nolock) on s.Id = j.StateId\nwhere j.Id in @jobIds", this._storage.SchemaName, this._storage.SchemaName);
			List<SqlJob> list = connection.Query<SqlJob>(text, new { jobIds }, null, true, this._storage.CommandTimeout, null).ToList<SqlJob>();
			List<KeyValuePair<string, FetchedJobDto>> list2 = new List<KeyValuePair<string, FetchedJobDto>>(list.Count);
			foreach (SqlJob sqlJob in list)
			{
				list2.Add(new KeyValuePair<string, FetchedJobDto>(sqlJob.Id.ToString(), new FetchedJobDto
				{
					Job = SqlServerMonitoringApi.DeserializeJob(sqlJob.InvocationData, sqlJob.Arguments),
					State = sqlJob.StateName
				}));
			}
			return new JobList<FetchedJobDto>(list2);
		}

		// Token: 0x04000077 RID: 119
		private readonly SqlServerStorage _storage;

		// Token: 0x04000078 RID: 120
		private readonly int? _jobListLimit;

		/// <summary>
		/// Overloaded dictionary that doesn't throw if given an invalid key
		/// Fixes issues such as https://github.com/HangfireIO/Hangfire/issues/871
		/// </summary>
		// Token: 0x02000056 RID: 86
		private class SafeDictionary<TKey, TValue> : Dictionary<TKey, TValue>
		{
			// Token: 0x06000343 RID: 835 RVA: 0x00011FC8 File Offset: 0x000101C8
			public SafeDictionary(IDictionary<TKey, TValue> dictionary, IEqualityComparer<TKey> comparer)
				: base(dictionary, comparer)
			{
			}

			// Token: 0x17000094 RID: 148
			public TValue this[TKey i]
			{
				get
				{
					if (!base.ContainsKey(i))
					{
						return default(TValue);
					}
					return base[i];
				}
				set
				{
					base[i] = value;
				}
			}
		}
	}
}
