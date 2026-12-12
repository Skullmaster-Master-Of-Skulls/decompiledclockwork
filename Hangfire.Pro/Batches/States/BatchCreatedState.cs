using System;

namespace Hangfire.Batches.States
{
	// Token: 0x0200001E RID: 30
	internal class BatchCreatedState : IBatchState
	{
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00004DF1 File Offset: 0x00002FF1
		public string Name
		{
			get
			{
				return BatchCreatedState.StateName;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x00004DF8 File Offset: 0x00002FF8
		public string Reason
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00004DFB File Offset: 0x00002FFB
		public bool IsFinal
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00004DFE File Offset: 0x00002FFE
		public CreatedJobAction Action
		{
			get
			{
				return CreatedJobAction.None;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000DC RID: 220 RVA: 0x00004E01 File Offset: 0x00003001
		// (set) Token: 0x060000DD RID: 221 RVA: 0x00004E09 File Offset: 0x00003009
		public DateTime CreatedAt { get; set; }

		// Token: 0x0400004D RID: 77
		public static readonly string StateName = "Created";
	}
}
