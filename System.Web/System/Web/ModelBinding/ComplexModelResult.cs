using System;

namespace System.Web.ModelBinding
{
	/// <summary>Provides a container for data that is stored by the <see cref="T:System.Web.ModelBinding.ComplexModel" /> class.</summary>
	// Token: 0x02000637 RID: 1591
	public sealed class ComplexModelResult
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.ComplexModelResult" /> class.</summary>
		/// <param name="model">The model.</param>
		/// <param name="validationNode">The validation node.</param>
		// Token: 0x06004EF8 RID: 20216 RVA: 0x001129CB File Offset: 0x00110BCB
		public ComplexModelResult(object model, ModelValidationNode validationNode)
		{
			if (validationNode == null)
			{
				throw new ArgumentNullException("validationNode");
			}
			this.Model = model;
			this.ValidationNode = validationNode;
		}

		/// <summary>Gets the model.</summary>
		/// <returns>The model.</returns>
		// Token: 0x170016D2 RID: 5842
		// (get) Token: 0x06004EF9 RID: 20217 RVA: 0x001129EF File Offset: 0x00110BEF
		// (set) Token: 0x06004EFA RID: 20218 RVA: 0x001129F7 File Offset: 0x00110BF7
		public object Model { get; private set; }

		/// <summary>Gets the validation node.</summary>
		/// <returns>The validation node.</returns>
		// Token: 0x170016D3 RID: 5843
		// (get) Token: 0x06004EFB RID: 20219 RVA: 0x00112A00 File Offset: 0x00110C00
		// (set) Token: 0x06004EFC RID: 20220 RVA: 0x00112A08 File Offset: 0x00110C08
		public ModelValidationNode ValidationNode { get; private set; }
	}
}
