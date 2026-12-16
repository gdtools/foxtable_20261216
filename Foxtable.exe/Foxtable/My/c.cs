using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.My
{
	// Token: 0x02000554 RID: 1364
	[HideModuleName]
	[GeneratedCode("MyTemplate", "11.0.0.0")]
	[StandardModule]
	internal sealed class c
	{
		// Token: 0x06005B7A RID: 23418 RVA: 0x00270293 File Offset: 0x0026E493
		[DebuggerHidden]
		internal static Foxtable.My.a <<EMPTY_NAME>>()
		{
			return Foxtable.My.c.oo0o__o00O._..o_._O_00ooo.();
		}

		// Token: 0x06005B7B RID: 23419 RVA: 0x0027029F File Offset: 0x0026E49F
		[DebuggerHidden]
		internal static d <<EMPTY_NAME>>()
		{
			return Foxtable.My.c.oo0o__o00O._..o_._O_00ooo.();
		}

		// Token: 0x06005B7C RID: 23420 RVA: 0x002702AB File Offset: 0x0026E4AB
		[DebuggerHidden]
		internal static User <<EMPTY_NAME>>()
		{
			return Foxtable.My.c.oo0o__o00O._..o_._O_00ooo.();
		}

		// Token: 0x06005B7D RID: 23421 RVA: 0x002702B7 File Offset: 0x0026E4B7
		[DebuggerHidden]
		internal static Foxtable.My.c.b <<EMPTY_NAME>>()
		{
			return Foxtable.My.c.oo0o__o00O._..o_._O_00ooo.();
		}

		// Token: 0x06005B7E RID: 23422 RVA: 0x002702C3 File Offset: 0x0026E4C3
		[DebuggerHidden]
		internal static Foxtable.My.c.c <<EMPTY_NAME>>()
		{
			return Foxtable.My.c.oo0o__o00O._..o_._O_00ooo.();
		}

		// Token: 0x04002362 RID: 9058
		private static readonly Foxtable.My.c<Foxtable.My.a>.a <<EMPTY_NAME>> = new Foxtable.My.c<Foxtable.My.a>.a();

		// Token: 0x04002363 RID: 9059
		private static readonly Foxtable.My.c<d>.a <<EMPTY_NAME>> = new Foxtable.My.c<d>.a();

		// Token: 0x04002364 RID: 9060
		private static readonly Foxtable.My.c<User>.a <<EMPTY_NAME>> = new Foxtable.My.c<User>.a();

		// Token: 0x04002365 RID: 9061
		private static Foxtable.My.c<Foxtable.My.c.b>.a <<EMPTY_NAME>> = new Foxtable.My.c<Foxtable.My.c.b>.a();

		// Token: 0x04002366 RID: 9062
		private static readonly Foxtable.My.c<Foxtable.My.c.c>.a <<EMPTY_NAME>> = new Foxtable.My.c<Foxtable.My.c.c>.a();

		// Token: 0x02000555 RID: 1365
		[MyGroupCollection("System.Windows.Forms.Form", "Create__Instance__", "Dispose__Instance__", "My.MyProject.Forms")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		internal sealed class b
		{
			// Token: 0x06005B7F RID: 23423 RVA: 0x002702D0 File Offset: 0x0026E4D0
			[DebuggerHidden]
			private static a <<EMPTY_NAME>><a>(a A_0) where a : Form, new()
			{
				if (A_0 == null || A_0.IsDisposed)
				{
					if (Foxtable.My.c.b.o0_o.Oo0. != null)
					{
						if (Foxtable.My.c.b.o0_o.Oo0..ContainsKey(typeof(a)))
						{
							throw new InvalidOperationException(Utils.GetResourceString("WinForms_RecursiveFormCreate", new string[0]));
						}
					}
					else
					{
						Foxtable.My.c.b.o0_o.Oo0. = new Hashtable();
					}
					Foxtable.My.c.b.o0_o.Oo0..Add(typeof(a), null);
					try
					{
						return Activator.CreateInstance<a>();
					}
					catch (TargetInvocationException ex) when (ex.InnerException != null)
					{
						throw new InvalidOperationException(Utils.GetResourceString("WinForms_SeeInnerException", new string[]
						{
							ex.InnerException.Message
						}), ex.InnerException);
					}
					finally
					{
						Foxtable.My.c.b.o0_o.Oo0..Remove(typeof(a));
					}
				}
				return A_0;
			}

			// Token: 0x06005B80 RID: 23424 RVA: 0x002703D4 File Offset: 0x0026E5D4
			[DebuggerHidden]
			private void <<EMPTY_NAME>><a>(ref a A_0) where a : Form
			{
				A_0.Dispose();
				A_0 = default(a);
			}

			// Token: 0x06005B81 RID: 23425 RVA: 0x002703E9 File Offset: 0x0026E5E9
			[EditorBrowsable(EditorBrowsableState.Never)]
			[DebuggerHidden]
			public b()
			{
			}

			// Token: 0x06005B82 RID: 23426 RVA: 0x002703F1 File Offset: 0x0026E5F1
			[EditorBrowsable(EditorBrowsableState.Never)]
			public bool <<EMPTY_NAME>>(object A_0)
			{
				return base.Equals(RuntimeHelpers.GetObjectValue(A_0));
			}

			// Token: 0x06005B83 RID: 23427 RVA: 0x002703FF File Offset: 0x0026E5FF
			[EditorBrowsable(EditorBrowsableState.Never)]
			public int <<EMPTY_NAME>>()
			{
				return base.GetHashCode();
			}

			// Token: 0x06005B84 RID: 23428 RVA: 0x00270407 File Offset: 0x0026E607
			[EditorBrowsable(EditorBrowsableState.Never)]
			internal Type <<EMPTY_NAME>>()
			{
				return typeof(Foxtable.My.c.b);
			}

			// Token: 0x06005B85 RID: 23429 RVA: 0x00270413 File Offset: 0x0026E613
			[EditorBrowsable(EditorBrowsableState.Never)]
			public string <<EMPTY_NAME>>()
			{
				return base.ToString();
			}

			// Token: 0x06005B86 RID: 23430 RVA: 0x0027041B File Offset: 0x0026E61B
			public o_O_O00O0O_o <<EMPTY_NAME>>()
			{
				this.o0_o.Oo0. = Foxtable.My.c.b.oo0o__o00O._.<o_O_O00O0O_o>(this.o0_o.Oo0.);
				return this.o0_o.Oo0.;
			}

			// Token: 0x06005B87 RID: 23431 RVA: 0x00270434 File Offset: 0x0026E634
			public OO0O00o__00 <<EMPTY_NAME>>()
			{
				this.o0_o.Oo0. = Foxtable.My.c.b.oo0o__o00O._.<OO0O00o__00>(this.o0_o.Oo0.);
				return this.o0_o.Oo0.;
			}

			// Token: 0x06005B88 RID: 23432 RVA: 0x0027044D File Offset: 0x0026E64D
			public o__ <<EMPTY_NAME>>()
			{
				this.o0_o.Oo0. = Foxtable.My.c.b.oo0o__o00O._.<o__>(this.o0_o.Oo0.);
				return this.o0_o.Oo0.;
			}

			// Token: 0x06005B89 RID: 23433 RVA: 0x00270466 File Offset: 0x0026E666
			public oo0_ <<EMPTY_NAME>>()
			{
				this.o0_o.Oo0. = Foxtable.My.c.b.oo0o__o00O._.<oo0_>(this.o0_o.Oo0.);
				return this.o0_o.Oo0.;
			}

			// Token: 0x06005B8A RID: 23434 RVA: 0x0027047F File Offset: 0x0026E67F
			public g1 <<EMPTY_NAME>>()
			{
				this.o0_o.Oo0. = Foxtable.My.c.b.oo0o__o00O._.<g1>(this.o0_o.Oo0.);
				return this.o0_o.Oo0.;
			}

			// Token: 0x06005B8B RID: 23435 RVA: 0x00270498 File Offset: 0x0026E698
			public o\u3000\u3000\u3000\u3002\u3002\u3000\u3002\u3002_0 <<EMPTY_NAME>>()
			{
				this.o0_o.Oo0. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000\u3000\u3000\u3002\u3002\u3000\u3002\u3002_0>(this.o0_o.Oo0.);
				return this.o0_o.Oo0.;
			}

			// Token: 0x06005B8C RID: 23436 RVA: 0x002704B1 File Offset: 0x0026E6B1
			public O\u3000\u3002\u3000\u3000\u3002\u3002\u3000\u3002\u3002\u3002 <<EMPTY_NAME>>()
			{
				this.O0Oo.o0OOO. = Foxtable.My.c.b.oo0o__o00O._.<O\u3000\u3002\u3000\u3000\u3002\u3002\u3000\u3002\u3002\u3002>(this.O0Oo.o0OOO.);
				return this.O0Oo.o0OOO.;
			}

			// Token: 0x06005B8D RID: 23437 RVA: 0x002704CA File Offset: 0x0026E6CA
			public o\u3002\u3000 <<EMPTY_NAME>>()
			{
				this.O0Oo.o0OOO. = Foxtable.My.c.b.oo0o__o00O._.<o\u3002\u3000>(this.O0Oo.o0OOO.);
				return this.O0Oo.o0OOO.;
			}

			// Token: 0x06005B8E RID: 23438 RVA: 0x002704E3 File Offset: 0x0026E6E3
			public OO_\u3002_\u3002\u3000\u3000\u3002\u3002\u3002 <<EMPTY_NAME>>()
			{
				this.O0Oo.o0OOO. = Foxtable.My.c.b.oo0o__o00O._.<OO_\u3002_\u3002\u3000\u3000\u3002\u3002\u3002>(this.O0Oo.o0OOO.);
				return this.O0Oo.o0OOO.;
			}

			// Token: 0x06005B8F RID: 23439 RVA: 0x002704FC File Offset: 0x0026E6FC
			public OO\u3000\u30020\u30000\u3002O\u3000\u3002\u3000 <<EMPTY_NAME>>()
			{
				this.O0Oo.o0OOO. = Foxtable.My.c.b.oo0o__o00O._.<OO\u3000\u30020\u30000\u3002O\u3000\u3002\u3000>(this.O0Oo.o0OOO.);
				return this.O0Oo.o0OOO.;
			}

			// Token: 0x06005B90 RID: 23440 RVA: 0x00270515 File Offset: 0x0026E715
			public o\u3002\u3000\u3000 <<EMPTY_NAME>>()
			{
				this.O0Oo.o0OOO. = Foxtable.My.c.b.oo0o__o00O._.<o\u3002\u3000\u3000>(this.O0Oo.o0OOO.);
				return this.O0Oo.o0OOO.;
			}

			// Token: 0x06005B91 RID: 23441 RVA: 0x0027052E File Offset: 0x0026E72E
			public o\u3000_\u3000\u3000o <<EMPTY_NAME>>()
			{
				this.O0Oo.o0OOO. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000_\u3000\u3000o>(this.O0Oo.o0OOO.);
				return this.O0Oo.o0OOO.;
			}

			// Token: 0x06005B92 RID: 23442 RVA: 0x00270547 File Offset: 0x0026E747
			public o\u3000\u3002\u3002\u3000\u3000\u3000 <<EMPTY_NAME>>()
			{
				this.O0Oo.o0OOO. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000\u3002\u3002\u3000\u3000\u3000>(this.O0Oo.o0OOO.);
				return this.O0Oo.o0OOO.;
			}

			// Token: 0x06005B93 RID: 23443 RVA: 0x00270560 File Offset: 0x0026E760
			public O\u3002\u3000\u3002\u3000\u3000\u3000\u3000 <<EMPTY_NAME>>()
			{
				this.O0Oo.o0OOO. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002\u3000\u3002\u3000\u3000\u3000\u3000>(this.O0Oo.o0OOO.);
				return this.O0Oo.o0OOO.;
			}

			// Token: 0x06005B94 RID: 23444 RVA: 0x00270579 File Offset: 0x0026E779
			public O\u30020\u3000 <<EMPTY_NAME>>()
			{
				this.O0Oo.o0OOO. = Foxtable.My.c.b.oo0o__o00O._.<O\u30020\u3000>(this.O0Oo.o0OOO.);
				return this.O0Oo.o0OOO.;
			}

			// Token: 0x06005B95 RID: 23445 RVA: 0x00270592 File Offset: 0x0026E792
			public o\u3002\u3000\u3000\u3000\u3000\u3000\u3002\u3000\u3002o <<EMPTY_NAME>>()
			{
				this.O0Oo.o0OOO. = Foxtable.My.c.b.oo0o__o00O._.<o\u3002\u3000\u3000\u3000\u3000\u3000\u3002\u3000\u3002o>(this.O0Oo.o0OOO.);
				return this.O0Oo.o0OOO.;
			}

			// Token: 0x06005B96 RID: 23446 RVA: 0x002705AB File Offset: 0x0026E7AB
			public O\u3002\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3000o <<EMPTY_NAME>>()
			{
				this.O_o__O.o0. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3000o>(this.O_o__O.o0.);
				return this.O_o__O.o0.;
			}

			// Token: 0x06005B97 RID: 23447 RVA: 0x002705C4 File Offset: 0x0026E7C4
			public o\u3000\u3000 <<EMPTY_NAME>>()
			{
				this.O_o__O.o0. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000\u3000>(this.O_o__O.o0.);
				return this.O_o__O.o0.;
			}

			// Token: 0x06005B98 RID: 23448 RVA: 0x002705DD File Offset: 0x0026E7DD
			public O\u3000\u3002\u3002 <<EMPTY_NAME>>()
			{
				this.O_o__O.o0. = Foxtable.My.c.b.oo0o__o00O._.<O\u3000\u3002\u3002>(this.O_o__O.o0.);
				return this.O_o__O.o0.;
			}

			// Token: 0x06005B99 RID: 23449 RVA: 0x002705F6 File Offset: 0x0026E7F6
			public o\u3000\u3000\u3000\u3002O <<EMPTY_NAME>>()
			{
				this.O_o__O.o0. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000\u3000\u3000\u3002O>(this.O_o__O.o0.);
				return this.O_o__O.o0.;
			}

			// Token: 0x06005B9A RID: 23450 RVA: 0x0027060F File Offset: 0x0026E80F
			public OO\u3002\u3000\u3000 <<EMPTY_NAME>>()
			{
				this.O_o__O.o0. = Foxtable.My.c.b.oo0o__o00O._.<OO\u3002\u3000\u3000>(this.O_o__O.o0.);
				return this.O_o__O.o0.;
			}

			// Token: 0x06005B9B RID: 23451 RVA: 0x00270628 File Offset: 0x0026E828
			public O\u3000\u3002\u3002\u3000\u3002\u3002 <<EMPTY_NAME>>()
			{
				this.O_o__O.o0. = Foxtable.My.c.b.oo0o__o00O._.<O\u3000\u3002\u3002\u3000\u3002\u3002>(this.O_o__O.o0.);
				return this.O_o__O.o0.;
			}

			// Token: 0x06005B9C RID: 23452 RVA: 0x00270641 File Offset: 0x0026E841
			public o\u3002\u3002\u3000\u3002\u3000\u3002 <<EMPTY_NAME>>()
			{
				this.O_o__O.o0. = Foxtable.My.c.b.oo0o__o00O._.<o\u3002\u3002\u3000\u3002\u3000\u3002>(this.O_o__O.o0.);
				return this.O_o__O.o0.;
			}

			// Token: 0x06005B9D RID: 23453 RVA: 0x0027065A File Offset: 0x0026E85A
			public O\u3002O\u3000\u3000 <<EMPTY_NAME>>()
			{
				this.O_o__O.o0. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002O\u3000\u3000>(this.O_o__O.o0.);
				return this.O_o__O.o0.;
			}

			// Token: 0x06005B9E RID: 23454 RVA: 0x00270673 File Offset: 0x0026E873
			public O\u3000\u3002\u3000\u3002\u3000\u3002 <<EMPTY_NAME>>()
			{
				this.O_o__O.o0. = Foxtable.My.c.b.oo0o__o00O._.<O\u3000\u3002\u3000\u3002\u3000\u3002>(this.O_o__O.o0.);
				return this.O_o__O.o0.;
			}

			// Token: 0x06005B9F RID: 23455 RVA: 0x0027068C File Offset: 0x0026E88C
			public o\u3000\u3000\u3000\u3002\u3002\u3002\u3000\u3002\u3002\u3002\u3002\u3000 <<EMPTY_NAME>>()
			{
				this.O_o__O.o0. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000\u3000\u3000\u3002\u3002\u3002\u3000\u3002\u3002\u3002\u3002\u3000>(this.O_o__O.o0.);
				return this.O_o__O.o0.;
			}

			// Token: 0x06005BA0 RID: 23456 RVA: 0x002706A5 File Offset: 0x0026E8A5
			public O__\u3002\u3002\u3000\u3000\u3002\u3002 <<EMPTY_NAME>>()
			{
				this.OoO._oOo. = Foxtable.My.c.b.oo0o__o00O._.<O__\u3002\u3002\u3000\u3000\u3002\u3002>(this.OoO._oOo.);
				return this.OoO._oOo.;
			}

			// Token: 0x06005BA1 RID: 23457 RVA: 0x002706BE File Offset: 0x0026E8BE
			public O\u3002\u3000\u3002\u3000 <<EMPTY_NAME>>()
			{
				this.OoO._oOo. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002\u3000\u3002\u3000>(this.OoO._oOo.);
				return this.OoO._oOo.;
			}

			// Token: 0x06005BA2 RID: 23458 RVA: 0x002706D7 File Offset: 0x0026E8D7
			public O\u3002\u3000\u3002\u3002 <<EMPTY_NAME>>()
			{
				this.OoO._oOo. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002\u3000\u3002\u3002>(this.OoO._oOo.);
				return this.OoO._oOo.;
			}

			// Token: 0x06005BA3 RID: 23459 RVA: 0x002706F0 File Offset: 0x0026E8F0
			public o_\u3002\u3000\u3002\u3000\u3002\u3000\u3000\u3002 <<EMPTY_NAME>>()
			{
				this.OoO._oOo. = Foxtable.My.c.b.oo0o__o00O._.<o_\u3002\u3000\u3002\u3000\u3002\u3000\u3000\u3002>(this.OoO._oOo.);
				return this.OoO._oOo.;
			}

			// Token: 0x06005BA4 RID: 23460 RVA: 0x00270709 File Offset: 0x0026E909
			public O\u3002\u3002\u3002\u3002\u3000\u3000\u3002\u3002 <<EMPTY_NAME>>()
			{
				this.OoO._oOo. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002\u3002\u3002\u3002\u3000\u3000\u3002\u3002>(this.OoO._oOo.);
				return this.OoO._oOo.;
			}

			// Token: 0x06005BA5 RID: 23461 RVA: 0x00270722 File Offset: 0x0026E922
			public O\u3002\u3000\u3000\u3002\u3002\u3002\u3000\u3000\u3002 <<EMPTY_NAME>>()
			{
				this.OoO._oOo. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002\u3000\u3000\u3002\u3002\u3002\u3000\u3000\u3002>(this.OoO._oOo.);
				return this.OoO._oOo.;
			}

			// Token: 0x06005BA6 RID: 23462 RVA: 0x0027073B File Offset: 0x0026E93B
			public hy <<EMPTY_NAME>>()
			{
				this.OoO._oOo. = Foxtable.My.c.b.oo0o__o00O._.<hy>(this.OoO._oOo.);
				return this.OoO._oOo.;
			}

			// Token: 0x06005BA7 RID: 23463 RVA: 0x00270754 File Offset: 0x0026E954
			public o_\u3000\u3000\u3000\u3002O\u3002 <<EMPTY_NAME>>()
			{
				this.OoO._oOo. = Foxtable.My.c.b.oo0o__o00O._.<o_\u3000\u3000\u3000\u3002O\u3002>(this.OoO._oOo.);
				return this.OoO._oOo.;
			}

			// Token: 0x06005BA8 RID: 23464 RVA: 0x0027076D File Offset: 0x0026E96D
			public o\u3002_\u3002\u3000\u3002\u3000\u3000 <<EMPTY_NAME>>()
			{
				this.OoO._oOo. = Foxtable.My.c.b.oo0o__o00O._.<o\u3002_\u3002\u3000\u3002\u3000\u3000>(this.OoO._oOo.);
				return this.OoO._oOo.;
			}

			// Token: 0x06005BA9 RID: 23465 RVA: 0x00270786 File Offset: 0x0026E986
			public o\u3002\u3000\u3002\u3002\u30020_\u3002 <<EMPTY_NAME>>()
			{
				this.OoO._oOo. = Foxtable.My.c.b.oo0o__o00O._.<o\u3002\u3000\u3002\u3002\u30020_\u3002>(this.OoO._oOo.);
				return this.OoO._oOo.;
			}

			// Token: 0x06005BAA RID: 23466 RVA: 0x0027079F File Offset: 0x0026E99F
			public ev <<EMPTY_NAME>>()
			{
				this.o0o._0o_O0. = Foxtable.My.c.b.oo0o__o00O._.<ev>(this.o0o._0o_O0.);
				return this.o0o._0o_O0.;
			}

			// Token: 0x06005BAB RID: 23467 RVA: 0x002707B8 File Offset: 0x0026E9B8
			public di <<EMPTY_NAME>>()
			{
				this.o0o._0o_O0. = Foxtable.My.c.b.oo0o__o00O._.<di>(this.o0o._0o_O0.);
				return this.o0o._0o_O0.;
			}

			// Token: 0x06005BAC RID: 23468 RVA: 0x002707D1 File Offset: 0x0026E9D1
			public o\u3002\u3002\u3002\u3002\u3000 <<EMPTY_NAME>>()
			{
				this.o0o._0o_O0. = Foxtable.My.c.b.oo0o__o00O._.<o\u3002\u3002\u3002\u3002\u3000>(this.o0o._0o_O0.);
				return this.o0o._0o_O0.;
			}

			// Token: 0x06005BAD RID: 23469 RVA: 0x002707EA File Offset: 0x0026E9EA
			public ji <<EMPTY_NAME>>()
			{
				this.o0o._0o_O0. = Foxtable.My.c.b.oo0o__o00O._.<ji>(this.o0o._0o_O0.);
				return this.o0o._0o_O0.;
			}

			// Token: 0x06005BAE RID: 23470 RVA: 0x00270803 File Offset: 0x0026EA03
			public o\u3000\u3000\u3000\u3000\u3002\u3000\u3000 <<EMPTY_NAME>>()
			{
				this.o0o._0o_O0. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000\u3000\u3000\u3000\u3002\u3000\u3000>(this.o0o._0o_O0.);
				return this.o0o._0o_O0.;
			}

			// Token: 0x06005BAF RID: 23471 RVA: 0x0027081C File Offset: 0x0026EA1C
			public O\u3000\u3000 <<EMPTY_NAME>>()
			{
				this.o0o._0o_O0. = Foxtable.My.c.b.oo0o__o00O._.<O\u3000\u3000>(this.o0o._0o_O0.);
				return this.o0o._0o_O0.;
			}

			// Token: 0x06005BB0 RID: 23472 RVA: 0x00270835 File Offset: 0x0026EA35
			public o\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3002\u3002 <<EMPTY_NAME>>()
			{
				this.o0o._0o_O0. = Foxtable.My.c.b.oo0o__o00O._.<o\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3002\u3002>(this.o0o._0o_O0.);
				return this.o0o._0o_O0.;
			}

			// Token: 0x06005BB1 RID: 23473 RVA: 0x0027084E File Offset: 0x0026EA4E
			public o\u3002\u3002\u3000\u3000\u3002\u3000\u3002\u3000\u3002 <<EMPTY_NAME>>()
			{
				this.o0o._0o_O0. = Foxtable.My.c.b.oo0o__o00O._.<o\u3002\u3002\u3000\u3000\u3002\u3000\u3002\u3000\u3002>(this.o0o._0o_O0.);
				return this.o0o._0o_O0.;
			}

			// Token: 0x06005BB2 RID: 23474 RVA: 0x00270867 File Offset: 0x0026EA67
			public o\u3000\u3002\u3000 <<EMPTY_NAME>>()
			{
				this.o0o._0o_O0. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000\u3002\u3000>(this.o0o._0o_O0.);
				return this.o0o._0o_O0.;
			}

			// Token: 0x06005BB3 RID: 23475 RVA: 0x00270880 File Offset: 0x0026EA80
			public O\u3002\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3002\u3002 <<EMPTY_NAME>>()
			{
				this.o0o._0o_O0. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3002\u3002>(this.o0o._0o_O0.);
				return this.o0o._0o_O0.;
			}

			// Token: 0x06005BB4 RID: 23476 RVA: 0x00270899 File Offset: 0x0026EA99
			public O\u3002\u3000\u3000\u3000\u3000\u3002\u3000\u3000\u3002 <<EMPTY_NAME>>()
			{
				this.O0_.0. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002\u3000\u3000\u3000\u3000\u3002\u3000\u3000\u3002>(this.O0_.0.);
				return this.O0_.0.;
			}

			// Token: 0x06005BB5 RID: 23477 RVA: 0x002708B2 File Offset: 0x0026EAB2
			public o\u3000\u3000\u3000\u3000\u3000\u3000O <<EMPTY_NAME>>()
			{
				this.O0_.0. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000\u3000\u3000\u3000\u3000\u3000O>(this.O0_.0.);
				return this.O0_.0.;
			}

			// Token: 0x06005BB6 RID: 23478 RVA: 0x002708CB File Offset: 0x0026EACB
			public O\u3002\u3000\u3000\u3002\u3000\u3002 <<EMPTY_NAME>>()
			{
				this.O0_.0. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002\u3000\u3000\u3002\u3000\u3002>(this.O0_.0.);
				return this.O0_.0.;
			}

			// Token: 0x06005BB7 RID: 23479 RVA: 0x002708E4 File Offset: 0x0026EAE4
			public o\u3002\u3002 <<EMPTY_NAME>>()
			{
				this.O0_.0. = Foxtable.My.c.b.oo0o__o00O._.<o\u3002\u3002>(this.O0_.0.);
				return this.O0_.0.;
			}

			// Token: 0x06005BB8 RID: 23480 RVA: 0x002708FD File Offset: 0x0026EAFD
			public o\u3002\u3000\u3000O\u3002 <<EMPTY_NAME>>()
			{
				this.O0_.0. = Foxtable.My.c.b.oo0o__o00O._.<o\u3002\u3000\u3000O\u3002>(this.O0_.0.);
				return this.O0_.0.;
			}

			// Token: 0x06005BB9 RID: 23481 RVA: 0x00270916 File Offset: 0x0026EB16
			public O\u3002\u3002\u3002\u3002\u3000\u3002\u3000_\u3002\u3002 <<EMPTY_NAME>>()
			{
				this.O0_.0. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002\u3002\u3002\u3002\u3000\u3002\u3000_\u3002\u3002>(this.O0_.0.);
				return this.O0_.0.;
			}

			// Token: 0x06005BBA RID: 23482 RVA: 0x0027092F File Offset: 0x0026EB2F
			public o\u3002\u3002\u3000\u3000\u3000\u3002\u3000_\u3002\u3002 <<EMPTY_NAME>>()
			{
				this.O0_.0. = Foxtable.My.c.b.oo0o__o00O._.<o\u3002\u3002\u3000\u3000\u3000\u3002\u3000_\u3002\u3002>(this.O0_.0.);
				return this.O0_.0.;
			}

			// Token: 0x06005BBB RID: 23483 RVA: 0x00270948 File Offset: 0x0026EB48
			public o\u3000\u3000\u3000\u3000\u3000\u3000\u3000\u3002\u3000\u3002\u3002 <<EMPTY_NAME>>()
			{
				this.O0_.0. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000\u3000\u3000\u3000\u3000\u3000\u3000\u3002\u3000\u3002\u3002>(this.O0_.0.);
				return this.O0_.0.;
			}

			// Token: 0x06005BBC RID: 23484 RVA: 0x00270961 File Offset: 0x0026EB61
			public O\u3002O\u3002_\u3002\u3000\u30020 <<EMPTY_NAME>>()
			{
				this.O0_.0. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002O\u3002_\u3002\u3000\u30020>(this.O0_.0.);
				return this.O0_.0.;
			}

			// Token: 0x06005BBD RID: 23485 RVA: 0x0027097A File Offset: 0x0026EB7A
			public o\u3000\u3002\u3002\u3002\u3000\u3000\u3002\u3002\u3002\u3002 <<EMPTY_NAME>>()
			{
				this.O0_.0. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000\u3002\u3002\u3002\u3000\u3000\u3002\u3002\u3002\u3002>(this.O0_.0.);
				return this.O0_.0.;
			}

			// Token: 0x06005BBE RID: 23486 RVA: 0x00270993 File Offset: 0x0026EB93
			public O\u3002\u3000\u3002\u3000\u3000\u3000\u3002\u3000\u3000O\u3000 <<EMPTY_NAME>>()
			{
				this.o_O.O_0oO0Oo_O. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002\u3000\u3002\u3000\u3000\u3000\u3002\u3000\u3000O\u3000>(this.o_O.O_0oO0Oo_O.);
				return this.o_O.O_0oO0Oo_O.;
			}

			// Token: 0x06005BBF RID: 23487 RVA: 0x002709AC File Offset: 0x0026EBAC
			public O\u3002\u3000\u3002\u3000\u3000\u3000\u3002\u3000\u3002\u3002\u3002 <<EMPTY_NAME>>()
			{
				this.o_O.O_0oO0Oo_O. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002\u3000\u3002\u3000\u3000\u3000\u3002\u3000\u3002\u3002\u3002>(this.o_O.O_0oO0Oo_O.);
				return this.o_O.O_0oO0Oo_O.;
			}

			// Token: 0x06005BC0 RID: 23488 RVA: 0x002709C5 File Offset: 0x0026EBC5
			public O\u3002\u3002O\u3002\u3000\u3000\u3002 <<EMPTY_NAME>>()
			{
				this.o_O.O_0oO0Oo_O. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002\u3002O\u3002\u3000\u3000\u3002>(this.o_O.O_0oO0Oo_O.);
				return this.o_O.O_0oO0Oo_O.;
			}

			// Token: 0x06005BC1 RID: 23489 RVA: 0x002709DE File Offset: 0x0026EBDE
			public o\u3002\u3000\u3000\u3000_\u3000\u3002 <<EMPTY_NAME>>()
			{
				this.o_O.O_0oO0Oo_O. = Foxtable.My.c.b.oo0o__o00O._.<o\u3002\u3000\u3000\u3000_\u3000\u3002>(this.o_O.O_0oO0Oo_O.);
				return this.o_O.O_0oO0Oo_O.;
			}

			// Token: 0x06005BC2 RID: 23490 RVA: 0x002709F7 File Offset: 0x0026EBF7
			public O\u3000\u3002\u3002\u3000\u3000\u3000\u3002\u3002\u3002\u3002\u3000 <<EMPTY_NAME>>()
			{
				this.o_O.O_0oO0Oo_O. = Foxtable.My.c.b.oo0o__o00O._.<O\u3000\u3002\u3002\u3000\u3000\u3000\u3002\u3002\u3002\u3002\u3000>(this.o_O.O_0oO0Oo_O.);
				return this.o_O.O_0oO0Oo_O.;
			}

			// Token: 0x06005BC3 RID: 23491 RVA: 0x00270A10 File Offset: 0x0026EC10
			public o_\u3000 <<EMPTY_NAME>>()
			{
				this.o_O.O_0oO0Oo_O. = Foxtable.My.c.b.oo0o__o00O._.<o_\u3000>(this.o_O.O_0oO0Oo_O.);
				return this.o_O.O_0oO0Oo_O.;
			}

			// Token: 0x06005BC4 RID: 23492 RVA: 0x00270A29 File Offset: 0x0026EC29
			public o\u3000\u3002\u3002\u3002\u3000O\u3002_\u3002\u3000 <<EMPTY_NAME>>()
			{
				this.o_O.O_0oO0Oo_O. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000\u3002\u3002\u3002\u3000O\u3002_\u3002\u3000>(this.o_O.O_0oO0Oo_O.);
				return this.o_O.O_0oO0Oo_O.;
			}

			// Token: 0x06005BC5 RID: 23493 RVA: 0x00270A42 File Offset: 0x0026EC42
			public o\u3000\u3002\u3000\u3002\u3000\u3002\u3002_\u3000 <<EMPTY_NAME>>()
			{
				this.o_O.O_0oO0Oo_O. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000\u3002\u3000\u3002\u3000\u3002\u3002_\u3000>(this.o_O.O_0oO0Oo_O.);
				return this.o_O.O_0oO0Oo_O.;
			}

			// Token: 0x06005BC6 RID: 23494 RVA: 0x00270A5B File Offset: 0x0026EC5B
			public O\u3000O\u3002 <<EMPTY_NAME>>()
			{
				this.o_O.O_0oO0Oo_O. = Foxtable.My.c.b.oo0o__o00O._.<O\u3000O\u3002>(this.o_O.O_0oO0Oo_O.);
				return this.o_O.O_0oO0Oo_O.;
			}

			// Token: 0x06005BC7 RID: 23495 RVA: 0x00270A74 File Offset: 0x0026EC74
			public o\u3002\u3002\u3002\u3000\u3002\u3000 <<EMPTY_NAME>>()
			{
				this.o_O.O_0oO0Oo_O. = Foxtable.My.c.b.oo0o__o00O._.<o\u3002\u3002\u3002\u3000\u3002\u3000>(this.o_O.O_0oO0Oo_O.);
				return this.o_O.O_0oO0Oo_O.;
			}

			// Token: 0x06005BC8 RID: 23496 RVA: 0x00270A8D File Offset: 0x0026EC8D
			public o\u3000\u3000\u3002\u3002\u3000\u3000_\u3000O\u3000 <<EMPTY_NAME>>()
			{
				this.O_Oo.o. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000\u3000\u3002\u3002\u3000\u3000_\u3000O\u3000>(this.O_Oo.o.);
				return this.O_Oo.o.;
			}

			// Token: 0x06005BC9 RID: 23497 RVA: 0x00270AA6 File Offset: 0x0026ECA6
			public O\u3002\u3002\u3000\u3000o\u3000\u3002\u3000\u3002\u3000 <<EMPTY_NAME>>()
			{
				this.O_Oo.o. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002\u3002\u3000\u3000o\u3000\u3002\u3000\u3002\u3000>(this.O_Oo.o.);
				return this.O_Oo.o.;
			}

			// Token: 0x06005BCA RID: 23498 RVA: 0x00270ABF File Offset: 0x0026ECBF
			public o\u3000\u3002\u3002\u3000\u3002\u3000\u3002\u3000\u3000\u3000 <<EMPTY_NAME>>()
			{
				this.O_Oo.o. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000\u3002\u3002\u3000\u3002\u3000\u3002\u3000\u3000\u3000>(this.O_Oo.o.);
				return this.O_Oo.o.;
			}

			// Token: 0x06005BCB RID: 23499 RVA: 0x00270AD8 File Offset: 0x0026ECD8
			public o\u3000\u3002\u30020\u3002O\u3000\u3000\u3002\u3000\u3000O <<EMPTY_NAME>>()
			{
				this.O_Oo.o. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000\u3002\u30020\u3002O\u3000\u3000\u3002\u3000\u3000O>(this.O_Oo.o.);
				return this.O_Oo.o.;
			}

			// Token: 0x06005BCC RID: 23500 RVA: 0x00270AF1 File Offset: 0x0026ECF1
			public oO\u3002\u3000\u3002\u3002\u3002\u3000\u3002\u3000 <<EMPTY_NAME>>()
			{
				this.O_Oo.o. = Foxtable.My.c.b.oo0o__o00O._.<oO\u3002\u3000\u3002\u3002\u3002\u3000\u3002\u3000>(this.O_Oo.o.);
				return this.O_Oo.o.;
			}

			// Token: 0x06005BCD RID: 23501 RVA: 0x00270B0A File Offset: 0x0026ED0A
			public o\u3002\u3002\u3000\u3002\u3000\u3002\u3000\u3000\u3000 <<EMPTY_NAME>>()
			{
				this.O_Oo.o. = Foxtable.My.c.b.oo0o__o00O._.<o\u3002\u3002\u3000\u3002\u3000\u3002\u3000\u3000\u3000>(this.O_Oo.o.);
				return this.O_Oo.o.;
			}

			// Token: 0x06005BCE RID: 23502 RVA: 0x00270B23 File Offset: 0x0026ED23
			public O\u3002\u3000\u3000\u3002\u3000 <<EMPTY_NAME>>()
			{
				this.O_Oo.o. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002\u3000\u3000\u3002\u3000>(this.O_Oo.o.);
				return this.O_Oo.o.;
			}

			// Token: 0x06005BCF RID: 23503 RVA: 0x00270B3C File Offset: 0x0026ED3C
			public O\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3002\u3000 <<EMPTY_NAME>>()
			{
				this.O_Oo.o. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3002\u3000>(this.O_Oo.o.);
				return this.O_Oo.o.;
			}

			// Token: 0x06005BD0 RID: 23504 RVA: 0x00270B55 File Offset: 0x0026ED55
			public o\u3002\u30020\u3002\u3000\u3000\u3000 <<EMPTY_NAME>>()
			{
				this.O_Oo.o. = Foxtable.My.c.b.oo0o__o00O._.<o\u3002\u30020\u3002\u3000\u3000\u3000>(this.O_Oo.o.);
				return this.O_Oo.o.;
			}

			// Token: 0x06005BD1 RID: 23505 RVA: 0x00270B6E File Offset: 0x0026ED6E
			public gg <<EMPTY_NAME>>()
			{
				this.O_Oo.o. = Foxtable.My.c.b.oo0o__o00O._.<gg>(this.O_Oo.o.);
				return this.O_Oo.o.;
			}

			// Token: 0x06005BD2 RID: 23506 RVA: 0x00270B87 File Offset: 0x0026ED87
			public O\u30020\u3002\u3000\u3002\u3000 <<EMPTY_NAME>>()
			{
				this.o.__0o_O. = Foxtable.My.c.b.oo0o__o00O._.<O\u30020\u3002\u3000\u3002\u3000>(this.o.__0o_O.);
				return this.o.__0o_O.;
			}

			// Token: 0x06005BD3 RID: 23507 RVA: 0x00270BA0 File Offset: 0x0026EDA0
			public o\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3002 <<EMPTY_NAME>>()
			{
				this.o.__0o_O. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3002>(this.o.__0o_O.);
				return this.o.__0o_O.;
			}

			// Token: 0x06005BD4 RID: 23508 RVA: 0x00270BB9 File Offset: 0x0026EDB9
			public O0\u3000\u3002\u3002\u3000\u3002\u3000 <<EMPTY_NAME>>()
			{
				this.o.__0o_O. = Foxtable.My.c.b.oo0o__o00O._.<O0\u3000\u3002\u3002\u3000\u3002\u3000>(this.o.__0o_O.);
				return this.o.__0o_O.;
			}

			// Token: 0x06005BD5 RID: 23509 RVA: 0x00270BD2 File Offset: 0x0026EDD2
			public void <<EMPTY_NAME>>(o_O_O00O0O_o A_0)
			{
				if (A_0 != this.o0_o.Oo0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o_O_O00O0O_o>(ref this.o0_o.Oo0.);
				}
			}

			// Token: 0x06005BD6 RID: 23510 RVA: 0x00270BF7 File Offset: 0x0026EDF7
			public void <<EMPTY_NAME>>(OO0O00o__00 A_0)
			{
				if (A_0 != this.o0_o.Oo0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<OO0O00o__00>(ref this.o0_o.Oo0.);
				}
			}

			// Token: 0x06005BD7 RID: 23511 RVA: 0x00270C1C File Offset: 0x0026EE1C
			public void <<EMPTY_NAME>>(o__ A_0)
			{
				if (A_0 != this.o0_o.Oo0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o__>(ref this.o0_o.Oo0.);
				}
			}

			// Token: 0x06005BD8 RID: 23512 RVA: 0x00270C41 File Offset: 0x0026EE41
			public void <<EMPTY_NAME>>(oo0_ A_0)
			{
				if (A_0 != this.o0_o.Oo0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<oo0_>(ref this.o0_o.Oo0.);
				}
			}

			// Token: 0x06005BD9 RID: 23513 RVA: 0x00270C66 File Offset: 0x0026EE66
			public void <<EMPTY_NAME>>(g1 A_0)
			{
				if (A_0 != this.o0_o.Oo0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<g1>(ref this.o0_o.Oo0.);
				}
			}

			// Token: 0x06005BDA RID: 23514 RVA: 0x00270C8B File Offset: 0x0026EE8B
			public void <<EMPTY_NAME>>(o\u3000\u3000\u3000\u3002\u3002\u3000\u3002\u3002_0 A_0)
			{
				if (A_0 != this.o0_o.Oo0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3000\u3000\u3000\u3002\u3002\u3000\u3002\u3002_0>(ref this.o0_o.Oo0.);
				}
			}

			// Token: 0x06005BDB RID: 23515 RVA: 0x00270CB0 File Offset: 0x0026EEB0
			public void <<EMPTY_NAME>>(O\u3000\u3002\u3000\u3000\u3002\u3002\u3000\u3002\u3002\u3002 A_0)
			{
				if (A_0 != this.O0Oo.o0OOO.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<O\u3000\u3002\u3000\u3000\u3002\u3002\u3000\u3002\u3002\u3002>(ref this.O0Oo.o0OOO.);
				}
			}

			// Token: 0x06005BDC RID: 23516 RVA: 0x00270CD5 File Offset: 0x0026EED5
			public void <<EMPTY_NAME>>(o\u3002\u3000 A_0)
			{
				if (A_0 != this.O0Oo.o0OOO.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3002\u3000>(ref this.O0Oo.o0OOO.);
				}
			}

			// Token: 0x06005BDD RID: 23517 RVA: 0x00270CFA File Offset: 0x0026EEFA
			public void <<EMPTY_NAME>>(OO_\u3002_\u3002\u3000\u3000\u3002\u3002\u3002 A_0)
			{
				if (A_0 != this.O0Oo.o0OOO.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<OO_\u3002_\u3002\u3000\u3000\u3002\u3002\u3002>(ref this.O0Oo.o0OOO.);
				}
			}

			// Token: 0x06005BDE RID: 23518 RVA: 0x00270D1F File Offset: 0x0026EF1F
			public void <<EMPTY_NAME>>(OO\u3000\u30020\u30000\u3002O\u3000\u3002\u3000 A_0)
			{
				if (A_0 != this.O0Oo.o0OOO.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<OO\u3000\u30020\u30000\u3002O\u3000\u3002\u3000>(ref this.O0Oo.o0OOO.);
				}
			}

			// Token: 0x06005BDF RID: 23519 RVA: 0x00270D44 File Offset: 0x0026EF44
			public void <<EMPTY_NAME>>(o\u3002\u3000\u3000 A_0)
			{
				if (A_0 != this.O0Oo.o0OOO.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3002\u3000\u3000>(ref this.O0Oo.o0OOO.);
				}
			}

			// Token: 0x06005BE0 RID: 23520 RVA: 0x00270D69 File Offset: 0x0026EF69
			public void <<EMPTY_NAME>>(o\u3000_\u3000\u3000o A_0)
			{
				if (A_0 != this.O0Oo.o0OOO.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3000_\u3000\u3000o>(ref this.O0Oo.o0OOO.);
				}
			}

			// Token: 0x06005BE1 RID: 23521 RVA: 0x00270D8E File Offset: 0x0026EF8E
			public void <<EMPTY_NAME>>(o\u3000\u3002\u3002\u3000\u3000\u3000 A_0)
			{
				if (A_0 != this.O0Oo.o0OOO.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3000\u3002\u3002\u3000\u3000\u3000>(ref this.O0Oo.o0OOO.);
				}
			}

			// Token: 0x06005BE2 RID: 23522 RVA: 0x00270DB3 File Offset: 0x0026EFB3
			public void <<EMPTY_NAME>>(O\u3002\u3000\u3002\u3000\u3000\u3000\u3000 A_0)
			{
				if (A_0 != this.O0Oo.o0OOO.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<O\u3002\u3000\u3002\u3000\u3000\u3000\u3000>(ref this.O0Oo.o0OOO.);
				}
			}

			// Token: 0x06005BE3 RID: 23523 RVA: 0x00270DD8 File Offset: 0x0026EFD8
			public void <<EMPTY_NAME>>(O\u30020\u3000 A_0)
			{
				if (A_0 != this.O0Oo.o0OOO.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<O\u30020\u3000>(ref this.O0Oo.o0OOO.);
				}
			}

			// Token: 0x06005BE4 RID: 23524 RVA: 0x00270DFD File Offset: 0x0026EFFD
			public void <<EMPTY_NAME>>(o\u3002\u3000\u3000\u3000\u3000\u3000\u3002\u3000\u3002o A_0)
			{
				if (A_0 != this.O0Oo.o0OOO.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3002\u3000\u3000\u3000\u3000\u3000\u3002\u3000\u3002o>(ref this.O0Oo.o0OOO.);
				}
			}

			// Token: 0x06005BE5 RID: 23525 RVA: 0x00270E22 File Offset: 0x0026F022
			public void <<EMPTY_NAME>>(O\u3002\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3000o A_0)
			{
				if (A_0 != this.O_o__O.o0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<O\u3002\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3000o>(ref this.O_o__O.o0.);
				}
			}

			// Token: 0x06005BE6 RID: 23526 RVA: 0x00270E47 File Offset: 0x0026F047
			public void <<EMPTY_NAME>>(o\u3000\u3000 A_0)
			{
				if (A_0 != this.O_o__O.o0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3000\u3000>(ref this.O_o__O.o0.);
				}
			}

			// Token: 0x06005BE7 RID: 23527 RVA: 0x00270E6C File Offset: 0x0026F06C
			public void <<EMPTY_NAME>>(O\u3000\u3002\u3002 A_0)
			{
				if (A_0 != this.O_o__O.o0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<O\u3000\u3002\u3002>(ref this.O_o__O.o0.);
				}
			}

			// Token: 0x06005BE8 RID: 23528 RVA: 0x00270E91 File Offset: 0x0026F091
			public void <<EMPTY_NAME>>(o\u3000\u3000\u3000\u3002O A_0)
			{
				if (A_0 != this.O_o__O.o0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3000\u3000\u3000\u3002O>(ref this.O_o__O.o0.);
				}
			}

			// Token: 0x06005BE9 RID: 23529 RVA: 0x00270EB6 File Offset: 0x0026F0B6
			public void <<EMPTY_NAME>>(OO\u3002\u3000\u3000 A_0)
			{
				if (A_0 != this.O_o__O.o0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<OO\u3002\u3000\u3000>(ref this.O_o__O.o0.);
				}
			}

			// Token: 0x06005BEA RID: 23530 RVA: 0x00270EDB File Offset: 0x0026F0DB
			public void <<EMPTY_NAME>>(O\u3000\u3002\u3002\u3000\u3002\u3002 A_0)
			{
				if (A_0 != this.O_o__O.o0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<O\u3000\u3002\u3002\u3000\u3002\u3002>(ref this.O_o__O.o0.);
				}
			}

			// Token: 0x06005BEB RID: 23531 RVA: 0x00270F00 File Offset: 0x0026F100
			public void <<EMPTY_NAME>>(o\u3002\u3002\u3000\u3002\u3000\u3002 A_0)
			{
				if (A_0 != this.O_o__O.o0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3002\u3002\u3000\u3002\u3000\u3002>(ref this.O_o__O.o0.);
				}
			}

			// Token: 0x06005BEC RID: 23532 RVA: 0x00270F25 File Offset: 0x0026F125
			public void <<EMPTY_NAME>>(O\u3002O\u3000\u3000 A_0)
			{
				if (A_0 != this.O_o__O.o0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<O\u3002O\u3000\u3000>(ref this.O_o__O.o0.);
				}
			}

			// Token: 0x06005BED RID: 23533 RVA: 0x00270F4A File Offset: 0x0026F14A
			public void <<EMPTY_NAME>>(O\u3000\u3002\u3000\u3002\u3000\u3002 A_0)
			{
				if (A_0 != this.O_o__O.o0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<O\u3000\u3002\u3000\u3002\u3000\u3002>(ref this.O_o__O.o0.);
				}
			}

			// Token: 0x06005BEE RID: 23534 RVA: 0x00270F6F File Offset: 0x0026F16F
			public void <<EMPTY_NAME>>(o\u3000\u3000\u3000\u3002\u3002\u3002\u3000\u3002\u3002\u3002\u3002\u3000 A_0)
			{
				if (A_0 != this.O_o__O.o0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3000\u3000\u3000\u3002\u3002\u3002\u3000\u3002\u3002\u3002\u3002\u3000>(ref this.O_o__O.o0.);
				}
			}

			// Token: 0x06005BEF RID: 23535 RVA: 0x00270F94 File Offset: 0x0026F194
			public void <<EMPTY_NAME>>(O__\u3002\u3002\u3000\u3000\u3002\u3002 A_0)
			{
				if (A_0 != this.OoO._oOo.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<O__\u3002\u3002\u3000\u3000\u3002\u3002>(ref this.OoO._oOo.);
				}
			}

			// Token: 0x06005BF0 RID: 23536 RVA: 0x00270FB9 File Offset: 0x0026F1B9
			public void <<EMPTY_NAME>>(O\u3002\u3000\u3002\u3000 A_0)
			{
				if (A_0 != this.OoO._oOo.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<O\u3002\u3000\u3002\u3000>(ref this.OoO._oOo.);
				}
			}

			// Token: 0x06005BF1 RID: 23537 RVA: 0x00270FDE File Offset: 0x0026F1DE
			public void <<EMPTY_NAME>>(O\u3002\u3000\u3002\u3002 A_0)
			{
				if (A_0 != this.OoO._oOo.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<O\u3002\u3000\u3002\u3002>(ref this.OoO._oOo.);
				}
			}

			// Token: 0x06005BF2 RID: 23538 RVA: 0x00271003 File Offset: 0x0026F203
			public void <<EMPTY_NAME>>(o_\u3002\u3000\u3002\u3000\u3002\u3000\u3000\u3002 A_0)
			{
				if (A_0 != this.OoO._oOo.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o_\u3002\u3000\u3002\u3000\u3002\u3000\u3000\u3002>(ref this.OoO._oOo.);
				}
			}

			// Token: 0x06005BF3 RID: 23539 RVA: 0x00271028 File Offset: 0x0026F228
			public void <<EMPTY_NAME>>(O\u3002\u3002\u3002\u3002\u3000\u3000\u3002\u3002 A_0)
			{
				if (A_0 != this.OoO._oOo.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<O\u3002\u3002\u3002\u3002\u3000\u3000\u3002\u3002>(ref this.OoO._oOo.);
				}
			}

			// Token: 0x06005BF4 RID: 23540 RVA: 0x0027104D File Offset: 0x0026F24D
			public void <<EMPTY_NAME>>(O\u3002\u3000\u3000\u3002\u3002\u3002\u3000\u3000\u3002 A_0)
			{
				if (A_0 != this.OoO._oOo.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<O\u3002\u3000\u3000\u3002\u3002\u3002\u3000\u3000\u3002>(ref this.OoO._oOo.);
				}
			}

			// Token: 0x06005BF5 RID: 23541 RVA: 0x00271072 File Offset: 0x0026F272
			public void <<EMPTY_NAME>>(hy A_0)
			{
				if (A_0 != this.OoO._oOo.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<hy>(ref this.OoO._oOo.);
				}
			}

			// Token: 0x06005BF6 RID: 23542 RVA: 0x00271097 File Offset: 0x0026F297
			public void <<EMPTY_NAME>>(o_\u3000\u3000\u3000\u3002O\u3002 A_0)
			{
				if (A_0 != this.OoO._oOo.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o_\u3000\u3000\u3000\u3002O\u3002>(ref this.OoO._oOo.);
				}
			}

			// Token: 0x06005BF7 RID: 23543 RVA: 0x002710BC File Offset: 0x0026F2BC
			public void <<EMPTY_NAME>>(o\u3002_\u3002\u3000\u3002\u3000\u3000 A_0)
			{
				if (A_0 != this.OoO._oOo.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3002_\u3002\u3000\u3002\u3000\u3000>(ref this.OoO._oOo.);
				}
			}

			// Token: 0x06005BF8 RID: 23544 RVA: 0x002710E1 File Offset: 0x0026F2E1
			public void <<EMPTY_NAME>>(o\u3002\u3000\u3002\u3002\u30020_\u3002 A_0)
			{
				if (A_0 != this.OoO._oOo.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3002\u3000\u3002\u3002\u30020_\u3002>(ref this.OoO._oOo.);
				}
			}

			// Token: 0x06005BF9 RID: 23545 RVA: 0x00271106 File Offset: 0x0026F306
			public void <<EMPTY_NAME>>(ev A_0)
			{
				if (A_0 != this.o0o._0o_O0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<ev>(ref this.o0o._0o_O0.);
				}
			}

			// Token: 0x06005BFA RID: 23546 RVA: 0x0027112B File Offset: 0x0026F32B
			public void <<EMPTY_NAME>>(di A_0)
			{
				if (A_0 != this.o0o._0o_O0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<di>(ref this.o0o._0o_O0.);
				}
			}

			// Token: 0x06005BFB RID: 23547 RVA: 0x00271150 File Offset: 0x0026F350
			public void <<EMPTY_NAME>>(o\u3002\u3002\u3002\u3002\u3000 A_0)
			{
				if (A_0 != this.o0o._0o_O0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3002\u3002\u3002\u3002\u3000>(ref this.o0o._0o_O0.);
				}
			}

			// Token: 0x06005BFC RID: 23548 RVA: 0x00271175 File Offset: 0x0026F375
			public void <<EMPTY_NAME>>(ji A_0)
			{
				if (A_0 != this.o0o._0o_O0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<ji>(ref this.o0o._0o_O0.);
				}
			}

			// Token: 0x06005BFD RID: 23549 RVA: 0x0027119A File Offset: 0x0026F39A
			public void <<EMPTY_NAME>>(o\u3000\u3000\u3000\u3000\u3002\u3000\u3000 A_0)
			{
				if (A_0 != this.o0o._0o_O0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3000\u3000\u3000\u3000\u3002\u3000\u3000>(ref this.o0o._0o_O0.);
				}
			}

			// Token: 0x06005BFE RID: 23550 RVA: 0x002711BF File Offset: 0x0026F3BF
			public void <<EMPTY_NAME>>(O\u3000\u3000 A_0)
			{
				if (A_0 != this.o0o._0o_O0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<O\u3000\u3000>(ref this.o0o._0o_O0.);
				}
			}

			// Token: 0x06005BFF RID: 23551 RVA: 0x002711E4 File Offset: 0x0026F3E4
			public void <<EMPTY_NAME>>(o\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3002\u3002 A_0)
			{
				if (A_0 != this.o0o._0o_O0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3002\u3002>(ref this.o0o._0o_O0.);
				}
			}

			// Token: 0x06005C00 RID: 23552 RVA: 0x00271209 File Offset: 0x0026F409
			public void <<EMPTY_NAME>>(o\u3002\u3002\u3000\u3000\u3002\u3000\u3002\u3000\u3002 A_0)
			{
				if (A_0 != this.o0o._0o_O0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3002\u3002\u3000\u3000\u3002\u3000\u3002\u3000\u3002>(ref this.o0o._0o_O0.);
				}
			}

			// Token: 0x06005C01 RID: 23553 RVA: 0x0027122E File Offset: 0x0026F42E
			public void <<EMPTY_NAME>>(o\u3000\u3002\u3000 A_0)
			{
				if (A_0 != this.o0o._0o_O0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3000\u3002\u3000>(ref this.o0o._0o_O0.);
				}
			}

			// Token: 0x06005C02 RID: 23554 RVA: 0x00271253 File Offset: 0x0026F453
			public void <<EMPTY_NAME>>(O\u3002\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3002\u3002 A_0)
			{
				if (A_0 != this.o0o._0o_O0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<O\u3002\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3002\u3002>(ref this.o0o._0o_O0.);
				}
			}

			// Token: 0x06005C03 RID: 23555 RVA: 0x00271278 File Offset: 0x0026F478
			public void <<EMPTY_NAME>>(O\u3002\u3000\u3000\u3000\u3000\u3002\u3000\u3000\u3002 A_0)
			{
				if (A_0 != this.O0_.0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<O\u3002\u3000\u3000\u3000\u3000\u3002\u3000\u3000\u3002>(ref this.O0_.0.);
				}
			}

			// Token: 0x06005C04 RID: 23556 RVA: 0x0027129D File Offset: 0x0026F49D
			public void <<EMPTY_NAME>>(o\u3000\u3000\u3000\u3000\u3000\u3000O A_0)
			{
				if (A_0 != this.O0_.0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3000\u3000\u3000\u3000\u3000\u3000O>(ref this.O0_.0.);
				}
			}

			// Token: 0x06005C05 RID: 23557 RVA: 0x002712C2 File Offset: 0x0026F4C2
			public void <<EMPTY_NAME>>(O\u3002\u3000\u3000\u3002\u3000\u3002 A_0)
			{
				if (A_0 != this.O0_.0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<O\u3002\u3000\u3000\u3002\u3000\u3002>(ref this.O0_.0.);
				}
			}

			// Token: 0x06005C06 RID: 23558 RVA: 0x002712E7 File Offset: 0x0026F4E7
			public void <<EMPTY_NAME>>(o\u3002\u3002 A_0)
			{
				if (A_0 != this.O0_.0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3002\u3002>(ref this.O0_.0.);
				}
			}

			// Token: 0x06005C07 RID: 23559 RVA: 0x0027130C File Offset: 0x0026F50C
			public void <<EMPTY_NAME>>(o\u3002\u3000\u3000O\u3002 A_0)
			{
				if (A_0 != this.O0_.0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3002\u3000\u3000O\u3002>(ref this.O0_.0.);
				}
			}

			// Token: 0x06005C08 RID: 23560 RVA: 0x00271331 File Offset: 0x0026F531
			public void <<EMPTY_NAME>>(O\u3002\u3002\u3002\u3002\u3000\u3002\u3000_\u3002\u3002 A_0)
			{
				if (A_0 != this.O0_.0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<O\u3002\u3002\u3002\u3002\u3000\u3002\u3000_\u3002\u3002>(ref this.O0_.0.);
				}
			}

			// Token: 0x06005C09 RID: 23561 RVA: 0x00271356 File Offset: 0x0026F556
			public void <<EMPTY_NAME>>(o\u3002\u3002\u3000\u3000\u3000\u3002\u3000_\u3002\u3002 A_0)
			{
				if (A_0 != this.O0_.0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3002\u3002\u3000\u3000\u3000\u3002\u3000_\u3002\u3002>(ref this.O0_.0.);
				}
			}

			// Token: 0x06005C0A RID: 23562 RVA: 0x0027137B File Offset: 0x0026F57B
			public void <<EMPTY_NAME>>(o\u3000\u3000\u3000\u3000\u3000\u3000\u3000\u3002\u3000\u3002\u3002 A_0)
			{
				if (A_0 != this.O0_.0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3000\u3000\u3000\u3000\u3000\u3000\u3000\u3002\u3000\u3002\u3002>(ref this.O0_.0.);
				}
			}

			// Token: 0x06005C0B RID: 23563 RVA: 0x002713A0 File Offset: 0x0026F5A0
			public void <<EMPTY_NAME>>(O\u3002O\u3002_\u3002\u3000\u30020 A_0)
			{
				if (A_0 != this.O0_.0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<O\u3002O\u3002_\u3002\u3000\u30020>(ref this.O0_.0.);
				}
			}

			// Token: 0x06005C0C RID: 23564 RVA: 0x002713C5 File Offset: 0x0026F5C5
			public void <<EMPTY_NAME>>(o\u3000\u3002\u3002\u3002\u3000\u3000\u3002\u3002\u3002\u3002 A_0)
			{
				if (A_0 != this.O0_.0.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3000\u3002\u3002\u3002\u3000\u3000\u3002\u3002\u3002\u3002>(ref this.O0_.0.);
				}
			}

			// Token: 0x06005C0D RID: 23565 RVA: 0x002713EA File Offset: 0x0026F5EA
			public void <<EMPTY_NAME>>(O\u3002\u3000\u3002\u3000\u3000\u3000\u3002\u3000\u3000O\u3000 A_0)
			{
				if (A_0 != this.o_O.O_0oO0Oo_O.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<O\u3002\u3000\u3002\u3000\u3000\u3000\u3002\u3000\u3000O\u3000>(ref this.o_O.O_0oO0Oo_O.);
				}
			}

			// Token: 0x06005C0E RID: 23566 RVA: 0x0027140F File Offset: 0x0026F60F
			public void <<EMPTY_NAME>>(O\u3002\u3000\u3002\u3000\u3000\u3000\u3002\u3000\u3002\u3002\u3002 A_0)
			{
				if (A_0 != this.o_O.O_0oO0Oo_O.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<O\u3002\u3000\u3002\u3000\u3000\u3000\u3002\u3000\u3002\u3002\u3002>(ref this.o_O.O_0oO0Oo_O.);
				}
			}

			// Token: 0x06005C0F RID: 23567 RVA: 0x00271434 File Offset: 0x0026F634
			public void <<EMPTY_NAME>>(O\u3002\u3002O\u3002\u3000\u3000\u3002 A_0)
			{
				if (A_0 != this.o_O.O_0oO0Oo_O.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<O\u3002\u3002O\u3002\u3000\u3000\u3002>(ref this.o_O.O_0oO0Oo_O.);
				}
			}

			// Token: 0x06005C10 RID: 23568 RVA: 0x00271459 File Offset: 0x0026F659
			public void <<EMPTY_NAME>>(o\u3002\u3000\u3000\u3000_\u3000\u3002 A_0)
			{
				if (A_0 != this.o_O.O_0oO0Oo_O.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3002\u3000\u3000\u3000_\u3000\u3002>(ref this.o_O.O_0oO0Oo_O.);
				}
			}

			// Token: 0x06005C11 RID: 23569 RVA: 0x0027147E File Offset: 0x0026F67E
			public void <<EMPTY_NAME>>(O\u3000\u3002\u3002\u3000\u3000\u3000\u3002\u3002\u3002\u3002\u3000 A_0)
			{
				if (A_0 != this.o_O.O_0oO0Oo_O.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<O\u3000\u3002\u3002\u3000\u3000\u3000\u3002\u3002\u3002\u3002\u3000>(ref this.o_O.O_0oO0Oo_O.);
				}
			}

			// Token: 0x06005C12 RID: 23570 RVA: 0x002714A3 File Offset: 0x0026F6A3
			public void <<EMPTY_NAME>>(o_\u3000 A_0)
			{
				if (A_0 != this.o_O.O_0oO0Oo_O.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o_\u3000>(ref this.o_O.O_0oO0Oo_O.);
				}
			}

			// Token: 0x06005C13 RID: 23571 RVA: 0x002714C8 File Offset: 0x0026F6C8
			public void <<EMPTY_NAME>>(o\u3000\u3002\u3002\u3002\u3000O\u3002_\u3002\u3000 A_0)
			{
				if (A_0 != this.o_O.O_0oO0Oo_O.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3000\u3002\u3002\u3002\u3000O\u3002_\u3002\u3000>(ref this.o_O.O_0oO0Oo_O.);
				}
			}

			// Token: 0x06005C14 RID: 23572 RVA: 0x002714ED File Offset: 0x0026F6ED
			public void <<EMPTY_NAME>>(o\u3000\u3002\u3000\u3002\u3000\u3002\u3002_\u3000 A_0)
			{
				if (A_0 != this.o_O.O_0oO0Oo_O.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3000\u3002\u3000\u3002\u3000\u3002\u3002_\u3000>(ref this.o_O.O_0oO0Oo_O.);
				}
			}

			// Token: 0x06005C15 RID: 23573 RVA: 0x00271512 File Offset: 0x0026F712
			public void <<EMPTY_NAME>>(O\u3000O\u3002 A_0)
			{
				if (A_0 != this.o_O.O_0oO0Oo_O.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<O\u3000O\u3002>(ref this.o_O.O_0oO0Oo_O.);
				}
			}

			// Token: 0x06005C16 RID: 23574 RVA: 0x00271537 File Offset: 0x0026F737
			public void <<EMPTY_NAME>>(o\u3002\u3002\u3002\u3000\u3002\u3000 A_0)
			{
				if (A_0 != this.o_O.O_0oO0Oo_O.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3002\u3002\u3002\u3000\u3002\u3000>(ref this.o_O.O_0oO0Oo_O.);
				}
			}

			// Token: 0x06005C17 RID: 23575 RVA: 0x0027155C File Offset: 0x0026F75C
			public void <<EMPTY_NAME>>(o\u3000\u3000\u3002\u3002\u3000\u3000_\u3000O\u3000 A_0)
			{
				if (A_0 != this.O_Oo.o.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3000\u3000\u3002\u3002\u3000\u3000_\u3000O\u3000>(ref this.O_Oo.o.);
				}
			}

			// Token: 0x06005C18 RID: 23576 RVA: 0x00271581 File Offset: 0x0026F781
			public void <<EMPTY_NAME>>(O\u3002\u3002\u3000\u3000o\u3000\u3002\u3000\u3002\u3000 A_0)
			{
				if (A_0 != this.O_Oo.o.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<O\u3002\u3002\u3000\u3000o\u3000\u3002\u3000\u3002\u3000>(ref this.O_Oo.o.);
				}
			}

			// Token: 0x06005C19 RID: 23577 RVA: 0x002715A6 File Offset: 0x0026F7A6
			public void <<EMPTY_NAME>>(o\u3000\u3002\u3002\u3000\u3002\u3000\u3002\u3000\u3000\u3000 A_0)
			{
				if (A_0 != this.O_Oo.o.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3000\u3002\u3002\u3000\u3002\u3000\u3002\u3000\u3000\u3000>(ref this.O_Oo.o.);
				}
			}

			// Token: 0x06005C1A RID: 23578 RVA: 0x002715CB File Offset: 0x0026F7CB
			public void <<EMPTY_NAME>>(o\u3000\u3002\u30020\u3002O\u3000\u3000\u3002\u3000\u3000O A_0)
			{
				if (A_0 != this.O_Oo.o.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3000\u3002\u30020\u3002O\u3000\u3000\u3002\u3000\u3000O>(ref this.O_Oo.o.);
				}
			}

			// Token: 0x06005C1B RID: 23579 RVA: 0x002715F0 File Offset: 0x0026F7F0
			public void <<EMPTY_NAME>>(oO\u3002\u3000\u3002\u3002\u3002\u3000\u3002\u3000 A_0)
			{
				if (A_0 != this.O_Oo.o.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<oO\u3002\u3000\u3002\u3002\u3002\u3000\u3002\u3000>(ref this.O_Oo.o.);
				}
			}

			// Token: 0x06005C1C RID: 23580 RVA: 0x00271615 File Offset: 0x0026F815
			public void <<EMPTY_NAME>>(o\u3002\u3002\u3000\u3002\u3000\u3002\u3000\u3000\u3000 A_0)
			{
				if (A_0 != this.O_Oo.o.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3002\u3002\u3000\u3002\u3000\u3002\u3000\u3000\u3000>(ref this.O_Oo.o.);
				}
			}

			// Token: 0x06005C1D RID: 23581 RVA: 0x0027163A File Offset: 0x0026F83A
			public void <<EMPTY_NAME>>(O\u3002\u3000\u3000\u3002\u3000 A_0)
			{
				if (A_0 != this.O_Oo.o.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<O\u3002\u3000\u3000\u3002\u3000>(ref this.O_Oo.o.);
				}
			}

			// Token: 0x06005C1E RID: 23582 RVA: 0x0027165F File Offset: 0x0026F85F
			public void <<EMPTY_NAME>>(O\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3002\u3000 A_0)
			{
				if (A_0 != this.O_Oo.o.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<O\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3002\u3000>(ref this.O_Oo.o.);
				}
			}

			// Token: 0x06005C1F RID: 23583 RVA: 0x00271684 File Offset: 0x0026F884
			public void <<EMPTY_NAME>>(o\u3002\u30020\u3002\u3000\u3000\u3000 A_0)
			{
				if (A_0 != this.O_Oo.o.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3002\u30020\u3002\u3000\u3000\u3000>(ref this.O_Oo.o.);
				}
			}

			// Token: 0x06005C20 RID: 23584 RVA: 0x002716A9 File Offset: 0x0026F8A9
			public void <<EMPTY_NAME>>(gg A_0)
			{
				if (A_0 != this.O_Oo.o.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<gg>(ref this.O_Oo.o.);
				}
			}

			// Token: 0x06005C21 RID: 23585 RVA: 0x002716CE File Offset: 0x0026F8CE
			public void <<EMPTY_NAME>>(O\u30020\u3002\u3000\u3002\u3000 A_0)
			{
				if (A_0 != this.o.__0o_O.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<O\u30020\u3002\u3000\u3002\u3000>(ref this.o.__0o_O.);
				}
			}

			// Token: 0x06005C22 RID: 23586 RVA: 0x002716F3 File Offset: 0x0026F8F3
			public void <<EMPTY_NAME>>(o\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3002 A_0)
			{
				if (A_0 != this.o.__0o_O.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3002>(ref this.o.__0o_O.);
				}
			}

			// Token: 0x06005C23 RID: 23587 RVA: 0x00271718 File Offset: 0x0026F918
			public void <<EMPTY_NAME>>(O0\u3000\u3002\u3002\u3000\u3002\u3000 A_0)
			{
				if (A_0 != this.o.__0o_O.)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<O0\u3000\u3002\u3002\u3000\u3002\u3000>(ref this.o.__0o_O.);
				}
			}

			// Token: 0x04002367 RID: 9063
			[ThreadStatic]
			private static Hashtable <<EMPTY_NAME>>;

			// Token: 0x04002368 RID: 9064
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o_O_O00O0O_o <<EMPTY_NAME>>;

			// Token: 0x04002369 RID: 9065
			[EditorBrowsable(EditorBrowsableState.Never)]
			public OO0O00o__00 <<EMPTY_NAME>>;

			// Token: 0x0400236A RID: 9066
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o__ <<EMPTY_NAME>>;

			// Token: 0x0400236B RID: 9067
			[EditorBrowsable(EditorBrowsableState.Never)]
			public oo0_ <<EMPTY_NAME>>;

			// Token: 0x0400236C RID: 9068
			[EditorBrowsable(EditorBrowsableState.Never)]
			public g1 <<EMPTY_NAME>>;

			// Token: 0x0400236D RID: 9069
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000\u3000\u3000\u3002\u3002\u3000\u3002\u3002_0 <<EMPTY_NAME>>;

			// Token: 0x0400236E RID: 9070
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3000\u3002\u3000\u3000\u3002\u3002\u3000\u3002\u3002\u3002 <<EMPTY_NAME>>;

			// Token: 0x0400236F RID: 9071
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002\u3000 <<EMPTY_NAME>>;

			// Token: 0x04002370 RID: 9072
			[EditorBrowsable(EditorBrowsableState.Never)]
			public OO_\u3002_\u3002\u3000\u3000\u3002\u3002\u3002 <<EMPTY_NAME>>;

			// Token: 0x04002371 RID: 9073
			[EditorBrowsable(EditorBrowsableState.Never)]
			public OO\u3000\u30020\u30000\u3002O\u3000\u3002\u3000 <<EMPTY_NAME>>;

			// Token: 0x04002372 RID: 9074
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002\u3000\u3000 <<EMPTY_NAME>>;

			// Token: 0x04002373 RID: 9075
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000_\u3000\u3000o <<EMPTY_NAME>>;

			// Token: 0x04002374 RID: 9076
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000\u3002\u3002\u3000\u3000\u3000 <<EMPTY_NAME>>;

			// Token: 0x04002375 RID: 9077
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002\u3000\u3002\u3000\u3000\u3000\u3000 <<EMPTY_NAME>>;

			// Token: 0x04002376 RID: 9078
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u30020\u3000 <<EMPTY_NAME>>;

			// Token: 0x04002377 RID: 9079
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002\u3000\u3000\u3000\u3000\u3000\u3002\u3000\u3002o <<EMPTY_NAME>>;

			// Token: 0x04002378 RID: 9080
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3000o <<EMPTY_NAME>>;

			// Token: 0x04002379 RID: 9081
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000\u3000 <<EMPTY_NAME>>;

			// Token: 0x0400237A RID: 9082
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3000\u3002\u3002 <<EMPTY_NAME>>;

			// Token: 0x0400237B RID: 9083
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000\u3000\u3000\u3002O <<EMPTY_NAME>>;

			// Token: 0x0400237C RID: 9084
			[EditorBrowsable(EditorBrowsableState.Never)]
			public OO\u3002\u3000\u3000 <<EMPTY_NAME>>;

			// Token: 0x0400237D RID: 9085
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3000\u3002\u3002\u3000\u3002\u3002 <<EMPTY_NAME>>;

			// Token: 0x0400237E RID: 9086
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002\u3002\u3000\u3002\u3000\u3002 <<EMPTY_NAME>>;

			// Token: 0x0400237F RID: 9087
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002O\u3000\u3000 <<EMPTY_NAME>>;

			// Token: 0x04002380 RID: 9088
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3000\u3002\u3000\u3002\u3000\u3002 <<EMPTY_NAME>>;

			// Token: 0x04002381 RID: 9089
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000\u3000\u3000\u3002\u3002\u3002\u3000\u3002\u3002\u3002\u3002\u3000 <<EMPTY_NAME>>;

			// Token: 0x04002382 RID: 9090
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O__\u3002\u3002\u3000\u3000\u3002\u3002 <<EMPTY_NAME>>;

			// Token: 0x04002383 RID: 9091
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002\u3000\u3002\u3000 <<EMPTY_NAME>>;

			// Token: 0x04002384 RID: 9092
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002\u3000\u3002\u3002 <<EMPTY_NAME>>;

			// Token: 0x04002385 RID: 9093
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o_\u3002\u3000\u3002\u3000\u3002\u3000\u3000\u3002 <<EMPTY_NAME>>;

			// Token: 0x04002386 RID: 9094
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002\u3002\u3002\u3002\u3000\u3000\u3002\u3002 <<EMPTY_NAME>>;

			// Token: 0x04002387 RID: 9095
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002\u3000\u3000\u3002\u3002\u3002\u3000\u3000\u3002 <<EMPTY_NAME>>;

			// Token: 0x04002388 RID: 9096
			[EditorBrowsable(EditorBrowsableState.Never)]
			public hy <<EMPTY_NAME>>;

			// Token: 0x04002389 RID: 9097
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o_\u3000\u3000\u3000\u3002O\u3002 <<EMPTY_NAME>>;

			// Token: 0x0400238A RID: 9098
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002_\u3002\u3000\u3002\u3000\u3000 <<EMPTY_NAME>>;

			// Token: 0x0400238B RID: 9099
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002\u3000\u3002\u3002\u30020_\u3002 <<EMPTY_NAME>>;

			// Token: 0x0400238C RID: 9100
			[EditorBrowsable(EditorBrowsableState.Never)]
			public ev <<EMPTY_NAME>>;

			// Token: 0x0400238D RID: 9101
			[EditorBrowsable(EditorBrowsableState.Never)]
			public di <<EMPTY_NAME>>;

			// Token: 0x0400238E RID: 9102
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002\u3002\u3002\u3002\u3000 <<EMPTY_NAME>>;

			// Token: 0x0400238F RID: 9103
			[EditorBrowsable(EditorBrowsableState.Never)]
			public ji <<EMPTY_NAME>>;

			// Token: 0x04002390 RID: 9104
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000\u3000\u3000\u3000\u3002\u3000\u3000 <<EMPTY_NAME>>;

			// Token: 0x04002391 RID: 9105
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3000\u3000 <<EMPTY_NAME>>;

			// Token: 0x04002392 RID: 9106
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3002\u3002 <<EMPTY_NAME>>;

			// Token: 0x04002393 RID: 9107
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002\u3002\u3000\u3000\u3002\u3000\u3002\u3000\u3002 <<EMPTY_NAME>>;

			// Token: 0x04002394 RID: 9108
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000\u3002\u3000 <<EMPTY_NAME>>;

			// Token: 0x04002395 RID: 9109
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3002\u3002 <<EMPTY_NAME>>;

			// Token: 0x04002396 RID: 9110
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002\u3000\u3000\u3000\u3000\u3002\u3000\u3000\u3002 <<EMPTY_NAME>>;

			// Token: 0x04002397 RID: 9111
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000\u3000\u3000\u3000\u3000\u3000O <<EMPTY_NAME>>;

			// Token: 0x04002398 RID: 9112
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002\u3000\u3000\u3002\u3000\u3002 <<EMPTY_NAME>>;

			// Token: 0x04002399 RID: 9113
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002\u3002 <<EMPTY_NAME>>;

			// Token: 0x0400239A RID: 9114
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002\u3000\u3000O\u3002 <<EMPTY_NAME>>;

			// Token: 0x0400239B RID: 9115
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002\u3002\u3002\u3002\u3000\u3002\u3000_\u3002\u3002 <<EMPTY_NAME>>;

			// Token: 0x0400239C RID: 9116
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002\u3002\u3000\u3000\u3000\u3002\u3000_\u3002\u3002 <<EMPTY_NAME>>;

			// Token: 0x0400239D RID: 9117
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000\u3000\u3000\u3000\u3000\u3000\u3000\u3002\u3000\u3002\u3002 <<EMPTY_NAME>>;

			// Token: 0x0400239E RID: 9118
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002O\u3002_\u3002\u3000\u30020 <<EMPTY_NAME>>;

			// Token: 0x0400239F RID: 9119
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000\u3002\u3002\u3002\u3000\u3000\u3002\u3002\u3002\u3002 <<EMPTY_NAME>>;

			// Token: 0x040023A0 RID: 9120
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002\u3000\u3002\u3000\u3000\u3000\u3002\u3000\u3000O\u3000 <<EMPTY_NAME>>;

			// Token: 0x040023A1 RID: 9121
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002\u3000\u3002\u3000\u3000\u3000\u3002\u3000\u3002\u3002\u3002 <<EMPTY_NAME>>;

			// Token: 0x040023A2 RID: 9122
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002\u3002O\u3002\u3000\u3000\u3002 <<EMPTY_NAME>>;

			// Token: 0x040023A3 RID: 9123
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002\u3000\u3000\u3000_\u3000\u3002 <<EMPTY_NAME>>;

			// Token: 0x040023A4 RID: 9124
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3000\u3002\u3002\u3000\u3000\u3000\u3002\u3002\u3002\u3002\u3000 <<EMPTY_NAME>>;

			// Token: 0x040023A5 RID: 9125
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o_\u3000 <<EMPTY_NAME>>;

			// Token: 0x040023A6 RID: 9126
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000\u3002\u3002\u3002\u3000O\u3002_\u3002\u3000 <<EMPTY_NAME>>;

			// Token: 0x040023A7 RID: 9127
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000\u3002\u3000\u3002\u3000\u3002\u3002_\u3000 <<EMPTY_NAME>>;

			// Token: 0x040023A8 RID: 9128
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3000O\u3002 <<EMPTY_NAME>>;

			// Token: 0x040023A9 RID: 9129
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002\u3002\u3002\u3000\u3002\u3000 <<EMPTY_NAME>>;

			// Token: 0x040023AA RID: 9130
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000\u3000\u3002\u3002\u3000\u3000_\u3000O\u3000 <<EMPTY_NAME>>;

			// Token: 0x040023AB RID: 9131
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002\u3002\u3000\u3000o\u3000\u3002\u3000\u3002\u3000 <<EMPTY_NAME>>;

			// Token: 0x040023AC RID: 9132
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000\u3002\u3002\u3000\u3002\u3000\u3002\u3000\u3000\u3000 <<EMPTY_NAME>>;

			// Token: 0x040023AD RID: 9133
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000\u3002\u30020\u3002O\u3000\u3000\u3002\u3000\u3000O <<EMPTY_NAME>>;

			// Token: 0x040023AE RID: 9134
			[EditorBrowsable(EditorBrowsableState.Never)]
			public oO\u3002\u3000\u3002\u3002\u3002\u3000\u3002\u3000 <<EMPTY_NAME>>;

			// Token: 0x040023AF RID: 9135
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002\u3002\u3000\u3002\u3000\u3002\u3000\u3000\u3000 <<EMPTY_NAME>>;

			// Token: 0x040023B0 RID: 9136
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002\u3000\u3000\u3002\u3000 <<EMPTY_NAME>>;

			// Token: 0x040023B1 RID: 9137
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3002\u3000 <<EMPTY_NAME>>;

			// Token: 0x040023B2 RID: 9138
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002\u30020\u3002\u3000\u3000\u3000 <<EMPTY_NAME>>;

			// Token: 0x040023B3 RID: 9139
			[EditorBrowsable(EditorBrowsableState.Never)]
			public gg <<EMPTY_NAME>>;

			// Token: 0x040023B4 RID: 9140
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u30020\u3002\u3000\u3002\u3000 <<EMPTY_NAME>>;

			// Token: 0x040023B5 RID: 9141
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3002 <<EMPTY_NAME>>;

			// Token: 0x040023B6 RID: 9142
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O0\u3000\u3002\u3002\u3000\u3002\u3000 <<EMPTY_NAME>>;
		}

		// Token: 0x02000556 RID: 1366
		[MyGroupCollection("System.Web.Services.Protocols.SoapHttpClientProtocol", "Create__Instance__", "Dispose__Instance__", "")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		internal sealed class c
		{
			// Token: 0x06005C24 RID: 23588 RVA: 0x0027173D File Offset: 0x0026F93D
			[EditorBrowsable(EditorBrowsableState.Never)]
			[DebuggerHidden]
			public bool <<EMPTY_NAME>>(object A_0)
			{
				return base.Equals(RuntimeHelpers.GetObjectValue(A_0));
			}

			// Token: 0x06005C25 RID: 23589 RVA: 0x0027174B File Offset: 0x0026F94B
			[DebuggerHidden]
			[EditorBrowsable(EditorBrowsableState.Never)]
			public int <<EMPTY_NAME>>()
			{
				return base.GetHashCode();
			}

			// Token: 0x06005C26 RID: 23590 RVA: 0x00271753 File Offset: 0x0026F953
			[DebuggerHidden]
			[EditorBrowsable(EditorBrowsableState.Never)]
			internal Type <<EMPTY_NAME>>()
			{
				return typeof(Foxtable.My.c.c);
			}

			// Token: 0x06005C27 RID: 23591 RVA: 0x0027175F File Offset: 0x0026F95F
			[DebuggerHidden]
			[EditorBrowsable(EditorBrowsableState.Never)]
			public string <<EMPTY_NAME>>()
			{
				return base.ToString();
			}

			// Token: 0x06005C28 RID: 23592 RVA: 0x00271768 File Offset: 0x0026F968
			[DebuggerHidden]
			private static a <<EMPTY_NAME>><a>(a A_0) where a : new()
			{
				a result;
				if (A_0 == null)
				{
					result = Activator.CreateInstance<a>();
				}
				else
				{
					result = A_0;
				}
				return result;
			}

			// Token: 0x06005C29 RID: 23593 RVA: 0x00271788 File Offset: 0x0026F988
			[DebuggerHidden]
			private void <<EMPTY_NAME>><a>(ref a A_0)
			{
				A_0 = default(a);
			}

			// Token: 0x06005C2A RID: 23594 RVA: 0x00271791 File Offset: 0x0026F991
			[EditorBrowsable(EditorBrowsableState.Never)]
			[DebuggerHidden]
			public c()
			{
			}
		}

		// Token: 0x02000557 RID: 1367
		[EditorBrowsable(EditorBrowsableState.Never)]
		[ComVisible(false)]
		internal sealed class a<<<EMPTY_NAME>>> where <<EMPTY_NAME>> : new()
		{
			// Token: 0x06005C2B RID: 23595 RVA: 0x00271799 File Offset: 0x0026F999
			[DebuggerHidden]
			internal o.__0o_O. <<EMPTY_NAME>>()
			{
				if (Foxtable.My.c<o.__0o_O.>.a.o_._O_00ooo. == null)
				{
					Foxtable.My.c<o.__0o_O.>.a.o_._O_00ooo. = Activator.CreateInstance<o.__0o_O.>();
				}
				return Foxtable.My.c<o.__0o_O.>.a.o_._O_00ooo.;
			}

			// Token: 0x06005C2C RID: 23596 RVA: 0x002717B6 File Offset: 0x0026F9B6
			[EditorBrowsable(EditorBrowsableState.Never)]
			[DebuggerHidden]
			public a()
			{
			}

			// Token: 0x040023B7 RID: 9143
			[ThreadStatic]
			[CompilerGenerated]
			private static o.__0o_O. <<EMPTY_NAME>>;
		}
	}
}
