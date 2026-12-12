using System;
using System.Net;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines a factory interface for creating IEwsHttpWebRequest and IEwsHttpWebResponse instances.
	/// </summary>
	// Token: 0x020000C9 RID: 201
	internal interface IEwsHttpWebRequestFactory
	{
		/// <summary>
		/// Create a new instance of class that implements the <see cref="T:Microsoft.Exchange.WebServices.Data.IEwsHttpWebRequest" /> interface.
		/// </summary>
		/// <param name="uri">The URI.</param>
		/// <returns>
		/// An object that implements the <see cref="T:Microsoft.Exchange.WebServices.Data.IEwsHttpWebRequest" /> interface.
		/// </returns>
		// Token: 0x06000913 RID: 2323
		IEwsHttpWebRequest CreateRequest(Uri uri);

		/// <summary>
		/// Creates the exception response.
		/// </summary>
		/// <param name="exception">The exception.</param>
		/// <returns></returns>
		// Token: 0x06000914 RID: 2324
		IEwsHttpWebResponse CreateExceptionResponse(WebException exception);
	}
}
