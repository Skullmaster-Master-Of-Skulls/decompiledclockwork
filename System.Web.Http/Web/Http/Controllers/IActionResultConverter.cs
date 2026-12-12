using System;
using System.Net.Http;

namespace System.Web.Http.Controllers
{
	/// <summary> A contract for a conversion routine that can take the result of an action returned from &lt;see cref="M:System.Web.Http.Controllers.HttpActionDescriptor.ExecuteAsync(System.Web.Http.Controllers.HttpControllerContext,System.Collections.Generic.IDictionary{System.String,System.Object})" /&gt; and convert it to an instance of <see cref="T:System.Net.Http.HttpResponseMessage" />. </summary>
	// Token: 0x02000032 RID: 50
	public interface IActionResultConverter
	{
		/// <summary>Converts the specified <see cref="T:System.Web.Http.Controllers.IActionResultConverter" /> object to another object.</summary>
		/// <returns>The converted object.</returns>
		/// <param name="controllerContext">The controller context.</param>
		/// <param name="actionResult">The action result.</param>
		// Token: 0x06000133 RID: 307
		HttpResponseMessage Convert(HttpControllerContext controllerContext, object actionResult);
	}
}
