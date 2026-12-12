using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;

namespace Microsoft.Owin.Security.Cookies
{
	// Token: 0x02000011 RID: 17
	internal static class DefaultBehavior
	{
		// Token: 0x0600006F RID: 111 RVA: 0x00003B58 File Offset: 0x00001D58
		private static bool IsAjaxRequest(IOwinRequest request)
		{
			IReadableStringCollection query = request.Query;
			if (query != null && query["X-Requested-With"] == "XMLHttpRequest")
			{
				return true;
			}
			IHeaderDictionary headers = request.Headers;
			return headers != null && headers["X-Requested-With"] == "XMLHttpRequest";
		}

		// Token: 0x04000044 RID: 68
		internal static readonly Action<CookieApplyRedirectContext> ApplyRedirect = delegate(CookieApplyRedirectContext context)
		{
			if (DefaultBehavior.IsAjaxRequest(context.Request))
			{
				DefaultBehavior.RespondedJson respondedJson = new DefaultBehavior.RespondedJson
				{
					Status = context.Response.StatusCode,
					Headers = new DefaultBehavior.RespondedJson.RespondedJsonHeaders
					{
						Location = context.RedirectUri
					}
				};
				context.Response.StatusCode = 200;
				context.Response.Headers.Append("X-Responded-JSON", respondedJson.ToString());
				return;
			}
			context.Response.Redirect(context.RedirectUri);
		};

		// Token: 0x02000012 RID: 18
		[DataContract]
		private class RespondedJson
		{
			// Token: 0x17000025 RID: 37
			// (get) Token: 0x06000072 RID: 114 RVA: 0x00003C59 File Offset: 0x00001E59
			// (set) Token: 0x06000073 RID: 115 RVA: 0x00003C61 File Offset: 0x00001E61
			[DataMember(Name = "status", Order = 1)]
			public int Status { get; set; }

			// Token: 0x17000026 RID: 38
			// (get) Token: 0x06000074 RID: 116 RVA: 0x00003C6A File Offset: 0x00001E6A
			// (set) Token: 0x06000075 RID: 117 RVA: 0x00003C72 File Offset: 0x00001E72
			[DataMember(Name = "headers", Order = 2)]
			public DefaultBehavior.RespondedJson.RespondedJsonHeaders Headers { get; set; }

			// Token: 0x06000076 RID: 118 RVA: 0x00003C7C File Offset: 0x00001E7C
			public override string ToString()
			{
				string text;
				using (MemoryStream memoryStream = new MemoryStream())
				{
					DefaultBehavior.RespondedJson.Serializer.WriteObject(memoryStream, this);
					string @string = Encoding.ASCII.GetString(memoryStream.ToArray());
					text = @string;
				}
				return text;
			}

			// Token: 0x04000046 RID: 70
			public static readonly DataContractJsonSerializer Serializer = new DataContractJsonSerializer(typeof(DefaultBehavior.RespondedJson));

			// Token: 0x02000013 RID: 19
			[DataContract]
			public class RespondedJsonHeaders
			{
				// Token: 0x17000027 RID: 39
				// (get) Token: 0x06000079 RID: 121 RVA: 0x00003CEA File Offset: 0x00001EEA
				// (set) Token: 0x0600007A RID: 122 RVA: 0x00003CF2 File Offset: 0x00001EF2
				[DataMember(Name = "location", Order = 1)]
				public string Location { get; set; }
			}
		}
	}
}
