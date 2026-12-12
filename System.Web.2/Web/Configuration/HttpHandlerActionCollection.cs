using System;
using System.Configuration;
using System.Security.Permissions;

namespace System.Web.Configuration
{
	// Token: 0x020001FA RID: 506
	[ConfigurationCollection(typeof(HttpHandlerAction), CollectionType = ConfigurationElementCollectionType.AddRemoveClearMapAlternate)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class HttpHandlerActionCollection : ConfigurationElementCollection
	{
		// Token: 0x06001B97 RID: 7063 RVA: 0x0007F900 File Offset: 0x0007E900
		public HttpHandlerActionCollection()
			: base(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x06001B98 RID: 7064 RVA: 0x0007F90D File Offset: 0x0007E90D
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return HttpHandlerActionCollection._properties;
			}
		}

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x06001B99 RID: 7065 RVA: 0x0007F914 File Offset: 0x0007E914
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.AddRemoveClearMapAlternate;
			}
		}

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x06001B9A RID: 7066 RVA: 0x0007F917 File Offset: 0x0007E917
		protected override bool ThrowOnDuplicate
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000559 RID: 1369
		public HttpHandlerAction this[int index]
		{
			get
			{
				return (HttpHandlerAction)base.BaseGet(index);
			}
			set
			{
				if (base.BaseGet(index) != null)
				{
					base.BaseRemoveAt(index);
				}
				this.BaseAdd(index, value);
			}
		}

		// Token: 0x06001B9D RID: 7069 RVA: 0x0007F942 File Offset: 0x0007E942
		public int IndexOf(HttpHandlerAction action)
		{
			return base.BaseIndexOf(action);
		}

		// Token: 0x06001B9E RID: 7070 RVA: 0x0007F94B File Offset: 0x0007E94B
		public void Add(HttpHandlerAction httpHandlerAction)
		{
			base.BaseAdd(httpHandlerAction, false);
		}

		// Token: 0x06001B9F RID: 7071 RVA: 0x0007F955 File Offset: 0x0007E955
		public void Remove(HttpHandlerAction action)
		{
			base.BaseRemove(action.Key);
		}

		// Token: 0x06001BA0 RID: 7072 RVA: 0x0007F963 File Offset: 0x0007E963
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x06001BA1 RID: 7073 RVA: 0x0007F96C File Offset: 0x0007E96C
		public void Remove(string verb, string path)
		{
			base.BaseRemove("verb=" + verb + " | path=" + path);
		}

		// Token: 0x06001BA2 RID: 7074 RVA: 0x0007F985 File Offset: 0x0007E985
		protected override ConfigurationElement CreateNewElement()
		{
			return new HttpHandlerAction();
		}

		// Token: 0x06001BA3 RID: 7075 RVA: 0x0007F98C File Offset: 0x0007E98C
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((HttpHandlerAction)element).Key;
		}

		// Token: 0x06001BA4 RID: 7076 RVA: 0x0007F999 File Offset: 0x0007E999
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x04001879 RID: 6265
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
