using System;

namespace Microsoft.Data.Edm.Library
{
	/// <summary>
	/// Represents a reference to an EDM type.
	/// </summary>
	// Token: 0x020000E5 RID: 229
	public abstract class EdmTypeReference : EdmElement, IEdmTypeReference, IEdmElement
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.EdmTypeReference" /> class.
		/// </summary>
		/// <param name="definition">Type that describes this value.</param>
		/// <param name="isNullable">Denotes whether the type can be nullable.</param>
		// Token: 0x0600049D RID: 1181 RVA: 0x0000C24A File Offset: 0x0000A44A
		protected EdmTypeReference(IEdmType definition, bool isNullable)
		{
			EdmUtil.CheckArgumentNull<IEdmType>(definition, "definition");
			this.definition = definition;
			this.isNullable = isNullable;
		}

		/// <summary>
		/// Gets a value indicating whether this type is nullable.
		/// </summary>
		// Token: 0x170001EF RID: 495
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x0000C26C File Offset: 0x0000A46C
		public bool IsNullable
		{
			get
			{
				return this.isNullable;
			}
		}

		/// <summary>
		/// Gets the definition to which this type refers.
		/// </summary>
		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x0600049F RID: 1183 RVA: 0x0000C274 File Offset: 0x0000A474
		public IEdmType Definition
		{
			get
			{
				return this.definition;
			}
		}

		/// <summary>
		/// Returns the text representation of the current object.
		/// </summary>
		/// <returns>The text representation of the current object.</returns>
		// Token: 0x060004A0 RID: 1184 RVA: 0x0000C27C File Offset: 0x0000A47C
		public override string ToString()
		{
			return this.ToTraceString();
		}

		// Token: 0x040001BA RID: 442
		private readonly IEdmType definition;

		// Token: 0x040001BB RID: 443
		private readonly bool isNullable;
	}
}
