using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Web.Mvc.Properties;

namespace System.Web.Mvc
{
	/// <summary>Provides an object adapter that can be validated.</summary>
	// Token: 0x02000133 RID: 307
	public class ValidatableObjectAdapter : ModelValidator
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.ValidatableObjectAdapter" /> class.</summary>
		/// <param name="metadata">The model metadata.</param>
		/// <param name="context">The controller context.</param>
		// Token: 0x06000800 RID: 2048 RVA: 0x00015A20 File Offset: 0x00013C20
		public ValidatableObjectAdapter(ModelMetadata metadata, ControllerContext context)
			: base(metadata, context)
		{
		}

		/// <summary>Validates the specified object.</summary>
		/// <returns>A list of validation results.</returns>
		/// <param name="container">The container.</param>
		// Token: 0x06000801 RID: 2049 RVA: 0x00015A2C File Offset: 0x00013C2C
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
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, MvcResources.ValidatableObjectAdapter_IncompatibleType, new object[]
				{
					typeof(IValidatableObject).FullName,
					model.GetType().FullName
				}));
			}
			ValidationContext validationContext = new ValidationContext(validatableObject, null, null);
			return this.ConvertResults(validatableObject.Validate(validationContext));
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x00015D94 File Offset: 0x00013F94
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
						foreach (string memberName in result.MemberNames)
						{
							yield return new ModelValidationResult
							{
								Message = result.ErrorMessage,
								MemberName = memberName
							};
						}
					}
				}
			}
			yield break;
		}
	}
}
