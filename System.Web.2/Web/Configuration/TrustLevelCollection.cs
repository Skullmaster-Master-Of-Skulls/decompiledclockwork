using System;
using System.Configuration;
using System.Security.Permissions;

namespace System.Web.Configuration
{
	// Token: 0x0200025B RID: 603
	[ConfigurationCollection(typeof(TrustLevel), AddItemName = "trustLevel", CollectionType = ConfigurationElementCollectionType.BasicMap)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class TrustLevelCollection : ConfigurationElementCollection
	{
		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x06001FD7 RID: 8151 RVA: 0x0008C1D7 File Offset: 0x0008B1D7
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return TrustLevelCollection._properties;
			}
		}

		// Token: 0x170006D2 RID: 1746
		public TrustLevel this[int index]
		{
			get
			{
				return (TrustLevel)base.BaseGet(index);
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

		// Token: 0x170006D3 RID: 1747
		public TrustLevel this[string key]
		{
			get
			{
				return (TrustLevel)base.BaseGet(key);
			}
		}

		// Token: 0x06001FDB RID: 8155 RVA: 0x0008C214 File Offset: 0x0008B214
		protected override ConfigurationElement CreateNewElement()
		{
			return new TrustLevel();
		}

		// Token: 0x06001FDC RID: 8156 RVA: 0x0008C21B File Offset: 0x0008B21B
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((TrustLevel)element).Name;
		}

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x06001FDD RID: 8157 RVA: 0x0008C228 File Offset: 0x0008B228
		protected override string ElementName
		{
			get
			{
				return "trustLevel";
			}
		}

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x06001FDE RID: 8158 RVA: 0x0008C22F File Offset: 0x0008B22F
		protected override bool ThrowOnDuplicate
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x06001FDF RID: 8159 RVA: 0x0008C232 File Offset: 0x0008B232
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.BasicMap;
			}
		}

		// Token: 0x06001FE0 RID: 8160 RVA: 0x0008C238 File Offset: 0x0008B238
		protected override bool IsElementName(string elementname)
		{
			bool flag = false;
			if (elementname != null && elementname == "trustLevel")
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x06001FE1 RID: 8161 RVA: 0x0008C25C File Offset: 0x0008B25C
		public void Add(TrustLevel trustLevel)
		{
			this.BaseAdd(trustLevel);
		}

		// Token: 0x06001FE2 RID: 8162 RVA: 0x0008C265 File Offset: 0x0008B265
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06001FE3 RID: 8163 RVA: 0x0008C26D File Offset: 0x0008B26D
		public TrustLevel Get(int index)
		{
			return (TrustLevel)base.BaseGet(index);
		}

		// Token: 0x06001FE4 RID: 8164 RVA: 0x0008C27B File Offset: 0x0008B27B
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x06001FE5 RID: 8165 RVA: 0x0008C284 File Offset: 0x0008B284
		public void Remove(TrustLevel trustLevel)
		{
			base.BaseRemove(this.GetElementKey(trustLevel));
		}

		// Token: 0x06001FE6 RID: 8166 RVA: 0x0008C293 File Offset: 0x0008B293
		public void Set(int index, TrustLevel trustLevel)
		{
			this.BaseAdd(index, trustLevel);
		}

		// Token: 0x04001A73 RID: 6771
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
