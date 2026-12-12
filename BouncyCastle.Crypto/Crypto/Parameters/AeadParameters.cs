using System;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x02000399 RID: 921
	public class AeadParameters : ICipherParameters
	{
		// Token: 0x060018F2 RID: 6386 RVA: 0x0008C824 File Offset: 0x0008B824
		public AeadParameters(KeyParameter key, int macSize, byte[] nonce)
			: this(key, macSize, nonce, null)
		{
		}

		// Token: 0x060018F3 RID: 6387 RVA: 0x0008C83C File Offset: 0x0008B83C
		public AeadParameters(KeyParameter key, int macSize, byte[] nonce, byte[] associatedText)
		{
			this.key = key;
			this.nonce = nonce;
			this.macSize = macSize;
			this.associatedText = associatedText;
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x060018F4 RID: 6388 RVA: 0x0008C86C File Offset: 0x0008B86C
		public virtual KeyParameter Key
		{
			get
			{
				return this.key;
			}
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x060018F5 RID: 6389 RVA: 0x0008C880 File Offset: 0x0008B880
		public virtual int MacSize
		{
			get
			{
				return this.macSize;
			}
		}

		// Token: 0x060018F6 RID: 6390 RVA: 0x0008C894 File Offset: 0x0008B894
		public virtual byte[] GetAssociatedText()
		{
			return this.associatedText;
		}

		// Token: 0x060018F7 RID: 6391 RVA: 0x0008C8A8 File Offset: 0x0008B8A8
		public virtual byte[] GetNonce()
		{
			return this.nonce;
		}

		// Token: 0x04000F65 RID: 3941
		private readonly byte[] associatedText;

		// Token: 0x04000F66 RID: 3942
		private readonly byte[] nonce;

		// Token: 0x04000F67 RID: 3943
		private readonly KeyParameter key;

		// Token: 0x04000F68 RID: 3944
		private readonly int macSize;
	}
}
