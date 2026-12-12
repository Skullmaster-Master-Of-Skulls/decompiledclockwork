using System;
using System.Collections;
using System.Collections.Generic;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x020000FB RID: 251
	internal class BsonArray : BsonToken, IEnumerable<BsonToken>, IEnumerable
	{
		// Token: 0x06000D3D RID: 3389 RVA: 0x00035475 File Offset: 0x00033675
		public void Add(BsonToken token)
		{
			this._children.Add(token);
			token.Parent = this;
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000D3E RID: 3390 RVA: 0x0003548A File Offset: 0x0003368A
		public override BsonType Type
		{
			get
			{
				return BsonType.Array;
			}
		}

		// Token: 0x06000D3F RID: 3391 RVA: 0x0003548D File Offset: 0x0003368D
		public IEnumerator<BsonToken> GetEnumerator()
		{
			return this._children.GetEnumerator();
		}

		// Token: 0x06000D40 RID: 3392 RVA: 0x0003549F File Offset: 0x0003369F
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04000400 RID: 1024
		private readonly List<BsonToken> _children = new List<BsonToken>();
	}
}
