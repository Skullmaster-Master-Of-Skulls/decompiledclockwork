using System;
using System.Collections;
using System.Collections.Generic;
using System.Web.UI;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Provides a collection container that enables RadScheduler to maintain a list of its RadSchedulerContextMenus.
	/// </summary>
	// Token: 0x02001A0D RID: 6669
	public class RadSchedulerContextMenuCollection : StateManagedCollection
	{
		/// <summary>
		/// Initializes a new instance of the RadSchedulerContextMenuCollection class for the specified RadScheduler. 
		/// </summary>
		/// <param name="scheduler">The RadScheduler that the RadSchedulerContextMenuCollection is created for.</param>
		// Token: 0x0601023F RID: 66111 RVA: 0x0039F7C3 File Offset: 0x0039D9C3
		public RadSchedulerContextMenuCollection(RadScheduler scheduler)
		{
			this._scheduler = scheduler;
		}

		/// <summary>
		/// Gets a reference to the RadSchedulerContextMenu at the specified index location in the
		/// RadSchedulerContextMenuCollection object.
		/// </summary>
		/// <param name="index">The location of the RadSchedulerContextMenu in the <see cref="T:Telerik.Web.UI.RadSchedulerContextMenuCollection">RadSchedulerContextMenuCollection</see></param>
		/// <returns>The reference to the RadSchedulerContextMenu.</returns>
		// Token: 0x17004DEE RID: 19950
		public RadSchedulerContextMenu this[int index]
		{
			get
			{
				return (RadSchedulerContextMenu)this.List[index];
			}
			set
			{
				this.List[index] = value;
			}
		}

		// Token: 0x17004DEF RID: 19951
		// (get) Token: 0x06010242 RID: 66114 RVA: 0x0039F7F4 File Offset: 0x0039D9F4
		private IList List
		{
			get
			{
				return this;
			}
		}

		/// <summary>
		/// Adds the specified RadSchedulerContextMenu object to the collection
		/// </summary>
		/// <param name="target">The RadSchedulerContextMenu to add to the collection</param>
		// Token: 0x06010243 RID: 66115 RVA: 0x0039F7F7 File Offset: 0x0039D9F7
		public void Add(RadSchedulerContextMenu target)
		{
			this.List.Add(target);
		}

		// Token: 0x06010244 RID: 66116 RVA: 0x0039F808 File Offset: 0x0039DA08
		protected override void OnInsertComplete(int index, object value)
		{
			base.OnInsertComplete(index, value);
			RadSchedulerContextMenu radSchedulerContextMenu = (RadSchedulerContextMenu)value;
			if (string.IsNullOrEmpty(radSchedulerContextMenu.ID))
			{
				radSchedulerContextMenu.ID = radSchedulerContextMenu.GetType().Name + this._scheduler.AppointmentContextMenus.Count;
			}
		}

		/// <summary>
		/// 	Determines whether the specified RadSchedulerContextMenu is in the parent
		/// 	RadScheduler's RadSchedulerContextMenuCollection object.
		/// </summary>
		/// <param name="target">The RadSchedulerContextMenu to search for in the collection</param>
		/// <returns><strong>true</strong> if the specified RadSchedulerContextMenu exists in
		/// 	the collection; otherwise, <strong>false</strong>.</returns>
		// Token: 0x06010245 RID: 66117 RVA: 0x0039F85C File Offset: 0x0039DA5C
		public bool Contains(RadSchedulerContextMenu target)
		{
			return this.List.Contains(target);
		}

		// Token: 0x06010246 RID: 66118 RVA: 0x0039F86C File Offset: 0x0039DA6C
		internal bool ContainsID(string contextMenuID)
		{
			RadSchedulerContextMenu radSchedulerContextMenu = this.FindById(contextMenuID);
			return radSchedulerContextMenu != null;
		}

		// Token: 0x06010247 RID: 66119 RVA: 0x0039F888 File Offset: 0x0039DA88
		internal RadSchedulerContextMenu FindById(string contextMenuID)
		{
			foreach (object obj in this)
			{
				RadSchedulerContextMenu radSchedulerContextMenu = (RadSchedulerContextMenu)obj;
				if (radSchedulerContextMenu.ID == contextMenuID)
				{
					return radSchedulerContextMenu;
				}
			}
			return null;
		}

		// Token: 0x06010248 RID: 66120 RVA: 0x0039F8EC File Offset: 0x0039DAEC
		internal RadSchedulerContextMenu FindByClientId(string contextMenuClientID)
		{
			foreach (object obj in this)
			{
				RadSchedulerContextMenu radSchedulerContextMenu = (RadSchedulerContextMenu)obj;
				if (radSchedulerContextMenu.ClientID == contextMenuClientID)
				{
					return radSchedulerContextMenu;
				}
			}
			return null;
		}

		/// <summary>
		/// 	Copies the RadSchedulerContextMenu instances stored in the
		/// 	<see cref="T:Telerik.Web.UI.RadSchedulerContextMenuCollection">RadSchedulerContextMenuCollection</see>
		/// 	object to an System.Array object, beginning at the specified index location in the System.Array. 
		/// </summary>
		/// <param name="array">The System.Array to copy the RadSchedulerContextMenu instances to.</param>
		/// <param name="index">The zero-based relative index in array where copying begins</param>
		// Token: 0x06010249 RID: 66121 RVA: 0x0039F950 File Offset: 0x0039DB50
		public void CopyTo(RadSchedulerContextMenu[] array, int index)
		{
			this.List.CopyTo(array, index);
		}

		/// <summary>Appends the specified array of <see cref="T:Telerik.Web.UI.RadSchedulerContextMenu" /> objects to the end of the 
		/// current <see cref="T:Telerik.Web.UI.RadSchedulerContextMenuCollection" />.
		/// </summary>
		/// <param name="contextMenus">
		///     The array of <see cref="T:Telerik.Web.UI.RadSchedulerContextMenu" /> to append to the end of the current 
		/// 	<see cref="T:Telerik.Web.UI.RadSchedulerContextMenuCollection" />.
		/// </param>
		// Token: 0x0601024A RID: 66122 RVA: 0x0039F960 File Offset: 0x0039DB60
		public void AddRange(IEnumerable<RadSchedulerContextMenu> contextMenus)
		{
			foreach (RadSchedulerContextMenu radSchedulerContextMenu in contextMenus)
			{
				this.Add(radSchedulerContextMenu);
			}
		}

		/// <summary>
		/// 	Retrieves the index of a specified RadSchedulerContextMenu object in the collection.
		/// </summary>
		/// <param name="target">The <see cref="T:Telerik.Web.UI.RadSchedulerContextMenu">RadSchedulerContextMenu</see>
		/// 	for which the index is returned.</param>
		/// <returns>The index of the specified <see cref="T:Telerik.Web.UI.RadSchedulerContextMenu">RadSchedulerContextMenu</see>
		/// 	instance. If the <see cref="T:Telerik.Web.UI.RadSchedulerContextMenu">RadSchedulerContextMenu</see> is not
		/// 	currently a member of the collection, it returns -1. </returns>
		// Token: 0x0601024B RID: 66123 RVA: 0x0039F9A8 File Offset: 0x0039DBA8
		public int IndexOf(RadSchedulerContextMenu target)
		{
			return this.List.IndexOf(target);
		}

		/// <summary>
		/// 	Inserts the specified <see cref="T:Telerik.Web.UI.RadSchedulerContextMenu">RadSchedulerContextMenu</see> object
		/// 	to the collection at the specified index location.
		/// </summary>
		/// <param name="index">The location in the array at which to add the <strong>RadSchedulerContextMenu</strong> instance.</param>
		/// <param name="target">The <see cref="T:Telerik.Web.UI.RadSchedulerContextMenu">RadSchedulerContextMenu</see> to add to the collection</param>
		// Token: 0x0601024C RID: 66124 RVA: 0x0039F9B6 File Offset: 0x0039DBB6
		public void Insert(int index, RadSchedulerContextMenu target)
		{
			this.List.Insert(index, target);
		}

		/// <summary>
		/// 	Removes the specified <see cref="T:Telerik.Web.UI.RadSchedulerContextMenu">RadSchedulerContextMenu</see>
		/// 	from the parent <see cref="T:Telerik.Web.UI.RadScheduler">RadScheduler</see>'s <see cref="T:Telerik.Web.UI.RadSchedulerContextMenuCollection">RadSchedulerContextMenuCollection</see>
		/// 	object. 
		/// </summary>
		/// <param name="target">The <see cref="T:Telerik.Web.UI.RadSchedulerContextMenu">RadSchedulerContextMenu</see> to be removed</param>
		/// <remarks>To remove a control from an index location, use the <see cref="M:Telerik.Web.UI.RadSchedulerContextMenuCollection.RemoveAt(System.Int32)">RemoveAt</see> method.</remarks>
		// Token: 0x0601024D RID: 66125 RVA: 0x0039F9C5 File Offset: 0x0039DBC5
		public void Remove(RadSchedulerContextMenu target)
		{
			this.List.Remove(target);
		}

		/// <summary>
		/// 	Removes a child <see cref="T:Telerik.Web.UI.RadSchedulerContextMenu">RadSchedulerContextMenu</see>, at the
		/// 	specified index location, from the <see cref="T:Telerik.Web.UI.RadSchedulerContextMenuCollection">RadSchedulerContextMenuCollection</see>
		/// 	object. 
		/// </summary>
		/// <param name="index">The ordinal index of the <see cref="T:Telerik.Web.UI.RadSchedulerContextMenu">RadSchedulerContextMenu</see>
		/// 	to be removed from the collection.</param>
		// Token: 0x0601024E RID: 66126 RVA: 0x0039F9D3 File Offset: 0x0039DBD3
		public void RemoveAt(int index)
		{
			this.List.RemoveAt(index);
		}

		// Token: 0x0601024F RID: 66127 RVA: 0x0039F9E1 File Offset: 0x0039DBE1
		protected override void SetDirtyObject(object o)
		{
			((IMarkableStateManager)o).SetDirty();
		}

		// Token: 0x04004911 RID: 18705
		private readonly RadScheduler _scheduler;
	}
}
