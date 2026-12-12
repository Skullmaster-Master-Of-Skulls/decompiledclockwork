using System;

namespace Microsoft.Owin
{
	// Token: 0x0200014F RID: 335
	internal static class OwinConstants
	{
		// Token: 0x040002D5 RID: 725
		public const string RequestScheme = "owin.RequestScheme";

		// Token: 0x040002D6 RID: 726
		public const string RequestMethod = "owin.RequestMethod";

		// Token: 0x040002D7 RID: 727
		public const string RequestPathBase = "owin.RequestPathBase";

		// Token: 0x040002D8 RID: 728
		public const string RequestPath = "owin.RequestPath";

		// Token: 0x040002D9 RID: 729
		public const string RequestQueryString = "owin.RequestQueryString";

		// Token: 0x040002DA RID: 730
		public const string RequestProtocol = "owin.RequestProtocol";

		// Token: 0x040002DB RID: 731
		public const string RequestHeaders = "owin.RequestHeaders";

		// Token: 0x040002DC RID: 732
		public const string RequestBody = "owin.RequestBody";

		// Token: 0x040002DD RID: 733
		public const string ResponseStatusCode = "owin.ResponseStatusCode";

		// Token: 0x040002DE RID: 734
		public const string ResponseReasonPhrase = "owin.ResponseReasonPhrase";

		// Token: 0x040002DF RID: 735
		public const string ResponseProtocol = "owin.ResponseProtocol";

		// Token: 0x040002E0 RID: 736
		public const string ResponseHeaders = "owin.ResponseHeaders";

		// Token: 0x040002E1 RID: 737
		public const string ResponseBody = "owin.ResponseBody";

		// Token: 0x040002E2 RID: 738
		public const string CallCancelled = "owin.CallCancelled";

		// Token: 0x040002E3 RID: 739
		public const string OwinVersion = "owin.Version";

		// Token: 0x020001FD RID: 509
		internal static class Builder
		{
			// Token: 0x0400046E RID: 1134
			public const string AddSignatureConversion = "builder.AddSignatureConversion";

			// Token: 0x0400046F RID: 1135
			public const string DefaultApp = "builder.DefaultApp";
		}

		// Token: 0x020001FE RID: 510
		internal static class CommonKeys
		{
			// Token: 0x04000470 RID: 1136
			public const string ClientCertificate = "ssl.ClientCertificate";

			// Token: 0x04000471 RID: 1137
			public const string RemoteIpAddress = "server.RemoteIpAddress";

			// Token: 0x04000472 RID: 1138
			public const string RemotePort = "server.RemotePort";

			// Token: 0x04000473 RID: 1139
			public const string LocalIpAddress = "server.LocalIpAddress";

			// Token: 0x04000474 RID: 1140
			public const string LocalPort = "server.LocalPort";

			// Token: 0x04000475 RID: 1141
			public const string IsLocal = "server.IsLocal";

			// Token: 0x04000476 RID: 1142
			public const string TraceOutput = "host.TraceOutput";

			// Token: 0x04000477 RID: 1143
			public const string Addresses = "host.Addresses";

			// Token: 0x04000478 RID: 1144
			public const string AppName = "host.AppName";

			// Token: 0x04000479 RID: 1145
			public const string Capabilities = "server.Capabilities";

			// Token: 0x0400047A RID: 1146
			public const string OnSendingHeaders = "server.OnSendingHeaders";

			// Token: 0x0400047B RID: 1147
			public const string OnAppDisposing = "host.OnAppDisposing";

			// Token: 0x0400047C RID: 1148
			public const string Scheme = "scheme";

			// Token: 0x0400047D RID: 1149
			public const string Host = "host";

			// Token: 0x0400047E RID: 1150
			public const string Port = "port";

			// Token: 0x0400047F RID: 1151
			public const string Path = "path";
		}

		// Token: 0x020001FF RID: 511
		internal static class SendFiles
		{
			// Token: 0x04000480 RID: 1152
			public const string Version = "sendfile.Version";

			// Token: 0x04000481 RID: 1153
			public const string Support = "sendfile.Support";

			// Token: 0x04000482 RID: 1154
			public const string Concurrency = "sendfile.Concurrency";

			// Token: 0x04000483 RID: 1155
			public const string SendAsync = "sendfile.SendAsync";
		}

		// Token: 0x02000200 RID: 512
		internal static class OpaqueConstants
		{
			// Token: 0x04000484 RID: 1156
			public const string Version = "opaque.Version";

			// Token: 0x04000485 RID: 1157
			public const string Upgrade = "opaque.Upgrade";

			// Token: 0x04000486 RID: 1158
			public const string Stream = "opaque.Stream";

			// Token: 0x04000487 RID: 1159
			public const string CallCancelled = "opaque.CallCancelled";
		}

		// Token: 0x02000201 RID: 513
		internal static class WebSocket
		{
			// Token: 0x04000488 RID: 1160
			public const string Version = "websocket.Version";

			// Token: 0x04000489 RID: 1161
			public const string Accept = "websocket.Accept";

			// Token: 0x0400048A RID: 1162
			public const string SubProtocol = "websocket.SubProtocol";

			// Token: 0x0400048B RID: 1163
			public const string SendAsync = "websocket.SendAsync";

			// Token: 0x0400048C RID: 1164
			public const string ReceiveAsync = "websocket.ReceiveAsync";

			// Token: 0x0400048D RID: 1165
			public const string CloseAsync = "websocket.CloseAsync";

			// Token: 0x0400048E RID: 1166
			public const string CallCancelled = "websocket.CallCancelled";

			// Token: 0x0400048F RID: 1167
			public const string ClientCloseStatus = "websocket.ClientCloseStatus";

			// Token: 0x04000490 RID: 1168
			public const string ClientCloseDescription = "websocket.ClientCloseDescription";
		}

		// Token: 0x02000202 RID: 514
		internal static class Security
		{
			// Token: 0x04000491 RID: 1169
			public const string User = "server.User";

			// Token: 0x04000492 RID: 1170
			public const string Authenticate = "security.Authenticate";

			// Token: 0x04000493 RID: 1171
			public const string SignIn = "security.SignIn";

			// Token: 0x04000494 RID: 1172
			public const string SignOut = "security.SignOut";

			// Token: 0x04000495 RID: 1173
			public const string SignOutProperties = "security.SignOutProperties";

			// Token: 0x04000496 RID: 1174
			public const string Challenge = "security.Challenge";
		}
	}
}
