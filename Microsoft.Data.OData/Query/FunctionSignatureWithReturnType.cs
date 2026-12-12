using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Class representing a function signature using EDM types.
	/// </summary>
	// Token: 0x020000BA RID: 186
	internal sealed class FunctionSignatureWithReturnType : FunctionSignature
	{
		/// <summary>
		/// Constructor taking all the argument types.
		/// </summary>
		/// <param name="returnType">The return type of this function signature.</param>
		/// <param name="argumentTypes">The argument types for this function signature.</param>
		// Token: 0x06000484 RID: 1156 RVA: 0x0000EB99 File Offset: 0x0000CD99
		internal FunctionSignatureWithReturnType(IEdmTypeReference returnType, params IEdmTypeReference[] argumentTypes)
			: base(argumentTypes)
		{
			this.returnType = returnType;
		}

		/// <summary>
		/// The return type of this function signature.
		/// </summary>
		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x0000EBA9 File Offset: 0x0000CDA9
		internal IEdmTypeReference ReturnType
		{
			get
			{
				return this.returnType;
			}
		}

		/// <summary>
		/// The return type of this function signature.
		/// </summary>
		// Token: 0x04000187 RID: 391
		private readonly IEdmTypeReference returnType;
	}
}
