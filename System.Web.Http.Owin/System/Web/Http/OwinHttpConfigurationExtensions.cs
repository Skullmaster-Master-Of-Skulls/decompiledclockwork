using System;
using System.ComponentModel;
using System.Web.Http.Owin;

namespace System.Web.Http
{
	/// <summary>Provides extension methods for the <see cref="T:System.Web.Http.HttpConfiguration" /> class.</summary>
	// Token: 0x02000010 RID: 16
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class OwinHttpConfigurationExtensions
	{
		/// <summary>Enables suppression of the host's default authentication.</summary>
		/// <param name="configuration">The server configuration.</param>
		// Token: 0x06000078 RID: 120 RVA: 0x00003171 File Offset: 0x00001371
		public static void SuppressDefaultHostAuthentication(this HttpConfiguration configuration)
		{
			if (configuration == null)
			{
				throw new ArgumentNullException("configuration");
			}
			configuration.MessageHandlers.Insert(0, new PassiveAuthenticationMessageHandler());
		}
	}
}
