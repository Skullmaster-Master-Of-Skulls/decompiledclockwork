using System;
using System.ComponentModel.DataAnnotations;

namespace System.Web.ModelBinding
{
	/// <summary>Provides an adapter for the <see cref="T:System.ComponentModel.DataAnnotations.MaxLengthAttribute" /> attribute.</summary>
	// Token: 0x02000626 RID: 1574
	public sealed class MaxLengthAttributeAdapter : DataAnnotationsModelValidator<MaxLengthAttribute>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.MaxLengthAttributeAdapter" /> class.</summary>
		/// <param name="metadata">Specifies the metadata container for a model.</param>
		/// <param name="context">Specifies the container for all of the information that is external to the model binding system.</param>
		/// <param name="attribute">Specifies the maximum length of array or string data that is allowed in a property.</param>
		// Token: 0x06004EC7 RID: 20167 RVA: 0x0011200A File Offset: 0x0011020A
		public MaxLengthAttributeAdapter(ModelMetadata metadata, ModelBindingExecutionContext context, MaxLengthAttribute attribute)
			: base(metadata, context, attribute)
		{
		}

		// Token: 0x06004EC8 RID: 20168 RVA: 0x00112015 File Offset: 0x00110215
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
