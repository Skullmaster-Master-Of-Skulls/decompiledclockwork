using System;
using Microsoft.Data.Edm;

namespace System.Data.Services.Client.Materialization
{
	/// <summary>
	/// Class responsible for materializing from OData to Objects
	/// </summary>
	// Token: 0x02000041 RID: 65
	internal abstract class MaterializationPolicy
	{
		/// <summary>
		/// Creates the specified edm type.
		/// </summary>
		/// <param name="edmTypeReference">Type of the edm.</param>
		/// <param name="type">The type.</param>
		/// <remarks>In the future this class will have Materialize and Update will be adding this in upcoming changes</remarks>
		/// <returns>A created object</returns>
		// Token: 0x0600020B RID: 523 RVA: 0x0000AD97 File Offset: 0x00008F97
		public virtual object CreateNewInstance(IEdmTypeReference edmTypeReference, Type type)
		{
			return Util.ActivatorCreateInstance(type, new object[0]);
		}
	}
}
