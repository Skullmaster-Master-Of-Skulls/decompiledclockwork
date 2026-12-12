using System;

namespace ICSharpCode.SharpZipLib.Checksums
{
	/// <summary>
	/// Interface to compute a data checksum used by checked input/output streams.
	/// A data checksum can be updated by one byte or with a byte array. After each
	/// update the value of the current checksum can be returned by calling
	/// <code>getValue</code>. The complete checksum object can also be reset
	/// so it can be used again with new data.
	/// </summary>
	// Token: 0x02000005 RID: 5
	public interface IChecksum
	{
		/// <summary>
		/// Returns the data checksum computed so far.
		/// </summary>
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000010 RID: 16
		long Value { get; }

		/// <summary>
		/// Resets the data checksum as if no update was ever called.
		/// </summary>
		// Token: 0x06000011 RID: 17
		void Reset();

		/// <summary>
		/// Adds one byte to the data checksum.
		/// </summary>
		/// <param name="value">
		/// the data value to add. The high byte of the int is ignored.
		/// </param>
		// Token: 0x06000012 RID: 18
		void Update(int value);

		/// <summary>
		/// Updates the data checksum with the bytes taken from the array.
		/// </summary>
		/// <param name="buffer">
		/// buffer an array of bytes
		/// </param>
		// Token: 0x06000013 RID: 19
		void Update(byte[] buffer);

		/// <summary>
		/// Adds the byte array to the data checksum.
		/// </summary>
		/// <param name="buffer">
		/// The buffer which contains the data
		/// </param>
		/// <param name="offset">
		/// The offset in the buffer where the data starts
		/// </param>
		/// <param name="count">
		/// the number of data bytes to add.
		/// </param>
		// Token: 0x06000014 RID: 20
		void Update(byte[] buffer, int offset, int count);
	}
}
