using System;
using System.Collections.Generic;

namespace System.Web.ModelBinding
{
	/// <summary>Provides a base class for implementing validation logic.</summary>
	// Token: 0x0200065F RID: 1631
	public abstract class ModelValidator
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.ModelValidator" /> class.</summary>
		/// <param name="metadata">The metadata.</param>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="metadata" /> or <paramref name="modelBindingExecutionContext" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06005020 RID: 20512 RVA: 0x00114DF7 File Offset: 0x00112FF7
		protected ModelValidator(ModelMetadata metadata, ModelBindingExecutionContext modelBindingExecutionContext)
		{
			if (metadata == null)
			{
				throw new ArgumentNullException("metadata");
			}
			if (modelBindingExecutionContext == null)
			{
				throw new ArgumentNullException("modelBindingExecutionContext");
			}
			this.Metadata = metadata;
			this.ModelBindingExecutionContext = modelBindingExecutionContext;
		}

		/// <summary>When implemented in a derived class, gets the execution context.</summary>
		/// <returns>The execution context.</returns>
		// Token: 0x17001721 RID: 5921
		// (get) Token: 0x06005021 RID: 20513 RVA: 0x00114E29 File Offset: 0x00113029
		// (set) Token: 0x06005022 RID: 20514 RVA: 0x00114E31 File Offset: 0x00113031
		protected internal ModelBindingExecutionContext ModelBindingExecutionContext { get; private set; }

		/// <summary>When implemented in a derived class, gets a value that indicates whether the model is required.</summary>
		/// <returns>
		///     <see langword="true" /> if the model is required; otherwise <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17001722 RID: 5922
		// (get) Token: 0x06005023 RID: 20515 RVA: 0x00007722 File Offset: 0x00005922
		public virtual bool IsRequired
		{
			get
			{
				return false;
			}
		}

		/// <summary>When implemented in a derived class, gets the metadata for the model validator.</summary>
		/// <returns>The metadata.</returns>
		// Token: 0x17001723 RID: 5923
		// (get) Token: 0x06005024 RID: 20516 RVA: 0x00114E3A File Offset: 0x0011303A
		// (set) Token: 0x06005025 RID: 20517 RVA: 0x00114E42 File Offset: 0x00113042
		protected internal ModelMetadata Metadata { get; private set; }

		/// <summary>Returns a composite model validator for the model.</summary>
		/// <param name="metadata">The metadata.</param>
		/// <param name="context">The execution context.</param>
		/// <returns>The composite model validator for the model.</returns>
		// Token: 0x06005026 RID: 20518 RVA: 0x00114E4B File Offset: 0x0011304B
		public static ModelValidator GetModelValidator(ModelMetadata metadata, ModelBindingExecutionContext context)
		{
			return new ModelValidator.CompositeModelValidator(metadata, context);
		}

		/// <summary>When implemented in a derived class, validates the object.</summary>
		/// <param name="container">The container.</param>
		/// <returns>A collection of validation results.</returns>
		// Token: 0x06005027 RID: 20519
		public abstract IEnumerable<ModelValidationResult> Validate(object container);

		// Token: 0x02000A2A RID: 2602
		private class CompositeModelValidator : ModelValidator
		{
			// Token: 0x06006E3C RID: 28220 RVA: 0x0011519C File Offset: 0x0011339C
			public CompositeModelValidator(ModelMetadata metadata, ModelBindingExecutionContext modelBindingExecutionContext)
				: base(metadata, modelBindingExecutionContext)
			{
			}

			// Token: 0x06006E3D RID: 28221 RVA: 0x001892A1 File Offset: 0x001874A1
			public override IEnumerable<ModelValidationResult> Validate(object container)
			{
				bool propertiesValid = true;
				foreach (ModelMetadata propertyMetadata in base.Metadata.Properties)
				{
					foreach (ModelValidator modelValidator in propertyMetadata.GetValidators(base.ModelBindingExecutionContext))
					{
						foreach (ModelValidationResult modelValidationResult in modelValidator.Validate(base.Metadata.Model))
						{
							propertiesValid = false;
							yield return new ModelValidationResult
							{
								MemberName = ValueProviderUtil.CreateSubPropertyName(propertyMetadata.PropertyName, modelValidationResult.MemberName),
								Message = modelValidationResult.Message
							};
						}
						IEnumerator<ModelValidationResult> enumerator3 = null;
					}
					IEnumerator<ModelValidator> enumerator2 = null;
					propertyMetadata = null;
				}
				IEnumerator<ModelMetadata> enumerator = null;
				if (propertiesValid)
				{
					foreach (ModelValidator modelValidator2 in base.Metadata.GetValidators(base.ModelBindingExecutionContext))
					{
						foreach (ModelValidationResult modelValidationResult2 in modelValidator2.Validate(container))
						{
							yield return modelValidationResult2;
						}
						IEnumerator<ModelValidationResult> enumerator3 = null;
					}
					IEnumerator<ModelValidator> enumerator2 = null;
				}
				yield break;
				yield break;
			}
		}
	}
}
