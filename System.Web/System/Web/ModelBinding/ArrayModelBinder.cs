using System;
using System.Collections.Generic;
using System.Linq;

namespace System.Web.ModelBinding
{
	/// <summary>Maps a browser request to an array.</summary>
	/// <typeparam name="TElement">The type of the array.</typeparam>
	// Token: 0x0200062B RID: 1579
	public class ArrayModelBinder<TElement> : CollectionModelBinder<TElement>
	{
		/// <summary>Converts the collection to an array.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <param name="bindingContext">The binding context.</param>
		/// <param name="newCollection">The new collection.</param>
		/// <returns>
		///     <see langword="true" /> in all cases.</returns>
		// Token: 0x06004ED1 RID: 20177 RVA: 0x00112219 File Offset: 0x00110419
		protected override bool CreateOrReplaceCollection(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext, IList<TElement> newCollection)
		{
			bindingContext.Model = newCollection.ToArray<TElement>();
			return true;
		}
	}
}
