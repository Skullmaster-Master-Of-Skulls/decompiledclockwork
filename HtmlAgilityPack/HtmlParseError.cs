using System;

namespace HtmlAgilityPack
{
	/// <summary>
	/// Represents a parsing error found during document parsing.
	/// </summary>
	// Token: 0x02000012 RID: 18
	public class HtmlParseError
	{
		// Token: 0x0600017D RID: 381 RVA: 0x0000B124 File Offset: 0x00009324
		internal HtmlParseError(HtmlParseErrorCode code, int line, int linePosition, int streamPosition, string sourceText, string reason)
		{
			this._code = code;
			this._line = line;
			this._linePosition = linePosition;
			this._streamPosition = streamPosition;
			this._sourceText = sourceText;
			this._reason = reason;
		}

		/// <summary>
		/// Gets the type of error.
		/// </summary>
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600017E RID: 382 RVA: 0x0000B159 File Offset: 0x00009359
		public HtmlParseErrorCode Code
		{
			get
			{
				return this._code;
			}
		}

		/// <summary>
		/// Gets the line number of this error in the document.
		/// </summary>
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600017F RID: 383 RVA: 0x0000B161 File Offset: 0x00009361
		public int Line
		{
			get
			{
				return this._line;
			}
		}

		/// <summary>
		/// Gets the column number of this error in the document.
		/// </summary>
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000180 RID: 384 RVA: 0x0000B169 File Offset: 0x00009369
		public int LinePosition
		{
			get
			{
				return this._linePosition;
			}
		}

		/// <summary>
		/// Gets a description for the error.
		/// </summary>
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000181 RID: 385 RVA: 0x0000B171 File Offset: 0x00009371
		public string Reason
		{
			get
			{
				return this._reason;
			}
		}

		/// <summary>
		/// Gets the the full text of the line containing the error.
		/// </summary>
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000182 RID: 386 RVA: 0x0000B179 File Offset: 0x00009379
		public string SourceText
		{
			get
			{
				return this._sourceText;
			}
		}

		/// <summary>
		/// Gets the absolute stream position of this error in the document, relative to the start of the document.
		/// </summary>
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000183 RID: 387 RVA: 0x0000B181 File Offset: 0x00009381
		public int StreamPosition
		{
			get
			{
				return this._streamPosition;
			}
		}

		// Token: 0x0400007B RID: 123
		private HtmlParseErrorCode _code;

		// Token: 0x0400007C RID: 124
		private int _line;

		// Token: 0x0400007D RID: 125
		private int _linePosition;

		// Token: 0x0400007E RID: 126
		private string _reason;

		// Token: 0x0400007F RID: 127
		private string _sourceText;

		// Token: 0x04000080 RID: 128
		private int _streamPosition;
	}
}
