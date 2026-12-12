using System;
using System.Collections;

namespace System.ComponentModel.Design
{
	/// <summary>Provides data for the <see cref="E:System.ComponentModel.Design.DesignSurface.Loaded" /> event. This class cannot be inherited.</summary>
	// Token: 0x020001D0 RID: 464
	public sealed class LoadedEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.LoadedEventArgs" /> class.</summary>
		/// <param name="succeeded">
		///   <see langword="true" /> to indicate that the designer load was successful; otherwise, <see langword="false" />.</param>
		/// <param name="errors">A collection of errors that occurred while the designer was loading.</param>
		// Token: 0x06001139 RID: 4409 RVA: 0x0005F111 File Offset: 0x0005D311
		public LoadedEventArgs(bool succeeded, ICollection errors)
		{
			this._succeeded = succeeded;
			this._errors = errors;
			if (this._errors == null)
			{
				this._errors = new object[0];
			}
		}

		/// <summary>Gets a collection of errors that occurred while the designer was loading.</summary>
		/// <returns>A collection of errors that occurred while the designer was loading.</returns>
		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x0600113A RID: 4410 RVA: 0x0005F13B File Offset: 0x0005D33B
		public ICollection Errors
		{
			get
			{
				return this._errors;
			}
		}

		/// <summary>Gets a value that indicates whether the designer load was successful.</summary>
		/// <returns>
		///   <see langword="true" /> if the designer load was successful; otherwise, <see langword="false" />.</returns>
		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x0600113B RID: 4411 RVA: 0x0005F143 File Offset: 0x0005D343
		public bool HasSucceeded
		{
			get
			{
				return this._succeeded;
			}
		}

		// Token: 0x040009B3 RID: 2483
		private bool _succeeded;

		// Token: 0x040009B4 RID: 2484
		private ICollection _errors;
	}
}
