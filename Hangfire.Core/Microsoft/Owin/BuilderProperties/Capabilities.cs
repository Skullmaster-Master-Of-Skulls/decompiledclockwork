using System;
using System.Collections.Generic;

namespace Microsoft.Owin.BuilderProperties
{
	// Token: 0x0200016A RID: 362
	internal struct Capabilities
	{
		// Token: 0x06000A19 RID: 2585 RVA: 0x00020928 File Offset: 0x0001EB28
		public Capabilities(IDictionary<string, object> dictionary)
		{
			this._dictionary = dictionary;
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000A1A RID: 2586 RVA: 0x00020934 File Offset: 0x0001EB34
		public IDictionary<string, object> Dictionary
		{
			get
			{
				return this._dictionary;
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000A1B RID: 2587 RVA: 0x0002093C File Offset: 0x0001EB3C
		// (set) Token: 0x06000A1C RID: 2588 RVA: 0x0002094C File Offset: 0x0001EB4C
		public string SendFileVersion
		{
			get
			{
				return this.Get<string>("sendfile.Version");
			}
			set
			{
				this.Set("sendfile.Version", value);
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000A1D RID: 2589 RVA: 0x0002095C File Offset: 0x0001EB5C
		// (set) Token: 0x06000A1E RID: 2590 RVA: 0x0002096C File Offset: 0x0001EB6C
		public string WebSocketVersion
		{
			get
			{
				return this.Get<string>("websocket.Version");
			}
			set
			{
				this.Set("websocket.Version", value);
			}
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x0002097C File Offset: 0x0001EB7C
		public static Capabilities Create()
		{
			return new Capabilities(new Dictionary<string, object>());
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x00020988 File Offset: 0x0001EB88
		public bool Equals(Capabilities other)
		{
			return object.Equals(this._dictionary, other._dictionary);
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x0002099C File Offset: 0x0001EB9C
		public override bool Equals(object obj)
		{
			return obj is Capabilities && this.Equals((Capabilities)obj);
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x000209B8 File Offset: 0x0001EBB8
		public override int GetHashCode()
		{
			if (this._dictionary == null)
			{
				return 0;
			}
			return this._dictionary.GetHashCode();
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x000209D4 File Offset: 0x0001EBD4
		public static bool operator ==(Capabilities left, Capabilities right)
		{
			return left.Equals(right);
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x000209E0 File Offset: 0x0001EBE0
		public static bool operator !=(Capabilities left, Capabilities right)
		{
			return !left.Equals(right);
		}

		// Token: 0x06000A25 RID: 2597 RVA: 0x000209F0 File Offset: 0x0001EBF0
		public T Get<T>(string key)
		{
			object obj;
			if (!this._dictionary.TryGetValue(key, out obj))
			{
				return default(T);
			}
			return (T)((object)obj);
		}

		// Token: 0x06000A26 RID: 2598 RVA: 0x00020A24 File Offset: 0x0001EC24
		public Capabilities Set(string key, object value)
		{
			this._dictionary[key] = value;
			return this;
		}

		// Token: 0x0400031C RID: 796
		private readonly IDictionary<string, object> _dictionary;
	}
}
