using System;

namespace System.Data.OleDb
{
	/// <summary>Provides data for the <see cref="E:System.Data.OleDb.OleDbConnection.InfoMessage" /> event. This class cannot be inherited.</summary>
	// Token: 0x02000253 RID: 595
	public sealed class OleDbInfoMessageEventArgs : EventArgs
	{
		// Token: 0x060025B6 RID: 9654 RVA: 0x00100CDC File Offset: 0x001000DC
		internal OleDbInfoMessageEventArgs(OleDbException exception)
		{
			this.exception = exception;
		}

		/// <summary>Gets the HRESULT following the ANSI SQL standard for the database.</summary>
		/// <returns>The HRESULT, which identifies the source of the error, if the error can be issued from more than one place.</returns>
		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x060025B7 RID: 9655 RVA: 0x00100CF8 File Offset: 0x001000F8
		public int ErrorCode
		{
			get
			{
				return this.exception.ErrorCode;
			}
		}

		/// <summary>Gets the collection of warnings sent from the data source.</summary>
		/// <returns>The collection of warnings sent from the data source.</returns>
		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x060025B8 RID: 9656 RVA: 0x00100D10 File Offset: 0x00100110
		public OleDbErrorCollection Errors
		{
			get
			{
				return this.exception.Errors;
			}
		}

		// Token: 0x060025B9 RID: 9657 RVA: 0x00100D28 File Offset: 0x00100128
		internal bool ShouldSerializeErrors()
		{
			return this.exception.ShouldSerializeErrors();
		}

		/// <summary>Gets the full text of the error sent from the data source.</summary>
		/// <returns>The full text of the error.</returns>
		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x060025BA RID: 9658 RVA: 0x00100D40 File Offset: 0x00100140
		public string Message
		{
			get
			{
				return this.exception.Message;
			}
		}

		/// <summary>Gets the name of the object that generated the error.</summary>
		/// <returns>The name of the object that generated the error.</returns>
		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x060025BB RID: 9659 RVA: 0x00100D58 File Offset: 0x00100158
		public string Source
		{
			get
			{
				return this.exception.Source;
			}
		}

		/// <summary>Retrieves a string representation of the <see cref="E:System.Data.OleDb.OleDbConnection.InfoMessage" /> event.</summary>
		/// <returns>A string representing the <see cref="E:System.Data.OleDb.OleDbConnection.InfoMessage" /> event.</returns>
		// Token: 0x060025BC RID: 9660 RVA: 0x00100D70 File Offset: 0x00100170
		public override string ToString()
		{
			return this.Message;
		}

		// Token: 0x04001724 RID: 5924
		private readonly OleDbException exception;
	}
}
