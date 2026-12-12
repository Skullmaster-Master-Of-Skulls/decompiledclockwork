using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Configures an HTTP handler for a Web application. This class cannot be inherited.</summary>
	// Token: 0x020006FA RID: 1786
	public sealed class HttpHandlersSection : ConfigurationSection
	{
		// Token: 0x0600563D RID: 22077 RVA: 0x0012E09C File Offset: 0x0012C29C
		static HttpHandlersSection()
		{
			HttpHandlersSection._properties.Add(HttpHandlersSection._propHandlers);
		}

		// Token: 0x170018E6 RID: 6374
		// (get) Token: 0x0600563F RID: 22079 RVA: 0x0012E0CE File Offset: 0x0012C2CE
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return HttpHandlersSection._properties;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.HttpHandlerActionCollection" /> collection of <see cref="T:System.Web.Configuration.HttpHandlerAction" /> objects contained by the <see cref="T:System.Web.Configuration.HttpHandlersSection" /> object.</summary>
		/// <returns>An <see cref="T:System.Web.Configuration.HttpHandlerActionCollection" /> that contains the <see cref="T:System.Web.Configuration.HttpHandlerAction" /> objects, or handlers.</returns>
		// Token: 0x170018E7 RID: 6375
		// (get) Token: 0x06005640 RID: 22080 RVA: 0x0012E0D5 File Offset: 0x0012C2D5
		[ConfigurationProperty("", IsDefaultCollection = true)]
		public HttpHandlerActionCollection Handlers
		{
			get
			{
				return (HttpHandlerActionCollection)base[HttpHandlersSection._propHandlers];
			}
		}

		// Token: 0x06005641 RID: 22081 RVA: 0x0012E0E8 File Offset: 0x0012C2E8
		internal bool ValidateHandlers()
		{
			if (!this._validated)
			{
				lock (this)
				{
					if (!this._validated)
					{
						foreach (object obj in this.Handlers)
						{
							HttpHandlerAction httpHandlerAction = (HttpHandlerAction)obj;
							httpHandlerAction.InitValidateInternal();
						}
						this._validated = true;
					}
				}
			}
			return this._validated;
		}

		// Token: 0x06005642 RID: 22082 RVA: 0x0012E184 File Offset: 0x0012C384
		internal HttpHandlerAction FindMapping(string verb, VirtualPath path)
		{
			this.ValidateHandlers();
			for (int i = 0; i < this.Handlers.Count; i++)
			{
				HttpHandlerAction httpHandlerAction = this.Handlers[i];
				if (httpHandlerAction.IsMatch(verb, path))
				{
					return httpHandlerAction;
				}
			}
			return null;
		}

		// Token: 0x04002DCE RID: 11726
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002DCF RID: 11727
		private static readonly ConfigurationProperty _propHandlers = new ConfigurationProperty(null, typeof(HttpHandlerActionCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);

		// Token: 0x04002DD0 RID: 11728
		private bool _validated;
	}
}
