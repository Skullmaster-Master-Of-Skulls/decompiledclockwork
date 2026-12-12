using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Owin.BuilderProperties
{
	/// <summary>
	/// A wrapper for the <see cref="P:Microsoft.Owin.Builder.AppBuilder.Properties" /> IDictionary.
	/// </summary>
	// Token: 0x0200003F RID: 63
	public struct AppProperties
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Owin.BuilderProperties.AppProperties" /> class.
		/// </summary>
		/// <param name="dictionary"></param>
		// Token: 0x060001BF RID: 447 RVA: 0x00006967 File Offset: 0x00004B67
		public AppProperties(IDictionary<string, object> dictionary)
		{
			this._dictionary = dictionary;
		}

		/// <summary>
		/// Gets or sets the string value for “owin.Version”.
		/// </summary>
		/// <returns>The string value for “owin.Version”.</returns>
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x00006970 File Offset: 0x00004B70
		// (set) Token: 0x060001C1 RID: 449 RVA: 0x0000697D File Offset: 0x00004B7D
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

		/// <summary>
		/// Gets or sets the function delegate for “builder.DefaultApp”.
		/// </summary>
		/// <returns>The function delegate for “builder.DefaultApp”.</returns>
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001C2 RID: 450 RVA: 0x0000698C File Offset: 0x00004B8C
		// (set) Token: 0x060001C3 RID: 451 RVA: 0x00006999 File Offset: 0x00004B99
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

		/// <summary>
		/// Gets or sets the action delegate for “builder.AddSignatureConversion”.
		/// </summary>
		/// <returns>The action delegate for “builder.AddSignatureConversion”.</returns>
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x000069A8 File Offset: 0x00004BA8
		// (set) Token: 0x060001C5 RID: 453 RVA: 0x000069B5 File Offset: 0x00004BB5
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

		/// <summary>
		/// Gets or sets the string value for “host.AppName”.
		/// </summary>
		/// <returns>The string value for “host.AppName”.</returns>
		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x000069C4 File Offset: 0x00004BC4
		// (set) Token: 0x060001C7 RID: 455 RVA: 0x000069D1 File Offset: 0x00004BD1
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

		/// <summary>
		/// Gets or sets the text writer for “host.TraceOutput”.
		/// </summary>
		/// <returns>The text writer for “host.TraceOutput”.</returns>
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x000069E0 File Offset: 0x00004BE0
		// (set) Token: 0x060001C9 RID: 457 RVA: 0x000069ED File Offset: 0x00004BED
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

		/// <summary>
		/// Gets or sets the cancellation token for “host.OnAppDisposing”.
		/// </summary>
		/// <returns>The cancellation token for “host.OnAppDisposing”.</returns>
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001CA RID: 458 RVA: 0x000069FC File Offset: 0x00004BFC
		// (set) Token: 0x060001CB RID: 459 RVA: 0x00006A09 File Offset: 0x00004C09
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

		/// <summary>
		/// Gets or sets the address collection for “host.Addresses”.
		/// </summary>
		/// <returns>The address collection for “host.Addresses”.</returns>
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001CC RID: 460 RVA: 0x00006A1D File Offset: 0x00004C1D
		// (set) Token: 0x060001CD RID: 461 RVA: 0x00006A2F File Offset: 0x00004C2F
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

		/// <summary>
		/// Gets or sets the list of “server.Capabilities”.
		/// </summary>
		/// <returns>The list of “server.Capabilities”.</returns>
		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001CE RID: 462 RVA: 0x00006A44 File Offset: 0x00004C44
		// (set) Token: 0x060001CF RID: 463 RVA: 0x00006A56 File Offset: 0x00004C56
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

		/// <summary>
		/// Gets the underlying dictionary for this <see cref="T:Microsoft.Owin.BuilderProperties.AppProperties" /> instance.
		/// </summary>
		/// <returns>The underlying dictionary for this <see cref="T:Microsoft.Owin.BuilderProperties.AppProperties" /> instance.</returns>
		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x00006A6B File Offset: 0x00004C6B
		public IDictionary<string, object> Dictionary
		{
			get
			{
				return this._dictionary;
			}
		}

		/// <summary>
		/// Determines whether the current AppProperties is equal to the specified AppProperties.
		/// </summary>
		/// <param name="other">The other AppProperties to compare with the current instance.</param>
		/// <returns>true if the current AppProperties is equal to the specified AppProperties; otherwise, false.</returns>
		// Token: 0x060001D1 RID: 465 RVA: 0x00006A73 File Offset: 0x00004C73
		public bool Equals(AppProperties other)
		{
			return object.Equals(this._dictionary, other._dictionary);
		}

		/// <summary>
		/// Determines whether the current AppProperties is equal to the specified object.
		/// </summary>
		/// <param name="obj">The object to compare with the current instance.</param>
		/// <returns>true if the current AppProperties is equal to the specified object; otherwise, false.</returns>
		// Token: 0x060001D2 RID: 466 RVA: 0x00006A87 File Offset: 0x00004C87
		public override bool Equals(object obj)
		{
			return obj is AppProperties && this.Equals((AppProperties)obj);
		}

		/// <summary>
		/// Returns the hash code for this instance.
		/// </summary>
		/// <returns>The hash code for this instance.</returns>
		// Token: 0x060001D3 RID: 467 RVA: 0x00006A9F File Offset: 0x00004C9F
		public override int GetHashCode()
		{
			if (this._dictionary == null)
			{
				return 0;
			}
			return this._dictionary.GetHashCode();
		}

		/// <summary>
		/// Determines whether the first AppPProperties is equal to the second AppProperties.
		/// </summary>
		/// <param name="left">The first AppPropeties to compare.</param>
		/// <param name="right">The second AppPropeties to compare.</param>
		/// <returns>true if both AppProperties are equal; otherwise, false.</returns>
		// Token: 0x060001D4 RID: 468 RVA: 0x00006AB6 File Offset: 0x00004CB6
		public static bool operator ==(AppProperties left, AppProperties right)
		{
			return left.Equals(right);
		}

		/// <summary>
		/// Determines whether the first AppPProperties is not equal to the second AppProperties.
		/// </summary>
		/// <param name="left">The first AppPropeties to compare.</param>
		/// <param name="right">The second AppPropeties to compare.</param>
		/// <returns>true if both AppProperties are not equal; otherwise, false.</returns>
		// Token: 0x060001D5 RID: 469 RVA: 0x00006AC0 File Offset: 0x00004CC0
		public static bool operator !=(AppProperties left, AppProperties right)
		{
			return !left.Equals(right);
		}

		/// <summary>
		/// Gets the value from the dictionary with the specified key.
		/// </summary>
		/// <typeparam name="T">The type of the value.</typeparam>
		/// <param name="key">The key of the value to get.</param>
		/// <returns>The value with the specified key.</returns>
		// Token: 0x060001D6 RID: 470 RVA: 0x00006AD0 File Offset: 0x00004CD0
		public T Get<T>(string key)
		{
			object obj;
			if (!this._dictionary.TryGetValue(key, out obj))
			{
				return default(T);
			}
			return (T)((object)obj);
		}

		/// <summary>
		/// Sets the value with the specified key.
		/// </summary>
		/// <param name="key">The key of the value to set.</param>
		/// <param name="value">The value to set.</param>
		/// <returns>This instance.</returns>
		// Token: 0x060001D7 RID: 471 RVA: 0x00006AFD File Offset: 0x00004CFD
		public AppProperties Set(string key, object value)
		{
			this._dictionary[key] = value;
			return this;
		}

		// Token: 0x040000B2 RID: 178
		private readonly IDictionary<string, object> _dictionary;
	}
}
