using System;

namespace Hangfire.Batches
{
	// Token: 0x02000014 RID: 20
	internal static class BatchHelper
	{
		// Token: 0x06000063 RID: 99 RVA: 0x00003DD3 File Offset: 0x00001FD3
		public static string GetCreatedJobsSetKey(string batchId)
		{
			return string.Format("batch:{0}:created", batchId);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00003DE0 File Offset: 0x00001FE0
		public static string GetPendingJobsSetKey(string batchId)
		{
			return string.Format("batch:{0}:pending", batchId);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00003DED File Offset: 0x00001FED
		public static string GetProcessingJobsSetKey(string batchId)
		{
			return string.Format("batch:{0}:processing", batchId);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00003DFA File Offset: 0x00001FFA
		public static string GetSucceededJobsSetKey(string batchId)
		{
			return string.Format("batch:{0}:succeeded", batchId);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003E07 File Offset: 0x00002007
		public static string GetFinishedJobsSetKey(string batchId)
		{
			return string.Format("batch:{0}:finished", batchId);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003E14 File Offset: 0x00002014
		public static string GetCreatedBatchesSetKey(string batchId)
		{
			return string.Format("batch:{0}:created:batches", batchId);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003E21 File Offset: 0x00002021
		public static string GetPendingBatchesSetKey(string batchId)
		{
			return string.Format("batch:{0}:pending:batches", batchId);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00003E2E File Offset: 0x0000202E
		public static string GetProcessingBatchesSetKey(string batchId)
		{
			return string.Format("batch:{0}:processing:batches", batchId);
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00003E3B File Offset: 0x0000203B
		public static string GetSucceededBatchesSetKey(string batchId)
		{
			return string.Format("batch:{0}:succeeded:batches", batchId);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00003E48 File Offset: 0x00002048
		public static string GetFinishedBatchesSetKey(string batchId)
		{
			return string.Format("batch:{0}:finished:batches", batchId);
		}
	}
}
