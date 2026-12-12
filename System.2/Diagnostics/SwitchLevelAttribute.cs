using System;

namespace System.Diagnostics
{
	/// <summary>Identifies the level type for a switch.</summary>
	// Token: 0x020004A8 RID: 1192
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class SwitchLevelAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.SwitchLevelAttribute" /> class, specifying the type that determines whether a trace should be written.</summary>
		/// <param name="switchLevelType">The <see cref="T:System.Type" /> that determines whether a trace should be written.</param>
		// Token: 0x06002C21 RID: 11297 RVA: 0x000C7225 File Offset: 0x000C5425
		public SwitchLevelAttribute(Type switchLevelType)
		{
			this.SwitchLevelType = switchLevelType;
		}

		/// <summary>Gets or sets the type that determines whether a trace should be written.</summary>
		/// <returns>The <see cref="T:System.Type" /> that determines whether a trace should be written.</returns>
		/// <exception cref="T:System.ArgumentNullException">The set operation failed because the value is <see langword="null" />.</exception>
		// Token: 0x17000AB1 RID: 2737
		// (get) Token: 0x06002C22 RID: 11298 RVA: 0x000C7234 File Offset: 0x000C5434
		// (set) Token: 0x06002C23 RID: 11299 RVA: 0x000C723C File Offset: 0x000C543C
		public Type SwitchLevelType
		{
			get
			{
				return this.type;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.type = value;
			}
		}

		// Token: 0x040026A6 RID: 9894
		private Type type;
	}
}
