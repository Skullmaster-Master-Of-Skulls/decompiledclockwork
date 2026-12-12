using System;

namespace Hangfire.Client
{
	/// <summary>
	/// Provides the context for the <see cref="M:Hangfire.Client.IClientFilter.OnCreating(Hangfire.Client.CreatingContext)" />
	/// method of the <see cref="T:Hangfire.Client.IClientFilter" /> interface.
	/// </summary>
	// Token: 0x02000115 RID: 277
	public class CreatingContext : CreateContext
	{
		// Token: 0x0600071D RID: 1821 RVA: 0x00017890 File Offset: 0x00015A90
		public CreatingContext(CreateContext context)
			: base(context)
		{
		}

		/// <summary>
		/// Gets or sets a value that indicates that this <see cref="T:Hangfire.Client.CreatingContext" />
		/// object was canceled.
		/// </summary>
		// Token: 0x17000225 RID: 549
		// (get) Token: 0x0600071E RID: 1822 RVA: 0x0001789C File Offset: 0x00015A9C
		// (set) Token: 0x0600071F RID: 1823 RVA: 0x000178A4 File Offset: 0x00015AA4
		public bool Canceled { get; set; }

		/// <summary>
		/// Sets the job parameter of the specified <paramref name="name" />
		/// to the corresponding <paramref name="value" />. The value of the
		/// parameter is serialized to a JSON string.
		/// </summary>
		///
		/// <param name="name">The name of the parameter.</param>
		/// <param name="value">The value of the parameter.</param>
		///
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="name" /> is null or empty.</exception>
		// Token: 0x06000720 RID: 1824 RVA: 0x000178B0 File Offset: 0x00015AB0
		public void SetJobParameter(string name, object value)
		{
			if (string.IsNullOrWhiteSpace(name))
			{
				throw new ArgumentNullException("name");
			}
			this.Parameters[name] = value;
		}

		/// <summary>
		/// Gets the job parameter of the specified <paramref name="name" />
		/// if it exists. The parameter is deserialized from a JSON 
		/// string value to the given type <typeparamref name="T" />.
		/// </summary>
		///
		/// <typeparam name="T">The type of the parameter.</typeparam>
		/// <param name="name">The name of the parameter.</param>
		/// <returns>The value of the given parameter if it exists or null otherwise.</returns>
		///
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="name" /> is null or empty.</exception>
		/// <exception cref="T:System.InvalidOperationException">Could not deserialize the parameter value to the type <typeparamref name="T" />.</exception>
		// Token: 0x06000721 RID: 1825 RVA: 0x000178D8 File Offset: 0x00015AD8
		public T GetJobParameter<T>(string name)
		{
			if (string.IsNullOrWhiteSpace(name))
			{
				throw new ArgumentNullException("name");
			}
			T t;
			try
			{
				T t2;
				if (!this.Parameters.ContainsKey(name))
				{
					t = default(T);
					t2 = t;
				}
				else
				{
					t2 = (T)((object)this.Parameters[name]);
				}
				t = t2;
			}
			catch (Exception ex)
			{
				throw new InvalidOperationException(string.Format("Could not get a value of the job parameter `{0}`. See inner exception for details.", name), ex);
			}
			return t;
		}
	}
}
