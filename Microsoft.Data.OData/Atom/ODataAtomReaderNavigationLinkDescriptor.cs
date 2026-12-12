using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Instance of this class describes a navigation link when it's found in the payload.
	/// </summary>
	// Token: 0x020000FC RID: 252
	internal sealed class ODataAtomReaderNavigationLinkDescriptor
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="navigationLink">The navigation link.</param>
		/// <param name="navigationProperty">The navigation property for the link, if it's available.</param>
		// Token: 0x060006BA RID: 1722 RVA: 0x00017E07 File Offset: 0x00016007
		internal ODataAtomReaderNavigationLinkDescriptor(ODataNavigationLink navigationLink, IEdmNavigationProperty navigationProperty)
		{
			this.navigationLink = navigationLink;
			this.navigationProperty = navigationProperty;
		}

		/// <summary>The navigation link.</summary>
		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060006BB RID: 1723 RVA: 0x00017E1D File Offset: 0x0001601D
		internal ODataNavigationLink NavigationLink
		{
			get
			{
				return this.navigationLink;
			}
		}

		/// <summary>The navigation property for the link, if it's available.</summary>
		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060006BC RID: 1724 RVA: 0x00017E25 File Offset: 0x00016025
		internal IEdmNavigationProperty NavigationProperty
		{
			get
			{
				return this.navigationProperty;
			}
		}

		/// <summary>The navigation link.</summary>
		// Token: 0x04000297 RID: 663
		private ODataNavigationLink navigationLink;

		/// <summary>The navigation property for the link, is it's available.</summary>
		// Token: 0x04000298 RID: 664
		private IEdmNavigationProperty navigationProperty;
	}
}
