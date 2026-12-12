using System;
using System.Net;

namespace System.Web.Mvc
{
	/// <summary>Defines an object that is used to indicate that the requested resource was not found.</summary>
	// Token: 0x020000DD RID: 221
	public class HttpNotFoundResult : HttpStatusCodeResult
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.HttpNotFoundResult" /> class.</summary>
		// Token: 0x060005BA RID: 1466 RVA: 0x0000FB3F File Offset: 0x0000DD3F
		public HttpNotFoundResult()
			: this(null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.HttpNotFoundResult" /> class using a status description.</summary>
		/// <param name="statusDescription">The status description.</param>
		// Token: 0x060005BB RID: 1467 RVA: 0x0000FB48 File Offset: 0x0000DD48
		public HttpNotFoundResult(string statusDescription)
			: base(HttpStatusCode.NotFound, statusDescription)
		{
		}
	}
}
