using System;

namespace System.Web.ModelBinding
{
	/// <summary>Encapsulates the state of model binding.</summary>
	// Token: 0x0200065C RID: 1628
	[Serializable]
	public class ModelState
	{
		/// <summary>Gets or sets an object that encapsulates the value that was being bound during model binding.</summary>
		/// <returns>The value of the model.</returns>
		// Token: 0x17001717 RID: 5911
		// (get) Token: 0x06004FFD RID: 20477 RVA: 0x00114ACF File Offset: 0x00112CCF
		// (set) Token: 0x06004FFE RID: 20478 RVA: 0x00114AD7 File Offset: 0x00112CD7
		public ValueProviderResult Value { get; set; }

		/// <summary>Gets a collection of errors that occurred during model binding.</summary>
		/// <returns>The collection of errors.</returns>
		// Token: 0x17001718 RID: 5912
		// (get) Token: 0x06004FFF RID: 20479 RVA: 0x00114AE0 File Offset: 0x00112CE0
		public ModelErrorCollection Errors
		{
			get
			{
				return this._errors;
			}
		}

		// Token: 0x04002AAC RID: 10924
		private ModelErrorCollection _errors = new ModelErrorCollection();
	}
}
