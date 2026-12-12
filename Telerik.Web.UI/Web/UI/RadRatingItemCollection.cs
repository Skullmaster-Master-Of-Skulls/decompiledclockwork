using System;

namespace Telerik.Web.UI
{
	/// <summary>
	///     A collection of <see cref="T:Telerik.Web.UI.RadRatingItem">RadRatingItem</see> objects in a
	///     <see cref="T:Telerik.Web.UI.RadRating">RadRating</see> control.
	/// </summary>
	/// <remarks>
	/// 	The <strong>RadRatingItemCollection</strong> class represents a collection of
	///     <strong>RadRatingItem</strong> objects.
	/// 	<list type="bullet">
	/// 		<item>
	///             Use the indexer to programmatically retrieve a
	///             single RadRatingItem from the collection, using array notation.
	///         </item>
	/// 		<item>
	///             Use the <see cref="P:System.Web.UI.StateManagedCollection.Count">Count</see> property to determine the total
	///             number of rating items in the collection.
	///         </item>
	/// 		<item>
	///             Use the <see cref="M:Telerik.Web.UI.RadRatingItemCollection.Add(System.String)">Add</see> method to add items in the collection.
	///         </item>
	/// 		<item>
	///             Use the <see cref="M:Telerik.Web.StronglyTypedStateManagedCollection`1.Remove(`0)">Remove</see> method to remove items from the
	///             collection.
	///         </item>
	/// 	</list>
	/// </remarks>
	/// <moduleiscollection />
	// Token: 0x020019CF RID: 6607
	public class RadRatingItemCollection : StronglyTypedStateManagedCollection<RadRatingItem>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Telerik.Web.UI.RadRatingItemCollection">RadRatingItemCollection</see> class.
		/// </summary>
		/// <param name="parent">The owner of the collection.</param>
		// Token: 0x0600FF67 RID: 65383 RVA: 0x00395271 File Offset: 0x00393471
		public RadRatingItemCollection(RadRating parent)
		{
			this.Parent = parent;
		}

		// Token: 0x17004D14 RID: 19732
		// (get) Token: 0x0600FF68 RID: 65384 RVA: 0x00395280 File Offset: 0x00393480
		// (set) Token: 0x0600FF69 RID: 65385 RVA: 0x00395288 File Offset: 0x00393488
		internal RadRating Parent
		{
			get
			{
				return this.parent;
			}
			set
			{
				this.parent = value;
			}
		}

		// Token: 0x0600FF6A RID: 65386 RVA: 0x00395294 File Offset: 0x00393494
		public virtual void Add(string imageUrl)
		{
			RadRatingItem radRatingItem = new RadRatingItem(imageUrl);
			this.Add(radRatingItem);
		}

		// Token: 0x0600FF6B RID: 65387 RVA: 0x003952B0 File Offset: 0x003934B0
		public virtual void Add(string imageUrl, string selectedImageUrl)
		{
			RadRatingItem radRatingItem = new RadRatingItem(imageUrl, selectedImageUrl);
			this.Add(radRatingItem);
		}

		// Token: 0x0600FF6C RID: 65388 RVA: 0x003952CC File Offset: 0x003934CC
		public virtual void Add(string imageUrl, string selectedImageUrl, string hoveredImageUrl)
		{
			RadRatingItem radRatingItem = new RadRatingItem(imageUrl, selectedImageUrl, hoveredImageUrl);
			this.Add(radRatingItem);
		}

		// Token: 0x0600FF6D RID: 65389 RVA: 0x003952EC File Offset: 0x003934EC
		public virtual void Add(string imageUrl, string selectedImageUrl, string hoveredImageUrl, string hoveredSelectedImageUrl)
		{
			RadRatingItem radRatingItem = new RadRatingItem(imageUrl, selectedImageUrl, hoveredImageUrl, hoveredSelectedImageUrl);
			this.Add(radRatingItem);
		}

		// Token: 0x0600FF6E RID: 65390 RVA: 0x0039530C File Offset: 0x0039350C
		protected override void OnInsertComplete(int index, object value)
		{
			RadRatingItem radRatingItem = value as RadRatingItem;
			radRatingItem.Owner = this.parent;
			if (this.parent != null)
			{
				this.parent.InitializeItem(radRatingItem);
			}
		}

		// Token: 0x0600FF6F RID: 65391 RVA: 0x00395340 File Offset: 0x00393540
		protected override void OnRemoveComplete(int index, object value)
		{
			((RadRatingItem)value).Owner = null;
		}

		// Token: 0x0600FF70 RID: 65392 RVA: 0x00395350 File Offset: 0x00393550
		protected override void OnClear()
		{
			foreach (object obj in this)
			{
				RadRatingItem radRatingItem = (RadRatingItem)obj;
				radRatingItem.Owner = null;
			}
			base.OnClear();
		}

		// Token: 0x0600FF71 RID: 65393 RVA: 0x003953AC File Offset: 0x003935AC
		protected override void SetDirtyObject(object o)
		{
			((StateManager)o).SetDirty();
		}

		// Token: 0x0400485F RID: 18527
		private RadRating parent;
	}
}
