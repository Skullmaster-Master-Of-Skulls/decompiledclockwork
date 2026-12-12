using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Helper class to verify that all items of a collection are of the same kind and type.
	/// </summary>
	/// <remarks>This class is only used if no expected item type is specified for the collection; 
	/// otherwise all items are already validated against the expected item type.</remarks>
	// Token: 0x020001BF RID: 447
	internal sealed class FeedWithoutExpectedTypeValidator
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		// Token: 0x06000DE2 RID: 3554 RVA: 0x00030904 File Offset: 0x0002EB04
		internal FeedWithoutExpectedTypeValidator()
		{
		}

		/// <summary>
		/// Validates the type of an entry in a top-level feed.
		/// </summary>
		/// <param name="entityType">The type of the entry.</param>
		// Token: 0x06000DE3 RID: 3555 RVA: 0x0003090C File Offset: 0x0002EB0C
		internal void ValidateEntry(IEdmEntityType entityType)
		{
			if (this.itemType == null)
			{
				this.itemType = entityType;
			}
			if (this.itemType.IsEquivalentTo(entityType))
			{
				return;
			}
			IEdmType commonBaseType = this.itemType.GetCommonBaseType(entityType);
			if (commonBaseType == null)
			{
				throw new ODataException(Strings.FeedWithoutExpectedTypeValidator_IncompatibleTypes(entityType.ODataFullName(), this.itemType.ODataFullName()));
			}
			this.itemType = (IEdmEntityType)commonBaseType;
		}

		/// <summary>
		/// The base type for all entries in the feed.
		/// </summary>
		// Token: 0x040004AC RID: 1196
		private IEdmEntityType itemType;
	}
}
