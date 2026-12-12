using System;

namespace Telerik.Web.Apoc
{
	/// <summary>
	///     This exception is thrown by Apoc when an error occurs.
	/// </summary>
	// Token: 0x02001374 RID: 4980
	public class ApocException : ApplicationException
	{
		/// <summary>
		///     Initialises a new instance of the ApocException class.
		/// </summary>
		/// <remarks>
		///     The <see cref="P:System.Exception.Message" /> property will be initialised 
		///     to <i>innerException.Message</i>
		/// </remarks>
		/// <param name="innerException">
		///     The exception that is the cause of the current exception
		/// </param>
		// Token: 0x0600CFE9 RID: 53225 RVA: 0x002E12BE File Offset: 0x002DF4BE
		public ApocException(Exception innerException)
			: base(innerException.Message, innerException)
		{
		}

		/// <summary>
		///     Initialises a new instance of the ApocException class.
		/// </summary>
		/// <param name="message">
		///     The error message that explains the reason for this exception
		/// </param>
		// Token: 0x0600CFEA RID: 53226 RVA: 0x002E12CD File Offset: 0x002DF4CD
		public ApocException(string message)
			: base(message)
		{
		}

		/// <summary>
		///     Initialises a new instance of the ApocException class.
		/// </summary>
		/// <param name="message">
		///     The error message that explains the reason for this exception
		/// </param>
		/// <param name="innerException">
		///     The exception that is the cause of the current exception
		/// </param>
		// Token: 0x0600CFEB RID: 53227 RVA: 0x002E12D6 File Offset: 0x002DF4D6
		public ApocException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
