using System;
using System.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x02000205 RID: 517
	public abstract class SymmetricKeyExchangeFormatter : KeyExchangeFormatter
	{
		// Token: 0x06000EE4 RID: 3812 RVA: 0x0004231C File Offset: 0x0004131C
		protected SymmetricKeyExchangeFormatter()
		{
		}

		// Token: 0x06000EE5 RID: 3813 RVA: 0x00042324 File Offset: 0x00041324
		protected SymmetricKeyExchangeFormatter(SymmetricAlgorithm key)
		{
			this.Key = key;
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000EE6 RID: 3814 RVA: 0x00042333 File Offset: 0x00041333
		// (set) Token: 0x06000EE7 RID: 3815 RVA: 0x0004233B File Offset: 0x0004133B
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

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000EE8 RID: 3816
		// (set) Token: 0x06000EE9 RID: 3817
		public abstract byte[] KeyBytes { get; set; }

		// Token: 0x04000923 RID: 2339
		private SymmetricAlgorithm _key;
	}
}
