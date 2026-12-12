using System;

namespace Microsoft.Web.Services3.Mime
{
	// Token: 0x020000DF RID: 223
	internal class HeaderField
	{
		// Token: 0x06000713 RID: 1811 RVA: 0x0001EED9 File Offset: 0x0001DED9
		public HeaderField(string name)
			: this(name, null)
		{
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x0001EEE3 File Offset: 0x0001DEE3
		public HeaderField(string name, string value)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this._name = name;
			this._value = value;
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000715 RID: 1813 RVA: 0x0001EF07 File Offset: 0x0001DF07
		public virtual string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000716 RID: 1814 RVA: 0x0001EF0F File Offset: 0x0001DF0F
		// (set) Token: 0x06000717 RID: 1815 RVA: 0x0001EF17 File Offset: 0x0001DF17
		protected string Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
			}
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x0001EF20 File Offset: 0x0001DF20
		public virtual string GetEncodedValue()
		{
			return this._value;
		}

		// Token: 0x0400058F RID: 1423
		private string _name;

		// Token: 0x04000590 RID: 1424
		private string _value;
	}
}
