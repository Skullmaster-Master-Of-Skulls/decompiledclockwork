using System;
using System.Collections;
using System.Collections.Generic;
using System.Web.UI;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Provides a collection container that enables RadTreeView to maintain a list of its RadTreeViewContextMenus.
	/// </summary>
	// Token: 0x02001B5A RID: 7002
	public class RadTreeViewContextMenuCollection : StateManagedCollection
	{
		/// <summary>
		/// Initializes a new instance of the RadTreeViewContextMenuCollection class for the specified RadTreeView. 
		/// </summary>
		/// <param name="treeView">The RadTreeView that the RadTreeViewContextMenuCollection is created for.</param>
		// Token: 0x06010F60 RID: 69472 RVA: 0x003C10AB File Offset: 0x003BF2AB
		public RadTreeViewContextMenuCollection(RadTreeView treeView)
		{
			this._treeView = treeView;
		}

		/// <summary>
		/// Gets a reference to the RadTreeViewContextMenu at the specified index location in the
		/// RadTreeViewContextMenuCollection object.
		/// </summary>
		/// <param name="index">The location of the RadTreeViewContextMenu in the <see cref="T:Telerik.Web.UI.RadTreeViewContextMenuCollection">RadTreeViewContextMenuCollection</see></param>
		/// <returns>The reference to the RadTreeViewContextMenu.</returns>
		// Token: 0x170052CB RID: 21195
		public RadTreeViewContextMenu this[int index]
		{
			get
			{
				return (RadTreeViewContextMenu)this.List[index];
			}
			set
			{
				this.List[index] = value;
			}
		}

		// Token: 0x170052CC RID: 21196
		// (get) Token: 0x06010F63 RID: 69475 RVA: 0x003C10DC File Offset: 0x003BF2DC
		private IList List
		{
			get
			{
				return this;
			}
		}

		/// <summary>
		/// Adds the specified RadTreeViewContextMenu object to the collection
		/// </summary>
		/// <param name="target">The RadTreeViewContextMenu to add to the collection</param>
		// Token: 0x06010F64 RID: 69476 RVA: 0x003C10DF File Offset: 0x003BF2DF
		public void Add(RadTreeViewContextMenu target)
		{
			this.List.Add(target);
		}

		// Token: 0x06010F65 RID: 69477 RVA: 0x003C10F0 File Offset: 0x003BF2F0
		protected override void OnInsertComplete(int index, object value)
		{
			base.OnInsertComplete(index, value);
			index = this.AdjustInsertedNodeIndexDependingOnContextMenusCount(index);
			RadTreeViewContextMenu radTreeViewContextMenu = (RadTreeViewContextMenu)value;
			if (string.IsNullOrEmpty(radTreeViewContextMenu.ID))
			{
				radTreeViewContextMenu.ID = radTreeViewContextMenu.GetType().Name + this._treeView.ContextMenus.Count;
			}
			this._treeView.Controls.AddAt(index, radTreeViewContextMenu);
		}

		// Token: 0x06010F66 RID: 69478 RVA: 0x003C115F File Offset: 0x003BF35F
		private int AdjustInsertedNodeIndexDependingOnContextMenusCount(int index)
		{
			if (index > -1 && index < this._treeView.Nodes.Count)
			{
				index += this._treeView.Nodes.Count;
			}
			return index;
		}

		// Token: 0x06010F67 RID: 69479 RVA: 0x003C118D File Offset: 0x003BF38D
		protected override void OnRemoveComplete(int index, object value)
		{
			base.OnRemoveComplete(index, value);
			index = this.AdjustRemovedNodeIndexDependingOnContextMenusCount(index);
			this._treeView.Controls.RemoveAt(index);
		}

		// Token: 0x06010F68 RID: 69480 RVA: 0x003C11B1 File Offset: 0x003BF3B1
		private int AdjustRemovedNodeIndexDependingOnContextMenusCount(int index)
		{
			index += this._treeView.Nodes.Count;
			return index;
		}

		// Token: 0x06010F69 RID: 69481 RVA: 0x003C11C8 File Offset: 0x003BF3C8
		protected override void OnClear()
		{
			foreach (object obj in this)
			{
				RadTreeViewContextMenu radTreeViewContextMenu = (RadTreeViewContextMenu)obj;
				this._treeView.Controls.Remove(radTreeViewContextMenu);
			}
		}

		/// <summary>
		/// 	Determines whether the specified RadTreeViewContextMenu is in the parent
		/// 	RadTreeView's RadTreeViewContextMenuCollection object.
		/// </summary>
		/// <param name="target">The RadTreeViewContextMenu to search for in the collection</param>
		/// <returns><strong>true</strong> if the specified RadTreeViewContextMenu exists in
		/// 	the collection; otherwise, <strong>false</strong>.</returns>
		// Token: 0x06010F6A RID: 69482 RVA: 0x003C1228 File Offset: 0x003BF428
		public bool Contains(RadTreeViewContextMenu target)
		{
			return this.List.Contains(target);
		}

		// Token: 0x06010F6B RID: 69483 RVA: 0x003C1238 File Offset: 0x003BF438
		internal bool ContainsID(string contextMenuID)
		{
			RadTreeViewContextMenu radTreeViewContextMenu = this.FindById(contextMenuID);
			return radTreeViewContextMenu != null;
		}

		// Token: 0x06010F6C RID: 69484 RVA: 0x003C1254 File Offset: 0x003BF454
		internal RadTreeViewContextMenu FindById(string contextMenuID)
		{
			foreach (object obj in this)
			{
				RadTreeViewContextMenu radTreeViewContextMenu = (RadTreeViewContextMenu)obj;
				if (radTreeViewContextMenu.ID == contextMenuID)
				{
					return radTreeViewContextMenu;
				}
			}
			return null;
		}

		// Token: 0x06010F6D RID: 69485 RVA: 0x003C12B8 File Offset: 0x003BF4B8
		internal RadTreeViewContextMenu FindByClientId(string contextMenuClientID)
		{
			foreach (object obj in this)
			{
				RadTreeViewContextMenu radTreeViewContextMenu = (RadTreeViewContextMenu)obj;
				if (radTreeViewContextMenu.ClientID == contextMenuClientID)
				{
					return radTreeViewContextMenu;
				}
			}
			return null;
		}

		/// <summary>
		/// 	Copies the RadTreeViewContextMenu instances stored in the
		/// 	<see cref="T:Telerik.Web.UI.RadTreeViewContextMenuCollection">RadTreeViewContextMenuCollection</see>
		/// 	object to an System.Array object, beginning at the specified index location in the System.Array. 
		/// </summary>
		/// <param name="array">The System.Array to copy the RadTreeViewContextMenu instances to.</param>
		/// <param name="index">The zero-based relative index in array where copying begins</param>
		// Token: 0x06010F6E RID: 69486 RVA: 0x003C131C File Offset: 0x003BF51C
		public void CopyTo(RadTreeViewContextMenu[] array, int index)
		{
			this.List.CopyTo(array, index);
		}

		/// <summary>Appends the specified array of <see cref="T:Telerik.Web.UI.RadTreeViewContextMenu" /> objects to the end of the 
		/// current <see cref="T:Telerik.Web.UI.RadTreeViewContextMenuCollection" />.
		/// </summary>
		/// <param name="contextMenus">
		///     The array of <see cref="T:Telerik.Web.UI.RadTreeViewContextMenu" /> to append to the end of the current 
		/// 	<see cref="T:Telerik.Web.UI.RadTreeViewContextMenuCollection" />.
		/// </param>
		// Token: 0x06010F6F RID: 69487 RVA: 0x003C132C File Offset: 0x003BF52C
		public void AddRange(IEnumerable<RadTreeViewContextMenu> contextMenus)
		{
			foreach (RadTreeViewContextMenu radTreeViewContextMenu in contextMenus)
			{
				this.Add(radTreeViewContextMenu);
			}
		}

		/// <summary>
		/// 	Retrieves the index of a specified RadTreeViewContextMenu object in the collection.
		/// </summary>
		/// <param name="target">The <see cref="T:Telerik.Web.UI.RadTreeViewContextMenu">RadTreeViewContextMenu</see>
		/// 	for which the index is returned.</param>
		/// <returns>The index of the specified <see cref="T:Telerik.Web.UI.RadTreeViewContextMenu">RadTreeViewContextMenu</see>
		/// 	instance. If the <see cref="T:Telerik.Web.UI.RadTreeViewContextMenu">RadTreeViewContextMenu</see> is not
		/// 	currently a member of the collection, it returns -1. </returns>
		// Token: 0x06010F70 RID: 69488 RVA: 0x003C1374 File Offset: 0x003BF574
		public int IndexOf(RadTreeViewContextMenu target)
		{
			return this.List.IndexOf(target);
		}

		/// <summary>
		/// 	Inserts the specified <see cref="T:Telerik.Web.UI.RadTreeViewContextMenu">RadTreeViewContextMenu</see> object
		/// 	to the collection at the specified index location.
		/// </summary>
		/// <param name="index">The location in the array at which to add the <strong>RadTreeViewContextMenu</strong> instance.</param>
		/// <param name="target">The <see cref="T:Telerik.Web.UI.RadTreeViewContextMenu">RadTreeViewContextMenu</see> to add to the collection</param>
		// Token: 0x06010F71 RID: 69489 RVA: 0x003C1382 File Offset: 0x003BF582
		public void Insert(int index, RadTreeViewContextMenu target)
		{
			this.List.Insert(index, target);
		}

		/// <summary>
		/// 	Removes the specified <see cref="T:Telerik.Web.UI.RadTreeViewContextMenu">RadTreeViewContextMenu</see>
		/// 	from the parent <see cref="T:Telerik.Web.UI.RadTreeView">RadTreeView</see>'s <see cref="T:Telerik.Web.UI.RadTreeViewContextMenuCollection">RadTreeViewContextMenuCollection</see>
		/// 	object. 
		/// </summary>
		/// <param name="target">The <see cref="T:Telerik.Web.UI.RadTreeViewContextMenu">RadTreeViewContextMenu</see> to be removed</param>
		/// <remarks>To remove a control from an index location, use the <see cref="M:Telerik.Web.UI.RadTreeViewContextMenuCollection.RemoveAt(System.Int32)">RemoveAt</see> method.</remarks>
		// Token: 0x06010F72 RID: 69490 RVA: 0x003C1391 File Offset: 0x003BF591
		public void Remove(RadTreeViewContextMenu target)
		{
			this.List.Remove(target);
		}

		/// <summary>
		/// 	Removes a child <see cref="T:Telerik.Web.UI.RadTreeViewContextMenu">RadTreeViewContextMenu</see>, at the
		/// 	specified index location, from the <see cref="T:Telerik.Web.UI.RadTreeViewContextMenuCollection">RadTreeViewContextMenuCollection</see>
		/// 	object. 
		/// </summary>
		/// <param name="index">The ordinal index of the <see cref="T:Telerik.Web.UI.RadTreeViewContextMenu">RadTreeViewContextMenu</see>
		/// 	to be removed from the collection.</param>
		// Token: 0x06010F73 RID: 69491 RVA: 0x003C139F File Offset: 0x003BF59F
		public void RemoveAt(int index)
		{
			this.List.RemoveAt(index);
		}

		// Token: 0x06010F74 RID: 69492 RVA: 0x003C13AD File Offset: 0x003BF5AD
		protected override void SetDirtyObject(object o)
		{
			((IMarkableStateManager)o).SetDirty();
		}

		// Token: 0x04004BE1 RID: 19425
		private readonly RadTreeView _treeView;
	}
}
