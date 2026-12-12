using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2.Responses;

namespace Google.Apis.Auth.OAuth2
{
	/// <summary>
	/// Google OAuth 2.0 credential for accessing protected resources using an access token. The Google OAuth 2.0 
	/// Authorization Server supports server-to-server interactions such as those between a web application and Google
	/// Cloud Storage. The requesting application has to prove its own identity to gain access to an API, and an 
	/// end-user doesn't have to be involved. 
	/// <para>
	/// More details about Compute Engine authentication is available at:
	/// https://cloud.google.com/compute/docs/authentication.
	/// </para>
	/// </summary>
	// Token: 0x02000005 RID: 5
	public class ComputeCredential : ServiceCredential
	{
		/// <summary>Constructs a new Compute credential instance.</summary>
		// Token: 0x06000004 RID: 4 RVA: 0x00002058 File Offset: 0x00000258
		public ComputeCredential()
			: this(new ComputeCredential.Initializer())
		{
		}

		/// <summary>Constructs a new Compute credential instance.</summary>
		// Token: 0x06000005 RID: 5 RVA: 0x00002065 File Offset: 0x00000265
		public ComputeCredential(ComputeCredential.Initializer initializer)
			: base(initializer)
		{
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002070 File Offset: 0x00000270
		public override async Task<bool> RequestAccessTokenAsync(CancellationToken taskCancellationToken)
		{
			HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, this.TokenServerUrl);
			httpRequestMessage.Headers.Add("Metadata-Flavor", "Google");
			this.Token = await TokenResponse.FromHttpResponseAsync(await this.HttpClient.SendAsync(httpRequestMessage, taskCancellationToken).ConfigureAwait(false), this.Clock, ServiceCredential.Logger);
			return true;
		}

		/// <summary>
		/// Detects if application is running on Google Compute Engine. This is achieved by attempting to contact
		/// GCE metadata server, that is only available on GCE. The check is only performed the first time you
		/// call this method, subsequent invocations used cached result of the first call.
		/// </summary>
		// Token: 0x06000007 RID: 7 RVA: 0x000020BD File Offset: 0x000002BD
		public static Task<bool> IsRunningOnComputeEngine()
		{
			return ComputeCredential.isRunningOnComputeEngineCached.Value;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000020CC File Offset: 0x000002CC
		private static async Task<bool> IsRunningOnComputeEngineNoCache()
		{
			bool flag;
			try
			{
				ServiceCredential.Logger.Info("Checking connectivity to ComputeEngine metadata server.", new object[0]);
				HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, "http://metadata.google.internal");
				CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
				cancellationTokenSource.CancelAfter(1000);
				HttpResponseMessage httpResponseMessage = await new HttpClient().SendAsync(httpRequestMessage, cancellationTokenSource.Token).ConfigureAwait(false);
				IEnumerable<string> enumerable = null;
				if (httpResponseMessage.Headers.TryGetValues("Metadata-Flavor", out enumerable))
				{
					using (IEnumerator<string> enumerator = enumerable.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (enumerator.Current == "Google")
							{
								return true;
							}
						}
					}
				}
				ServiceCredential.Logger.Info("Response came from a source other than the Google Compute Engine metadata server.", new object[0]);
				flag = false;
			}
			catch (HttpRequestException)
			{
				ServiceCredential.Logger.Debug("Could not reach the Google Compute Engine metadata service. That is alright if this application is not running on GCE.", new object[0]);
				flag = false;
			}
			catch (WebException)
			{
				ServiceCredential.Logger.Debug("Could not reach the Google Compute Engine metadata service. That is alright if this application is not running on GCE.", new object[0]);
				flag = false;
			}
			catch (OperationCanceledException)
			{
				ServiceCredential.Logger.Warning("Could not reach the Google Compute Engine metadata service. Operation timed out.", new object[0]);
				flag = false;
			}
			return flag;
		}

		/// <summary>The metadata server url.</summary>
		// Token: 0x04000001 RID: 1
		public const string MetadataServerUrl = "http://metadata.google.internal";

		/// <summary>Caches result from first call to <c>IsRunningOnComputeEngine</c> </summary>
		// Token: 0x04000002 RID: 2
		private static readonly Lazy<Task<bool>> isRunningOnComputeEngineCached = new Lazy<Task<bool>>(() => ComputeCredential.IsRunningOnComputeEngineNoCache());

		/// <summary>
		/// Experimentally, 200ms was found to be 99.9999% reliable. 
		/// This is a conservative timeout to minimize hanging on some troublesome network. 
		/// </summary>
		// Token: 0x04000003 RID: 3
		private const int MetadataServerPingTimeoutInMilliseconds = 1000;

		/// <summary>The Metadata flavor header name.</summary>
		// Token: 0x04000004 RID: 4
		private const string MetadataFlavor = "Metadata-Flavor";

		/// <summary>The Metadata header response indicating Google.</summary>
		// Token: 0x04000005 RID: 5
		private const string GoogleMetadataHeader = "Google";

		// Token: 0x04000006 RID: 6
		private const string NotOnGceMessage = "Could not reach the Google Compute Engine metadata service. That is alright if this application is not running on GCE.";

		/// <summary>
		/// An initializer class for the Compute credential. It uses <see cref="F:Google.Apis.Auth.OAuth2.GoogleAuthConsts.ComputeTokenUrl" />
		/// as the token server URL.
		/// </summary>
		// Token: 0x0200002B RID: 43
		public new class Initializer : ServiceCredential.Initializer
		{
			/// <summary>Constructs a new initializer using the default compute token URL.</summary>
			// Token: 0x0600010C RID: 268 RVA: 0x00003659 File Offset: 0x00001859
			public Initializer()
				: this("http://metadata/computeMetadata/v1/instance/service-accounts/default/token")
			{
			}

			/// <summary>Constructs a new initializer using the given token URL.</summary>
			// Token: 0x0600010D RID: 269 RVA: 0x00003666 File Offset: 0x00001866
			public Initializer(string tokenUrl)
				: base(tokenUrl)
			{
			}
		}
	}
}
