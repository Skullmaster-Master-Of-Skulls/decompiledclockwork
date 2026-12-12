using System;

namespace Telerik.Web.Apoc
{
	/// <summary>
	///     A class containing event data for the Error, Warning and Info 
	///     events defined in <see cref="T:Telerik.Web.Apoc.ApocDriver" />.
	/// </summary>
	// Token: 0x02001373 RID: 4979
	public class ApocEventArgs : EventArgs
	{
		/// <summary>
		///     Initialises a new instance of the <i>ApocEventArgs</i> class.
		/// </summary>
		/// <param name="message">The text of the event message.</param>
		// Token: 0x0600CFE6 RID: 53222 RVA: 0x002E129F File Offset: 0x002DF49F
		public ApocEventArgs(string message)
		{
			this.message = message;
		}

		/// <summary>
		///     Retrieves the event message.
		/// </summary>
		/// <returns>A string which may be null.</returns>
		// Token: 0x0600CFE7 RID: 53223 RVA: 0x002E12AE File Offset: 0x002DF4AE
		public string GetMessage()
		{
			return this.message;
		}

		/// <summary>
		///     Converts this <i>ApocEventArgs</i> to a string.
		/// </summary>
		/// <returns>
		///     A string representation of this class which is identical 
		///     to <see cref="M:Telerik.Web.Apoc.ApocEventArgs.GetMessage" />.
		/// </returns>
		// Token: 0x0600CFE8 RID: 53224 RVA: 0x002E12B6 File Offset: 0x002DF4B6
		public override string ToString()
		{
			return this.GetMessage();
		}

		// Token: 0x040037B9 RID: 14265
		private string message;
	}
}
