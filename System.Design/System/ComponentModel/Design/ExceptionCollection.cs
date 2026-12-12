using System;
using System.Collections;
using System.Runtime.Serialization;
using System.Security;

namespace System.ComponentModel.Design
{
	/// <summary>Represents the collection of exceptions.</summary>
	// Token: 0x020001CC RID: 460
	[Serializable]
	public sealed class ExceptionCollection : Exception
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.ExceptionCollection" /> class.</summary>
		/// <param name="exceptions">An array of type <see cref="T:System.Exception" />, containing the objects to populate the collection.</param>
		// Token: 0x0600112B RID: 4395 RVA: 0x0005EFB0 File Offset: 0x0005D1B0
		public ExceptionCollection(ArrayList exceptions)
		{
			this.exceptions = exceptions;
		}

		// Token: 0x0600112C RID: 4396 RVA: 0x0005EFBF File Offset: 0x0005D1BF
		private ExceptionCollection(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this.exceptions = (ArrayList)info.GetValue("exceptions", typeof(ArrayList));
		}

		/// <summary>Gets the array of <see cref="T:System.Exception" /> objects that represent the collection of exceptions.</summary>
		/// <returns>An <see cref="T:System.Exception" /> array that represent the collection of exceptions.</returns>
		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x0600112D RID: 4397 RVA: 0x0005EFE9 File Offset: 0x0005D1E9
		public ArrayList Exceptions
		{
			get
			{
				if (this.exceptions != null)
				{
					return (ArrayList)this.exceptions.Clone();
				}
				return null;
			}
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with the data needed to serialize the <see cref="T:System.ComponentModel.Design.ExceptionCollection" />.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> to populate with data.</param>
		/// <param name="context">The destination (see <see cref="T:System.Runtime.Serialization.StreamingContext" />) for this serialization.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		// Token: 0x0600112E RID: 4398 RVA: 0x0005F005 File Offset: 0x0005D205
		[SecurityCritical]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.AddValue("exceptions", this.exceptions);
			base.GetObjectData(info, context);
		}

		// Token: 0x040009B0 RID: 2480
		private ArrayList exceptions;
	}
}
