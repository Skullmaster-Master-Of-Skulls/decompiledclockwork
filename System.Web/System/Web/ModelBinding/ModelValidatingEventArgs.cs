using System;
using System.ComponentModel;

namespace System.Web.ModelBinding
{
	/// <summary>Provides data for the <see cref="E:System.Web.ModelBinding.ModelValidationNode.Validating" /> event.</summary>
	// Token: 0x0200067D RID: 1661
	public sealed class ModelValidatingEventArgs : CancelEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.ModelValidatingEventArgs" /> class.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <param name="parentNode">The parent model validation node.</param>
		// Token: 0x060050AC RID: 20652 RVA: 0x001160E6 File Offset: 0x001142E6
		public ModelValidatingEventArgs(ModelBindingExecutionContext modelBindingExecutionContext, ModelValidationNode parentNode)
		{
			if (modelBindingExecutionContext == null)
			{
				throw new ArgumentNullException("modelBindingExecutionContext");
			}
			this.ModelBindingExecutionContext = modelBindingExecutionContext;
			this.ParentNode = parentNode;
		}

		/// <summary>Gets the execution context.</summary>
		/// <returns>The execution context.</returns>
		// Token: 0x17001733 RID: 5939
		// (get) Token: 0x060050AD RID: 20653 RVA: 0x0011610A File Offset: 0x0011430A
		// (set) Token: 0x060050AE RID: 20654 RVA: 0x00116112 File Offset: 0x00114312
		public ModelBindingExecutionContext ModelBindingExecutionContext { get; private set; }

		/// <summary>Gets the parent model validation node.</summary>
		/// <returns>The parent model validation node.</returns>
		// Token: 0x17001734 RID: 5940
		// (get) Token: 0x060050AF RID: 20655 RVA: 0x0011611B File Offset: 0x0011431B
		// (set) Token: 0x060050B0 RID: 20656 RVA: 0x00116123 File Offset: 0x00114323
		public ModelValidationNode ParentNode { get; private set; }
	}
}
