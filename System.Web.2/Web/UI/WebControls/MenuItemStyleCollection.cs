using System;
using System.Collections;
using System.Security.Permissions;

namespace System.Web.UI.WebControls
{
	// Token: 0x020005EB RID: 1515
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class MenuItemStyleCollection : StateManagedCollection
	{
		// Token: 0x06004B01 RID: 19201 RVA: 0x00132605 File Offset: 0x00131605
		internal MenuItemStyleCollection()
		{
		}

		// Token: 0x06004B02 RID: 19202 RVA: 0x00132610 File Offset: 0x00131610
		protected override void OnInsert(int index, object value)
		{
			base.OnInsert(index, value);
			if (value is MenuItemStyle)
			{
				MenuItemStyle menuItemStyle = (MenuItemStyle)value;
				menuItemStyle.Font.Underline = menuItemStyle.Font.Underline;
				return;
			}
			throw new ArgumentException(SR.GetString("MenuItemStyleCollection_InvalidArgument"), "value");
		}

		// Token: 0x170012CC RID: 4812
		public MenuItemStyle this[int i]
		{
			get
			{
				return (MenuItemStyle)((IList)this)[i];
			}
			set
			{
				((IList)this)[i] = value;
			}
		}

		// Token: 0x06004B05 RID: 19205 RVA: 0x00132677 File Offset: 0x00131677
		public int Add(MenuItemStyle style)
		{
			return ((IList)this).Add(style);
		}

		// Token: 0x06004B06 RID: 19206 RVA: 0x00132680 File Offset: 0x00131680
		public bool Contains(MenuItemStyle style)
		{
			return ((IList)this).Contains(style);
		}

		// Token: 0x06004B07 RID: 19207 RVA: 0x00132689 File Offset: 0x00131689
		public void CopyTo(MenuItemStyle[] styleArray, int index)
		{
			base.CopyTo(styleArray, index);
		}

		// Token: 0x06004B08 RID: 19208 RVA: 0x00132693 File Offset: 0x00131693
		public int IndexOf(MenuItemStyle style)
		{
			return ((IList)this).IndexOf(style);
		}

		// Token: 0x06004B09 RID: 19209 RVA: 0x0013269C File Offset: 0x0013169C
		public void Insert(int index, MenuItemStyle style)
		{
			((IList)this).Insert(index, style);
		}

		// Token: 0x06004B0A RID: 19210 RVA: 0x001326A6 File Offset: 0x001316A6
		protected override object CreateKnownType(int index)
		{
			return new MenuItemStyle();
		}

		// Token: 0x06004B0B RID: 19211 RVA: 0x001326AD File Offset: 0x001316AD
		protected override Type[] GetKnownTypes()
		{
			return MenuItemStyleCollection.knownTypes;
		}

		// Token: 0x06004B0C RID: 19212 RVA: 0x001326B4 File Offset: 0x001316B4
		public void Remove(MenuItemStyle style)
		{
			((IList)this).Remove(style);
		}

		// Token: 0x06004B0D RID: 19213 RVA: 0x001326BD File Offset: 0x001316BD
		public void RemoveAt(int index)
		{
			((IList)this).RemoveAt(index);
		}

		// Token: 0x06004B0E RID: 19214 RVA: 0x001326C6 File Offset: 0x001316C6
		protected override void SetDirtyObject(object o)
		{
			if (o is MenuItemStyle)
			{
				((MenuItemStyle)o).SetDirty();
			}
		}

		// Token: 0x04002B97 RID: 11159
		private static readonly Type[] knownTypes = new Type[] { typeof(MenuItemStyle) };
	}
}
