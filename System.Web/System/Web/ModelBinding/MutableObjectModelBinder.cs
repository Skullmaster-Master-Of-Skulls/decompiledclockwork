using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace System.Web.ModelBinding
{
	/// <summary>Maps a browser request to a mutable data object.</summary>
	// Token: 0x0200067F RID: 1663
	public class MutableObjectModelBinder : IModelBinder
	{
		// Token: 0x1700173A RID: 5946
		// (get) Token: 0x060050CA RID: 20682 RVA: 0x00116698 File Offset: 0x00114898
		// (set) Token: 0x060050CB RID: 20683 RVA: 0x001166B3 File Offset: 0x001148B3
		internal ModelMetadataProvider MetadataProvider
		{
			get
			{
				if (this._metadataProvider == null)
				{
					this._metadataProvider = ModelMetadataProviders.Current;
				}
				return this._metadataProvider;
			}
			set
			{
				this._metadataProvider = value;
			}
		}

		/// <summary>Binds the model by using the specified execution context and binding context.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <param name="bindingContext">The binding context.</param>
		/// <returns>
		///     <see langword="true" /> in all cases.</returns>
		/// <exception cref="T:System.InvalidOperationException">The model could not be bound because one or more required properties are missing. (The message specifies the first missing property.)</exception>
		// Token: 0x060050CC RID: 20684 RVA: 0x001166BC File Offset: 0x001148BC
		public virtual bool BindModel(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			ModelBinderUtil.ValidateBindingContext(bindingContext);
			this.EnsureModel(modelBindingExecutionContext, bindingContext);
			IEnumerable<ModelMetadata> metadataForProperties = this.GetMetadataForProperties(modelBindingExecutionContext, bindingContext);
			ComplexModel complexModel = this.CreateAndPopulateComplexModel(modelBindingExecutionContext, bindingContext, metadataForProperties);
			this.ProcessComplexModel(modelBindingExecutionContext, bindingContext, complexModel);
			bindingContext.ValidationNode.ValidateAllProperties = true;
			return true;
		}

		/// <summary>Returns a value that indicates whether a property can be updated.</summary>
		/// <param name="propertyMetadata">Metadata for the property to be evaluated.</param>
		/// <returns>
		///     <see langword="true" /> if the property can be updated; otherwise, <see langword="false" />.</returns>
		// Token: 0x060050CD RID: 20685 RVA: 0x00116705 File Offset: 0x00114905
		protected virtual bool CanUpdateProperty(ModelMetadata propertyMetadata)
		{
			return MutableObjectModelBinder.CanUpdatePropertyInternal(propertyMetadata);
		}

		// Token: 0x060050CE RID: 20686 RVA: 0x0011670D File Offset: 0x0011490D
		internal static bool CanUpdatePropertyInternal(ModelMetadata propertyMetadata)
		{
			return !propertyMetadata.IsReadOnly || MutableObjectModelBinder.CanUpdateReadOnlyProperty(propertyMetadata.ModelType);
		}

		// Token: 0x060050CF RID: 20687 RVA: 0x00116724 File Offset: 0x00114924
		private static bool CanUpdateReadOnlyProperty(Type propertyType)
		{
			return !propertyType.IsValueType && !propertyType.IsArray && !(propertyType == typeof(string));
		}

		// Token: 0x060050D0 RID: 20688 RVA: 0x00116750 File Offset: 0x00114950
		private ComplexModel CreateAndPopulateComplexModel(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext, IEnumerable<ModelMetadata> propertyMetadatas)
		{
			ComplexModel originalComplexModel = new ComplexModel(bindingContext.ModelMetadata, propertyMetadatas);
			ModelBindingContext modelBindingContext = new ModelBindingContext(bindingContext)
			{
				ModelMetadata = this.MetadataProvider.GetMetadataForType(() => originalComplexModel, typeof(ComplexModel)),
				ModelName = bindingContext.ModelName
			};
			IModelBinder requiredBinder = bindingContext.ModelBinderProviders.GetRequiredBinder(modelBindingExecutionContext, modelBindingContext);
			requiredBinder.BindModel(modelBindingExecutionContext, modelBindingContext);
			return (ComplexModel)modelBindingContext.Model;
		}

		/// <summary>Creates an instance of the model.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <param name="bindingContext">The binding context.</param>
		/// <returns>The model object.</returns>
		// Token: 0x060050D1 RID: 20689 RVA: 0x001167D3 File Offset: 0x001149D3
		protected virtual object CreateModel(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			return SecurityUtils.SecureCreateInstance(bindingContext.ModelType);
		}

		// Token: 0x060050D2 RID: 20690 RVA: 0x001167E0 File Offset: 0x001149E0
		internal static EventHandler<ModelValidatedEventArgs> CreateNullCheckFailedHandler(ModelBindingExecutionContext modelBindingExecutionContext, ModelMetadata modelMetadata, object incomingValue)
		{
			return delegate(object sender, ModelValidatedEventArgs e)
			{
				ModelValidationNode modelValidationNode = (ModelValidationNode)sender;
				ModelStateDictionary modelState = e.ModelBindingExecutionContext.ModelState;
				if (modelState.IsValidField(modelValidationNode.ModelStateKey))
				{
					string text = ModelBinderErrorMessageProviders.ValueRequiredErrorMessageProvider(modelBindingExecutionContext, modelMetadata, incomingValue);
					if (text != null)
					{
						modelState.AddModelError(modelValidationNode.ModelStateKey, text);
					}
				}
			};
		}

		/// <summary>Creates a model instance if an instance does not yet exist in the binding context.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <param name="bindingContext">The binding context.</param>
		// Token: 0x060050D3 RID: 20691 RVA: 0x00116814 File Offset: 0x00114A14
		protected virtual void EnsureModel(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			if (bindingContext.Model == null)
			{
				bindingContext.ModelMetadata.Model = this.CreateModel(modelBindingExecutionContext, bindingContext);
			}
		}

		/// <summary>Returns metadata for properties of the model.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <param name="bindingContext">The binding context.</param>
		/// <returns>Metadata for properties of the model.</returns>
		// Token: 0x060050D4 RID: 20692 RVA: 0x00116834 File Offset: 0x00114A34
		protected virtual IEnumerable<ModelMetadata> GetMetadataForProperties(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			HashSet<string> requiredProperties;
			HashSet<string> skipProperties;
			MutableObjectModelBinder.GetRequiredPropertiesCollection(bindingContext.ModelType, out requiredProperties, out skipProperties);
			return from propertyMetadata in bindingContext.ModelMetadata.Properties
				let propertyName = propertyMetadata.PropertyName
				let shouldUpdateProperty = requiredProperties.Contains(propertyName) || !skipProperties.Contains(propertyName)
				where shouldUpdateProperty && this.CanUpdateProperty(propertyMetadata)
				select propertyMetadata;
		}

		// Token: 0x060050D5 RID: 20693 RVA: 0x001168DC File Offset: 0x00114ADC
		private static object GetPropertyDefaultValue(PropertyDescriptor propertyDescriptor)
		{
			DefaultValueAttribute defaultValueAttribute = propertyDescriptor.Attributes.OfType<DefaultValueAttribute>().FirstOrDefault<DefaultValueAttribute>();
			if (defaultValueAttribute == null)
			{
				return null;
			}
			return defaultValueAttribute.Value;
		}

		// Token: 0x060050D6 RID: 20694 RVA: 0x00116908 File Offset: 0x00114B08
		internal static void GetRequiredPropertiesCollection(Type modelType, out HashSet<string> requiredProperties, out HashSet<string> skipProperties)
		{
			requiredProperties = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			skipProperties = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			ICustomTypeDescriptor customTypeDescriptor = TypeDescriptorHelper.Get(modelType);
			PropertyDescriptorCollection properties = customTypeDescriptor.GetProperties();
			BindingBehaviorAttribute bindingBehaviorAttribute = customTypeDescriptor.GetAttributes().OfType<BindingBehaviorAttribute>().SingleOrDefault<BindingBehaviorAttribute>();
			foreach (object obj in properties)
			{
				PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
				BindingBehaviorAttribute bindingBehaviorAttribute2 = propertyDescriptor.Attributes.OfType<BindingBehaviorAttribute>().SingleOrDefault<BindingBehaviorAttribute>();
				BindingBehaviorAttribute bindingBehaviorAttribute3 = bindingBehaviorAttribute2 ?? bindingBehaviorAttribute;
				if (bindingBehaviorAttribute3 != null)
				{
					BindingBehavior behavior = bindingBehaviorAttribute3.Behavior;
					if (behavior != BindingBehavior.Never)
					{
						if (behavior == BindingBehavior.Required)
						{
							requiredProperties.Add(propertyDescriptor.Name);
						}
					}
					else
					{
						skipProperties.Add(propertyDescriptor.Name);
					}
				}
			}
		}

		// Token: 0x060050D7 RID: 20695 RVA: 0x001169E4 File Offset: 0x00114BE4
		internal void ProcessComplexModel(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext, ComplexModel complexModel)
		{
			HashSet<string> hashSet;
			HashSet<string> hashSet2;
			MutableObjectModelBinder.GetRequiredPropertiesCollection(bindingContext.ModelType, out hashSet, out hashSet2);
			HashSet<string> hashSet3 = new HashSet<string>(hashSet);
			hashSet3.ExceptWith(complexModel.Results.Select<KeyValuePair<ModelMetadata, ComplexModelResult>, string>((KeyValuePair<ModelMetadata, ComplexModelResult> r) => r.Key.PropertyName));
			string text = hashSet3.FirstOrDefault<string>();
			if (text != null)
			{
				string text2 = ModelBinderUtil.CreatePropertyModelName(bindingContext.ModelName, text);
				throw Error.BindingBehavior_ValueNotFound(text2);
			}
			foreach (KeyValuePair<ModelMetadata, ComplexModelResult> keyValuePair in complexModel.Results)
			{
				ModelMetadata key = keyValuePair.Key;
				ComplexModelResult value = keyValuePair.Value;
				if (value != null)
				{
					this.SetProperty(modelBindingExecutionContext, bindingContext, key, value);
					bindingContext.ValidationNode.ChildNodes.Add(value.ValidationNode);
				}
			}
		}

		/// <summary>Sets the value of a specified property.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <param name="bindingContext">The binding context.</param>
		/// <param name="propertyMetadata">Metadata for the property to set.</param>
		/// <param name="complexModelResult">Validation information about the property.</param>
		// Token: 0x060050D8 RID: 20696 RVA: 0x00116AD0 File Offset: 0x00114CD0
		protected virtual void SetProperty(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext, ModelMetadata propertyMetadata, ComplexModelResult complexModelResult)
		{
			PropertyDescriptor propertyDescriptor = TypeDescriptorHelper.Get(bindingContext.ModelType).GetProperties().Find(propertyMetadata.PropertyName, true);
			if (propertyDescriptor == null || propertyDescriptor.IsReadOnly)
			{
				return;
			}
			object obj = complexModelResult.Model ?? MutableObjectModelBinder.GetPropertyDefaultValue(propertyDescriptor);
			propertyMetadata.Model = obj;
			if (obj == null)
			{
				string modelStateKey = complexModelResult.ValidationNode.ModelStateKey;
				if (bindingContext.ModelState.IsValidField(modelStateKey))
				{
					ModelValidator modelValidator = (from v in ModelValidatorProviders.Providers.GetValidators(propertyMetadata, modelBindingExecutionContext)
						where v.IsRequired
						select v).FirstOrDefault<ModelValidator>();
					if (modelValidator != null)
					{
						foreach (ModelValidationResult modelValidationResult in modelValidator.Validate(bindingContext.Model))
						{
							bindingContext.ModelState.AddModelError(modelStateKey, modelValidationResult.Message);
						}
					}
				}
			}
			if (obj != null || TypeHelpers.TypeAllowsNullValue(propertyDescriptor.PropertyType))
			{
				try
				{
					propertyDescriptor.SetValue(bindingContext.Model, obj);
					return;
				}
				catch (Exception ex)
				{
					string modelStateKey2 = complexModelResult.ValidationNode.ModelStateKey;
					if (bindingContext.ModelState.IsValidField(modelStateKey2))
					{
						bindingContext.ModelState.AddModelError(modelStateKey2, ex);
					}
					return;
				}
			}
			string modelStateKey3 = complexModelResult.ValidationNode.ModelStateKey;
			if (bindingContext.ModelState.IsValidField(modelStateKey3))
			{
				complexModelResult.ValidationNode.Validated += MutableObjectModelBinder.CreateNullCheckFailedHandler(modelBindingExecutionContext, propertyMetadata, obj);
			}
		}

		// Token: 0x04002AD2 RID: 10962
		private ModelMetadataProvider _metadataProvider;
	}
}
