using System;

namespace Org.BouncyCastle.Crypto.Prng
{
	// Token: 0x020003E3 RID: 995
	public abstract class EntropyUtilities
	{
		// Token: 0x06001A8E RID: 6798 RVA: 0x000913D0 File Offset: 0x000903D0
		public static byte[] GenerateSeed(IEntropySource entropySource, int numBytes)
		{
			byte[] array = new byte[numBytes];
			int num;
			for (int i = 0; i < numBytes; i += num)
			{
				byte[] entropy = entropySource.GetEntropy();
				num = Math.Min(array.Length, numBytes - i);
				Array.Copy(entropy, 0, array, i, num);
			}
			return array;
		}
	}
}
