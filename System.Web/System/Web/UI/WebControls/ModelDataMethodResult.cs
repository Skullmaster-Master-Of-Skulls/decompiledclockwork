using System;
using System.Collections.Specialized;

namespace System.Web.UI.WebControls
{
	/// <summary>Encapsulates the result of a data method operation.</summary>
	// Token: 0x02000368 RID: 872
	public class ModelDataMethodResult
	{
		/// <summary>Gets the return value of the data method.</summary>
		/// <returns>The return value of the data method: an <see cref="T:System.Collections.IEnumerable" /> collection for a select operation, or an integer indicating the number of affected rows for update, delete, and insert operations.</returns>
		// Token: 0x17000B2B RID: 2859
		// (get) Token: 0x06002851 RID: 10321 RVA: 0x0008268B File Offset: 0x0008088B
		// (set) Token: 0x06002852 RID: 10322 RVA: 0x00082693 File Offset: 0x00080893
		public object ReturnValue { get; private set; }

		/// <summary>Gets a read-only dictionary that contains the values of <see langword="out" /> and <see langword="ref" /> parameters.</summary>
		/// <returns>A dictionary that contains the values of <see langword="out" /> and <see langword="ref" /> parameters.</returns>
		// Token: 0x17000B2C RID: 2860
		// (get) Token: 0x06002853 RID: 10323 RVA: 0x0008269C File Offset: 0x0008089C
		public OrderedDictionary OutputParameters
		{
			get
			{
				return this._outputParameters;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.ModelDataMethodResult" /> class.</summary>
		/// <param name="returnValue">The return value of the data method.</param>
		/// <param name="outputParameters">A dictionary that contains the values of <see langword="out" /> and <see langword="ref" /> parameters.</param>
		// Token: 0x06002854 RID: 10324 RVA: 0x000826A4 File Offset: 0x000808A4
		public ModelDataMethodResult(object returnValue, OrderedDictionary outputParameters)
		{
			this.ReturnValue = returnValue;
			outputParameters = outputParameters ?? new OrderedDictionary(StringComparer.OrdinalIgnoreCase);
			this._outputParameters = outputParameters.AsReadOnly();
		}

		// Token: 0x04001DEB RID: 7659
		private OrderedDictionary _outputParameters;
	}
}
