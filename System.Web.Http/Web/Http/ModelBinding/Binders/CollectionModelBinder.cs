using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Http.Controllers;
using System.Web.Http.Internal;
using System.Web.Http.ValueProviders;
using System.Web.Http.ValueProviders.Providers;

namespace System.Web.Http.ModelBinding.Binders
{
	/// <summary>Maps a browser request to a collection.</summary>
	/// <typeparam name="TElement">The type of the collection.</typeparam>
	// Token: 0x0200013B RID: 315
	public class CollectionModelBinder<TElement> : IModelBinder
	{
		// Token: 0x060007D9 RID: 2009 RVA: 0x0001A190 File Offset: 0x00018390
		private static List<TElement> BindComplexCollection(HttpActionContext actionContext, ModelBindingContext bindingContext)
		{
			string text = ModelBindingHelper.CreatePropertyModelName(bindingContext.ModelName, "index");
			ValueProviderResult value = bindingContext.ValueProvider.GetValue(text);
			IEnumerable<string> indexNamesFromValueProviderResult = CollectionModelBinderUtil.GetIndexNamesFromValueProviderResult(value);
			return CollectionModelBinder<TElement>.BindComplexCollectionFromIndexes(actionContext, bindingContext, indexNamesFromValueProviderResult);
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x0001A1CC File Offset: 0x000183CC
		internal static List<TElement> BindComplexCollectionFromIndexes(HttpActionContext actionContext, ModelBindingContext bindingContext, IEnumerable<string> indexNames)
		{
			bool flag;
			if (indexNames != null)
			{
				flag = true;
			}
			else
			{
				flag = false;
				indexNames = CollectionModelBinderUtil.GetZeroBasedIndexes();
			}
			List<TElement> list = new List<TElement>();
			foreach (string text in indexNames)
			{
				string text2 = ModelBindingHelper.CreateIndexModelName(bindingContext.ModelName, text);
				ModelBindingContext modelBindingContext = new ModelBindingContext(bindingContext)
				{
					ModelMetadata = actionContext.GetMetadataProvider().GetMetadataForType(null, typeof(TElement)),
					ModelName = text2
				};
				bool flag2 = false;
				object obj = null;
				if (actionContext.Bind(modelBindingContext))
				{
					flag2 = true;
					obj = modelBindingContext.Model;
					bindingContext.ValidationNode.ChildNodes.Add(modelBindingContext.ValidationNode);
				}
				if (!flag2 && !flag)
				{
					break;
				}
				list.Add(ModelBindingHelper.CastOrDefault<TElement>(obj));
			}
			return list;
		}

		/// <summary>Binds the model by using the specified execution context and binding context.</summary>
		/// <returns>true if model binding is successful; otherwise, false.</returns>
		/// <param name="actionContext">The action context.</param>
		/// <param name="bindingContext">The binding context.</param>
		// Token: 0x060007DB RID: 2011 RVA: 0x0001A2B4 File Offset: 0x000184B4
		public virtual bool BindModel(HttpActionContext actionContext, ModelBindingContext bindingContext)
		{
			ModelBindingHelper.ValidateBindingContext(bindingContext);
			if (!bindingContext.ValueProvider.ContainsPrefix(bindingContext.ModelName))
			{
				return false;
			}
			ValueProviderResult value = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
			List<TElement> list = ((value != null) ? CollectionModelBinder<TElement>.BindSimpleCollection(actionContext, bindingContext, value.RawValue, value.Culture) : CollectionModelBinder<TElement>.BindComplexCollection(actionContext, bindingContext));
			return this.CreateOrReplaceCollection(actionContext, bindingContext, list);
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x0001A31C File Offset: 0x0001851C
		internal static List<TElement> BindSimpleCollection(HttpActionContext actionContext, ModelBindingContext bindingContext, object rawValue, CultureInfo culture)
		{
			if (rawValue == null)
			{
				return null;
			}
			List<TElement> list = new List<TElement>();
			object[] array = ModelBindingHelper.RawValueToObjectArray(rawValue);
			foreach (object obj in array)
			{
				ModelBindingContext modelBindingContext = new ModelBindingContext(bindingContext)
				{
					ModelMetadata = actionContext.GetMetadataProvider().GetMetadataForType(null, typeof(TElement)),
					ModelName = bindingContext.ModelName,
					ValueProvider = new CompositeValueProvider
					{
						new ElementalValueProvider(bindingContext.ModelName, obj, culture),
						bindingContext.ValueProvider
					}
				};
				object obj2 = null;
				if (actionContext.Bind(modelBindingContext))
				{
					obj2 = modelBindingContext.Model;
					bindingContext.ValidationNode.ChildNodes.Add(modelBindingContext.ValidationNode);
				}
				list.Add(ModelBindingHelper.CastOrDefault<TElement>(obj2));
			}
			return list;
		}

		/// <summary>Provides a way for derived classes to manipulate the collection before returning it from the binder.</summary>
		/// <returns>true in all cases.</returns>
		/// <param name="actionContext">The action context.</param>
		/// <param name="bindingContext">The binding context.</param>
		/// <param name="newCollection">The new collection.</param>
		// Token: 0x060007DD RID: 2013 RVA: 0x0001A402 File Offset: 0x00018602
		protected virtual bool CreateOrReplaceCollection(HttpActionContext actionContext, ModelBindingContext bindingContext, IList<TElement> newCollection)
		{
			CollectionModelBinderUtil.CreateOrReplaceCollection<TElement>(bindingContext, newCollection, () => new List<TElement>());
			return true;
		}
	}
}
