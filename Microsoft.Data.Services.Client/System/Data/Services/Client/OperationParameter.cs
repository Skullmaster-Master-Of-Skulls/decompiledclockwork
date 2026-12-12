using System;

namespace System.Data.Services.Client
{
	/// <summary>Represents a parameter passed to a service action, service function or a service operation when it is Executed.</summary>
	// Token: 0x0200002B RID: 43
	public abstract class OperationParameter
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Services.Client.OperationParameter" /> class.</summary>
		/// <param name="name">The name of the operation parameter.</param>
		/// <param name="value">The value of the operation parameter.</param>
		// Token: 0x0600014A RID: 330 RVA: 0x0000800A File Offset: 0x0000620A
		protected OperationParameter(string name, object value)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentException(Strings.Context_MissingOperationParameterName);
			}
			this.parameterName = name;
			this.parameterValue = value;
		}

		/// <summary>Gets the name of the operation parameter. </summary>
		/// <returns>The name of the operation parameter.</returns>
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600014B RID: 331 RVA: 0x00008033 File Offset: 0x00006233
		public string Name
		{
			get
			{
				return this.parameterName;
			}
		}

		/// <summary>Gets the value of the operation parameter. </summary>
		/// <returns>The value of the operation parameter.</returns>
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600014C RID: 332 RVA: 0x0000803B File Offset: 0x0000623B
		public object Value
		{
			get
			{
				return this.parameterValue;
			}
		}

		/// <summary>The name of the operation parameter.</summary>
		// Token: 0x040001DE RID: 478
		private string parameterName;

		/// <summary>The value of the operation parameter.</summary>
		// Token: 0x040001DF RID: 479
		private object parameterValue;
	}
}
