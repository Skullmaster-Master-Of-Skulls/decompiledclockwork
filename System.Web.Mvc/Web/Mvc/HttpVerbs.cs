using System;

namespace System.Web.Mvc
{
	/// <summary>Enumerates the HTTP verbs.</summary>
	// Token: 0x020001AC RID: 428
	[Flags]
	public enum HttpVerbs
	{
		/// <summary>Retrieves the information or entity that is identified by the URI of the request.</summary>
		// Token: 0x04000332 RID: 818
		Get = 1,
		/// <summary>Posts a new entity as an addition to a URI.</summary>
		// Token: 0x04000333 RID: 819
		Post = 2,
		/// <summary>Replaces an entity that is identified by a URI.</summary>
		// Token: 0x04000334 RID: 820
		Put = 4,
		/// <summary>Requests that a specified URI be deleted.</summary>
		// Token: 0x04000335 RID: 821
		Delete = 8,
		/// <summary>Retrieves the message headers for the information or entity that is identified by the URI of the request.</summary>
		// Token: 0x04000336 RID: 822
		Head = 16,
		/// <summary>Requests that a set of changes described in the   request entity be applied to the resource identified by the Request-   URI.</summary>
		// Token: 0x04000337 RID: 823
		Patch = 32,
		/// <summary>Represents a request for information about the communication options available on the request/response chain identified by the Request-URI.</summary>
		// Token: 0x04000338 RID: 824
		Options = 64
	}
}
