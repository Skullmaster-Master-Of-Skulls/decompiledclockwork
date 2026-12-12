using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Class representing a function signature using EDM types.
	/// </summary>
	// Token: 0x020000B9 RID: 185
	internal class FunctionSignature
	{
		/// <summary>
		/// Constructor taking all the argument types.
		/// </summary>
		/// <param name="argumentTypes">The argument types for this function signature.</param>
		// Token: 0x06000482 RID: 1154 RVA: 0x0000EB82 File Offset: 0x0000CD82
		internal FunctionSignature(params IEdmTypeReference[] argumentTypes)
		{
			this.argumentTypes = argumentTypes;
		}

		/// <summary>
		/// The argument types for this function signature.
		/// </summary>
		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x0000EB91 File Offset: 0x0000CD91
		internal IEdmTypeReference[] ArgumentTypes
		{
			get
			{
				return this.argumentTypes;
			}
		}

		/// <summary>The argument types for this function signature.</summary>
		// Token: 0x04000186 RID: 390
		private readonly IEdmTypeReference[] argumentTypes;
	}
}
