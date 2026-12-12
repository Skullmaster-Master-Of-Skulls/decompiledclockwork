using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a collection of <see cref="T:System.Web.UI.WebControls.MenuItemStyle" /> objects in a <see cref="T:System.Web.UI.WebControls.Menu" /> control. This class cannot be inherited.</summary>
	// Token: 0x02000473 RID: 1139
	public sealed class MenuItemStyleCollection : StateManagedCollection
	{
		// Token: 0x0600384A RID: 14410 RVA: 0x00095BEF File Offset: 0x00093DEF
		internal MenuItemStyleCollection()
		{
		}

		// Token: 0x0600384B RID: 14411 RVA: 0x000B77F8 File Offset: 0x000B59F8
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

		/// <summary>Gets the <see cref="T:System.Web.UI.WebControls.MenuItemStyle" /> object at the specified index from the collection.</summary>
		/// <param name="i">The zero-based index of the <see cref="T:System.Web.UI.WebControls.MenuItemStyle" />  to retrieve.</param>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.MenuItemStyle" /> at the specified index in the collection.</returns>
		// Token: 0x17001082 RID: 4226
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

		/// <summary>Appends the specified <see cref="T:System.Web.UI.WebControls.MenuItemStyle" /> object to the end of the current collection.</summary>
		/// <param name="style">The <see cref="T:System.Web.UI.WebControls.MenuItemStyle" /> to append to the end of the current collection.</param>
		/// <returns>The zero-based index of the added <see cref="T:System.Web.UI.WebControls.MenuItemStyle" />.</returns>
		// Token: 0x0600384E RID: 14414 RVA: 0x000A9915 File Offset: 0x000A7B15
		public int Add(MenuItemStyle style)
		{
			return ((IList)this).Add(style);
		}

		/// <summary>Determines whether the specified <see cref="T:System.Web.UI.WebControls.MenuItemStyle" /> object is in the collection.</summary>
		/// <param name="style">The <see cref="T:System.Web.UI.WebControls.MenuItemStyle" />  to find.</param>
		/// <returns>
		///     <see langword="true" /> if the specified <see cref="T:System.Web.UI.WebControls.MenuItemStyle" /> is contained in the collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600384F RID: 14415 RVA: 0x00095A94 File Offset: 0x00093C94
		public bool Contains(MenuItemStyle style)
		{
			return ((IList)this).Contains(style);
		}

		/// <summary>Copies all the items from the <see cref="T:System.Web.UI.WebControls.MenuItemStyleCollection" /> object to a compatible one-dimensional array of <see cref="T:System.Web.UI.WebControls.MenuItemStyle" /> objects, starting at the specified index in the target array.</summary>
		/// <param name="styleArray">A zero-based array of <see cref="T:System.Web.UI.WebControls.MenuItemStyle" /> objects that received the copied items from the <see cref="T:System.Web.UI.WebControls.MenuItemStyleCollection" />.</param>
		/// <param name="index">The position in the target array at which to start receiving the copied content.</param>
		// Token: 0x06003850 RID: 14416 RVA: 0x000B7855 File Offset: 0x000B5A55
		public void CopyTo(MenuItemStyle[] styleArray, int index)
		{
			base.CopyTo(styleArray, index);
		}

		/// <summary>Determines the index of the specified <see cref="T:System.Web.UI.WebControls.MenuItemStyle" /> object in the collection.</summary>
		/// <param name="style">The <see cref="T:System.Web.UI.WebControls.MenuItemStyle" /> to locate.</param>
		/// <returns>The zero-based index of the first occurrence of the specified <see cref="T:System.Web.UI.WebControls.MenuItemStyle" />, if found; otherwise, -1.</returns>
		// Token: 0x06003851 RID: 14417 RVA: 0x00095B19 File Offset: 0x00093D19
		public int IndexOf(MenuItemStyle style)
		{
			return ((IList)this).IndexOf(style);
		}

		/// <summary>Inserts the specified <see cref="T:System.Web.UI.WebControls.MenuItemStyle" /> object into the collection at the specified index location.</summary>
		/// <param name="index">The zero-based index location at which to insert the <see cref="T:System.Web.UI.WebControls.MenuItemStyle" />.</param>
		/// <param name="style">The <see cref="T:System.Web.UI.WebControls.MenuItemStyle" /> to insert.</param>
		// Token: 0x06003852 RID: 14418 RVA: 0x00095B22 File Offset: 0x00093D22
		public void Insert(int index, MenuItemStyle style)
		{
			((IList)this).Insert(index, style);
		}

		// Token: 0x06003853 RID: 14419 RVA: 0x000B785F File Offset: 0x000B5A5F
		protected override object CreateKnownType(int index)
		{
			return new MenuItemStyle();
		}

		// Token: 0x06003854 RID: 14420 RVA: 0x000B7866 File Offset: 0x000B5A66
		protected override Type[] GetKnownTypes()
		{
			return MenuItemStyleCollection.knownTypes;
		}

		/// <summary>Removes the specified <see cref="T:System.Web.UI.WebControls.MenuItemStyle" /> object from the collection.</summary>
		/// <param name="style">The <see cref="T:System.Web.UI.WebControls.MenuItemStyle" /> to remove.</param>
		// Token: 0x06003855 RID: 14421 RVA: 0x00095BD9 File Offset: 0x00093DD9
		public void Remove(MenuItemStyle style)
		{
			((IList)this).Remove(style);
		}

		/// <summary>Removes the <see cref="T:System.Web.UI.WebControls.MenuItemStyle" /> object at the specified index location from the collection.</summary>
		/// <param name="index">The zero-based index location of the <see cref="T:System.Web.UI.WebControls.MenuItemStyle" /> to remove.</param>
		// Token: 0x06003856 RID: 14422 RVA: 0x00095BD0 File Offset: 0x00093DD0
		public void RemoveAt(int index)
		{
			((IList)this).RemoveAt(index);
		}

		// Token: 0x06003857 RID: 14423 RVA: 0x000B786D File Offset: 0x000B5A6D
		protected override void SetDirtyObject(object o)
		{
			if (o is MenuItemStyle)
			{
				((MenuItemStyle)o).SetDirty();
			}
		}

		// Token: 0x0400227A RID: 8826
		private static readonly Type[] knownTypes = new Type[] { typeof(MenuItemStyle) };
	}
}
