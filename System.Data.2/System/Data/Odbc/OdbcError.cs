using System;

namespace System.Data.Odbc
{
	/// <summary>Collects information relevant to a warning or error returned by the data source.</summary>
	// Token: 0x0200029B RID: 667
	[Serializable]
	public sealed class OdbcError
	{
		// Token: 0x060028CE RID: 10446 RVA: 0x001108EC File Offset: 0x0010FCEC
		internal OdbcError(string source, string message, string state, int nativeerror)
		{
			this._source = source;
			this._message = message;
			this._state = state;
			this._nativeerror = nativeerror;
		}

		/// <summary>Gets a short description of the error.</summary>
		/// <returns>A description of the error.</returns>
		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x060028CF RID: 10447 RVA: 0x0011091C File Offset: 0x0010FD1C
		public string Message
		{
			get
			{
				if (this._message == null)
				{
					return string.Empty;
				}
				return this._message;
			}
		}

		/// <summary>Gets the five-character error code that follows the ANSI SQL standard for the database.</summary>
		/// <returns>The five-character error code, which identifies the source of the error if the error can be issued from more than one place.</returns>
		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x060028D0 RID: 10448 RVA: 0x00110940 File Offset: 0x0010FD40
		public string SQLState
		{
			get
			{
				return this._state;
			}
		}

		/// <summary>Gets the data source-specific error information.</summary>
		/// <returns>The data source-specific error information.</returns>
		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x060028D1 RID: 10449 RVA: 0x00110954 File Offset: 0x0010FD54
		public int NativeError
		{
			get
			{
				return this._nativeerror;
			}
		}

		/// <summary>Gets the name of the driver that generated the error.</summary>
		/// <returns>The name of the driver that generated the error.</returns>
		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x060028D2 RID: 10450 RVA: 0x00110968 File Offset: 0x0010FD68
		public string Source
		{
			get
			{
				if (this._source == null)
				{
					return string.Empty;
				}
				return this._source;
			}
		}

		// Token: 0x060028D3 RID: 10451 RVA: 0x0011098C File Offset: 0x0010FD8C
		internal void SetSource(string Source)
		{
			this._source = Source;
		}

		/// <summary>Gets the complete text of the error message.</summary>
		/// <returns>The complete text of the error.</returns>
		// Token: 0x060028D4 RID: 10452 RVA: 0x001109A0 File Offset: 0x0010FDA0
		public override string ToString()
		{
			return this.Message;
		}

		// Token: 0x04001AA1 RID: 6817
		internal string _message;

		// Token: 0x04001AA2 RID: 6818
		internal string _state;

		// Token: 0x04001AA3 RID: 6819
		internal int _nativeerror;

		// Token: 0x04001AA4 RID: 6820
		internal string _source;
	}
}
