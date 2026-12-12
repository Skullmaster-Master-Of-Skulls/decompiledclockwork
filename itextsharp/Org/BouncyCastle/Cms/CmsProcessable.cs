using System;
using System.IO;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x020003E0 RID: 992
	public interface CmsProcessable
	{
		/// <summary>
		/// Return a stream from which the data can be read.
		/// </summary>
		/// <remarks>
		/// This routine may be called more than once, but previous returned
		/// streams should be closed first.
		/// </remarks>
		// Token: 0x0600228B RID: 8843
		Stream Read();

		/// <summary>
		/// Generic routine to copy out the data we want processed.
		/// </summary>
		/// <remarks>
		/// This routine may be called multiple times.
		/// </remarks>
		// Token: 0x0600228C RID: 8844
		void Write(Stream outStream);

		// Token: 0x0600228D RID: 8845
		object GetContent();
	}
}
