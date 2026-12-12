using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Threading;

namespace System.Web.ModelBinding
{
	/// <summary>Implements the default validator provider.</summary>
	// Token: 0x02000648 RID: 1608
	public class DataAnnotationsModelValidatorProvider : AssociatedValidatorProvider
	{
		/// <summary>Gets or sets a value that indicates whether non-nullable value types are required.</summary>
		/// <returns>
		///     <see langword="true" /> if non-nullable value types are required; otherwise, <see langword="false" />.</returns>
		// Token: 0x170016ED RID: 5869
		// (get) Token: 0x06004F6E RID: 20334 RVA: 0x001138E4 File Offset: 0x00111AE4
		// (set) Token: 0x06004F6F RID: 20335 RVA: 0x001138EB File Offset: 0x00111AEB
		public static bool AddImplicitRequiredAttributeForValueTypes
		{
			get
			{
				return DataAnnotationsModelValidatorProvider._addImplicitRequiredAttributeForValueTypes;
			}
			set
			{
				DataAnnotationsModelValidatorProvider._addImplicitRequiredAttributeForValueTypes = value;
			}
		}

		/// <summary>Gets a collection of validators for the model.</summary>
		/// <param name="metadata">The metadata.</param>
		/// <param name="context">The execution context.</param>
		/// <param name="attributes">The validation attributes.</param>
		/// <returns>The collection of validators.</returns>
		// Token: 0x06004F70 RID: 20336 RVA: 0x001138F4 File Offset: 0x00111AF4
		protected override IEnumerable<ModelValidator> GetValidators(ModelMetadata metadata, ModelBindingExecutionContext context, IEnumerable<Attribute> attributes)
		{
			DataAnnotationsModelValidatorProvider._adaptersLock.EnterReadLock();
			IEnumerable<ModelValidator> enumerable;
			try
			{
				List<ModelValidator> list = new List<ModelValidator>();
				if (DataAnnotationsModelValidatorProvider.AddImplicitRequiredAttributeForValueTypes && metadata.IsRequired)
				{
					if (!attributes.Any<Attribute>((Attribute a) => a is RequiredAttribute))
					{
						attributes = attributes.Concat<Attribute>(new RequiredAttribute[]
						{
							new RequiredAttribute()
						});
					}
				}
				foreach (ValidationAttribute validationAttribute in attributes.OfType<ValidationAttribute>())
				{
					DataAnnotationsModelValidationFactory defaultAttributeFactory;
					if (!DataAnnotationsModelValidatorProvider.AttributeFactories.TryGetValue(validationAttribute.GetType(), out defaultAttributeFactory))
					{
						defaultAttributeFactory = DataAnnotationsModelValidatorProvider.DefaultAttributeFactory;
					}
					list.Add(defaultAttributeFactory(metadata, context, validationAttribute));
				}
				if (typeof(IValidatableObject).IsAssignableFrom(metadata.ModelType))
				{
					DataAnnotationsValidatableObjectAdapterFactory defaultValidatableFactory;
					if (!DataAnnotationsModelValidatorProvider.ValidatableFactories.TryGetValue(metadata.ModelType, out defaultValidatableFactory))
					{
						defaultValidatableFactory = DataAnnotationsModelValidatorProvider.DefaultValidatableFactory;
					}
					list.Add(defaultValidatableFactory(metadata, context));
				}
				enumerable = list;
			}
			finally
			{
				DataAnnotationsModelValidatorProvider._adaptersLock.ExitReadLock();
			}
			return enumerable;
		}

		/// <summary>Registers an adapter for client-side validation.</summary>
		/// <param name="attributeType">The type of the validation attribute.</param>
		/// <param name="adapterType">The type of the adapter.</param>
		// Token: 0x06004F71 RID: 20337 RVA: 0x00113A20 File Offset: 0x00111C20
		public static void RegisterAdapter(Type attributeType, Type adapterType)
		{
			DataAnnotationsModelValidatorProvider.ValidateAttributeType(attributeType);
			DataAnnotationsModelValidatorProvider.ValidateAttributeAdapterType(adapterType);
			ConstructorInfo constructor = DataAnnotationsModelValidatorProvider.GetAttributeAdapterConstructor(attributeType, adapterType);
			DataAnnotationsModelValidatorProvider._adaptersLock.EnterWriteLock();
			try
			{
				DataAnnotationsModelValidatorProvider.AttributeFactories[attributeType] = (ModelMetadata metadata, ModelBindingExecutionContext context, ValidationAttribute attribute) => (ModelValidator)constructor.Invoke(new object[] { metadata, context, attribute });
			}
			finally
			{
				DataAnnotationsModelValidatorProvider._adaptersLock.ExitWriteLock();
			}
		}

		/// <summary>Registers an adapter factory for the validation provider.</summary>
		/// <param name="attributeType">The type of the attribute.</param>
		/// <param name="factory">The factory that will be used to create the validator object for the specified attribute.</param>
		// Token: 0x06004F72 RID: 20338 RVA: 0x00113A8C File Offset: 0x00111C8C
		public static void RegisterAdapterFactory(Type attributeType, DataAnnotationsModelValidationFactory factory)
		{
			DataAnnotationsModelValidatorProvider.ValidateAttributeType(attributeType);
			DataAnnotationsModelValidatorProvider.ValidateAttributeFactory(factory);
			DataAnnotationsModelValidatorProvider._adaptersLock.EnterWriteLock();
			try
			{
				DataAnnotationsModelValidatorProvider.AttributeFactories[attributeType] = factory;
			}
			finally
			{
				DataAnnotationsModelValidatorProvider._adaptersLock.ExitWriteLock();
			}
		}

		/// <summary>Registers the default adapter.</summary>
		/// <param name="adapterType">The type of the adapter.</param>
		// Token: 0x06004F73 RID: 20339 RVA: 0x00113AD8 File Offset: 0x00111CD8
		public static void RegisterDefaultAdapter(Type adapterType)
		{
			DataAnnotationsModelValidatorProvider.ValidateAttributeAdapterType(adapterType);
			ConstructorInfo constructor = DataAnnotationsModelValidatorProvider.GetAttributeAdapterConstructor(typeof(ValidationAttribute), adapterType);
			DataAnnotationsModelValidatorProvider.DefaultAttributeFactory = (ModelMetadata metadata, ModelBindingExecutionContext context, ValidationAttribute attribute) => (ModelValidator)constructor.Invoke(new object[] { metadata, context, attribute });
		}

		/// <summary>Registers the default adapter factory.</summary>
		/// <param name="factory">The factory that will be used to create the validator object for the default adapter.</param>
		// Token: 0x06004F74 RID: 20340 RVA: 0x00113B18 File Offset: 0x00111D18
		public static void RegisterDefaultAdapterFactory(DataAnnotationsModelValidationFactory factory)
		{
			DataAnnotationsModelValidatorProvider.ValidateAttributeFactory(factory);
			DataAnnotationsModelValidatorProvider.DefaultAttributeFactory = factory;
		}

		// Token: 0x06004F75 RID: 20341 RVA: 0x00113B28 File Offset: 0x00111D28
		private static ConstructorInfo GetAttributeAdapterConstructor(Type attributeType, Type adapterType)
		{
			ConstructorInfo constructor = adapterType.GetConstructor(new Type[]
			{
				typeof(ModelMetadata),
				typeof(ModelBindingExecutionContext),
				attributeType
			});
			if (constructor == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("DataAnnotationsModelValidatorProvider_ConstructorRequirements"), new object[]
				{
					adapterType.FullName,
					typeof(ModelMetadata).FullName,
					typeof(ModelBindingExecutionContext).FullName,
					attributeType.FullName
				}), "adapterType");
			}
			return constructor;
		}

		// Token: 0x06004F76 RID: 20342 RVA: 0x00113BC8 File Offset: 0x00111DC8
		private static void ValidateAttributeAdapterType(Type adapterType)
		{
			if (adapterType == null)
			{
				throw new ArgumentNullException("adapterType");
			}
			if (!typeof(ModelValidator).IsAssignableFrom(adapterType))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("Common_TypeMustDriveFromType"), new object[]
				{
					adapterType.FullName,
					typeof(ModelValidator).FullName
				}), "adapterType");
			}
		}

		// Token: 0x06004F77 RID: 20343 RVA: 0x00113C3C File Offset: 0x00111E3C
		private static void ValidateAttributeType(Type attributeType)
		{
			if (attributeType == null)
			{
				throw new ArgumentNullException("attributeType");
			}
			if (!typeof(ValidationAttribute).IsAssignableFrom(attributeType))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("Common_TypeMustDriveFromType"), new object[]
				{
					attributeType.FullName,
					typeof(ValidationAttribute).FullName
				}), "attributeType");
			}
		}

		// Token: 0x06004F78 RID: 20344 RVA: 0x00113CAF File Offset: 0x00111EAF
		private static void ValidateAttributeFactory(DataAnnotationsModelValidationFactory factory)
		{
			if (factory == null)
			{
				throw new ArgumentNullException("factory");
			}
		}

		/// <summary>Registers an adapter for object validation.</summary>
		/// <param name="modelType">The type of the model.</param>
		/// <param name="adapterType">The type of the adapter.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="adapterType" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The model type does not implement the <see cref="T:System.ComponentModel.DataAnnotations.IValidatableObject" /> interface.</exception>
		/// <exception cref="T:System.ArgumentException">The adapter type does not implement <see cref="T:System.Web.ModelBinding.ModelValidator" />.</exception>
		/// <exception cref="T:System.ArgumentException">The adapter type does not have a public constructor that accepts two parameters that are typed <see cref="T:System.Web.ModelBinding.ModelMetadata" /> and <see cref="T:System.Web.ModelBinding.ModelBindingExecutionContext" />.</exception>
		// Token: 0x06004F79 RID: 20345 RVA: 0x00113CC0 File Offset: 0x00111EC0
		public static void RegisterValidatableObjectAdapter(Type modelType, Type adapterType)
		{
			DataAnnotationsModelValidatorProvider.ValidateValidatableModelType(modelType);
			DataAnnotationsModelValidatorProvider.ValidateValidatableAdapterType(adapterType);
			ConstructorInfo constructor = DataAnnotationsModelValidatorProvider.GetValidatableAdapterConstructor(adapterType);
			DataAnnotationsModelValidatorProvider._adaptersLock.EnterWriteLock();
			try
			{
				DataAnnotationsModelValidatorProvider.ValidatableFactories[modelType] = (ModelMetadata metadata, ModelBindingExecutionContext context) => (ModelValidator)constructor.Invoke(new object[] { metadata, context });
			}
			finally
			{
				DataAnnotationsModelValidatorProvider._adaptersLock.ExitWriteLock();
			}
		}

		/// <summary>Registers an adapter factory for the object validation provider.</summary>
		/// <param name="modelType">The type of the model.</param>
		/// <param name="factory">The factory.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="factory" /> or <paramref name="type" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The model type does not implement the <see cref="T:System.ComponentModel.DataAnnotations.IValidatableObject" /> interface.</exception>
		// Token: 0x06004F7A RID: 20346 RVA: 0x00113D2C File Offset: 0x00111F2C
		public static void RegisterValidatableObjectAdapterFactory(Type modelType, DataAnnotationsValidatableObjectAdapterFactory factory)
		{
			DataAnnotationsModelValidatorProvider.ValidateValidatableModelType(modelType);
			DataAnnotationsModelValidatorProvider.ValidateValidatableFactory(factory);
			DataAnnotationsModelValidatorProvider._adaptersLock.EnterWriteLock();
			try
			{
				DataAnnotationsModelValidatorProvider.ValidatableFactories[modelType] = factory;
			}
			finally
			{
				DataAnnotationsModelValidatorProvider._adaptersLock.ExitWriteLock();
			}
		}

		/// <summary>Registers an adapter for default object validation.</summary>
		/// <param name="adapterType">The type of the adapter.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="type" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The adapter type does not derive from <see cref="T:System.Web.ModelBinding.ModelValidator" />.</exception>
		/// <exception cref="T:System.ArgumentException">The adapter type does not have a public constructor that accepts two parameters that are typed as <see cref="T:System.Web.ModelBinding.ModelMetadata" /> and <see cref="T:System.Web.ModelBinding.ModelBindingExecutionContext" />.</exception>
		// Token: 0x06004F7B RID: 20347 RVA: 0x00113D78 File Offset: 0x00111F78
		public static void RegisterDefaultValidatableObjectAdapter(Type adapterType)
		{
			DataAnnotationsModelValidatorProvider.ValidateValidatableAdapterType(adapterType);
			ConstructorInfo constructor = DataAnnotationsModelValidatorProvider.GetValidatableAdapterConstructor(adapterType);
			DataAnnotationsModelValidatorProvider.DefaultValidatableFactory = (ModelMetadata metadata, ModelBindingExecutionContext context) => (ModelValidator)constructor.Invoke(new object[] { metadata, context });
		}

		/// <summary>Registers an adapter factory for the default object validation provider.</summary>
		/// <param name="factory">The factory.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="factory" /> is <see langword="null" />.</exception>
		// Token: 0x06004F7C RID: 20348 RVA: 0x00113DAE File Offset: 0x00111FAE
		public static void RegisterDefaultValidatableObjectAdapterFactory(DataAnnotationsValidatableObjectAdapterFactory factory)
		{
			DataAnnotationsModelValidatorProvider.ValidateValidatableFactory(factory);
			DataAnnotationsModelValidatorProvider.DefaultValidatableFactory = factory;
		}

		// Token: 0x06004F7D RID: 20349 RVA: 0x00113DBC File Offset: 0x00111FBC
		private static ConstructorInfo GetValidatableAdapterConstructor(Type adapterType)
		{
			ConstructorInfo constructor = adapterType.GetConstructor(new Type[]
			{
				typeof(ModelMetadata),
				typeof(ModelBindingExecutionContext)
			});
			if (constructor == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("DataAnnotationsModelValidatorProvider_ValidatableConstructorRequirements"), new object[]
				{
					adapterType.FullName,
					typeof(ModelMetadata).FullName,
					typeof(ModelBindingExecutionContext).FullName
				}), "adapterType");
			}
			return constructor;
		}

		// Token: 0x06004F7E RID: 20350 RVA: 0x00113E4C File Offset: 0x0011204C
		private static void ValidateValidatableAdapterType(Type adapterType)
		{
			if (adapterType == null)
			{
				throw new ArgumentNullException("adapterType");
			}
			if (!typeof(ModelValidator).IsAssignableFrom(adapterType))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("Common_TypeMustDriveFromType"), new object[]
				{
					adapterType.FullName,
					typeof(ModelValidator).FullName
				}), "adapterType");
			}
		}

		// Token: 0x06004F7F RID: 20351 RVA: 0x00113EC0 File Offset: 0x001120C0
		private static void ValidateValidatableModelType(Type modelType)
		{
			if (modelType == null)
			{
				throw new ArgumentNullException("modelType");
			}
			if (!typeof(IValidatableObject).IsAssignableFrom(modelType))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("Common_TypeMustDriveFromType"), new object[]
				{
					modelType.FullName,
					typeof(IValidatableObject).FullName
				}), "modelType");
			}
		}

		// Token: 0x06004F80 RID: 20352 RVA: 0x00113CAF File Offset: 0x00111EAF
		private static void ValidateValidatableFactory(DataAnnotationsValidatableObjectAdapterFactory factory)
		{
			if (factory == null)
			{
				throw new ArgumentNullException("factory");
			}
		}

		// Token: 0x04002A6F RID: 10863
		private static bool _addImplicitRequiredAttributeForValueTypes = true;

		// Token: 0x04002A70 RID: 10864
		private static ReaderWriterLockSlim _adaptersLock = new ReaderWriterLockSlim();

		// Token: 0x04002A71 RID: 10865
		internal static DataAnnotationsModelValidationFactory DefaultAttributeFactory = (ModelMetadata metadata, ModelBindingExecutionContext context, ValidationAttribute attribute) => new DataAnnotationsModelValidator(metadata, context, attribute);

		// Token: 0x04002A72 RID: 10866
		internal static Dictionary<Type, DataAnnotationsModelValidationFactory> AttributeFactories = new Dictionary<Type, DataAnnotationsModelValidationFactory>
		{
			{
				typeof(RangeAttribute),
				(ModelMetadata metadata, ModelBindingExecutionContext context, ValidationAttribute attribute) => new RangeAttributeAdapter(metadata, context, (RangeAttribute)attribute)
			},
			{
				typeof(RegularExpressionAttribute),
				(ModelMetadata metadata, ModelBindingExecutionContext context, ValidationAttribute attribute) => new RegularExpressionAttributeAdapter(metadata, context, (RegularExpressionAttribute)attribute)
			},
			{
				typeof(RequiredAttribute),
				(ModelMetadata metadata, ModelBindingExecutionContext context, ValidationAttribute attribute) => new RequiredAttributeAdapter(metadata, context, (RequiredAttribute)attribute)
			},
			{
				typeof(StringLengthAttribute),
				(ModelMetadata metadata, ModelBindingExecutionContext context, ValidationAttribute attribute) => new StringLengthAttributeAdapter(metadata, context, (StringLengthAttribute)attribute)
			},
			{
				typeof(MinLengthAttribute),
				(ModelMetadata metadata, ModelBindingExecutionContext context, ValidationAttribute attribute) => new MinLengthAttributeAdapter(metadata, context, (MinLengthAttribute)attribute)
			},
			{
				typeof(MaxLengthAttribute),
				(ModelMetadata metadata, ModelBindingExecutionContext context, ValidationAttribute attribute) => new MaxLengthAttributeAdapter(metadata, context, (MaxLengthAttribute)attribute)
			}
		};

		// Token: 0x04002A73 RID: 10867
		internal static DataAnnotationsValidatableObjectAdapterFactory DefaultValidatableFactory = (ModelMetadata metadata, ModelBindingExecutionContext context) => new ValidatableObjectAdapter(metadata, context);

		// Token: 0x04002A74 RID: 10868
		internal static Dictionary<Type, DataAnnotationsValidatableObjectAdapterFactory> ValidatableFactories = new Dictionary<Type, DataAnnotationsValidatableObjectAdapterFactory>();
	}
}
