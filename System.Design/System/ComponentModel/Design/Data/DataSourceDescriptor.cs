using System;
using System.Drawing;

namespace System.ComponentModel.Design.Data
{
	/// <summary>Implements the basic functionality required by a single data source at the <see langword="EnvDTE.Project" /> level.</summary>
	// Token: 0x020001F6 RID: 502
	public abstract class DataSourceDescriptor
	{
		/// <summary>When overridden in a derived class, gets the name of the data source.</summary>
		/// <returns>The name of the data source.</returns>
		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06001304 RID: 4868
		public abstract string Name { get; }

		/// <summary>When overridden in a derived class, closes this stream and the underlying stream gets the <see cref="T:System.Drawing.Bitmap" /> image that represents the data source.</summary>
		/// <returns>A <see cref="T:System.Drawing.Bitmap" /> image that represents the data source.</returns>
		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06001305 RID: 4869
		public abstract Bitmap Image { get; }

		/// <summary>When overridden in a derived class, gets the fully qualified type name of the data source.</summary>
		/// <returns>The fully qualified type name of the data source.</returns>
		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06001306 RID: 4870
		public abstract string TypeName { get; }

		/// <summary>When overridden in a derived class, gets the value indicating whether the data source is designable.</summary>
		/// <returns>
		///   <see langword="true" /> if the data source is designable; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06001307 RID: 4871
		public abstract bool IsDesignable { get; }
	}
}
