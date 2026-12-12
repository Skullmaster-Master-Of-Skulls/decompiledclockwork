using System;

namespace System.Web.UI
{
	/// <summary>Represents an item that is saved in the <see cref="T:System.Web.UI.StateBag" /> class when view state information is persisted between Web requests. This class cannot be inherited.</summary>
	// Token: 0x02000300 RID: 768
	public sealed class StateItem
	{
		// Token: 0x06002380 RID: 9088 RVA: 0x00073928 File Offset: 0x00071B28
		internal StateItem(object initialValue)
		{
			this.value = initialValue;
			this.isDirty = false;
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Web.UI.StateItem" /> object has been modified.</summary>
		/// <returns>
		///     <see langword="true" /> if the stored <see cref="T:System.Web.UI.StateItem" /> object has been modified; otherwise, <see langword="false" />.</returns>
		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x06002381 RID: 9089 RVA: 0x0007393E File Offset: 0x00071B3E
		// (set) Token: 0x06002382 RID: 9090 RVA: 0x00073946 File Offset: 0x00071B46
		public bool IsDirty
		{
			get
			{
				return this.isDirty;
			}
			set
			{
				this.isDirty = value;
			}
		}

		/// <summary>Gets or sets the value of the <see cref="T:System.Web.UI.StateItem" /> object that is stored in the <see cref="T:System.Web.UI.StateBag" /> object.</summary>
		/// <returns>The value of the <see cref="T:System.Web.UI.StateItem" /> stored in the <see cref="T:System.Web.UI.StateBag" />.</returns>
		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x06002383 RID: 9091 RVA: 0x0007394F File Offset: 0x00071B4F
		// (set) Token: 0x06002384 RID: 9092 RVA: 0x00073957 File Offset: 0x00071B57
		public object Value
		{
			get
			{
				return this.value;
			}
			set
			{
				this.value = value;
			}
		}

		// Token: 0x04001CBE RID: 7358
		private object value;

		// Token: 0x04001CBF RID: 7359
		private bool isDirty;
	}
}
