using System;
using System.Collections.Generic;
using System.Linq;
using Hangfire.Annotations;
using Hangfire.Batches.States;
using Hangfire.Storage;
using Newtonsoft.Json;

namespace Hangfire.Batches
{
	// Token: 0x02000015 RID: 21
	public static class BatchJobStorageExtensions
	{
		// Token: 0x0600006D RID: 109 RVA: 0x00003E55 File Offset: 0x00002055
		public static JobStorageConnection AsJobStorageConnection(this IStorageConnection connection)
		{
			JobStorageConnection jobStorageConnection = connection as JobStorageConnection;
			if (jobStorageConnection == null)
			{
				throw new NotSupportedException("Batches are not supported for your current job storage implementation.");
			}
			return jobStorageConnection;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00003E6B File Offset: 0x0000206B
		public static JobStorageTransaction AsJobStorageTransaction(this IWriteOnlyTransaction transaction)
		{
			JobStorageTransaction jobStorageTransaction = transaction as JobStorageTransaction;
			if (jobStorageTransaction == null)
			{
				throw new NotSupportedException("Batches are not supported for your current job storage implementation.");
			}
			return jobStorageTransaction;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00003E81 File Offset: 0x00002081
		public static IDisposable AcquireDistributedBatchLock([NotNull] this IStorageConnection connection, [NotNull] string batchId, TimeSpan timeout)
		{
			if (connection == null)
			{
				throw new ArgumentNullException("connection");
			}
			if (batchId == null)
			{
				throw new ArgumentNullException("batchId");
			}
			return connection.AcquireDistributedLock(string.Format("batch:{0}:lock", batchId), timeout);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00003EB4 File Offset: 0x000020B4
		[CanBeNull]
		public static IReadOnlyDictionary<string, string> GetBatch([NotNull] this IStorageConnection connection, [NotNull] string batchId)
		{
			if (connection == null)
			{
				throw new ArgumentNullException("connection");
			}
			if (batchId == null)
			{
				throw new ArgumentNullException("batchId");
			}
			Dictionary<string, string> allEntriesFromHash = connection.GetAllEntriesFromHash(string.Format("batch:{0}", batchId));
			if (allEntriesFromHash == null || allEntriesFromHash.Count == 0)
			{
				return null;
			}
			return allEntriesFromHash;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00003F00 File Offset: 0x00002100
		[CanBeNull]
		public static IBatchState GetBatchState([NotNull] this IStorageConnection connection, [NotNull] string batchId)
		{
			if (connection == null)
			{
				throw new ArgumentNullException("connection");
			}
			if (batchId == null)
			{
				throw new ArgumentNullException("batchId");
			}
			Dictionary<string, string> allEntriesFromHash = connection.GetAllEntriesFromHash(string.Format("batch:{0}:state", batchId));
			if (allEntriesFromHash == null || allEntriesFromHash.Count == 0)
			{
				return null;
			}
			if (!allEntriesFromHash.ContainsKey("Data"))
			{
				return null;
			}
			return JsonConvert.DeserializeObject<IBatchState>(BatchJobStorageExtensions.GetCorrectedSerializedState(allEntriesFromHash["Data"]), BatchJobStorageExtensions.SerializerSettings);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00003F74 File Offset: 0x00002174
		public static void SetBatchState([NotNull] this IWriteOnlyTransaction transaction, [NotNull] string batchId, [NotNull] IBatchState state)
		{
			if (transaction == null)
			{
				throw new ArgumentNullException("transaction");
			}
			if (batchId == null)
			{
				throw new ArgumentNullException("batchId");
			}
			if (state == null)
			{
				throw new ArgumentNullException("state");
			}
			state.CreatedAt = DateTime.UtcNow;
			transaction.SetRangeInHash(string.Format("batch:{0}:state", batchId), new Dictionary<string, string> { 
			{
				"Data",
				JsonConvert.SerializeObject(state, BatchJobStorageExtensions.SerializerSettings)
			} });
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00003FE4 File Offset: 0x000021E4
		public static void AddBatchState([NotNull] this IWriteOnlyTransaction transaction, [NotNull] string batchId, [NotNull] IBatchState state)
		{
			if (transaction == null)
			{
				throw new ArgumentNullException("transaction");
			}
			if (batchId == null)
			{
				throw new ArgumentNullException("batchId");
			}
			if (state == null)
			{
				throw new ArgumentNullException("state");
			}
			state.CreatedAt = DateTime.UtcNow;
			transaction.InsertToList(string.Format("batch:{0}:states", batchId), JsonConvert.SerializeObject(state, BatchJobStorageExtensions.SerializerSettings));
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00004044 File Offset: 0x00002244
		public static List<IBatchState> GetBatchStates([NotNull] this JobStorageConnection connection, [NotNull] string batchId)
		{
			if (connection == null)
			{
				throw new ArgumentNullException("connection");
			}
			if (batchId == null)
			{
				throw new ArgumentNullException("batchId");
			}
			return (from x in connection.GetAllItemsFromList(string.Format("batch:{0}:states", batchId))
				select JsonConvert.DeserializeObject<IBatchState>(BatchJobStorageExtensions.GetCorrectedSerializedState(x), BatchJobStorageExtensions.SerializerSettings)).ToList<IBatchState>();
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000040A8 File Offset: 0x000022A8
		public static void ExpireBatch([NotNull] this IWriteOnlyTransaction transaction, [NotNull] string batchId, TimeSpan expireIn)
		{
			if (transaction == null)
			{
				throw new ArgumentNullException("transaction");
			}
			if (batchId == null)
			{
				throw new ArgumentNullException("batchId");
			}
			JobStorageTransaction jobStorageTransaction = transaction as JobStorageTransaction;
			if (jobStorageTransaction == null)
			{
				throw new NotSupportedException("Batches are not supported for your current job storage implementation.");
			}
			jobStorageTransaction.ExpireHash(string.Format("batch:{0}", batchId), expireIn);
			jobStorageTransaction.ExpireHash(string.Format("batch:{0}:state", batchId), expireIn);
			jobStorageTransaction.ExpireList(string.Format("batch:{0}:states", batchId), expireIn);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x0000411C File Offset: 0x0000231C
		public static void PersistBatch([NotNull] this IWriteOnlyTransaction transaction, [NotNull] string batchId)
		{
			if (transaction == null)
			{
				throw new ArgumentNullException("transaction");
			}
			if (batchId == null)
			{
				throw new ArgumentNullException("batchId");
			}
			JobStorageTransaction jobStorageTransaction = transaction as JobStorageTransaction;
			if (jobStorageTransaction == null)
			{
				throw new NotSupportedException("Batches are not supported for your current job storage implementation.");
			}
			jobStorageTransaction.PersistHash(string.Format("batch:{0}", batchId));
			jobStorageTransaction.PersistHash(string.Format("batch:{0}:state", batchId));
			jobStorageTransaction.PersistList(string.Format("batch:{0}:states", batchId));
		}

		// Token: 0x06000077 RID: 119 RVA: 0x0000418B File Offset: 0x0000238B
		public static TimeSpan GetBatchTtl([NotNull] this JobStorageConnection connection, [NotNull] string batchId)
		{
			if (connection == null)
			{
				throw new ArgumentNullException("connection");
			}
			if (batchId == null)
			{
				throw new ArgumentNullException("batchId");
			}
			return connection.GetHashTtl(string.Format("batch:{0}", batchId));
		}

		// Token: 0x06000078 RID: 120 RVA: 0x000041BA File Offset: 0x000023BA
		private static string GetCorrectedSerializedState(string serializedState)
		{
			return serializedState.Replace("\"Hangfire.Batches.BatchAwaitingState, Hangfire.Pro\"", "\"Hangfire.Batches.States.BatchAwaitingState, Hangfire.Pro\"");
		}

		// Token: 0x0400002B RID: 43
		internal static readonly JsonSerializerSettings SerializerSettings = new JsonSerializerSettings
		{
			TypeNameHandling = TypeNameHandling.Objects,
			DefaultValueHandling = DefaultValueHandling.Ignore
		};
	}
}
