using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2.Requests;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Logging;

namespace Google.Apis.Auth.OAuth2
{
	/// <summary>OAuth 2.0 verification code receiver that reads the authorization code from the user input.</summary>
	// Token: 0x02000008 RID: 8
	public class PromptCodeReceiver : ICodeReceiver
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00002A14 File Offset: 0x00000C14
		public string RedirectUri
		{
			get
			{
				return "urn:ietf:wg:oauth:2.0:oob";
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002A1C File Offset: 0x00000C1C
		public Task<AuthorizationCodeResponseUrl> ReceiveCodeAsync(AuthorizationCodeRequestUrl url, CancellationToken taskCancellationToken)
		{
			string text = url.Build().ToString();
			PromptCodeReceiver.Logger.Debug("Open a browser with \"{0}\" URL", new object[] { text });
			Process.Start(text);
			string text2 = string.Empty;
			while (string.IsNullOrEmpty(text2))
			{
				Console.WriteLine("Please enter code: ");
				text2 = Console.ReadLine();
			}
			PromptCodeReceiver.Logger.Debug("Code is: \"{0}\"", new object[] { text2 });
			return Task.FromResult<AuthorizationCodeResponseUrl>(new AuthorizationCodeResponseUrl
			{
				Code = text2
			});
		}

		// Token: 0x04000014 RID: 20
		private static readonly ILogger Logger = ApplicationContext.Logger.ForType<PromptCodeReceiver>();
	}
}
