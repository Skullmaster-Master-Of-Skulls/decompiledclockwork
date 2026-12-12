using System;
using System.Collections.Generic;

namespace Microsoft.Owin.BuilderProperties
{
	// Token: 0x02000167 RID: 359
	internal struct Address
	{
		// Token: 0x060009DF RID: 2527 RVA: 0x000204A0 File Offset: 0x0001E6A0
		public Address(IDictionary<string, object> dictionary)
		{
			this._dictionary = dictionary;
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x000204AC File Offset: 0x0001E6AC
		public Address(string scheme, string host, string port, string path)
		{
			this = new Address(new Dictionary<string, object>());
			this.Scheme = scheme;
			this.Host = host;
			this.Port = port;
			this.Path = path;
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x060009E1 RID: 2529 RVA: 0x000204E8 File Offset: 0x0001E6E8
		public IDictionary<string, object> Dictionary
		{
			get
			{
				return this._dictionary;
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x060009E2 RID: 2530 RVA: 0x000204F0 File Offset: 0x0001E6F0
		// (set) Token: 0x060009E3 RID: 2531 RVA: 0x00020500 File Offset: 0x0001E700
		public string Scheme
		{
			get
			{
				return this.Get<string>("scheme");
			}
			set
			{
				this.Set("scheme", value);
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x060009E4 RID: 2532 RVA: 0x00020510 File Offset: 0x0001E710
		// (set) Token: 0x060009E5 RID: 2533 RVA: 0x00020520 File Offset: 0x0001E720
		public string Host
		{
			get
			{
				return this.Get<string>("host");
			}
			set
			{
				this.Set("host", value);
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x060009E6 RID: 2534 RVA: 0x00020530 File Offset: 0x0001E730
		// (set) Token: 0x060009E7 RID: 2535 RVA: 0x00020540 File Offset: 0x0001E740
		public string Port
		{
			get
			{
				return this.Get<string>("port");
			}
			set
			{
				this.Set("port", value);
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x060009E8 RID: 2536 RVA: 0x00020550 File Offset: 0x0001E750
		// (set) Token: 0x060009E9 RID: 2537 RVA: 0x00020560 File Offset: 0x0001E760
		public string Path
		{
			get
			{
				return this.Get<string>("path");
			}
			set
			{
				this.Set("path", value);
			}
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x00020570 File Offset: 0x0001E770
		public static Address Create()
		{
			return new Address(new Dictionary<string, object>());
		}

		// Token: 0x060009EB RID: 2539 RVA: 0x0002057C File Offset: 0x0001E77C
		public bool Equals(Address other)
		{
			return object.Equals(this._dictionary, other._dictionary);
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x00020590 File Offset: 0x0001E790
		public override bool Equals(object obj)
		{
			return obj is Address && this.Equals((Address)obj);
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x000205AC File Offset: 0x0001E7AC
		public override int GetHashCode()
		{
			if (this._dictionary == null)
			{
				return 0;
			}
			return this._dictionary.GetHashCode();
		}

		// Token: 0x060009EE RID: 2542 RVA: 0x000205C8 File Offset: 0x0001E7C8
		public static bool operator ==(Address left, Address right)
		{
			return left.Equals(right);
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x000205D4 File Offset: 0x0001E7D4
		public static bool operator !=(Address left, Address right)
		{
			return !left.Equals(right);
		}

		// Token: 0x060009F0 RID: 2544 RVA: 0x000205E4 File Offset: 0x0001E7E4
		public T Get<T>(string key)
		{
			object obj;
			if (!this._dictionary.TryGetValue(key, out obj))
			{
				return default(T);
			}
			return (T)((object)obj);
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x00020618 File Offset: 0x0001E818
		public Address Set(string key, object value)
		{
			this._dictionary[key] = value;
			return this;
		}

		// Token: 0x04000319 RID: 793
		private readonly IDictionary<string, object> _dictionary;
	}
}
