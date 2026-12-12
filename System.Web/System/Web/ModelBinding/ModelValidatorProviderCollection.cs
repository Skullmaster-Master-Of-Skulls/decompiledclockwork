using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace System.Web.ModelBinding
{
	/// <summary>Provides a container for a collection of validation providers.</summary>
	// Token: 0x02000661 RID: 1633
	public class ModelValidatorProviderCollection : Collection<ModelValidatorProvider>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.ModelValidatorProviderCollection" /> class.</summary>
		// Token: 0x0600502A RID: 20522 RVA: 0x00114E54 File Offset: 0x00113054
		public ModelValidatorProviderCollection()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.ModelValidatorProviderCollection" /> class using an existing collection.</summary>
		/// <param name="list">The collection of validator providers.</param>
		// Token: 0x0600502B RID: 20523 RVA: 0x00114E5C File Offset: 0x0011305C
		public ModelValidatorProviderCollection(IList<ModelValidatorProvider> list)
			: base(list)
		{
		}

		/// <summary>Inserts a validator provider into the collection.</summary>
		/// <param name="index">The zero-based index at which item should be inserted.</param>
		/// <param name="item">The model-validator provider object to insert.</param>
		// Token: 0x0600502C RID: 20524 RVA: 0x00114E65 File Offset: 0x00113065
		protected override void InsertItem(int index, ModelValidatorProvider item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			base.InsertItem(index, item);
		}

		/// <summary>Replaces the model-validator provider element at the specified index.</summary>
		/// <param name="index">The zero-based index of the model-validator provider element to replace.</param>
		/// <param name="item">The new value for the model-validator provider element.</param>
		// Token: 0x0600502D RID: 20525 RVA: 0x00114E7D File Offset: 0x0011307D
		protected override void SetItem(int index, ModelValidatorProvider item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			base.SetItem(index, item);
		}

		/// <summary>Returns the collection of validators.</summary>
		/// <param name="metadata">The metadata.</param>
		/// <param name="context">The execution context.</param>
		/// <returns>The validators.</returns>
		// Token: 0x0600502E RID: 20526 RVA: 0x00114E98 File Offset: 0x00113098
		public IEnumerable<ModelValidator> GetValidators(ModelMetadata metadata, ModelBindingExecutionContext context)
		{
			return this.SelectMany<ModelValidatorProvider, ModelValidator>((ModelValidatorProvider provider) => provider.GetValidators(metadata, context));
		}
	}
}
