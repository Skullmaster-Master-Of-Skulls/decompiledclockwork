using System;
using Telerik.Web.Apoc.Fo;
using Telerik.Web.Apoc.Layout;

namespace Telerik.Web.Apoc.Extensions
{
	/// base class for extension objects
	// Token: 0x02001396 RID: 5014
	internal abstract class ExtensionObj : FObj
	{
		/// @param parent the parent formatting object
		/// @param propertyList the explicit properties of this object
		// Token: 0x0600D0EC RID: 53484 RVA: 0x002E3F4D File Offset: 0x002E214D
		public ExtensionObj(FObj parent, PropertyList propertyList)
			: base(parent, propertyList)
		{
		}

		/// Called for extensions within a page sequence or flow. These extensions
		/// are allowed to generate visible areas within the layout.
		///
		///
		/// @param area
		// Token: 0x0600D0ED RID: 53485 RVA: 0x002E3F58 File Offset: 0x002E2158
		public override Status Layout(Area area)
		{
			ExtensionArea extensionArea = new ExtensionArea(this);
			area.addChild(extensionArea);
			return new Status(1);
		}

		/// Called for root extensions. Root extensions aren't allowed to generate
		/// any visible areas. They are used for extra items that don't show up in
		/// the page layout itself. For example: pdf outlines
		///
		/// @param areaTree
		// Token: 0x0600D0EE RID: 53486 RVA: 0x002E3F79 File Offset: 0x002E2179
		public void Format(AreaTree areaTree)
		{
			new ExtensionArea(this);
			areaTree.addExtension(this);
		}
	}
}
