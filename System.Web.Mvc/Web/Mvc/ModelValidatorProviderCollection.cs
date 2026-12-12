using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace System.Web.Mvc
{
	/// <summary>No content here will be updated; please do not add material here.</summary>
	// Token: 0x0200013B RID: 315
	public class ModelValidatorProviderCollection : Collection<ModelValidatorProvider>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.ModelValidatorProviderCollection" /> class.</summary>
		// Token: 0x06000823 RID: 2083 RVA: 0x000164E4 File Offset: 0x000146E4
		public ModelValidatorProviderCollection()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.ModelValidatorProviderCollection" /> class using a list of model-validation providers.</summary>
		/// <param name="list">A list of model-validation providers.</param>
		// Token: 0x06000824 RID: 2084 RVA: 0x000164EC File Offset: 0x000146EC
		public ModelValidatorProviderCollection(IList<ModelValidatorProvider> list)
			: base(list)
		{
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x000164F5 File Offset: 0x000146F5
		internal ModelValidatorProviderCollection(IList<ModelValidatorProvider> list, IDependencyResolver dependencyResolver)
			: base(list)
		{
			this._dependencyResolver = dependencyResolver;
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000826 RID: 2086 RVA: 0x00016508 File Offset: 0x00014708
		internal ModelValidatorProvider[] CombinedItems
		{
			get
			{
				ModelValidatorProvider[] array = this._combinedItems;
				if (array == null)
				{
					array = MultiServiceResolver.GetCombined<ModelValidatorProvider>(base.Items, this._dependencyResolver);
					this._combinedItems = array;
				}
				return array;
			}
		}

		/// <summary>Removes all elements from the collection.</summary>
		// Token: 0x06000827 RID: 2087 RVA: 0x00016539 File Offset: 0x00014739
		protected override void ClearItems()
		{
			this._combinedItems = null;
			base.ClearItems();
		}

		/// <summary>Inserts a model-validator provider into the collection.</summary>
		/// <param name="index">The zero-based index at which item should be inserted.</param>
		/// <param name="item">The model-validator provider object to insert.</param>
		// Token: 0x06000828 RID: 2088 RVA: 0x00016548 File Offset: 0x00014748
		protected override void InsertItem(int index, ModelValidatorProvider item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			this._combinedItems = null;
			base.InsertItem(index, item);
		}

		/// <summary>Removes the element at the specified index of the collection.</summary>
		/// <param name="index">The zero-based index of the element to remove.</param>
		// Token: 0x06000829 RID: 2089 RVA: 0x00016567 File Offset: 0x00014767
		protected override void RemoveItem(int index)
		{
			this._combinedItems = null;
			base.RemoveItem(index);
		}

		/// <summary>Replaces the model-validator provider element at the specified index.</summary>
		/// <param name="index">The zero-based index of the model-validator provider element to replace.</param>
		/// <param name="item">The new value for the model-validator provider element.</param>
		// Token: 0x0600082A RID: 2090 RVA: 0x00016577 File Offset: 0x00014777
		protected override void SetItem(int index, ModelValidatorProvider item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			this._combinedItems = null;
			base.SetItem(index, item);
		}

		/// <summary>Returns the list of model validators.</summary>
		/// <returns>The list of model validators.</returns>
		/// <param name="metadata">The model metadata.</param>
		/// <param name="context">The controller context.</param>
		// Token: 0x0600082B RID: 2091 RVA: 0x00016798 File Offset: 0x00014998
		public IEnumerable<ModelValidator> GetValidators(ModelMetadata metadata, ControllerContext context)
		{
			foreach (ModelValidatorProvider provider in this.CombinedItems)
			{
				foreach (ModelValidator validator in provider.GetValidators(metadata, context))
				{
					yield return validator;
				}
			}
			yield break;
		}

		// Token: 0x04000241 RID: 577
		private ModelValidatorProvider[] _combinedItems;

		// Token: 0x04000242 RID: 578
		private IDependencyResolver _dependencyResolver;
	}
}
