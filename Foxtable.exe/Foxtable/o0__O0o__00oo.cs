using System;
using System.Runtime.CompilerServices;
using Foxtable.My;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200044F RID: 1103
	internal class o0__O0o__00oo
	{
		// Token: 0x06004A5B RID: 19035 RVA: 0x0020E2C8 File Offset: 0x0020C4C8
		public o0__O0o__00oo()
		{
			this.oOO00o0.oOO0oo. = 1;
			this.oo._o. = O_0_O_00_.Oo0o0.o.();
			this.oOO00o0.oOO0oo. = O_0_O_00_.OO__0o_0.O0.();
			this.OO00_.o_. = O_0_O_00_.O_0o0._o.();
		}

		// Token: 0x06004A5C RID: 19036 RVA: 0x0020E2F8 File Offset: 0x0020C4F8
		private DateTime <<EMPTY_NAME>>()
		{
			return this.oo._o.;
		}

		// Token: 0x06004A5D RID: 19037 RVA: 0x0020E300 File Offset: 0x0020C500
		private void <<EMPTY_NAME>>(DateTime A_0)
		{
			this.oo._o. = A_0;
		}

		// Token: 0x06004A5E RID: 19038 RVA: 0x0020E309 File Offset: 0x0020C509
		private int <<EMPTY_NAME>>()
		{
			return this.oo._o.;
		}

		// Token: 0x06004A5F RID: 19039 RVA: 0x0020E311 File Offset: 0x0020C511
		private void <<EMPTY_NAME>>(int A_0)
		{
			this.oo._o. = A_0;
		}

		// Token: 0x06004A60 RID: 19040 RVA: 0x0020E31C File Offset: 0x0020C51C
		private void <<EMPTY_NAME>>()
		{
			if (DateTime.Compare(DateTime.Today, this.OoO0_0_.o00.()) != 0)
			{
				this.OoO0_0_.o00.(this.OoO0_0_.o00.() + this.oOO00o0.oOO0oo.);
				c.oo0o__o00O._.().Registry.SetValue(this.OO00_.o_., this.oo._o., o__Oo__OOO0_.o__0__.o0o0O_.(DateTime.Today.ToString(), "me", "this"));
				c.oo0o__o00O._.().Registry.SetValue(this.OO00_.o_., this.oOO00o0.oOO0oo., o__Oo__OOO0_.o__0__.o0o0O_.(this.OoO0_0_.o00.().ToString(), "me", "this"));
			}
		}

		// Token: 0x06004A61 RID: 19041 RVA: 0x0020E3C0 File Offset: 0x0020C5C0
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

		// Token: 0x06004A62 RID: 19042 RVA: 0x0020E480 File Offset: 0x0020C680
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

		// Token: 0x06004A63 RID: 19043 RVA: 0x0020E4A4 File Offset: 0x0020C6A4
		internal bool <<EMPTY_NAME>>()
		{
			return this.oo._o.();
		}

		// Token: 0x06004A64 RID: 19044 RVA: 0x0020E4AC File Offset: 0x0020C6AC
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

		// Token: 0x04001E2F RID: 7727
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x04001E30 RID: 7728
		private int <<EMPTY_NAME>>;

		// Token: 0x04001E31 RID: 7729
		private int <<EMPTY_NAME>>;

		// Token: 0x04001E32 RID: 7730
		private string <<EMPTY_NAME>>;

		// Token: 0x04001E33 RID: 7731
		private string <<EMPTY_NAME>>;

		// Token: 0x04001E34 RID: 7732
		private string <<EMPTY_NAME>>;
	}
}
