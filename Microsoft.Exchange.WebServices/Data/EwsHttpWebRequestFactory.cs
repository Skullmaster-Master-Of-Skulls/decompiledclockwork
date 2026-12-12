using System;
using System.Net;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents an implementation of IEwsHttpWebRequestFactory using EwsHttpWebRequest.
	/// </summary>
	// Token: 0x020000CA RID: 202
	internal class EwsHttpWebRequestFactory : IEwsHttpWebRequestFactory
	{
		/// <summary>
		/// Create a new instance of <see cref="T:Microsoft.Exchange.WebServices.Data.EwsHttpWebRequest" />.
		/// </summary>
		/// <param name="uri">The service URI.</param>
		/// <returns>An instance of <see cref="T:Microsoft.Exchange.WebServices.Data.IEwsHttpWebRequest" />./// </returns>
		// Token: 0x06000915 RID: 2325 RVA: 0x0001DD16 File Offset: 0x0001CD16
		IEwsHttpWebRequest IEwsHttpWebRequestFactory.CreateRequest(Uri uri)
		{
			return new EwsHttpWebRequest(uri);
		}

		/// <summary>
		/// Creates response from a WebException.
		/// </summary>
		/// <param name="exception">The exception.</param>
		/// <returns>Instance of IEwsHttpWebResponse.</returns>
		// Token: 0x06000916 RID: 2326 RVA: 0x0001DD1E File Offset: 0x0001CD1E
		IEwsHttpWebResponse IEwsHttpWebRequestFactory.CreateExceptionResponse(WebException exception)
		{
			EwsUtilities.ValidateParam(exception, "exception");
			if (exception.Response == null)
			{
				throw new InvalidOperationException("The exception does not contain response.");
			}
			return new EwsHttpWebResponse(exception.Response as HttpWebResponse);
		}
	}
}
