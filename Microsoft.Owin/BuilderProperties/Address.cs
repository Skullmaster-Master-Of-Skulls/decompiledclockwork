using System;
using System.Collections.Generic;

namespace Microsoft.Owin.BuilderProperties
{
	/// <summary>
	/// Contains the parts of an address.
	/// </summary>
	// Token: 0x0200003D RID: 61
	public struct Address
	{
		/// <summary>
		/// Initializes a new instance.
		/// </summary>
		/// <param name="dictionary"></param>
		// Token: 0x0600019E RID: 414 RVA: 0x000065E3 File Offset: 0x000047E3
		public Address(IDictionary<string, object> dictionary)
		{
			this._dictionary = dictionary;
		}

		/// <summary>
		/// Initializes a new <see cref="T:Microsoft.Owin.BuilderProperties.Address" /> with the given parts.
		/// </summary>
		/// <param name="scheme">The scheme.</param>
		/// <param name="host">The host.</param>
		/// <param name="port">The port.</param>
		/// <param name="path">The path.</param>
		// Token: 0x0600019F RID: 415 RVA: 0x000065EC File Offset: 0x000047EC
		public Address(string scheme, string host, string port, string path)
		{
			this = new Address(new Dictionary<string, object>());
			this.Scheme = scheme;
			this.Host = host;
			this.Port = port;
			this.Path = path;
		}

		/// <summary>
		/// Gets the internal dictionary for this collection.
		/// </summary>
		/// <returns>The internal dictionary for this collection.</returns>
		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x00006616 File Offset: 0x00004816
		public IDictionary<string, object> Dictionary
		{
			get
			{
				return this._dictionary;
			}
		}

		/// <summary>
		/// The uri scheme.
		/// </summary>
		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x0000661E File Offset: 0x0000481E
		// (set) Token: 0x060001A2 RID: 418 RVA: 0x0000662B File Offset: 0x0000482B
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

		/// <summary>
		/// The uri host.
		/// </summary>
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x0000663A File Offset: 0x0000483A
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x00006647 File Offset: 0x00004847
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

		/// <summary>
		/// The uri port.
		/// </summary>
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x00006656 File Offset: 0x00004856
		// (set) Token: 0x060001A6 RID: 422 RVA: 0x00006663 File Offset: 0x00004863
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

		/// <summary>
		/// The uri path.
		/// </summary>
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x00006672 File Offset: 0x00004872
		// (set) Token: 0x060001A8 RID: 424 RVA: 0x0000667F File Offset: 0x0000487F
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

		/// <summary>
		/// Creates a new <see cref="T:Microsoft.Owin.BuilderProperties.Address" />
		/// </summary>
		/// <returns>A new <see cref="T:Microsoft.Owin.BuilderProperties.Address" /></returns>
		// Token: 0x060001A9 RID: 425 RVA: 0x0000668E File Offset: 0x0000488E
		public static Address Create()
		{
			return new Address(new Dictionary<string, object>());
		}

		/// <summary>
		/// Determines whether the specified object is equal to the current object.
		/// </summary>
		/// <param name="other">The other object.</param>
		/// <returns>true if the specified object is equal to the current object; otherwise, false.</returns>
		// Token: 0x060001AA RID: 426 RVA: 0x0000669A File Offset: 0x0000489A
		public bool Equals(Address other)
		{
			return object.Equals(this._dictionary, other._dictionary);
		}

		/// <summary>
		/// Determines whether the specified object is equal to the current object.
		/// </summary>
		/// <param name="obj">The other object.</param>
		/// <returns>true if the specified object is equal to the current object; otherwise, false.</returns>
		// Token: 0x060001AB RID: 427 RVA: 0x000066AE File Offset: 0x000048AE
		public override bool Equals(object obj)
		{
			return obj is Address && this.Equals((Address)obj);
		}

		/// <summary>
		/// Returns the hash code for this instance.
		/// </summary>
		/// <returns>The hash code for this instance.</returns>
		// Token: 0x060001AC RID: 428 RVA: 0x000066C6 File Offset: 0x000048C6
		public override int GetHashCode()
		{
			if (this._dictionary == null)
			{
				return 0;
			}
			return this._dictionary.GetHashCode();
		}

		/// <summary>
		/// Determines whether two specified instances of <see cref="T:Microsoft.Owin.BuilderProperties.Address" /> are equal.
		/// </summary>
		/// <param name="left">The first object to compare.</param>
		/// <param name="right">The second object to compare.</param>
		/// <returns>true if left and right represent the same address; otherwise, false.</returns>
		// Token: 0x060001AD RID: 429 RVA: 0x000066DD File Offset: 0x000048DD
		public static bool operator ==(Address left, Address right)
		{
			return left.Equals(right);
		}

		/// <summary>
		/// Determines whether two specified instances of <see cref="T:Microsoft.Owin.BuilderProperties.Address" /> are not equal.
		/// </summary>
		/// <param name="left">The first object to compare.</param>
		/// <param name="right">The second object to compare.</param>
		/// <returns>true if left and right do not represent the same address; otherwise, false.</returns>
		// Token: 0x060001AE RID: 430 RVA: 0x000066E7 File Offset: 0x000048E7
		public static bool operator !=(Address left, Address right)
		{
			return !left.Equals(right);
		}

		/// <summary>
		/// Gets a specified key and value from the underlying dictionary.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="key">The key.</param>
		/// <returns></returns>
		// Token: 0x060001AF RID: 431 RVA: 0x000066F4 File Offset: 0x000048F4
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
		/// Sets a specified key and value in the underlying dictionary.
		/// </summary>
		/// <param name="key">The key.</param>
		/// <param name="value">The value.</param>
		/// <returns></returns>
		// Token: 0x060001B0 RID: 432 RVA: 0x00006721 File Offset: 0x00004921
		public Address Set(string key, object value)
		{
			this._dictionary[key] = value;
			return this;
		}

		// Token: 0x040000B0 RID: 176
		private readonly IDictionary<string, object> _dictionary;
	}
}
