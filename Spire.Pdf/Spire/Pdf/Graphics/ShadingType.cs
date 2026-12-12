using System;

namespace Spire.Pdf.Graphics
{
	// Token: 0x02000F34 RID: 3892
	internal enum ShadingType
	{
		/// <summary>
		/// Function-based shading.
		/// </summary>
		// Token: 0x04005F38 RID: 24376
		Function = 1,
		/// <summary>
		/// Axial shading.
		/// </summary>
		// Token: 0x04005F39 RID: 24377
		Axial,
		/// <summary>
		/// Radial shading.
		/// </summary>
		// Token: 0x04005F3A RID: 24378
		Radial,
		/// <summary>
		/// Free-form Gouraud-shaded triangle mesh
		/// </summary>
		// Token: 0x04005F3B RID: 24379
		FreeForm,
		/// <summary>
		/// Lattice-form Gouraud-shaded triangle mesh.
		/// </summary>
		// Token: 0x04005F3C RID: 24380
		LatticeForm,
		/// <summary>
		/// Coons patch mesh.
		/// </summary>
		// Token: 0x04005F3D RID: 24381
		Coons,
		/// <summary>
		/// Tensor-product patch mesh.
		/// </summary>
		// Token: 0x04005F3E RID: 24382
		Tensor
	}
}
