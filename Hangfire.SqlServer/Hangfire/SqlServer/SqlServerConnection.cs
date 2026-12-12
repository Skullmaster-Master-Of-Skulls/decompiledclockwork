using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Threading;
using Dapper;
using Hangfire.Annotations;
using Hangfire.Common;
using Hangfire.Server;
using Hangfire.SqlServer.Entities;
using Hangfire.Storage;

namespace Hangfire.SqlServer
{
	// Token: 0x02000030 RID: 48
	internal class SqlServerConnection : JobStorageConnection
	{
		// Token: 0x0600015D RID: 349 RVA: 0x00007A4C File Offset: 0x00005C4C
		public SqlServerConnection([NotNull] SqlServerStorage storage)
		{
			if (storage == null)
			{
				throw new ArgumentNullException("storage");
			}
			this._storage = storage;
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00007A78 File Offset: 0x00005C78
		public override void Dispose()
		{
			if (this._dedicatedConnection != null)
			{
				this._dedicatedConnection.Dispose();
				this._dedicatedConnection = null;
			}
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00007A98 File Offset: 0x00005C98
		public override IWriteOnlyTransaction CreateWriteTransaction()
		{
			return new SqlServerWriteOnlyTransaction(this._storage, () => this._dedicatedConnection);
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00007AB4 File Offset: 0x00005CB4
		public override IDisposable AcquireDistributedLock([NotNull] string resource, TimeSpan timeout)
		{
			if (string.IsNullOrWhiteSpace(resource))
			{
				throw new ArgumentNullException("resource");
			}
			return this.AcquireLock(string.Format("{0}:{1}", this._storage.SchemaName, resource), timeout);
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00007AEC File Offset: 0x00005CEC
		public override IFetchedJob FetchNextJob(string[] queues, CancellationToken cancellationToken)
		{
			if (queues == null || queues.Length == 0)
			{
				throw new ArgumentNullException("queues");
			}
			IPersistentJobQueueProvider[] array = queues.Select<string, IPersistentJobQueueProvider>((string queue) => this._storage.QueueProviders.GetProvider(queue)).Distinct<IPersistentJobQueueProvider>().ToArray<IPersistentJobQueueProvider>();
			if (array.Length != 1)
			{
				throw new InvalidOperationException(string.Format("Multiple provider instances registered for queues: {0}. You should choose only one type of persistent queues per server instance.", string.Join(", ", queues)));
			}
			return array[0].GetJobQueue().Dequeue(queues, cancellationToken);
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00007B64 File Offset: 0x00005D64
		public override string CreateExpiredJob(Job job, IDictionary<string, string> parameters, DateTime createdAt, TimeSpan expireIn)
		{
			if (job == null)
			{
				throw new ArgumentNullException("job");
			}
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			string createJobSql = string.Format("insert into [{0}].Job (InvocationData, Arguments, CreatedAt, ExpireAt)\noutput inserted.Id\nvalues (@invocationData, @arguments, @createdAt, @expireAt)", this._storage.SchemaName);
			InvocationData invocationData = InvocationData.Serialize(job);
			return this._storage.UseConnection<string>(this._dedicatedConnection, delegate(DbConnection connection)
			{
				string text = connection.ExecuteScalar<long>(createJobSql, new
				{
					invocationData = JobHelper.ToJson(invocationData),
					arguments = invocationData.Arguments,
					createdAt = createdAt,
					expireAt = createdAt.Add(expireIn)
				}, null, this._storage.CommandTimeout, null).ToString();
				if (parameters.Count > 0)
				{
					string text2 = string.Format("insert into [{0}].JobParameter (JobId, Name, Value)\nvalues (@jobId, @name, @value)", this._storage.SchemaName);
					using (SqlCommandBatch sqlCommandBatch = new SqlCommandBatch(this._storage.CommandBatchMaxTimeout != null))
					{
						foreach (KeyValuePair<string, string> keyValuePair in parameters)
						{
							sqlCommandBatch.Append(text2, new SqlParameter[]
							{
								new SqlParameter("@jobId", long.Parse(text)),
								new SqlParameter("@name", keyValuePair.Key),
								new SqlParameter("@value", keyValuePair.Value ?? DBNull.Value)
							});
						}
						sqlCommandBatch.Connection = connection;
						sqlCommandBatch.CommandTimeout = this._storage.CommandTimeout;
						sqlCommandBatch.CommandBatchMaxTimeout = this._storage.CommandBatchMaxTimeout;
						sqlCommandBatch.ExecuteNonQuery();
					}
				}
				return text;
			});
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00007C04 File Offset: 0x00005E04
		public override JobData GetJobData(string id)
		{
			if (id == null)
			{
				throw new ArgumentNullException("id");
			}
			string sql = string.Format("select InvocationData, StateName, Arguments, CreatedAt from [{0}].Job with (readcommittedlock) where Id = @id", this._storage.SchemaName);
			return this._storage.UseConnection<JobData>(this._dedicatedConnection, delegate(DbConnection connection)
			{
				SqlJob sqlJob = connection.Query<SqlJob>(sql, new
				{
					id = long.Parse(id)
				}, null, true, this._storage.CommandTimeout, null).SingleOrDefault<SqlJob>();
				if (sqlJob == null)
				{
					return null;
				}
				InvocationData invocationData = JobHelper.FromJson<InvocationData>(sqlJob.InvocationData);
				invocationData.Arguments = sqlJob.Arguments;
				Job job = null;
				JobLoadException ex = null;
				try
				{
					job = invocationData.Deserialize();
				}
				catch (JobLoadException ex)
				{
				}
				return new JobData
				{
					Job = job,
					State = sqlJob.StateName,
					CreatedAt = sqlJob.CreatedAt,
					LoadException = ex
				};
			});
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00007C78 File Offset: 0x00005E78
		public override StateData GetStateData(string jobId)
		{
			if (jobId == null)
			{
				throw new ArgumentNullException("jobId");
			}
			string sql = string.Format("select s.Name, s.Reason, s.Data\nfrom [{0}].State s with (readcommittedlock)\ninner join [{1}].Job j with (readcommittedlock) on j.StateId = s.Id\nwhere j.Id = @jobId", this._storage.SchemaName, this._storage.SchemaName);
			return this._storage.UseConnection<StateData>(this._dedicatedConnection, delegate(DbConnection connection)
			{
				SqlState sqlState = connection.Query<SqlState>(sql, new
				{
					jobId = long.Parse(jobId)
				}, null, true, this._storage.CommandTimeout, null).SingleOrDefault<SqlState>();
				if (sqlState == null)
				{
					return null;
				}
				Dictionary<string, string> dictionary = new Dictionary<string, string>(JobHelper.FromJson<Dictionary<string, string>>(sqlState.Data), StringComparer.OrdinalIgnoreCase);
				return new StateData
				{
					Name = sqlState.Name,
					Reason = sqlState.Reason,
					Data = dictionary
				};
			});
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00007CF8 File Offset: 0x00005EF8
		public override void SetJobParameter(string id, string name, string value)
		{
			if (id == null)
			{
				throw new ArgumentNullException("id");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this._storage.UseConnection(this._dedicatedConnection, delegate(DbConnection connection)
			{
				connection.Execute(string.Format(";merge [{0}].JobParameter with (holdlock) as Target\nusing (VALUES (@jobId, @name, @value)) as Source (JobId, Name, Value) \non Target.JobId = Source.JobId AND Target.Name = Source.Name\nwhen matched then update set Value = Source.Value\nwhen not matched then insert (JobId, Name, Value) values (Source.JobId, Source.Name, Source.Value);", this._storage.SchemaName), new
				{
					jobId = long.Parse(id),
					name = name,
					value = value
				}, null, this._storage.CommandTimeout, null);
			});
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00007D74 File Offset: 0x00005F74
		public override string GetJobParameter(string id, string name)
		{
			if (id == null)
			{
				throw new ArgumentNullException("id");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return this._storage.UseConnection<string>(this._dedicatedConnection, (DbConnection connection) => connection.ExecuteScalar<string>(string.Format("select top (1) Value from [{0}].JobParameter with (readcommittedlock) where JobId = @id and Name = @name", this._storage.SchemaName), new
			{
				id = long.Parse(id),
				name = name
			}, null, this._storage.CommandTimeout, null));
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00007DEC File Offset: 0x00005FEC
		public override HashSet<string> GetAllItemsFromSet(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			return this._storage.UseConnection<HashSet<string>>(this._dedicatedConnection, (DbConnection connection) => new HashSet<string>(connection.Query<string>(string.Format("select Value from [{0}].[Set] with (readcommittedlock) where [Key] = @key", this._storage.SchemaName), new { key }, null, true, this._storage.CommandTimeout, null)));
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00007E44 File Offset: 0x00006044
		public override string GetFirstByLowestScoreFromSet(string key, double fromScore, double toScore)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (toScore < fromScore)
			{
				throw new ArgumentException("The `toScore` value must be higher or equal to the `fromScore` value.");
			}
			return this._storage.UseConnection<string>(this._dedicatedConnection, (DbConnection connection) => connection.ExecuteScalar<string>(string.Format("select top 1 Value from [{0}].[Set] with (readcommittedlock) where [Key] = @key and Score between @from and @to order by Score", this._storage.SchemaName), new
			{
				key = key,
				from = fromScore,
				to = toScore
			}, null, this._storage.CommandTimeout, null));
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00007EC8 File Offset: 0x000060C8
		public override void SetRangeInHash(string key, IEnumerable<KeyValuePair<string, string>> keyValuePairs)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (keyValuePairs == null)
			{
				throw new ArgumentNullException("keyValuePairs");
			}
			string sql = string.Format("\nexec sp_getapplock @Resource=@resource, @LockMode=N'Exclusive', @LockOwner=N'Session', @LockTimeout=-1;\n;merge [{0}].Hash with (holdlock) as Target\nusing (VALUES (@key, @field, @value)) as Source ([Key], Field, Value)\non Target.[Key] = Source.[Key] and Target.Field = Source.Field\nwhen matched then update set Value = Source.Value\nwhen not matched then insert ([Key], Field, Value) values (Source.[Key], Source.Field, Source.Value);\nexec sp_releaseapplock @Resource=@resource, @LockOwner=N'Session';", this._storage.SchemaName);
			this._storage.UseTransaction(this._dedicatedConnection, delegate(DbConnection connection, DbTransaction transaction)
			{
				using (SqlCommandBatch sqlCommandBatch = new SqlCommandBatch(this._storage.CommandBatchMaxTimeout != null))
				{
					foreach (KeyValuePair<string, string> keyValuePair in keyValuePairs)
					{
						sqlCommandBatch.Append(sql, new SqlParameter[]
						{
							new SqlParameter("@key", key),
							new SqlParameter("@field", keyValuePair.Key),
							new SqlParameter("@value", keyValuePair.Value ?? DBNull.Value),
							new SqlParameter("@resource", string.Format("{0}:Hash:Lock", this._storage.SchemaName))
						});
					}
					sqlCommandBatch.Connection = connection;
					sqlCommandBatch.Transaction = transaction;
					sqlCommandBatch.CommandTimeout = this._storage.CommandTimeout;
					sqlCommandBatch.CommandBatchMaxTimeout = this._storage.CommandBatchMaxTimeout;
					sqlCommandBatch.ExecuteNonQuery();
				}
			});
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00007F58 File Offset: 0x00006158
		public override Dictionary<string, string> GetAllEntriesFromHash(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			return this._storage.UseConnection<Dictionary<string, string>>(this._dedicatedConnection, delegate(DbConnection connection)
			{
				Dictionary<string, string> dictionary = connection.Query<SqlHash>(string.Format("select Field, Value from [{0}].Hash with (forceseek, readcommittedlock) where [Key] = @key", this._storage.SchemaName), new { key }, null, true, this._storage.CommandTimeout, null).ToDictionary<SqlHash, string, string>((SqlHash x) => x.Field, (SqlHash x) => x.Value);
				if (dictionary.Count == 0)
				{
					return null;
				}
				return dictionary;
			});
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00007FB0 File Offset: 0x000061B0
		public override void AnnounceServer(string serverId, ServerContext context)
		{
			if (serverId == null)
			{
				throw new ArgumentNullException("serverId");
			}
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			ServerData data = new ServerData
			{
				WorkerCount = context.WorkerCount,
				Queues = context.Queues,
				StartedAt = new DateTime?(DateTime.UtcNow)
			};
			this._storage.UseConnection(this._dedicatedConnection, delegate(DbConnection connection)
			{
				connection.Execute(string.Format(";merge [{0}].Server with (holdlock) as Target\nusing (VALUES (@id, @data, @heartbeat)) as Source (Id, Data, Heartbeat)\non Target.Id = Source.Id\nwhen matched then update set Data = Source.Data, LastHeartbeat = Source.Heartbeat\nwhen not matched then insert (Id, Data, LastHeartbeat) values (Source.Id, Source.Data, Source.Heartbeat);", this._storage.SchemaName), new
				{
					id = serverId,
					data = JobHelper.ToJson(data),
					heartbeat = DateTime.UtcNow
				}, null, this._storage.CommandTimeout, null);
			});
		}

		// Token: 0x0600016C RID: 364 RVA: 0x0000804C File Offset: 0x0000624C
		public override void RemoveServer(string serverId)
		{
			if (serverId == null)
			{
				throw new ArgumentNullException("serverId");
			}
			this._storage.UseConnection(this._dedicatedConnection, delegate(DbConnection connection)
			{
				connection.Execute(string.Format("delete from [{0}].Server where Id = @id", this._storage.SchemaName), new
				{
					id = serverId
				}, null, this._storage.CommandTimeout, null);
			});
		}

		// Token: 0x0600016D RID: 365 RVA: 0x000080A4 File Offset: 0x000062A4
		public override void Heartbeat(string serverId)
		{
			if (serverId == null)
			{
				throw new ArgumentNullException("serverId");
			}
			this._storage.UseConnection(this._dedicatedConnection, delegate(DbConnection connection)
			{
				connection.Execute(string.Format("update [{0}].Server set LastHeartbeat = @now where Id = @id", this._storage.SchemaName), new
				{
					now = DateTime.UtcNow,
					id = serverId
				}, null, this._storage.CommandTimeout, null);
			});
		}

		// Token: 0x0600016E RID: 366 RVA: 0x000080FC File Offset: 0x000062FC
		public override int RemoveTimedOutServers(TimeSpan timeOut)
		{
			if (timeOut.Duration() != timeOut)
			{
				throw new ArgumentException("The `timeOut` value must be positive.", "timeOut");
			}
			return this._storage.UseConnection<int>(this._dedicatedConnection, (DbConnection connection) => connection.Execute(string.Format("delete from [{0}].Server where LastHeartbeat < @timeOutAt", this._storage.SchemaName), new
			{
				timeOutAt = DateTime.UtcNow.Add(timeOut.Negate())
			}, null, this._storage.CommandTimeout, null));
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0000816C File Offset: 0x0000636C
		public override long GetSetCount(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			return (long)this._storage.UseConnection<int>(this._dedicatedConnection, (DbConnection connection) => connection.Query<int>(string.Format("select count([Key]) from [{0}].[Set] with (readcommittedlock) where [Key] = @key", this._storage.SchemaName), new { key }, null, true, this._storage.CommandTimeout, null).First<int>());
		}

		// Token: 0x06000170 RID: 368 RVA: 0x000081C8 File Offset: 0x000063C8
		public override List<string> GetRangeFromSet(string key, int startingFrom, int endingAt)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			string query = string.Format("select [Value] from (\n\tselect [Value], row_number() over (order by [Id] ASC) as row_num\n\tfrom [{0}].[Set] with (readcommittedlock)\n\twhere [Key] = @key \n) as s where s.row_num between @startingFrom and @endingAt", this._storage.SchemaName);
			return this._storage.UseConnection<List<string>>(this._dedicatedConnection, (DbConnection connection) => connection.Query<string>(query, new
			{
				key = key,
				startingFrom = startingFrom + 1,
				endingAt = endingAt + 1
			}, null, true, this._storage.CommandTimeout, null).ToList<string>());
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0000824C File Offset: 0x0000644C
		public override TimeSpan GetSetTtl(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			string query = string.Format("select min([ExpireAt]) from [{0}].[Set] with (readcommittedlock) where [Key] = @key", this._storage.SchemaName);
			return this._storage.UseConnection<TimeSpan>(this._dedicatedConnection, delegate(DbConnection connection)
			{
				DateTime? dateTime = connection.ExecuteScalar<DateTime?>(query, new { key }, null, this._storage.CommandTimeout, null);
				if (dateTime == null)
				{
					return TimeSpan.FromSeconds(-1.0);
				}
				return dateTime.Value - DateTime.UtcNow;
			});
		}

		// Token: 0x06000172 RID: 370 RVA: 0x000082C0 File Offset: 0x000064C0
		public override long GetCounter(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			string query = string.Format("select sum(s.[Value]) from (select sum([Value]) as [Value] from [{0}].Counter with (readcommittedlock)\nwhere [Key] = @key\nunion all\nselect [Value] from [{1}].AggregatedCounter with (readcommittedlock)\nwhere [Key] = @key) as s", this._storage.SchemaName, this._storage.SchemaName);
			return this._storage.UseConnection<long>(this._dedicatedConnection, delegate(DbConnection connection)
			{
				long? num = connection.ExecuteScalar<long?>(query, new { key }, null, this._storage.CommandTimeout, null);
				if (num == null)
				{
					return 0L;
				}
				return num.GetValueOrDefault();
			});
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00008340 File Offset: 0x00006540
		public override long GetHashCount(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			string query = string.Format("select count([Id]) from [{0}].Hash with (readcommittedlock) where [Key] = @key", this._storage.SchemaName);
			return this._storage.UseConnection<long>(this._dedicatedConnection, (DbConnection connection) => connection.ExecuteScalar<long>(query, new { key }, null, this._storage.CommandTimeout, null));
		}

		// Token: 0x06000174 RID: 372 RVA: 0x000083B4 File Offset: 0x000065B4
		public override TimeSpan GetHashTtl(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			string query = string.Format("select min([ExpireAt]) from [{0}].Hash with (readcommittedlock) where [Key] = @key", this._storage.SchemaName);
			return this._storage.UseConnection<TimeSpan>(this._dedicatedConnection, delegate(DbConnection connection)
			{
				DateTime? dateTime = connection.ExecuteScalar<DateTime?>(query, new { key }, null, this._storage.CommandTimeout, null);
				if (dateTime == null)
				{
					return TimeSpan.FromSeconds(-1.0);
				}
				return dateTime.Value - DateTime.UtcNow;
			});
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00008428 File Offset: 0x00006628
		public override string GetValueFromHash(string key, string name)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			string query = string.Format("select [Value] from [{0}].Hash with (readcommittedlock)\nwhere [Key] = @key and [Field] = @field", this._storage.SchemaName);
			return this._storage.UseConnection<string>(this._dedicatedConnection, (DbConnection connection) => connection.ExecuteScalar<string>(query, new
			{
				key = key,
				field = name
			}, null, this._storage.CommandTimeout, null));
		}

		// Token: 0x06000176 RID: 374 RVA: 0x000084B8 File Offset: 0x000066B8
		public override long GetListCount(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			string query = string.Format("select count([Id]) from [{0}].List with (readcommittedlock)\nwhere [Key] = @key", this._storage.SchemaName);
			return this._storage.UseConnection<long>(this._dedicatedConnection, (DbConnection connection) => connection.ExecuteScalar<long>(query, new { key }, null, this._storage.CommandTimeout, null));
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0000852C File Offset: 0x0000672C
		public override TimeSpan GetListTtl(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			string query = string.Format("select min([ExpireAt]) from [{0}].List with (readcommittedlock)\nwhere [Key] = @key", this._storage.SchemaName);
			return this._storage.UseConnection<TimeSpan>(this._dedicatedConnection, delegate(DbConnection connection)
			{
				DateTime? dateTime = connection.ExecuteScalar<DateTime?>(query, new { key }, null, this._storage.CommandTimeout, null);
				if (dateTime == null)
				{
					return TimeSpan.FromSeconds(-1.0);
				}
				return dateTime.Value - DateTime.UtcNow;
			});
		}

		// Token: 0x06000178 RID: 376 RVA: 0x000085A0 File Offset: 0x000067A0
		public override List<string> GetRangeFromList(string key, int startingFrom, int endingAt)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			string query = string.Format("select [Value] from (\n\tselect [Value], row_number() over (order by [Id] desc) as row_num \n\tfrom [{0}].List with (readcommittedlock)\n\twhere [Key] = @key \n) as s where s.row_num between @startingFrom and @endingAt", this._storage.SchemaName);
			return this._storage.UseConnection<List<string>>(this._dedicatedConnection, (DbConnection connection) => connection.Query<string>(query, new
			{
				key = key,
				startingFrom = startingFrom + 1,
				endingAt = endingAt + 1
			}, null, true, this._storage.CommandTimeout, null).ToList<string>());
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00008624 File Offset: 0x00006824
		public override List<string> GetAllItemsFromList(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			string query = string.Format("select [Value] from [{0}].List with (readcommittedlock)\nwhere [Key] = @key\norder by [Id] desc", this._storage.SchemaName);
			return this._storage.UseConnection<List<string>>(this._dedicatedConnection, (DbConnection connection) => connection.Query<string>(query, new { key }, null, true, this._storage.CommandTimeout, null).ToList<string>());
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00008698 File Offset: 0x00006898
		private IDisposable AcquireLock(string resource, TimeSpan timeout)
		{
			if (this._dedicatedConnection == null)
			{
				this._dedicatedConnection = this._storage.CreateAndOpenConnection();
			}
			Guid guid = Guid.NewGuid();
			if (!this._lockedResources.ContainsKey(resource))
			{
				try
				{
					SqlServerDistributedLock.Acquire(this._dedicatedConnection, resource, timeout);
				}
				catch (Exception)
				{
					this.ReleaseLock(resource, guid, true);
					throw;
				}
				this._lockedResources.Add(resource, new HashSet<Guid>());
			}
			this._lockedResources[resource].Add(guid);
			return new SqlServerConnection.DisposableLock(this, resource, guid);
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00008734 File Offset: 0x00006934
		private void ReleaseLock(string resource, Guid lockId, bool onDisposing)
		{
			try
			{
				if (this._lockedResources.ContainsKey(resource) && this._lockedResources[resource].Contains(lockId) && this._lockedResources[resource].Remove(lockId) && this._lockedResources[resource].Count == 0 && this._lockedResources.Remove(resource) && this._dedicatedConnection.State == ConnectionState.Open)
				{
					SqlServerDistributedLock.Release(this._dedicatedConnection, resource);
				}
				if (this._lockedResources.Count == 0)
				{
					this._storage.ReleaseConnection(this._dedicatedConnection);
					this._dedicatedConnection = null;
				}
			}
			catch (Exception)
			{
				if (!onDisposing)
				{
					throw;
				}
			}
		}

		// Token: 0x04000093 RID: 147
		private readonly SqlServerStorage _storage;

		// Token: 0x04000094 RID: 148
		private readonly Dictionary<string, HashSet<Guid>> _lockedResources = new Dictionary<string, HashSet<Guid>>();

		// Token: 0x04000095 RID: 149
		private DbConnection _dedicatedConnection;

		// Token: 0x02000074 RID: 116
		private class DisposableLock : IDisposable
		{
			// Token: 0x060003A1 RID: 929 RVA: 0x0001321C File Offset: 0x0001141C
			public DisposableLock(SqlServerConnection connection, string resource, Guid lockId)
			{
				this._connection = connection;
				this._resource = resource;
				this._lockId = lockId;
			}

			// Token: 0x060003A2 RID: 930 RVA: 0x0001323C File Offset: 0x0001143C
			public void Dispose()
			{
				this._connection.ReleaseLock(this._resource, this._lockId, true);
			}

			// Token: 0x04000174 RID: 372
			private readonly SqlServerConnection _connection;

			// Token: 0x04000175 RID: 373
			private readonly string _resource;

			// Token: 0x04000176 RID: 374
			private readonly Guid _lockId;
		}
	}
}
