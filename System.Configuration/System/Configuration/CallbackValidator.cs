using System;

namespace System.Configuration
{
	/// <summary>Provides dynamic validation of an object.</summary>
	// Token: 0x02000013 RID: 19
	public sealed class CallbackValidator : ConfigurationValidatorBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.CallbackValidator" /> class.</summary>
		/// <param name="type">The type of object that will be validated.</param>
		/// <param name="callback">The <see cref="T:System.Configuration.ValidatorCallback" /> used as the delegate.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="type" /> is <see langword="null" />.</exception>
		// Token: 0x060000A9 RID: 169 RVA: 0x00007447 File Offset: 0x00005647
		public CallbackValidator(Type type, ValidatorCallback callback)
			: this(callback)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			this._type = type;
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0000746B File Offset: 0x0000566B
		internal CallbackValidator(ValidatorCallback callback)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			this._type = null;
			this._callback = callback;
		}

		/// <summary>Determines whether the type of the object can be validated.</summary>
		/// <param name="type">The type of object.</param>
		/// <returns>
		///   <see langword="true" /> if the <see langword="type" /> parameter matches the type used as the first parameter when creating an instance of <see cref="T:System.Configuration.CallbackValidator" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060000AB RID: 171 RVA: 0x0000748F File Offset: 0x0000568F
		public override bool CanValidate(Type type)
		{
			return type == this._type || this._type == null;
		}

		/// <summary>Determines whether the value of an object is valid.</summary>
		/// <param name="value">The value of an object.</param>
		// Token: 0x060000AC RID: 172 RVA: 0x000074AD File Offset: 0x000056AD
		public override void Validate(object value)
		{
			this._callback(value);
		}

		// Token: 0x04000129 RID: 297
		private Type _type;

		// Token: 0x0400012A RID: 298
		private ValidatorCallback _callback;
	}
}
