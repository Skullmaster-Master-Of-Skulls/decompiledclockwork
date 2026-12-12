using System;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x020001FF RID: 511
	public abstract class EncryptionFormatter
	{
		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000EBB RID: 3771
		public abstract string AlgorithmURI { get; }

		// Token: 0x06000EBC RID: 3772
		public abstract byte[] Decrypt(byte[] data);

		// Token: 0x06000EBD RID: 3773
		public abstract byte[] Encrypt(byte[] data);

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000EBE RID: 3774 RVA: 0x00041D8E File Offset: 0x00040D8E
		// (set) Token: 0x06000EBF RID: 3775 RVA: 0x00041D91 File Offset: 0x00040D91
		public virtual string Parameters
		{
			get
			{
				return null;
			}
			set
			{
				if (value != null && value.Length != 0)
				{
					throw new NotSupportedException(SR.GetString("WSE2378"));
				}
			}
		}
	}
}
