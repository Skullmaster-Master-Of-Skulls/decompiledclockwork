using System;
using System.Reflection;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000554 RID: 1364
	internal sealed class PersonalizablePropertyEntry
	{
		// Token: 0x06004557 RID: 17751 RVA: 0x000E4AFD File Offset: 0x000E2CFD
		public PersonalizablePropertyEntry(PropertyInfo pi, PersonalizableAttribute attr)
		{
			this._propertyInfo = pi;
			this._scope = attr.Scope;
			this._isSensitive = attr.IsSensitive;
		}

		// Token: 0x17001475 RID: 5237
		// (get) Token: 0x06004558 RID: 17752 RVA: 0x000E4B24 File Offset: 0x000E2D24
		public bool IsSensitive
		{
			get
			{
				return this._isSensitive;
			}
		}

		// Token: 0x17001476 RID: 5238
		// (get) Token: 0x06004559 RID: 17753 RVA: 0x000E4B2C File Offset: 0x000E2D2C
		public PersonalizationScope Scope
		{
			get
			{
				return this._scope;
			}
		}

		// Token: 0x17001477 RID: 5239
		// (get) Token: 0x0600455A RID: 17754 RVA: 0x000E4B34 File Offset: 0x000E2D34
		public PropertyInfo PropertyInfo
		{
			get
			{
				return this._propertyInfo;
			}
		}

		// Token: 0x04002661 RID: 9825
		private PropertyInfo _propertyInfo;

		// Token: 0x04002662 RID: 9826
		private PersonalizationScope _scope;

		// Token: 0x04002663 RID: 9827
		private bool _isSensitive;
	}
}
