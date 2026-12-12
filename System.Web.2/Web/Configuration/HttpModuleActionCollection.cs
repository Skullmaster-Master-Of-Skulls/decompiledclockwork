using System;
using System.Configuration;
using System.Security.Permissions;

namespace System.Web.Configuration
{
	// Token: 0x020001FD RID: 509
	[ConfigurationCollection(typeof(HttpModuleAction))]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class HttpModuleActionCollection : ConfigurationElementCollection
	{
		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x06001BBC RID: 7100 RVA: 0x0007FDCA File Offset: 0x0007EDCA
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return HttpModuleActionCollection._properties;
			}
		}

		// Token: 0x06001BBD RID: 7101 RVA: 0x0007FDD1 File Offset: 0x0007EDD1
		public HttpModuleActionCollection()
			: base(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x17000565 RID: 1381
		public HttpModuleAction this[int index]
		{
			get
			{
				return (HttpModuleAction)base.BaseGet(index);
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

		// Token: 0x06001BC0 RID: 7104 RVA: 0x0007FE06 File Offset: 0x0007EE06
		public int IndexOf(HttpModuleAction action)
		{
			return base.BaseIndexOf(action);
		}

		// Token: 0x06001BC1 RID: 7105 RVA: 0x0007FE0F File Offset: 0x0007EE0F
		public void Add(HttpModuleAction httpModule)
		{
			this.BaseAdd(httpModule);
		}

		// Token: 0x06001BC2 RID: 7106 RVA: 0x0007FE18 File Offset: 0x0007EE18
		public void Remove(HttpModuleAction action)
		{
			base.BaseRemove(action.Key);
		}

		// Token: 0x06001BC3 RID: 7107 RVA: 0x0007FE26 File Offset: 0x0007EE26
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		// Token: 0x06001BC4 RID: 7108 RVA: 0x0007FE2F File Offset: 0x0007EE2F
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x06001BC5 RID: 7109 RVA: 0x0007FE38 File Offset: 0x0007EE38
		protected override ConfigurationElement CreateNewElement()
		{
			return new HttpModuleAction();
		}

		// Token: 0x06001BC6 RID: 7110 RVA: 0x0007FE3F File Offset: 0x0007EE3F
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((HttpModuleAction)element).Key;
		}

		// Token: 0x06001BC7 RID: 7111 RVA: 0x0007FE4C File Offset: 0x0007EE4C
		protected override bool IsElementRemovable(ConfigurationElement element)
		{
			HttpModuleAction httpModuleAction = (HttpModuleAction)element;
			if (base.BaseIndexOf(httpModuleAction) != -1)
			{
				return true;
			}
			if (HttpModuleAction.IsSpecialModuleName(httpModuleAction.Name))
			{
				throw new ConfigurationErrorsException(SR.GetString("Special_module_cannot_be_removed_manually", new object[] { httpModuleAction.Name }), httpModuleAction.FileName, httpModuleAction.LineNumber);
			}
			throw new ConfigurationErrorsException(SR.GetString("Module_not_in_app", new object[] { httpModuleAction.Name }), httpModuleAction.FileName, httpModuleAction.LineNumber);
		}

		// Token: 0x06001BC8 RID: 7112 RVA: 0x0007FED2 File Offset: 0x0007EED2
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x04001882 RID: 6274
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
