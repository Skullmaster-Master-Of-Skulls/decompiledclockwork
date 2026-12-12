using System;
using System.Security.Cryptography;

namespace System.Web.Security.Cryptography
{
	// Token: 0x020005FF RID: 1535
	internal sealed class DataProtectorCryptoService : ICryptoService
	{
		// Token: 0x06004D92 RID: 19858 RVA: 0x0010D343 File Offset: 0x0010B543
		public DataProtectorCryptoService(IDataProtectorFactory dataProtectorFactory, Purpose purpose)
		{
			this._dataProtectorFactory = dataProtectorFactory;
			this._purpose = purpose;
		}

		// Token: 0x06004D93 RID: 19859 RVA: 0x0010D35C File Offset: 0x0010B55C
		private byte[] PerformOperation(byte[] data, bool protect)
		{
			byte[] array;
			using (new ApplicationImpersonationContext())
			{
				DataProtector dataProtector = null;
				try
				{
					dataProtector = this._dataProtectorFactory.GetDataProtector(this._purpose);
					array = (protect ? dataProtector.Protect(data) : dataProtector.Unprotect(data));
				}
				finally
				{
					IDisposable disposable = dataProtector as IDisposable;
					if (disposable != null)
					{
						disposable.Dispose();
					}
				}
			}
			return array;
		}

		// Token: 0x06004D94 RID: 19860 RVA: 0x0010D3D4 File Offset: 0x0010B5D4
		public byte[] Protect(byte[] clearData)
		{
			return this.PerformOperation(clearData, true);
		}

		// Token: 0x06004D95 RID: 19861 RVA: 0x0010D3DE File Offset: 0x0010B5DE
		public byte[] Unprotect(byte[] protectedData)
		{
			return this.PerformOperation(protectedData, false);
		}

		// Token: 0x0400295D RID: 10589
		private readonly IDataProtectorFactory _dataProtectorFactory;

		// Token: 0x0400295E RID: 10590
		private readonly Purpose _purpose;
	}
}
