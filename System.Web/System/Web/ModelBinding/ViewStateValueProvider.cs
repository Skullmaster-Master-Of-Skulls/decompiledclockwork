using System;
using System.Web.UI;

namespace System.Web.ModelBinding
{
	/// <summary>Represents a value provider for view state values.</summary>
	// Token: 0x02000692 RID: 1682
	public sealed class ViewStateValueProvider : SimpleValueProvider
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.ViewStateValueProvider" /> class by using the execution context.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		// Token: 0x06005122 RID: 20770 RVA: 0x00116CE6 File Offset: 0x00114EE6
		public ViewStateValueProvider(ModelBindingExecutionContext modelBindingExecutionContext)
			: base(modelBindingExecutionContext)
		{
		}

		// Token: 0x06005123 RID: 20771 RVA: 0x00117480 File Offset: 0x00115680
		protected override object FetchValue(string key)
		{
			StateBag service = base.ModelBindingExecutionContext.GetService<StateBag>();
			if (service != null)
			{
				return service[key];
			}
			return null;
		}
	}
}
