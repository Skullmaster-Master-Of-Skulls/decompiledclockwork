using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Defines the alias associated with the target user agent for which ASP.NET server controls should render content. This class cannot be inherited.</summary>
	// Token: 0x020006B8 RID: 1720
	public sealed class ClientTarget : ConfigurationElement
	{
		// Token: 0x06005327 RID: 21287 RVA: 0x001245D4 File Offset: 0x001227D4
		static ClientTarget()
		{
			ClientTarget._properties.Add(ClientTarget._propAlias);
			ClientTarget._properties.Add(ClientTarget._propUserAgent);
		}

		// Token: 0x06005328 RID: 21288 RVA: 0x00117A5A File Offset: 0x00115C5A
		internal ClientTarget()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.ClientTarget" /> class.</summary>
		/// <param name="alias">The name used to refer to a specific user agent.</param>
		/// <param name="userAgent">The user agent's identification name.</param>
		// Token: 0x06005329 RID: 21289 RVA: 0x0012464B File Offset: 0x0012284B
		public ClientTarget(string alias, string userAgent)
		{
			base[ClientTarget._propAlias] = alias;
			base[ClientTarget._propUserAgent] = userAgent;
		}

		// Token: 0x170017AA RID: 6058
		// (get) Token: 0x0600532A RID: 21290 RVA: 0x0012466B File Offset: 0x0012286B
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ClientTarget._properties;
			}
		}

		/// <summary>Gets the user agent's alias.</summary>
		/// <returns>The name used to refer to a specific user agent. </returns>
		// Token: 0x170017AB RID: 6059
		// (get) Token: 0x0600532B RID: 21291 RVA: 0x00124672 File Offset: 0x00122872
		[ConfigurationProperty("alias", IsRequired = true, IsKey = true)]
		[StringValidator(MinLength = 1)]
		public string Alias
		{
			get
			{
				return (string)base[ClientTarget._propAlias];
			}
		}

		/// <summary>Gets the user agent's identification name.</summary>
		/// <returns>The user agent's identification name.</returns>
		// Token: 0x170017AC RID: 6060
		// (get) Token: 0x0600532C RID: 21292 RVA: 0x00124684 File Offset: 0x00122884
		[ConfigurationProperty("userAgent", IsRequired = true)]
		[StringValidator(MinLength = 1)]
		public string UserAgent
		{
			get
			{
				return (string)base[ClientTarget._propUserAgent];
			}
		}

		// Token: 0x04002BA2 RID: 11170
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002BA3 RID: 11171
		private static readonly ConfigurationProperty _propAlias = new ConfigurationProperty("alias", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002BA4 RID: 11172
		private static readonly ConfigurationProperty _propUserAgent = new ConfigurationProperty("userAgent", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired);
	}
}
