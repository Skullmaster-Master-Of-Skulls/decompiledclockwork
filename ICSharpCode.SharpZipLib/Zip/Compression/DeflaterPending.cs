using System;

namespace ICSharpCode.SharpZipLib.Zip.Compression
{
	/// <summary>
	/// This class stores the pending output of the Deflater.
	///
	/// author of the original java version : Jochen Hoenicke
	/// </summary>
	// Token: 0x02000049 RID: 73
	public class DeflaterPending : PendingBuffer
	{
		/// <summary>
		/// Construct instance with default buffer size
		/// </summary>
		// Token: 0x0600032B RID: 811 RVA: 0x00011B36 File Offset: 0x00010B36
		public DeflaterPending()
			: base(65536)
		{
		}
	}
}
