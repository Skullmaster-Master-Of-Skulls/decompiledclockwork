using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a class that can self-validate.
	/// </summary>
	// Token: 0x02000027 RID: 39
	internal interface ISelfValidate
	{
		/// <summary>
		/// Validates this instance.
		/// </summary>
		// Token: 0x060001E1 RID: 481
		void Validate();
	}
}
