using System;

namespace Telerik.Web.UI.PivotGrid.Core
{
	// Token: 0x02000681 RID: 1665
	internal interface IDescriptionsReferencing
	{
		/// <summary>
		/// Try to find where did your description indices go using the <paramref name="map" /> generated due to a change in the <see cref="T:Telerik.Web.UI.PivotGrid.Core.IPivotSettings" />.
		/// </summary>
		/// <param name="map">A map that tracks the description index changes.</param>
		/// <returns>
		/// True if tracking is fine.
		/// False to indicate a missing description or index error leading the <see cref="T:Telerik.Web.UI.PivotGrid.Core.IDescriptionsReferencing" /> to unusable state.
		/// Please note that if you return false parents may set the property holding this instance to null, to a default value or to reset the instance settings.
		/// </returns>
		// Token: 0x06003CB2 RID: 15538
		bool TrackDescriptions(IDescriptionIndexMap map);
	}
}
