using System;

namespace System.Spatial
{
	/// <summary>
	/// Class responsible for knowing how to perform operations for a particular implemenation of Spatial types
	/// </summary>
	// Token: 0x02000043 RID: 67
	public abstract class SpatialOperations
	{
		/// <summary>Indicates the Geometry Distance.</summary>
		/// <returns>The operation result.</returns>
		/// <param name="operand1">The Operand 1.</param>
		/// <param name="operand2">The Operand 2.</param>
		// Token: 0x060001BB RID: 443 RVA: 0x00005217 File Offset: 0x00003417
		public virtual double Distance(Geometry operand1, Geometry operand2)
		{
			throw new NotImplementedException();
		}

		/// <summary>Indicates a Geography Distance.</summary>
		/// <returns>The operation result.</returns>
		/// <param name="operand1">The Operand 1.</param>
		/// <param name="operand2">The Operand 2.</param>
		// Token: 0x060001BC RID: 444 RVA: 0x0000521E File Offset: 0x0000341E
		public virtual double Distance(Geography operand1, Geography operand2)
		{
			throw new NotImplementedException();
		}

		/// <summary>Indicates the Geometry LineString's length.</summary>
		/// <returns>The operation result.</returns>
		/// <param name="operand">The Operand.</param>
		// Token: 0x060001BD RID: 445 RVA: 0x00005225 File Offset: 0x00003425
		public virtual double Length(Geometry operand)
		{
			throw new NotImplementedException();
		}

		/// <summary>Indicates a Geography LineString's length.</summary>
		/// <returns>The operation result.</returns>
		/// <param name="operand">The Operand.</param>
		// Token: 0x060001BE RID: 446 RVA: 0x0000522C File Offset: 0x0000342C
		public virtual double Length(Geography operand)
		{
			throw new NotImplementedException();
		}

		/// <summary>Indicates the Geometry Intersects() method.</summary>
		/// <returns>The operation result.</returns>
		/// <param name="operand1">The Operand 1, point.</param>
		/// <param name="operand2">The Operand 2, polygon.</param>
		// Token: 0x060001BF RID: 447 RVA: 0x00005233 File Offset: 0x00003433
		public virtual bool Intersects(Geometry operand1, Geometry operand2)
		{
			throw new NotImplementedException();
		}

		/// <summary>Indicates a Geography Intersects() method.</summary>
		/// <returns>The operation result.</returns>
		/// <param name="operand1">The Operand 1, point.</param>
		/// <param name="operand2">The Operand 2, polygon.</param>
		// Token: 0x060001C0 RID: 448 RVA: 0x0000523A File Offset: 0x0000343A
		public virtual bool Intersects(Geography operand1, Geography operand2)
		{
			throw new NotImplementedException();
		}
	}
}
