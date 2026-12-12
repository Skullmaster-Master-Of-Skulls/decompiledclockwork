using System;
using System.Collections.Generic;
using System.Threading;
using Hangfire.Batches.States;
using Hangfire.Common;
using Hangfire.Server;
using Hangfire.States;
using Hangfire.Storage;
using Newtonsoft.Json;

namespace Hangfire.Batches
{
	// Token: 0x02000017 RID: 23
	internal class CachedStateConnection : JobStorageConnection
	{
		// Token: 0x06000082 RID: 130 RVA: 0x00004784 File Offset: 0x00002984
		public CachedStateConnection(JobStorageConnection innerConnection, IDictionary<string, IState> jobStates, IDictionary<string, IBatchState> batchStates)
		{
			if (innerConnection == null)
			{
				throw new ArgumentNullException("innerConnection");
			}
			this._innerConnection = innerConnection;
			if (jobStates == null)
			{
				throw new ArgumentNullException("jobStates");
			}
			this._jobStates = jobStates;
			if (batchStates == null)
			{
				throw new ArgumentNullException("batchStates");
			}
			this._batchStates = batchStates;
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000083 RID: 131 RVA: 0x000047D9 File Offset: 0x000029D9
		public IDictionary<string, IState> JobStates
		{
			get
			{
				return this._jobStates;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000084 RID: 132 RVA: 0x000047E1 File Offset: 0x000029E1
		public IDictionary<string, IBatchState> BatchStates
		{
			get
			{
				return this._batchStates;
			}
		}

		// Token: 0x06000085 RID: 133 RVA: 0x000047E9 File Offset: 0x000029E9
		public override IWriteOnlyTransaction CreateWriteTransaction()
		{
			return this._innerConnection.CreateWriteTransaction();
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000047F6 File Offset: 0x000029F6
		public override IDisposable AcquireDistributedLock(string resource, TimeSpan timeout)
		{
			return this._innerConnection.AcquireDistributedLock(resource, timeout);
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00004805 File Offset: 0x00002A05
		public override string CreateExpiredJob(Job job, IDictionary<string, string> parameters, DateTime createdAt, TimeSpan expireIn)
		{
			return this._innerConnection.CreateExpiredJob(job, parameters, createdAt, expireIn);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00004817 File Offset: 0x00002A17
		public override IFetchedJob FetchNextJob(string[] queues, CancellationToken cancellationToken)
		{
			return this._innerConnection.FetchNextJob(queues, cancellationToken);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00004826 File Offset: 0x00002A26
		public override void SetJobParameter(string id, string name, string value)
		{
			this._innerConnection.SetJobParameter(id, name, value);
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00004836 File Offset: 0x00002A36
		public override string GetJobParameter(string id, string name)
		{
			return this._innerConnection.GetJobParameter(id, name);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00004845 File Offset: 0x00002A45
		public override JobData GetJobData(string jobId)
		{
			return this._innerConnection.GetJobData(jobId);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00004854 File Offset: 0x00002A54
		public override StateData GetStateData(string jobId)
		{
			if (!this._jobStates.ContainsKey(jobId))
			{
				return this._innerConnection.GetStateData(jobId);
			}
			IState state = this._jobStates[jobId];
			if (state == null)
			{
				return null;
			}
			return new StateData
			{
				Data = state.SerializeData(),
				Name = state.Name,
				Reason = state.Reason
			};
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000048B7 File Offset: 0x00002AB7
		public override void AnnounceServer(string serverId, ServerContext context)
		{
			this._innerConnection.AnnounceServer(serverId, context);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x000048C6 File Offset: 0x00002AC6
		public override void RemoveServer(string serverId)
		{
			this._innerConnection.RemoveServer(serverId);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x000048D4 File Offset: 0x00002AD4
		public override void Heartbeat(string serverId)
		{
			this._innerConnection.Heartbeat(serverId);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x000048E2 File Offset: 0x00002AE2
		public override int RemoveTimedOutServers(TimeSpan timeOut)
		{
			return this._innerConnection.RemoveTimedOutServers(timeOut);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x000048F0 File Offset: 0x00002AF0
		public override HashSet<string> GetAllItemsFromSet(string key)
		{
			return this._innerConnection.GetAllItemsFromSet(key);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x000048FE File Offset: 0x00002AFE
		public override string GetFirstByLowestScoreFromSet(string key, double fromScore, double toScore)
		{
			return this._innerConnection.GetFirstByLowestScoreFromSet(key, fromScore, toScore);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000490E File Offset: 0x00002B0E
		public override void SetRangeInHash(string key, IEnumerable<KeyValuePair<string, string>> keyValuePairs)
		{
			this._innerConnection.SetRangeInHash(key, keyValuePairs);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00004920 File Offset: 0x00002B20
		public override Dictionary<string, string> GetAllEntriesFromHash(string key)
		{
			if (!string.IsNullOrWhiteSpace(key))
			{
				string[] array = key.Split(new char[] { ':' });
				Guid guid;
				if (array.Length == 3 && array[0].Equals("batch", StringComparison.OrdinalIgnoreCase) && Guid.TryParse(array[1], out guid) && array[2].Equals("state", StringComparison.OrdinalIgnoreCase) && this._batchStates.ContainsKey(array[1]))
				{
					IBatchState batchState = this._batchStates[array[1]];
					if (batchState == null)
					{
						return null;
					}
					return new Dictionary<string, string> { 
					{
						"Data",
						JsonConvert.SerializeObject(batchState, BatchJobStorageExtensions.SerializerSettings)
					} };
				}
			}
			return this._innerConnection.GetAllEntriesFromHash(key);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x000049C8 File Offset: 0x00002BC8
		public override void Dispose()
		{
			this._innerConnection.Dispose();
		}

		// Token: 0x06000096 RID: 150 RVA: 0x000049D5 File Offset: 0x00002BD5
		public override bool Equals(object obj)
		{
			return this._innerConnection.Equals(obj);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x000049E3 File Offset: 0x00002BE3
		public override List<string> GetAllItemsFromList(string key)
		{
			return this._innerConnection.GetAllItemsFromList(key);
		}

		// Token: 0x06000098 RID: 152 RVA: 0x000049F1 File Offset: 0x00002BF1
		public override long GetCounter(string key)
		{
			return this._innerConnection.GetCounter(key);
		}

		// Token: 0x06000099 RID: 153 RVA: 0x000049FF File Offset: 0x00002BFF
		public override int GetHashCode()
		{
			return this._innerConnection.GetHashCode();
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00004A0C File Offset: 0x00002C0C
		public override long GetHashCount(string key)
		{
			return this._innerConnection.GetHashCount(key);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00004A1A File Offset: 0x00002C1A
		public override TimeSpan GetHashTtl(string key)
		{
			return this._innerConnection.GetHashTtl(key);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00004A28 File Offset: 0x00002C28
		public override long GetListCount(string key)
		{
			return this._innerConnection.GetListCount(key);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00004A36 File Offset: 0x00002C36
		public override TimeSpan GetListTtl(string key)
		{
			return this._innerConnection.GetListTtl(key);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00004A44 File Offset: 0x00002C44
		public override List<string> GetRangeFromList(string key, int startingFrom, int endingAt)
		{
			return this._innerConnection.GetRangeFromList(key, startingFrom, endingAt);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00004A54 File Offset: 0x00002C54
		public override List<string> GetRangeFromSet(string key, int startingFrom, int endingAt)
		{
			return this._innerConnection.GetRangeFromSet(key, startingFrom, endingAt);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00004A64 File Offset: 0x00002C64
		public override long GetSetCount(string key)
		{
			return this._innerConnection.GetSetCount(key);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00004A72 File Offset: 0x00002C72
		public override TimeSpan GetSetTtl(string key)
		{
			return this._innerConnection.GetSetTtl(key);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00004A80 File Offset: 0x00002C80
		public override string GetValueFromHash(string key, string name)
		{
			return this._innerConnection.GetValueFromHash(key, name);
		}

		// Token: 0x0400002D RID: 45
		private readonly JobStorageConnection _innerConnection;

		// Token: 0x0400002E RID: 46
		private readonly IDictionary<string, IState> _jobStates;

		// Token: 0x0400002F RID: 47
		private readonly IDictionary<string, IBatchState> _batchStates;
	}
}
