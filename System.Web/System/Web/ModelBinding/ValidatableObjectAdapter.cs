using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;

namespace System.Web.ModelBinding
{
	/// <summary>Provides an adapter for objects that implement the <see cref="T:System.ComponentModel.DataAnnotations.IValidatableObject" /> interface.</summary>
	// Token: 0x0200066C RID: 1644
	public class ValidatableObjectAdapter : ModelValidator
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.ValidatableObjectAdapter" /> class.</summary>
		/// <param name="metadata">The metadata.</param>
		/// <param name="context">The execution context.</param>
		// Token: 0x0600504C RID: 20556 RVA: 0x0011519C File Offset: 0x0011339C
		public ValidatableObjectAdapter(ModelMetadata metadata, ModelBindingExecutionContext context)
			: base(metadata, context)
		{
		}

		/// <summary>Validates the specified object.</summary>
		/// <param name="container">The container for the object to be validated.</param>
		/// <returns>The validation results.</returns>
		// Token: 0x0600504D RID: 20557 RVA: 0x001151A8 File Offset: 0x001133A8
		public override IEnumerable<ModelValidationResult> Validate(object container)
		{
			object model = base.Metadata.Model;
			if (model == null)
			{
				return Enumerable.Empty<ModelValidationResult>();
			}
			IValidatableObject validatableObject = model as IValidatableObject;
			if (validatableObject == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, SR.GetString("ValidatableObjectAdapter_IncompatibleType"), new object[]
				{
					typeof(IValidatableObject).FullName,
					model.GetType().FullName
				}));
			}
			ValidationContext validationContext = new ValidationContext(validatableObject, null, null);
			return this.ConvertResults(validatableObject.Validate(validationContext));
		}

		// Token: 0x0600504E RID: 20558 RVA: 0x0011522A File Offset: 0x0011342A
		private IEnumerable<ModelValidationResult> ConvertResults(IEnumerable<ValidationResult> results)
		{
			foreach (ValidationResult result in results)
			{
				if (result != ValidationResult.Success)
				{
					if (result.MemberNames == null || !result.MemberNames.Any<string>())
					{
						yield return new ModelValidationResult
						{
							Message = result.ErrorMessage
						};
					}
					else
					{
						foreach (string text in result.MemberNames)
						{
							yield return new ModelValidationResult
							{
								Message = result.ErrorMessage,
								MemberName = text
							};
						}
						IEnumerator<string> enumerator2 = null;
					}
				}
				result = null;
			}
			IEnumerator<ValidationResult> enumerator = null;
			yield break;
			yield break;
		}
	}
}
