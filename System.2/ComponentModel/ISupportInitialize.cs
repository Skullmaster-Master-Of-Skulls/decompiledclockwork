using System;

namespace System.ComponentModel
{
	/// <summary>Specifies that this object supports a simple, transacted notification for batch initialization.</summary>
	// Token: 0x02000575 RID: 1397
	[SRDescription("ISupportInitializeDescr")]
	public interface ISupportInitialize
	{
		/// <summary>Signals the object that initialization is starting.</summary>
		// Token: 0x060033CC RID: 13260
		void BeginInit();

		/// <summary>Signals the object that initialization is complete.</summary>
		// Token: 0x060033CD RID: 13261
		void EndInit();
	}
}
