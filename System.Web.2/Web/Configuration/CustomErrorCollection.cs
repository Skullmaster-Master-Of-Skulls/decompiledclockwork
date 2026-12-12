using System;
using System.Configuration;
using System.Globalization;
using System.Security.Permissions;

namespace System.Web.Configuration
{
	// Token: 0x020001CE RID: 462
	[ConfigurationCollection(typeof(CustomError), AddItemName = "error", CollectionType = ConfigurationElementCollectionType.BasicMap)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class CustomErrorCollection : ConfigurationElementCollection
	{
		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06001A1D RID: 6685 RVA: 0x0007AE98 File Offset: 0x00079E98
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return CustomErrorCollection._properties;
			}
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06001A1E RID: 6686 RVA: 0x0007AEA0 File Offset: 0x00079EA0
		public string[] AllKeys
		{
			get
			{
				object[] array = base.BaseGetAllKeys();
				string[] array2 = new string[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					array2[i] = ((int)array[i]).ToString(CultureInfo.InvariantCulture);
				}
				return array2;
			}
		}

		// Token: 0x170004EA RID: 1258
		public CustomError this[string statusCode]
		{
			get
			{
				return (CustomError)base.BaseGet(int.Parse(statusCode, CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x170004EB RID: 1259
		public CustomError this[int index]
		{
			get
			{
				return (CustomError)base.BaseGet(index);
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

		// Token: 0x06001A22 RID: 6690 RVA: 0x0007AF29 File Offset: 0x00079F29
		protected override ConfigurationElement CreateNewElement()
		{
			return new CustomError();
		}

		// Token: 0x06001A23 RID: 6691 RVA: 0x0007AF30 File Offset: 0x00079F30
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((CustomError)element).StatusCode;
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06001A24 RID: 6692 RVA: 0x0007AF42 File Offset: 0x00079F42
		protected override string ElementName
		{
			get
			{
				return "error";
			}
		}

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06001A25 RID: 6693 RVA: 0x0007AF49 File Offset: 0x00079F49
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.BasicMap;
			}
		}

		// Token: 0x06001A26 RID: 6694 RVA: 0x0007AF4C File Offset: 0x00079F4C
		public void Add(CustomError customError)
		{
			this.BaseAdd(customError);
		}

		// Token: 0x06001A27 RID: 6695 RVA: 0x0007AF55 File Offset: 0x00079F55
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06001A28 RID: 6696 RVA: 0x0007AF5D File Offset: 0x00079F5D
		public CustomError Get(int index)
		{
			return (CustomError)base.BaseGet(index);
		}

		// Token: 0x06001A29 RID: 6697 RVA: 0x0007AF6B File Offset: 0x00079F6B
		public CustomError Get(string statusCode)
		{
			return (CustomError)base.BaseGet(int.Parse(statusCode, CultureInfo.InvariantCulture));
		}

		// Token: 0x06001A2A RID: 6698 RVA: 0x0007AF88 File Offset: 0x00079F88
		public string GetKey(int index)
		{
			return ((int)base.BaseGetKey(index)).ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x06001A2B RID: 6699 RVA: 0x0007AFAE File Offset: 0x00079FAE
		public void Remove(string statusCode)
		{
			base.BaseRemove(int.Parse(statusCode, CultureInfo.InvariantCulture));
		}

		// Token: 0x06001A2C RID: 6700 RVA: 0x0007AFC6 File Offset: 0x00079FC6
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x06001A2D RID: 6701 RVA: 0x0007AFCF File Offset: 0x00079FCF
		public void Set(CustomError customError)
		{
			base.BaseAdd(customError, false);
		}

		// Token: 0x040017BB RID: 6075
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
