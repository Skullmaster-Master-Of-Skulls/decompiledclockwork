using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Web.Services.Description
{
	/// <summary>Enumerates the elements in a <see cref="T:System.Web.Services.Description.BasicProfileViolationCollection" />.</summary>
	// Token: 0x020000A4 RID: 164
	public class BasicProfileViolationEnumerator : IEnumerator<BasicProfileViolation>, IDisposable, IEnumerator
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Description.BasicProfileViolationEnumerator" /> class.</summary>
		/// <param name="list">The <see cref="T:System.Web.Services.Description.BasicProfileViolationCollection" /> to be enumerated using this class.</param>
		// Token: 0x060005D3 RID: 1491 RVA: 0x00031EB7 File Offset: 0x000300B7
		public BasicProfileViolationEnumerator(BasicProfileViolationCollection list)
		{
			this.list = list;
			this.idx = -1;
			this.end = list.Count - 1;
		}

		/// <summary>Releases all resources used by the current instance of the <see cref="T:System.Web.Services.Description.BasicProfileViolationEnumerator" /> class.Releases all resources used by the <see cref="T:System.Web.Services.Description.BasicProfileViolationEnumerator" />. </summary>
		// Token: 0x060005D4 RID: 1492 RVA: 0x0000722D File Offset: 0x0000542D
		public void Dispose()
		{
		}

		/// <summary>Enumerates to the next element in the <see cref="T:System.Web.Services.Description.BasicProfileViolationCollection" />.</summary>
		/// <returns>
		///     <see langword="false" /> if the end of the collection is reached; otherwise <see langword="true" />.</returns>
		// Token: 0x060005D5 RID: 1493 RVA: 0x00031EDB File Offset: 0x000300DB
		public bool MoveNext()
		{
			if (this.idx >= this.end)
			{
				return false;
			}
			this.idx++;
			return true;
		}

		/// <summary>Gets the current <see cref="T:System.Web.Services.Description.BasicProfileViolation" /> element in the <see cref="T:System.Web.Services.Description.BasicProfileViolationCollection" />.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Description.BasicProfileViolation" /> object representing the current element in the <see cref="T:System.Web.Services.Description.BasicProfileViolationCollection" />.</returns>
		// Token: 0x1700018E RID: 398
		// (get) Token: 0x060005D6 RID: 1494 RVA: 0x00031EFC File Offset: 0x000300FC
		public BasicProfileViolation Current
		{
			get
			{
				return this.list[this.idx];
			}
		}

		/// <summary>Gets the current element in the <see cref="T:System.Web.Services.Description.BasicProfileViolationCollection" />. </summary>
		/// <returns>The current element in the collection.</returns>
		// Token: 0x1700018F RID: 399
		// (get) Token: 0x060005D7 RID: 1495 RVA: 0x00031EFC File Offset: 0x000300FC
		object IEnumerator.Current
		{
			get
			{
				return this.list[this.idx];
			}
		}

		/// <summary>Sets the enumerator to its initial position, which is before the first element in the <see cref="T:System.Web.Services.Description.BasicProfileViolationCollection" />.</summary>
		// Token: 0x060005D8 RID: 1496 RVA: 0x00031F0F File Offset: 0x0003010F
		void IEnumerator.Reset()
		{
			this.idx = -1;
		}

		// Token: 0x04000466 RID: 1126
		private BasicProfileViolationCollection list;

		// Token: 0x04000467 RID: 1127
		private int idx;

		// Token: 0x04000468 RID: 1128
		private int end;
	}
}
