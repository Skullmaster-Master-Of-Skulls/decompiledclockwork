using System;
using System.Net.Http;

namespace System.Web.Http.Hosting
{
	/// <summary> Interface for controlling the use of buffering requests and responses in the host. If a host provides support for buffering requests and/or responses then it can use this interface to determine the policy for when buffering is to be used.</summary>
	// Token: 0x020000B5 RID: 181
	public interface IHostBufferPolicySelector
	{
		/// <summary>Determines whether the host should buffer the <see cref="T:System.Net.Http.HttpRequestMessage" /> entity body.</summary>
		/// <returns>true if buffering should be used; otherwise a streamed request should be used.</returns>
		/// <param name="hostContext">The host context.</param>
		// Token: 0x06000412 RID: 1042
		bool UseBufferedInputStream(object hostContext);

		/// <summary>Determines whether the host should buffer the <see cref="T.System.Net.Http.HttpResponseMessage" /> entity body.</summary>
		/// <returns>true if buffering should be used; otherwise a streamed response should be used.</returns>
		/// <param name="response">The HTTP response message.</param>
		// Token: 0x06000413 RID: 1043
		bool UseBufferedOutputStream(HttpResponseMessage response);
	}
}
