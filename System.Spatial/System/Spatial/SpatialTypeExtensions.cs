using System;

namespace System.Spatial
{
	/// <summary>Provides a place to add extension methods that work with ISpatial.</summary>
	// Token: 0x02000036 RID: 54
	public static class SpatialTypeExtensions
	{
		/// <summary> Allows the delegation of the call to the proper type (geography or Geometry).</summary>
		/// <param name="shape">The instance that will have SendTo called.</param>
		/// <param name="destination">The pipeline that the instance will be sent to.</param>
		// Token: 0x0600016A RID: 362 RVA: 0x00004488 File Offset: 0x00002688
		public static void SendTo(this ISpatial shape, SpatialPipeline destination)
		{
			if (shape == null)
			{
				return;
			}
			if (shape.GetType().IsSubclassOf(typeof(Geometry)))
			{
				((Geometry)shape).SendTo(destination);
				return;
			}
			((Geography)shape).SendTo(destination);
		}
	}
}
