using System;
using System.Drawing;

namespace System.ComponentModel.Design.Data
{
	/// <summary>Implements the basic functionality required by a single data source at the <see langword="EnvDTE.Project" /> level.</summary>
	// Token: 0x020001F8 RID: 504
	public abstract class DataSourceGroup
	{
		/// <summary>When overridden in a derived class, gets the name of the group.</summary>
		/// <returns>The name of the group.</returns>
		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06001312 RID: 4882
		public abstract string Name { get; }

		/// <summary>When overridden in a derived class, gets the <see cref="T:System.Drawing.Bitmap" /> image that represents the group.</summary>
		/// <returns>A <see cref="T:System.Drawing.Bitmap" /> image that represents the group.</returns>
		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06001313 RID: 4883
		public abstract Bitmap Image { get; }

		/// <summary>When overridden in a derived class, gets the collection of descriptors for the data sources in this group.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.Design.Data.DataSourceDescriptorCollection" /> that represents the collection of descriptors for the data sources in this group.</returns>
		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06001314 RID: 4884
		public abstract DataSourceDescriptorCollection DataSources { get; }

		/// <summary>When overridden in a derived class, gets the value indicating whether this group is the default group.</summary>
		/// <returns>
		///   <see langword="true" /> if this group is the default group; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06001315 RID: 4885
		public abstract bool IsDefault { get; }
	}
}
