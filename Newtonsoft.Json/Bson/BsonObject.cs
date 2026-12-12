using System;
using System.Collections;
using System.Collections.Generic;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x020000FA RID: 250
	internal class BsonObject : BsonToken, IEnumerable<BsonProperty>, IEnumerable
	{
		// Token: 0x06000D38 RID: 3384 RVA: 0x00035418 File Offset: 0x00033618
		public void Add(string name, BsonToken token)
		{
			this._children.Add(new BsonProperty
			{
				Name = new BsonString(name, false),
				Value = token
			});
			token.Parent = this;
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000D39 RID: 3385 RVA: 0x00035445 File Offset: 0x00033645
		public override BsonType Type
		{
			get
			{
				return BsonType.Object;
			}
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x00035448 File Offset: 0x00033648
		public IEnumerator<BsonProperty> GetEnumerator()
		{
			return this._children.GetEnumerator();
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x0003545A File Offset: 0x0003365A
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x040003FF RID: 1023
		private readonly List<BsonProperty> _children = new List<BsonProperty>();
	}
}
