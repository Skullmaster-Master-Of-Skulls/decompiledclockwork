using System;
using System.Collections.ObjectModel;

namespace System.Web.ModelBinding
{
	/// <summary>Provides a container for model validation errors.</summary>
	// Token: 0x02000658 RID: 1624
	[Serializable]
	public class ModelErrorCollection : Collection<ModelError>
	{
		/// <summary>Adds a validation error to the collection using the specified exception.</summary>
		/// <param name="exception">The exception.</param>
		// Token: 0x06004FBE RID: 20414 RVA: 0x0011465E File Offset: 0x0011285E
		public void Add(Exception exception)
		{
			base.Add(new ModelError(exception));
		}

		/// <summary>Adds a validation error to the collection using the specified error message string.</summary>
		/// <param name="errorMessage">The error message string.</param>
		// Token: 0x06004FBF RID: 20415 RVA: 0x0011466C File Offset: 0x0011286C
		public void Add(string errorMessage)
		{
			base.Add(new ModelError(errorMessage));
		}
	}
}
