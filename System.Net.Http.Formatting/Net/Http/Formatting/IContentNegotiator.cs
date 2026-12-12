using System;
using System.Collections.Generic;

namespace System.Net.Http.Formatting
{
	/// <summary> Performs content negotiation.  This is the process of selecting a response writer (formatter) in compliance with header values in the request. </summary>
	// Token: 0x02000040 RID: 64
	public interface IContentNegotiator
	{
		/// <summary> Performs content negotiating by selecting the most appropriate <see cref="T:System.Net.Http.Formatting.MediaTypeFormatter" /> out of the passed in formatters for the given request that can serialize an object of the given type. </summary>
		/// <returns>The result of the negotiation containing the most appropriate <see cref="T:System.Net.Http.Formatting.MediaTypeFormatter" /> instance, or null if there is no appropriate formatter.</returns>
		/// <param name="type">The type to be serialized.</param>
		/// <param name="request">Request message, which contains the header values used to perform negotiation.</param>
		/// <param name="formatters">The set of <see cref="T:System.Net.Http.Formatting.MediaTypeFormatter" /> objects from which to choose.</param>
		// Token: 0x0600024C RID: 588
		ContentNegotiationResult Negotiate(Type type, HttpRequestMessage request, IEnumerable<MediaTypeFormatter> formatters);
	}
}
