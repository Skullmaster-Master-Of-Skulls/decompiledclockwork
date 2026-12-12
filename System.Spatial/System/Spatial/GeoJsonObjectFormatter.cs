using System;
using System.Collections.Generic;

namespace System.Spatial
{
	/// <summary>Represents a formatter for Json object.</summary>
	// Token: 0x02000003 RID: 3
	public abstract class GeoJsonObjectFormatter
	{
		/// <summary>Creates the implementation of the formatter.</summary>
		/// <returns>The created <see cref="T:System.Spatial.GeoJsonObjectFormatter" /> implementation.</returns>
		// Token: 0x06000027 RID: 39 RVA: 0x000023AC File Offset: 0x000005AC
		public static GeoJsonObjectFormatter Create()
		{
			return SpatialImplementation.CurrentImplementation.CreateGeoJsonObjectFormatter();
		}

		/// <summary>Reads from the source.</summary>
		/// <returns>The <see cref="T:System.Spatial.GeoJsonObjectFormatter" /> object that was read.</returns>
		/// <param name="source">The source json object.</param>
		/// <typeparam name="T">The spatial type to read.</typeparam>
		// Token: 0x06000028 RID: 40
		public abstract T Read<T>(IDictionary<string, object> source) where T : class, ISpatial;

		/// <summary>Converts spatial value to a Json object.</summary>
		/// <returns>The json object.</returns>
		/// <param name="value">The spatial value.</param>
		// Token: 0x06000029 RID: 41
		public abstract IDictionary<string, object> Write(ISpatial value);
	}
}
