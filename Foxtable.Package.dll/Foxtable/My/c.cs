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
	// Token: 0x02000541 RID: 1345
	[HideModuleName]
	[StandardModule]
	[GeneratedCode("MyTemplate", "11.0.0.0")]
	internal sealed class c
	{
		// Token: 0x06005890 RID: 22672 RVA: 0x0023055B File Offset: 0x0022E75B
		[DebuggerHidden]
		internal static Foxtable.My.a <<EMPTY_NAME>>()
		{
			return Foxtable.My.c.oo0o__o00O._..o_._O_00ooo.();
		}

		// Token: 0x06005891 RID: 22673 RVA: 0x00230567 File Offset: 0x0022E767
		[DebuggerHidden]
		internal static d <<EMPTY_NAME>>()
		{
			return Foxtable.My.c.oo0o__o00O._..o_._O_00ooo.();
		}

		// Token: 0x06005892 RID: 22674 RVA: 0x00230573 File Offset: 0x0022E773
		[DebuggerHidden]
		internal static User <<EMPTY_NAME>>()
		{
			return Foxtable.My.c.oo0o__o00O._..o_._O_00ooo.();
		}

		// Token: 0x06005893 RID: 22675 RVA: 0x0023057F File Offset: 0x0022E77F
		[DebuggerHidden]
		internal static Foxtable.My.c.b <<EMPTY_NAME>>()
		{
			return Foxtable.My.c.oo0o__o00O._..o_._O_00ooo.();
		}

		// Token: 0x06005894 RID: 22676 RVA: 0x0023058B File Offset: 0x0022E78B
		[DebuggerHidden]
		internal static Foxtable.My.c.c <<EMPTY_NAME>>()
		{
			return Foxtable.My.c.oo0o__o00O._..o_._O_00ooo.();
		}

		// Token: 0x0400226E RID: 8814
		private static readonly Foxtable.My.c<Foxtable.My.a>.a <<EMPTY_NAME>> = new Foxtable.My.c<Foxtable.My.a>.a();

		// Token: 0x0400226F RID: 8815
		private static readonly Foxtable.My.c<d>.a <<EMPTY_NAME>> = new Foxtable.My.c<d>.a();

		// Token: 0x04002270 RID: 8816
		private static readonly Foxtable.My.c<User>.a <<EMPTY_NAME>> = new Foxtable.My.c<User>.a();

		// Token: 0x04002271 RID: 8817
		private static Foxtable.My.c<Foxtable.My.c.b>.a <<EMPTY_NAME>> = new Foxtable.My.c<Foxtable.My.c.b>.a();

		// Token: 0x04002272 RID: 8818
		private static readonly Foxtable.My.c<Foxtable.My.c.c>.a <<EMPTY_NAME>> = new Foxtable.My.c<Foxtable.My.c.c>.a();

		// Token: 0x02000542 RID: 1346
		[MyGroupCollection("System.Windows.Forms.Form", "Create__Instance__", "Dispose__Instance__", "My.MyProject.Forms")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		internal sealed class b
		{
			// Token: 0x06005895 RID: 22677 RVA: 0x00230598 File Offset: 0x0022E798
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

			// Token: 0x06005896 RID: 22678 RVA: 0x0023069C File Offset: 0x0022E89C
			[DebuggerHidden]
			private void <<EMPTY_NAME>><a>(ref a A_0) where a : Form
			{
				A_0.Dispose();
				A_0 = default(a);
			}

			// Token: 0x06005897 RID: 22679 RVA: 0x002306B1 File Offset: 0x0022E8B1
			[DebuggerHidden]
			[EditorBrowsable(EditorBrowsableState.Never)]
			public b()
			{
			}

			// Token: 0x06005898 RID: 22680 RVA: 0x002306B9 File Offset: 0x0022E8B9
			[EditorBrowsable(EditorBrowsableState.Never)]
			public bool <<EMPTY_NAME>>(object A_0)
			{
				return base.Equals(RuntimeHelpers.GetObjectValue(A_0));
			}

			// Token: 0x06005899 RID: 22681 RVA: 0x002306C7 File Offset: 0x0022E8C7
			[EditorBrowsable(EditorBrowsableState.Never)]
			public int <<EMPTY_NAME>>()
			{
				return base.GetHashCode();
			}

			// Token: 0x0600589A RID: 22682 RVA: 0x002306CF File Offset: 0x0022E8CF
			[EditorBrowsable(EditorBrowsableState.Never)]
			internal Type <<EMPTY_NAME>>()
			{
				return typeof(Foxtable.My.c.b);
			}

			// Token: 0x0600589B RID: 22683 RVA: 0x002306DB File Offset: 0x0022E8DB
			[EditorBrowsable(EditorBrowsableState.Never)]
			public string <<EMPTY_NAME>>()
			{
				return base.ToString();
			}

			// Token: 0x0600589C RID: 22684 RVA: 0x002306E3 File Offset: 0x0022E8E3
			public o_O_O00O0O_o <<EMPTY_NAME>>()
			{
				this.o0_o.Oo0. = Foxtable.My.c.b.oo0o__o00O._.<o_O_O00O0O_o>(this.o0_o.Oo0.);
				return this.o0_o.Oo0.;
			}

			// Token: 0x0600589D RID: 22685 RVA: 0x002306FC File Offset: 0x0022E8FC
			public OO0O00o__00 <<EMPTY_NAME>>()
			{
				this.o0_o.Oo0. = Foxtable.My.c.b.oo0o__o00O._.<OO0O00o__00>(this.o0_o.Oo0.);
				return this.o0_o.Oo0.;
			}

			// Token: 0x0600589E RID: 22686 RVA: 0x00230715 File Offset: 0x0022E915
			public o__ <<EMPTY_NAME>>()
			{
				this.o0_o.Oo0. = Foxtable.My.c.b.oo0o__o00O._.<o__>(this.o0_o.Oo0.);
				return this.o0_o.Oo0.;
			}

			// Token: 0x0600589F RID: 22687 RVA: 0x0023072E File Offset: 0x0022E92E
			public oo0_ <<EMPTY_NAME>>()
			{
				this.o0_o.Oo0. = Foxtable.My.c.b.oo0o__o00O._.<oo0_>(this.o0_o.Oo0.);
				return this.o0_o.Oo0.;
			}

			// Token: 0x060058A0 RID: 22688 RVA: 0x00230747 File Offset: 0x0022E947
			public g1 <<EMPTY_NAME>>()
			{
				this.o0_o.Oo0. = Foxtable.My.c.b.oo0o__o00O._.<g1>(this.o0_o.Oo0.);
				return this.o0_o.Oo0.;
			}

			// Token: 0x060058A1 RID: 22689 RVA: 0x00230760 File Offset: 0x0022E960
			public o\u3000\u3000\u3000\u3002\u3002\u3000\u3002\u3002_0 <<EMPTY_NAME>>()
			{
				this.o0_o.Oo0. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000\u3000\u3000\u3002\u3002\u3000\u3002\u3002_0>(this.o0_o.Oo0.);
				return this.o0_o.Oo0.;
			}

			// Token: 0x060058A2 RID: 22690 RVA: 0x00230779 File Offset: 0x0022E979
			public O\u3000\u3002\u3000\u3000\u3002\u3002\u3000\u3002\u3002\u3002 <<EMPTY_NAME>>()
			{
				this.O0Oo.o0OOO. = Foxtable.My.c.b.oo0o__o00O._.<O\u3000\u3002\u3000\u3000\u3002\u3002\u3000\u3002\u3002\u3002>(this.O0Oo.o0OOO.);
				return this.O0Oo.o0OOO.;
			}

			// Token: 0x060058A3 RID: 22691 RVA: 0x00230792 File Offset: 0x0022E992
			public o\u3002\u3000 <<EMPTY_NAME>>()
			{
				this.O0Oo.o0OOO. = Foxtable.My.c.b.oo0o__o00O._.<o\u3002\u3000>(this.O0Oo.o0OOO.);
				return this.O0Oo.o0OOO.;
			}

			// Token: 0x060058A4 RID: 22692 RVA: 0x002307AB File Offset: 0x0022E9AB
			public OO_\u3002_\u3002\u3000\u3000\u3002\u3002\u3002 <<EMPTY_NAME>>()
			{
				this.O0Oo.o0OOO. = Foxtable.My.c.b.oo0o__o00O._.<OO_\u3002_\u3002\u3000\u3000\u3002\u3002\u3002>(this.O0Oo.o0OOO.);
				return this.O0Oo.o0OOO.;
			}

			// Token: 0x060058A5 RID: 22693 RVA: 0x002307C4 File Offset: 0x0022E9C4
			public OO\u3000\u30020\u30000\u3002O\u3000\u3002\u3000 <<EMPTY_NAME>>()
			{
				this.O0Oo.o0OOO. = Foxtable.My.c.b.oo0o__o00O._.<OO\u3000\u30020\u30000\u3002O\u3000\u3002\u3000>(this.O0Oo.o0OOO.);
				return this.O0Oo.o0OOO.;
			}

			// Token: 0x060058A6 RID: 22694 RVA: 0x002307DD File Offset: 0x0022E9DD
			public o\u3002\u3000\u3002\u3000\u3002\u3000 a()
			{
				this.a = Foxtable.My.c.b.oo0o__o00O._.<o\u3002\u3000\u3002\u3000\u3002\u3000>(this.a);
				return this.a;
			}

			// Token: 0x060058A7 RID: 22695 RVA: 0x002307F6 File Offset: 0x0022E9F6
			public o\u3002\u3000\u3000 <<EMPTY_NAME>>()
			{
				this.O0Oo.o0OOO. = Foxtable.My.c.b.oo0o__o00O._.<o\u3002\u3000\u3000>(this.O0Oo.o0OOO.);
				return this.O0Oo.o0OOO.;
			}

			// Token: 0x060058A8 RID: 22696 RVA: 0x0023080F File Offset: 0x0022EA0F
			public o\u3000_\u3000\u3000o <<EMPTY_NAME>>()
			{
				this.O0Oo.o0OOO. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000_\u3000\u3000o>(this.O0Oo.o0OOO.);
				return this.O0Oo.o0OOO.;
			}

			// Token: 0x060058A9 RID: 22697 RVA: 0x00230828 File Offset: 0x0022EA28
			public o\u3000\u3002\u3002\u3000\u3000\u3000 <<EMPTY_NAME>>()
			{
				this.O0Oo.o0OOO. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000\u3002\u3002\u3000\u3000\u3000>(this.O0Oo.o0OOO.);
				return this.O0Oo.o0OOO.;
			}

			// Token: 0x060058AA RID: 22698 RVA: 0x00230841 File Offset: 0x0022EA41
			public O\u3002\u3000\u3002\u3000\u3000\u3000\u3000 <<EMPTY_NAME>>()
			{
				this.O0Oo.o0OOO. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002\u3000\u3002\u3000\u3000\u3000\u3000>(this.O0Oo.o0OOO.);
				return this.O0Oo.o0OOO.;
			}

			// Token: 0x060058AB RID: 22699 RVA: 0x0023085A File Offset: 0x0022EA5A
			public O\u30020\u3000 <<EMPTY_NAME>>()
			{
				this.O0Oo.o0OOO. = Foxtable.My.c.b.oo0o__o00O._.<O\u30020\u3000>(this.O0Oo.o0OOO.);
				return this.O0Oo.o0OOO.;
			}

			// Token: 0x060058AC RID: 22700 RVA: 0x00230873 File Offset: 0x0022EA73
			public o\u3002\u3000\u3000\u3000\u3000\u3000\u3002\u3000\u3002o <<EMPTY_NAME>>()
			{
				this.O0Oo.o0OOO. = Foxtable.My.c.b.oo0o__o00O._.<o\u3002\u3000\u3000\u3000\u3000\u3000\u3002\u3000\u3002o>(this.O0Oo.o0OOO.);
				return this.O0Oo.o0OOO.;
			}

			// Token: 0x060058AD RID: 22701 RVA: 0x0023088C File Offset: 0x0022EA8C
			public O\u3002\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3000o <<EMPTY_NAME>>()
			{
				this.O_o__O.o0. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3000o>(this.O_o__O.o0.);
				return this.O_o__O.o0.;
			}

			// Token: 0x060058AE RID: 22702 RVA: 0x002308A5 File Offset: 0x0022EAA5
			public o\u3000\u3000 <<EMPTY_NAME>>()
			{
				this.O_o__O.o0. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000\u3000>(this.O_o__O.o0.);
				return this.O_o__O.o0.;
			}

			// Token: 0x060058AF RID: 22703 RVA: 0x002308BE File Offset: 0x0022EABE
			public O\u3000\u3002\u3002 <<EMPTY_NAME>>()
			{
				this.O_o__O.o0. = Foxtable.My.c.b.oo0o__o00O._.<O\u3000\u3002\u3002>(this.O_o__O.o0.);
				return this.O_o__O.o0.;
			}

			// Token: 0x060058B0 RID: 22704 RVA: 0x002308D7 File Offset: 0x0022EAD7
			public o\u3000\u3000\u3000\u3002O <<EMPTY_NAME>>()
			{
				this.O_o__O.o0. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000\u3000\u3000\u3002O>(this.O_o__O.o0.);
				return this.O_o__O.o0.;
			}

			// Token: 0x060058B1 RID: 22705 RVA: 0x002308F0 File Offset: 0x0022EAF0
			public OO\u3002\u3000\u3000 <<EMPTY_NAME>>()
			{
				this.O_o__O.o0. = Foxtable.My.c.b.oo0o__o00O._.<OO\u3002\u3000\u3000>(this.O_o__O.o0.);
				return this.O_o__O.o0.;
			}

			// Token: 0x060058B2 RID: 22706 RVA: 0x00230909 File Offset: 0x0022EB09
			public O\u3000\u3002\u3002\u3000\u3002\u3002 <<EMPTY_NAME>>()
			{
				this.O_o__O.o0. = Foxtable.My.c.b.oo0o__o00O._.<O\u3000\u3002\u3002\u3000\u3002\u3002>(this.O_o__O.o0.);
				return this.O_o__O.o0.;
			}

			// Token: 0x060058B3 RID: 22707 RVA: 0x00230922 File Offset: 0x0022EB22
			public o\u3002\u3002\u3000\u3002\u3000\u3002 <<EMPTY_NAME>>()
			{
				this.O_o__O.o0. = Foxtable.My.c.b.oo0o__o00O._.<o\u3002\u3002\u3000\u3002\u3000\u3002>(this.O_o__O.o0.);
				return this.O_o__O.o0.;
			}

			// Token: 0x060058B4 RID: 22708 RVA: 0x0023093B File Offset: 0x0022EB3B
			public O\u3002O\u3000\u3000 <<EMPTY_NAME>>()
			{
				this.O_o__O.o0. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002O\u3000\u3000>(this.O_o__O.o0.);
				return this.O_o__O.o0.;
			}

			// Token: 0x060058B5 RID: 22709 RVA: 0x00230954 File Offset: 0x0022EB54
			public O\u3000\u3002\u3000\u3002\u3000\u3002 <<EMPTY_NAME>>()
			{
				this.O_o__O.o0. = Foxtable.My.c.b.oo0o__o00O._.<O\u3000\u3002\u3000\u3002\u3000\u3002>(this.O_o__O.o0.);
				return this.O_o__O.o0.;
			}

			// Token: 0x060058B6 RID: 22710 RVA: 0x0023096D File Offset: 0x0022EB6D
			public o\u3000\u3000\u3000\u3002\u3002\u3002\u3000\u3002\u3002\u3002\u3002\u3000 <<EMPTY_NAME>>()
			{
				this.O_o__O.o0. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000\u3000\u3000\u3002\u3002\u3002\u3000\u3002\u3002\u3002\u3002\u3000>(this.O_o__O.o0.);
				return this.O_o__O.o0.;
			}

			// Token: 0x060058B7 RID: 22711 RVA: 0x00230986 File Offset: 0x0022EB86
			public O__\u3002\u3002\u3000\u3000\u3002\u3002 <<EMPTY_NAME>>()
			{
				this.OoO._oOo. = Foxtable.My.c.b.oo0o__o00O._.<O__\u3002\u3002\u3000\u3000\u3002\u3002>(this.OoO._oOo.);
				return this.OoO._oOo.;
			}

			// Token: 0x060058B8 RID: 22712 RVA: 0x0023099F File Offset: 0x0022EB9F
			public O\u3002\u3000\u3002\u3000 <<EMPTY_NAME>>()
			{
				this.OoO._oOo. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002\u3000\u3002\u3000>(this.OoO._oOo.);
				return this.OoO._oOo.;
			}

			// Token: 0x060058B9 RID: 22713 RVA: 0x002309B8 File Offset: 0x0022EBB8
			public O\u3002\u3000\u3002\u3002 <<EMPTY_NAME>>()
			{
				this.OoO._oOo. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002\u3000\u3002\u3002>(this.OoO._oOo.);
				return this.OoO._oOo.;
			}

			// Token: 0x060058BA RID: 22714 RVA: 0x002309D1 File Offset: 0x0022EBD1
			public o_\u3002\u3000\u3002\u3000\u3002\u3000\u3000\u3002 <<EMPTY_NAME>>()
			{
				this.OoO._oOo. = Foxtable.My.c.b.oo0o__o00O._.<o_\u3002\u3000\u3002\u3000\u3002\u3000\u3000\u3002>(this.OoO._oOo.);
				return this.OoO._oOo.;
			}

			// Token: 0x060058BB RID: 22715 RVA: 0x002309EA File Offset: 0x0022EBEA
			public O\u3002\u3002\u3002\u3002\u3000\u3000\u3002\u3002 <<EMPTY_NAME>>()
			{
				this.OoO._oOo. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002\u3002\u3002\u3002\u3000\u3000\u3002\u3002>(this.OoO._oOo.);
				return this.OoO._oOo.;
			}

			// Token: 0x060058BC RID: 22716 RVA: 0x00230A03 File Offset: 0x0022EC03
			public O\u3002\u3000\u3000\u3002\u3002\u3002\u3000\u3000\u3002 <<EMPTY_NAME>>()
			{
				this.OoO._oOo. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002\u3000\u3000\u3002\u3002\u3002\u3000\u3000\u3002>(this.OoO._oOo.);
				return this.OoO._oOo.;
			}

			// Token: 0x060058BD RID: 22717 RVA: 0x00230A1C File Offset: 0x0022EC1C
			public hy <<EMPTY_NAME>>()
			{
				this.OoO._oOo. = Foxtable.My.c.b.oo0o__o00O._.<hy>(this.OoO._oOo.);
				return this.OoO._oOo.;
			}

			// Token: 0x060058BE RID: 22718 RVA: 0x00230A35 File Offset: 0x0022EC35
			public o_\u3000\u3000\u3000\u3002O\u3002 <<EMPTY_NAME>>()
			{
				this.OoO._oOo. = Foxtable.My.c.b.oo0o__o00O._.<o_\u3000\u3000\u3000\u3002O\u3002>(this.OoO._oOo.);
				return this.OoO._oOo.;
			}

			// Token: 0x060058BF RID: 22719 RVA: 0x00230A4E File Offset: 0x0022EC4E
			public o\u3002_\u3002\u3000\u3002\u3000\u3000 <<EMPTY_NAME>>()
			{
				this.OoO._oOo. = Foxtable.My.c.b.oo0o__o00O._.<o\u3002_\u3002\u3000\u3002\u3000\u3000>(this.OoO._oOo.);
				return this.OoO._oOo.;
			}

			// Token: 0x060058C0 RID: 22720 RVA: 0x00230A67 File Offset: 0x0022EC67
			public o\u3002\u3000\u3002\u3002\u30020_\u3002 <<EMPTY_NAME>>()
			{
				this.OoO._oOo. = Foxtable.My.c.b.oo0o__o00O._.<o\u3002\u3000\u3002\u3002\u30020_\u3002>(this.OoO._oOo.);
				return this.OoO._oOo.;
			}

			// Token: 0x060058C1 RID: 22721 RVA: 0x00230A80 File Offset: 0x0022EC80
			public ev <<EMPTY_NAME>>()
			{
				this.o0o._0o_O0. = Foxtable.My.c.b.oo0o__o00O._.<ev>(this.o0o._0o_O0.);
				return this.o0o._0o_O0.;
			}

			// Token: 0x060058C2 RID: 22722 RVA: 0x00230A99 File Offset: 0x0022EC99
			public di <<EMPTY_NAME>>()
			{
				this.o0o._0o_O0. = Foxtable.My.c.b.oo0o__o00O._.<di>(this.o0o._0o_O0.);
				return this.o0o._0o_O0.;
			}

			// Token: 0x060058C3 RID: 22723 RVA: 0x00230AB2 File Offset: 0x0022ECB2
			public o\u3002\u3002\u3002\u3002\u3000 <<EMPTY_NAME>>()
			{
				this.o0o._0o_O0. = Foxtable.My.c.b.oo0o__o00O._.<o\u3002\u3002\u3002\u3002\u3000>(this.o0o._0o_O0.);
				return this.o0o._0o_O0.;
			}

			// Token: 0x060058C4 RID: 22724 RVA: 0x00230ACB File Offset: 0x0022ECCB
			public ji <<EMPTY_NAME>>()
			{
				this.o0o._0o_O0. = Foxtable.My.c.b.oo0o__o00O._.<ji>(this.o0o._0o_O0.);
				return this.o0o._0o_O0.;
			}

			// Token: 0x060058C5 RID: 22725 RVA: 0x00230AE4 File Offset: 0x0022ECE4
			public O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002 a()
			{
				this.a = Foxtable.My.c.b.oo0o__o00O._.<O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002>(this.a);
				return this.a;
			}

			// Token: 0x060058C6 RID: 22726 RVA: 0x00230AFD File Offset: 0x0022ECFD
			public o\u3000\u3000\u3000\u3000\u3002\u3000\u3000 <<EMPTY_NAME>>()
			{
				this.o0o._0o_O0. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000\u3000\u3000\u3000\u3002\u3000\u3000>(this.o0o._0o_O0.);
				return this.o0o._0o_O0.;
			}

			// Token: 0x060058C7 RID: 22727 RVA: 0x00230B16 File Offset: 0x0022ED16
			public O\u3000\u3000 <<EMPTY_NAME>>()
			{
				this.o0o._0o_O0. = Foxtable.My.c.b.oo0o__o00O._.<O\u3000\u3000>(this.o0o._0o_O0.);
				return this.o0o._0o_O0.;
			}

			// Token: 0x060058C8 RID: 22728 RVA: 0x00230B2F File Offset: 0x0022ED2F
			public o\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3002\u3002 <<EMPTY_NAME>>()
			{
				this.o0o._0o_O0. = Foxtable.My.c.b.oo0o__o00O._.<o\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3002\u3002>(this.o0o._0o_O0.);
				return this.o0o._0o_O0.;
			}

			// Token: 0x060058C9 RID: 22729 RVA: 0x00230B48 File Offset: 0x0022ED48
			public o\u3002\u3002\u3000\u3000\u3002\u3000\u3002\u3000\u3002 <<EMPTY_NAME>>()
			{
				this.o0o._0o_O0. = Foxtable.My.c.b.oo0o__o00O._.<o\u3002\u3002\u3000\u3000\u3002\u3000\u3002\u3000\u3002>(this.o0o._0o_O0.);
				return this.o0o._0o_O0.;
			}

			// Token: 0x060058CA RID: 22730 RVA: 0x00230B61 File Offset: 0x0022ED61
			public o\u3000\u3002\u3000 <<EMPTY_NAME>>()
			{
				this.o0o._0o_O0. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000\u3002\u3000>(this.o0o._0o_O0.);
				return this.o0o._0o_O0.;
			}

			// Token: 0x060058CB RID: 22731 RVA: 0x00230B7A File Offset: 0x0022ED7A
			public O\u3002\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3002\u3002 <<EMPTY_NAME>>()
			{
				this.o0o._0o_O0. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3002\u3002>(this.o0o._0o_O0.);
				return this.o0o._0o_O0.;
			}

			// Token: 0x060058CC RID: 22732 RVA: 0x00230B93 File Offset: 0x0022ED93
			public O\u3002\u3000\u3000\u3000\u3000\u3002\u3000\u3000\u3002 <<EMPTY_NAME>>()
			{
				this.O0_.0. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002\u3000\u3000\u3000\u3000\u3002\u3000\u3000\u3002>(this.O0_.0.);
				return this.O0_.0.;
			}

			// Token: 0x060058CD RID: 22733 RVA: 0x00230BAC File Offset: 0x0022EDAC
			public o\u3000\u3000\u3000\u3000\u3000\u3000O <<EMPTY_NAME>>()
			{
				this.O0_.0. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000\u3000\u3000\u3000\u3000\u3000O>(this.O0_.0.);
				return this.O0_.0.;
			}

			// Token: 0x060058CE RID: 22734 RVA: 0x00230BC5 File Offset: 0x0022EDC5
			public O\u3002\u3000\u3000\u3002\u3000\u3002 <<EMPTY_NAME>>()
			{
				this.O0_.0. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002\u3000\u3000\u3002\u3000\u3002>(this.O0_.0.);
				return this.O0_.0.;
			}

			// Token: 0x060058CF RID: 22735 RVA: 0x00230BDE File Offset: 0x0022EDDE
			public o\u3002\u3002 <<EMPTY_NAME>>()
			{
				this.O0_.0. = Foxtable.My.c.b.oo0o__o00O._.<o\u3002\u3002>(this.O0_.0.);
				return this.O0_.0.;
			}

			// Token: 0x060058D0 RID: 22736 RVA: 0x00230BF7 File Offset: 0x0022EDF7
			public o\u3002\u3000\u3000O\u3002 <<EMPTY_NAME>>()
			{
				this.O0_.0. = Foxtable.My.c.b.oo0o__o00O._.<o\u3002\u3000\u3000O\u3002>(this.O0_.0.);
				return this.O0_.0.;
			}

			// Token: 0x060058D1 RID: 22737 RVA: 0x00230C10 File Offset: 0x0022EE10
			public O\u3002\u3002\u3002\u3002\u3000\u3002\u3000_\u3002\u3002 <<EMPTY_NAME>>()
			{
				this.O0_.0. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002\u3002\u3002\u3002\u3000\u3002\u3000_\u3002\u3002>(this.O0_.0.);
				return this.O0_.0.;
			}

			// Token: 0x060058D2 RID: 22738 RVA: 0x00230C29 File Offset: 0x0022EE29
			public o\u3002\u3002\u3000\u3000\u3000\u3002\u3000_\u3002\u3002 <<EMPTY_NAME>>()
			{
				this.O0_.0. = Foxtable.My.c.b.oo0o__o00O._.<o\u3002\u3002\u3000\u3000\u3000\u3002\u3000_\u3002\u3002>(this.O0_.0.);
				return this.O0_.0.;
			}

			// Token: 0x060058D3 RID: 22739 RVA: 0x00230C42 File Offset: 0x0022EE42
			public o\u3000\u3000\u3000\u3000\u3000\u3000\u3000\u3002\u3000\u3002\u3002 <<EMPTY_NAME>>()
			{
				this.O0_.0. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000\u3000\u3000\u3000\u3000\u3000\u3000\u3002\u3000\u3002\u3002>(this.O0_.0.);
				return this.O0_.0.;
			}

			// Token: 0x060058D4 RID: 22740 RVA: 0x00230C5B File Offset: 0x0022EE5B
			public O\u3002O\u3002_\u3002\u3000\u30020 <<EMPTY_NAME>>()
			{
				this.O0_.0. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002O\u3002_\u3002\u3000\u30020>(this.O0_.0.);
				return this.O0_.0.;
			}

			// Token: 0x060058D5 RID: 22741 RVA: 0x00230C74 File Offset: 0x0022EE74
			public o\u3000\u3002\u3002\u3002\u3000\u3000\u3002\u3002\u3002\u3002 <<EMPTY_NAME>>()
			{
				this.O0_.0. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000\u3002\u3002\u3002\u3000\u3000\u3002\u3002\u3002\u3002>(this.O0_.0.);
				return this.O0_.0.;
			}

			// Token: 0x060058D6 RID: 22742 RVA: 0x00230C8D File Offset: 0x0022EE8D
			public O\u3002\u3000\u3002\u3000\u3000\u3000\u3002\u3000\u3000O\u3000 <<EMPTY_NAME>>()
			{
				this.o_O.O_0oO0Oo_O. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002\u3000\u3002\u3000\u3000\u3000\u3002\u3000\u3000O\u3000>(this.o_O.O_0oO0Oo_O.);
				return this.o_O.O_0oO0Oo_O.;
			}

			// Token: 0x060058D7 RID: 22743 RVA: 0x00230CA6 File Offset: 0x0022EEA6
			public O\u3002\u3000\u3002\u3000\u3000\u3000\u3002\u3000\u3002\u3002\u3002 <<EMPTY_NAME>>()
			{
				this.o_O.O_0oO0Oo_O. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002\u3000\u3002\u3000\u3000\u3000\u3002\u3000\u3002\u3002\u3002>(this.o_O.O_0oO0Oo_O.);
				return this.o_O.O_0oO0Oo_O.;
			}

			// Token: 0x060058D8 RID: 22744 RVA: 0x00230CBF File Offset: 0x0022EEBF
			public O\u3002\u3002O\u3002\u3000\u3000\u3002 <<EMPTY_NAME>>()
			{
				this.o_O.O_0oO0Oo_O. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002\u3002O\u3002\u3000\u3000\u3002>(this.o_O.O_0oO0Oo_O.);
				return this.o_O.O_0oO0Oo_O.;
			}

			// Token: 0x060058D9 RID: 22745 RVA: 0x00230CD8 File Offset: 0x0022EED8
			public o\u3002\u3000\u3000\u3000_\u3000\u3002 <<EMPTY_NAME>>()
			{
				this.o_O.O_0oO0Oo_O. = Foxtable.My.c.b.oo0o__o00O._.<o\u3002\u3000\u3000\u3000_\u3000\u3002>(this.o_O.O_0oO0Oo_O.);
				return this.o_O.O_0oO0Oo_O.;
			}

			// Token: 0x060058DA RID: 22746 RVA: 0x00230CF1 File Offset: 0x0022EEF1
			public O\u3000\u3002\u3002\u3000\u3000\u3000\u3002\u3002\u3002\u3002\u3000 <<EMPTY_NAME>>()
			{
				this.o_O.O_0oO0Oo_O. = Foxtable.My.c.b.oo0o__o00O._.<O\u3000\u3002\u3002\u3000\u3000\u3000\u3002\u3002\u3002\u3002\u3000>(this.o_O.O_0oO0Oo_O.);
				return this.o_O.O_0oO0Oo_O.;
			}

			// Token: 0x060058DB RID: 22747 RVA: 0x00230D0A File Offset: 0x0022EF0A
			public o_\u3000 <<EMPTY_NAME>>()
			{
				this.o_O.O_0oO0Oo_O. = Foxtable.My.c.b.oo0o__o00O._.<o_\u3000>(this.o_O.O_0oO0Oo_O.);
				return this.o_O.O_0oO0Oo_O.;
			}

			// Token: 0x060058DC RID: 22748 RVA: 0x00230D23 File Offset: 0x0022EF23
			public o\u3000\u3002\u3002\u3002\u3000O\u3002_\u3002\u3000 <<EMPTY_NAME>>()
			{
				this.o_O.O_0oO0Oo_O. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000\u3002\u3002\u3002\u3000O\u3002_\u3002\u3000>(this.o_O.O_0oO0Oo_O.);
				return this.o_O.O_0oO0Oo_O.;
			}

			// Token: 0x060058DD RID: 22749 RVA: 0x00230D3C File Offset: 0x0022EF3C
			public o\u3000\u3002\u3000\u3002\u3000\u3002\u3002_\u3000 <<EMPTY_NAME>>()
			{
				this.o_O.O_0oO0Oo_O. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000\u3002\u3000\u3002\u3000\u3002\u3002_\u3000>(this.o_O.O_0oO0Oo_O.);
				return this.o_O.O_0oO0Oo_O.;
			}

			// Token: 0x060058DE RID: 22750 RVA: 0x00230D55 File Offset: 0x0022EF55
			public O\u3000O\u3002 <<EMPTY_NAME>>()
			{
				this.o_O.O_0oO0Oo_O. = Foxtable.My.c.b.oo0o__o00O._.<O\u3000O\u3002>(this.o_O.O_0oO0Oo_O.);
				return this.o_O.O_0oO0Oo_O.;
			}

			// Token: 0x060058DF RID: 22751 RVA: 0x00230D6E File Offset: 0x0022EF6E
			public o\u3002\u3002\u3002\u3000\u3002\u3000 <<EMPTY_NAME>>()
			{
				this.o_O.O_0oO0Oo_O. = Foxtable.My.c.b.oo0o__o00O._.<o\u3002\u3002\u3002\u3000\u3002\u3000>(this.o_O.O_0oO0Oo_O.);
				return this.o_O.O_0oO0Oo_O.;
			}

			// Token: 0x060058E0 RID: 22752 RVA: 0x00230D87 File Offset: 0x0022EF87
			public o\u3000\u3000\u3002\u3002\u3000\u3000_\u3000O\u3000 <<EMPTY_NAME>>()
			{
				this.O_Oo.o. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000\u3000\u3002\u3002\u3000\u3000_\u3000O\u3000>(this.O_Oo.o.);
				return this.O_Oo.o.;
			}

			// Token: 0x060058E1 RID: 22753 RVA: 0x00230DA0 File Offset: 0x0022EFA0
			public O\u3002\u3002\u3000\u3000o\u3000\u3002\u3000\u3002\u3000 <<EMPTY_NAME>>()
			{
				this.O_Oo.o. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002\u3002\u3000\u3000o\u3000\u3002\u3000\u3002\u3000>(this.O_Oo.o.);
				return this.O_Oo.o.;
			}

			// Token: 0x060058E2 RID: 22754 RVA: 0x00230DB9 File Offset: 0x0022EFB9
			public o\u3000\u3002\u3002\u3000\u3002\u3000\u3002\u3000\u3000\u3000 <<EMPTY_NAME>>()
			{
				this.O_Oo.o. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000\u3002\u3002\u3000\u3002\u3000\u3002\u3000\u3000\u3000>(this.O_Oo.o.);
				return this.O_Oo.o.;
			}

			// Token: 0x060058E3 RID: 22755 RVA: 0x00230DD2 File Offset: 0x0022EFD2
			public o\u3000\u3002\u30020\u3002O\u3000\u3000\u3002\u3000\u3000O <<EMPTY_NAME>>()
			{
				this.O_Oo.o. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000\u3002\u30020\u3002O\u3000\u3000\u3002\u3000\u3000O>(this.O_Oo.o.);
				return this.O_Oo.o.;
			}

			// Token: 0x060058E4 RID: 22756 RVA: 0x00230DEB File Offset: 0x0022EFEB
			public oO\u3002\u3000\u3002\u3002\u3002\u3000\u3002\u3000 <<EMPTY_NAME>>()
			{
				this.O_Oo.o. = Foxtable.My.c.b.oo0o__o00O._.<oO\u3002\u3000\u3002\u3002\u3002\u3000\u3002\u3000>(this.O_Oo.o.);
				return this.O_Oo.o.;
			}

			// Token: 0x060058E5 RID: 22757 RVA: 0x00230E04 File Offset: 0x0022F004
			public o\u3002\u3002\u3000\u3002\u3000\u3002\u3000\u3000\u3000 <<EMPTY_NAME>>()
			{
				this.O_Oo.o. = Foxtable.My.c.b.oo0o__o00O._.<o\u3002\u3002\u3000\u3002\u3000\u3002\u3000\u3000\u3000>(this.O_Oo.o.);
				return this.O_Oo.o.;
			}

			// Token: 0x060058E6 RID: 22758 RVA: 0x00230E1D File Offset: 0x0022F01D
			public O\u3002\u3000\u3000\u3002\u3000 <<EMPTY_NAME>>()
			{
				this.O_Oo.o. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002\u3000\u3000\u3002\u3000>(this.O_Oo.o.);
				return this.O_Oo.o.;
			}

			// Token: 0x060058E7 RID: 22759 RVA: 0x00230E36 File Offset: 0x0022F036
			public O\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3002\u3000 <<EMPTY_NAME>>()
			{
				this.O_Oo.o. = Foxtable.My.c.b.oo0o__o00O._.<O\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3002\u3000>(this.O_Oo.o.);
				return this.O_Oo.o.;
			}

			// Token: 0x060058E8 RID: 22760 RVA: 0x00230E4F File Offset: 0x0022F04F
			public o\u3002\u30020\u3002\u3000\u3000\u3000 <<EMPTY_NAME>>()
			{
				this.O_Oo.o. = Foxtable.My.c.b.oo0o__o00O._.<o\u3002\u30020\u3002\u3000\u3000\u3000>(this.O_Oo.o.);
				return this.O_Oo.o.;
			}

			// Token: 0x060058E9 RID: 22761 RVA: 0x00230E68 File Offset: 0x0022F068
			public gg <<EMPTY_NAME>>()
			{
				this.O_Oo.o. = Foxtable.My.c.b.oo0o__o00O._.<gg>(this.O_Oo.o.);
				return this.O_Oo.o.;
			}

			// Token: 0x060058EA RID: 22762 RVA: 0x00230E81 File Offset: 0x0022F081
			public O\u30020\u3002\u3000\u3002\u3000 <<EMPTY_NAME>>()
			{
				this.o.__0o_O. = Foxtable.My.c.b.oo0o__o00O._.<O\u30020\u3002\u3000\u3002\u3000>(this.o.__0o_O.);
				return this.o.__0o_O.;
			}

			// Token: 0x060058EB RID: 22763 RVA: 0x00230E9A File Offset: 0x0022F09A
			public o\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3002 <<EMPTY_NAME>>()
			{
				this.o.__0o_O. = Foxtable.My.c.b.oo0o__o00O._.<o\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3002>(this.o.__0o_O.);
				return this.o.__0o_O.;
			}

			// Token: 0x060058EC RID: 22764 RVA: 0x00230EB3 File Offset: 0x0022F0B3
			public O0\u3000\u3002\u3002\u3000\u3002\u3000 <<EMPTY_NAME>>()
			{
				this.o.__0o_O. = Foxtable.My.c.b.oo0o__o00O._.<O0\u3000\u3002\u3002\u3000\u3002\u3000>(this.o.__0o_O.);
				return this.o.__0o_O.;
			}

			// Token: 0x060058ED RID: 22765 RVA: 0x00230ECC File Offset: 0x0022F0CC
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

			// Token: 0x060058EE RID: 22766 RVA: 0x00230EF1 File Offset: 0x0022F0F1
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

			// Token: 0x060058EF RID: 22767 RVA: 0x00230F16 File Offset: 0x0022F116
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

			// Token: 0x060058F0 RID: 22768 RVA: 0x00230F3B File Offset: 0x0022F13B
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

			// Token: 0x060058F1 RID: 22769 RVA: 0x00230F60 File Offset: 0x0022F160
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

			// Token: 0x060058F2 RID: 22770 RVA: 0x00230F85 File Offset: 0x0022F185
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

			// Token: 0x060058F3 RID: 22771 RVA: 0x00230FAA File Offset: 0x0022F1AA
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

			// Token: 0x060058F4 RID: 22772 RVA: 0x00230FCF File Offset: 0x0022F1CF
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

			// Token: 0x060058F5 RID: 22773 RVA: 0x00230FF4 File Offset: 0x0022F1F4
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

			// Token: 0x060058F6 RID: 22774 RVA: 0x00231019 File Offset: 0x0022F219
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

			// Token: 0x060058F7 RID: 22775 RVA: 0x0023103E File Offset: 0x0022F23E
			public void a(o\u3002\u3000\u3002\u3000\u3002\u3000 A_0)
			{
				if (A_0 != this.a)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<o\u3002\u3000\u3002\u3000\u3002\u3000>(ref this.a);
				}
			}

			// Token: 0x060058F8 RID: 22776 RVA: 0x00231063 File Offset: 0x0022F263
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

			// Token: 0x060058F9 RID: 22777 RVA: 0x00231088 File Offset: 0x0022F288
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

			// Token: 0x060058FA RID: 22778 RVA: 0x002310AD File Offset: 0x0022F2AD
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

			// Token: 0x060058FB RID: 22779 RVA: 0x002310D2 File Offset: 0x0022F2D2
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

			// Token: 0x060058FC RID: 22780 RVA: 0x002310F7 File Offset: 0x0022F2F7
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

			// Token: 0x060058FD RID: 22781 RVA: 0x0023111C File Offset: 0x0022F31C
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

			// Token: 0x060058FE RID: 22782 RVA: 0x00231141 File Offset: 0x0022F341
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

			// Token: 0x060058FF RID: 22783 RVA: 0x00231166 File Offset: 0x0022F366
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

			// Token: 0x06005900 RID: 22784 RVA: 0x0023118B File Offset: 0x0022F38B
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

			// Token: 0x06005901 RID: 22785 RVA: 0x002311B0 File Offset: 0x0022F3B0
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

			// Token: 0x06005902 RID: 22786 RVA: 0x002311D5 File Offset: 0x0022F3D5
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

			// Token: 0x06005903 RID: 22787 RVA: 0x002311FA File Offset: 0x0022F3FA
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

			// Token: 0x06005904 RID: 22788 RVA: 0x0023121F File Offset: 0x0022F41F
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

			// Token: 0x06005905 RID: 22789 RVA: 0x00231244 File Offset: 0x0022F444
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

			// Token: 0x06005906 RID: 22790 RVA: 0x00231269 File Offset: 0x0022F469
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

			// Token: 0x06005907 RID: 22791 RVA: 0x0023128E File Offset: 0x0022F48E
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

			// Token: 0x06005908 RID: 22792 RVA: 0x002312B3 File Offset: 0x0022F4B3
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

			// Token: 0x06005909 RID: 22793 RVA: 0x002312D8 File Offset: 0x0022F4D8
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

			// Token: 0x0600590A RID: 22794 RVA: 0x002312FD File Offset: 0x0022F4FD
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

			// Token: 0x0600590B RID: 22795 RVA: 0x00231322 File Offset: 0x0022F522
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

			// Token: 0x0600590C RID: 22796 RVA: 0x00231347 File Offset: 0x0022F547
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

			// Token: 0x0600590D RID: 22797 RVA: 0x0023136C File Offset: 0x0022F56C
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

			// Token: 0x0600590E RID: 22798 RVA: 0x00231391 File Offset: 0x0022F591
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

			// Token: 0x0600590F RID: 22799 RVA: 0x002313B6 File Offset: 0x0022F5B6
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

			// Token: 0x06005910 RID: 22800 RVA: 0x002313DB File Offset: 0x0022F5DB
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

			// Token: 0x06005911 RID: 22801 RVA: 0x00231400 File Offset: 0x0022F600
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

			// Token: 0x06005912 RID: 22802 RVA: 0x00231425 File Offset: 0x0022F625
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

			// Token: 0x06005913 RID: 22803 RVA: 0x0023144A File Offset: 0x0022F64A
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

			// Token: 0x06005914 RID: 22804 RVA: 0x0023146F File Offset: 0x0022F66F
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

			// Token: 0x06005915 RID: 22805 RVA: 0x00231494 File Offset: 0x0022F694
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

			// Token: 0x06005916 RID: 22806 RVA: 0x002314B9 File Offset: 0x0022F6B9
			public void a(O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002 A_0)
			{
				if (A_0 != this.a)
				{
					if (A_0 != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					this.oOoO.00O.<O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002>(ref this.a);
				}
			}

			// Token: 0x06005917 RID: 22807 RVA: 0x002314DE File Offset: 0x0022F6DE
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

			// Token: 0x06005918 RID: 22808 RVA: 0x00231503 File Offset: 0x0022F703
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

			// Token: 0x06005919 RID: 22809 RVA: 0x00231528 File Offset: 0x0022F728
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

			// Token: 0x0600591A RID: 22810 RVA: 0x0023154D File Offset: 0x0022F74D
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

			// Token: 0x0600591B RID: 22811 RVA: 0x00231572 File Offset: 0x0022F772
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

			// Token: 0x0600591C RID: 22812 RVA: 0x00231597 File Offset: 0x0022F797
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

			// Token: 0x0600591D RID: 22813 RVA: 0x002315BC File Offset: 0x0022F7BC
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

			// Token: 0x0600591E RID: 22814 RVA: 0x002315E1 File Offset: 0x0022F7E1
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

			// Token: 0x0600591F RID: 22815 RVA: 0x00231606 File Offset: 0x0022F806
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

			// Token: 0x06005920 RID: 22816 RVA: 0x0023162B File Offset: 0x0022F82B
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

			// Token: 0x06005921 RID: 22817 RVA: 0x00231650 File Offset: 0x0022F850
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

			// Token: 0x06005922 RID: 22818 RVA: 0x00231675 File Offset: 0x0022F875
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

			// Token: 0x06005923 RID: 22819 RVA: 0x0023169A File Offset: 0x0022F89A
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

			// Token: 0x06005924 RID: 22820 RVA: 0x002316BF File Offset: 0x0022F8BF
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

			// Token: 0x06005925 RID: 22821 RVA: 0x002316E4 File Offset: 0x0022F8E4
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

			// Token: 0x06005926 RID: 22822 RVA: 0x00231709 File Offset: 0x0022F909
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

			// Token: 0x06005927 RID: 22823 RVA: 0x0023172E File Offset: 0x0022F92E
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

			// Token: 0x06005928 RID: 22824 RVA: 0x00231753 File Offset: 0x0022F953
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

			// Token: 0x06005929 RID: 22825 RVA: 0x00231778 File Offset: 0x0022F978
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

			// Token: 0x0600592A RID: 22826 RVA: 0x0023179D File Offset: 0x0022F99D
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

			// Token: 0x0600592B RID: 22827 RVA: 0x002317C2 File Offset: 0x0022F9C2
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

			// Token: 0x0600592C RID: 22828 RVA: 0x002317E7 File Offset: 0x0022F9E7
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

			// Token: 0x0600592D RID: 22829 RVA: 0x0023180C File Offset: 0x0022FA0C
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

			// Token: 0x0600592E RID: 22830 RVA: 0x00231831 File Offset: 0x0022FA31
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

			// Token: 0x0600592F RID: 22831 RVA: 0x00231856 File Offset: 0x0022FA56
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

			// Token: 0x06005930 RID: 22832 RVA: 0x0023187B File Offset: 0x0022FA7B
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

			// Token: 0x06005931 RID: 22833 RVA: 0x002318A0 File Offset: 0x0022FAA0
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

			// Token: 0x06005932 RID: 22834 RVA: 0x002318C5 File Offset: 0x0022FAC5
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

			// Token: 0x06005933 RID: 22835 RVA: 0x002318EA File Offset: 0x0022FAEA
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

			// Token: 0x06005934 RID: 22836 RVA: 0x0023190F File Offset: 0x0022FB0F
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

			// Token: 0x06005935 RID: 22837 RVA: 0x00231934 File Offset: 0x0022FB34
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

			// Token: 0x06005936 RID: 22838 RVA: 0x00231959 File Offset: 0x0022FB59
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

			// Token: 0x06005937 RID: 22839 RVA: 0x0023197E File Offset: 0x0022FB7E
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

			// Token: 0x06005938 RID: 22840 RVA: 0x002319A3 File Offset: 0x0022FBA3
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

			// Token: 0x06005939 RID: 22841 RVA: 0x002319C8 File Offset: 0x0022FBC8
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

			// Token: 0x0600593A RID: 22842 RVA: 0x002319ED File Offset: 0x0022FBED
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

			// Token: 0x0600593B RID: 22843 RVA: 0x00231A12 File Offset: 0x0022FC12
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

			// Token: 0x0600593C RID: 22844 RVA: 0x00231A37 File Offset: 0x0022FC37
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

			// Token: 0x0600593D RID: 22845 RVA: 0x00231A5C File Offset: 0x0022FC5C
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

			// Token: 0x04002273 RID: 8819
			[ThreadStatic]
			private static Hashtable <<EMPTY_NAME>>;

			// Token: 0x04002274 RID: 8820
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o_O_O00O0O_o <<EMPTY_NAME>>;

			// Token: 0x04002275 RID: 8821
			[EditorBrowsable(EditorBrowsableState.Never)]
			public OO0O00o__00 <<EMPTY_NAME>>;

			// Token: 0x04002276 RID: 8822
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o__ <<EMPTY_NAME>>;

			// Token: 0x04002277 RID: 8823
			[EditorBrowsable(EditorBrowsableState.Never)]
			public oo0_ <<EMPTY_NAME>>;

			// Token: 0x04002278 RID: 8824
			[EditorBrowsable(EditorBrowsableState.Never)]
			public g1 <<EMPTY_NAME>>;

			// Token: 0x04002279 RID: 8825
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000\u3000\u3000\u3002\u3002\u3000\u3002\u3002_0 <<EMPTY_NAME>>;

			// Token: 0x0400227A RID: 8826
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3000\u3002\u3000\u3000\u3002\u3002\u3000\u3002\u3002\u3002 <<EMPTY_NAME>>;

			// Token: 0x0400227B RID: 8827
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002\u3000 <<EMPTY_NAME>>;

			// Token: 0x0400227C RID: 8828
			[EditorBrowsable(EditorBrowsableState.Never)]
			public OO_\u3002_\u3002\u3000\u3000\u3002\u3002\u3002 <<EMPTY_NAME>>;

			// Token: 0x0400227D RID: 8829
			[EditorBrowsable(EditorBrowsableState.Never)]
			public OO\u3000\u30020\u30000\u3002O\u3000\u3002\u3000 <<EMPTY_NAME>>;

			// Token: 0x0400227E RID: 8830
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002\u3000\u3002\u3000\u3002\u3000 a;

			// Token: 0x0400227F RID: 8831
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002\u3000\u3000 <<EMPTY_NAME>>;

			// Token: 0x04002280 RID: 8832
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000_\u3000\u3000o <<EMPTY_NAME>>;

			// Token: 0x04002281 RID: 8833
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000\u3002\u3002\u3000\u3000\u3000 <<EMPTY_NAME>>;

			// Token: 0x04002282 RID: 8834
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002\u3000\u3002\u3000\u3000\u3000\u3000 <<EMPTY_NAME>>;

			// Token: 0x04002283 RID: 8835
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u30020\u3000 <<EMPTY_NAME>>;

			// Token: 0x04002284 RID: 8836
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002\u3000\u3000\u3000\u3000\u3000\u3002\u3000\u3002o <<EMPTY_NAME>>;

			// Token: 0x04002285 RID: 8837
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3000o <<EMPTY_NAME>>;

			// Token: 0x04002286 RID: 8838
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000\u3000 <<EMPTY_NAME>>;

			// Token: 0x04002287 RID: 8839
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3000\u3002\u3002 <<EMPTY_NAME>>;

			// Token: 0x04002288 RID: 8840
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000\u3000\u3000\u3002O <<EMPTY_NAME>>;

			// Token: 0x04002289 RID: 8841
			[EditorBrowsable(EditorBrowsableState.Never)]
			public OO\u3002\u3000\u3000 <<EMPTY_NAME>>;

			// Token: 0x0400228A RID: 8842
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3000\u3002\u3002\u3000\u3002\u3002 <<EMPTY_NAME>>;

			// Token: 0x0400228B RID: 8843
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002\u3002\u3000\u3002\u3000\u3002 <<EMPTY_NAME>>;

			// Token: 0x0400228C RID: 8844
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002O\u3000\u3000 <<EMPTY_NAME>>;

			// Token: 0x0400228D RID: 8845
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3000\u3002\u3000\u3002\u3000\u3002 <<EMPTY_NAME>>;

			// Token: 0x0400228E RID: 8846
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000\u3000\u3000\u3002\u3002\u3002\u3000\u3002\u3002\u3002\u3002\u3000 <<EMPTY_NAME>>;

			// Token: 0x0400228F RID: 8847
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O__\u3002\u3002\u3000\u3000\u3002\u3002 <<EMPTY_NAME>>;

			// Token: 0x04002290 RID: 8848
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002\u3000\u3002\u3000 <<EMPTY_NAME>>;

			// Token: 0x04002291 RID: 8849
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002\u3000\u3002\u3002 <<EMPTY_NAME>>;

			// Token: 0x04002292 RID: 8850
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o_\u3002\u3000\u3002\u3000\u3002\u3000\u3000\u3002 <<EMPTY_NAME>>;

			// Token: 0x04002293 RID: 8851
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002\u3002\u3002\u3002\u3000\u3000\u3002\u3002 <<EMPTY_NAME>>;

			// Token: 0x04002294 RID: 8852
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002\u3000\u3000\u3002\u3002\u3002\u3000\u3000\u3002 <<EMPTY_NAME>>;

			// Token: 0x04002295 RID: 8853
			[EditorBrowsable(EditorBrowsableState.Never)]
			public hy <<EMPTY_NAME>>;

			// Token: 0x04002296 RID: 8854
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o_\u3000\u3000\u3000\u3002O\u3002 <<EMPTY_NAME>>;

			// Token: 0x04002297 RID: 8855
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002_\u3002\u3000\u3002\u3000\u3000 <<EMPTY_NAME>>;

			// Token: 0x04002298 RID: 8856
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002\u3000\u3002\u3002\u30020_\u3002 <<EMPTY_NAME>>;

			// Token: 0x04002299 RID: 8857
			[EditorBrowsable(EditorBrowsableState.Never)]
			public ev <<EMPTY_NAME>>;

			// Token: 0x0400229A RID: 8858
			[EditorBrowsable(EditorBrowsableState.Never)]
			public di <<EMPTY_NAME>>;

			// Token: 0x0400229B RID: 8859
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002\u3002\u3002\u3002\u3000 <<EMPTY_NAME>>;

			// Token: 0x0400229C RID: 8860
			[EditorBrowsable(EditorBrowsableState.Never)]
			public ji <<EMPTY_NAME>>;

			// Token: 0x0400229D RID: 8861
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002 a;

			// Token: 0x0400229E RID: 8862
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000\u3000\u3000\u3000\u3002\u3000\u3000 <<EMPTY_NAME>>;

			// Token: 0x0400229F RID: 8863
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3000\u3000 <<EMPTY_NAME>>;

			// Token: 0x040022A0 RID: 8864
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3002\u3002 <<EMPTY_NAME>>;

			// Token: 0x040022A1 RID: 8865
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002\u3002\u3000\u3000\u3002\u3000\u3002\u3000\u3002 <<EMPTY_NAME>>;

			// Token: 0x040022A2 RID: 8866
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000\u3002\u3000 <<EMPTY_NAME>>;

			// Token: 0x040022A3 RID: 8867
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3002\u3002 <<EMPTY_NAME>>;

			// Token: 0x040022A4 RID: 8868
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002\u3000\u3000\u3000\u3000\u3002\u3000\u3000\u3002 <<EMPTY_NAME>>;

			// Token: 0x040022A5 RID: 8869
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000\u3000\u3000\u3000\u3000\u3000O <<EMPTY_NAME>>;

			// Token: 0x040022A6 RID: 8870
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002\u3000\u3000\u3002\u3000\u3002 <<EMPTY_NAME>>;

			// Token: 0x040022A7 RID: 8871
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002\u3002 <<EMPTY_NAME>>;

			// Token: 0x040022A8 RID: 8872
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002\u3000\u3000O\u3002 <<EMPTY_NAME>>;

			// Token: 0x040022A9 RID: 8873
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002\u3002\u3002\u3002\u3000\u3002\u3000_\u3002\u3002 <<EMPTY_NAME>>;

			// Token: 0x040022AA RID: 8874
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002\u3002\u3000\u3000\u3000\u3002\u3000_\u3002\u3002 <<EMPTY_NAME>>;

			// Token: 0x040022AB RID: 8875
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000\u3000\u3000\u3000\u3000\u3000\u3000\u3002\u3000\u3002\u3002 <<EMPTY_NAME>>;

			// Token: 0x040022AC RID: 8876
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002O\u3002_\u3002\u3000\u30020 <<EMPTY_NAME>>;

			// Token: 0x040022AD RID: 8877
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000\u3002\u3002\u3002\u3000\u3000\u3002\u3002\u3002\u3002 <<EMPTY_NAME>>;

			// Token: 0x040022AE RID: 8878
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002\u3000\u3002\u3000\u3000\u3000\u3002\u3000\u3000O\u3000 <<EMPTY_NAME>>;

			// Token: 0x040022AF RID: 8879
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002\u3000\u3002\u3000\u3000\u3000\u3002\u3000\u3002\u3002\u3002 <<EMPTY_NAME>>;

			// Token: 0x040022B0 RID: 8880
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002\u3002O\u3002\u3000\u3000\u3002 <<EMPTY_NAME>>;

			// Token: 0x040022B1 RID: 8881
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002\u3000\u3000\u3000_\u3000\u3002 <<EMPTY_NAME>>;

			// Token: 0x040022B2 RID: 8882
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3000\u3002\u3002\u3000\u3000\u3000\u3002\u3002\u3002\u3002\u3000 <<EMPTY_NAME>>;

			// Token: 0x040022B3 RID: 8883
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o_\u3000 <<EMPTY_NAME>>;

			// Token: 0x040022B4 RID: 8884
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000\u3002\u3002\u3002\u3000O\u3002_\u3002\u3000 <<EMPTY_NAME>>;

			// Token: 0x040022B5 RID: 8885
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000\u3002\u3000\u3002\u3000\u3002\u3002_\u3000 <<EMPTY_NAME>>;

			// Token: 0x040022B6 RID: 8886
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3000O\u3002 <<EMPTY_NAME>>;

			// Token: 0x040022B7 RID: 8887
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002\u3002\u3002\u3000\u3002\u3000 <<EMPTY_NAME>>;

			// Token: 0x040022B8 RID: 8888
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000\u3000\u3002\u3002\u3000\u3000_\u3000O\u3000 <<EMPTY_NAME>>;

			// Token: 0x040022B9 RID: 8889
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002\u3002\u3000\u3000o\u3000\u3002\u3000\u3002\u3000 <<EMPTY_NAME>>;

			// Token: 0x040022BA RID: 8890
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000\u3002\u3002\u3000\u3002\u3000\u3002\u3000\u3000\u3000 <<EMPTY_NAME>>;

			// Token: 0x040022BB RID: 8891
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000\u3002\u30020\u3002O\u3000\u3000\u3002\u3000\u3000O <<EMPTY_NAME>>;

			// Token: 0x040022BC RID: 8892
			[EditorBrowsable(EditorBrowsableState.Never)]
			public oO\u3002\u3000\u3002\u3002\u3002\u3000\u3002\u3000 <<EMPTY_NAME>>;

			// Token: 0x040022BD RID: 8893
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002\u3002\u3000\u3002\u3000\u3002\u3000\u3000\u3000 <<EMPTY_NAME>>;

			// Token: 0x040022BE RID: 8894
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002\u3000\u3000\u3002\u3000 <<EMPTY_NAME>>;

			// Token: 0x040022BF RID: 8895
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3002\u3000 <<EMPTY_NAME>>;

			// Token: 0x040022C0 RID: 8896
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3002\u30020\u3002\u3000\u3000\u3000 <<EMPTY_NAME>>;

			// Token: 0x040022C1 RID: 8897
			[EditorBrowsable(EditorBrowsableState.Never)]
			public gg <<EMPTY_NAME>>;

			// Token: 0x040022C2 RID: 8898
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O\u30020\u3002\u3000\u3002\u3000 <<EMPTY_NAME>>;

			// Token: 0x040022C3 RID: 8899
			[EditorBrowsable(EditorBrowsableState.Never)]
			public o\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3002 <<EMPTY_NAME>>;

			// Token: 0x040022C4 RID: 8900
			[EditorBrowsable(EditorBrowsableState.Never)]
			public O0\u3000\u3002\u3002\u3000\u3002\u3000 <<EMPTY_NAME>>;
		}

		// Token: 0x02000543 RID: 1347
		[MyGroupCollection("System.Web.Services.Protocols.SoapHttpClientProtocol", "Create__Instance__", "Dispose__Instance__", "")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		internal sealed class c
		{
			// Token: 0x0600593E RID: 22846 RVA: 0x00231A81 File Offset: 0x0022FC81
			[EditorBrowsable(EditorBrowsableState.Never)]
			[DebuggerHidden]
			public bool <<EMPTY_NAME>>(object A_0)
			{
				return base.Equals(RuntimeHelpers.GetObjectValue(A_0));
			}

			// Token: 0x0600593F RID: 22847 RVA: 0x00231A8F File Offset: 0x0022FC8F
			[EditorBrowsable(EditorBrowsableState.Never)]
			[DebuggerHidden]
			public int <<EMPTY_NAME>>()
			{
				return base.GetHashCode();
			}

			// Token: 0x06005940 RID: 22848 RVA: 0x00231A97 File Offset: 0x0022FC97
			[DebuggerHidden]
			[EditorBrowsable(EditorBrowsableState.Never)]
			internal Type <<EMPTY_NAME>>()
			{
				return typeof(Foxtable.My.c.c);
			}

			// Token: 0x06005941 RID: 22849 RVA: 0x00231AA3 File Offset: 0x0022FCA3
			[EditorBrowsable(EditorBrowsableState.Never)]
			[DebuggerHidden]
			public string <<EMPTY_NAME>>()
			{
				return base.ToString();
			}

			// Token: 0x06005942 RID: 22850 RVA: 0x00231AAC File Offset: 0x0022FCAC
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

			// Token: 0x06005943 RID: 22851 RVA: 0x00231ACC File Offset: 0x0022FCCC
			[DebuggerHidden]
			private void <<EMPTY_NAME>><a>(ref a A_0)
			{
				A_0 = default(a);
			}

			// Token: 0x06005944 RID: 22852 RVA: 0x00231AD5 File Offset: 0x0022FCD5
			[EditorBrowsable(EditorBrowsableState.Never)]
			[DebuggerHidden]
			public c()
			{
			}
		}

		// Token: 0x02000544 RID: 1348
		[EditorBrowsable(EditorBrowsableState.Never)]
		[ComVisible(false)]
		internal sealed class a<<<EMPTY_NAME>>> where <<EMPTY_NAME>> : new()
		{
			// Token: 0x06005945 RID: 22853 RVA: 0x00231ADD File Offset: 0x0022FCDD
			[DebuggerHidden]
			internal o.__0o_O. <<EMPTY_NAME>>()
			{
				if (Foxtable.My.c<o.__0o_O.>.a.o_._O_00ooo. == null)
				{
					Foxtable.My.c<o.__0o_O.>.a.o_._O_00ooo. = Activator.CreateInstance<o.__0o_O.>();
				}
				return Foxtable.My.c<o.__0o_O.>.a.o_._O_00ooo.;
			}

			// Token: 0x06005946 RID: 22854 RVA: 0x00231AFA File Offset: 0x0022FCFA
			[EditorBrowsable(EditorBrowsableState.Never)]
			[DebuggerHidden]
			public a()
			{
			}

			// Token: 0x040022C5 RID: 8901
			[CompilerGenerated]
			[ThreadStatic]
			private static o.__0o_O. <<EMPTY_NAME>>;
		}
	}
}
