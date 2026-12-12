using System;

namespace NLog.Internal
{
	// Token: 0x0200007C RID: 124
	internal static class EncodingHelpers
	{
		/// <summary>
		/// UTF-8 BOM 239, 187, 191
		/// </summary>
		// Token: 0x040000D4 RID: 212
		internal static readonly byte[] Utf8BOM = new byte[] { 239, 187, 191 };
	}
}
