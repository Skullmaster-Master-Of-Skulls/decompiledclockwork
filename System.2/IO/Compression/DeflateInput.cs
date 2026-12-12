using System;

namespace System.IO.Compression
{
	// Token: 0x0200041D RID: 1053
	internal class DeflateInput
	{
		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x06002759 RID: 10073 RVA: 0x000B56C7 File Offset: 0x000B38C7
		// (set) Token: 0x0600275A RID: 10074 RVA: 0x000B56CF File Offset: 0x000B38CF
		internal byte[] Buffer
		{
			get
			{
				return this.buffer;
			}
			set
			{
				this.buffer = value;
			}
		}

		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x0600275B RID: 10075 RVA: 0x000B56D8 File Offset: 0x000B38D8
		// (set) Token: 0x0600275C RID: 10076 RVA: 0x000B56E0 File Offset: 0x000B38E0
		internal int Count
		{
			get
			{
				return this.count;
			}
			set
			{
				this.count = value;
			}
		}

		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x0600275D RID: 10077 RVA: 0x000B56E9 File Offset: 0x000B38E9
		// (set) Token: 0x0600275E RID: 10078 RVA: 0x000B56F1 File Offset: 0x000B38F1
		internal int StartIndex
		{
			get
			{
				return this.startIndex;
			}
			set
			{
				this.startIndex = value;
			}
		}

		// Token: 0x0600275F RID: 10079 RVA: 0x000B56FA File Offset: 0x000B38FA
		internal void ConsumeBytes(int n)
		{
			this.startIndex += n;
			this.count -= n;
		}

		// Token: 0x06002760 RID: 10080 RVA: 0x000B5718 File Offset: 0x000B3918
		internal DeflateInput.InputState DumpState()
		{
			DeflateInput.InputState inputState;
			inputState.count = this.count;
			inputState.startIndex = this.startIndex;
			return inputState;
		}

		// Token: 0x06002761 RID: 10081 RVA: 0x000B5740 File Offset: 0x000B3940
		internal void RestoreState(DeflateInput.InputState state)
		{
			this.count = state.count;
			this.startIndex = state.startIndex;
		}

		// Token: 0x04002156 RID: 8534
		private byte[] buffer;

		// Token: 0x04002157 RID: 8535
		private int count;

		// Token: 0x04002158 RID: 8536
		private int startIndex;

		// Token: 0x02000814 RID: 2068
		internal struct InputState
		{
			// Token: 0x04003572 RID: 13682
			internal int count;

			// Token: 0x04003573 RID: 13683
			internal int startIndex;
		}
	}
}
