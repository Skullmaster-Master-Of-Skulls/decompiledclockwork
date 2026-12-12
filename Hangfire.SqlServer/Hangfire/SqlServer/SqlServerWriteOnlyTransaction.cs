using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SqlClient;
using Hangfire.Annotations;
using Hangfire.Common;
using Hangfire.States;
using Hangfire.Storage;

namespace Hangfire.SqlServer
{
	// Token: 0x02000031 RID: 49
	internal class SqlServerWriteOnlyTransaction : JobStorageTransaction
	{
		// Token: 0x0600017E RID: 382 RVA: 0x0000882C File Offset: 0x00006A2C
		public SqlServerWriteOnlyTransaction([NotNull] SqlServerStorage storage, Func<DbConnection> dedicatedConnectionFunc)
		{
			if (storage == null)
			{
				throw new ArgumentNullException("storage");
			}
			this._storage = storage;
			this._dedicatedConnectionFunc = dedicatedConnectionFunc;
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00008890 File Offset: 0x00006A90
		public override void Commit()
		{
			this._storage.UseTransaction(this._dedicatedConnectionFunc(), delegate(DbConnection connection, DbTransaction transaction)
			{
				using (SqlCommandBatch sqlCommandBatch = new SqlCommandBatch(this._storage.CommandBatchMaxTimeout != null))
				{
					sqlCommandBatch.Append("set xact_abort on;set nocount on;", new SqlParameter[0]);
					foreach (string text in this._lockedResources)
					{
						sqlCommandBatch.Append("exec sp_getapplock @Resource=@resource, @LockMode=N'Exclusive'", new SqlParameter[]
						{
							new SqlParameter("@resource", text)
						});
					}
					foreach (Tuple<string, SqlParameter[]> tuple in this._commandQueue)
					{
						sqlCommandBatch.Append(tuple.Item1, tuple.Item2);
					}
					sqlCommandBatch.Connection = connection;
					sqlCommandBatch.Transaction = transaction;
					sqlCommandBatch.CommandTimeout = this._storage.CommandTimeout;
					sqlCommandBatch.CommandBatchMaxTimeout = this._storage.CommandBatchMaxTimeout;
					sqlCommandBatch.ExecuteNonQuery();
					foreach (Action<DbConnection, DbTransaction> action2 in this._queueCommandQueue)
					{
						action2(connection, transaction);
					}
				}
			});
			foreach (Action action in this._afterCommitCommandQueue)
			{
				action();
			}
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00008908 File Offset: 0x00006B08
		public override void ExpireJob(string jobId, TimeSpan expireIn)
		{
			this.QueueCommand(string.Format("update [{0}].Job set ExpireAt = @expireAt where Id = @id", this._storage.SchemaName), new SqlParameter[]
			{
				new SqlParameter("@expireAt", DateTime.UtcNow.Add(expireIn)),
				new SqlParameter("@id", long.Parse(jobId))
			});
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00008974 File Offset: 0x00006B74
		private void QueueCommand(string commandText, params SqlParameter[] parameters)
		{
			this._commandQueue.Enqueue(new Tuple<string, SqlParameter[]>(commandText, parameters));
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00008988 File Offset: 0x00006B88
		public override void PersistJob(string jobId)
		{
			this.QueueCommand(string.Format("update [{0}].Job set ExpireAt = NULL where Id = @id", this._storage.SchemaName), new SqlParameter[]
			{
				new SqlParameter("@id", long.Parse(jobId))
			});
		}

		// Token: 0x06000183 RID: 387 RVA: 0x000089D4 File Offset: 0x00006BD4
		public override void SetJobState(string jobId, IState state)
		{
			string text = string.Format("insert into [{0}].State (JobId, Name, Reason, CreatedAt, Data)\nvalues (@jobId, @name, @reason, @createdAt, @data);\nupdate [{1}].Job set StateId = SCOPE_IDENTITY(), StateName = @name where Id = @id;", this._storage.SchemaName, this._storage.SchemaName);
			string text2 = text;
			SqlParameter[] array = new SqlParameter[6];
			array[0] = new SqlParameter("@jobId", long.Parse(jobId));
			array[1] = new SqlParameter("@name", state.Name);
			int num = 2;
			string text3 = "@reason";
			string reason = state.Reason;
			array[num] = new SqlParameter(text3, ((reason != null) ? reason.Substring(0, Math.Min(99, state.Reason.Length)) : null) ?? DBNull.Value);
			array[3] = new SqlParameter("@createdAt", DateTime.UtcNow);
			array[4] = new SqlParameter("@data", JobHelper.ToJson(state.SerializeData()) ?? DBNull.Value);
			array[5] = new SqlParameter("@id", long.Parse(jobId));
			this.QueueCommand(text2, array);
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00008AD8 File Offset: 0x00006CD8
		public override void AddJobState(string jobId, IState state)
		{
			string text = string.Format("insert into [{0}].State (JobId, Name, Reason, CreatedAt, Data)\nvalues (@jobId, @name, @reason, @createdAt, @data)", this._storage.SchemaName);
			string text2 = text;
			SqlParameter[] array = new SqlParameter[5];
			array[0] = new SqlParameter("@jobId", long.Parse(jobId));
			array[1] = new SqlParameter("@name", state.Name);
			int num = 2;
			string text3 = "@reason";
			string reason = state.Reason;
			array[num] = new SqlParameter(text3, ((reason != null) ? reason.Substring(0, Math.Min(99, state.Reason.Length)) : null) ?? DBNull.Value);
			array[3] = new SqlParameter("@createdAt", DateTime.UtcNow);
			array[4] = new SqlParameter("@data", JobHelper.ToJson(state.SerializeData()) ?? DBNull.Value);
			this.QueueCommand(text2, array);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00008BB8 File Offset: 0x00006DB8
		public override void AddToQueue(string queue, string jobId)
		{
			IPersistentJobQueueProvider provider = this._storage.QueueProviders.GetProvider(queue);
			IPersistentJobQueue persistentQueue = provider.GetJobQueue();
			this._queueCommandQueue.Enqueue(delegate(DbConnection connection, DbTransaction transaction)
			{
				persistentQueue.Enqueue(connection, queue, jobId);
			});
			if (persistentQueue.GetType() == typeof(SqlServerJobQueue))
			{
				this._afterCommitCommandQueue.Enqueue(delegate
				{
					SqlServerJobQueue.NewItemInQueueEvent.Set();
				});
			}
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00008C64 File Offset: 0x00006E64
		public override void IncrementCounter(string key)
		{
			this.QueueCommand(string.Format("insert into [{0}].Counter ([Key], [Value]) values (@key, @value)", this._storage.SchemaName), new SqlParameter[]
			{
				new SqlParameter("@key", key),
				new SqlParameter("@value", 1)
			});
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00008CB8 File Offset: 0x00006EB8
		public override void IncrementCounter(string key, TimeSpan expireIn)
		{
			this.QueueCommand(string.Format("insert into [{0}].Counter ([Key], [Value], [ExpireAt]) values (@key, @value, @expireAt)", this._storage.SchemaName), new SqlParameter[]
			{
				new SqlParameter("@key", key),
				new SqlParameter("@value", 1),
				new SqlParameter("@expireAt", DateTime.UtcNow.Add(expireIn))
			});
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00008D2C File Offset: 0x00006F2C
		public override void DecrementCounter(string key)
		{
			this.QueueCommand(string.Format("insert into [{0}].Counter ([Key], [Value]) values (@key, @value)", this._storage.SchemaName), new SqlParameter[]
			{
				new SqlParameter("@key", key),
				new SqlParameter("@value", -1)
			});
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00008D80 File Offset: 0x00006F80
		public override void DecrementCounter(string key, TimeSpan expireIn)
		{
			this.QueueCommand(string.Format("insert into [{0}].Counter ([Key], [Value], [ExpireAt]) values (@key, @value, @expireAt)", this._storage.SchemaName), new SqlParameter[]
			{
				new SqlParameter("@key", key),
				new SqlParameter("@value", -1),
				new SqlParameter("@expireAt", DateTime.UtcNow.Add(expireIn))
			});
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00008DF4 File Offset: 0x00006FF4
		public override void AddToSet(string key, string value)
		{
			this.AddToSet(key, value, 0.0);
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00008E08 File Offset: 0x00007008
		public override void AddToSet(string key, string value, double score)
		{
			string text = string.Format(";merge [{0}].[Set] with (holdlock) as Target\nusing (VALUES (@key, @value, @score)) as Source ([Key], Value, Score)\non Target.[Key] = Source.[Key] and Target.Value = Source.Value\nwhen matched then update set Score = Source.Score\nwhen not matched then insert ([Key], Value, Score) values (Source.[Key], Source.Value, Source.Score);", this._storage.SchemaName);
			this.AcquireSetLock();
			this.QueueCommand(text, new SqlParameter[]
			{
				new SqlParameter("@key", key),
				new SqlParameter("@value", value),
				new SqlParameter("@score", score)
			});
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00008E74 File Offset: 0x00007074
		public override void RemoveFromSet(string key, string value)
		{
			string text = string.Format("delete from [{0}].[Set] where [Key] = @key and Value = @value", this._storage.SchemaName);
			this.AcquireSetLock();
			this.QueueCommand(text, new SqlParameter[]
			{
				new SqlParameter("@key", key),
				new SqlParameter("@value", value)
			});
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00008ECC File Offset: 0x000070CC
		public override void InsertToList(string key, string value)
		{
			this.AcquireListLock();
			this.QueueCommand(string.Format("insert into [{0}].List ([Key], Value) values (@key, @value);", this._storage.SchemaName), new SqlParameter[]
			{
				new SqlParameter("@key", key),
				new SqlParameter("@value", value)
			});
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00008F20 File Offset: 0x00007120
		public override void RemoveFromList(string key, string value)
		{
			this.AcquireListLock();
			this.QueueCommand(string.Format("delete from [{0}].List where [Key] = @key and Value = @value", this._storage.SchemaName), new SqlParameter[]
			{
				new SqlParameter("@key", key),
				new SqlParameter("@value", value)
			});
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00008F74 File Offset: 0x00007174
		public override void TrimList(string key, int keepStartingFrom, int keepEndingAt)
		{
			string text = string.Format(";with cte as (\n    select row_number() over (order by Id desc) as row_num\n    from [{0}].List\n    where [Key] = @key)\ndelete from cte where row_num not between @start and @end", this._storage.SchemaName);
			this.AcquireListLock();
			this.QueueCommand(text, new SqlParameter[]
			{
				new SqlParameter("@key", key),
				new SqlParameter("@start", keepStartingFrom + 1),
				new SqlParameter("@end", keepEndingAt + 1)
			});
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00008FE8 File Offset: 0x000071E8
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
			string text = string.Format(";merge [{0}].Hash with (holdlock) as Target\nusing (VALUES (@key, @field, @value)) as Source ([Key], Field, Value)\non Target.[Key] = Source.[Key] and Target.Field = Source.Field\nwhen matched then update set Value = Source.Value\nwhen not matched then insert ([Key], Field, Value) values (Source.[Key], Source.Field, Source.Value);", this._storage.SchemaName);
			this.AcquireHashLock();
			foreach (KeyValuePair<string, string> keyValuePair in keyValuePairs)
			{
				this.QueueCommand(text, new SqlParameter[]
				{
					new SqlParameter("@key", key),
					new SqlParameter("@field", keyValuePair.Key),
					new SqlParameter("@value", keyValuePair.Value ?? DBNull.Value)
				});
			}
		}

		// Token: 0x06000191 RID: 401 RVA: 0x000090C0 File Offset: 0x000072C0
		public override void RemoveHash(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			string text = string.Format("delete from [{0}].Hash where [Key] = @key", this._storage.SchemaName);
			this.AcquireHashLock();
			this.QueueCommand(text, new SqlParameter[]
			{
				new SqlParameter("@key", key)
			});
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0000911C File Offset: 0x0000731C
		public override void AddRangeToSet(string key, IList<string> items)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (items == null)
			{
				throw new ArgumentNullException("items");
			}
			string text = string.Format("insert into [{0}].[Set] ([Key], Value, Score)\nvalues (@key, @value, 0.0)", this._storage.SchemaName);
			this.AcquireSetLock();
			foreach (string text2 in items)
			{
				this.QueueCommand(text, new SqlParameter[]
				{
					new SqlParameter("@key", key),
					new SqlParameter("@value", text2)
				});
			}
		}

		// Token: 0x06000193 RID: 403 RVA: 0x000091D0 File Offset: 0x000073D0
		public override void RemoveSet(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			string text = string.Format("delete from [{0}].[Set] where [Key] = @key", this._storage.SchemaName);
			this.AcquireSetLock();
			this.QueueCommand(text, new SqlParameter[]
			{
				new SqlParameter("@key", key)
			});
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0000922C File Offset: 0x0000742C
		public override void ExpireHash(string key, TimeSpan expireIn)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			string text = string.Format("\nupdate [{0}].[Hash] set ExpireAt = @expireAt where [Key] = @key", this._storage.SchemaName);
			this.AcquireHashLock();
			this.QueueCommand(text, new SqlParameter[]
			{
				new SqlParameter("@key", key),
				new SqlParameter("@expireAt", DateTime.UtcNow.Add(expireIn))
			});
		}

		// Token: 0x06000195 RID: 405 RVA: 0x000092A8 File Offset: 0x000074A8
		public override void ExpireSet(string key, TimeSpan expireIn)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			string text = string.Format("\nupdate [{0}].[Set] set ExpireAt = @expireAt where [Key] = @key", this._storage.SchemaName);
			this.AcquireSetLock();
			this.QueueCommand(text, new SqlParameter[]
			{
				new SqlParameter("@key", key),
				new SqlParameter("@expireAt", DateTime.UtcNow.Add(expireIn))
			});
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00009324 File Offset: 0x00007524
		public override void ExpireList(string key, TimeSpan expireIn)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			string text = string.Format("\nupdate [{0}].[List] set ExpireAt = @expireAt where [Key] = @key", this._storage.SchemaName);
			this.AcquireListLock();
			this.QueueCommand(text, new SqlParameter[]
			{
				new SqlParameter("@key", key),
				new SqlParameter("@expireAt", DateTime.UtcNow.Add(expireIn))
			});
		}

		// Token: 0x06000197 RID: 407 RVA: 0x000093A0 File Offset: 0x000075A0
		public override void PersistHash(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			string text = string.Format("\nupdate [{0}].Hash set ExpireAt = null where [Key] = @key", this._storage.SchemaName);
			this.AcquireHashLock();
			this.QueueCommand(text, new SqlParameter[]
			{
				new SqlParameter("@key", key)
			});
		}

		// Token: 0x06000198 RID: 408 RVA: 0x000093FC File Offset: 0x000075FC
		public override void PersistSet(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			string text = string.Format("\nupdate [{0}].[Set] set ExpireAt = null where [Key] = @key", this._storage.SchemaName);
			this.AcquireSetLock();
			this.QueueCommand(text, new SqlParameter[]
			{
				new SqlParameter("@key", key)
			});
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00009458 File Offset: 0x00007658
		public override void PersistList(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			string text = string.Format("\nupdate [{0}].[List] set ExpireAt = null where [Key] = @key", this._storage.SchemaName);
			this.AcquireListLock();
			this.QueueCommand(text, new SqlParameter[]
			{
				new SqlParameter("@key", key)
			});
		}

		// Token: 0x0600019A RID: 410 RVA: 0x000094B4 File Offset: 0x000076B4
		private void AcquireListLock()
		{
			this.AcquireLock("List");
		}

		// Token: 0x0600019B RID: 411 RVA: 0x000094C4 File Offset: 0x000076C4
		private void AcquireSetLock()
		{
			this.AcquireLock("Set");
		}

		// Token: 0x0600019C RID: 412 RVA: 0x000094D4 File Offset: 0x000076D4
		private void AcquireHashLock()
		{
			this.AcquireLock("Hash");
		}

		// Token: 0x0600019D RID: 413 RVA: 0x000094E4 File Offset: 0x000076E4
		private void AcquireLock(string resource)
		{
			this._lockedResources.Add(string.Format("{0}:{1}:Lock", this._storage.SchemaName, resource));
		}

		// Token: 0x04000096 RID: 150
		private readonly Queue<Action<DbConnection, DbTransaction>> _queueCommandQueue = new Queue<Action<DbConnection, DbTransaction>>();

		// Token: 0x04000097 RID: 151
		private readonly Queue<Tuple<string, SqlParameter[]>> _commandQueue = new Queue<Tuple<string, SqlParameter[]>>();

		// Token: 0x04000098 RID: 152
		private readonly Queue<Action> _afterCommitCommandQueue = new Queue<Action>();

		// Token: 0x04000099 RID: 153
		private readonly SortedSet<string> _lockedResources = new SortedSet<string>();

		// Token: 0x0400009A RID: 154
		private readonly SqlServerStorage _storage;

		// Token: 0x0400009B RID: 155
		private readonly Func<DbConnection> _dedicatedConnectionFunc;
	}
}
