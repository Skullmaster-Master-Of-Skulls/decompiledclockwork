using System;

namespace System.ComponentModel
{
	/// <summary>Specifies which event is raised on initialization. This class cannot be inherited.</summary>
	// Token: 0x02000566 RID: 1382
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class InitializationEventAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.InitializationEventAttribute" /> class.</summary>
		/// <param name="eventName">The name of the initialization event.</param>
		// Token: 0x06003396 RID: 13206 RVA: 0x000E368C File Offset: 0x000E188C
		public InitializationEventAttribute(string eventName)
		{
			this.eventName = eventName;
		}

		/// <summary>Gets the name of the initialization event.</summary>
		/// <returns>The name of the initialization event.</returns>
		// Token: 0x17000C9E RID: 3230
		// (get) Token: 0x06003397 RID: 13207 RVA: 0x000E369B File Offset: 0x000E189B
		public string EventName
		{
			get
			{
				return this.eventName;
			}
		}

		// Token: 0x040029A5 RID: 10661
		private string eventName;
	}
}
