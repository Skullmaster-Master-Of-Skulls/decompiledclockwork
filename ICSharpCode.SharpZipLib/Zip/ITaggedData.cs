using System;

namespace ICSharpCode.SharpZipLib.Zip
{
	/// <summary>
	/// ExtraData tagged value interface.
	/// </summary>
	// Token: 0x02000073 RID: 115
	public interface ITaggedData
	{
		/// <summary>
		/// Get the ID for this tagged data value.
		/// </summary>
		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000487 RID: 1159
		short TagID { get; }

		/// <summary>
		/// Set the contents of this instance from the data passed.
		/// </summary>
		/// <param name="data">The data to extract contents from.</param>
		/// <param name="offset">The offset to begin extracting data from.</param>
		/// <param name="count">The number of bytes to extract.</param>
		// Token: 0x06000488 RID: 1160
		void SetData(byte[] data, int offset, int count);

		/// <summary>
		/// Get the data representing this instance.
		/// </summary>
		/// <returns>Returns the data for this instance.</returns>
		// Token: 0x06000489 RID: 1161
		byte[] GetData();
	}
}
