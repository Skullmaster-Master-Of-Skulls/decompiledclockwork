using System;
using System.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x02000214 RID: 532
	internal sealed class RandomKeyGenerator
	{
		// Token: 0x06000F34 RID: 3892 RVA: 0x00042F96 File Offset: 0x00041F96
		private RandomKeyGenerator()
		{
		}

		// Token: 0x06000F35 RID: 3893 RVA: 0x00042FA0 File Offset: 0x00041FA0
		internal static byte[] GetBytes(int count)
		{
			byte[] array = new byte[count];
			int num = 0;
			RNGCryptoServiceProvider rngcryptoServiceProvider = new RNGCryptoServiceProvider();
			do
			{
				rngcryptoServiceProvider.GetBytes(array);
				num++;
			}
			while ((count == 16 || count == 24) && TripleDES.IsWeakKey(array) && num < 20);
			return array;
		}

		// Token: 0x04000930 RID: 2352
		private const int WeakKeyGenerationLoopLimit = 20;
	}
}
