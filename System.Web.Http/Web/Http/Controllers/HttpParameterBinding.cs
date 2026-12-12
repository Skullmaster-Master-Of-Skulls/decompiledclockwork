using System;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Metadata;

namespace System.Web.Http.Controllers
{
	/// <summary> Describes how a parameter is bound. The binding should be static (based purely on the descriptor) and  can be shared across requests.  </summary>
	// Token: 0x020000C5 RID: 197
	public abstract class HttpParameterBinding
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Controllers.HttpParameterBinding" /> class.</summary>
		/// <param name="descriptor">An <see cref="T:System.Web.Http.Controllers.HttpParameterDescriptor" /> that describes the parameters.</param>
		// Token: 0x06000484 RID: 1156 RVA: 0x0000E688 File Offset: 0x0000C888
		protected HttpParameterBinding(HttpParameterDescriptor descriptor)
		{
			if (descriptor == null)
			{
				throw Error.ArgumentNull("descriptor");
			}
			this._descriptor = descriptor;
		}

		/// <summary>Returns a value indicating whether this <see cref="T:System.Web.Http.Controllers.HttpParameterBinding" /> instance will read the entity body of the HTTP message.</summary>
		/// <returns>true if this <see cref="T:System.Web.Http.Controllers.HttpParameterBinding" /> will read the entity body; otherwise, false.</returns>
		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x0000E6A5 File Offset: 0x0000C8A5
		public virtual bool WillReadBody
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value that indicates whether the binding was successful.</summary>
		/// <returns>true if the binding was successful; otherwise, false.</returns>
		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000486 RID: 1158 RVA: 0x0000E6A8 File Offset: 0x0000C8A8
		public bool IsValid
		{
			get
			{
				return this.ErrorMessage == null;
			}
		}

		/// <summary>If the binding is invalid, gets an error message that describes the binding error.</summary>
		/// <returns>An error message. If the binding was successful, the value is null.</returns>
		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x0000E6B3 File Offset: 0x0000C8B3
		public virtual string ErrorMessage
		{
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Http.Controllers.HttpParameterDescriptor" /> that was used to initialize this instance.</summary>
		/// <returns>The <see cref="T:System.Web.Http.Controllers.HttpParameterDescriptor" /> instance.</returns>
		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x0000E6B6 File Offset: 0x0000C8B6
		public HttpParameterDescriptor Descriptor
		{
			get
			{
				return this._descriptor;
			}
		}

		/// <summary>Asynchronously executes the binding for the given request.</summary>
		/// <returns>A task object representing the asynchronous operation.</returns>
		/// <param name="metadataProvider">Metadata provider to use for validation.</param>
		/// <param name="actionContext">The action context for the binding. The action context contains the parameter dictionary that will get populated with the parameter.</param>
		/// <param name="cancellationToken">Cancellation token for cancelling the binding operation.</param>
		// Token: 0x06000489 RID: 1161
		public abstract Task ExecuteBindingAsync(ModelMetadataProvider metadataProvider, HttpActionContext actionContext, CancellationToken cancellationToken);

		/// <summary> Gets the parameter value from argument dictionary of the action context.</summary>
		/// <returns>The value for this parameter in the given action context, or null if the parameter has not yet been set.</returns>
		/// <param name="actionContext">The action context.</param>
		// Token: 0x0600048A RID: 1162 RVA: 0x0000E6C0 File Offset: 0x0000C8C0
		protected object GetValue(HttpActionContext actionContext)
		{
			if (actionContext == null)
			{
				throw Error.ArgumentNull("actionContext");
			}
			object obj;
			actionContext.ActionArguments.TryGetValue(this.Descriptor.ParameterName, out obj);
			return obj;
		}

		/// <summary>Sets the result of this parameter binding in the argument dictionary of the action context.  </summary>
		/// <param name="actionContext">The action context.</param>
		/// <param name="value">The parameter value.</param>
		// Token: 0x0600048B RID: 1163 RVA: 0x0000E6F5 File Offset: 0x0000C8F5
		protected void SetValue(HttpActionContext actionContext, object value)
		{
			if (actionContext == null)
			{
				throw Error.ArgumentNull("actionContext");
			}
			actionContext.ActionArguments[this.Descriptor.ParameterName] = value;
		}

		// Token: 0x04000158 RID: 344
		private readonly HttpParameterDescriptor _descriptor;
	}
}
