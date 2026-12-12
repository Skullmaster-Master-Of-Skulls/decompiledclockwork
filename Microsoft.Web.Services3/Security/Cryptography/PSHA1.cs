using System;
using System.Security.Cryptography;
using System.Text;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x02000213 RID: 531
	public sealed class PSHA1
	{
		// Token: 0x06000F30 RID: 3888 RVA: 0x00042D48 File Offset: 0x00041D48
		public PSHA1(byte[] secret, byte[] labelSeed)
		{
			if (secret == null || secret.Length == 0)
			{
				throw new ArgumentNullException("secret");
			}
			if (labelSeed == null || labelSeed.Length == 0)
			{
				throw new ArgumentNullException("labelSeed");
			}
			this.secret = secret;
			this.seed = labelSeed;
			this.aValue = this.seed;
			this.chunk = new byte[0];
			this.index = 0;
			this._position = 0;
			this.hmac = new HMACSHA1(secret);
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x00042DC4 File Offset: 0x00041DC4
		public PSHA1(byte[] secret, string label, byte[] seed)
		{
			if (secret == null || secret.Length == 0)
			{
				throw new ArgumentNullException("secret");
			}
			if (seed == null || seed.Length == 0)
			{
				throw new ArgumentNullException("seed");
			}
			this.secret = secret;
			if (label == null)
			{
				label = "WS-Security";
			}
			byte[] bytes = Encoding.UTF8.GetBytes(label);
			this.seed = new byte[bytes.Length + seed.Length];
			bytes.CopyTo(this.seed, 0);
			seed.CopyTo(this.seed, bytes.Length);
			this.aValue = this.seed;
			this.chunk = new byte[0];
			this.index = 0;
			this._position = 0;
			this.hmac = new HMACSHA1(secret);
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x00042E7C File Offset: 0x00041E7C
		private byte GetByte()
		{
			if (this.index >= this.chunk.Length)
			{
				this.hmac.Initialize();
				this.aValue = this.hmac.ComputeHash(this.aValue);
				byte[] array = new byte[this.aValue.Length + this.seed.Length];
				this.aValue.CopyTo(array, 0);
				this.seed.CopyTo(array, this.aValue.Length);
				this.chunk = this.hmac.ComputeHash(array, 0, array.Length);
				this.index = 0;
			}
			this._position++;
			return this.chunk[this.index++];
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x00042F38 File Offset: 0x00041F38
		public byte[] GetKeyBytes(int position, int size)
		{
			if (this._position > position)
			{
				throw new ArgumentOutOfRangeException("position", position, SR.GetString("WSE2380"));
			}
			while (this._position < position)
			{
				this.GetByte();
			}
			byte[] array = new byte[size];
			for (int i = 0; i < size; i++)
			{
				array[i] = this.GetByte();
			}
			return array;
		}

		// Token: 0x04000929 RID: 2345
		private byte[] secret;

		// Token: 0x0400092A RID: 2346
		private byte[] seed;

		// Token: 0x0400092B RID: 2347
		private byte[] aValue;

		// Token: 0x0400092C RID: 2348
		private byte[] chunk;

		// Token: 0x0400092D RID: 2349
		private int index;

		// Token: 0x0400092E RID: 2350
		private int _position;

		// Token: 0x0400092F RID: 2351
		private HMACSHA1 hmac;
	}
}
