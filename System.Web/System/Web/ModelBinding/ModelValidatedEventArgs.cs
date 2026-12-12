using System;

namespace System.Web.ModelBinding
{
	/// <summary>Provides data for the <see cref="E:System.Web.ModelBinding.ModelValidationNode.Validated" /> event.</summary>
	// Token: 0x0200067C RID: 1660
	public sealed class ModelValidatedEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.ModelValidatedEventArgs" /> class.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <param name="parentNode">The parent model validation node.</param>
		// Token: 0x060050A7 RID: 20647 RVA: 0x001160A0 File Offset: 0x001142A0
		public ModelValidatedEventArgs(ModelBindingExecutionContext modelBindingExecutionContext, ModelValidationNode parentNode)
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
		// Token: 0x17001731 RID: 5937
		// (get) Token: 0x060050A8 RID: 20648 RVA: 0x001160C4 File Offset: 0x001142C4
		// (set) Token: 0x060050A9 RID: 20649 RVA: 0x001160CC File Offset: 0x001142CC
		public ModelBindingExecutionContext ModelBindingExecutionContext { get; private set; }

		/// <summary>Gets the parent model-validation node.</summary>
		/// <returns>The model-validation node.</returns>
		// Token: 0x17001732 RID: 5938
		// (get) Token: 0x060050AA RID: 20650 RVA: 0x001160D5 File Offset: 0x001142D5
		// (set) Token: 0x060050AB RID: 20651 RVA: 0x001160DD File Offset: 0x001142DD
		public ModelValidationNode ParentNode { get; private set; }
	}
}
