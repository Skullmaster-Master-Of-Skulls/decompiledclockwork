using System;
using System.IO;
using Google.Apis.Json;
using Newtonsoft.Json;

namespace Google.Apis.Auth.OAuth2
{
	/// <summary>
	/// OAuth 2.0 client secrets model as specified in https://cloud.google.com/console/.
	/// </summary>
	// Token: 0x02000011 RID: 17
	public sealed class GoogleClientSecrets
	{
		/// <summary>Gets or sets the details for installed applications.</summary>
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000044 RID: 68 RVA: 0x00002750 File Offset: 0x00000950
		// (set) Token: 0x06000045 RID: 69 RVA: 0x00002758 File Offset: 0x00000958
		[JsonProperty("installed")]
		private ClientSecrets Installed { get; set; }

		/// <summary>Gets or sets the details for web applications.</summary>
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000046 RID: 70 RVA: 0x00002761 File Offset: 0x00000961
		// (set) Token: 0x06000047 RID: 71 RVA: 0x00002769 File Offset: 0x00000969
		[JsonProperty("web")]
		private ClientSecrets Web { get; set; }

		/// <summary>Gets the client secrets which contains the client identifier and client secret. </summary>
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000048 RID: 72 RVA: 0x00002772 File Offset: 0x00000972
		public ClientSecrets Secrets
		{
			get
			{
				if (this.Installed == null && this.Web == null)
				{
					throw new InvalidOperationException("At least one client secrets (Installed or Web) should be set");
				}
				return this.Installed ?? this.Web;
			}
		}

		/// <summary>Loads the Google client secret from the input stream.</summary>
		// Token: 0x06000049 RID: 73 RVA: 0x0000279F File Offset: 0x0000099F
		public static GoogleClientSecrets Load(Stream stream)
		{
			return NewtonsoftJsonSerializer.Instance.Deserialize<GoogleClientSecrets>(stream);
		}
	}
}
