using System;
using System.Configuration.Provider;
using System.DirectoryServices;

namespace System.Web.Security
{
	// Token: 0x020005C8 RID: 1480
	internal static class PropertyManager
	{
		// Token: 0x06004B32 RID: 19250 RVA: 0x000FED58 File Offset: 0x000FCF58
		public static object GetPropertyValue(DirectoryEntry directoryEntry, string propertyName)
		{
			if (directoryEntry.Properties[propertyName].Count != 0)
			{
				return directoryEntry.Properties[propertyName].Value;
			}
			if (directoryEntry.Properties["distinguishedName"].Count != 0)
			{
				throw new ProviderException(SR.GetString("ADMembership_Property_not_found_on_object", new object[]
				{
					propertyName,
					(string)directoryEntry.Properties["distinguishedName"].Value
				}));
			}
			throw new ProviderException(SR.GetString("ADMembership_Property_not_found", new object[] { propertyName }));
		}

		// Token: 0x06004B33 RID: 19251 RVA: 0x000FEDF4 File Offset: 0x000FCFF4
		public static object GetSearchResultPropertyValue(SearchResult res, string propertyName)
		{
			ResultPropertyValueCollection resultPropertyValueCollection = res.Properties[propertyName];
			if (resultPropertyValueCollection == null || resultPropertyValueCollection.Count < 1)
			{
				throw new ProviderException(SR.GetString("ADMembership_Property_not_found", new object[] { propertyName }));
			}
			return resultPropertyValueCollection[0];
		}
	}
}
