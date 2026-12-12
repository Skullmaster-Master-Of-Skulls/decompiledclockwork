using System;

namespace System.Data.Services.Client
{
	/// <summary>Determines whether changes that are made to a <see cref="T:System.Data.Services.Client.DataServiceCollection`1" /> are tracked.</summary>
	// Token: 0x020000F4 RID: 244
	public enum TrackingMode
	{
		/// <summary>The collection should not track changes.</summary>
		// Token: 0x040004D7 RID: 1239
		None,
		/// <summary>The collection should automatically track changes to the entities
		/// in the collection.</summary>
		// Token: 0x040004D8 RID: 1240
		AutoChangeTracking
	}
}
