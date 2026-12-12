using System;
using System.Text;

namespace System.Data.Odbc
{
	/// <summary>Provides data for the <see cref="E:System.Data.Odbc.OdbcConnection.InfoMessage" /> event.</summary>
	// Token: 0x020002A2 RID: 674
	public sealed class OdbcInfoMessageEventArgs : EventArgs
	{
		// Token: 0x060028FD RID: 10493 RVA: 0x00111114 File Offset: 0x00110514
		internal OdbcInfoMessageEventArgs(OdbcErrorCollection errors)
		{
			this._errors = errors;
		}

		/// <summary>Gets the collection of warnings sent from the data source.</summary>
		/// <returns>The collection of warnings sent from the data source.</returns>
		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x060028FE RID: 10494 RVA: 0x00111130 File Offset: 0x00110530
		public OdbcErrorCollection Errors
		{
			get
			{
				return this._errors;
			}
		}

		/// <summary>Gets the full text of the error sent from the database.</summary>
		/// <returns>The full text of the error.</returns>
		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x060028FF RID: 10495 RVA: 0x00111144 File Offset: 0x00110544
		public string Message
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (object obj in this.Errors)
				{
					OdbcError odbcError = (OdbcError)obj;
					if (0 < stringBuilder.Length)
					{
						stringBuilder.Append(Environment.NewLine);
					}
					stringBuilder.Append(odbcError.Message);
				}
				return stringBuilder.ToString();
			}
		}

		/// <summary>Retrieves a string representation of the <see cref="E:System.Data.Odbc.OdbcConnection.InfoMessage" /> event.</summary>
		/// <returns>A string representing the <see cref="E:System.Data.Odbc.OdbcConnection.InfoMessage" /> event.</returns>
		// Token: 0x06002900 RID: 10496 RVA: 0x001111D0 File Offset: 0x001105D0
		public override string ToString()
		{
			return this.Message;
		}

		// Token: 0x04001AAB RID: 6827
		private OdbcErrorCollection _errors;
	}
}
