using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web.Http.Metadata;

namespace System.Web.Http.Validation.Validators
{
	/// <summary>Provides a model validator.</summary>
	// Token: 0x02000196 RID: 406
	public class DataAnnotationsModelValidator : ModelValidator
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Validation.Validators.DataAnnotationsModelValidator" /> class.</summary>
		/// <param name="validatorProviders">The validator providers.</param>
		/// <param name="attribute">The validation attribute for the model.</param>
		// Token: 0x06000A63 RID: 2659 RVA: 0x00022E0C File Offset: 0x0002100C
		public DataAnnotationsModelValidator(IEnumerable<ModelValidatorProvider> validatorProviders, ValidationAttribute attribute)
			: base(validatorProviders)
		{
			if (attribute == null)
			{
				throw Error.ArgumentNull("attribute");
			}
			this.Attribute = attribute;
		}

		/// <summary>Gets or sets the validation attribute for the model validator.</summary>
		/// <returns>The validation attribute for the model validator.</returns>
		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000A64 RID: 2660 RVA: 0x00022E2A File Offset: 0x0002102A
		// (set) Token: 0x06000A65 RID: 2661 RVA: 0x00022E32 File Offset: 0x00021032
		protected internal ValidationAttribute Attribute { get; private set; }

		/// <summary>Gets a value that indicates whether model validation is required.</summary>
		/// <returns>true if model validation is required; otherwise, false.</returns>
		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000A66 RID: 2662 RVA: 0x00022E3B File Offset: 0x0002103B
		public override bool IsRequired
		{
			get
			{
				return this.Attribute is RequiredAttribute;
			}
		}

		/// <summary>Validates the model and returns the validation errors if any.</summary>
		/// <returns>A list of validation error messages for the model, or an empty list if no errors have occurred.</returns>
		/// <param name="metadata">The model metadata.</param>
		/// <param name="container">The container for the model.</param>
		// Token: 0x06000A67 RID: 2663 RVA: 0x00022E4C File Offset: 0x0002104C
		public override IEnumerable<ModelValidationResult> Validate(ModelMetadata metadata, object container)
		{
			string displayName = metadata.GetDisplayName();
			ValidationContext validationContext = new ValidationContext(container ?? metadata.Model)
			{
				DisplayName = displayName,
				MemberName = displayName
			};
			ValidationResult validationResult = this.Attribute.GetValidationResult(metadata.Model, validationContext);
			if (validationResult != ValidationResult.Success)
			{
				string text = validationResult.MemberNames.FirstOrDefault<string>();
				if (string.Equals(text, displayName, StringComparison.Ordinal))
				{
					text = null;
				}
				ModelValidationResult modelValidationResult = new ModelValidationResult
				{
					Message = validationResult.ErrorMessage,
					MemberName = text
				};
				return new ModelValidationResult[] { modelValidationResult };
			}
			return Enumerable.Empty<ModelValidationResult>();
		}
	}
}
