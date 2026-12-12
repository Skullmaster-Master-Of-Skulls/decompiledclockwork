using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000893 RID: 2195
	[ComVisible(true)]
	public class PKCS1MaskGenerationMethod : MaskGenerationMethod
	{
		// Token: 0x06004FDF RID: 20447 RVA: 0x00115E0F File Offset: 0x00114E0F
		public PKCS1MaskGenerationMethod()
		{
			this.HashNameValue = "SHA1";
		}

		// Token: 0x17000DF5 RID: 3573
		// (get) Token: 0x06004FE0 RID: 20448 RVA: 0x00115E22 File Offset: 0x00114E22
		// (set) Token: 0x06004FE1 RID: 20449 RVA: 0x00115E2A File Offset: 0x00114E2A
		public string HashName
		{
			get
			{
				return this.HashNameValue;
			}
			set
			{
				this.HashNameValue = value;
				if (this.HashNameValue == null)
				{
					this.HashNameValue = "SHA1";
				}
			}
		}

		// Token: 0x06004FE2 RID: 20450 RVA: 0x00115E48 File Offset: 0x00114E48
		public override byte[] GenerateMask(byte[] rgbSeed, int cbReturn)
		{
			HashAlgorithm hashAlgorithm = (HashAlgorithm)CryptoConfig.CreateFromName(this.HashNameValue);
			byte[] array = new byte[4];
			byte[] array2 = new byte[cbReturn];
			uint num = 0U;
			for (int i = 0; i < array2.Length; i += hashAlgorithm.Hash.Length)
			{
				Utils.ConvertIntToByteArray(num++, ref array);
				hashAlgorithm.TransformBlock(rgbSeed, 0, rgbSeed.Length, rgbSeed, 0);
				hashAlgorithm.TransformFinalBlock(array, 0, 4);
				byte[] hash = hashAlgorithm.Hash;
				hashAlgorithm.Initialize();
				if (array2.Length - i > hash.Length)
				{
					Buffer.BlockCopy(hash, 0, array2, i, hash.Length);
				}
				else
				{
					Buffer.BlockCopy(hash, 0, array2, i, array2.Length - i);
				}
			}
			return array2;
		}

		// Token: 0x04002923 RID: 10531
		private string HashNameValue;
	}
}
