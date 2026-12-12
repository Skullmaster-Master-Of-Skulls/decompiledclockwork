using System;
using System.ComponentModel.DataAnnotations;

namespace System.Web.ModelBinding
{
	/// <summary>Provides an adapter for the <see cref="T:System.ComponentModel.DataAnnotations.StringLengthAttribute" /> attribute.</summary>
	// Token: 0x02000669 RID: 1641
	public sealed class StringLengthAttributeAdapter : DataAnnotationsModelValidator<StringLengthAttribute>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.StringLengthAttributeAdapter" /> class.</summary>
		/// <param name="metadata">The metadata.</param>
		/// <param name="context">The execution context.</param>
		/// <param name="attribute">The attribute.</param>
		// Token: 0x06005045 RID: 20549 RVA: 0x00115133 File Offset: 0x00113333
		public StringLengthAttributeAdapter(ModelMetadata metadata, ModelBindingExecutionContext context, StringLengthAttribute attribute)
			: base(metadata, context, attribute)
		{
		}

		// Token: 0x06005046 RID: 20550 RVA: 0x00115140 File Offset: 0x00113340
		protected override string GetLocalizedErrorMessage(string errorMessage)
		{
			return base.GetLocalizedString(errorMessage, new object[]
			{
				base.Metadata.GetDisplayName(),
				base.Attribute.MinimumLength,
				base.Attribute.MaximumLength
			});
		}
	}
}
