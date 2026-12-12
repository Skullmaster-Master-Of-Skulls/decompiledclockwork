using System;
using Microsoft.Data.Spatial;

namespace System.Spatial
{
	/// <summary>
	/// Class responsible for knowing how to create the Geography and Geometry builders for 
	/// a particular implemenation of Spatial types
	/// </summary>
	// Token: 0x02000042 RID: 66
	public abstract class SpatialImplementation
	{
		/// <summary> Returns an instance of SpatialImplementation that is currently being used. </summary>
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060001AE RID: 430 RVA: 0x000051D0 File Offset: 0x000033D0
		// (set) Token: 0x060001AF RID: 431 RVA: 0x000051D7 File Offset: 0x000033D7
		public static SpatialImplementation CurrentImplementation
		{
			get
			{
				return SpatialImplementation.spatialImplementation;
			}
			internal set
			{
				SpatialImplementation.spatialImplementation = value;
			}
		}

		/// <summary>Gets or sets the Spatial operations implementation.</summary>
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060001B0 RID: 432
		// (set) Token: 0x060001B1 RID: 433
		public abstract SpatialOperations Operations { get; set; }

		/// <summary> Creates a SpatialBuilder for this implementation.</summary>
		/// <returns>The SpatialBuilder created.</returns>
		// Token: 0x060001B2 RID: 434
		public abstract SpatialBuilder CreateBuilder();

		/// <summary> Creates a Formatter for Json Object.</summary>
		/// <returns>The JsonObjectFormatter created.</returns>
		// Token: 0x060001B3 RID: 435
		public abstract GeoJsonObjectFormatter CreateGeoJsonObjectFormatter();

		/// <summary> Creates a GmlFormatter for this implementation.</summary>
		/// <returns>The GmlFormatter created.</returns>
		// Token: 0x060001B4 RID: 436
		public abstract GmlFormatter CreateGmlFormatter();

		/// <summary> Creates a WellKnownTextSqlFormatter for this implementation.</summary>
		/// <returns>The WellKnownTextSqlFormatter created.</returns>
		// Token: 0x060001B5 RID: 437
		public abstract WellKnownTextSqlFormatter CreateWellKnownTextSqlFormatter();

		/// <summary> Creates a WellKnownTextSqlFormatter for this implementation.</summary>
		/// <returns>The WellKnownTextSqlFormatter created.</returns>
		/// <param name="allowOnlyTwoDimensions">Controls the writing and reading of the Z and M dimension.</param>
		// Token: 0x060001B6 RID: 438
		public abstract WellKnownTextSqlFormatter CreateWellKnownTextSqlFormatter(bool allowOnlyTwoDimensions);

		/// <summary> Creates a spatial Validator.</summary>
		/// <returns>The SpatialValidator created.</returns>
		// Token: 0x060001B7 RID: 439
		public abstract SpatialPipeline CreateValidator();

		/// <summary>
		/// This method throws if the operations instance is null. It returns a non-null operations implementation.
		/// </summary>
		/// <returns>a SpatialOperations implementation.</returns>
		// Token: 0x060001B8 RID: 440 RVA: 0x000051E0 File Offset: 0x000033E0
		internal SpatialOperations VerifyAndGetNonNullOperations()
		{
			SpatialOperations operations = this.Operations;
			if (operations == null)
			{
				throw new NotImplementedException(Strings.SpatialImplementation_NoRegisteredOperations);
			}
			return operations;
		}

		/// <summary>Default Spatial Implementation.</summary>
		// Token: 0x04000040 RID: 64
		private static SpatialImplementation spatialImplementation = new DataServicesSpatialImplementation();
	}
}
