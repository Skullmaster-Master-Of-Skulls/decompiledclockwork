using System;

namespace Microsoft.Web.Services3.Security.Xml
{
	// Token: 0x0200026E RID: 622
	internal class CryptoHelper
	{
		// Token: 0x060011F0 RID: 4592 RVA: 0x0004F3F9 File Offset: 0x0004E3F9
		internal static void ValidateBufferBounds(char[] buffer, int offset, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (count < 0 || count > buffer.Length)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (offset < 0 || offset > buffer.Length - count)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
		}
	}
}
