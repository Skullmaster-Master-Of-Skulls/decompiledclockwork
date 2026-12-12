using System;
using System.Configuration;
using System.Security.Permissions;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x020001DF RID: 479
	[ConfigurationCollection(typeof(FormsAuthenticationUser), AddItemName = "user", CollectionType = ConfigurationElementCollectionType.BasicMap)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class FormsAuthenticationUserCollection : ConfigurationElementCollection
	{
		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06001AB8 RID: 6840 RVA: 0x0007C0AC File Offset: 0x0007B0AC
		public string[] AllKeys
		{
			get
			{
				return StringUtil.ObjectArrayToStringArray(base.BaseGetAllKeys());
			}
		}

		// Token: 0x1700051F RID: 1311
		public FormsAuthenticationUser this[string name]
		{
			get
			{
				return (FormsAuthenticationUser)base.BaseGet(name);
			}
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06001ABA RID: 6842 RVA: 0x0007C0C7 File Offset: 0x0007B0C7
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return FormsAuthenticationUserCollection._properties;
			}
		}

		// Token: 0x17000521 RID: 1313
		public FormsAuthenticationUser this[int index]
		{
			get
			{
				return (FormsAuthenticationUser)base.BaseGet(index);
			}
			set
			{
				this.BaseAdd(index, value);
			}
		}

		// Token: 0x06001ABD RID: 6845 RVA: 0x0007C0E6 File Offset: 0x0007B0E6
		protected override ConfigurationElement CreateNewElement()
		{
			return new FormsAuthenticationUser();
		}

		// Token: 0x06001ABE RID: 6846 RVA: 0x0007C0ED File Offset: 0x0007B0ED
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((FormsAuthenticationUser)element).Name;
		}

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06001ABF RID: 6847 RVA: 0x0007C0FA File Offset: 0x0007B0FA
		protected override string ElementName
		{
			get
			{
				return "user";
			}
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06001AC0 RID: 6848 RVA: 0x0007C101 File Offset: 0x0007B101
		protected override bool ThrowOnDuplicate
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06001AC1 RID: 6849 RVA: 0x0007C104 File Offset: 0x0007B104
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.BasicMap;
			}
		}

		// Token: 0x06001AC2 RID: 6850 RVA: 0x0007C107 File Offset: 0x0007B107
		public void Add(FormsAuthenticationUser user)
		{
			this.BaseAdd(user);
		}

		// Token: 0x06001AC3 RID: 6851 RVA: 0x0007C110 File Offset: 0x0007B110
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06001AC4 RID: 6852 RVA: 0x0007C118 File Offset: 0x0007B118
		public FormsAuthenticationUser Get(int index)
		{
			return (FormsAuthenticationUser)base.BaseGet(index);
		}

		// Token: 0x06001AC5 RID: 6853 RVA: 0x0007C126 File Offset: 0x0007B126
		public FormsAuthenticationUser Get(string name)
		{
			return (FormsAuthenticationUser)base.BaseGet(name);
		}

		// Token: 0x06001AC6 RID: 6854 RVA: 0x0007C134 File Offset: 0x0007B134
		public string GetKey(int index)
		{
			return (string)base.BaseGetKey(index);
		}

		// Token: 0x06001AC7 RID: 6855 RVA: 0x0007C142 File Offset: 0x0007B142
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		// Token: 0x06001AC8 RID: 6856 RVA: 0x0007C14B File Offset: 0x0007B14B
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x06001AC9 RID: 6857 RVA: 0x0007C154 File Offset: 0x0007B154
		public void Set(FormsAuthenticationUser user)
		{
			base.BaseAdd(user, false);
		}

		// Token: 0x040017F6 RID: 6134
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
