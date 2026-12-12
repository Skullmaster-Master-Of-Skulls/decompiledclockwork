using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Messaging.Configuration
{
	// Token: 0x02000086 RID: 134
	public class MessagingTransportsCollection : ConfigurationElementCollection
	{
		// Token: 0x0600044D RID: 1101 RVA: 0x0001178C File Offset: 0x0001078C
		public MessagingTransportsCollection()
		{
			this.Add(new MessagingTransportConfiguration("http", typeof(SoapHttpTransport).ToString()));
			this.Add(new MessagingTransportConfiguration("https", typeof(SoapHttpTransport).ToString()));
			this.Add(new MessagingTransportConfiguration("soap.tcp", typeof(SoapTcpTransport).ToString()));
			this.Add(new MessagingTransportConfiguration("aspnet", typeof(SoapAspNetTransport).ToString()));
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x0001181B File Offset: 0x0001081B
		protected override ConfigurationElement CreateNewElement()
		{
			return new MessagingTransportConfiguration();
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x00011822 File Offset: 0x00010822
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((MessagingTransportConfiguration)element).Scheme;
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x0001182F File Offset: 0x0001082F
		protected override bool ThrowOnDuplicate
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x00011832 File Offset: 0x00010832
		public void Add(MessagingTransportConfiguration element)
		{
			this.BaseAdd(element);
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x0001183C File Offset: 0x0001083C
		internal ISoapTransport GetTransport(string scheme)
		{
			foreach (object obj in this)
			{
				MessagingTransportConfiguration messagingTransportConfiguration = (MessagingTransportConfiguration)obj;
				if (messagingTransportConfiguration.Scheme == scheme)
				{
					return messagingTransportConfiguration.Transport;
				}
			}
			return null;
		}
	}
}
