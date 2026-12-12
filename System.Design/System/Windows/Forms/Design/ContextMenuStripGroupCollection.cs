using System;
using System.Collections;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002AD RID: 685
	internal class ContextMenuStripGroupCollection : DictionaryBase
	{
		// Token: 0x170005DD RID: 1501
		public ContextMenuStripGroup this[string key]
		{
			get
			{
				if (!base.InnerHashtable.ContainsKey(key))
				{
					base.InnerHashtable[key] = new ContextMenuStripGroup(key);
				}
				return base.InnerHashtable[key] as ContextMenuStripGroup;
			}
		}

		// Token: 0x06001AC3 RID: 6851 RVA: 0x0009C457 File Offset: 0x0009A657
		public bool ContainsKey(string key)
		{
			return base.InnerHashtable.ContainsKey(key);
		}

		// Token: 0x06001AC4 RID: 6852 RVA: 0x0009C465 File Offset: 0x0009A665
		protected override void OnInsert(object key, object value)
		{
			if (!(value is ContextMenuStripGroup))
			{
				throw new NotSupportedException();
			}
			base.OnInsert(key, value);
		}

		// Token: 0x06001AC5 RID: 6853 RVA: 0x0009C47D File Offset: 0x0009A67D
		protected override void OnSet(object key, object oldValue, object newValue)
		{
			if (!(newValue is ContextMenuStripGroup))
			{
				throw new NotSupportedException();
			}
			base.OnSet(key, oldValue, newValue);
		}
	}
}
