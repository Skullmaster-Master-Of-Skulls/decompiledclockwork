using System;
using System.Configuration;
using Microsoft.Web.Services3.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001DE RID: 478
	public class KeyAlgorithmCollection : ConfigurationElementCollection
	{
		// Token: 0x06000E21 RID: 3617 RVA: 0x0003FDF0 File Offset: 0x0003EDF0
		public KeyAlgorithmCollection()
		{
			this.Add(new KeyAlgorithmElement("AES128", typeof(AES128)));
			this.Add(new KeyAlgorithmElement("AES192", typeof(AES192)));
			this.Add(new KeyAlgorithmElement("AES256", typeof(AES256)));
			this.Add(new KeyAlgorithmElement("TripleDES", typeof(TripleDES)));
			this.Add(new KeyAlgorithmElement("RSA15", typeof(RSA15)));
			this.Add(new KeyAlgorithmElement("RSAOAEP", typeof(RSAOAEP)));
		}

		// Token: 0x06000E22 RID: 3618 RVA: 0x0003FE9F File Offset: 0x0003EE9F
		public void Add(ConfigurationElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			this.BaseAdd(element);
		}

		// Token: 0x06000E23 RID: 3619 RVA: 0x0003FEB6 File Offset: 0x0003EEB6
		protected override ConfigurationElement CreateNewElement()
		{
			return new KeyAlgorithmElement();
		}

		// Token: 0x06000E24 RID: 3620 RVA: 0x0003FEC0 File Offset: 0x0003EEC0
		protected override object GetElementKey(ConfigurationElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			KeyAlgorithmElement keyAlgorithmElement = (KeyAlgorithmElement)element;
			return keyAlgorithmElement.Name;
		}

		// Token: 0x06000E25 RID: 3621 RVA: 0x0003FEE8 File Offset: 0x0003EEE8
		internal bool Contains(string name)
		{
			return this.Item(name) != null;
		}

		// Token: 0x06000E26 RID: 3622 RVA: 0x0003FEF8 File Offset: 0x0003EEF8
		internal KeyAlgorithmElement Item(string name)
		{
			foreach (object obj in this)
			{
				KeyAlgorithmElement keyAlgorithmElement = (KeyAlgorithmElement)obj;
				if (keyAlgorithmElement.Name == name)
				{
					return keyAlgorithmElement;
				}
			}
			return null;
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000E27 RID: 3623 RVA: 0x0003FF5C File Offset: 0x0003EF5C
		protected override bool ThrowOnDuplicate
		{
			get
			{
				return false;
			}
		}
	}
}
