using System;
using System.Globalization;

namespace System.Data
{
	// Token: 0x020000F3 RID: 243
	internal sealed class ExprException
	{
		// Token: 0x06000FA9 RID: 4009 RVA: 0x0007E434 File Offset: 0x0007D834
		private ExprException()
		{
		}

		// Token: 0x06000FAA RID: 4010 RVA: 0x0007E448 File Offset: 0x0007D848
		private static OverflowException _Overflow(string error)
		{
			OverflowException ex = new OverflowException(error);
			ExceptionBuilder.TraceExceptionAsReturnValue(ex);
			return ex;
		}

		// Token: 0x06000FAB RID: 4011 RVA: 0x0007E464 File Offset: 0x0007D864
		private static InvalidExpressionException _Expr(string error)
		{
			InvalidExpressionException ex = new InvalidExpressionException(error);
			ExceptionBuilder.TraceExceptionAsReturnValue(ex);
			return ex;
		}

		// Token: 0x06000FAC RID: 4012 RVA: 0x0007E480 File Offset: 0x0007D880
		private static SyntaxErrorException _Syntax(string error)
		{
			SyntaxErrorException ex = new SyntaxErrorException(error);
			ExceptionBuilder.TraceExceptionAsReturnValue(ex);
			return ex;
		}

		// Token: 0x06000FAD RID: 4013 RVA: 0x0007E49C File Offset: 0x0007D89C
		private static EvaluateException _Eval(string error)
		{
			EvaluateException ex = new EvaluateException(error);
			ExceptionBuilder.TraceExceptionAsReturnValue(ex);
			return ex;
		}

		// Token: 0x06000FAE RID: 4014 RVA: 0x0007E4B8 File Offset: 0x0007D8B8
		private static EvaluateException _Eval(string error, Exception innerException)
		{
			EvaluateException ex = new EvaluateException(error);
			ExceptionBuilder.TraceExceptionAsReturnValue(ex);
			return ex;
		}

		// Token: 0x06000FAF RID: 4015 RVA: 0x0007E4D4 File Offset: 0x0007D8D4
		public static Exception InvokeArgument()
		{
			return ExceptionBuilder._Argument(Res.GetString("Expr_InvokeArgument"));
		}

		// Token: 0x06000FB0 RID: 4016 RVA: 0x0007E4F0 File Offset: 0x0007D8F0
		public static Exception NYI(string moreinfo)
		{
			string @string = Res.GetString("Expr_NYI", new object[] { moreinfo });
			return ExprException._Expr(@string);
		}

		// Token: 0x06000FB1 RID: 4017 RVA: 0x0007E518 File Offset: 0x0007D918
		public static Exception MissingOperand(OperatorInfo before)
		{
			return ExprException._Syntax(Res.GetString("Expr_MissingOperand", new object[] { Operators.ToString(before.op) }));
		}

		// Token: 0x06000FB2 RID: 4018 RVA: 0x0007E548 File Offset: 0x0007D948
		public static Exception MissingOperator(string token)
		{
			return ExprException._Syntax(Res.GetString("Expr_MissingOperand", new object[] { token }));
		}

		// Token: 0x06000FB3 RID: 4019 RVA: 0x0007E570 File Offset: 0x0007D970
		public static Exception TypeMismatch(string expr)
		{
			return ExprException._Eval(Res.GetString("Expr_TypeMismatch", new object[] { expr }));
		}

		// Token: 0x06000FB4 RID: 4020 RVA: 0x0007E598 File Offset: 0x0007D998
		public static Exception FunctionArgumentOutOfRange(string arg, string func)
		{
			return ExceptionBuilder._ArgumentOutOfRange(arg, Res.GetString("Expr_ArgumentOutofRange", new object[] { func }));
		}

		// Token: 0x06000FB5 RID: 4021 RVA: 0x0007E5C0 File Offset: 0x0007D9C0
		public static Exception ExpressionTooComplex()
		{
			return ExprException._Eval(Res.GetString("Expr_ExpressionTooComplex"));
		}

		// Token: 0x06000FB6 RID: 4022 RVA: 0x0007E5DC File Offset: 0x0007D9DC
		public static Exception UnboundName(string name)
		{
			return ExprException._Eval(Res.GetString("Expr_UnboundName", new object[] { name }));
		}

		// Token: 0x06000FB7 RID: 4023 RVA: 0x0007E604 File Offset: 0x0007DA04
		public static Exception InvalidString(string str)
		{
			return ExprException._Syntax(Res.GetString("Expr_InvalidString", new object[] { str }));
		}

		// Token: 0x06000FB8 RID: 4024 RVA: 0x0007E62C File Offset: 0x0007DA2C
		public static Exception UndefinedFunction(string name)
		{
			return ExprException._Eval(Res.GetString("Expr_UndefinedFunction", new object[] { name }));
		}

		// Token: 0x06000FB9 RID: 4025 RVA: 0x0007E654 File Offset: 0x0007DA54
		public static Exception SyntaxError()
		{
			return ExprException._Syntax(Res.GetString("Expr_Syntax"));
		}

		// Token: 0x06000FBA RID: 4026 RVA: 0x0007E670 File Offset: 0x0007DA70
		public static Exception FunctionArgumentCount(string name)
		{
			return ExprException._Eval(Res.GetString("Expr_FunctionArgumentCount", new object[] { name }));
		}

		// Token: 0x06000FBB RID: 4027 RVA: 0x0007E698 File Offset: 0x0007DA98
		public static Exception MissingRightParen()
		{
			return ExprException._Syntax(Res.GetString("Expr_MissingRightParen"));
		}

		// Token: 0x06000FBC RID: 4028 RVA: 0x0007E6B4 File Offset: 0x0007DAB4
		public static Exception UnknownToken(string token, int position)
		{
			return ExprException._Syntax(Res.GetString("Expr_UnknownToken", new object[]
			{
				token,
				position.ToString(CultureInfo.InvariantCulture)
			}));
		}

		// Token: 0x06000FBD RID: 4029 RVA: 0x0007E6EC File Offset: 0x0007DAEC
		public static Exception UnknownToken(Tokens tokExpected, Tokens tokCurr, int position)
		{
			return ExprException._Syntax(Res.GetString("Expr_UnknownToken1", new object[]
			{
				tokExpected.ToString(),
				tokCurr.ToString(),
				position.ToString(CultureInfo.InvariantCulture)
			}));
		}

		// Token: 0x06000FBE RID: 4030 RVA: 0x0007E740 File Offset: 0x0007DB40
		public static Exception DatatypeConvertion(Type type1, Type type2)
		{
			return ExprException._Eval(Res.GetString("Expr_DatatypeConvertion", new object[]
			{
				type1.ToString(),
				type2.ToString()
			}));
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x0007E774 File Offset: 0x0007DB74
		public static Exception DatavalueConvertion(object value, Type type, Exception innerException)
		{
			return ExprException._Eval(Res.GetString("Expr_DatavalueConvertion", new object[]
			{
				value.ToString(),
				type.ToString()
			}), innerException);
		}

		// Token: 0x06000FC0 RID: 4032 RVA: 0x0007E7AC File Offset: 0x0007DBAC
		public static Exception InvalidName(string name)
		{
			return ExprException._Syntax(Res.GetString("Expr_InvalidName", new object[] { name }));
		}

		// Token: 0x06000FC1 RID: 4033 RVA: 0x0007E7D4 File Offset: 0x0007DBD4
		public static Exception InvalidDate(string date)
		{
			return ExprException._Syntax(Res.GetString("Expr_InvalidDate", new object[] { date }));
		}

		// Token: 0x06000FC2 RID: 4034 RVA: 0x0007E7FC File Offset: 0x0007DBFC
		public static Exception NonConstantArgument()
		{
			return ExprException._Eval(Res.GetString("Expr_NonConstantArgument"));
		}

		// Token: 0x06000FC3 RID: 4035 RVA: 0x0007E818 File Offset: 0x0007DC18
		public static Exception InvalidPattern(string pat)
		{
			return ExprException._Eval(Res.GetString("Expr_InvalidPattern", new object[] { pat }));
		}

		// Token: 0x06000FC4 RID: 4036 RVA: 0x0007E840 File Offset: 0x0007DC40
		public static Exception InWithoutParentheses()
		{
			return ExprException._Syntax(Res.GetString("Expr_InWithoutParentheses"));
		}

		// Token: 0x06000FC5 RID: 4037 RVA: 0x0007E85C File Offset: 0x0007DC5C
		public static Exception InWithoutList()
		{
			return ExprException._Syntax(Res.GetString("Expr_InWithoutList"));
		}

		// Token: 0x06000FC6 RID: 4038 RVA: 0x0007E878 File Offset: 0x0007DC78
		public static Exception InvalidIsSyntax()
		{
			return ExprException._Syntax(Res.GetString("Expr_IsSyntax"));
		}

		// Token: 0x06000FC7 RID: 4039 RVA: 0x0007E894 File Offset: 0x0007DC94
		public static Exception Overflow(Type type)
		{
			return ExprException._Overflow(Res.GetString("Expr_Overflow", new object[] { type.Name }));
		}

		// Token: 0x06000FC8 RID: 4040 RVA: 0x0007E8C0 File Offset: 0x0007DCC0
		public static Exception ArgumentType(string function, int arg, Type type)
		{
			return ExprException._Eval(Res.GetString("Expr_ArgumentType", new object[]
			{
				function,
				arg.ToString(CultureInfo.InvariantCulture),
				type.ToString()
			}));
		}

		// Token: 0x06000FC9 RID: 4041 RVA: 0x0007E900 File Offset: 0x0007DD00
		public static Exception ArgumentTypeInteger(string function, int arg)
		{
			return ExprException._Eval(Res.GetString("Expr_ArgumentTypeInteger", new object[]
			{
				function,
				arg.ToString(CultureInfo.InvariantCulture)
			}));
		}

		// Token: 0x06000FCA RID: 4042 RVA: 0x0007E938 File Offset: 0x0007DD38
		public static Exception TypeMismatchInBinop(int op, Type type1, Type type2)
		{
			return ExprException._Eval(Res.GetString("Expr_TypeMismatchInBinop", new object[]
			{
				Operators.ToString(op),
				type1.ToString(),
				type2.ToString()
			}));
		}

		// Token: 0x06000FCB RID: 4043 RVA: 0x0007E978 File Offset: 0x0007DD78
		public static Exception AmbiguousBinop(int op, Type type1, Type type2)
		{
			return ExprException._Eval(Res.GetString("Expr_AmbiguousBinop", new object[]
			{
				Operators.ToString(op),
				type1.ToString(),
				type2.ToString()
			}));
		}

		// Token: 0x06000FCC RID: 4044 RVA: 0x0007E9B8 File Offset: 0x0007DDB8
		public static Exception UnsupportedOperator(int op)
		{
			return ExprException._Eval(Res.GetString("Expr_UnsupportedOperator", new object[] { Operators.ToString(op) }));
		}

		// Token: 0x06000FCD RID: 4045 RVA: 0x0007E9E4 File Offset: 0x0007DDE4
		public static Exception InvalidNameBracketing(string name)
		{
			return ExprException._Syntax(Res.GetString("Expr_InvalidNameBracketing", new object[] { name }));
		}

		// Token: 0x06000FCE RID: 4046 RVA: 0x0007EA0C File Offset: 0x0007DE0C
		public static Exception MissingOperandBefore(string op)
		{
			return ExprException._Syntax(Res.GetString("Expr_MissingOperandBefore", new object[] { op }));
		}

		// Token: 0x06000FCF RID: 4047 RVA: 0x0007EA34 File Offset: 0x0007DE34
		public static Exception TooManyRightParentheses()
		{
			return ExprException._Syntax(Res.GetString("Expr_TooManyRightParentheses"));
		}

		// Token: 0x06000FD0 RID: 4048 RVA: 0x0007EA50 File Offset: 0x0007DE50
		public static Exception UnresolvedRelation(string name, string expr)
		{
			return ExprException._Eval(Res.GetString("Expr_UnresolvedRelation", new object[] { name, expr }));
		}

		// Token: 0x06000FD1 RID: 4049 RVA: 0x0007EA7C File Offset: 0x0007DE7C
		internal static EvaluateException BindFailure(string relationName)
		{
			return ExprException._Eval(Res.GetString("Expr_BindFailure", new object[] { relationName }));
		}

		// Token: 0x06000FD2 RID: 4050 RVA: 0x0007EAA4 File Offset: 0x0007DEA4
		public static Exception AggregateArgument()
		{
			return ExprException._Syntax(Res.GetString("Expr_AggregateArgument"));
		}

		// Token: 0x06000FD3 RID: 4051 RVA: 0x0007EAC0 File Offset: 0x0007DEC0
		public static Exception AggregateUnbound(string expr)
		{
			return ExprException._Eval(Res.GetString("Expr_AggregateUnbound", new object[] { expr }));
		}

		// Token: 0x06000FD4 RID: 4052 RVA: 0x0007EAE8 File Offset: 0x0007DEE8
		public static Exception EvalNoContext()
		{
			return ExprException._Eval(Res.GetString("Expr_EvalNoContext"));
		}

		// Token: 0x06000FD5 RID: 4053 RVA: 0x0007EB04 File Offset: 0x0007DF04
		public static Exception ExpressionUnbound(string expr)
		{
			return ExprException._Eval(Res.GetString("Expr_ExpressionUnbound", new object[] { expr }));
		}

		// Token: 0x06000FD6 RID: 4054 RVA: 0x0007EB2C File Offset: 0x0007DF2C
		public static Exception ComputeNotAggregate(string expr)
		{
			return ExprException._Eval(Res.GetString("Expr_ComputeNotAggregate", new object[] { expr }));
		}

		// Token: 0x06000FD7 RID: 4055 RVA: 0x0007EB54 File Offset: 0x0007DF54
		public static Exception FilterConvertion(string expr)
		{
			return ExprException._Eval(Res.GetString("Expr_FilterConvertion", new object[] { expr }));
		}

		// Token: 0x06000FD8 RID: 4056 RVA: 0x0007EB7C File Offset: 0x0007DF7C
		public static Exception LookupArgument()
		{
			return ExprException._Syntax(Res.GetString("Expr_LookupArgument"));
		}

		// Token: 0x06000FD9 RID: 4057 RVA: 0x0007EB98 File Offset: 0x0007DF98
		public static Exception InvalidType(string typeName)
		{
			return ExprException._Eval(Res.GetString("Expr_InvalidType", new object[] { typeName }));
		}

		// Token: 0x06000FDA RID: 4058 RVA: 0x0007EBC0 File Offset: 0x0007DFC0
		public static Exception InvalidHoursArgument()
		{
			return ExprException._Eval(Res.GetString("Expr_InvalidHoursArgument"));
		}

		// Token: 0x06000FDB RID: 4059 RVA: 0x0007EBDC File Offset: 0x0007DFDC
		public static Exception InvalidMinutesArgument()
		{
			return ExprException._Eval(Res.GetString("Expr_InvalidMinutesArgument"));
		}

		// Token: 0x06000FDC RID: 4060 RVA: 0x0007EBF8 File Offset: 0x0007DFF8
		public static Exception InvalidTimeZoneRange()
		{
			return ExprException._Eval(Res.GetString("Expr_InvalidTimeZoneRange"));
		}

		// Token: 0x06000FDD RID: 4061 RVA: 0x0007EC14 File Offset: 0x0007E014
		public static Exception MismatchKindandTimeSpan()
		{
			return ExprException._Eval(Res.GetString("Expr_MismatchKindandTimeSpan"));
		}

		// Token: 0x06000FDE RID: 4062 RVA: 0x0007EC30 File Offset: 0x0007E030
		public static Exception UnsupportedDataType(Type type)
		{
			return ExceptionBuilder._Argument(Res.GetString("Expr_UnsupportedType", new object[] { type.FullName }));
		}
	}
}
