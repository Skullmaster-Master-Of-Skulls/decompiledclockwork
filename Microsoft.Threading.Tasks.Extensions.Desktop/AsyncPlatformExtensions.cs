using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data.SqlClient;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Net.NetworkInformation;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication.ExtendedProtection;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.ServiceModel;
using System.ServiceModel.Description;
using System.ServiceModel.Discovery;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;

/// <summary>
///     Provides asynchronous wrappers for .NET Framework operations.
/// </summary>
/// <summary>
///     Provides asynchronous wrappers for .NET Framework operations.
/// </summary>
// Token: 0x02000003 RID: 3
public static class AsyncPlatformExtensions
{
	/// <summary>Downloads the resource with the specified URI as a string, asynchronously.</summary>
	/// <param name="webClient">The WebClient.</param>
	/// <param name="address">The URI from which to download data.</param>
	/// <returns>A Task that contains the downloaded string.</returns>
	// Token: 0x06000007 RID: 7 RVA: 0x000021BC File Offset: 0x000003BC
	public static Task<string> DownloadStringTaskAsync(this WebClient webClient, string address)
	{
		return webClient.DownloadStringTaskAsync(webClient.GetUri(address));
	}

	/// <summary>Downloads the resource with the specified URI as a string, asynchronously.</summary>
	/// <param name="webClient">The WebClient.</param>
	/// <param name="address">The URI from which to download data.</param>
	/// <returns>A Task that contains the downloaded string.</returns>
	// Token: 0x06000008 RID: 8 RVA: 0x00002254 File Offset: 0x00000454
	public static Task<string> DownloadStringTaskAsync(this WebClient webClient, Uri address)
	{
		TaskCompletionSource<string> tcs = new TaskCompletionSource<string>(address);
		DownloadStringCompletedEventHandler completedHandler = null;
		completedHandler = delegate(object sender, DownloadStringCompletedEventArgs e)
		{
			TaskServices.HandleEapCompletion<string>(tcs, true, e, () => e.Result, delegate
			{
				webClient.DownloadStringCompleted -= completedHandler;
			});
		};
		webClient.DownloadStringCompleted += completedHandler;
		try
		{
			webClient.DownloadStringAsync(address, tcs);
		}
		catch
		{
			webClient.DownloadStringCompleted -= completedHandler;
			throw;
		}
		return tcs.Task;
	}

	/// <summary>Opens a readable stream for the data downloaded from a resource, asynchronously.</summary>
	/// <param name="webClient">The WebClient.</param>
	/// <param name="address">The URI for which the stream should be opened.</param>
	/// <returns>A Task that contains the opened stream.</returns>
	// Token: 0x06000009 RID: 9 RVA: 0x000022E8 File Offset: 0x000004E8
	public static Task<Stream> OpenReadTaskAsync(this WebClient webClient, string address)
	{
		return webClient.OpenReadTaskAsync(webClient.GetUri(address));
	}

	/// <summary>Opens a readable stream for the data downloaded from a resource, asynchronously.</summary>
	/// <param name="webClient">The WebClient.</param>
	/// <param name="address">The URI for which the stream should be opened.</param>
	/// <returns>A Task that contains the opened stream.</returns>
	// Token: 0x0600000A RID: 10 RVA: 0x00002380 File Offset: 0x00000580
	public static Task<Stream> OpenReadTaskAsync(this WebClient webClient, Uri address)
	{
		TaskCompletionSource<Stream> tcs = new TaskCompletionSource<Stream>(address);
		OpenReadCompletedEventHandler handler = null;
		handler = delegate(object sender, OpenReadCompletedEventArgs e)
		{
			TaskServices.HandleEapCompletion<Stream>(tcs, true, e, () => e.Result, delegate
			{
				webClient.OpenReadCompleted -= handler;
			});
		};
		webClient.OpenReadCompleted += handler;
		try
		{
			webClient.OpenReadAsync(address, tcs);
		}
		catch
		{
			webClient.OpenReadCompleted -= handler;
			throw;
		}
		return tcs.Task;
	}

	/// <summary>Opens a writeable stream for uploading data to a resource, asynchronously.</summary>
	/// <param name="webClient">The WebClient.</param>
	/// <param name="address">The URI for which the stream should be opened.</param>
	/// <returns>A Task that contains the opened stream.</returns>
	// Token: 0x0600000B RID: 11 RVA: 0x00002414 File Offset: 0x00000614
	public static Task<Stream> OpenWriteTaskAsync(this WebClient webClient, string address)
	{
		return webClient.OpenWriteTaskAsync(webClient.GetUri(address), null);
	}

	/// <summary>Opens a writeable stream for uploading data to a resource, asynchronously.</summary>
	/// <param name="webClient">The WebClient.</param>
	/// <param name="address">The URI for which the stream should be opened.</param>
	/// <returns>A Task that contains the opened stream.</returns>
	// Token: 0x0600000C RID: 12 RVA: 0x00002424 File Offset: 0x00000624
	public static Task<Stream> OpenWriteTaskAsync(this WebClient webClient, Uri address)
	{
		return webClient.OpenWriteTaskAsync(address, null);
	}

	/// <summary>Opens a writeable stream for uploading data to a resource, asynchronously.</summary>
	/// <param name="webClient">The WebClient.</param>
	/// <param name="address">The URI for which the stream should be opened.</param>
	/// <param name="method">The HTTP method that should be used to open the stream.</param>
	/// <returns>A Task that contains the opened stream.</returns>
	// Token: 0x0600000D RID: 13 RVA: 0x0000242E File Offset: 0x0000062E
	public static Task<Stream> OpenWriteTaskAsync(this WebClient webClient, string address, string method)
	{
		return webClient.OpenWriteTaskAsync(webClient.GetUri(address), method);
	}

	/// <summary>Opens a writeable stream for uploading data to a resource, asynchronously.</summary>
	/// <param name="webClient">The WebClient.</param>
	/// <param name="address">The URI for which the stream should be opened.</param>
	/// <param name="method">The HTTP method that should be used to open the stream.</param>
	/// <returns>A Task that contains the opened stream.</returns>
	// Token: 0x0600000E RID: 14 RVA: 0x000024C4 File Offset: 0x000006C4
	public static Task<Stream> OpenWriteTaskAsync(this WebClient webClient, Uri address, string method)
	{
		TaskCompletionSource<Stream> tcs = new TaskCompletionSource<Stream>(address);
		OpenWriteCompletedEventHandler handler = null;
		handler = delegate(object sender, OpenWriteCompletedEventArgs e)
		{
			TaskServices.HandleEapCompletion<Stream>(tcs, true, e, () => e.Result, delegate
			{
				webClient.OpenWriteCompleted -= handler;
			});
		};
		webClient.OpenWriteCompleted += handler;
		try
		{
			webClient.OpenWriteAsync(address, method, tcs);
		}
		catch
		{
			webClient.OpenWriteCompleted -= handler;
			throw;
		}
		return tcs.Task;
	}

	/// <summary>Uploads data in a string to the specified resource, asynchronously.</summary>
	/// <param name="webClient">The WebClient.</param>
	/// <param name="address">The URI to which the data should be uploaded.</param>
	/// <param name="data">The data to upload.</param>
	/// <returns>A Task containing the data in the response from the upload.</returns>
	// Token: 0x0600000F RID: 15 RVA: 0x00002558 File Offset: 0x00000758
	public static Task<string> UploadStringTaskAsync(this WebClient webClient, string address, string data)
	{
		return webClient.UploadStringTaskAsync(address, null, data);
	}

	/// <summary>Uploads data in a string to the specified resource, asynchronously.</summary>
	/// <param name="webClient">The WebClient.</param>
	/// <param name="address">The URI to which the data should be uploaded.</param>
	/// <param name="data">The data to upload.</param>
	/// <returns>A Task containing the data in the response from the upload.</returns>
	// Token: 0x06000010 RID: 16 RVA: 0x00002563 File Offset: 0x00000763
	public static Task<string> UploadStringTaskAsync(this WebClient webClient, Uri address, string data)
	{
		return webClient.UploadStringTaskAsync(address, null, data);
	}

	/// <summary>Uploads data in a string to the specified resource, asynchronously.</summary>
	/// <param name="webClient">The WebClient.</param>
	/// <param name="address">The URI to which the data should be uploaded.</param>
	/// <param name="method">The HTTP method that should be used to upload the data.</param>
	/// <param name="data">The data to upload.</param>
	/// <returns>A Task containing the data in the response from the upload.</returns>
	// Token: 0x06000011 RID: 17 RVA: 0x0000256E File Offset: 0x0000076E
	public static Task<string> UploadStringTaskAsync(this WebClient webClient, string address, string method, string data)
	{
		return webClient.UploadStringTaskAsync(webClient.GetUri(address), method, data);
	}

	/// <summary>Uploads data in a string to the specified resource, asynchronously.</summary>
	/// <param name="webClient">The WebClient.</param>
	/// <param name="address">The URI to which the data should be uploaded.</param>
	/// <param name="method">The HTTP method that should be used to upload the data.</param>
	/// <param name="data">The data to upload.</param>
	/// <returns>A Task containing the data in the response from the upload.</returns>
	// Token: 0x06000012 RID: 18 RVA: 0x00002608 File Offset: 0x00000808
	public static Task<string> UploadStringTaskAsync(this WebClient webClient, Uri address, string method, string data)
	{
		TaskCompletionSource<string> tcs = new TaskCompletionSource<string>(address);
		UploadStringCompletedEventHandler handler = null;
		handler = delegate(object sender, UploadStringCompletedEventArgs e)
		{
			TaskServices.HandleEapCompletion<string>(tcs, true, e, () => e.Result, delegate
			{
				webClient.UploadStringCompleted -= handler;
			});
		};
		webClient.UploadStringCompleted += handler;
		try
		{
			webClient.UploadStringAsync(address, method, data, tcs);
		}
		catch
		{
			webClient.UploadStringCompleted -= handler;
			throw;
		}
		return tcs.Task;
	}

	/// <summary>Converts a path to a Uri using the WebClient's logic.</summary>
	/// <remarks>Based on WebClient's private GetUri method.</remarks>
	// Token: 0x06000013 RID: 19 RVA: 0x000026A0 File Offset: 0x000008A0
	private static Uri GetUri(this WebClient webClient, string path)
	{
		string baseAddress = webClient.BaseAddress;
		Uri uri;
		if (!string.IsNullOrEmpty(baseAddress))
		{
			if (!Uri.TryCreate(new Uri(baseAddress), path, out uri))
			{
				return new Uri(path);
			}
		}
		else if (!Uri.TryCreate(path, UriKind.Absolute, out uri))
		{
			return new Uri(path);
		}
		return webClient.GetUri(uri);
	}

	/// <summary>Converts a path to a Uri using the WebClient's logic.</summary>
	/// <remarks>Based on WebClient's private GetUri method.</remarks>
	// Token: 0x06000014 RID: 20 RVA: 0x000026EC File Offset: 0x000008EC
	private static Uri GetUri(this WebClient webClient, Uri address)
	{
		if (address == null)
		{
			throw new ArgumentNullException("address");
		}
		Uri uri = address;
		string baseAddress = webClient.BaseAddress;
		if (!address.IsAbsoluteUri && !string.IsNullOrEmpty(baseAddress) && !Uri.TryCreate(webClient.GetUri(baseAddress), address, out uri))
		{
			return address;
		}
		if (uri.Query != null && !(uri.Query == string.Empty))
		{
			return uri;
		}
		StringBuilder stringBuilder = new StringBuilder();
		string text = string.Empty;
		NameValueCollection queryString = webClient.QueryString;
		for (int i = 0; i < queryString.Count; i++)
		{
			stringBuilder.Append(text + queryString.AllKeys[i] + "=" + queryString[i]);
			text = "&";
		}
		return new UriBuilder(uri)
		{
			Query = stringBuilder.ToString()
		}.Uri;
	}

	/// <summary>Downloads the resource with the specified URI as a byte array, asynchronously.</summary>
	/// <param name="webClient">The WebClient.</param>
	/// <param name="address">The URI from which to download data.</param>
	/// <returns>A Task that contains the downloaded data.</returns>
	// Token: 0x06000015 RID: 21 RVA: 0x000027C6 File Offset: 0x000009C6
	public static Task<byte[]> DownloadDataTaskAsync(this WebClient webClient, string address)
	{
		return webClient.DownloadDataTaskAsync(webClient.GetUri(address));
	}

	/// <summary>Downloads the resource with the specified URI as a byte array, asynchronously.</summary>
	/// <param name="webClient">The WebClient.</param>
	/// <param name="address">The URI from which to download data.</param>
	/// <returns>A Task that contains the downloaded data.</returns>
	// Token: 0x06000016 RID: 22 RVA: 0x0000285C File Offset: 0x00000A5C
	public static Task<byte[]> DownloadDataTaskAsync(this WebClient webClient, Uri address)
	{
		TaskCompletionSource<byte[]> tcs = new TaskCompletionSource<byte[]>(address);
		DownloadDataCompletedEventHandler completedHandler = null;
		completedHandler = delegate(object sender, DownloadDataCompletedEventArgs e)
		{
			TaskServices.HandleEapCompletion<byte[]>(tcs, true, e, () => e.Result, delegate
			{
				webClient.DownloadDataCompleted -= completedHandler;
			});
		};
		webClient.DownloadDataCompleted += completedHandler;
		try
		{
			webClient.DownloadDataAsync(address, tcs);
		}
		catch
		{
			webClient.DownloadDataCompleted -= completedHandler;
			throw;
		}
		return tcs.Task;
	}

	/// <summary>Downloads the resource with the specified URI to a local file, asynchronously.</summary>
	/// <param name="webClient">The WebClient.</param>
	/// <param name="address">The URI from which to download data.</param>
	/// <param name="fileName">The name of the local file that is to receive the data.</param>
	/// <returns>A Task that contains the downloaded data.</returns>
	// Token: 0x06000017 RID: 23 RVA: 0x000028F0 File Offset: 0x00000AF0
	public static Task DownloadFileTaskAsync(this WebClient webClient, string address, string fileName)
	{
		return webClient.DownloadFileTaskAsync(webClient.GetUri(address), fileName);
	}

	/// <summary>Downloads the resource with the specified URI to a local file, asynchronously.</summary>
	/// <param name="webClient">The WebClient.</param>
	/// <param name="address">The URI from which to download data.</param>
	/// <param name="fileName">The name of the local file that is to receive the data.</param>
	/// <returns>A Task that contains the downloaded data.</returns>
	// Token: 0x06000018 RID: 24 RVA: 0x00002958 File Offset: 0x00000B58
	public static Task DownloadFileTaskAsync(this WebClient webClient, Uri address, string fileName)
	{
		TaskCompletionSource<object> tcs = new TaskCompletionSource<object>(address);
		AsyncCompletedEventHandler completedHandler = null;
		completedHandler = delegate(object sender, AsyncCompletedEventArgs e)
		{
			TaskServices.HandleEapCompletion<object>(tcs, true, e, () => null, delegate
			{
				webClient.DownloadFileCompleted -= completedHandler;
			});
		};
		webClient.DownloadFileCompleted += completedHandler;
		try
		{
			webClient.DownloadFileAsync(address, fileName, tcs);
		}
		catch
		{
			webClient.DownloadFileCompleted -= completedHandler;
			throw;
		}
		return tcs.Task;
	}

	/// <summary>Uploads data to the specified resource, asynchronously.</summary>
	/// <param name="webClient">The WebClient.</param>
	/// <param name="address">The URI to which the data should be uploaded.</param>
	/// <param name="data">The data to upload.</param>
	/// <returns>A Task containing the data in the response from the upload.</returns>
	// Token: 0x06000019 RID: 25 RVA: 0x000029EC File Offset: 0x00000BEC
	public static Task<byte[]> UploadDataTaskAsync(this WebClient webClient, string address, byte[] data)
	{
		return webClient.UploadDataTaskAsync(webClient.GetUri(address), null, data);
	}

	/// <summary>Uploads data to the specified resource, asynchronously.</summary>
	/// <param name="webClient">The WebClient.</param>
	/// <param name="address">The URI to which the data should be uploaded.</param>
	/// <param name="data">The data to upload.</param>
	/// <returns>A Task containing the data in the response from the upload.</returns>
	// Token: 0x0600001A RID: 26 RVA: 0x000029FD File Offset: 0x00000BFD
	public static Task<byte[]> UploadDataTaskAsync(this WebClient webClient, Uri address, byte[] data)
	{
		return webClient.UploadDataTaskAsync(address, null, data);
	}

	/// <summary>Uploads data to the specified resource, asynchronously.</summary>
	/// <param name="webClient">The WebClient.</param>
	/// <param name="address">The URI to which the data should be uploaded.</param>
	/// <param name="method">The HTTP method that should be used to upload the data.</param>
	/// <param name="data">The data to upload.</param>
	/// <returns>A Task containing the data in the response from the upload.</returns>
	// Token: 0x0600001B RID: 27 RVA: 0x00002A08 File Offset: 0x00000C08
	public static Task<byte[]> UploadDataTaskAsync(this WebClient webClient, string address, string method, byte[] data)
	{
		return webClient.UploadDataTaskAsync(webClient.GetUri(address), method, data);
	}

	/// <summary>Uploads data to the specified resource, asynchronously.</summary>
	/// <param name="webClient">The WebClient.</param>
	/// <param name="address">The URI to which the data should be uploaded.</param>
	/// <param name="method">The HTTP method that should be used to upload the data.</param>
	/// <param name="data">The data to upload.</param>
	/// <returns>A Task containing the data in the response from the upload.</returns>
	// Token: 0x0600001C RID: 28 RVA: 0x00002AA0 File Offset: 0x00000CA0
	public static Task<byte[]> UploadDataTaskAsync(this WebClient webClient, Uri address, string method, byte[] data)
	{
		TaskCompletionSource<byte[]> tcs = new TaskCompletionSource<byte[]>(address);
		UploadDataCompletedEventHandler handler = null;
		handler = delegate(object sender, UploadDataCompletedEventArgs e)
		{
			TaskServices.HandleEapCompletion<byte[]>(tcs, true, e, () => e.Result, delegate
			{
				webClient.UploadDataCompleted -= handler;
			});
		};
		webClient.UploadDataCompleted += handler;
		try
		{
			webClient.UploadDataAsync(address, method, data, tcs);
		}
		catch
		{
			webClient.UploadDataCompleted -= handler;
			throw;
		}
		return tcs.Task;
	}

	/// <summary>Uploads a file to the specified resource, asynchronously.</summary>
	/// <param name="webClient">The WebClient.</param>
	/// <param name="address">The URI to which the file should be uploaded.</param>
	/// <param name="fileName">A path to the file to upload.</param>
	/// <returns>A Task containing the data in the response from the upload.</returns>
	// Token: 0x0600001D RID: 29 RVA: 0x00002B38 File Offset: 0x00000D38
	public static Task<byte[]> UploadFileTaskAsync(this WebClient webClient, string address, string fileName)
	{
		return webClient.UploadFileTaskAsync(webClient.GetUri(address), null, fileName);
	}

	/// <summary>Uploads a file to the specified resource, asynchronously.</summary>
	/// <param name="webClient">The WebClient.</param>
	/// <param name="address">The URI to which the file should be uploaded.</param>
	/// <param name="fileName">A path to the file to upload.</param>
	/// <returns>A Task containing the data in the response from the upload.</returns>
	// Token: 0x0600001E RID: 30 RVA: 0x00002B49 File Offset: 0x00000D49
	public static Task<byte[]> UploadFileTaskAsync(this WebClient webClient, Uri address, string fileName)
	{
		return webClient.UploadFileTaskAsync(address, null, fileName);
	}

	/// <summary>Uploads a file to the specified resource, asynchronously.</summary>
	/// <param name="webClient">The WebClient.</param>
	/// <param name="address">The URI to which the file should be uploaded.</param>
	/// <param name="method">The HTTP method that should be used to upload the file.</param>
	/// <param name="fileName">A path to the file to upload.</param>
	/// <returns>A Task containing the data in the response from the upload.</returns>
	// Token: 0x0600001F RID: 31 RVA: 0x00002B54 File Offset: 0x00000D54
	public static Task<byte[]> UploadFileTaskAsync(this WebClient webClient, string address, string method, string fileName)
	{
		return webClient.UploadFileTaskAsync(webClient.GetUri(address), method, fileName);
	}

	/// <summary>Uploads a file to the specified resource, asynchronously.</summary>
	/// <param name="webClient">The WebClient.</param>
	/// <param name="address">The URI to which the file should be uploaded.</param>
	/// <param name="method">The HTTP method that should be used to upload the file.</param>
	/// <param name="fileName">A path to the file to upload.</param>
	/// <returns>A Task containing the data in the response from the upload.</returns>
	// Token: 0x06000020 RID: 32 RVA: 0x00002BEC File Offset: 0x00000DEC
	public static Task<byte[]> UploadFileTaskAsync(this WebClient webClient, Uri address, string method, string fileName)
	{
		TaskCompletionSource<byte[]> tcs = new TaskCompletionSource<byte[]>(address);
		UploadFileCompletedEventHandler handler = null;
		handler = delegate(object sender, UploadFileCompletedEventArgs e)
		{
			TaskServices.HandleEapCompletion<byte[]>(tcs, true, e, () => e.Result, delegate
			{
				webClient.UploadFileCompleted -= handler;
			});
		};
		webClient.UploadFileCompleted += handler;
		try
		{
			webClient.UploadFileAsync(address, method, fileName, tcs);
		}
		catch
		{
			webClient.UploadFileCompleted -= handler;
			throw;
		}
		return tcs.Task;
	}

	/// <summary>Causes an online announcement (Hello) message to be sent asynchronously with the specified endpoint discovery metadata and user-defined state. The specified  is called when the operation completes.</summary>
	/// <returns>Task instance.</returns>
	/// <param name="discoveryMetadata">The endpoint discovery metadata.</param>
	/// <param name="source">The source.</param>
	// Token: 0x06000021 RID: 33 RVA: 0x00002C84 File Offset: 0x00000E84
	public static Task AnnounceOnlineTaskAsync(this AnnouncementClient source, EndpointDiscoveryMetadata discoveryMetadata)
	{
		return Task.Factory.FromAsync<EndpointDiscoveryMetadata>(new Func<EndpointDiscoveryMetadata, AsyncCallback, object, IAsyncResult>(source.BeginAnnounceOnline), new Action<IAsyncResult>(source.EndAnnounceOnline), discoveryMetadata, null);
	}

	/// <summary>Causes an offline announcement (Bye) message to be sent asynchronously with the specified endpoint discovery metadata and user-defined state. The specified  is called when the operation completes.</summary>
	/// <returns>Task instance.</returns>
	/// <param name="discoveryMetadata">The endpoint discovery metadata.</param>
	/// <param name="source">The source.</param>
	// Token: 0x06000022 RID: 34 RVA: 0x00002CAA File Offset: 0x00000EAA
	public static Task AnnounceOfflineTaskAsync(this AnnouncementClient source, EndpointDiscoveryMetadata discoveryMetadata)
	{
		return Task.Factory.FromAsync<EndpointDiscoveryMetadata>(new Func<EndpointDiscoveryMetadata, AsyncCallback, object, IAsyncResult>(source.BeginAnnounceOffline), new Action<IAsyncResult>(source.EndAnnounceOffline), discoveryMetadata, null);
	}

	/// <summary>Begins asynchronously retrieving an incoming request.</summary>
	/// <returns>Task object that indicates the status of the asynchronous operation.</returns>
	/// <exception cref="T:System.Net.HttpListenerException">A Win32 function call failed. Check the exception's  property to determine the cause of the exception.</exception>
	/// <exception cref="T:System.InvalidOperationException">This object has not been started or is currently stopped.</exception>
	/// <exception cref="T:System.ObjectDisposedException">This object is closed.</exception>
	/// <param name="source">The source.</param>
	// Token: 0x06000023 RID: 35 RVA: 0x00002CD0 File Offset: 0x00000ED0
	public static Task<HttpListenerContext> GetContextAsync(this HttpListener source)
	{
		return Task<HttpListenerContext>.Factory.FromAsync(new Func<AsyncCallback, object, IAsyncResult>(source.BeginGetContext), new Func<IAsyncResult, HttpListenerContext>(source.EndGetContext), null);
	}

	/// <summary>Starts an asynchronous request for the client's X.509 v.3 certificate.</summary>
	/// <returns>Task that indicates the status of the operation.</returns>
	/// <param name="source">The source.</param>
	// Token: 0x06000024 RID: 36 RVA: 0x00002CF5 File Offset: 0x00000EF5
	public static Task<X509Certificate2> GetClientCertificateAsync(this HttpListenerRequest source)
	{
		return Task<X509Certificate2>.Factory.FromAsync(new Func<AsyncCallback, object, IAsyncResult>(source.BeginGetClientCertificate), new Func<IAsyncResult, X509Certificate2>(source.EndGetClientCertificate), null);
	}

	/// <summary>Called by clients to begin an asynchronous operation to authenticate the client, and optionally the server, in a client-server connection. This method does not block.</summary>
	/// <returns>Task object indicating the status of the asynchronous operation. </returns>
	/// <exception cref="T:System.Security.Authentication.AuthenticationException">The authentication failed. You can use this object to retry the authentication.</exception>
	/// <exception cref="T:System.Security.Authentication.InvalidCredentialException">The authentication failed. You can use this object to retry the authentication.</exception>
	/// <exception cref="T:System.ObjectDisposedException">This object has been closed.</exception>
	/// <exception cref="T:System.InvalidOperationException">Authentication has already occurred.- or -This stream was used previously to attempt authentication as the server. You cannot use the stream to retry authentication as the client.</exception>
	/// <param name="source">The source.</param>
	// Token: 0x06000025 RID: 37 RVA: 0x00002D1A File Offset: 0x00000F1A
	public static Task AuthenticateAsClientAsync(this NegotiateStream source)
	{
		return Task.Factory.FromAsync(new Func<AsyncCallback, object, IAsyncResult>(source.BeginAuthenticateAsClient), new Action<IAsyncResult>(source.EndAuthenticateAsClient), null);
	}

	/// <summary>Called by clients to begin an asynchronous operation to authenticate the client, and optionally the server, in a client-server connection. The authentication process uses the specified credentials. This method does not block.</summary>
	/// <returns>Task object indicating the status of the asynchronous operation. </returns>
	/// <param name="credential">The  that is used to establish the identity of the client.</param>
	/// <param name="targetName">The Service Principal Name (SPN) that uniquely identifies the server to authenticate.</param>
	/// <exception cref="T:System.ArgumentNullException"> is null.- or -<paramref name="targetName" /> is null.</exception>
	/// <exception cref="T:System.Security.Authentication.AuthenticationException">The authentication failed. You can use this object to retry the authentication.</exception>
	/// <exception cref="T:System.Security.Authentication.InvalidCredentialException">The authentication failed. You can use this object to retry the authentication.</exception>
	/// <exception cref="T:System.ObjectDisposedException">This object has been closed.</exception>
	/// <exception cref="T:System.InvalidOperationException">Authentication has already occurred.- or -This stream was used previously to attempt authentication as the server. You cannot use the stream to retry authentication as the client.</exception>
	/// <param name="source">The source.</param>
	// Token: 0x06000026 RID: 38 RVA: 0x00002D41 File Offset: 0x00000F41
	public static Task AuthenticateAsClientAsync(this NegotiateStream source, NetworkCredential credential, string targetName)
	{
		return Task.Factory.FromAsync<NetworkCredential, string>(new Func<NetworkCredential, string, AsyncCallback, object, IAsyncResult>(source.BeginAuthenticateAsClient), new Action<IAsyncResult>(source.EndAuthenticateAsClient), credential, targetName, null);
	}

	/// <summary>Called by clients to begin an asynchronous operation to authenticate the client, and optionally the server, in a client-server connection. The authentication process uses the specified credentials and channel binding. This method does not block.</summary>
	/// <returns>Task object indicating the status of the asynchronous operation.</returns>
	/// <param name="credential">The  that is used to establish the identity of the client.</param>
	/// <param name="binding">The  that is used for extended protection.</param>
	/// <param name="targetName">The Service Principal Name (SPN) that uniquely identifies the server to authenticate.</param>
	/// <exception cref="T:System.ArgumentNullException"> is null.- or -<paramref name="targetName" /> is null.</exception>
	/// <exception cref="T:System.Security.Authentication.AuthenticationException">The authentication failed. You can use this object to retry the authentication.</exception>
	/// <exception cref="T:System.Security.Authentication.InvalidCredentialException">The authentication failed. You can use this object to retry the authentication.</exception>
	/// <exception cref="T:System.InvalidOperationException">Authentication has already occurred.- or -This stream was used previously to attempt authentication as the server. You cannot use the stream to retry authentication as the client.</exception>
	/// <exception cref="T:System.ObjectDisposedException">This object has been closed.</exception>
	/// <param name="source">The source.</param>
	// Token: 0x06000027 RID: 39 RVA: 0x00002D6A File Offset: 0x00000F6A
	public static Task AuthenticateAsClientAsync(this NegotiateStream source, NetworkCredential credential, ChannelBinding binding, string targetName)
	{
		return Task.Factory.FromAsync<NetworkCredential, ChannelBinding, string>(new Func<NetworkCredential, ChannelBinding, string, AsyncCallback, object, IAsyncResult>(source.BeginAuthenticateAsClient), new Action<IAsyncResult>(source.EndAuthenticateAsClient), credential, binding, targetName, null);
	}

	/// <summary>Called by servers to begin an asynchronous operation to authenticate the client, and optionally the server, in a client-server connection. This method does not block.</summary>
	/// <returns>Task object indicating the status of the asynchronous operation. </returns>
	/// <exception cref="T:System.Security.Authentication.AuthenticationException">The authentication failed. You can use this object to retry the authentication.</exception>
	/// <exception cref="T:System.Security.Authentication.InvalidCredentialException">The authentication failed. You can use this object to retry the authentication.</exception>
	/// <exception cref="T:System.ObjectDisposedException">This object has been closed.</exception>
	/// <exception cref="T:System.NotSupportedException">Windows 95 and Windows 98 are not supported.</exception>
	/// <param name="source">The source.</param>
	// Token: 0x06000028 RID: 40 RVA: 0x00002D94 File Offset: 0x00000F94
	public static Task AuthenticateAsServerAsync(this NegotiateStream source)
	{
		return Task.Factory.FromAsync(new Func<AsyncCallback, object, IAsyncResult>(source.BeginAuthenticateAsServer), new Action<IAsyncResult>(source.EndAuthenticateAsServer), null);
	}

	/// <summary>Called by servers to begin an asynchronous operation to authenticate the client, and optionally the server, in a client-server connection. The authentication process uses the specified extended protection policy. This method does not block.</summary>
	/// <returns>Task object indicating the status of the asynchronous operation.</returns>
	/// <param name="policy">The  that is used for extended protection.</param>
	/// <exception cref="T:System.ArgumentException">The  and <see cref="P:System.Security.Authentication.ExtendedProtection.ExtendedProtectionPolicy.CustomServiceNames" /> on the extended protection policy passed in the  parameter are both null.</exception>
	/// <exception cref="T:System.Security.Authentication.AuthenticationException">The authentication failed. You can use this object to retry the authentication.</exception>
	/// <exception cref="T:System.Security.Authentication.InvalidCredentialException">The authentication failed. You can use this object to retry the authentication.</exception>
	/// <exception cref="T:System.NotSupportedException">Windows 95 and Windows 98 are not supported.</exception>
	/// <exception cref="T:System.ObjectDisposedException">This object has been closed.</exception>
	/// <param name="source">The source.</param>
	// Token: 0x06000029 RID: 41 RVA: 0x00002DBB File Offset: 0x00000FBB
	public static Task AuthenticateAsServerAsync(this NegotiateStream source, ExtendedProtectionPolicy policy)
	{
		return Task.Factory.FromAsync<ExtendedProtectionPolicy>(new Func<ExtendedProtectionPolicy, AsyncCallback, object, IAsyncResult>(source.BeginAuthenticateAsServer), new Action<IAsyncResult>(source.EndAuthenticateAsServer), policy, null);
	}

	/// <summary>Called by servers to begin an asynchronous operation to authenticate the client, and optionally the server, in a client-server connection. The authentication process uses the specified server credentials and authentication options. This method does not block.</summary>
	/// <returns>Task object indicating the status of the asynchronous operation. </returns>
	/// <param name="credential">The  that is used to establish the identity of the client.</param>
	/// <param name="requiredProtectionLevel">One of the  values, indicating the security services for the stream.</param>
	/// <param name="requiredImpersonationLevel">One of the  values, indicating how the server can use the client's credentials to access resources.</param>
	/// <exception cref="T:System.ArgumentNullException"> is null.</exception>
	/// <exception cref="T:System.ArgumentOutOfRangeException"> must be , <see cref="F:System.Security.Principal.TokenImpersonationLevel.Impersonation" />, or <see cref="F:System.Security.Principal.TokenImpersonationLevel.Delegation" />,</exception>
	/// <exception cref="T:System.Security.Authentication.AuthenticationException">The authentication failed. You can use this object to retry the authentication.</exception>
	/// <exception cref="T:System.Security.Authentication.InvalidCredentialException">The authentication failed. You can use this object to retry the authentication.</exception>
	/// <exception cref="T:System.ObjectDisposedException">This object has been closed.</exception>
	/// <exception cref="T:System.InvalidOperationException">Authentication has already occurred.- or -This stream was used previously to attempt authentication as the client. You cannot use the stream to retry authentication as the server.</exception>
	/// <exception cref="T:System.NotSupportedException">Windows 95 and Windows 98 are not supported.</exception>
	/// <param name="source">The source.</param>
	// Token: 0x0600002A RID: 42 RVA: 0x00002DE3 File Offset: 0x00000FE3
	public static Task AuthenticateAsServerAsync(this NegotiateStream source, NetworkCredential credential, ProtectionLevel requiredProtectionLevel, TokenImpersonationLevel requiredImpersonationLevel)
	{
		return Task.Factory.FromAsync<NetworkCredential, ProtectionLevel, TokenImpersonationLevel>(new Func<NetworkCredential, ProtectionLevel, TokenImpersonationLevel, AsyncCallback, object, IAsyncResult>(source.BeginAuthenticateAsServer), new Action<IAsyncResult>(source.EndAuthenticateAsServer), credential, requiredProtectionLevel, requiredImpersonationLevel, null);
	}

	/// <summary>Called by clients to begin an asynchronous operation to authenticate the server and optionally the client.</summary>
	/// <returns>Task object that indicates the status of the asynchronous operation. </returns>
	/// <param name="targetHost">The name of the server that shares this .</param>
	/// <exception cref="T:System.ArgumentNullException"> is null.</exception>
	/// <exception cref="T:System.Security.Authentication.AuthenticationException">The authentication failed and left this object in an unusable state.</exception>
	/// <exception cref="T:System.InvalidOperationException">Authentication has already occurred.-or-Server authentication using this  was tried previously.-or- Authentication is already in progress.</exception>
	/// <exception cref="T:System.ObjectDisposedException">This object has been closed.</exception>
	/// <param name="source">The source.</param>
	// Token: 0x0600002B RID: 43 RVA: 0x00002E0D File Offset: 0x0000100D
	public static Task AuthenticateAsClientAsync(this SslStream source, string targetHost)
	{
		return Task.Factory.FromAsync<string>(new Func<string, AsyncCallback, object, IAsyncResult>(source.BeginAuthenticateAsClient), new Action<IAsyncResult>(source.EndAuthenticateAsClient), targetHost, null);
	}

	/// <summary>Called by servers to begin an asynchronous operation to authenticate the client and optionally the server in a client-server connection.</summary>
	/// <returns>Task object indicating the status of the asynchronous operation. </returns>
	/// <param name="serverCertificate">The X509Certificate used to authenticate the server.</param>
	/// <exception cref="T:System.ArgumentNullException"> is null.</exception>
	/// <exception cref="T:System.Security.Authentication.AuthenticationException">The authentication failed and left this object in an unusable state.</exception>
	/// <exception cref="T:System.InvalidOperationException">Authentication has already occurred.-or-Client authentication using this  was tried previously.-or- Authentication is already in progress.</exception>
	/// <exception cref="T:System.ObjectDisposedException">This object has been closed.</exception>
	/// <exception cref="T:System.PlatformNotSupportedException">The  method is not supported on Windows 95, Windows 98, or Windows Millennium.</exception>
	/// <param name="source">The source.</param>
	// Token: 0x0600002C RID: 44 RVA: 0x00002E35 File Offset: 0x00001035
	public static Task AuthenticateAsServerAsync(this SslStream source, X509Certificate serverCertificate)
	{
		return Task.Factory.FromAsync<X509Certificate>(new Func<X509Certificate, AsyncCallback, object, IAsyncResult>(source.BeginAuthenticateAsServer), new Action<IAsyncResult>(source.EndAuthenticateAsServer), serverCertificate, null);
	}

	/// <summary>Starts an asynchronous request for a remote host connection. The host is specified by a host name and a port number.</summary>
	/// <returns>Task that represents the asynchronous connection.</returns>
	/// <param name="hostname">The name of the remote host.</param>
	/// <param name="port">The port number of the remote host.</param>
	/// <exception cref="T:System.ArgumentNullException"> is null. </exception>
	/// <exception cref="T:System.ObjectDisposedException">The  has been closed. </exception>
	/// <exception cref="T:System.NotSupportedException">This method is valid for sockets in the  or  families.</exception>
	/// <exception cref="T:System.ArgumentOutOfRangeException">The port number is not valid.</exception>
	/// <exception cref="T:System.InvalidOperationException">The  is ing.</exception>
	/// <PermissionSet>    <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />    <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />    <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />    <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />    <IPermission class="System.Net.SocketPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />  </PermissionSet>
	/// <param name="source">The source.</param>
	// Token: 0x0600002D RID: 45 RVA: 0x00002E5D File Offset: 0x0000105D
	public static Task ConnectAsync(this TcpClient source, string hostname, int port)
	{
		return Task.Factory.FromAsync<string, int>(new Func<string, int, AsyncCallback, object, IAsyncResult>(source.BeginConnect), new Action<IAsyncResult>(source.EndConnect), hostname, port, null);
	}

	/// <summary>Starts an asynchronous request for a remote host connection. The host is specified by an  and a port number.</summary>
	/// <returns>Task that represents the asynchronous connection.</returns>
	/// <param name="address">The  of the remote host.</param>
	/// <param name="port">The port number of the remote host.</param>
	/// <exception cref="T:System.ArgumentNullException"> is null. </exception>
	/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket. See the Remarks section for more information. </exception>
	/// <exception cref="T:System.ObjectDisposedException">The  has been closed. </exception>
	/// <exception cref="T:System.NotSupportedException">The  is not in the socket family.</exception>
	/// <exception cref="T:System.ArgumentOutOfRangeException">The port number is not valid.</exception>
	/// <exception cref="T:System.ArgumentException">The length of  is zero.</exception>
	/// <exception cref="T:System.InvalidOperationException">The  is ing.</exception>
	/// <PermissionSet>    <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />    <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />    <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />    <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />    <IPermission class="System.Net.SocketPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />  </PermissionSet>
	/// <param name="source">The source.</param>
	// Token: 0x0600002E RID: 46 RVA: 0x00002E84 File Offset: 0x00001084
	public static Task ConnectAsync(this TcpClient source, IPAddress address, int port)
	{
		return Task.Factory.FromAsync<IPAddress, int>(new Func<IPAddress, int, AsyncCallback, object, IAsyncResult>(source.BeginConnect), new Action<IAsyncResult>(source.EndConnect), address, port, null);
	}

	/// <summary>Starts an asynchronous request for a remote host connection. The host is specified by an  array and a port number.</summary>
	/// <returns>Task that represents the asynchronous connections.</returns>
	/// <param name="ipAddresses">At least one , designating the remote host.</param>
	/// <param name="port">The port number of the remote host.</param>
	/// <exception cref="T:System.ArgumentNullException"> is null. </exception>
	/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket. See the Remarks section for more information. </exception>
	/// <exception cref="T:System.ObjectDisposedException">The  has been closed. </exception>
	/// <exception cref="T:System.NotSupportedException">This method is valid for sockets that use  or .</exception>
	/// <exception cref="T:System.ArgumentOutOfRangeException">The port number is not valid.</exception>
	/// <exception cref="T:System.ArgumentException">The length of  is zero.</exception>
	/// <exception cref="T:System.InvalidOperationException">The  is ing.</exception>
	/// <PermissionSet>    <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />    <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />    <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />    <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />    <IPermission class="System.Net.SocketPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />  </PermissionSet>
	/// <param name="source">The source.</param>
	// Token: 0x0600002F RID: 47 RVA: 0x00002EAB File Offset: 0x000010AB
	public static Task ConnectAsync(this TcpClient source, IPAddress[] ipAddresses, int port)
	{
		return Task.Factory.FromAsync<IPAddress[], int>(new Func<IPAddress[], int, AsyncCallback, object, IAsyncResult>(source.BeginConnect), new Action<IAsyncResult>(source.EndConnect), ipAddresses, port, null);
	}

	/// <summary>Starts an asynchronous operation to accept an incoming connection attempt.</summary>
	/// <returns>Task that represents the asynchronous creation of the <see cref="T:System.Net.Sockets.Socket" />.</returns>
	/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred while attempting to access the socket. See the Remarks section for more information. </exception>
	/// <exception cref="T:System.ObjectDisposedException">The  has been closed. </exception>
	/// <PermissionSet>    <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />    <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />    <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />    <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />  </PermissionSet>
	/// <param name="source">The source.</param>
	// Token: 0x06000030 RID: 48 RVA: 0x00002ED2 File Offset: 0x000010D2
	public static Task<Socket> AcceptSocketAsync(this TcpListener source)
	{
		return Task<Socket>.Factory.FromAsync(new Func<AsyncCallback, object, IAsyncResult>(source.BeginAcceptSocket), new Func<IAsyncResult, Socket>(source.EndAcceptSocket), null);
	}

	/// <summary>Starts an asynchronous operation to accept an incoming connection attempt.</summary>
	/// <returns>Task that represents the asynchronous creation of the <see cref="T:System.Net.Sockets.TcpClient" />.</returns>
	/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred while attempting to access the socket. See the Remarks section for more information. </exception>
	/// <exception cref="T:System.ObjectDisposedException">The  has been closed. </exception>
	/// <PermissionSet>    <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />    <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />    <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />    <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />  </PermissionSet>
	/// <param name="source">The source.</param>
	// Token: 0x06000031 RID: 49 RVA: 0x00002EF7 File Offset: 0x000010F7
	public static Task<TcpClient> AcceptTcpClientAsync(this TcpListener source)
	{
		return Task<TcpClient>.Factory.FromAsync(new Func<AsyncCallback, object, IAsyncResult>(source.BeginAcceptTcpClient), new Func<IAsyncResult, TcpClient>(source.EndAcceptTcpClient), null);
	}

	/// <summary>Sends a datagram to a destination asynchronously. The destination is specified by a .</summary>
	/// <returns>Task object that represents the asynchronous send.</returns>
	/// <param name="datagram">A  array that contains the data to be sent.</param>
	/// <param name="bytes">The number of bytes to send.</param>
	/// <param name="endPoint">The  that represents the destination for the data.</param>
	/// <param name="source">The source.</param>
	// Token: 0x06000032 RID: 50 RVA: 0x00002F1C File Offset: 0x0000111C
	public static Task<int> SendAsync(this UdpClient source, byte[] datagram, int bytes, IPEndPoint endPoint)
	{
		return Task<int>.Factory.FromAsync<byte[], int, IPEndPoint>(new Func<byte[], int, IPEndPoint, AsyncCallback, object, IAsyncResult>(source.BeginSend), new Func<IAsyncResult, int>(source.EndSend), datagram, bytes, endPoint, null);
	}

	/// <summary>Sends a datagram to a remote host asynchronously. The destination was specified previously by a call to .</summary>
	/// <returns>Task object that represents the asynchronous send.</returns>
	/// <param name="datagram">A  array that contains the data to be sent.</param>
	/// <param name="bytes">The number of bytes to send.</param>
	/// <param name="source">The source.</param>
	// Token: 0x06000033 RID: 51 RVA: 0x00002F44 File Offset: 0x00001144
	public static Task<int> SendAsync(this UdpClient source, byte[] datagram, int bytes)
	{
		return Task<int>.Factory.FromAsync<byte[], int>(new Func<byte[], int, AsyncCallback, object, IAsyncResult>(source.BeginSend), new Func<IAsyncResult, int>(source.EndSend), datagram, bytes, null);
	}

	/// <summary>Sends a datagram to a remote host asynchronously. The destination was specified previously by a call to .</summary>
	/// <returns>Task object that represents the asynchronous send.</returns>
	/// <param name="datagram">A  array that contains the data to be sent.</param>
	/// <param name="bytes">The number of bytes to send.</param>
	/// <param name="hostname">The host name.</param>
	/// <param name="port">The host name.</param>
	/// <param name="source">The source.</param>
	// Token: 0x06000034 RID: 52 RVA: 0x00002F9C File Offset: 0x0000119C
	public static Task<int> SendAsync(this UdpClient source, byte[] datagram, int bytes, string hostname, int port)
	{
		return Task<int>.Factory.FromAsync((AsyncCallback callback, object state) => source.BeginSend(datagram, bytes, hostname, port, callback, state), new Func<IAsyncResult, int>(source.EndSend), null);
	}

	/// <summary>Starts an asynchronous request to retrieve the stable unicast IP address table on the local computer.</summary>
	/// <returns>Task that represents the asynchronous request.</returns>
	/// <exception cref="T:System.NotImplementedException">This method is not implemented on the platform. This method uses the native NotifyStableUnicastIpAddressTable function that is supported on Windows Vista and later. </exception>
	/// <exception cref="T:System.ComponentModel.Win32Exception">The call to the native NotifyStableUnicastIpAddressTable function failed.</exception>
	/// <param name="source">The source.</param>
	// Token: 0x06000035 RID: 53 RVA: 0x00002FFB File Offset: 0x000011FB
	public static Task<UnicastIPAddressInformationCollection> GetUnicastAddressesAsync(this IPGlobalProperties source)
	{
		return Task<UnicastIPAddressInformationCollection>.Factory.FromAsync(new Func<AsyncCallback, object, IAsyncResult>(source.BeginGetUnicastAddresses), new Func<IAsyncResult, UnicastIPAddressInformationCollection>(source.EndGetUnicastAddresses), null);
	}

	/// <summary>Opens the connection asynchronously.</summary>
	/// <param name="source">The source.</param>
	/// <returns>Task that represents the asynchronous request.</returns>
	// Token: 0x06000036 RID: 54 RVA: 0x00003022 File Offset: 0x00001222
	public static Task OpenAsync(this SqlConnection source)
	{
		return source.OpenAsync(CancellationToken.None);
	}

	/// <summary>Opens the connection asynchronously.</summary>
	/// <param name="source">The source.</param>
	/// <param name="cancellationToken">The cancellation token.</param>
	///             <returns>Task that represents the asynchronous request.</returns>
	// Token: 0x06000037 RID: 55 RVA: 0x00003044 File Offset: 0x00001244
	public static Task OpenAsync(this SqlConnection source, CancellationToken cancellationToken)
	{
		return Task.Factory.StartNew(delegate
		{
			source.Open();
		}, cancellationToken, TaskCreationOptions.None, TaskScheduler.Default);
	}

	/// <summary>Initiates the asynchronous execution of the Transact-SQL statement or stored procedure that is described by this , given a callback procedure and state information.</summary>
	/// <returns>Task that can be used to poll or wait for results, or both; this value is also needed when invoking <see cref="M:System.Data.SqlClient.SqlCommand.EndExecuteNonQuery(System.IAsyncResult)" />, which returns the number of affected rows.</returns>
	/// <exception cref="T:System.Data.SqlClient.SqlException">Any error that occurred while executing the command text.</exception>
	/// <exception cref="T:System.InvalidOperationException">The name/value pair "Asynchronous Processing=true" was not included within the connection string defining the connection for this .</exception>
	/// <filterpriority>2</filterpriority>
	/// <param name="source">The source.</param>
	// Token: 0x06000038 RID: 56 RVA: 0x0000307B File Offset: 0x0000127B
	public static Task<int> ExecuteNonQueryAsync(this SqlCommand source)
	{
		return source.ExecuteNonQueryAsync(CancellationToken.None);
	}

	/// <summary>Initiates the asynchronous execution of the Transact-SQL statement or stored procedure that is described by this , given a callback procedure and state information.</summary>
	/// <returns>Task that can be used to poll or wait for results, or both; this value is also needed when invoking <see cref="M:System.Data.SqlClient.SqlCommand.EndExecuteNonQuery(System.IAsyncResult)" />, which returns the number of affected rows.</returns>
	/// <exception cref="T:System.Data.SqlClient.SqlException">Any error that occurred while executing the command text.</exception>
	/// <exception cref="T:System.InvalidOperationException">The name/value pair "Asynchronous Processing=true" was not included within the connection string defining the connection for this .</exception>
	/// <filterpriority>2</filterpriority>
	/// <param name="cancellationToken">The cancellation token.</param>
	/// <param name="source">The source.</param>
	// Token: 0x06000039 RID: 57 RVA: 0x00003088 File Offset: 0x00001288
	public static Task<int> ExecuteNonQueryAsync(this SqlCommand source, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return TaskServices.FromCancellation<int>(cancellationToken);
		}
		return Task<int>.Factory.FromAsync(new Func<AsyncCallback, object, IAsyncResult>(source.BeginExecuteNonQuery), new Func<IAsyncResult, int>(source.EndExecuteNonQuery), null);
	}

	/// <summary>Initiates the asynchronous execution of the Transact-SQL statement or stored procedure that is described by this  and returns results as an <see cref="T:System.Xml.XmlReader" /> object, using a callback procedure.</summary>
	/// <returns>Task that can be used to poll, wait for results, or both; this value is also needed when the <see cref="M:System.Data.SqlClient.SqlCommand.EndExecuteXmlReader(System.IAsyncResult)" /> is called, which returns the results of the command as XML.</returns>
	/// <exception cref="T:System.Data.SqlClient.SqlException">Any error that occurred while executing the command text.</exception>
	/// <exception cref="T:System.InvalidOperationException">The name/value pair "Asynchronous Processing=true" was not included within the connection string defining the connection for this .</exception>
	/// <filterpriority>2</filterpriority>
	/// <param name="source">The source.</param>
	// Token: 0x0600003A RID: 58 RVA: 0x000030BD File Offset: 0x000012BD
	public static Task<XmlReader> ExecuteXmlReaderAsync(this SqlCommand source)
	{
		return source.ExecuteXmlReaderAsync(CancellationToken.None);
	}

	/// <summary>Initiates the asynchronous execution of the Transact-SQL statement or stored procedure that is described by this  and returns results as an <see cref="T:System.Xml.XmlReader" /> object, using a callback procedure.</summary>
	/// <returns>Task that can be used to poll, wait for results, or both; this value is also needed when the <see cref="M:System.Data.SqlClient.SqlCommand.EndExecuteXmlReader(System.IAsyncResult)" /> is called, which returns the results of the command as XML.</returns>
	/// <exception cref="T:System.Data.SqlClient.SqlException">Any error that occurred while executing the command text.</exception>
	/// <exception cref="T:System.InvalidOperationException">The name/value pair "Asynchronous Processing=true" was not included within the connection string defining the connection for this .</exception>
	/// <filterpriority>2</filterpriority>
	/// <param name="cancellationToken">The cancellation token.</param>
	/// <param name="source">The source.</param>
	// Token: 0x0600003B RID: 59 RVA: 0x000030CA File Offset: 0x000012CA
	public static Task<XmlReader> ExecuteXmlReaderAsync(this SqlCommand source, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return TaskServices.FromCancellation<XmlReader>(cancellationToken);
		}
		return Task<XmlReader>.Factory.FromAsync(new Func<AsyncCallback, object, IAsyncResult>(source.BeginExecuteXmlReader), new Func<IAsyncResult, XmlReader>(source.EndExecuteXmlReader), null);
	}

	/// <summary>Initiates the asynchronous execution of the Transact-SQL statement or stored procedure that is described by this  and retrieves one or more result sets from the server, given a callback procedure and state information.</summary>
	/// <returns>Task that can be used to poll, wait for results, or both; this value is also needed when invoking <see cref="M:System.Data.SqlClient.SqlCommand.EndExecuteReader(System.IAsyncResult)" />, which returns a <see cref="T:System.Data.SqlClient.SqlDataReader" /> instance which can be used to retrieve the returned rows.</returns>
	/// <exception cref="T:System.Data.SqlClient.SqlException">Any error that occurred while executing the command text.</exception>
	/// <exception cref="T:System.InvalidOperationException">The name/value pair "Asynchronous Processing=true" was not included within the connection string defining the connection for this .</exception>
	/// <filterpriority>2</filterpriority>
	/// <param name="source">The source.</param>
	// Token: 0x0600003C RID: 60 RVA: 0x000030FF File Offset: 0x000012FF
	public static Task<SqlDataReader> ExecuteReaderAsync(this SqlCommand source)
	{
		return source.ExecuteReaderAsync(CancellationToken.None);
	}

	/// <summary>Initiates the asynchronous execution of the Transact-SQL statement or stored procedure that is described by this  and retrieves one or more result sets from the server, given a callback procedure and state information.</summary>
	/// <returns>Task that can be used to poll, wait for results, or both; this value is also needed when invoking <see cref="M:System.Data.SqlClient.SqlCommand.EndExecuteReader(System.IAsyncResult)" />, which returns a <see cref="T:System.Data.SqlClient.SqlDataReader" /> instance which can be used to retrieve the returned rows.</returns>
	/// <exception cref="T:System.Data.SqlClient.SqlException">Any error that occurred while executing the command text.</exception>
	/// <exception cref="T:System.InvalidOperationException">The name/value pair "Asynchronous Processing=true" was not included within the connection string defining the connection for this .</exception>
	/// <filterpriority>2</filterpriority>
	/// <param name="cancellationToken">The cancellation token.</param>
	/// <param name="source">The source.</param>
	// Token: 0x0600003D RID: 61 RVA: 0x0000310C File Offset: 0x0000130C
	public static Task<SqlDataReader> ExecuteReaderAsync(this SqlCommand source, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return TaskServices.FromCancellation<SqlDataReader>(cancellationToken);
		}
		return Task<SqlDataReader>.Factory.FromAsync(new Func<AsyncCallback, object, IAsyncResult>(source.BeginExecuteReader), new Func<IAsyncResult, SqlDataReader>(source.EndExecuteReader), null);
	}

	/// <summary>Starts an asynchronous method call that returns a .</summary>
	/// <returns>The metadata.</returns>
	/// <param name="source">The source.</param>
	// Token: 0x0600003E RID: 62 RVA: 0x00003141 File Offset: 0x00001341
	public static Task<MetadataSet> GetMetadataAsync(this MetadataExchangeClient source)
	{
		return Task<MetadataSet>.Factory.FromAsync(new Func<AsyncCallback, object, IAsyncResult>(source.BeginGetMetadata), new Func<IAsyncResult, MetadataSet>(source.EndGetMetadata), null);
	}

	/// <summary>Starts an asynchronous method call that returns a  using the specified address, callback, asynchronous state, and download mechanism.</summary>
	/// <returns>The metadata obtained from the specified .</returns>
	/// <param name="address">The address of the metadata.</param>
	/// <param name="mode">The  value to use when downloading the metadata.</param>
	/// <param name="source">The source.</param>
	// Token: 0x0600003F RID: 63 RVA: 0x00003166 File Offset: 0x00001366
	public static Task<MetadataSet> GetMetadataAsync(this MetadataExchangeClient source, Uri address, MetadataExchangeClientMode mode)
	{
		return Task<MetadataSet>.Factory.FromAsync<Uri, MetadataExchangeClientMode>(new Func<Uri, MetadataExchangeClientMode, AsyncCallback, object, IAsyncResult>(source.BeginGetMetadata), new Func<IAsyncResult, MetadataSet>(source.EndGetMetadata), address, mode, null);
	}

	/// <summary>Starts an asynchronous method call that returns a  using the specified address, callback, and asynchronous state.</summary>
	/// <returns>The metadata obtained from the specified .</returns>
	/// <param name="address">The address of the metadata.</param>
	/// <param name="source">The source.</param>
	// Token: 0x06000040 RID: 64 RVA: 0x0000318D File Offset: 0x0000138D
	public static Task<MetadataSet> GetMetadataAsync(this MetadataExchangeClient source, EndpointAddress address)
	{
		return Task<MetadataSet>.Factory.FromAsync<EndpointAddress>(new Func<EndpointAddress, AsyncCallback, object, IAsyncResult>(source.BeginGetMetadata), new Func<IAsyncResult, MetadataSet>(source.EndGetMetadata), address, null);
	}

	/// <summary>
	/// Begins an asynchronous find operation with the specified criteria.
	/// </summary>
	/// <param name="discoveryClient">The discovery client.</param>
	/// <param name="criteria">The criteria for finding services.</param>
	/// <returns>A Task that represents the asynchronous operation.</returns>
	// Token: 0x06000041 RID: 65 RVA: 0x0000323C File Offset: 0x0000143C
	public static Task<FindResponse> FindTaskAsync(this DiscoveryClient discoveryClient, FindCriteria criteria)
	{
		if (discoveryClient == null)
		{
			throw new ArgumentNullException("discoveryClient");
		}
		TaskCompletionSource<FindResponse> tcs = new TaskCompletionSource<FindResponse>(discoveryClient);
		EventHandler<FindCompletedEventArgs> completedHandler = null;
		completedHandler = delegate(object sender, FindCompletedEventArgs e)
		{
			TaskServices.HandleEapCompletion<FindResponse>(tcs, true, e, () => e.Result, delegate
			{
				discoveryClient.FindCompleted -= completedHandler;
			});
		};
		discoveryClient.FindCompleted += completedHandler;
		try
		{
			discoveryClient.FindAsync(criteria, tcs);
		}
		catch
		{
			discoveryClient.FindCompleted -= completedHandler;
			throw;
		}
		return tcs.Task;
	}

	/// <summary>
	/// Begins an asynchronous resolve operation with the specified criteria.
	/// </summary>
	/// <param name="discoveryClient">The discovery client.</param>
	/// <param name="criteria">The criteria for matching a service endpoint.</param>
	/// <returns>A Task that represents the asynchronous operation.</returns>
	// Token: 0x06000042 RID: 66 RVA: 0x00003370 File Offset: 0x00001570
	public static Task<ResolveResponse> ResolveTaskAsync(this DiscoveryClient discoveryClient, ResolveCriteria criteria)
	{
		if (discoveryClient == null)
		{
			throw new ArgumentNullException("discoveryClient");
		}
		TaskCompletionSource<ResolveResponse> tcs = new TaskCompletionSource<ResolveResponse>(discoveryClient);
		EventHandler<ResolveCompletedEventArgs> completedHandler = null;
		completedHandler = delegate(object sender, ResolveCompletedEventArgs e)
		{
			TaskServices.HandleEapCompletion<ResolveResponse>(tcs, true, e, () => e.Result, delegate
			{
				discoveryClient.ResolveCompleted -= completedHandler;
			});
		};
		discoveryClient.ResolveCompleted += completedHandler;
		try
		{
			discoveryClient.ResolveAsync(criteria, tcs);
		}
		catch
		{
			discoveryClient.ResolveCompleted -= completedHandler;
			throw;
		}
		return tcs.Task;
	}

	/// <summary>
	/// Asynchronously attempts to send an Internet Control Message Protocol (ICMP) echo message.
	/// </summary>
	/// <param name="ping">The Ping.</param>
	/// <param name="address">An IPAddress that identifies the computer that is the destination for the ICMP echo message.</param>
	/// <returns>A task that represents the asynchronous operation.</returns>
	// Token: 0x06000043 RID: 67 RVA: 0x00003438 File Offset: 0x00001638
	public static Task<PingReply> SendTaskAsync(this Ping ping, IPAddress address)
	{
		return AsyncPlatformExtensions.SendTaskAsyncCore(ping, address, delegate(TaskCompletionSource<PingReply> tcs)
		{
			ping.SendAsync(address, tcs);
		});
	}

	/// <summary>
	/// Asynchronously attempts to send an Internet Control Message Protocol (ICMP) echo message.
	/// </summary>
	/// <param name="ping">The Ping.</param>
	/// <param name="hostNameOrAddress">
	/// A String that identifies the computer that is the destination for the ICMP echo message. 
	/// The value specified for this parameter can be a host name or a string representation of an IP address.
	/// </param>
	/// <returns>A task that represents the asynchronous operation.</returns>
	// Token: 0x06000044 RID: 68 RVA: 0x00003494 File Offset: 0x00001694
	public static Task<PingReply> SendTaskAsync(this Ping ping, string hostNameOrAddress)
	{
		return AsyncPlatformExtensions.SendTaskAsyncCore(ping, hostNameOrAddress, delegate(TaskCompletionSource<PingReply> tcs)
		{
			ping.SendAsync(hostNameOrAddress, tcs);
		});
	}

	/// <summary>
	/// Asynchronously attempts to send an Internet Control Message Protocol (ICMP) echo message.
	/// </summary>
	/// <param name="ping">The Ping.</param>
	/// <param name="address">An IPAddress that identifies the computer that is the destination for the ICMP echo message.</param>
	/// <param name="timeout">
	/// An Int32 value that specifies the maximum number of milliseconds (after sending the echo message) 
	/// to wait for the ICMP echo reply message.
	/// </param>
	/// <returns>A task that represents the asynchronous operation.</returns>
	// Token: 0x06000045 RID: 69 RVA: 0x000034F4 File Offset: 0x000016F4
	public static Task<PingReply> SendTaskAsync(this Ping ping, IPAddress address, int timeout)
	{
		return AsyncPlatformExtensions.SendTaskAsyncCore(ping, address, delegate(TaskCompletionSource<PingReply> tcs)
		{
			ping.SendAsync(address, timeout, tcs);
		});
	}

	/// <summary>
	/// Asynchronously attempts to send an Internet Control Message Protocol (ICMP) echo message.
	/// </summary>
	/// <param name="ping">The Ping.</param>
	/// <param name="hostNameOrAddress">
	/// A String that identifies the computer that is the destination for the ICMP echo message. 
	/// The value specified for this parameter can be a host name or a string representation of an IP address.
	/// </param>
	/// <param name="timeout">
	/// An Int32 value that specifies the maximum number of milliseconds (after sending the echo message) 
	/// to wait for the ICMP echo reply message.
	/// </param>
	/// <returns>A task that represents the asynchronous operation.</returns>
	// Token: 0x06000046 RID: 70 RVA: 0x0000355C File Offset: 0x0000175C
	public static Task<PingReply> SendTaskAsync(this Ping ping, string hostNameOrAddress, int timeout)
	{
		return AsyncPlatformExtensions.SendTaskAsyncCore(ping, hostNameOrAddress, delegate(TaskCompletionSource<PingReply> tcs)
		{
			ping.SendAsync(hostNameOrAddress, timeout, tcs);
		});
	}

	/// <summary>
	/// Asynchronously attempts to send an Internet Control Message Protocol (ICMP) echo message.
	/// </summary>
	/// <param name="ping">The Ping.</param>
	/// <param name="address">An IPAddress that identifies the computer that is the destination for the ICMP echo message.</param>
	/// <param name="timeout">
	/// An Int32 value that specifies the maximum number of milliseconds (after sending the echo message) 
	/// to wait for the ICMP echo reply message.
	/// </param>
	/// <param name="buffer">
	/// A Byte array that contains data to be sent with the ICMP echo message and returned 
	/// in the ICMP echo reply message. The array cannot contain more than 65,500 bytes.
	/// </param>
	/// <returns>A task that represents the asynchronous operation.</returns>
	// Token: 0x06000047 RID: 71 RVA: 0x000035CC File Offset: 0x000017CC
	public static Task<PingReply> SendTaskAsync(this Ping ping, IPAddress address, int timeout, byte[] buffer)
	{
		return AsyncPlatformExtensions.SendTaskAsyncCore(ping, address, delegate(TaskCompletionSource<PingReply> tcs)
		{
			ping.SendAsync(address, timeout, buffer, tcs);
		});
	}

	/// <summary>
	/// Asynchronously attempts to send an Internet Control Message Protocol (ICMP) echo message.
	/// </summary>
	/// <param name="ping">The Ping.</param>
	/// <param name="hostNameOrAddress">
	/// A String that identifies the computer that is the destination for the ICMP echo message. 
	/// The value specified for this parameter can be a host name or a string representation of an IP address.
	/// </param>
	/// <param name="timeout">
	/// An Int32 value that specifies the maximum number of milliseconds (after sending the echo message) 
	/// to wait for the ICMP echo reply message.
	/// </param>
	/// <param name="buffer">
	/// A Byte array that contains data to be sent with the ICMP echo message and returned 
	/// in the ICMP echo reply message. The array cannot contain more than 65,500 bytes.
	/// </param>
	/// <returns>A task that represents the asynchronous operation.</returns>
	// Token: 0x06000048 RID: 72 RVA: 0x00003640 File Offset: 0x00001840
	public static Task<PingReply> SendTaskAsync(this Ping ping, string hostNameOrAddress, int timeout, byte[] buffer)
	{
		return AsyncPlatformExtensions.SendTaskAsyncCore(ping, hostNameOrAddress, delegate(TaskCompletionSource<PingReply> tcs)
		{
			ping.SendAsync(hostNameOrAddress, timeout, buffer, tcs);
		});
	}

	/// <summary>
	/// Asynchronously attempts to send an Internet Control Message Protocol (ICMP) echo message.
	/// </summary>
	/// <param name="ping">The Ping.</param>
	/// <param name="address">An IPAddress that identifies the computer that is the destination for the ICMP echo message.</param>
	/// <param name="timeout">
	/// An Int32 value that specifies the maximum number of milliseconds (after sending the echo message) 
	/// to wait for the ICMP echo reply message.
	/// </param>
	/// <param name="buffer">
	/// A Byte array that contains data to be sent with the ICMP echo message and returned 
	/// in the ICMP echo reply message. The array cannot contain more than 65,500 bytes.
	/// </param>
	/// <param name="options">A PingOptions object used to control fragmentation and Time-to-Live values for the ICMP echo message packet.</param>
	/// <returns>A task that represents the asynchronous operation.</returns>
	// Token: 0x06000049 RID: 73 RVA: 0x000036BC File Offset: 0x000018BC
	public static Task<PingReply> SendTaskAsync(this Ping ping, IPAddress address, int timeout, byte[] buffer, PingOptions options)
	{
		return AsyncPlatformExtensions.SendTaskAsyncCore(ping, address, delegate(TaskCompletionSource<PingReply> tcs)
		{
			ping.SendAsync(address, timeout, buffer, options, tcs);
		});
	}

	/// <summary>
	/// Asynchronously attempts to send an Internet Control Message Protocol (ICMP) echo message.
	/// </summary>
	/// <param name="ping">The Ping.</param>
	/// <param name="hostNameOrAddress">
	/// A String that identifies the computer that is the destination for the ICMP echo message. 
	/// The value specified for this parameter can be a host name or a string representation of an IP address.
	/// </param>
	/// <param name="timeout">
	/// An Int32 value that specifies the maximum number of milliseconds (after sending the echo message) 
	/// to wait for the ICMP echo reply message.
	/// </param>
	/// <param name="buffer">
	/// A Byte array that contains data to be sent with the ICMP echo message and returned 
	/// in the ICMP echo reply message. The array cannot contain more than 65,500 bytes.
	/// </param>
	/// <param name="options">A PingOptions object used to control fragmentation and Time-to-Live values for the ICMP echo message packet.</param>
	/// <returns>A task that represents the asynchronous operation.</returns>
	// Token: 0x0600004A RID: 74 RVA: 0x00003740 File Offset: 0x00001940
	public static Task<PingReply> SendTaskAsync(this Ping ping, string hostNameOrAddress, int timeout, byte[] buffer, PingOptions options)
	{
		return AsyncPlatformExtensions.SendTaskAsyncCore(ping, hostNameOrAddress, delegate(TaskCompletionSource<PingReply> tcs)
		{
			ping.SendAsync(hostNameOrAddress, timeout, buffer, options, tcs);
		});
	}

	/// <summary>The core implementation of SendTaskAsync.</summary>
	/// <param name="ping">The Ping.</param>
	/// <param name="userToken">A user-defined object stored in the resulting Task.</param>
	/// <param name="sendAsync">
	/// A delegate that initiates the asynchronous send.
	/// The provided TaskCompletionSource must be passed as the user-supplied state to the actual Ping.SendAsync method.
	/// </param>
	/// <returns></returns>
	// Token: 0x0600004B RID: 75 RVA: 0x0000381C File Offset: 0x00001A1C
	private static Task<PingReply> SendTaskAsyncCore(Ping ping, object userToken, Action<TaskCompletionSource<PingReply>> sendAsync)
	{
		if (ping == null)
		{
			throw new ArgumentNullException("ping");
		}
		TaskCompletionSource<PingReply> tcs = new TaskCompletionSource<PingReply>(userToken);
		PingCompletedEventHandler handler = null;
		handler = delegate(object sender, PingCompletedEventArgs e)
		{
			TaskServices.HandleEapCompletion<PingReply>(tcs, true, e, () => e.Reply, delegate
			{
				ping.PingCompleted -= handler;
			});
		};
		ping.PingCompleted += handler;
		try
		{
			sendAsync(tcs);
		}
		catch
		{
			ping.PingCompleted -= handler;
			throw;
		}
		return tcs.Task;
	}

	/// <summary>Sends an e-mail message asynchronously.</summary>
	/// <param name="smtpClient">The client.</param>
	/// <param name="from">A String that contains the address information of the message sender.</param>
	/// <param name="recipients">A String that contains the address that the message is sent to.</param>
	/// <param name="subject">A String that contains the subject line for the message.</param>
	/// <param name="body">A String that contains the message body.</param>
	/// <returns>A Task that represents the asynchronous send.</returns>
	// Token: 0x0600004C RID: 76 RVA: 0x000038BC File Offset: 0x00001ABC
	public static Task SendTaskAsync(this SmtpClient smtpClient, string from, string recipients, string subject, string body)
	{
		MailMessage mailMessage = new MailMessage(from, recipients, subject, body);
		return smtpClient.SendTaskAsync(mailMessage);
	}

	/// <summary>Sends an e-mail message asynchronously.</summary>
	/// <param name="smtpClient">The client.</param>
	/// <param name="message">A MailMessage that contains the message to send.</param>
	/// <returns>A Task that represents the asynchronous send.</returns>
	// Token: 0x0600004D RID: 77 RVA: 0x000038F8 File Offset: 0x00001AF8
	public static Task SendTaskAsync(this SmtpClient smtpClient, MailMessage message)
	{
		return AsyncPlatformExtensions.SendTaskAsyncCore(smtpClient, message, delegate(TaskCompletionSource<object> tcs)
		{
			smtpClient.SendAsync(message, tcs);
		});
	}

	/// <summary>The core implementation of SendTaskAsync.</summary>
	/// <param name="smtpClient">The client.</param>
	/// <param name="userToken">The user-supplied state.</param>
	/// <param name="sendAsync">
	/// A delegate that initiates the asynchronous send.
	/// The provided TaskCompletionSource must be passed as the user-supplied state to the actual SmtpClient.SendAsync method.
	/// </param>
	/// <returns></returns>
	// Token: 0x0600004E RID: 78 RVA: 0x0000398C File Offset: 0x00001B8C
	private static Task SendTaskAsyncCore(SmtpClient smtpClient, object userToken, Action<TaskCompletionSource<object>> sendAsync)
	{
		if (smtpClient == null)
		{
			throw new ArgumentNullException("smtpClient");
		}
		TaskCompletionSource<object> tcs = new TaskCompletionSource<object>(userToken);
		SendCompletedEventHandler handler = null;
		handler = delegate(object sender, AsyncCompletedEventArgs e)
		{
			TaskServices.HandleEapCompletion<object>(tcs, true, e, () => null, delegate
			{
				smtpClient.SendCompleted -= handler;
			});
		};
		smtpClient.SendCompleted += handler;
		try
		{
			sendAsync(tcs);
		}
		catch
		{
			smtpClient.SendCompleted -= handler;
			throw;
		}
		return tcs.Task;
	}
}
