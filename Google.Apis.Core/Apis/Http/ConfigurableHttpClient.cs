using System;
using System.Net.Http;

namespace Google.Apis.Http
{
	/// <summary>
	/// Configurable HTTP client inherits from <see cref="T:System.Net.Http.HttpClient" /> and contains a reference to 
	/// <see cref="T:Google.Apis.Http.ConfigurableMessageHandler" />.
	/// </summary>
	// Token: 0x02000025 RID: 37
	public class ConfigurableHttpClient : HttpClient
	{
		/// <summary>Gets the configurable message handler.</summary>
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00003AE6 File Offset: 0x00001CE6
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x00003AEE File Offset: 0x00001CEE
		public ConfigurableMessageHandler MessageHandler { get; private set; }

		/// <summary>Constructs a new HTTP client.</summary>
		// Token: 0x060000C8 RID: 200 RVA: 0x00003AF7 File Offset: 0x00001CF7
		public ConfigurableHttpClient(ConfigurableMessageHandler handler)
			: base(handler)
		{
			this.MessageHandler = handler;
			base.DefaultRequestHeaders.ExpectContinue = new bool?(false);
		}
	}
}
