using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x020004B7 RID: 1207
	internal class Check
	{
		// Token: 0x0600210A RID: 8458 RVA: 0x000AC2DC File Offset: 0x000AB2DC
		internal static void DataLength(bool condition, string msg)
		{
			if (condition)
			{
				throw new DataLengthException(msg);
			}
		}

		// Token: 0x0600210B RID: 8459 RVA: 0x000AC2F4 File Offset: 0x000AB2F4
		internal static void DataLength(byte[] buf, int off, int len, string msg)
		{
			if (off + len > buf.Length)
			{
				throw new DataLengthException(msg);
			}
		}

		// Token: 0x0600210C RID: 8460 RVA: 0x000AC310 File Offset: 0x000AB310
		internal static void OutputLength(byte[] buf, int off, int len, string msg)
		{
			if (off + len > buf.Length)
			{
				throw new OutputLengthException(msg);
			}
		}
	}
}
