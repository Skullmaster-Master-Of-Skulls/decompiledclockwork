using System;
using System.Net;
using System.Net.Http;

namespace System.Web.Http.Controllers
{
	/// <summary> A converter for creating responses from actions that return an arbitrary <paramref name="T" /> value. </summary>
	/// <typeparam name="T">The declared return type of an action.</typeparam>
	// Token: 0x020000AF RID: 175
	public class ValueResultConverter<T> : IActionResultConverter
	{
		/// <summary>Converts the result of an action with arbitrary return type <paramref name="T" /> to an instance of <see cref="T:System.Net.Http.HttpResponseMessage" />.</summary>
		/// <returns>The newly created <see cref="T:System.Net.Http.HttpResponseMessage" /> object.</returns>
		/// <param name="controllerContext">The action controller context.</param>
		/// <param name="actionResult">The execution result.</param>
		// Token: 0x06000406 RID: 1030 RVA: 0x0000CA54 File Offset: 0x0000AC54
		public HttpResponseMessage Convert(HttpControllerContext controllerContext, object actionResult)
		{
			if (controllerContext == null)
			{
				throw Error.ArgumentNull("controllerContext");
			}
			HttpResponseMessage httpResponseMessage = actionResult as HttpResponseMessage;
			if (httpResponseMessage != null)
			{
				httpResponseMessage.EnsureResponseHasRequest(controllerContext.Request);
				return httpResponseMessage;
			}
			T t = (T)((object)actionResult);
			return controllerContext.Request.CreateResponse(HttpStatusCode.OK, t, controllerContext.Configuration);
		}
	}
}
