using System;
using System.IO;

namespace System.Web.Services.Protocols
{
	// Token: 0x020000E9 RID: 233
	internal abstract class MimeReturnWriter : MimeFormatter
	{
		// Token: 0x060007D9 RID: 2009
		internal abstract void Write(HttpResponse response, Stream outputStream, object returnValue);
	}
}
