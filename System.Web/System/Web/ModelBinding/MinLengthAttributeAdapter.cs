using System;
using System.ComponentModel.DataAnnotations;

namespace System.Web.ModelBinding
{
	/// <summary>Provides an adapter for the <see cref="T:System.ComponentModel.DataAnnotations.MinLengthAttribute" /> attribute.</summary>
	// Token: 0x02000627 RID: 1575
	public sealed class MinLengthAttributeAdapter : DataAnnotationsModelValidator<MinLengthAttribute>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.MinLengthAttributeAdapter" /> class.</summary>
		/// <param name="metadata">Specifies the metadata container for a model.</param>
		/// <param name="context">Specifies the container for all of the information that is external to the model binding system.</param>
		/// <param name="attribute">Specifies the minimum length of array or string data that is allowed in a property.</param>
		// Token: 0x06004EC9 RID: 20169 RVA: 0x00112045 File Offset: 0x00110245
		public MinLengthAttributeAdapter(ModelMetadata metadata, ModelBindingExecutionContext context, MinLengthAttribute attribute)
			: base(metadata, context, attribute)
		{
		}

		// Token: 0x06004ECA RID: 20170 RVA: 0x00112050 File Offset: 0x00110250
		protected override string GetLocalizedErrorMessage(string errorMessage)
		{
			return base.GetLocalizedString(errorMessage, new object[]
			{
				base.Metadata.GetDisplayName(),
				base.Attribute.Length
			});
		}
	}
}
