using System;
using System.IO;
using log4net.Core;

namespace log4net.Util
{
	/// <summary>
	/// Subclass of <see cref="T:log4net.Util.QuietTextWriter" /> that maintains a count of 
	/// the number of bytes written.
	/// </summary>
	/// <remarks>
	/// <para>
	/// This writer counts the number of bytes written.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x020000F5 RID: 245
	public class CountingQuietTextWriter : QuietTextWriter
	{
		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="writer">The <see cref="T:System.IO.TextWriter" /> to actually write to.</param>
		/// <param name="errorHandler">The <see cref="T:log4net.Core.IErrorHandler" /> to report errors to.</param>
		/// <remarks>
		/// <para>
		/// Creates a new instance of the <see cref="T:log4net.Util.CountingQuietTextWriter" /> class 
		/// with the specified <see cref="T:System.IO.TextWriter" /> and <see cref="T:log4net.Core.IErrorHandler" />.
		/// </para>
		/// </remarks>
		// Token: 0x060006E1 RID: 1761 RVA: 0x00015CB3 File Offset: 0x00013EB3
		public CountingQuietTextWriter(TextWriter writer, IErrorHandler errorHandler)
			: base(writer, errorHandler)
		{
			this.m_countBytes = 0L;
		}

		/// <summary>
		/// Writes a character to the underlying writer and counts the number of bytes written.
		/// </summary>
		/// <param name="value">the char to write</param>
		/// <remarks>
		/// <para>
		/// Overrides implementation of <see cref="T:log4net.Util.QuietTextWriter" />. Counts
		/// the number of bytes written.
		/// </para>
		/// </remarks>
		// Token: 0x060006E2 RID: 1762 RVA: 0x00015CC8 File Offset: 0x00013EC8
		public override void Write(char value)
		{
			try
			{
				base.Write(value);
				this.m_countBytes += (long)this.Encoding.GetByteCount(new char[] { value });
			}
			catch (Exception ex)
			{
				base.ErrorHandler.Error("Failed to write [" + value + "].", ex, ErrorCode.WriteFailure);
			}
		}

		/// <summary>
		/// Writes a buffer to the underlying writer and counts the number of bytes written.
		/// </summary>
		/// <param name="buffer">the buffer to write</param>
		/// <param name="index">the start index to write from</param>
		/// <param name="count">the number of characters to write</param>
		/// <remarks>
		/// <para>
		/// Overrides implementation of <see cref="T:log4net.Util.QuietTextWriter" />. Counts
		/// the number of bytes written.
		/// </para>
		/// </remarks>
		// Token: 0x060006E3 RID: 1763 RVA: 0x00015D38 File Offset: 0x00013F38
		public override void Write(char[] buffer, int index, int count)
		{
			if (count > 0)
			{
				try
				{
					base.Write(buffer, index, count);
					this.m_countBytes += (long)this.Encoding.GetByteCount(buffer, index, count);
				}
				catch (Exception ex)
				{
					base.ErrorHandler.Error("Failed to write buffer.", ex, ErrorCode.WriteFailure);
				}
			}
		}

		/// <summary>
		/// Writes a string to the output and counts the number of bytes written.
		/// </summary>
		/// <param name="str">The string data to write to the output.</param>
		/// <remarks>
		/// <para>
		/// Overrides implementation of <see cref="T:log4net.Util.QuietTextWriter" />. Counts
		/// the number of bytes written.
		/// </para>
		/// </remarks>
		// Token: 0x060006E4 RID: 1764 RVA: 0x00015D98 File Offset: 0x00013F98
		public override void Write(string str)
		{
			if (str != null && str.Length > 0)
			{
				try
				{
					base.Write(str);
					this.m_countBytes += (long)this.Encoding.GetByteCount(str);
				}
				catch (Exception ex)
				{
					base.ErrorHandler.Error("Failed to write [" + str + "].", ex, ErrorCode.WriteFailure);
				}
			}
		}

		/// <summary>
		/// Gets or sets the total number of bytes written.
		/// </summary>
		/// <value>
		/// The total number of bytes written.
		/// </value>
		/// <remarks>
		/// <para>
		/// Gets or sets the total number of bytes written.
		/// </para>
		/// </remarks>
		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060006E5 RID: 1765 RVA: 0x00015E04 File Offset: 0x00014004
		// (set) Token: 0x060006E6 RID: 1766 RVA: 0x00015E0C File Offset: 0x0001400C
		public long Count
		{
			get
			{
				return this.m_countBytes;
			}
			set
			{
				this.m_countBytes = value;
			}
		}

		/// <summary>
		/// Total number of bytes written.
		/// </summary>
		// Token: 0x040002A5 RID: 677
		private long m_countBytes;
	}
}
