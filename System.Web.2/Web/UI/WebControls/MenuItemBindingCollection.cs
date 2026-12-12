using System;
using System.Collections;
using System.Security.Permissions;

namespace System.Web.UI.WebControls
{
	// Token: 0x020005E5 RID: 1509
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class MenuItemBindingCollection : StateManagedCollection
	{
		// Token: 0x06004ABE RID: 19134 RVA: 0x0013160D File Offset: 0x0013060D
		private MenuItemBindingCollection()
		{
		}

		// Token: 0x06004ABF RID: 19135 RVA: 0x00131615 File Offset: 0x00130615
		internal MenuItemBindingCollection(Menu owner)
		{
			this._owner = owner;
		}

		// Token: 0x170012BC RID: 4796
		public MenuItemBinding this[int i]
		{
			get
			{
				return (MenuItemBinding)((IList)this)[i];
			}
			set
			{
				((IList)this)[i] = value;
			}
		}

		// Token: 0x06004AC2 RID: 19138 RVA: 0x0013163C File Offset: 0x0013063C
		public int Add(MenuItemBinding binding)
		{
			return ((IList)this).Add(binding);
		}

		// Token: 0x06004AC3 RID: 19139 RVA: 0x00131645 File Offset: 0x00130645
		public bool Contains(MenuItemBinding binding)
		{
			return ((IList)this).Contains(binding);
		}

		// Token: 0x06004AC4 RID: 19140 RVA: 0x0013164E File Offset: 0x0013064E
		public void CopyTo(MenuItemBinding[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x06004AC5 RID: 19141 RVA: 0x00131658 File Offset: 0x00130658
		protected override object CreateKnownType(int index)
		{
			return new MenuItemBinding();
		}

		// Token: 0x06004AC6 RID: 19142 RVA: 0x00131660 File Offset: 0x00130660
		private void FindDefaultBinding()
		{
			this._defaultBinding = null;
			foreach (object obj in this)
			{
				MenuItemBinding menuItemBinding = (MenuItemBinding)obj;
				if (menuItemBinding.Depth == -1 && menuItemBinding.DataMember.Length == 0)
				{
					this._defaultBinding = menuItemBinding;
					break;
				}
			}
		}

		// Token: 0x06004AC7 RID: 19143 RVA: 0x001316D4 File Offset: 0x001306D4
		internal MenuItemBinding GetBinding(string dataMember, int depth)
		{
			MenuItemBinding menuItemBinding = null;
			int num = 0;
			if (dataMember != null && dataMember.Length == 0)
			{
				dataMember = null;
			}
			foreach (object obj in this)
			{
				MenuItemBinding menuItemBinding2 = (MenuItemBinding)obj;
				if (menuItemBinding2.Depth == depth)
				{
					if (string.Equals(menuItemBinding2.DataMember, dataMember, StringComparison.CurrentCultureIgnoreCase))
					{
						return menuItemBinding2;
					}
					if (num < 1 && menuItemBinding2.DataMember.Length == 0)
					{
						menuItemBinding = menuItemBinding2;
						num = 1;
					}
				}
				else if (string.Equals(menuItemBinding2.DataMember, dataMember, StringComparison.CurrentCultureIgnoreCase) && num < 2 && menuItemBinding2.Depth == -1)
				{
					menuItemBinding = menuItemBinding2;
					num = 2;
				}
			}
			if (menuItemBinding == null && this._defaultBinding != null)
			{
				if (this._defaultBinding.Depth != -1 || this._defaultBinding.DataMember.Length != 0)
				{
					this.FindDefaultBinding();
				}
				menuItemBinding = this._defaultBinding;
			}
			return menuItemBinding;
		}

		// Token: 0x06004AC8 RID: 19144 RVA: 0x001317CC File Offset: 0x001307CC
		protected override Type[] GetKnownTypes()
		{
			return MenuItemBindingCollection.knownTypes;
		}

		// Token: 0x06004AC9 RID: 19145 RVA: 0x001317D3 File Offset: 0x001307D3
		public int IndexOf(MenuItemBinding value)
		{
			return ((IList)this).IndexOf(value);
		}

		// Token: 0x06004ACA RID: 19146 RVA: 0x001317DC File Offset: 0x001307DC
		public void Insert(int index, MenuItemBinding binding)
		{
			((IList)this).Insert(index, binding);
		}

		// Token: 0x06004ACB RID: 19147 RVA: 0x001317E6 File Offset: 0x001307E6
		protected override void OnClear()
		{
			this._defaultBinding = null;
		}

		// Token: 0x06004ACC RID: 19148 RVA: 0x001317EF File Offset: 0x001307EF
		protected override void OnRemoveComplete(int index, object value)
		{
			if (value == this._defaultBinding)
			{
				this.FindDefaultBinding();
			}
		}

		// Token: 0x06004ACD RID: 19149 RVA: 0x00131800 File Offset: 0x00130800
		protected override void OnValidate(object value)
		{
			base.OnValidate(value);
			MenuItemBinding menuItemBinding = value as MenuItemBinding;
			if (menuItemBinding != null && menuItemBinding.DataMember.Length == 0 && menuItemBinding.Depth == -1)
			{
				this._defaultBinding = menuItemBinding;
			}
		}

		// Token: 0x06004ACE RID: 19150 RVA: 0x0013183B File Offset: 0x0013083B
		public void Remove(MenuItemBinding binding)
		{
			((IList)this).Remove(binding);
		}

		// Token: 0x06004ACF RID: 19151 RVA: 0x00131844 File Offset: 0x00130844
		public void RemoveAt(int index)
		{
			((IList)this).RemoveAt(index);
		}

		// Token: 0x06004AD0 RID: 19152 RVA: 0x0013184D File Offset: 0x0013084D
		protected override void SetDirtyObject(object o)
		{
			if (o is MenuItemBinding)
			{
				((MenuItemBinding)o).SetDirty();
			}
		}

		// Token: 0x04002B80 RID: 11136
		private static readonly Type[] knownTypes = new Type[] { typeof(MenuItemBinding) };

		// Token: 0x04002B81 RID: 11137
		private Menu _owner;

		// Token: 0x04002B82 RID: 11138
		private MenuItemBinding _defaultBinding;
	}
}
