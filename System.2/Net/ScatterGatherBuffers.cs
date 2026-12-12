using System;

namespace System.Net
{
	// Token: 0x02000208 RID: 520
	internal class ScatterGatherBuffers
	{
		// Token: 0x06001362 RID: 4962 RVA: 0x00065FD3 File Offset: 0x000641D3
		internal ScatterGatherBuffers()
		{
		}

		// Token: 0x06001363 RID: 4963 RVA: 0x00065FE6 File Offset: 0x000641E6
		internal ScatterGatherBuffers(long totalSize)
		{
			if (totalSize > 0L)
			{
				this.currentChunk = this.AllocateMemoryChunk((totalSize > 2147483647L) ? int.MaxValue : ((int)totalSize));
			}
		}

		// Token: 0x06001364 RID: 4964 RVA: 0x0006601C File Offset: 0x0006421C
		internal BufferOffsetSize[] GetBuffers()
		{
			if (this.Empty)
			{
				return null;
			}
			BufferOffsetSize[] array = new BufferOffsetSize[this.chunkCount];
			int num = 0;
			for (ScatterGatherBuffers.MemoryChunk next = this.headChunk; next != null; next = next.Next)
			{
				array[num] = new BufferOffsetSize(next.Buffer, 0, next.FreeOffset, false);
				num++;
			}
			return array;
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06001365 RID: 4965 RVA: 0x0006606F File Offset: 0x0006426F
		private bool Empty
		{
			get
			{
				return this.headChunk == null || this.chunkCount == 0;
			}
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06001366 RID: 4966 RVA: 0x00066084 File Offset: 0x00064284
		internal int Length
		{
			get
			{
				return this.totalLength;
			}
		}

		// Token: 0x06001367 RID: 4967 RVA: 0x0006608C File Offset: 0x0006428C
		internal void Write(byte[] buffer, int offset, int count)
		{
			while (count > 0)
			{
				int num = (this.Empty ? 0 : (this.currentChunk.Buffer.Length - this.currentChunk.FreeOffset));
				if (num == 0)
				{
					ScatterGatherBuffers.MemoryChunk memoryChunk = this.AllocateMemoryChunk(count);
					if (this.currentChunk != null)
					{
						this.currentChunk.Next = memoryChunk;
					}
					this.currentChunk = memoryChunk;
				}
				int num2 = ((count < num) ? count : num);
				Buffer.BlockCopy(buffer, offset, this.currentChunk.Buffer, this.currentChunk.FreeOffset, num2);
				offset += num2;
				count -= num2;
				this.totalLength += num2;
				this.currentChunk.FreeOffset += num2;
			}
		}

		// Token: 0x06001368 RID: 4968 RVA: 0x00066144 File Offset: 0x00064344
		private ScatterGatherBuffers.MemoryChunk AllocateMemoryChunk(int newSize)
		{
			if (newSize > this.nextChunkLength)
			{
				this.nextChunkLength = newSize;
			}
			ScatterGatherBuffers.MemoryChunk memoryChunk = new ScatterGatherBuffers.MemoryChunk(this.nextChunkLength);
			if (this.Empty)
			{
				this.headChunk = memoryChunk;
			}
			this.nextChunkLength *= 2;
			this.chunkCount++;
			return memoryChunk;
		}

		// Token: 0x04001548 RID: 5448
		private ScatterGatherBuffers.MemoryChunk headChunk;

		// Token: 0x04001549 RID: 5449
		private ScatterGatherBuffers.MemoryChunk currentChunk;

		// Token: 0x0400154A RID: 5450
		private int nextChunkLength = 1024;

		// Token: 0x0400154B RID: 5451
		private int totalLength;

		// Token: 0x0400154C RID: 5452
		private int chunkCount;

		// Token: 0x02000756 RID: 1878
		private class MemoryChunk
		{
			// Token: 0x060041E3 RID: 16867 RVA: 0x001118D3 File Offset: 0x0010FAD3
			internal MemoryChunk(int bufferSize)
			{
				this.Buffer = new byte[bufferSize];
			}

			// Token: 0x040031FB RID: 12795
			internal byte[] Buffer;

			// Token: 0x040031FC RID: 12796
			internal int FreeOffset;

			// Token: 0x040031FD RID: 12797
			internal ScatterGatherBuffers.MemoryChunk Next;
		}
	}
}
