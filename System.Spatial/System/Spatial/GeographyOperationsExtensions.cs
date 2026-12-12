using System;
using System.Linq;
using Microsoft.Data.Spatial;

namespace System.Spatial
{
	/// <summary>
	///   Extension methods for the Geography operations
	/// </summary>
	// Token: 0x0200003F RID: 63
	public static class GeographyOperationsExtensions
	{
		/// <summary>Determines the distance of the geography.</summary>
		/// <returns>The operation result.</returns>
		/// <param name="operand1">The first operand.</param>
		/// <param name="operand2">The second operand.</param>
		// Token: 0x0600019D RID: 413 RVA: 0x00004D60 File Offset: 0x00002F60
		public static double? Distance(this Geography operand1, Geography operand2)
		{
			return GeographyOperationsExtensions.OperationsFor(new Geography[] { operand1, operand2 }).IfValidReturningNullable((SpatialOperations ops) => ops.Distance(operand1, operand2));
		}

		/// <summary>Determines the Length of the geography LineString.</summary>
		/// <returns>The operation result.</returns>
		/// <param name="operand">The LineString operand.</param>
		// Token: 0x0600019E RID: 414 RVA: 0x00004DC8 File Offset: 0x00002FC8
		public static double? Length(this Geography operand)
		{
			return GeographyOperationsExtensions.OperationsFor(new Geography[] { operand }).IfValidReturningNullable((SpatialOperations ops) => ops.Length(operand));
		}

		/// <summary>Determines if geography point and polygon will intersect.</summary>
		/// <returns>The operation result.</returns>
		/// <param name="operand1">The first operand.</param>
		/// <param name="operand2">The second operand.</param>
		// Token: 0x0600019F RID: 415 RVA: 0x00004E28 File Offset: 0x00003028
		public static bool? Intersects(this Geography operand1, Geography operand2)
		{
			return GeographyOperationsExtensions.OperationsFor(new Geography[] { operand1, operand2 }).IfValidReturningNullable((SpatialOperations ops) => ops.Intersects(operand1, operand2));
		}

		/// <summary>
		/// Finds the ops instance registered for the operands.
		/// </summary>
		/// <param name="operands">The operands.</param>
		/// <returns>The ops value, or null if any operand is null</returns>
		// Token: 0x060001A0 RID: 416 RVA: 0x00004E7F File Offset: 0x0000307F
		private static SpatialOperations OperationsFor(params Geography[] operands)
		{
			if (operands.Any<Geography>((Geography operand) => operand == null))
			{
				return null;
			}
			return operands[0].Creator.VerifyAndGetNonNullOperations();
		}
	}
}
