using System;
using System.Configuration;
using System.Security.Cryptography;

namespace System.Web.Security.Cryptography
{
	// Token: 0x02000604 RID: 1540
	internal sealed class HomogenizingCryptoServiceWrapper : ICryptoService
	{
		// Token: 0x06004D9E RID: 19870 RVA: 0x0010D4F7 File Offset: 0x0010B6F7
		public HomogenizingCryptoServiceWrapper(ICryptoService wrapped)
		{
			this.WrappedCryptoService = wrapped;
		}

		// Token: 0x170016C3 RID: 5827
		// (get) Token: 0x06004D9F RID: 19871 RVA: 0x0010D506 File Offset: 0x0010B706
		// (set) Token: 0x06004DA0 RID: 19872 RVA: 0x0010D50E File Offset: 0x0010B70E
		internal ICryptoService WrappedCryptoService { get; private set; }

		// Token: 0x06004DA1 RID: 19873 RVA: 0x0010D518 File Offset: 0x0010B718
		private static byte[] HomogenizeErrors(Func<byte[], byte[]> func, byte[] input)
		{
			byte[] array = null;
			bool flag = false;
			byte[] array2;
			try
			{
				array = func(input);
				array2 = array;
			}
			catch (ConfigurationException)
			{
				flag = true;
				throw;
			}
			finally
			{
				if (array == null && !flag)
				{
					throw new CryptographicException();
				}
			}
			return array2;
		}

		// Token: 0x06004DA2 RID: 19874 RVA: 0x0010D564 File Offset: 0x0010B764
		public byte[] Protect(byte[] clearData)
		{
			return HomogenizingCryptoServiceWrapper.HomogenizeErrors(new Func<byte[], byte[]>(this.WrappedCryptoService.Protect), clearData);
		}

		// Token: 0x06004DA3 RID: 19875 RVA: 0x0010D57E File Offset: 0x0010B77E
		public byte[] Unprotect(byte[] protectedData)
		{
			return HomogenizingCryptoServiceWrapper.HomogenizeErrors(new Func<byte[], byte[]>(this.WrappedCryptoService.Unprotect), protectedData);
		}
	}
}
