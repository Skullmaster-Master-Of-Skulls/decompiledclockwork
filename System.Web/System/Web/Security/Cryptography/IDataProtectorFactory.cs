using System;
using System.Security.Cryptography;

namespace System.Web.Security.Cryptography
{
	// Token: 0x02000600 RID: 1536
	internal interface IDataProtectorFactory
	{
		// Token: 0x06004D96 RID: 19862
		DataProtector GetDataProtector(Purpose purpose);
	}
}
