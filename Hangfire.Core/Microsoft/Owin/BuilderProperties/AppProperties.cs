using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Owin.BuilderProperties
{
	// Token: 0x02000169 RID: 361
	internal struct AppProperties
	{
		// Token: 0x06000A00 RID: 2560 RVA: 0x00020744 File Offset: 0x0001E944
		public AppProperties(IDictionary<string, object> dictionary)
		{
			this._dictionary = dictionary;
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000A01 RID: 2561 RVA: 0x00020750 File Offset: 0x0001E950
		// (set) Token: 0x06000A02 RID: 2562 RVA: 0x00020760 File Offset: 0x0001E960
		public string OwinVersion
		{
			get
			{
				return this.Get<string>("owin.Version");
			}
			set
			{
				this.Set("owin.Version", value);
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000A03 RID: 2563 RVA: 0x00020770 File Offset: 0x0001E970
		// (set) Token: 0x06000A04 RID: 2564 RVA: 0x00020780 File Offset: 0x0001E980
		public Func<IDictionary<string, object>, Task> DefaultApp
		{
			get
			{
				return this.Get<Func<IDictionary<string, object>, Task>>("builder.DefaultApp");
			}
			set
			{
				this.Set("builder.DefaultApp", value);
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000A05 RID: 2565 RVA: 0x00020790 File Offset: 0x0001E990
		// (set) Token: 0x06000A06 RID: 2566 RVA: 0x000207A0 File Offset: 0x0001E9A0
		public Action<Delegate> AddSignatureConversionDelegate
		{
			get
			{
				return this.Get<Action<Delegate>>("builder.AddSignatureConversion");
			}
			set
			{
				this.Set("builder.AddSignatureConversion", value);
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000A07 RID: 2567 RVA: 0x000207B0 File Offset: 0x0001E9B0
		// (set) Token: 0x06000A08 RID: 2568 RVA: 0x000207C0 File Offset: 0x0001E9C0
		public string AppName
		{
			get
			{
				return this.Get<string>("host.AppName");
			}
			set
			{
				this.Set("host.AppName", value);
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000A09 RID: 2569 RVA: 0x000207D0 File Offset: 0x0001E9D0
		// (set) Token: 0x06000A0A RID: 2570 RVA: 0x000207E0 File Offset: 0x0001E9E0
		public TextWriter TraceOutput
		{
			get
			{
				return this.Get<TextWriter>("host.TraceOutput");
			}
			set
			{
				this.Set("host.TraceOutput", value);
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000A0B RID: 2571 RVA: 0x000207F0 File Offset: 0x0001E9F0
		// (set) Token: 0x06000A0C RID: 2572 RVA: 0x00020800 File Offset: 0x0001EA00
		public CancellationToken OnAppDisposing
		{
			get
			{
				return this.Get<CancellationToken>("host.OnAppDisposing");
			}
			set
			{
				this.Set("host.OnAppDisposing", value);
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000A0D RID: 2573 RVA: 0x00020814 File Offset: 0x0001EA14
		// (set) Token: 0x06000A0E RID: 2574 RVA: 0x00020828 File Offset: 0x0001EA28
		public AddressCollection Addresses
		{
			get
			{
				return new AddressCollection(this.Get<IList<IDictionary<string, object>>>("host.Addresses"));
			}
			set
			{
				this.Set("host.Addresses", value.List);
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000A0F RID: 2575 RVA: 0x00020840 File Offset: 0x0001EA40
		// (set) Token: 0x06000A10 RID: 2576 RVA: 0x00020854 File Offset: 0x0001EA54
		public Capabilities Capabilities
		{
			get
			{
				return new Capabilities(this.Get<IDictionary<string, object>>("server.Capabilities"));
			}
			set
			{
				this.Set("server.Capabilities", value.Dictionary);
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000A11 RID: 2577 RVA: 0x0002086C File Offset: 0x0001EA6C
		public IDictionary<string, object> Dictionary
		{
			get
			{
				return this._dictionary;
			}
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x00020874 File Offset: 0x0001EA74
		public bool Equals(AppProperties other)
		{
			return object.Equals(this._dictionary, other._dictionary);
		}

		// Token: 0x06000A13 RID: 2579 RVA: 0x00020888 File Offset: 0x0001EA88
		public override bool Equals(object obj)
		{
			return obj is AppProperties && this.Equals((AppProperties)obj);
		}

		// Token: 0x06000A14 RID: 2580 RVA: 0x000208A4 File Offset: 0x0001EAA4
		public override int GetHashCode()
		{
			if (this._dictionary == null)
			{
				return 0;
			}
			return this._dictionary.GetHashCode();
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x000208C0 File Offset: 0x0001EAC0
		public static bool operator ==(AppProperties left, AppProperties right)
		{
			return left.Equals(right);
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x000208CC File Offset: 0x0001EACC
		public static bool operator !=(AppProperties left, AppProperties right)
		{
			return !left.Equals(right);
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x000208DC File Offset: 0x0001EADC
		public T Get<T>(string key)
		{
			object obj;
			if (!this._dictionary.TryGetValue(key, out obj))
			{
				return default(T);
			}
			return (T)((object)obj);
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x00020910 File Offset: 0x0001EB10
		public AppProperties Set(string key, object value)
		{
			this._dictionary[key] = value;
			return this;
		}

		// Token: 0x0400031B RID: 795
		private readonly IDictionary<string, object> _dictionary;
	}
}
