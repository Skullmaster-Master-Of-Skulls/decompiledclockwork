using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Google.Apis.Http;
using Google.Apis.Requests;

namespace Google.Apis.Services
{
	/// <summary>
	/// Client service contains all the necessary information a Google service requires. 
	/// Each concrete <see cref="T:Google.Apis.Requests.IClientServiceRequest" /> has a reference to a service for 
	/// important properties like API key, application name, base Uri, etc.
	/// This service interface also contains serialization methods to serialize an object to stream and deserialize a 
	/// stream into an object.
	/// </summary>
	// Token: 0x02000011 RID: 17
	public interface IClientService : IDisposable
	{
		/// <summary>Gets the HTTP client which is used to create requests.</summary>
		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000095 RID: 149
		ConfigurableHttpClient HttpClient { get; }

		/// <summary>
		/// Gets a HTTP client initializer which is able to custom properties on 
		/// <see cref="T:Google.Apis.Http.ConfigurableHttpClient" /> and 
		/// <see cref="T:Google.Apis.Http.ConfigurableMessageHandler" />.
		/// </summary>
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000096 RID: 150
		IConfigurableHttpClientInitializer HttpClientInitializer { get; }

		/// <summary>Gets the service name.</summary>
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000097 RID: 151
		string Name { get; }

		/// <summary>Gets the BaseUri of the service. All request paths should be relative to this URI.</summary>
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000098 RID: 152
		string BaseUri { get; }

		/// <summary>Gets the BasePath of the service.</summary>
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000099 RID: 153
		string BasePath { get; }

		/// <summary>Gets the supported features by this service.</summary>
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600009A RID: 154
		IList<string> Features { get; }

		/// <summary>Gets or sets whether this service supports GZip.</summary>
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600009B RID: 155
		bool GZipEnabled { get; }

		/// <summary>Gets the API-Key (DeveloperKey) which this service uses for all requests.</summary>
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600009C RID: 156
		string ApiKey { get; }

		/// <summary>Gets the application name to be used in the User-Agent header.</summary>
		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600009D RID: 157
		string ApplicationName { get; }

		/// <summary>
		/// Sets the content of the request by the given body and the this service's configuration. 
		/// First the body object is serialized by the Serializer and then, if GZip is enabled, the content will be
		/// wrapped in a GZip stream, otherwise a regular string stream will be used.
		/// </summary>
		// Token: 0x0600009E RID: 158
		void SetRequestSerailizedContent(HttpRequestMessage request, object body);

		/// <summary>Gets the Serializer used by this service.</summary>
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600009F RID: 159
		ISerializer Serializer { get; }

		/// <summary>Serializes an object into a string representation.</summary>
		// Token: 0x060000A0 RID: 160
		string SerializeObject(object data);

		/// <summary>Deserializes a response into the specified object.</summary>
		// Token: 0x060000A1 RID: 161
		Task<T> DeserializeResponse<T>(HttpResponseMessage response);

		/// <summary>Deserializes an error response into a <see cref="T:Google.Apis.Requests.RequestError" /> object.</summary>
		/// <exception cref="T:Google.GoogleApiException">If no error is found in the response.</exception>
		// Token: 0x060000A2 RID: 162
		Task<RequestError> DeserializeError(HttpResponseMessage response);
	}
}
