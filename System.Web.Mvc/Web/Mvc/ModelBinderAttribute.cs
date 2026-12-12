using System;
using System.Globalization;
using System.Web.Mvc.Properties;

namespace System.Web.Mvc
{
	/// <summary>Represents an attribute that is used to associate a model type to a model-builder type.</summary>
	// Token: 0x020001BF RID: 447
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface | AttributeTargets.Parameter, AllowMultiple = false, Inherited = false)]
	public sealed class ModelBinderAttribute : CustomModelBinderAttribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.ModelBinderAttribute" /> class.</summary>
		/// <param name="binderType">The type of the binder.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="binderType" /> parameter is null.</exception>
		// Token: 0x06000D36 RID: 3382 RVA: 0x000231EC File Offset: 0x000213EC
		public ModelBinderAttribute(Type binderType)
		{
			if (binderType == null)
			{
				throw new ArgumentNullException("binderType");
			}
			if (!typeof(IModelBinder).IsAssignableFrom(binderType))
			{
				string text = string.Format(CultureInfo.CurrentCulture, MvcResources.ModelBinderAttribute_TypeNotIModelBinder, new object[] { binderType.FullName });
				throw new ArgumentException(text, "binderType");
			}
			this.BinderType = binderType;
		}

		/// <summary>Gets or sets the type of the binder.</summary>
		/// <returns>The type of the binder.</returns>
		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000D37 RID: 3383 RVA: 0x00023259 File Offset: 0x00021459
		// (set) Token: 0x06000D38 RID: 3384 RVA: 0x00023261 File Offset: 0x00021461
		public Type BinderType { get; private set; }

		/// <summary>Retrieves an instance of the model binder.</summary>
		/// <returns>A reference to an object that implements the <see cref="T:System.Web.Mvc.IModelBinder" /> interface.</returns>
		/// <exception cref="T:System.InvalidOperationException">An error occurred while an instance of the model binder was being created.</exception>
		// Token: 0x06000D39 RID: 3385 RVA: 0x0002326C File Offset: 0x0002146C
		public override IModelBinder GetBinder()
		{
			IModelBinder modelBinder;
			try
			{
				modelBinder = (IModelBinder)Activator.CreateInstance(this.BinderType);
			}
			catch (Exception ex)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, MvcResources.ModelBinderAttribute_ErrorCreatingModelBinder, new object[] { this.BinderType.FullName }), ex);
			}
			return modelBinder;
		}
	}
}
