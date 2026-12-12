using System;
using System.Net.Http.Formatting;
using System.Web.Http.ModelBinding;

namespace System.Web.Http.Validation
{
	/// <summary>This <see cref="T:System.Net.Http.Formatting.IFormatterLogger" /> logs formatter errors to the provided <see cref="T:System.Web.Http.ModelBinding.ModelStateDictionary" />.</summary>
	// Token: 0x0200017A RID: 378
	public class ModelStateFormatterLogger : IFormatterLogger
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Validation.ModelStateFormatterLogger" /> class.</summary>
		/// <param name="modelState">The model state.</param>
		/// <param name="prefix">The prefix.</param>
		// Token: 0x060009C8 RID: 2504 RVA: 0x0002026C File Offset: 0x0001E46C
		public ModelStateFormatterLogger(ModelStateDictionary modelState, string prefix)
		{
			if (modelState == null)
			{
				throw Error.ArgumentNull("modelState");
			}
			this._modelState = modelState;
			this._prefix = prefix;
		}

		/// <summary>Logs the specified model error.</summary>
		/// <param name="errorPath">The error path.</param>
		/// <param name="errorMessage">The error message.</param>
		// Token: 0x060009C9 RID: 2505 RVA: 0x00020290 File Offset: 0x0001E490
		public void LogError(string errorPath, string errorMessage)
		{
			if (errorPath == null)
			{
				throw Error.ArgumentNull("errorPath");
			}
			if (errorMessage == null)
			{
				throw Error.ArgumentNull("errorMessage");
			}
			string text = ModelBindingHelper.ConcatenateKeys(this._prefix, errorPath);
			this._modelState.AddModelError(text, errorMessage);
		}

		/// <summary>Logs the specified model error.</summary>
		/// <param name="errorPath">The error path.</param>
		/// <param name="exception">The error message.</param>
		// Token: 0x060009CA RID: 2506 RVA: 0x000202D4 File Offset: 0x0001E4D4
		public void LogError(string errorPath, Exception exception)
		{
			if (errorPath == null)
			{
				throw Error.ArgumentNull("errorPath");
			}
			if (exception == null)
			{
				throw Error.ArgumentNull("exception");
			}
			string text = ModelBindingHelper.ConcatenateKeys(this._prefix, errorPath);
			this._modelState.AddModelError(text, exception);
		}

		// Token: 0x040002E6 RID: 742
		private readonly ModelStateDictionary _modelState;

		// Token: 0x040002E7 RID: 743
		private readonly string _prefix;
	}
}
