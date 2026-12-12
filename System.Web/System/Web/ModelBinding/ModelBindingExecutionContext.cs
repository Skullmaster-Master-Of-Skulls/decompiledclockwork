using System;
using System.Collections.Generic;

namespace System.Web.ModelBinding
{
	/// <summary>Encapsulates all of the information that is external to the model binding system that the model binding system needs. </summary>
	// Token: 0x02000688 RID: 1672
	public class ModelBindingExecutionContext
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.ModelBindingExecutionContext" /> class, using the HTTP context and the model state.</summary>
		/// <param name="httpContext">The HTTP context.</param>
		/// <param name="modelState">The model state.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="httpContext" /> or <paramref name="modelState" /> parameter is <see langword="null" />.</exception>
		// Token: 0x060050FC RID: 20732 RVA: 0x00117021 File Offset: 0x00115221
		public ModelBindingExecutionContext(HttpContextBase httpContext, ModelStateDictionary modelState)
		{
			if (httpContext == null)
			{
				throw new ArgumentNullException("httpContext");
			}
			if (modelState == null)
			{
				throw new ArgumentNullException("modelState");
			}
			this._httpContext = httpContext;
			this._modelState = modelState;
		}

		/// <summary>Gets the HTTP context.</summary>
		/// <returns>The HTTP context.</returns>
		// Token: 0x17001741 RID: 5953
		// (get) Token: 0x060050FD RID: 20733 RVA: 0x0011705E File Offset: 0x0011525E
		public virtual HttpContextBase HttpContext
		{
			get
			{
				return this._httpContext;
			}
		}

		/// <summary>Gets the model state.</summary>
		/// <returns>The model state.</returns>
		// Token: 0x17001742 RID: 5954
		// (get) Token: 0x060050FE RID: 20734 RVA: 0x00117066 File Offset: 0x00115266
		public virtual ModelStateDictionary ModelState
		{
			get
			{
				return this._modelState;
			}
		}

		/// <summary>Stores an object that contains values that are used for model binding and that will be accessed by using the <see cref="M:System.Web.ModelBinding.ModelBindingExecutionContext.GetService``1" /> method.</summary>
		/// <param name="service">The object that contains values to store.</param>
		/// <typeparam name="TService">The type of the object that contains values to store.</typeparam>
		// Token: 0x060050FF RID: 20735 RVA: 0x0011706E File Offset: 0x0011526E
		public virtual void PublishService<TService>(TService service)
		{
			this._services[typeof(TService)] = service;
		}

		/// <summary>Gets an object that contains values that are used for model binding and that have been stored by using the <see cref="M:System.Web.ModelBinding.ModelBindingExecutionContext.PublishService``1(``0)" /> method. </summary>
		/// <typeparam name="TService">The type of the object that contains values that are used for model binding.</typeparam>
		/// <returns>The object that contains values that are used for model binding.</returns>
		// Token: 0x06005100 RID: 20736 RVA: 0x0011708B File Offset: 0x0011528B
		public virtual TService GetService<TService>()
		{
			return (TService)((object)this._services[typeof(TService)]);
		}

		/// <summary>Gets an object that contains values that are used for model binding and that have been stored by using the <see cref="M:System.Web.ModelBinding.ModelBindingExecutionContext.PublishService``1(``0)" /> method.</summary>
		/// <typeparam name="TService">The type of the object that contains values that are used for model binding.</typeparam>
		/// <returns>The object that contains values that are used for model binding, or the default value of <paramref name="TService" /> if the requested object is not found.</returns>
		// Token: 0x06005101 RID: 20737 RVA: 0x001170A8 File Offset: 0x001152A8
		public virtual TService TryGetService<TService>()
		{
			if (this._services.ContainsKey(typeof(TService)))
			{
				return (TService)((object)this._services[typeof(TService)]);
			}
			return default(TService);
		}

		// Token: 0x04002ADA RID: 10970
		private Dictionary<Type, object> _services = new Dictionary<Type, object>();

		// Token: 0x04002ADB RID: 10971
		private HttpContextBase _httpContext;

		// Token: 0x04002ADC RID: 10972
		private ModelStateDictionary _modelState;
	}
}
