using System;
using System.Runtime.CompilerServices;
using Foxtable.My;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200043E RID: 1086
	internal class o0__O0o__00oo
	{
		// Token: 0x060047A5 RID: 18341 RVA: 0x001D9604 File Offset: 0x001D7804
		public o0__O0o__00oo()
		{
			this.oOO00o0.oOO0oo. = 1;
			this.oo._o. = O_0_O_00_.Oo0o0.o.();
			this.oOO00o0.oOO0oo. = O_0_O_00_.OO__0o_0.O0.();
			this.OO00_.o_. = O_0_O_00_.O_0o0._o.();
		}

		// Token: 0x060047A6 RID: 18342 RVA: 0x001D9634 File Offset: 0x001D7834
		private DateTime <<EMPTY_NAME>>()
		{
			return this.oo._o.;
		}

		// Token: 0x060047A7 RID: 18343 RVA: 0x001D963C File Offset: 0x001D783C
		private void <<EMPTY_NAME>>(DateTime A_0)
		{
			this.oo._o. = A_0;
		}

		// Token: 0x060047A8 RID: 18344 RVA: 0x001D9645 File Offset: 0x001D7845
		private int <<EMPTY_NAME>>()
		{
			return this.oo._o.;
		}

		// Token: 0x060047A9 RID: 18345 RVA: 0x001D964D File Offset: 0x001D784D
		private void <<EMPTY_NAME>>(int A_0)
		{
			this.oo._o. = A_0;
		}

		// Token: 0x060047AA RID: 18346 RVA: 0x001D9658 File Offset: 0x001D7858
		private void <<EMPTY_NAME>>()
		{
			if (DateTime.Compare(DateTime.Today, this.OoO0_0_.o00.()) != 0)
			{
				this.OoO0_0_.o00.(this.OoO0_0_.o00.() + this.oOO00o0.oOO0oo.);
				c.oo0o__o00O._.().Registry.SetValue(this.OO00_.o_., this.oo._o., o__Oo__OOO0_.o__0__.o0o0O_.(DateTime.Today.ToString(), "me", "this"));
				c.oo0o__o00O._.().Registry.SetValue(this.OO00_.o_., this.oOO00o0.oOO0oo., o__Oo__OOO0_.o__0__.o0o0O_.(this.OoO0_0_.o00.().ToString(), "me", "this"));
			}
		}

		// Token: 0x060047AB RID: 18347 RVA: 0x001D96FC File Offset: 0x001D78FC
		private void <<EMPTY_NAME>>()
		{
			object objectValue = RuntimeHelpers.GetObjectValue(c.oo0o__o00O._.().Registry.GetValue(this.OO00_.o_., this.oo._o., ""));
			if (objectValue != null)
			{
				string s = o__Oo__OOO0_.oo00__O0_._oO.(objectValue.ToString(), "me", "this").ToString();
				DateTime a_ = this.OoO0_0_.o00.();
				DateTime.TryParse(s, out a_);
				this.OoO0_0_.o00.(a_);
			}
			objectValue = RuntimeHelpers.GetObjectValue(c.oo0o__o00O._.().Registry.GetValue(this.OO00_.o_., this.oOO00o0.oOO0oo., 1));
			if (objectValue != null)
			{
				string s2 = o__Oo__OOO0_.oo00__O0_._oO.(objectValue.ToString(), "me", "this").ToString();
				int a_2 = this.OoO0_0_.o00.();
				int.TryParse(s2, out a_2);
				this.OoO0_0_.o00.(a_2);
			}
		}

		// Token: 0x060047AC RID: 18348 RVA: 0x001D97BC File Offset: 0x001D79BC
		internal int <<EMPTY_NAME>>()
		{
			this.OoO0_0_.o00.();
			this.OOo.oO.();
			if (this.OoO0_0_.o00.() > 60)
			{
				O00O0_oo_.O0_.O_00.(true);
			}
			return this.OoO0_0_.o00.();
		}

		// Token: 0x060047AD RID: 18349 RVA: 0x001D97E0 File Offset: 0x001D79E0
		internal bool <<EMPTY_NAME>>()
		{
			return this.oo._o.();
		}

		// Token: 0x060047AE RID: 18350 RVA: 0x001D97E8 File Offset: 0x001D79E8
		private bool <<EMPTY_NAME>>()
		{
			int num;
			bool result;
			int num6;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				string text = O_0_O_00_.oO0o._oo0oO.();
				IL_10:
				num2 = 3;
				if (Operators.CompareString(text, "", true) != 0)
				{
					goto IL_27;
				}
				IL_21:
				num2 = 4;
				result = false;
				goto IL_72;
				IL_27:
				num2 = 5;
				string s = O_0_O_00_.OO00o0O.O0.().Substring(0, 4);
				IL_37:
				num2 = 6;
				string s2 = text.Substring(0, 4);
				IL_44:
				num2 = 7;
				int num3;
				int.TryParse(s, out num3);
				IL_50:
				num2 = 8;
				int num4;
				int.TryParse(s2, out num4);
				IL_5C:
				num2 = 9;
				result = (num4 == (num3 + 670673) % 10000);
				IL_72:
				goto IL_E9;
				IL_74:
				int num5 = num6 + 1;
				num6 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
				IL_AA:
				goto IL_DE;
				IL_AC:
				num6 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_BC:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num6 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_AC;
			}
			IL_DE:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_E9:
			if (num6 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x04001D4C RID: 7500
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x04001D4D RID: 7501
		private int <<EMPTY_NAME>>;

		// Token: 0x04001D4E RID: 7502
		private int <<EMPTY_NAME>>;

		// Token: 0x04001D4F RID: 7503
		private string <<EMPTY_NAME>>;

		// Token: 0x04001D50 RID: 7504
		private string <<EMPTY_NAME>>;

		// Token: 0x04001D51 RID: 7505
		private string <<EMPTY_NAME>>;
	}
}
