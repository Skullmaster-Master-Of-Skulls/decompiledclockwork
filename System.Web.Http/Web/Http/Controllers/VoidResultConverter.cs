using System;
using System.Net;
using System.Net.Http;

namespace System.Web.Http.Controllers
{
	/// <summary>Represents a converter for creating a response from actions that do not return a value.</summary>
	// Token: 0x020000B0 RID: 176
	public class VoidResultConverter : IActionResultConverter
	{
		/// <summary>Converts the created response from actions that do not return a value.</summary>
		/// <returns>The converted response.</returns>
		/// <param name="controllerContext">The context of the controller.</param>
		/// <param name="actionResult">The result of the action.</param>
		// Token: 0x06000408 RID: 1032 RVA: 0x0000CAAD File Offset: 0x0000ACAD
		public HttpResponseMessage Convert(HttpControllerContext controllerContext, object actionResult)
		{
			if (controllerContext == null)
			{
				throw Error.ArgumentNull("controllerContext");
			}
			return controllerContext.Request.CreateResponse(HttpStatusCode.NoContent);
		}
	}
}
