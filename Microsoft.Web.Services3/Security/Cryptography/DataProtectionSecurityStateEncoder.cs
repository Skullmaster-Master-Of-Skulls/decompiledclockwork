using System;
using System.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x0200020F RID: 527
	internal sealed class DataProtectionSecurityStateEncoder : SecurityStateEncoder
	{
		// Token: 0x06000F15 RID: 3861 RVA: 0x000429B3 File Offset: 0x000419B3
		public DataProtectionSecurityStateEncoder()
			: this(DataProtectionScope.CurrentUser)
		{
		}

		// Token: 0x06000F16 RID: 3862 RVA: 0x000429BC File Offset: 0x000419BC
		public DataProtectionSecurityStateEncoder(DataProtectionScope protectionScope)
			: this(protectionScope, null)
		{
		}

		// Token: 0x06000F17 RID: 3863 RVA: 0x000429C6 File Offset: 0x000419C6
		public DataProtectionSecurityStateEncoder(DataProtectionScope protectionScope, byte[] entropy)
		{
			this._protectionScope = protectionScope;
			if (entropy == null)
			{
				this._entropy = null;
				return;
			}
			this._entropy = new byte[entropy.Length];
			Buffer.BlockCopy(entropy, 0, this._entropy, 0, entropy.Length);
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06000F18 RID: 3864 RVA: 0x000429FF File Offset: 0x000419FF
		public DataProtectionScope ProtectionScope
		{
			get
			{
				return this._protectionScope;
			}
		}

		// Token: 0x06000F19 RID: 3865 RVA: 0x00042A08 File Offset: 0x00041A08
		public byte[] GetEntropy()
		{
			byte[] array = null;
			if (this._entropy != null)
			{
				array = new byte[this._entropy.Length];
				Buffer.BlockCopy(this._entropy, 0, array, 0, this._entropy.Length);
			}
			return array;
		}

		// Token: 0x06000F1A RID: 3866 RVA: 0x00042A44 File Offset: 0x00041A44
		protected internal override byte[] DecodeSecurityState(byte[] data)
		{
			return ProtectedData.Unprotect(data, this._entropy, this._protectionScope);
		}

		// Token: 0x06000F1B RID: 3867 RVA: 0x00042A58 File Offset: 0x00041A58
		protected internal override byte[] EncodeSecurityState(byte[] data)
		{
			return ProtectedData.Protect(data, this._entropy, this._protectionScope);
		}

		// Token: 0x04000925 RID: 2341
		private byte[] _entropy;

		// Token: 0x04000926 RID: 2342
		private DataProtectionScope _protectionScope;
	}
}
