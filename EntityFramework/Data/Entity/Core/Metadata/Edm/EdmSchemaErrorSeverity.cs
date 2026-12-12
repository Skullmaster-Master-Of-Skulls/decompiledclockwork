using System;

namespace System.Data.Entity.Core.Metadata.Edm
{
	/// <summary>
	/// Defines the different severities of errors that can occur when validating an Entity Framework model.
	/// </summary>
	// Token: 0x020004BE RID: 1214
	public enum EdmSchemaErrorSeverity
	{
		/// <summary>
		/// A warning that does not prevent the model from being used.
		/// </summary>
		// Token: 0x0400107B RID: 4219
		Warning,
		/// <summary>
		/// An error that prevents the model from being used.
		/// </summary>
		// Token: 0x0400107C RID: 4220
		Error
	}
}
