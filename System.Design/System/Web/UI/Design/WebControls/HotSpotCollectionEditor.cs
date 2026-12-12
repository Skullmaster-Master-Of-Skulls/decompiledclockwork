using System;
using System.ComponentModel.Design;
using System.Web.UI.WebControls;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides a component editor for <see cref="T:System.Web.UI.WebControls.HotSpotCollection" /> objects in an <see cref="T:System.Web.UI.WebControls.ImageMap" /> or a similar control.</summary>
	// Token: 0x020000D2 RID: 210
	public class HotSpotCollectionEditor : CollectionEditor
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.WebControls.HotSpotCollectionEditor" /> class.</summary>
		/// <param name="type">The type of the collection to edit.</param>
		// Token: 0x0600072E RID: 1838 RVA: 0x00023ABB File Offset: 0x00021CBB
		public HotSpotCollectionEditor(Type type)
			: base(type)
		{
		}

		/// <summary>Gets a value indicating whether multiple <see cref="T:System.Web.UI.WebControls.HotSpot" /> collection elements can be selected at one time.</summary>
		/// <returns>Always <see langword="false" />.</returns>
		// Token: 0x0600072F RID: 1839 RVA: 0x0000445B File Offset: 0x0000265B
		protected override bool CanSelectMultipleInstances()
		{
			return false;
		}

		/// <summary>Gets the multiple data types that the collection editor can create.</summary>
		/// <returns>A type array of the data types the <see cref="T:System.Web.UI.Design.WebControls.HotSpotCollectionEditor" /> can create.</returns>
		// Token: 0x06000730 RID: 1840 RVA: 0x0002796B File Offset: 0x00025B6B
		protected override Type[] CreateNewItemTypes()
		{
			return new Type[]
			{
				typeof(CircleHotSpot),
				typeof(RectangleHotSpot),
				typeof(PolygonHotSpot)
			};
		}

		/// <summary>Gets the Help topic to display for the <see cref="T:System.Web.UI.Design.WebControls.HotSpotCollectionEditor" /> object.</summary>
		/// <returns>A string that specifies the Help topic to display.</returns>
		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000731 RID: 1841 RVA: 0x0002799A File Offset: 0x00025B9A
		protected override string HelpTopic
		{
			get
			{
				return "net.Asp.HotSpot.CollectionEditor";
			}
		}
	}
}
