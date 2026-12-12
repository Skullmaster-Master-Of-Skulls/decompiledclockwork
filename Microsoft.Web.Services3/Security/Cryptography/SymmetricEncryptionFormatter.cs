using System;
using System.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x02000200 RID: 512
	public abstract class SymmetricEncryptionFormatter : EncryptionFormatter
	{
		// Token: 0x06000EC1 RID: 3777 RVA: 0x00041DB6 File Offset: 0x00040DB6
		protected SymmetricEncryptionFormatter()
		{
		}

		// Token: 0x06000EC2 RID: 3778 RVA: 0x00041DBE File Offset: 0x00040DBE
		protected SymmetricEncryptionFormatter(SymmetricAlgorithm key)
		{
			this.Key = key;
		}

		// Token: 0x06000EC3 RID: 3779 RVA: 0x00041DD0 File Offset: 0x00040DD0
		public override byte[] Decrypt(byte[] data)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			if (this._key == null)
			{
				throw new InvalidOperationException("No cryptographic algorithm was available");
			}
			this._key.Mode = CipherMode.CBC;
			this._key.Padding = PaddingMode.None;
			int num = this._key.BlockSize >> 3;
			byte[] array = new byte[num];
			Array.Copy(data, 0, array, 0, num);
			ICryptoTransform cryptoTransform = this._key.CreateDecryptor(this._key.Key, array);
			byte[] array2 = new byte[(data.Length - num) / cryptoTransform.InputBlockSize * cryptoTransform.OutputBlockSize];
			int i;
			for (i = num; i < data.Length - num; i += num)
			{
				cryptoTransform.TransformBlock(data, i, num, array2, i - num);
			}
			byte[] array3 = cryptoTransform.TransformFinalBlock(data, i, num);
			Array.Copy(array3, 0, array2, i - num, array3.Length);
			int num2 = (int)array2[array2.Length - 1];
			if (array2.Length < num2)
			{
				throw new CryptographicException(SR.GetString("WSE523"));
			}
			if (num2 > num)
			{
				throw new CryptographicException(SR.GetString("WSE523"));
			}
			byte[] array4 = new byte[array2.Length - num2];
			Array.Copy(array2, 0, array4, 0, array2.Length - num2);
			return array4;
		}

		// Token: 0x06000EC4 RID: 3780 RVA: 0x00041EFC File Offset: 0x00040EFC
		public override byte[] Encrypt(byte[] data)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			if (this._key == null)
			{
				throw new InvalidOperationException("No cryptographic algorithm was available");
			}
			this._key.Mode = CipherMode.CBC;
			this._key.Padding = PaddingMode.None;
			this._key.GenerateIV();
			byte[] iv = this._key.IV;
			int num = this._key.BlockSize >> 3;
			int num2 = num - data.Length % num;
			byte[] array = new byte[data.Length + num2];
			Array.Copy(data, 0, array, 0, data.Length);
			for (int i = data.Length; i < array.Length; i++)
			{
				array[i] = (byte)num2;
			}
			ICryptoTransform cryptoTransform = this._key.CreateEncryptor(this._key.Key, iv);
			int num3 = iv.Length;
			int num4 = array.Length / cryptoTransform.InputBlockSize * cryptoTransform.OutputBlockSize;
			byte[] array2 = new byte[num3 + num4];
			Array.Copy(iv, 0, array2, 0, num3);
			int j;
			for (j = 0; j < array.Length - num; j += num)
			{
				cryptoTransform.TransformBlock(array, j, num, array2, num3 + j);
			}
			byte[] array3 = cryptoTransform.TransformFinalBlock(array, j, num);
			Array.Copy(array3, 0, array2, num3 + j, array3.Length);
			return array2;
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06000EC5 RID: 3781 RVA: 0x00042034 File Offset: 0x00041034
		// (set) Token: 0x06000EC6 RID: 3782 RVA: 0x0004203C File Offset: 0x0004103C
		public virtual SymmetricAlgorithm Key
		{
			get
			{
				return this._key;
			}
			set
			{
				this._key = value;
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000EC7 RID: 3783
		// (set) Token: 0x06000EC8 RID: 3784
		public abstract byte[] KeyBytes { get; set; }

		// Token: 0x04000922 RID: 2338
		private SymmetricAlgorithm _key;
	}
}
