using System;

namespace System.Web.Http.Services
{
	/// <summary> Provides a method for retrieving the innermost object of an object that might be wrapped by an &lt;see cref="T:System.Web.Http.Services.IDecorator`1" /&gt;. </summary>
	// Token: 0x0200009F RID: 159
	public static class Decorator
	{
		/// <summary> Gets the innermost object which does not implement &lt;see cref="T:System.Web.Http.Services.IDecorator`1" /&gt;. </summary>
		/// <param name="outer">Object which needs to be unwrapped.</param>
		/// <typeparam name="T"></typeparam>
		// Token: 0x060003D1 RID: 977 RVA: 0x0000BFC4 File Offset: 0x0000A1C4
		public static T GetInner<T>(T outer)
		{
			T t = outer;
			IDecorator<T> decorator2;
			for (IDecorator<T> decorator = t as IDecorator<T>; decorator != null; decorator = decorator2)
			{
				t = decorator.Inner;
				decorator2 = t as IDecorator<T>;
				if (decorator == decorator2)
				{
					break;
				}
			}
			return t;
		}
	}
}
