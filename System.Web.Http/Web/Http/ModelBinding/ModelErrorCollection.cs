using System;
using System.Collections.ObjectModel;

namespace System.Web.Http.ModelBinding
{
	/// <summary>Represents a collection of <see cref="T:System.Web.Http.ModelBinding.ModelError" /> instances.</summary>
	// Token: 0x0200014E RID: 334
	[Serializable]
	public class ModelErrorCollection : Collection<ModelError>
	{
		/// <summary>Adds the specified Exception object to the model-error collection.</summary>
		/// <param name="exception">The exception.</param>
		// Token: 0x0600084D RID: 2125 RVA: 0x0001AE0C File Offset: 0x0001900C
		public void Add(Exception exception)
		{
			base.Add(new ModelError(exception));
		}

		/// <summary>Adds the specified error message to the model-error collection.</summary>
		/// <param name="errorMessage">The error message.</param>
		// Token: 0x0600084E RID: 2126 RVA: 0x0001AE1A File Offset: 0x0001901A
		public void Add(string errorMessage)
		{
			base.Add(new ModelError(errorMessage));
		}
	}
}
