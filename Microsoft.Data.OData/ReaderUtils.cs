using System;
using System.Linq;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class with utility methods for reading OData content.
	/// </summary>
	// Token: 0x02000243 RID: 579
	internal static class ReaderUtils
	{
		/// <summary>
		/// Creates a new <see cref="T:Microsoft.Data.OData.ODataEntry" /> instance to return to the user.
		/// </summary>
		/// <returns>The newly created entry.</returns>
		/// <remarks>The method populates the Properties property with an empty read only enumeration.</remarks>
		// Token: 0x06001281 RID: 4737 RVA: 0x00045A58 File Offset: 0x00043C58
		internal static ODataEntry CreateNewEntry()
		{
			return new ODataEntry
			{
				Properties = new ReadOnlyEnumerable<ODataProperty>(),
				AssociationLinks = ReadOnlyEnumerable<ODataAssociationLink>.Empty(),
				Actions = ReadOnlyEnumerable<ODataAction>.Empty(),
				Functions = ReadOnlyEnumerable<ODataFunction>.Empty()
			};
		}

		/// <summary>Checks for duplicate navigation links and if there already is an association link with the same name
		/// sets the association link URL on the navigation link.</summary>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker for the current scope.</param>
		/// <param name="navigationLink">The navigation link to be checked.</param>
		/// <param name="isExpanded">true if the link is expanded, false otherwise.</param>
		/// <param name="isCollection">true if the navigation link is a collection, false if it's a singleton or null if we don't know.</param>
		// Token: 0x06001282 RID: 4738 RVA: 0x00045A98 File Offset: 0x00043C98
		internal static void CheckForDuplicateNavigationLinkNameAndSetAssociationLink(DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, ODataNavigationLink navigationLink, bool isExpanded, bool? isCollection)
		{
			ODataAssociationLink odataAssociationLink = duplicatePropertyNamesChecker.CheckForDuplicatePropertyNames(navigationLink, isExpanded, isCollection);
			if (odataAssociationLink != null && odataAssociationLink.Url != null && navigationLink.AssociationLinkUrl == null)
			{
				navigationLink.AssociationLinkUrl = odataAssociationLink.Url;
			}
		}

		/// <summary>Checks that for duplicate association links and if there already is a navigation link with the same name
		/// sets the association link URL on that navigation link.</summary>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker for the current scope.</param>
		/// <param name="associationLink">The association link to be checked.</param>
		// Token: 0x06001283 RID: 4739 RVA: 0x00045ADC File Offset: 0x00043CDC
		internal static void CheckForDuplicateAssociationLinkAndUpdateNavigationLink(DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, ODataAssociationLink associationLink)
		{
			ODataNavigationLink odataNavigationLink = duplicatePropertyNamesChecker.CheckForDuplicateAssociationLinkNames(associationLink);
			if (odataNavigationLink != null && odataNavigationLink.AssociationLinkUrl == null && associationLink.Url != null)
			{
				odataNavigationLink.AssociationLinkUrl = associationLink.Url;
			}
		}

		/// <summary>
		/// Adds an association link to an entry.
		/// </summary>
		/// <param name="entry">The entry to get or create the association link for.</param>
		/// <param name="navigationProperty">The navigation property to get or create the association link for.</param>
		/// <returns>The association link that we either retrieved or created for the <paramref name="navigationProperty" />.</returns>
		// Token: 0x06001284 RID: 4740 RVA: 0x00045B3C File Offset: 0x00043D3C
		internal static ODataAssociationLink GetOrCreateAssociationLinkForNavigationProperty(ODataEntry entry, IEdmNavigationProperty navigationProperty)
		{
			ODataAssociationLink odataAssociationLink = entry.AssociationLinks.FirstOrDefault<ODataAssociationLink>((ODataAssociationLink al) => al.Name == navigationProperty.Name);
			if (odataAssociationLink == null)
			{
				odataAssociationLink = new ODataAssociationLink
				{
					Name = navigationProperty.Name
				};
				entry.AddAssociationLink(odataAssociationLink);
			}
			return odataAssociationLink;
		}

		/// <summary>
		/// Returns true if the specified <paramref name="flag" /> is set in the <paramref name="undeclaredPropertyBehaviorKinds" />.
		/// </summary>
		/// <param name="undeclaredPropertyBehaviorKinds">The value of the setting to test.</param>
		/// <param name="flag">The flag to test.</param>
		/// <returns>true if the flas is present, flase otherwise.</returns>
		// Token: 0x06001285 RID: 4741 RVA: 0x00045B92 File Offset: 0x00043D92
		internal static bool HasFlag(this ODataUndeclaredPropertyBehaviorKinds undeclaredPropertyBehaviorKinds, ODataUndeclaredPropertyBehaviorKinds flag)
		{
			return (undeclaredPropertyBehaviorKinds & flag) == flag;
		}

		/// <summary>
		/// Gets the expected property name from the specified property or function import.
		/// </summary>
		/// <param name="expectedProperty">The <see cref="T:Microsoft.Data.Edm.IEdmProperty" /> to get the expected property name for (or null if none is specified).</param>
		/// <returns>The expected name of the property to be read from the payload.</returns>
		// Token: 0x06001286 RID: 4742 RVA: 0x00045B9A File Offset: 0x00043D9A
		internal static string GetExpectedPropertyName(IEdmStructuralProperty expectedProperty)
		{
			if (expectedProperty == null)
			{
				return null;
			}
			return expectedProperty.Name;
		}
	}
}
