using System;
using System.Collections;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x0200016C RID: 364
	internal class DependancyTableItem
	{
		// Token: 0x06000B36 RID: 2870 RVA: 0x00030675 File Offset: 0x0002F675
		internal DependancyTableItem(object value)
		{
			this._dependancyList = new ArrayList();
			this._value = value;
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000B37 RID: 2871 RVA: 0x0003068F File Offset: 0x0002F68F
		internal ArrayList DependancyList
		{
			get
			{
				return this._dependancyList;
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000B38 RID: 2872 RVA: 0x00030697 File Offset: 0x0002F697
		internal object Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000B39 RID: 2873 RVA: 0x0003069F File Offset: 0x0002F69F
		// (set) Token: 0x06000B3A RID: 2874 RVA: 0x000306A7 File Offset: 0x0002F6A7
		internal bool Done
		{
			get
			{
				return this._done;
			}
			set
			{
				this._done = value;
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000B3B RID: 2875 RVA: 0x000306B0 File Offset: 0x0002F6B0
		// (set) Token: 0x06000B3C RID: 2876 RVA: 0x000306B8 File Offset: 0x0002F6B8
		internal bool Waiting
		{
			get
			{
				return this._waiting;
			}
			set
			{
				this._waiting = value;
			}
		}

		// Token: 0x0400071A RID: 1818
		private ArrayList _dependancyList;

		// Token: 0x0400071B RID: 1819
		private object _value;

		// Token: 0x0400071C RID: 1820
		private bool _done;

		// Token: 0x0400071D RID: 1821
		private bool _waiting;
	}
}
