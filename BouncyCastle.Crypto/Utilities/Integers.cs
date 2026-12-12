using System;

namespace Org.BouncyCastle.Utilities
{
	// Token: 0x0200064D RID: 1613
	public abstract class Integers
	{
		// Token: 0x060032FF RID: 13055 RVA: 0x00117A64 File Offset: 0x00116A64
		public static int RotateLeft(int i, int distance)
		{
			return (i << distance) ^ (int)((uint)i >> -distance);
		}

		// Token: 0x06003300 RID: 13056 RVA: 0x00117A80 File Offset: 0x00116A80
		public static int RotateRight(int i, int distance)
		{
			return (int)(((uint)i >> distance) ^ (uint)((uint)i << -distance));
		}
	}
}
