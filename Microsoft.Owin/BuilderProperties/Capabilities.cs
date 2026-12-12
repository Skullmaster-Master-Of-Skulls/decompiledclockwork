using System;
using System.Collections.Generic;

namespace Microsoft.Owin.BuilderProperties
{
	/// <summary>
	/// Represents the capabilities for the builder properties.
	/// </summary>
	// Token: 0x02000040 RID: 64
	public struct Capabilities
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Owin.BuilderProperties.Capabilities" /> class.
		/// </summary>
		/// <param name="dictionary"></param>
		// Token: 0x060001D8 RID: 472 RVA: 0x00006B12 File Offset: 0x00004D12
		public Capabilities(IDictionary<string, object> dictionary)
		{
			this._dictionary = dictionary;
		}

		/// <summary>
		/// The underling IDictionary
		/// </summary>
		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x00006B1B File Offset: 0x00004D1B
		public IDictionary<string, object> Dictionary
		{
			get
			{
				return this._dictionary;
			}
		}

		/// <summary>
		/// Gets or sets the string value for "sendfile.Version"
		/// </summary>
		/// <returns>the string value for "sendfile.Version"</returns>
		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001DA RID: 474 RVA: 0x00006B23 File Offset: 0x00004D23
		// (set) Token: 0x060001DB RID: 475 RVA: 0x00006B30 File Offset: 0x00004D30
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

		/// <summary>
		/// Gets or sets the websocket version.
		/// </summary>
		/// <returns>The websocket version.</returns>
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060001DC RID: 476 RVA: 0x00006B3F File Offset: 0x00004D3F
		// (set) Token: 0x060001DD RID: 477 RVA: 0x00006B4C File Offset: 0x00004D4C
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

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Owin.BuilderProperties.Capabilities" /> class.
		/// </summary>
		/// <returns>A new instance of the <see cref="T:Microsoft.Owin.BuilderProperties.Capabilities" /> class.</returns>
		// Token: 0x060001DE RID: 478 RVA: 0x00006B5B File Offset: 0x00004D5B
		public static Capabilities Create()
		{
			return new Capabilities(new Dictionary<string, object>());
		}

		/// <summary>
		/// Determines whether the current Capabilities instance is equal to the specified Capabilities.
		/// </summary>
		/// <param name="other">The other Capabilities to compare with the current instance.</param>
		/// <returns>true if the specified object is equal to the current object; otherwise, false.</returns>
		// Token: 0x060001DF RID: 479 RVA: 0x00006B67 File Offset: 0x00004D67
		public bool Equals(Capabilities other)
		{
			return object.Equals(this._dictionary, other._dictionary);
		}

		/// <summary>
		/// Determines whether the current Capabilities is equal to the specified object.
		/// </summary>
		/// <param name="obj">The object to compare with the current instance.</param>
		/// <returns>true if the current Capabilities is equal to the specified object; otherwise, false.</returns>
		// Token: 0x060001E0 RID: 480 RVA: 0x00006B7B File Offset: 0x00004D7B
		public override bool Equals(object obj)
		{
			return obj is Capabilities && this.Equals((Capabilities)obj);
		}

		/// <summary>
		/// Returns the hash code for this instance.
		/// </summary>
		/// <returns>The hash code for this instance.</returns>
		// Token: 0x060001E1 RID: 481 RVA: 0x00006B93 File Offset: 0x00004D93
		public override int GetHashCode()
		{
			if (this._dictionary == null)
			{
				return 0;
			}
			return this._dictionary.GetHashCode();
		}

		/// <summary>
		/// Determines whether two specified instances of <see cref="T:Microsoft.Owin.BuilderProperties.Capabilities" /> are equal.
		/// </summary>
		/// <param name="left">The first object to compare.</param>
		/// <param name="right">The second object to compare.</param>
		/// <returns>true if the two specified instances of <see cref="T:Microsoft.Owin.BuilderProperties.Capabilities" /> are equal; otherwise, false.</returns>
		// Token: 0x060001E2 RID: 482 RVA: 0x00006BAA File Offset: 0x00004DAA
		public static bool operator ==(Capabilities left, Capabilities right)
		{
			return left.Equals(right);
		}

		/// <summary>
		/// Determines whether two specified instances of <see cref="T:Microsoft.Owin.BuilderProperties.Capabilities" /> are not equal.
		/// </summary>
		/// <param name="left">The first object to compare.</param>
		/// <param name="right">The second object to compare.</param>
		/// <returns>true if the two specified instances of <see cref="T:Microsoft.Owin.BuilderProperties.Capabilities" /> are not equal; otherwise, false.</returns>
		// Token: 0x060001E3 RID: 483 RVA: 0x00006BB4 File Offset: 0x00004DB4
		public static bool operator !=(Capabilities left, Capabilities right)
		{
			return !left.Equals(right);
		}

		/// <summary>
		/// Gets the value from the dictionary with the specified key.
		/// </summary>
		/// <typeparam name="T">The type of the value.</typeparam>
		/// <param name="key">The key of the value to get.</param>
		/// <returns>The value with the specified key.</returns>
		// Token: 0x060001E4 RID: 484 RVA: 0x00006BC4 File Offset: 0x00004DC4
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
		/// Sets the given key and value in the underlying dictionary.
		/// </summary>
		/// <param name="key">The key of the value to set.</param>
		/// <param name="value">The value to set.</param>
		/// <returns>This instance.</returns>
		// Token: 0x060001E5 RID: 485 RVA: 0x00006BF1 File Offset: 0x00004DF1
		public Capabilities Set(string key, object value)
		{
			this._dictionary[key] = value;
			return this;
		}

		// Token: 0x040000B3 RID: 179
		private readonly IDictionary<string, object> _dictionary;
	}
}
