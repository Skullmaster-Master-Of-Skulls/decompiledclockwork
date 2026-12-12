using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a collection of <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> objects.</summary>
	// Token: 0x02000470 RID: 1136
	public sealed class MenuItemBindingCollection : StateManagedCollection
	{
		// Token: 0x06003811 RID: 14353 RVA: 0x00095BEF File Offset: 0x00093DEF
		private MenuItemBindingCollection()
		{
		}

		// Token: 0x06003812 RID: 14354 RVA: 0x000B69D1 File Offset: 0x000B4BD1
		internal MenuItemBindingCollection(Menu owner)
		{
			this._owner = owner;
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object at the specified index from the collection.</summary>
		/// <param name="i">The zero-based index of the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> to retrieve.</param>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> at the specified index in the collection.</returns>
		// Token: 0x17001077 RID: 4215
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

		/// <summary>Appends the specified <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object to the end of the collection.</summary>
		/// <param name="binding">The <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> to append to the end of the collection.</param>
		/// <returns>The index at which the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> was inserted in the collection.</returns>
		// Token: 0x06003815 RID: 14357 RVA: 0x000A9915 File Offset: 0x000A7B15
		public int Add(MenuItemBinding binding)
		{
			return ((IList)this).Add(binding);
		}

		/// <summary>Determines whether the specified <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object is in the collection.</summary>
		/// <param name="binding">The <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> to find.</param>
		/// <returns>
		///     <see langword="true" /> if the specified <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> is contained in the collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003816 RID: 14358 RVA: 0x00095A94 File Offset: 0x00093C94
		public bool Contains(MenuItemBinding binding)
		{
			return ((IList)this).Contains(binding);
		}

		/// <summary>Copies all the items from the <see cref="T:System.Web.UI.WebControls.MenuItemBindingCollection" /> object to a compatible one-dimensional array of <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> objects, starting at the specified index in the target array.</summary>
		/// <param name="array">A zero-based array of <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> objects that receives the copied items from the collection.</param>
		/// <param name="index">The position in the target array at which to start receiving the copied content.</param>
		// Token: 0x06003817 RID: 14359 RVA: 0x00095A9D File Offset: 0x00093C9D
		public void CopyTo(MenuItemBinding[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x06003818 RID: 14360 RVA: 0x000B69F8 File Offset: 0x000B4BF8
		protected override object CreateKnownType(int index)
		{
			return new MenuItemBinding();
		}

		// Token: 0x06003819 RID: 14361 RVA: 0x000B6A00 File Offset: 0x000B4C00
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

		// Token: 0x0600381A RID: 14362 RVA: 0x000B6A74 File Offset: 0x000B4C74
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

		// Token: 0x0600381B RID: 14363 RVA: 0x000B6B6C File Offset: 0x000B4D6C
		protected override Type[] GetKnownTypes()
		{
			return MenuItemBindingCollection.knownTypes;
		}

		/// <summary>Determines the index of the specified <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object in the collection.</summary>
		/// <param name="value">The <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> to determine the index of.</param>
		/// <returns>The zero-based index of the first occurrence of <paramref name="value" /> within the collection, if found; otherwise, -1.</returns>
		// Token: 0x0600381C RID: 14364 RVA: 0x00095B19 File Offset: 0x00093D19
		public int IndexOf(MenuItemBinding value)
		{
			return ((IList)this).IndexOf(value);
		}

		/// <summary>Adds the specified <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object to the collection at the specified index location.</summary>
		/// <param name="index">The zero-based index location at which to insert the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" />.</param>
		/// <param name="binding">The <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> to insert.</param>
		// Token: 0x0600381D RID: 14365 RVA: 0x00095B22 File Offset: 0x00093D22
		public void Insert(int index, MenuItemBinding binding)
		{
			((IList)this).Insert(index, binding);
		}

		// Token: 0x0600381E RID: 14366 RVA: 0x000B6B73 File Offset: 0x000B4D73
		protected override void OnClear()
		{
			this._defaultBinding = null;
		}

		// Token: 0x0600381F RID: 14367 RVA: 0x000B6B7C File Offset: 0x000B4D7C
		protected override void OnRemoveComplete(int index, object value)
		{
			if (value == this._defaultBinding)
			{
				this.FindDefaultBinding();
			}
		}

		// Token: 0x06003820 RID: 14368 RVA: 0x000B6B90 File Offset: 0x000B4D90
		protected override void OnValidate(object value)
		{
			base.OnValidate(value);
			MenuItemBinding menuItemBinding = value as MenuItemBinding;
			if (menuItemBinding != null && menuItemBinding.DataMember.Length == 0 && menuItemBinding.Depth == -1)
			{
				this._defaultBinding = menuItemBinding;
			}
		}

		/// <summary>Removes the specified <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object from the collection.</summary>
		/// <param name="binding">The <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> to remove from the collection.</param>
		// Token: 0x06003821 RID: 14369 RVA: 0x00095BD9 File Offset: 0x00093DD9
		public void Remove(MenuItemBinding binding)
		{
			((IList)this).Remove(binding);
		}

		/// <summary>Removes the <see cref="T:System.Web.UI.WebControls.MenuItemBinding" /> object at the specified index location from the collection.</summary>
		/// <param name="index">The zero-based index location of the menu item binding to remove.</param>
		// Token: 0x06003822 RID: 14370 RVA: 0x00095BD0 File Offset: 0x00093DD0
		public void RemoveAt(int index)
		{
			((IList)this).RemoveAt(index);
		}

		// Token: 0x06003823 RID: 14371 RVA: 0x000B6BCB File Offset: 0x000B4DCB
		protected override void SetDirtyObject(object o)
		{
			if (o is MenuItemBinding)
			{
				((MenuItemBinding)o).SetDirty();
			}
		}

		// Token: 0x0400226E RID: 8814
		private static readonly Type[] knownTypes = new Type[] { typeof(MenuItemBinding) };

		// Token: 0x0400226F RID: 8815
		private Menu _owner;

		// Token: 0x04002270 RID: 8816
		private MenuItemBinding _defaultBinding;
	}
}
