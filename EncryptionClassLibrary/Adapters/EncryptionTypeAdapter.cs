using System;

namespace EncryptionClassLibrary.Adapters
{
	// Token: 0x02000016 RID: 22
	public static class EncryptionTypeAdapter
	{
		// Token: 0x060000B5 RID: 181 RVA: 0x0000599C File Offset: 0x00003B9C
		public static EncryptionType ParseEncryptionType(this string encryptionType)
		{
			bool flag = string.IsNullOrWhiteSpace(encryptionType);
			EncryptionType encryptionType2;
			if (flag)
			{
				encryptionType2 = EncryptionType.TripleDES_192bit;
			}
			else
			{
				string text = encryptionType.ToLower().Trim();
				string text2 = text;
				EncryptionType encryptionType3;
				if (!(text2 == "tripledes_128bit"))
				{
					if (!(text2 == "tripledes_192bit"))
					{
						if (!(text2 == "tripledes_192bit_randomiv"))
						{
							if (!(text2 == "aes_256bit"))
							{
								encryptionType3 = EncryptionType.TripleDES_192bit;
							}
							else
							{
								encryptionType3 = EncryptionType.AES_256bit;
							}
						}
						else
						{
							encryptionType3 = EncryptionType.TripleDES_192bit_RandomIv;
						}
					}
					else
					{
						encryptionType3 = EncryptionType.TripleDES_192bit;
					}
				}
				else
				{
					encryptionType3 = EncryptionType.TripleDES_128bit;
				}
				encryptionType2 = encryptionType3;
			}
			return encryptionType2;
		}

		// Token: 0x04000031 RID: 49
		public const EncryptionType DefaultEncryptionType = EncryptionType.TripleDES_192bit;
	}
}
