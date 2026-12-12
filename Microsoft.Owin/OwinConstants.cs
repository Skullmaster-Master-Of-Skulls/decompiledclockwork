using System;

namespace Microsoft.Owin
{
	// Token: 0x02000019 RID: 25
	internal static class OwinConstants
	{
		// Token: 0x04000020 RID: 32
		public const string RequestScheme = "owin.RequestScheme";

		// Token: 0x04000021 RID: 33
		public const string RequestMethod = "owin.RequestMethod";

		// Token: 0x04000022 RID: 34
		public const string RequestPathBase = "owin.RequestPathBase";

		// Token: 0x04000023 RID: 35
		public const string RequestPath = "owin.RequestPath";

		// Token: 0x04000024 RID: 36
		public const string RequestQueryString = "owin.RequestQueryString";

		// Token: 0x04000025 RID: 37
		public const string RequestProtocol = "owin.RequestProtocol";

		// Token: 0x04000026 RID: 38
		public const string RequestHeaders = "owin.RequestHeaders";

		// Token: 0x04000027 RID: 39
		public const string RequestBody = "owin.RequestBody";

		// Token: 0x04000028 RID: 40
		public const string ResponseStatusCode = "owin.ResponseStatusCode";

		// Token: 0x04000029 RID: 41
		public const string ResponseReasonPhrase = "owin.ResponseReasonPhrase";

		// Token: 0x0400002A RID: 42
		public const string ResponseProtocol = "owin.ResponseProtocol";

		// Token: 0x0400002B RID: 43
		public const string ResponseHeaders = "owin.ResponseHeaders";

		// Token: 0x0400002C RID: 44
		public const string ResponseBody = "owin.ResponseBody";

		// Token: 0x0400002D RID: 45
		public const string CallCancelled = "owin.CallCancelled";

		// Token: 0x0400002E RID: 46
		public const string OwinVersion = "owin.Version";

		// Token: 0x0200001A RID: 26
		internal static class Builder
		{
			// Token: 0x0400002F RID: 47
			public const string AddSignatureConversion = "builder.AddSignatureConversion";

			// Token: 0x04000030 RID: 48
			public const string DefaultApp = "builder.DefaultApp";
		}

		// Token: 0x0200001B RID: 27
		internal static class CommonKeys
		{
			// Token: 0x04000031 RID: 49
			public const string ClientCertificate = "ssl.ClientCertificate";

			// Token: 0x04000032 RID: 50
			public const string RemoteIpAddress = "server.RemoteIpAddress";

			// Token: 0x04000033 RID: 51
			public const string RemotePort = "server.RemotePort";

			// Token: 0x04000034 RID: 52
			public const string LocalIpAddress = "server.LocalIpAddress";

			// Token: 0x04000035 RID: 53
			public const string LocalPort = "server.LocalPort";

			// Token: 0x04000036 RID: 54
			public const string IsLocal = "server.IsLocal";

			// Token: 0x04000037 RID: 55
			public const string TraceOutput = "host.TraceOutput";

			// Token: 0x04000038 RID: 56
			public const string Addresses = "host.Addresses";

			// Token: 0x04000039 RID: 57
			public const string AppName = "host.AppName";

			// Token: 0x0400003A RID: 58
			public const string Capabilities = "server.Capabilities";

			// Token: 0x0400003B RID: 59
			public const string OnSendingHeaders = "server.OnSendingHeaders";

			// Token: 0x0400003C RID: 60
			public const string OnAppDisposing = "host.OnAppDisposing";

			// Token: 0x0400003D RID: 61
			public const string Scheme = "scheme";

			// Token: 0x0400003E RID: 62
			public const string Host = "host";

			// Token: 0x0400003F RID: 63
			public const string Port = "port";

			// Token: 0x04000040 RID: 64
			public const string Path = "path";
		}

		// Token: 0x0200001C RID: 28
		internal static class SendFiles
		{
			// Token: 0x04000041 RID: 65
			public const string Version = "sendfile.Version";

			// Token: 0x04000042 RID: 66
			public const string Support = "sendfile.Support";

			// Token: 0x04000043 RID: 67
			public const string Concurrency = "sendfile.Concurrency";

			// Token: 0x04000044 RID: 68
			public const string SendAsync = "sendfile.SendAsync";
		}

		// Token: 0x0200001D RID: 29
		internal static class OpaqueConstants
		{
			// Token: 0x04000045 RID: 69
			public const string Version = "opaque.Version";

			// Token: 0x04000046 RID: 70
			public const string Upgrade = "opaque.Upgrade";

			// Token: 0x04000047 RID: 71
			public const string Stream = "opaque.Stream";

			// Token: 0x04000048 RID: 72
			public const string CallCancelled = "opaque.CallCancelled";
		}

		// Token: 0x0200001E RID: 30
		internal static class WebSocket
		{
			// Token: 0x04000049 RID: 73
			public const string Version = "websocket.Version";

			// Token: 0x0400004A RID: 74
			public const string Accept = "websocket.Accept";

			// Token: 0x0400004B RID: 75
			public const string SubProtocol = "websocket.SubProtocol";

			// Token: 0x0400004C RID: 76
			public const string SendAsync = "websocket.SendAsync";

			// Token: 0x0400004D RID: 77
			public const string ReceiveAsync = "websocket.ReceiveAsync";

			// Token: 0x0400004E RID: 78
			public const string CloseAsync = "websocket.CloseAsync";

			// Token: 0x0400004F RID: 79
			public const string CallCancelled = "websocket.CallCancelled";

			// Token: 0x04000050 RID: 80
			public const string ClientCloseStatus = "websocket.ClientCloseStatus";

			// Token: 0x04000051 RID: 81
			public const string ClientCloseDescription = "websocket.ClientCloseDescription";
		}

		// Token: 0x0200001F RID: 31
		internal static class Security
		{
			// Token: 0x04000052 RID: 82
			public const string User = "server.User";

			// Token: 0x04000053 RID: 83
			public const string Authenticate = "security.Authenticate";

			// Token: 0x04000054 RID: 84
			public const string SignIn = "security.SignIn";

			// Token: 0x04000055 RID: 85
			public const string SignOut = "security.SignOut";

			// Token: 0x04000056 RID: 86
			public const string SignOutProperties = "security.SignOutProperties";

			// Token: 0x04000057 RID: 87
			public const string Challenge = "security.Challenge";
		}
	}
}
