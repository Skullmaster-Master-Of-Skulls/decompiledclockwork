using System;
using System.Configuration;

namespace System.Net.Configuration
{
	/// <summary>Represents the HttpListener element in the configuration file. This class cannot be inherited.</summary>
	// Token: 0x02000332 RID: 818
	public sealed class HttpListenerElement : ConfigurationElement
	{
		// Token: 0x06001D3A RID: 7482 RVA: 0x0008B4A0 File Offset: 0x000896A0
		static HttpListenerElement()
		{
			HttpListenerElement.properties.Add(HttpListenerElement.unescapeRequestUrl);
			HttpListenerElement.properties.Add(HttpListenerElement.timeouts);
		}

		/// <summary>Gets a value that indicates if <see cref="T:System.Net.HttpListener" /> uses the raw unescaped URI instead of the converted URI.</summary>
		/// <returns>A Boolean value that indicates if <see cref="T:System.Net.HttpListener" /> uses the raw unescaped URI, rather than the converted URI.</returns>
		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06001D3B RID: 7483 RVA: 0x0008B510 File Offset: 0x00089710
		[ConfigurationProperty("unescapeRequestUrl", DefaultValue = true, IsRequired = false)]
		public bool UnescapeRequestUrl
		{
			get
			{
				return (bool)base[HttpListenerElement.unescapeRequestUrl];
			}
		}

		/// <summary>Gets the default timeout elements used for an <see cref="T:System.Net.HttpListener" /> object.</summary>
		/// <returns>The timeout elements used for an <see cref="T:System.Net.HttpListener" /> object.</returns>
		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06001D3C RID: 7484 RVA: 0x0008B522 File Offset: 0x00089722
		[ConfigurationProperty("timeouts")]
		public HttpListenerTimeoutsElement Timeouts
		{
			get
			{
				return (HttpListenerTimeoutsElement)base[HttpListenerElement.timeouts];
			}
		}

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x06001D3D RID: 7485 RVA: 0x0008B534 File Offset: 0x00089734
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return HttpListenerElement.properties;
			}
		}

		// Token: 0x04001C1E RID: 7198
		internal const bool UnescapeRequestUrlDefaultValue = true;

		// Token: 0x04001C1F RID: 7199
		private static ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001C20 RID: 7200
		private static readonly ConfigurationProperty unescapeRequestUrl = new ConfigurationProperty("unescapeRequestUrl", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04001C21 RID: 7201
		private static readonly ConfigurationProperty timeouts = new ConfigurationProperty("timeouts", typeof(HttpListenerTimeoutsElement), null, ConfigurationPropertyOptions.None);
	}
}
