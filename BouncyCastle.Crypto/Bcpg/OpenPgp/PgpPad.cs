using System;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x020005A1 RID: 1441
	public sealed class PgpPad
	{
		// Token: 0x06002CD6 RID: 11478 RVA: 0x000EC42C File Offset: 0x000EB42C
		private PgpPad()
		{
		}

		// Token: 0x06002CD7 RID: 11479 RVA: 0x000EC440 File Offset: 0x000EB440
		public static byte[] PadSessionData(byte[] sessionInfo)
		{
			byte[] array = new byte[40];
			Array.Copy(sessionInfo, 0, array, 0, sessionInfo.Length);
			byte b = (byte)(array.Length - sessionInfo.Length);
			for (int num = sessionInfo.Length; num != array.Length; num++)
			{
				array[num] = b;
			}
			return array;
		}

		// Token: 0x06002CD8 RID: 11480 RVA: 0x000EC480 File Offset: 0x000EB480
		public static byte[] UnpadSessionData(byte[] encoded)
		{
			byte b = encoded[encoded.Length - 1];
			for (int num = encoded.Length - (int)b; num != encoded.Length; num++)
			{
				if (encoded[num] != b)
				{
					throw new PgpException("bad padding found in session data");
				}
			}
			byte[] array = new byte[encoded.Length - (int)b];
			Array.Copy(encoded, 0, array, 0, array.Length);
			return array;
		}
	}
}
