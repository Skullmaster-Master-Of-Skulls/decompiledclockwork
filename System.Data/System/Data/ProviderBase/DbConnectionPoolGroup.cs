using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data.Common;
using System.Threading;

namespace System.Data.ProviderBase
{
	// Token: 0x02000277 RID: 631
	internal sealed class DbConnectionPoolGroup
	{
		// Token: 0x0600214A RID: 8522 RVA: 0x00285068 File Offset: 0x00284468
		internal DbConnectionPoolGroup(DbConnectionOptions connectionOptions, DbConnectionPoolGroupOptions poolGroupOptions)
		{
			this._connectionOptions = connectionOptions;
			this._poolGroupOptions = poolGroupOptions;
			this._poolCollection = new HybridDictionary(1, false);
			this._state = 1;
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x0600214B RID: 8523 RVA: 0x002850B8 File Offset: 0x002844B8
		internal DbConnectionOptions ConnectionOptions
		{
			get
			{
				return this._connectionOptions;
			}
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x0600214C RID: 8524 RVA: 0x002850D8 File Offset: 0x002844D8
		internal int Count
		{
			get
			{
				return this._poolCount;
			}
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x0600214D RID: 8525 RVA: 0x002850F8 File Offset: 0x002844F8
		// (set) Token: 0x0600214E RID: 8526 RVA: 0x00285118 File Offset: 0x00284518
		internal DbConnectionPoolGroupProviderInfo ProviderInfo
		{
			get
			{
				return this._providerInfo;
			}
			set
			{
				this._providerInfo = value;
				if (value != null)
				{
					this._providerInfo.PoolGroup = this;
				}
			}
		}

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x0600214F RID: 8527 RVA: 0x00285148 File Offset: 0x00284548
		internal bool IsDisabled
		{
			get
			{
				return 4 == this._state;
			}
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x06002150 RID: 8528 RVA: 0x00285168 File Offset: 0x00284568
		internal int ObjectID
		{
			get
			{
				return this._objectID;
			}
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06002151 RID: 8529 RVA: 0x00285188 File Offset: 0x00284588
		internal DbConnectionPoolGroupOptions PoolGroupOptions
		{
			get
			{
				return this._poolGroupOptions;
			}
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06002152 RID: 8530 RVA: 0x002851A8 File Offset: 0x002845A8
		// (set) Token: 0x06002153 RID: 8531 RVA: 0x002851C8 File Offset: 0x002845C8
		internal DbMetaDataFactory MetaDataFactory
		{
			get
			{
				return this._metaDataFactory;
			}
			set
			{
				this._metaDataFactory = value;
			}
		}

		// Token: 0x06002154 RID: 8532 RVA: 0x002851E8 File Offset: 0x002845E8
		internal void Clear()
		{
			this.ClearInternal(true);
		}

		// Token: 0x06002155 RID: 8533 RVA: 0x00285208 File Offset: 0x00284608
		private bool ClearInternal(bool clearing)
		{
			bool flag;
			lock (this)
			{
				HybridDictionary poolCollection = this._poolCollection;
				if (0 < poolCollection.Count)
				{
					HybridDictionary hybridDictionary = new HybridDictionary(poolCollection.Count, false);
					foreach (object obj in poolCollection)
					{
						DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
						if (dictionaryEntry.Value != null)
						{
							DbConnectionPool dbConnectionPool = (DbConnectionPool)dictionaryEntry.Value;
							if (clearing || (!dbConnectionPool.ErrorOccurred && dbConnectionPool.Count == 0))
							{
								DbConnectionFactory connectionFactory = dbConnectionPool.ConnectionFactory;
								connectionFactory.PerformanceCounters.NumberOfActiveConnectionPools.Decrement();
								connectionFactory.QueuePoolForRelease(dbConnectionPool, clearing);
							}
							else
							{
								hybridDictionary.Add(dictionaryEntry.Key, dictionaryEntry.Value);
							}
						}
					}
					this._poolCollection = hybridDictionary;
					this._poolCount = hybridDictionary.Count;
				}
				if (!clearing && this._poolCount == 0)
				{
					if (1 == this._state)
					{
						this._state = 2;
						Bid.Trace("<prov.DbConnectionPoolGroup.ClearInternal|RES|INFO|CPOOL> %d#, Idle\n", this.ObjectID);
					}
					else if (2 == this._state)
					{
						this._state = 4;
						Bid.Trace("<prov.DbConnectionPoolGroup.ReadyToRemove|RES|INFO|CPOOL> %d#, Disabled\n", this.ObjectID);
					}
				}
				flag = 4 == this._state;
			}
			return flag;
		}

		// Token: 0x06002156 RID: 8534 RVA: 0x00285388 File Offset: 0x00284788
		internal DbConnectionPool GetConnectionPool(DbConnectionFactory connectionFactory)
		{
			object obj = null;
			if (this._poolGroupOptions != null)
			{
				DbConnectionPoolIdentity dbConnectionPoolIdentity = DbConnectionPoolIdentity.NoIdentity;
				if (this._poolGroupOptions.PoolByIdentity)
				{
					dbConnectionPoolIdentity = DbConnectionPoolIdentity.GetCurrent();
					if (dbConnectionPoolIdentity.IsRestricted)
					{
						dbConnectionPoolIdentity = null;
					}
				}
				if (dbConnectionPoolIdentity != null)
				{
					HybridDictionary hybridDictionary = this._poolCollection;
					obj = hybridDictionary[dbConnectionPoolIdentity];
					if (obj == null)
					{
						DbConnectionPoolProviderInfo dbConnectionPoolProviderInfo = connectionFactory.CreateConnectionPoolProviderInfo(this.ConnectionOptions);
						DbConnectionPool dbConnectionPool = new DbConnectionPool(connectionFactory, this, dbConnectionPoolIdentity, dbConnectionPoolProviderInfo);
						lock (this)
						{
							hybridDictionary = this._poolCollection;
							obj = hybridDictionary[dbConnectionPoolIdentity];
							if (obj == null && this.MarkPoolGroupAsActive())
							{
								dbConnectionPool.Startup();
								HybridDictionary hybridDictionary2 = new HybridDictionary(1 + hybridDictionary.Count, false);
								foreach (object obj2 in hybridDictionary)
								{
									DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
									hybridDictionary2.Add(dictionaryEntry.Key, dictionaryEntry.Value);
								}
								hybridDictionary2.Add(dbConnectionPoolIdentity, dbConnectionPool);
								connectionFactory.PerformanceCounters.NumberOfActiveConnectionPools.Increment();
								this._poolCollection = hybridDictionary2;
								this._poolCount = hybridDictionary2.Count;
								obj = dbConnectionPool;
								dbConnectionPool = null;
							}
						}
						if (dbConnectionPool != null)
						{
							dbConnectionPool.Shutdown();
						}
					}
				}
			}
			if (obj == null)
			{
				lock (this)
				{
					this.MarkPoolGroupAsActive();
				}
			}
			return (DbConnectionPool)obj;
		}

		// Token: 0x06002157 RID: 8535 RVA: 0x00285548 File Offset: 0x00284948
		private bool MarkPoolGroupAsActive()
		{
			if (2 == this._state)
			{
				this._state = 1;
				Bid.Trace("<prov.DbConnectionPoolGroup.ClearInternal|RES|INFO|CPOOL> %d#, Active\n", this.ObjectID);
			}
			return 1 == this._state;
		}

		// Token: 0x06002158 RID: 8536 RVA: 0x00285588 File Offset: 0x00284988
		internal bool Prune()
		{
			return this.ClearInternal(false);
		}

		// Token: 0x040015AC RID: 5548
		private const int PoolGroupStateActive = 1;

		// Token: 0x040015AD RID: 5549
		private const int PoolGroupStateIdle = 2;

		// Token: 0x040015AE RID: 5550
		private const int PoolGroupStateDisabled = 4;

		// Token: 0x040015AF RID: 5551
		private readonly DbConnectionOptions _connectionOptions;

		// Token: 0x040015B0 RID: 5552
		private readonly DbConnectionPoolGroupOptions _poolGroupOptions;

		// Token: 0x040015B1 RID: 5553
		private HybridDictionary _poolCollection;

		// Token: 0x040015B2 RID: 5554
		private int _poolCount;

		// Token: 0x040015B3 RID: 5555
		private int _state;

		// Token: 0x040015B4 RID: 5556
		private DbConnectionPoolGroupProviderInfo _providerInfo;

		// Token: 0x040015B5 RID: 5557
		private DbMetaDataFactory _metaDataFactory;

		// Token: 0x040015B6 RID: 5558
		private static int _objectTypeCount;

		// Token: 0x040015B7 RID: 5559
		internal readonly int _objectID = Interlocked.Increment(ref DbConnectionPoolGroup._objectTypeCount);
	}
}
