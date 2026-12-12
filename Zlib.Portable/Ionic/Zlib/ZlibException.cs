using System;

namespace Ionic.Zlib
{
	/// <summary>
	/// A general purpose exception class for exceptions in the Zlib library.
	/// </summary>
	// Token: 0x02000015 RID: 21
	public class ZlibException : Exception
	{
		/// <summary>
		/// The ZlibException class captures exception information generated
		/// by the Zlib library.
		/// </summary>
		// Token: 0x060000BF RID: 191 RVA: 0x00009729 File Offset: 0x00007929
		public ZlibException()
		{
		}

		/// <summary>
		/// This ctor collects a message attached to the exception.
		/// </summary>
		/// <param name="s">the message for the exception.</param>
		// Token: 0x060000C0 RID: 192 RVA: 0x00009731 File Offset: 0x00007931
		public ZlibException(string s)
			: base(s)
		{
		}
	}
}
