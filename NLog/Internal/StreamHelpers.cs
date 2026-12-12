using System;
using System.IO;

namespace NLog.Internal
{
	/// <summary>
	/// Stream helpers
	/// </summary>
	// Token: 0x020000B1 RID: 177
	public static class StreamHelpers
	{
		/// <summary>
		/// Copy stream input to output. Skip the first bytes
		/// </summary>
		/// <param name="input">stream to read from</param>
		/// <param name="output">stream to write to</param>
		/// <param name="offset">first bytes to skip (optional)</param>
		// Token: 0x06000567 RID: 1383 RVA: 0x0000C2F8 File Offset: 0x0000A4F8
		public static void CopyWithOffset(this Stream input, Stream output, int offset)
		{
			if (offset < 0)
			{
				throw new ArgumentException("negative offset");
			}
			input.Seek((long)offset, SeekOrigin.Current);
			byte[] array = new byte[4096];
			int num;
			while ((num = input.Read(array, 0, array.Length)) > 0)
			{
				output.Write(array, 0, num);
			}
		}
	}
}
