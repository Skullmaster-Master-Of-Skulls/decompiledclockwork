using System;

namespace Spire.Xls.Core
{
	/// <summary>
	/// This interface represents TextBox form control shape.
	/// </summary>
	// Token: 0x020002DA RID: 730
	public interface ICheckBoxShape : ITextBoxShape
	{
		// Token: 0x17000CAF RID: 3247
		// (get) Token: 0x06002CD2 RID: 11474
		// (set) Token: 0x06002CD3 RID: 11475
		CheckState CheckState { get; set; }
	}
}
