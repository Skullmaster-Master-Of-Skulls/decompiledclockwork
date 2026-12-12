using System;
using System.Linq;

namespace System.Web.ModelBinding
{
	/// <summary>Gets a model binder for binary data.</summary>
	// Token: 0x0200062C RID: 1580
	public sealed class BinaryDataModelBinderProvider : ModelBinderProvider
	{
		/// <summary>Returns a model binder for binary data.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <param name="bindingContext">The binding context.</param>
		/// <returns>The model binder, or <see langword="null" /> if the attempt to get a model binder is unsuccessful.</returns>
		// Token: 0x06004ED3 RID: 20179 RVA: 0x00112230 File Offset: 0x00110430
		public override IModelBinder GetBinder(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			return (from provider in BinaryDataModelBinderProvider._providers
				let binder = provider.GetBinder(modelBindingExecutionContext, bindingContext)
				where binder != null
				select binder).FirstOrDefault<IModelBinder>();
		}

		// Token: 0x04002A4E RID: 10830
		private static readonly ModelBinderProvider[] _providers = new ModelBinderProvider[]
		{
			new SimpleModelBinderProvider(typeof(byte[]), new BinaryDataModelBinderProvider.ByteArrayExtensibleModelBinder())
		};

		// Token: 0x02000A15 RID: 2581
		private class ByteArrayExtensibleModelBinder : IModelBinder
		{
			// Token: 0x06006DE1 RID: 28129 RVA: 0x001889B0 File Offset: 0x00186BB0
			public bool BindModel(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
			{
				ModelBinderUtil.ValidateBindingContext(bindingContext);
				ValueProviderResult value = bindingContext.UnvalidatedValueProvider.GetValue(bindingContext.ModelName);
				if (value == null)
				{
					return false;
				}
				string text = (string)value.ConvertTo(typeof(string));
				if (string.IsNullOrEmpty(text))
				{
					return false;
				}
				string text2 = text.Replace("\"", string.Empty);
				bool flag;
				try
				{
					bindingContext.Model = this.ConvertByteArray(Convert.FromBase64String(text2));
					flag = true;
				}
				catch
				{
					flag = false;
				}
				return flag;
			}

			// Token: 0x06006DE2 RID: 28130 RVA: 0x000363DC File Offset: 0x000345DC
			protected virtual object ConvertByteArray(byte[] originalModel)
			{
				return originalModel;
			}
		}
	}
}
