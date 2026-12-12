using System;

namespace System.Data.Services.Client
{
	/// <summary> Represents a parameter associated with a service action.  </summary>
	// Token: 0x0200002C RID: 44
	public sealed class BodyOperationParameter : OperationParameter
	{
		/// <summary> Instantiates a new BodyOperationParameter </summary>
		/// <param name="name">The name of the body operation parameter.</param>
		/// <param name="value">The value of the body operation parameter.</param>
		// Token: 0x0600014D RID: 333 RVA: 0x00008043 File Offset: 0x00006243
		public BodyOperationParameter(string name, object value)
			: base(name, value)
		{
		}
	}
}
