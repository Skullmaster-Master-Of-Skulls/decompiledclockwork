using System;
using System.ComponentModel;
using System.Web.UI;

namespace Telerik.Web.UI
{
	/// <summary>
	///     A collection of <see cref="T:Telerik.Web.UI.RadPageView">RadPageView</see> objects in a
	///     <see cref="T:Telerik.Web.UI.RadMultiPage">RadMultiPage</see> control.
	/// </summary>
	/// <remarks>
	/// 	The <strong>RadPageViewCollection</strong> class represents a collection of
	///     <strong>RadPageView</strong> objects.
	/// 	<list type="bullet">
	/// 		<item>
	///             Use the <see cref="P:Telerik.Web.UI.RadPageViewCollection.Item(System.Int32)">indexer</see> to programmatically retrieve a
	///             single RadPageView from the collection, using array notation.
	///         </item>
	/// 		<item>
	///             Use the <strong>Count</strong> property to determine the total
	///             number of RadPageView controls in the collection.
	///         </item>
	/// 		<item>
	///             Use the <see cref="M:Telerik.Web.UI.RadPageViewCollection.Add(Telerik.Web.UI.RadPageView)">Add</see> method to add RadPageView controls to the collection.
	///         </item>
	/// 		<item>
	///             Use the <see cref="M:Telerik.Web.UI.RadPageViewCollection.Remove(Telerik.Web.UI.RadPageView)">Remove</see> method to remove RadPageView controls from the
	///             collection.
	///         </item>
	/// 	</list>
	/// </remarks>
	/// <moduleiscollection />
	// Token: 0x02001AD8 RID: 6872
	public class RadPageViewCollection : ControlCollection
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Telerik.Web.UI.RadPageViewCollection" /> class.
		/// </summary>
		/// <param name="multiPage">The owner of the collection.</param>
		// Token: 0x06010A11 RID: 68113 RVA: 0x003B5B73 File Offset: 0x003B3D73
		public RadPageViewCollection(RadMultiPage multiPage)
			: base(multiPage)
		{
		}

		/// <summary>
		/// 	Appends the specified <see cref="T:Telerik.Web.UI.RadPageView">RadPageView</see> to the collection.
		/// </summary>
		/// <param name="pageView">
		/// 	The <see cref="T:Telerik.Web.UI.RadPageView">RadPageView</see> to append to the collection.
		/// </param>
		// Token: 0x06010A12 RID: 68114 RVA: 0x003B5B7C File Offset: 0x003B3D7C
		public void Add(RadPageView pageView)
		{
			base.Add(pageView);
		}

		/// <summary>
		/// Inserts the specified <see cref="T:Telerik.Web.UI.RadPageView">RadPageView</see> object in the current 
		/// <see cref="T:Telerik.Web.UI.RadPageViewCollection">RadPageViewCollection</see> at the specified index location.
		/// </summary>
		/// <param name="index">The zero-based index location at which to insert the <see cref="T:Telerik.Web.UI.RadPageView">RadPageView</see>.</param>
		/// <param name="pageView">The <see cref="T:Telerik.Web.UI.RadPageView">RadPageView</see> to insert.</param>
		// Token: 0x06010A13 RID: 68115 RVA: 0x003B5B85 File Offset: 0x003B3D85
		public void Insert(int index, RadPageView pageView)
		{
			base.AddAt(index, pageView);
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x06010A14 RID: 68116 RVA: 0x003B5B90 File Offset: 0x003B3D90
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override void Add(Control child)
		{
			RadPageView radPageView = child as RadPageView;
			if (radPageView == null)
			{
				throw new ArgumentException("RadPageViewCollection must contain RadPageView objects");
			}
			this.Add(radPageView);
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x06010A15 RID: 68117 RVA: 0x003B5BBC File Offset: 0x003B3DBC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override void AddAt(int index, Control child)
		{
			RadPageView radPageView = child as RadPageView;
			if (radPageView == null)
			{
				throw new ArgumentException("RadPageViewCollection must contain RadPageView objects");
			}
			this.Insert(index, radPageView);
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x06010A16 RID: 68118 RVA: 0x003B5BE6 File Offset: 0x003B3DE6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int IndexOf(Control value)
		{
			return base.IndexOf(value);
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x06010A17 RID: 68119 RVA: 0x003B5BEF File Offset: 0x003B3DEF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override void Remove(Control value)
		{
			base.Remove(value);
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x06010A18 RID: 68120 RVA: 0x003B5BF8 File Offset: 0x003B3DF8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Contains(Control c)
		{
			return base.Contains(c);
		}

		/// <summary>
		/// 	Removes the specified <see cref="T:Telerik.Web.UI.RadPageView">RadPageView</see> from the collection.
		/// </summary>
		/// <param name="pageView">
		/// 	The <see cref="T:Telerik.Web.UI.RadPageView">RadPageView</see> to remove from the collection.
		/// </param>
		// Token: 0x06010A19 RID: 68121 RVA: 0x003B5C01 File Offset: 0x003B3E01
		public void Remove(RadPageView pageView)
		{
			base.Remove(pageView);
		}

		/// <summary>
		///     Determines the index of the specified <see cref="T:Telerik.Web.UI.RadPageView">RadPageView</see> in the collection.
		/// </summary>
		/// <returns>
		/// 	The zero-based index position of the specified <see cref="T:Telerik.Web.UI.RadPageView">RadPageView</see> in the
		/// 	collection. If the specified <see cref="T:Telerik.Web.UI.RadPageView">RadPageView</see> is not found in the collection -1 is returned.
		/// </returns>
		/// <param name="pageView">
		/// 	A <see cref="T:Telerik.Web.UI.RadPageView">RadPageView</see> to search for in the collection.
		/// </param>
		// Token: 0x06010A1A RID: 68122 RVA: 0x003B5C0A File Offset: 0x003B3E0A
		public int IndexOf(RadPageView pageView)
		{
			return base.IndexOf(pageView);
		}

		/// <summary>
		///     Gets the <see cref="T:Telerik.Web.UI.RadPageView">RadPageView</see> at the specified index in the
		///     collection.
		/// </summary>
		/// <remarks>
		/// 	Use this indexer to get a <see cref="T:Telerik.Web.UI.RadPageView">RadPageView</see> from the collection at
		///     the specified index, using array notation.
		/// </remarks>
		/// <param name="index">
		/// 	The zero-based index of the <see cref="T:Telerik.Web.UI.RadPageView">RadPageView</see> to retrieve from the
		/// 	collection.
		/// </param>
		// Token: 0x170050DA RID: 20698
		public RadPageView this[int index]
		{
			get
			{
				return base[index] as RadPageView;
			}
		}
	}
}
