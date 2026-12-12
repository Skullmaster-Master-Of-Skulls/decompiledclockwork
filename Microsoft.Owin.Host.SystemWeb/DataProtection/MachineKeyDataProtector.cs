using System;
using System.Web.Security;

namespace Microsoft.Owin.Host.SystemWeb.DataProtection
{
	// Token: 0x0200000F RID: 15
	internal class MachineKeyDataProtector
	{
		// Token: 0x06000090 RID: 144 RVA: 0x0000482A File Offset: 0x00002A2A
		public MachineKeyDataProtector(params string[] purposes)
		{
			this._purposes = purposes;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00004839 File Offset: 0x00002A39
		public virtual byte[] Protect(byte[] userData)
		{
			return MachineKey.Protect(userData, this._purposes);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00004847 File Offset: 0x00002A47
		public virtual byte[] Unprotect(byte[] protectedData)
		{
			return MachineKey.Unprotect(protectedData, this._purposes);
		}

		// Token: 0x04000049 RID: 73
		private readonly string[] _purposes;
	}
}
