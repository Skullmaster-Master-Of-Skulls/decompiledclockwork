using System;

namespace System.Web.UI
{
	/// <summary>Acts as the property entry for event handlers.</summary>
	// Token: 0x02000285 RID: 645
	public class EventEntry
	{
		/// <summary>Gets or sets the name of the method that handles the event.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the event handler method name.</returns>
		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x06001E69 RID: 7785 RVA: 0x00061A53 File Offset: 0x0005FC53
		// (set) Token: 0x06001E6A RID: 7786 RVA: 0x00061A5B File Offset: 0x0005FC5B
		public string HandlerMethodName
		{
			get
			{
				return this._handlerMethodName;
			}
			set
			{
				this._handlerMethodName = value;
			}
		}

		/// <summary>Gets or sets the type of delegate for the event.</summary>
		/// <returns>A <see cref="T:System.Type" /> that represents the type of delegate for the event.</returns>
		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x06001E6B RID: 7787 RVA: 0x00061A64 File Offset: 0x0005FC64
		// (set) Token: 0x06001E6C RID: 7788 RVA: 0x00061A6C File Offset: 0x0005FC6C
		public Type HandlerType
		{
			get
			{
				return this._handlerType;
			}
			set
			{
				this._handlerType = value;
			}
		}

		/// <summary>Gets or sets the name of the property from the expression.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains the name of the property.</returns>
		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x06001E6D RID: 7789 RVA: 0x00061A75 File Offset: 0x0005FC75
		// (set) Token: 0x06001E6E RID: 7790 RVA: 0x00061A7D File Offset: 0x0005FC7D
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x04001990 RID: 6544
		private Type _handlerType;

		// Token: 0x04001991 RID: 6545
		private string _handlerMethodName;

		// Token: 0x04001992 RID: 6546
		private string _name;
	}
}
