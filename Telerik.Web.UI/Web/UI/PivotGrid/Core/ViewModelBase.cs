using System;
using System.ComponentModel;
using System.Diagnostics;

namespace Telerik.Web.UI.PivotGrid.Core
{
	/// <summary>
	/// Base class for all ViewModel classes.
	/// It provides support for property change notifications and has a DisplayName property.
	/// This class is abstract.
	/// </summary>
	// Token: 0x02000CDD RID: 3293
	public abstract class ViewModelBase : INotifyPropertyChanged, IDisposable
	{
		/// <summary>
		/// Raised when a property on this object has a new value.
		/// </summary>
		// Token: 0x1400012E RID: 302
		// (add) Token: 0x06007B17 RID: 31511 RVA: 0x001C43AC File Offset: 0x001C25AC
		// (remove) Token: 0x06007B18 RID: 31512 RVA: 0x001C43E4 File Offset: 0x001C25E4
		public event PropertyChangedEventHandler PropertyChanged;

		/// <summary>
		/// Warns the developer if this object does not have
		/// a public property with the specified name. This 
		/// method does not exist in a Release build.
		/// </summary>
		// Token: 0x06007B19 RID: 31513 RVA: 0x001C4419 File Offset: 0x001C2619
		[DebuggerStepThrough]
		[Conditional("DEBUG")]
		protected void VerifyPropertyName(string propertyName)
		{
			base.GetType().GetProperty(propertyName) == null;
		}

		/// <summary>
		/// Performs application-defined tasks associated with freeing, releasing,
		/// or resetting unmanaged resources.
		/// </summary>
		// Token: 0x06007B1A RID: 31514 RVA: 0x001C442E File Offset: 0x001C262E
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06007B1B RID: 31515 RVA: 0x001C443D File Offset: 0x001C263D
		internal void RaisePropertyChanged(string propertyName)
		{
			this.OnPropertyChanged(propertyName);
		}

		/// <summary>
		/// Raises this object's <see cref="E:Telerik.Web.UI.PivotGrid.Core.ViewModelBase.PropertyChanged" /> event.
		/// </summary>
		/// <param name="propertyName">The property that has a new value.</param>
		// Token: 0x06007B1C RID: 31516 RVA: 0x001C4448 File Offset: 0x001C2648
		protected virtual void OnPropertyChanged(string propertyName)
		{
			PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
			if (propertyChanged != null)
			{
				PropertyChangedEventArgs e = new PropertyChangedEventArgs(propertyName);
				propertyChanged(this, e);
			}
		}

		/// <summary>
		/// Releases unmanaged and - optionally - managed resources.
		/// </summary>
		/// <param name="disposing"><c>true</c> to release both managed and unmanaged resources.
		/// <c>false</c> to release only unmanaged resources.</param>
		// Token: 0x06007B1D RID: 31517 RVA: 0x001C446E File Offset: 0x001C266E
		protected virtual void Dispose(bool disposing)
		{
		}
	}
}
