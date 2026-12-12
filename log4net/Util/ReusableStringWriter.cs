using System;
using System.IO;
using System.Text;

namespace log4net.Util
{
	/// <summary>
	/// A <see cref="T:System.IO.StringWriter" /> that can be <see cref="M:log4net.Util.ReusableStringWriter.Reset(System.Int32,System.Int32)" /> and reused
	/// </summary>
	/// <remarks>
	/// <para>
	/// A <see cref="T:System.IO.StringWriter" /> that can be <see cref="M:log4net.Util.ReusableStringWriter.Reset(System.Int32,System.Int32)" /> and reused.
	/// This uses a single buffer for string operations.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	// Token: 0x02000115 RID: 277
	public class ReusableStringWriter : StringWriter
	{
		/// <summary>
		/// Create an instance of <see cref="T:log4net.Util.ReusableStringWriter" />
		/// </summary>
		/// <param name="formatProvider">the format provider to use</param>
		/// <remarks>
		/// <para>
		/// Create an instance of <see cref="T:log4net.Util.ReusableStringWriter" />
		/// </para>
		/// </remarks>
		// Token: 0x06000816 RID: 2070 RVA: 0x00019025 File Offset: 0x00017225
		public ReusableStringWriter(IFormatProvider formatProvider)
			: base(formatProvider)
		{
		}

		/// <summary>
		/// Override Dispose to prevent closing of writer
		/// </summary>
		/// <param name="disposing">flag</param>
		/// <remarks>
		/// <para>
		/// Override Dispose to prevent closing of writer
		/// </para>
		/// </remarks>
		// Token: 0x06000817 RID: 2071 RVA: 0x0001902E File Offset: 0x0001722E
		protected override void Dispose(bool disposing)
		{
		}

		/// <summary>
		/// Reset this string writer so that it can be reused.
		/// </summary>
		/// <param name="maxCapacity">the maximum buffer capacity before it is trimmed</param>
		/// <param name="defaultSize">the default size to make the buffer</param>
		/// <remarks>
		/// <para>
		/// Reset this string writer so that it can be reused.
		/// The internal buffers are cleared and reset.
		/// </para>
		/// </remarks>
		// Token: 0x06000818 RID: 2072 RVA: 0x00019030 File Offset: 0x00017230
		public void Reset(int maxCapacity, int defaultSize)
		{
			StringBuilder stringBuilder = this.GetStringBuilder();
			stringBuilder.Length = 0;
			if (stringBuilder.Capacity > maxCapacity)
			{
				stringBuilder.Capacity = defaultSize;
			}
		}
	}
}
