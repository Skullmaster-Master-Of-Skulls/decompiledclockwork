using System;

namespace System.Data.Design
{
	/// <summary>Sets the type of parameters that are generated in a typed <see cref="T:System.Data.DataSet" /> class.</summary>
	// Token: 0x0200025A RID: 602
	public enum ParameterGenerationOption
	{
		/// <summary>Parameters in the typed dataset are CLR types.</summary>
		// Token: 0x04000BBA RID: 3002
		ClrTypes,
		/// <summary>Parameters in the typed dataset are Sql types.</summary>
		// Token: 0x04000BBB RID: 3003
		SqlTypes,
		/// <summary>Parameters in the typed dataset are all of <see cref="T:System.Object" />.</summary>
		// Token: 0x04000BBC RID: 3004
		Objects
	}
}
