using System;
using System.IO;
using System.Security.Cryptography;

namespace System.Web.Security.Cryptography
{
	// Token: 0x02000608 RID: 1544
	internal sealed class NetFXCryptoService : ICryptoService
	{
		// Token: 0x06004DA8 RID: 19880 RVA: 0x0010D598 File Offset: 0x0010B798
		public NetFXCryptoService(ICryptoAlgorithmFactory cryptoAlgorithmFactory, CryptographicKey encryptionKey, CryptographicKey validationKey, bool predictableIV = false)
		{
			this._cryptoAlgorithmFactory = cryptoAlgorithmFactory;
			this._encryptionKey = encryptionKey;
			this._validationKey = validationKey;
			this._predictableIV = predictableIV;
		}

		// Token: 0x06004DA9 RID: 19881 RVA: 0x0010D5C0 File Offset: 0x0010B7C0
		public byte[] Protect(byte[] clearData)
		{
			byte[] array3;
			using (SymmetricAlgorithm encryptionAlgorithm = this._cryptoAlgorithmFactory.GetEncryptionAlgorithm())
			{
				encryptionAlgorithm.Key = this._encryptionKey.GetKeyMaterial();
				if (this._predictableIV)
				{
					encryptionAlgorithm.IV = CryptoUtil.CreatePredictableIV(clearData, encryptionAlgorithm.BlockSize);
				}
				else
				{
					encryptionAlgorithm.GenerateIV();
				}
				byte[] iv = encryptionAlgorithm.IV;
				using (MemoryStream memoryStream = new MemoryStream())
				{
					memoryStream.Write(iv, 0, iv.Length);
					using (ICryptoTransform cryptoTransform = encryptionAlgorithm.CreateEncryptor())
					{
						using (CryptoStream cryptoStream = new CryptoStream(memoryStream, cryptoTransform, CryptoStreamMode.Write))
						{
							cryptoStream.Write(clearData, 0, clearData.Length);
							cryptoStream.FlushFinalBlock();
							using (KeyedHashAlgorithm validationAlgorithm = this._cryptoAlgorithmFactory.GetValidationAlgorithm())
							{
								validationAlgorithm.Key = this._validationKey.GetKeyMaterial();
								byte[] array = validationAlgorithm.ComputeHash(memoryStream.GetBuffer(), 0, checked((int)memoryStream.Length));
								memoryStream.Write(array, 0, array.Length);
								byte[] array2 = memoryStream.ToArray();
								array3 = array2;
							}
						}
					}
				}
			}
			return array3;
		}

		// Token: 0x06004DAA RID: 19882 RVA: 0x0010D714 File Offset: 0x0010B914
		public byte[] Unprotect(byte[] protectedData)
		{
			checked
			{
				byte[] array;
				using (SymmetricAlgorithm encryptionAlgorithm = this._cryptoAlgorithmFactory.GetEncryptionAlgorithm())
				{
					encryptionAlgorithm.Key = this._encryptionKey.GetKeyMaterial();
					using (KeyedHashAlgorithm validationAlgorithm = this._cryptoAlgorithmFactory.GetValidationAlgorithm())
					{
						validationAlgorithm.Key = this._validationKey.GetKeyMaterial();
						int num = encryptionAlgorithm.BlockSize / 8;
						int num2 = validationAlgorithm.HashSize / 8;
						int num3 = protectedData.Length - num - num2;
						if (num3 <= 0)
						{
							array = null;
						}
						else
						{
							byte[] array2 = validationAlgorithm.ComputeHash(protectedData, 0, num + num3);
							if (!CryptoUtil.BuffersAreEqual(protectedData, num + num3, num2, array2, 0, array2.Length))
							{
								array = null;
							}
							else
							{
								byte[] array3 = new byte[num];
								Buffer.BlockCopy(protectedData, 0, array3, 0, array3.Length);
								encryptionAlgorithm.IV = array3;
								using (MemoryStream memoryStream = new MemoryStream())
								{
									using (ICryptoTransform cryptoTransform = encryptionAlgorithm.CreateDecryptor())
									{
										using (CryptoStream cryptoStream = new CryptoStream(memoryStream, cryptoTransform, CryptoStreamMode.Write))
										{
											cryptoStream.Write(protectedData, num, num3);
											cryptoStream.FlushFinalBlock();
											byte[] array4 = memoryStream.ToArray();
											array = array4;
										}
									}
								}
							}
						}
					}
				}
				return array;
			}
		}

		// Token: 0x04002966 RID: 10598
		private readonly ICryptoAlgorithmFactory _cryptoAlgorithmFactory;

		// Token: 0x04002967 RID: 10599
		private readonly CryptographicKey _encryptionKey;

		// Token: 0x04002968 RID: 10600
		private readonly bool _predictableIV;

		// Token: 0x04002969 RID: 10601
		private readonly CryptographicKey _validationKey;
	}
}
