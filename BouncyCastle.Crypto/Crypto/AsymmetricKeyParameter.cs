using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x020003A0 RID: 928
	public abstract class AsymmetricKeyParameter : ICipherParameters
	{
		// Token: 0x06001913 RID: 6419 RVA: 0x0008CE08 File Offset: 0x0008BE08
		protected AsymmetricKeyParameter(bool privateKey)
		{
			this.privateKey = privateKey;
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x06001914 RID: 6420 RVA: 0x0008CE24 File Offset: 0x0008BE24
		public bool IsPrivate
		{
			get
			{
				return this.privateKey;
			}
		}

		// Token: 0x06001915 RID: 6421 RVA: 0x0008CE38 File Offset: 0x0008BE38
		public override bool Equals(object obj)
		{
			AsymmetricKeyParameter asymmetricKeyParameter = obj as AsymmetricKeyParameter;
			return asymmetricKeyParameter != null && this.Equals(asymmetricKeyParameter);
		}

		// Token: 0x06001916 RID: 6422 RVA: 0x0008CE58 File Offset: 0x0008BE58
		protected bool Equals(AsymmetricKeyParameter other)
		{
			return this.privateKey == other.privateKey;
		}

		// Token: 0x06001917 RID: 6423 RVA: 0x0008CE74 File Offset: 0x0008BE74
		public override int GetHashCode()
		{
			return this.privateKey.GetHashCode();
		}

		// Token: 0x04000F71 RID: 3953
		private readonly bool privateKey;
	}
}
