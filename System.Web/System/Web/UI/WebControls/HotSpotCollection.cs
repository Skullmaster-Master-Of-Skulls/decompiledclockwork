using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a collection of <see cref="T:System.Web.UI.WebControls.HotSpot" /> objects inside an <see cref="T:System.Web.UI.WebControls.ImageMap" /> control. This class cannot be inherited.</summary>
	// Token: 0x02000432 RID: 1074
	[Editor("System.Web.UI.Design.WebControls.HotSpotCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	public sealed class HotSpotCollection : StateManagedCollection
	{
		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.HotSpot" /> object at the specified index in the <see cref="T:System.Web.UI.WebControls.HotSpotCollection" /> collection.</summary>
		/// <param name="index">The ordinal index value that specifies the location of the <see cref="T:System.Web.UI.WebControls.HotSpot" /> object in the collection. </param>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.HotSpot" /> object at the specified index in the <see cref="T:System.Web.UI.WebControls.HotSpotCollection" /> collection.</returns>
		// Token: 0x17000F17 RID: 3863
		public HotSpot this[int index]
		{
			get
			{
				return (HotSpot)((IList)this)[index];
			}
		}

		/// <summary>Appends a specified <see cref="T:System.Web.UI.WebControls.HotSpot" /> object to the end of the <see cref="T:System.Web.UI.WebControls.HotSpotCollection" /> collection.</summary>
		/// <param name="spot">The <see cref="T:System.Web.UI.WebControls.HotSpot" /> object to append to the collection. </param>
		/// <returns>The index at which the object was added to the collection.</returns>
		// Token: 0x06003419 RID: 13337 RVA: 0x000A9915 File Offset: 0x000A7B15
		public int Add(HotSpot spot)
		{
			return ((IList)this).Add(spot);
		}

		// Token: 0x0600341A RID: 13338 RVA: 0x000A991E File Offset: 0x000A7B1E
		protected override object CreateKnownType(int index)
		{
			switch (index)
			{
			case 0:
				return new CircleHotSpot();
			case 1:
				return new RectangleHotSpot();
			case 2:
				return new PolygonHotSpot();
			default:
				throw new ArgumentOutOfRangeException(SR.GetString("HotSpotCollection_InvalidTypeIndex"));
			}
		}

		// Token: 0x0600341B RID: 13339 RVA: 0x000A9955 File Offset: 0x000A7B55
		protected override Type[] GetKnownTypes()
		{
			return HotSpotCollection.knownTypes;
		}

		/// <summary>Inserts a specified <see cref="T:System.Web.UI.WebControls.HotSpot" /> object into the <see cref="T:System.Web.UI.WebControls.HotSpotCollection" /> collection at the specified index location.</summary>
		/// <param name="index">The array index at which to add the <see cref="T:System.Web.UI.WebControls.HotSpot" /> object. </param>
		/// <param name="spot">The <see cref="T:System.Web.UI.WebControls.HotSpot" /> object to add to the collection. </param>
		// Token: 0x0600341C RID: 13340 RVA: 0x00095B22 File Offset: 0x00093D22
		public void Insert(int index, HotSpot spot)
		{
			((IList)this).Insert(index, spot);
		}

		// Token: 0x0600341D RID: 13341 RVA: 0x000A995C File Offset: 0x000A7B5C
		protected override void OnValidate(object o)
		{
			base.OnValidate(o);
			if (!(o is HotSpot))
			{
				throw new ArgumentException(SR.GetString("HotSpotCollection_InvalidType"));
			}
		}

		/// <summary>Removes the specified <see cref="T:System.Web.UI.WebControls.HotSpot" /> object from the <see cref="T:System.Web.UI.WebControls.HotSpotCollection" /> collection.</summary>
		/// <param name="spot">The <see cref="T:System.Web.UI.WebControls.HotSpot" /> object to remove from the collection. </param>
		// Token: 0x0600341E RID: 13342 RVA: 0x00095BD9 File Offset: 0x00093DD9
		public void Remove(HotSpot spot)
		{
			((IList)this).Remove(spot);
		}

		/// <summary>Removes the <see cref="T:System.Web.UI.WebControls.HotSpot" /> object at the specified index location from the collection.</summary>
		/// <param name="index">The array index from which to remove the <see cref="T:System.Web.UI.WebControls.HotSpot" /> object. </param>
		// Token: 0x0600341F RID: 13343 RVA: 0x00095BD0 File Offset: 0x00093DD0
		public void RemoveAt(int index)
		{
			((IList)this).RemoveAt(index);
		}

		// Token: 0x06003420 RID: 13344 RVA: 0x000A997D File Offset: 0x000A7B7D
		protected override void SetDirtyObject(object o)
		{
			((HotSpot)o).SetDirty();
		}

		// Token: 0x0400218D RID: 8589
		private static readonly Type[] knownTypes = new Type[]
		{
			typeof(CircleHotSpot),
			typeof(RectangleHotSpot),
			typeof(PolygonHotSpot)
		};
	}
}
