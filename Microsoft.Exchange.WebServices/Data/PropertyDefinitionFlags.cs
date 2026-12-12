using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines how a complex property behaves.
	/// </summary>
	// Token: 0x0200022E RID: 558
	[Flags]
	internal enum PropertyDefinitionFlags
	{
		/// <summary>
		/// No specific behavior.
		/// </summary>
		// Token: 0x04000F32 RID: 3890
		None = 0,
		/// <summary>
		/// The property is automatically instantiated when it is read.
		/// </summary>
		// Token: 0x04000F33 RID: 3891
		AutoInstantiateOnRead = 1,
		/// <summary>
		/// The existing instance of the property is reusable. 
		/// </summary>
		// Token: 0x04000F34 RID: 3892
		ReuseInstance = 2,
		/// <summary>
		/// The property can be set.
		/// </summary>
		// Token: 0x04000F35 RID: 3893
		CanSet = 4,
		/// <summary>
		/// The property can be updated.
		/// </summary>
		// Token: 0x04000F36 RID: 3894
		CanUpdate = 8,
		/// <summary>
		/// The property can be deleted.
		/// </summary>
		// Token: 0x04000F37 RID: 3895
		CanDelete = 16,
		/// <summary>
		/// The property can be searched.
		/// </summary>
		// Token: 0x04000F38 RID: 3896
		CanFind = 32,
		/// <summary>
		/// The property must be loaded explicitly
		/// </summary>
		// Token: 0x04000F39 RID: 3897
		MustBeExplicitlyLoaded = 64,
		/// <summary>
		/// Only meaningful for "collection" property. With this flag, the item in the collection gets updated, 
		/// instead of creating and adding new items to the collection.
		/// Should be used together with the ReuseInstance flag.
		/// </summary>
		// Token: 0x04000F3A RID: 3898
		UpdateCollectionItems = 128
	}
}
