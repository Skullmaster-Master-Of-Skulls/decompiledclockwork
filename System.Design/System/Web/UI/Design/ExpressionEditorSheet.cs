using System;
using System.ComponentModel;

namespace System.Web.UI.Design
{
	/// <summary>Represents a design-time editor sheet for a custom expression. This class must be inherited.</summary>
	// Token: 0x0200003E RID: 62
	public abstract class ExpressionEditorSheet
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.ExpressionEditorSheet" /> class.</summary>
		/// <param name="serviceProvider">A service provider implementation supplied by the designer host, used to obtain additional design-time services.</param>
		// Token: 0x06000230 RID: 560 RVA: 0x0000F116 File Offset: 0x0000D316
		protected ExpressionEditorSheet(IServiceProvider serviceProvider)
		{
			this._serviceProvider = serviceProvider;
		}

		/// <summary>Gets a value that indicates whether the expression string is valid.</summary>
		/// <returns>
		///   <see langword="true" />, if the expression string is valid; otherwise <see langword="false" />.</returns>
		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000231 RID: 561 RVA: 0x00003B0F File Offset: 0x00001D0F
		[Browsable(false)]
		public virtual bool IsValid
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets the service provider implementation that is used by the expression editor sheet.</summary>
		/// <returns>An <see cref="T:System.IServiceProvider" />, typically provided by the design host, that can be used to obtain additional design-time services.</returns>
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000232 RID: 562 RVA: 0x0000F125 File Offset: 0x0000D325
		[Browsable(false)]
		public IServiceProvider ServiceProvider
		{
			get
			{
				return this._serviceProvider;
			}
		}

		/// <summary>When overridden in a derived class, returns the expression string that is formed by the expression editor sheet property values.</summary>
		/// <returns>The custom expression string for the current property values.</returns>
		// Token: 0x06000233 RID: 563
		public abstract string GetExpression();

		// Token: 0x04000157 RID: 343
		private IServiceProvider _serviceProvider;
	}
}
