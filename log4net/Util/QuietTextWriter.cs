using System;
using System.IO;
using log4net.Core;

namespace log4net.Util
{
	/// <summary>
	/// <see cref="T:System.IO.TextWriter" /> that does not leak exceptions
	/// </summary>
	/// <remarks>
	/// <para>
	/// <see cref="T:log4net.Util.QuietTextWriter" /> does not throw exceptions when things go wrong. 
	/// Instead, it delegates error handling to its <see cref="T:log4net.Core.IErrorHandler" />.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x020000F4 RID: 244
	public class QuietTextWriter : TextWriterAdapter
	{
		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="writer">the writer to actually write to</param>
		/// <param name="errorHandler">the error handler to report error to</param>
		/// <remarks>
		/// <para>
		/// Create a new QuietTextWriter using a writer and error handler
		/// </para>
		/// </remarks>
		// Token: 0x060006D9 RID: 1753 RVA: 0x00015B8A File Offset: 0x00013D8A
		public QuietTextWriter(TextWriter writer, IErrorHandler errorHandler)
			: base(writer)
		{
			if (errorHandler == null)
			{
				throw new ArgumentNullException("errorHandler");
			}
			this.ErrorHandler = errorHandler;
		}

		/// <summary>
		/// Gets or sets the error handler that all errors are passed to.
		/// </summary>
		/// <value>
		/// The error handler that all errors are passed to.
		/// </value>
		/// <remarks>
		/// <para>
		/// Gets or sets the error handler that all errors are passed to.
		/// </para>
		/// </remarks>
		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060006DA RID: 1754 RVA: 0x00015BA8 File Offset: 0x00013DA8
		// (set) Token: 0x060006DB RID: 1755 RVA: 0x00015BB0 File Offset: 0x00013DB0
		public IErrorHandler ErrorHandler
		{
			get
			{
				return this.m_errorHandler;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_errorHandler = value;
			}
		}

		/// <summary>
		/// Gets a value indicating whether this writer is closed.
		/// </summary>
		/// <value>
		/// <c>true</c> if this writer is closed, otherwise <c>false</c>.
		/// </value>
		/// <remarks>
		/// <para>
		/// Gets a value indicating whether this writer is closed.
		/// </para>
		/// </remarks>
		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060006DC RID: 1756 RVA: 0x00015BC7 File Offset: 0x00013DC7
		public bool Closed
		{
			get
			{
				return this.m_closed;
			}
		}

		/// <summary>
		/// Writes a character to the underlying writer
		/// </summary>
		/// <param name="value">the char to write</param>
		/// <remarks>
		/// <para>
		/// Writes a character to the underlying writer
		/// </para>
		/// </remarks>
		// Token: 0x060006DD RID: 1757 RVA: 0x00015BD0 File Offset: 0x00013DD0
		public override void Write(char value)
		{
			try
			{
				base.Write(value);
			}
			catch (Exception ex)
			{
				this.m_errorHandler.Error("Failed to write [" + value + "].", ex, ErrorCode.WriteFailure);
			}
		}

		/// <summary>
		/// Writes a buffer to the underlying writer
		/// </summary>
		/// <param name="buffer">the buffer to write</param>
		/// <param name="index">the start index to write from</param>
		/// <param name="count">the number of characters to write</param>
		/// <remarks>
		/// <para>
		/// Writes a buffer to the underlying writer
		/// </para>
		/// </remarks>
		// Token: 0x060006DE RID: 1758 RVA: 0x00015C1C File Offset: 0x00013E1C
		public override void Write(char[] buffer, int index, int count)
		{
			try
			{
				base.Write(buffer, index, count);
			}
			catch (Exception ex)
			{
				this.m_errorHandler.Error("Failed to write buffer.", ex, ErrorCode.WriteFailure);
			}
		}

		/// <summary>
		/// Writes a string to the output.
		/// </summary>
		/// <param name="value">The string data to write to the output.</param>
		/// <remarks>
		/// <para>
		/// Writes a string to the output.
		/// </para>
		/// </remarks>
		// Token: 0x060006DF RID: 1759 RVA: 0x00015C5C File Offset: 0x00013E5C
		public override void Write(string value)
		{
			try
			{
				base.Write(value);
			}
			catch (Exception ex)
			{
				this.m_errorHandler.Error("Failed to write [" + value + "].", ex, ErrorCode.WriteFailure);
			}
		}

		/// <summary>
		/// Closes the underlying output writer.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Closes the underlying output writer.
		/// </para>
		/// </remarks>
		// Token: 0x060006E0 RID: 1760 RVA: 0x00015CA4 File Offset: 0x00013EA4
		public override void Close()
		{
			this.m_closed = true;
			base.Close();
		}

		/// <summary>
		/// The error handler instance to pass all errors to
		/// </summary>
		// Token: 0x040002A3 RID: 675
		private IErrorHandler m_errorHandler;

		/// <summary>
		/// Flag to indicate if this writer is closed
		/// </summary>
		// Token: 0x040002A4 RID: 676
		private bool m_closed;
	}
}
