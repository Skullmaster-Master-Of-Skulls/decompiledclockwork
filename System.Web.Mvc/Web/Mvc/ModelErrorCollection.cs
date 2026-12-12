using System;
using System.Collections.ObjectModel;

namespace System.Web.Mvc
{
	/// <summary>A collection of <see cref="T:System.Web.Mvc.ModelError" /> instances.</summary>
	// Token: 0x020001C3 RID: 451
	[Serializable]
	public class ModelErrorCollection : Collection<ModelError>
	{
		/// <summary>Adds the specified <see cref="T:System.Exception" /> object to the model-error collection.</summary>
		/// <param name="exception">The exception.</param>
		// Token: 0x06000D60 RID: 3424 RVA: 0x0002367A File Offset: 0x0002187A
		public void Add(Exception exception)
		{
			base.Add(new ModelError(exception));
		}

		/// <summary>Adds the specified error message to the model-error collection.</summary>
		/// <param name="errorMessage">The error message.</param>
		// Token: 0x06000D61 RID: 3425 RVA: 0x00023688 File Offset: 0x00021888
		public void Add(string errorMessage)
		{
			base.Add(new ModelError(errorMessage));
		}
	}
}
