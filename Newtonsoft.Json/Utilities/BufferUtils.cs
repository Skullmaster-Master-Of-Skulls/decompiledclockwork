using System;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000051 RID: 81
	internal static class BufferUtils
	{
		// Token: 0x06000518 RID: 1304 RVA: 0x0001638F File Offset: 0x0001458F
		public static char[] RentBuffer(IArrayPool<char> bufferPool, int minSize)
		{
			if (bufferPool == null)
			{
				return new char[minSize];
			}
			return bufferPool.Rent(minSize);
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x000163A2 File Offset: 0x000145A2
		public static void ReturnBuffer(IArrayPool<char> bufferPool, char[] buffer)
		{
			if (bufferPool != null)
			{
				bufferPool.Return(buffer);
			}
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x000163AE File Offset: 0x000145AE
		public static char[] EnsureBufferSize(IArrayPool<char> bufferPool, int size, char[] buffer)
		{
			if (bufferPool == null)
			{
				return new char[size];
			}
			if (buffer != null)
			{
				bufferPool.Return(buffer);
			}
			return bufferPool.Rent(size);
		}
	}
}
