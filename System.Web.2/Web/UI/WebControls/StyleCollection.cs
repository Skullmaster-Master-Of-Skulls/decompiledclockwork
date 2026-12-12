using System;
using System.Collections;
using System.Security.Permissions;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000652 RID: 1618
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class StyleCollection : StateManagedCollection
	{
		// Token: 0x06004F52 RID: 20306 RVA: 0x0013F55B File Offset: 0x0013E55B
		internal StyleCollection()
		{
		}

		// Token: 0x17001413 RID: 5139
		public Style this[int i]
		{
			get
			{
				return (Style)((IList)this)[i];
			}
			set
			{
				((IList)this)[i] = value;
			}
		}

		// Token: 0x06004F55 RID: 20309 RVA: 0x0013F57B File Offset: 0x0013E57B
		public int Add(Style style)
		{
			return ((IList)this).Add(style);
		}

		// Token: 0x06004F56 RID: 20310 RVA: 0x0013F584 File Offset: 0x0013E584
		public bool Contains(Style style)
		{
			return ((IList)this).Contains(style);
		}

		// Token: 0x06004F57 RID: 20311 RVA: 0x0013F58D File Offset: 0x0013E58D
		public void CopyTo(Style[] styleArray, int index)
		{
			base.CopyTo(styleArray, index);
		}

		// Token: 0x06004F58 RID: 20312 RVA: 0x0013F597 File Offset: 0x0013E597
		public int IndexOf(Style style)
		{
			return ((IList)this).IndexOf(style);
		}

		// Token: 0x06004F59 RID: 20313 RVA: 0x0013F5A0 File Offset: 0x0013E5A0
		public void Insert(int index, Style style)
		{
			((IList)this).Insert(index, style);
		}

		// Token: 0x06004F5A RID: 20314 RVA: 0x0013F5AA File Offset: 0x0013E5AA
		protected override object CreateKnownType(int index)
		{
			return new Style();
		}

		// Token: 0x06004F5B RID: 20315 RVA: 0x0013F5B1 File Offset: 0x0013E5B1
		protected override Type[] GetKnownTypes()
		{
			return StyleCollection.knownTypes;
		}

		// Token: 0x06004F5C RID: 20316 RVA: 0x0013F5B8 File Offset: 0x0013E5B8
		public void Remove(Style style)
		{
			((IList)this).Remove(style);
		}

		// Token: 0x06004F5D RID: 20317 RVA: 0x0013F5C1 File Offset: 0x0013E5C1
		public void RemoveAt(int index)
		{
			((IList)this).RemoveAt(index);
		}

		// Token: 0x06004F5E RID: 20318 RVA: 0x0013F5CA File Offset: 0x0013E5CA
		protected override void SetDirtyObject(object o)
		{
			if (o is Style)
			{
				((Style)o).SetDirty();
			}
		}

		// Token: 0x04002CE1 RID: 11489
		private static readonly Type[] knownTypes = new Type[] { typeof(Style) };
	}
}
