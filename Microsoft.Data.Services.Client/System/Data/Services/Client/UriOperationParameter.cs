using System;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Represents a parameter associated with a service operation  or a service function.
	/// </summary>
	// Token: 0x02000126 RID: 294
	public sealed class UriOperationParameter : OperationParameter
	{
		/// <summary> Instantiates a new UriOperationParameter </summary>
		/// <param name="name">The name of the uri operation parameter.</param>
		/// <param name="value">The value of the uri operation parameter.</param>
		// Token: 0x060009D8 RID: 2520 RVA: 0x0002823E File Offset: 0x0002643E
		public UriOperationParameter(string name, object value)
			: base(name, value)
		{
		}
	}
}
