using System;
using System.IO;

namespace Microsoft.Web.Services3.Mime
{
	// Token: 0x020000FC RID: 252
	public interface IStreamXmlReader
	{
		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x060007FD RID: 2045
		bool CanStreamContents { get; }

		// Token: 0x060007FE RID: 2046
		Stream ReadContentsAsStream();
	}
}
