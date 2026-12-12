using System;
using System.Data.Common;
using System.Threading;
using Dapper;
using Hangfire.Logging;
using Hangfire.Server;

namespace Hangfire.SqlServer
{
	// Token: 0x0200001C RID: 28
	internal class CountersAggregator : IServerComponent, IServerProcess
	{
		// Token: 0x06000095 RID: 149 RVA: 0x0000424C File Offset: 0x0000244C
		public CountersAggregator(SqlServerStorage storage, TimeSpan interval)
		{
			if (storage == null)
			{
				throw new ArgumentNullException("storage");
			}
			this._storage = storage;
			this._interval = interval;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00004274 File Offset: 0x00002474
		public void Execute(CancellationToken cancellationToken)
		{
			CountersAggregator.Logger.Debug("Aggregating records in 'Counter' table...");
			int removedCount = 0;
			do
			{
				this._storage.UseConnection(null, delegate(DbConnection connection)
				{
					removedCount = connection.Execute(CountersAggregator.GetAggregationQuery(this._storage), new
					{
						now = DateTime.UtcNow,
						count = 1000
					}, null, new int?(0), null);
				});
				if (removedCount >= 1000)
				{
					cancellationToken.WaitHandle.WaitOne(CountersAggregator.DelayBetweenPasses);
					cancellationToken.ThrowIfCancellationRequested();
				}
			}
			while (removedCount >= 1000);
			CountersAggregator.Logger.Trace("Records from the 'Counter' table aggregated.");
			cancellationToken.WaitHandle.WaitOne(this._interval);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00004318 File Offset: 0x00002518
		public override string ToString()
		{
			return base.GetType().ToString();
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00004328 File Offset: 0x00002528
		private static string GetAggregationQuery(SqlServerStorage storage)
		{
			return string.Format("DECLARE @RecordsToAggregate TABLE\n(\n\t[Key] NVARCHAR(100) NOT NULL,\n\t[Value] SMALLINT NOT NULL,\n\t[ExpireAt] DATETIME NULL\n)\n\nSET XACT_ABORT ON\nSET TRANSACTION ISOLATION LEVEL READ COMMITTED\nBEGIN TRAN\n\nDELETE TOP (@count) C\nOUTPUT DELETED.[Key], DELETED.[Value], DELETED.[ExpireAt] INTO @RecordsToAggregate\nFROM [{0}].[Counter] C WITH (READPAST, XLOCK, INDEX(0))\n\nSET NOCOUNT ON\n\n;MERGE [{1}].[AggregatedCounter] WITH (HOLDLOCK) AS [Target]\nUSING (\n\tSELECT [Key], SUM([Value]) as [Value], MAX([ExpireAt]) AS [ExpireAt] FROM @RecordsToAggregate\n\tGROUP BY [Key]) AS [Source] ([Key], [Value], [ExpireAt])\nON [Target].[Key] = [Source].[Key]\nWHEN MATCHED THEN UPDATE SET \n\t[Target].[Value] = [Target].[Value] + [Source].[Value],\n\t[Target].[ExpireAt] = (SELECT MAX([ExpireAt]) FROM (VALUES ([Source].ExpireAt), ([Target].[ExpireAt])) AS MaxExpireAt([ExpireAt]))\nWHEN NOT MATCHED THEN INSERT ([Key], [Value], [ExpireAt]) VALUES ([Source].[Key], [Source].[Value], [Source].[ExpireAt]);\n\nCOMMIT TRAN", storage.SchemaName, storage.SchemaName);
		}

		// Token: 0x04000032 RID: 50
		private static readonly ILog Logger = LogProvider.For<CountersAggregator>();

		// Token: 0x04000033 RID: 51
		private const int NumberOfRecordsInSinglePass = 1000;

		// Token: 0x04000034 RID: 52
		private static readonly TimeSpan DelayBetweenPasses = TimeSpan.FromMilliseconds(500.0);

		// Token: 0x04000035 RID: 53
		private readonly SqlServerStorage _storage;

		// Token: 0x04000036 RID: 54
		private readonly TimeSpan _interval;
	}
}
