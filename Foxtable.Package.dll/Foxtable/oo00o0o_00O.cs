using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.WinForm;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003CE RID: 974
	internal class oo00o0o_00O : C1DropDownControl, O_OoO
	{
		// Token: 0x06003E22 RID: 15906 RVA: 0x001AEF87 File Offset: 0x001AD187
		[CompilerGenerated]
		internal virtual System.Windows.Forms.ListBox <<EMPTY_NAME>>()
		{
			return this.ooo_o._0O_0o0.;
		}

		// Token: 0x06003E23 RID: 15907 RVA: 0x001AEF90 File Offset: 0x001AD190
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(System.Windows.Forms.ListBox A_0)
		{
			EventHandler value = new EventHandler(this.O_0OOOoo___o.o.);
			ListControlConvertEventHandler value2 = new ListControlConvertEventHandler(this.o0OoO0O0.O0__0.);
			System.Windows.Forms.ListBox listBox = this.ooo_o._0O_0o0.;
			if (listBox != null)
			{
				listBox.SelectedIndexChanged -= value;
				listBox.Format -= value2;
			}
			this.ooo_o._0O_0o0. = A_0;
			listBox = this.ooo_o._0O_0o0.;
			if (listBox != null)
			{
				listBox.SelectedIndexChanged += value;
				listBox.Format += value2;
			}
		}

		// Token: 0x06003E24 RID: 15908 RVA: 0x001AEFF0 File Offset: 0x001AD1F0
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(oo00o0o_00O.oOO0o0___ A_0)
		{
			oo00o0o_00O.oOO0o0___ oOO0o0___ = this.oo.Oo_.;
			oo00o0o_00O.oOO0o0___ oOO0o0___2;
			do
			{
				oOO0o0___2 = oOO0o0___;
				oo00o0o_00O.oOO0o0___ value = (oo00o0o_00O.oOO0o0___)Delegate.Combine(oOO0o0___2, A_0);
				oOO0o0___ = Interlocked.CompareExchange<oo00o0o_00O.oOO0o0___>(ref this.oo.Oo_., value, oOO0o0___2);
			}
			while (oOO0o0___ != oOO0o0___2);
		}

		// Token: 0x06003E25 RID: 15909 RVA: 0x001AF028 File Offset: 0x001AD228
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(oo00o0o_00O.oOO0o0___ A_0)
		{
			oo00o0o_00O.oOO0o0___ oOO0o0___ = this.oo.Oo_.;
			oo00o0o_00O.oOO0o0___ oOO0o0___2;
			do
			{
				oOO0o0___2 = oOO0o0___;
				oo00o0o_00O.oOO0o0___ value = (oo00o0o_00O.oOO0o0___)Delegate.Remove(oOO0o0___2, A_0);
				oOO0o0___ = Interlocked.CompareExchange<oo00o0o_00O.oOO0o0___>(ref this.oo.Oo_., value, oOO0o0___2);
			}
			while (oOO0o0___ != oOO0o0___2);
		}

		// Token: 0x06003E26 RID: 15910 RVA: 0x001AF060 File Offset: 0x001AD260
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(oo00o0o_00O.O0O_OoOo A_0)
		{
			oo00o0o_00O.O0O_OoOo o0O_OoOo = this.ooo_o._0O_0o0.;
			oo00o0o_00O.O0O_OoOo o0O_OoOo2;
			do
			{
				o0O_OoOo2 = o0O_OoOo;
				oo00o0o_00O.O0O_OoOo value = (oo00o0o_00O.O0O_OoOo)Delegate.Combine(o0O_OoOo2, A_0);
				o0O_OoOo = Interlocked.CompareExchange<oo00o0o_00O.O0O_OoOo>(ref this.ooo_o._0O_0o0., value, o0O_OoOo2);
			}
			while (o0O_OoOo != o0O_OoOo2);
		}

		// Token: 0x06003E27 RID: 15911 RVA: 0x001AF098 File Offset: 0x001AD298
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(oo00o0o_00O.O0O_OoOo A_0)
		{
			oo00o0o_00O.O0O_OoOo o0O_OoOo = this.ooo_o._0O_0o0.;
			oo00o0o_00O.O0O_OoOo o0O_OoOo2;
			do
			{
				o0O_OoOo2 = o0O_OoOo;
				oo00o0o_00O.O0O_OoOo value = (oo00o0o_00O.O0O_OoOo)Delegate.Remove(o0O_OoOo2, A_0);
				o0O_OoOo = Interlocked.CompareExchange<oo00o0o_00O.O0O_OoOo>(ref this.ooo_o._0O_0o0., value, o0O_OoOo2);
			}
			while (o0O_OoOo != o0O_OoOo2);
		}

		// Token: 0x06003E28 RID: 15912 RVA: 0x001AF0D0 File Offset: 0x001AD2D0
		internal oo00o0o_00O()
		{
			base.DropDownClosed += this.Ooo._OO0oo0_0o.;
			base.DropDownOpened += this.O_O000_.o00_.;
			base.Enter += this.o.O__O_.;
			base.FontChanged += this.ooOO_00___O.o.;
			base.GotFocus += this.Ooo.oO0_O_.;
			base.KeyDown += this.o0OoO0O0.O0__0.;
			base.KeyPress += this.o0OoO0O0.O0__0.;
			base.Validated += this.Ooo._OO0oo0_0o.;
			this.ooo_o._0O_0o0. = BooleanEnum.Default;
			this.o0.O0__O. = true;
			this.OO0.o_0OO_0_. = 11;
			this.o_o_._OOo0O0oo. = -1;
			this.ShowUpDownButtons = false;
			this.ooo_o._0O_0o0. = new o\u3002\u3002\u3002\u3002\u3000();
			this.o.__O0.(this.ooo_o._0O_0o0..O_O0.0.());
			this.DropDownForm = this.ooo_o._0O_0o0.;
			this.o.O0.().Font = this.Font;
			base.VisualStyle = VisualStyle.Custom;
			Main.O0.oOO00..o_._OO.(new object[]
			{
				this
			});
			base.EmptyAsNull = true;
			base.MaskInfo.ShowLiterals = ShowLiteralsEnum.WhenPrevFilled;
			base.MaskInfo.AutoTabWhenFilled = true;
			base.MaskInfo.EmptyAsNull = true;
			base.ErrorInfo.ShowErrorMessage = false;
			base.AutoSize = false;
			base.VerticalAlign = VerticalAlignEnum.Middle;
			base.Padding = new Padding(1, 2, 1, 1);
			this.DateTimeInput = false;
			this.NumericInput = false;
			base.ExitOnLeftRightKey = ExitOnLeftRightKey.Both;
			base.ExitOnLastChar = true;
		}

		// Token: 0x06003E29 RID: 15913 RVA: 0x001AF25B File Offset: 0x001AD45B
		protected virtual void <<EMPTY_NAME>>(ref Message A_0)
		{
			if (A_0.Msg != 770 || this.Ooo.oO0_O_.())
			{
				base.WndProc(ref A_0);
			}
		}

		// Token: 0x06003E2A RID: 15914 RVA: 0x001AF27C File Offset: 0x001AD47C
		static oo00o0o_00O()
		{
			int num;
			int num11;
			object obj;
			try
			{
				IL_2E:
				ProjectData.ClearProjectError();
				num = 1;
				IL_35:
				int num2 = 2;
				int num3 = 512;
				IL_3D:
				num2 = 3;
				int num4 = 8;
				IL_42:
				num2 = 4;
				string text = "";
				IL_4B:
				num2 = 5;
				int num5 = num3;
				IL_50:
				num2 = 6;
				int num6 = 1;
				for (;;)
				{
					IL_A6:
					num2 = 8;
					if (num5 == 0)
					{
						break;
					}
					IL_57:
					num2 = 9;
					int num7 = (int)Math.Round((double)num5 % Math.Pow((double)num4, (double)num6));
					IL_71:
					num2 = 10;
					text = Conversions.ToString((double)num7 / Math.Pow((double)num4, (double)(num6 - 1))) + text;
					IL_93:
					num2 = 11;
					num5 -= num7;
					IL_9D:
					num2 = 12;
					num6++;
				}
				IL_AC:
				num2 = 14;
				num5 = 0;
				IL_B2:
				num2 = 15;
				foreach (char @string in text)
				{
					IL_C9:
					num2 = 16;
					num5 += Strings.Asc(@string);
					IL_D8:
					num2 = 17;
				}
				IL_EC:
				num2 = 18;
				double num8 = 1024.0;
				IL_FA:
				num2 = 19;
				double num9 = 500.0;
				IL_108:
				num2 = 20;
				string text3 = Conversions.ToString(Math.Floor(num8 / num9)) + ".";
				for (;;)
				{
					IL_157:
					num2 = 22;
					if (text3.Length >= 100)
					{
						break;
					}
					IL_128:
					num2 = 23;
					num8 = num8 % num9 * 10.0;
					IL_13C:
					num2 = 24;
					text3 += Conversions.ToString(Math.Floor(num8 / num9));
				}
				IL_165:
				num2 = 26;
				num5 = 0;
				IL_16B:
				num2 = 27;
				foreach (char string2 in text3)
				{
					IL_182:
					num2 = 28;
					num5 += Strings.Asc(string2);
					IL_191:
					num2 = 29;
				}
				IL_1A5:
				num2 = 30;
				if (O00O0_oo_.O_._0o_Oo0.().Relations.Count == 0)
				{
					goto IL_315;
				}
				IL_1BC:
				num2 = 32;
				if (Operators.CompareString(oo00o0o_00O.O_O._0__O0o., OO_00oOO.ProjectFile, true) == 0)
				{
					goto IL_315;
				}
				IL_1D4:
				num2 = 34;
				oo00o0o_00O.O_O._0__O0o. = OO_00oOO.ProjectFile;
				IL_1E1:
				num2 = 35;
				oo00o0o_00O.O.O_O_o00. = oo00o0o_00O.o_o_._OOo0O0oo. + "ProjectIdentify" + oo00o0o_00O.oo0.__0oo.;
				IL_1FD:
				num2 = 36;
				oo00o0o_00O.oo.Oo_. = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()].Rows.Find(new object[]
				{
					oo00o0o_00O.O.O_O_o00.,
					oo00o0o_00O.O.O_O_o00.
				});
				IL_239:
				num2 = 37;
				if (oo00o0o_00O.oo.Oo_. == null || oo00o0o_00O.oo.Oo_..IsNull("Config"))
				{
					goto IL_315;
				}
				IL_25A:
				num2 = 38;
				string text5 = o__Oo__OOO0_.oo00__O0_._oO.(oo00o0o_00O.oo.Oo_.["Config"].ToString(), O_0_O_00_.oO0o._oo0oO.(O00O0_oo_.O.oO__o.()), o__Oo__OOO0_.MD5Encrypt(O00O0_oo_.O.oO__o.()));
				IL_28C:
				num2 = 39;
				oo00o0o_00O.OO0.o_0OO_0_. = text5.Substring(0, text5.IndexOf("|"));
				IL_2A8:
				num2 = 40;
				oo00o0o_00O.OoOO.O_. = text5.Substring(text5.IndexOf("|") + 1);
				IL_2C5:
				num2 = 41;
				if (Operators.CompareString(OooOOo.Oo00o_.0.(oo00o0o_00O.OoOO.O_..Substring(0, oo00o0o_00O.oo0.__0oo. * 4), OooOOo.O0Ooo_.0O_oo0.(oo00o0o_00O.OO0.o_0OO_0_.)), oo00o0o_00O.OoOO.O_..Substring(oo00o0o_00O.oo0.__0oo. * 4, 4), true) == 0)
				{
					goto IL_315;
				}
				IL_303:
				num2 = 42;
				O00O0_oo_.O_._0o_Oo0.().Relations.Clear();
				IL_315:
				goto IL_413;
				IL_31A:
				int num10 = num11 + 1;
				num11 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num10);
				IL_3D4:
				goto IL_408;
				IL_3D6:
				num11 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_3E6:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num11 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_3D6;
			}
			IL_408:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_413:
			if (num11 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003E2B RID: 15915 RVA: 0x001AF6C0 File Offset: 0x001AD8C0
		public BooleanEnum <<EMPTY_NAME>>()
		{
			return this.ooo_o._0O_0o0.;
		}

		// Token: 0x06003E2C RID: 15916 RVA: 0x001AF6C8 File Offset: 0x001AD8C8
		public void <<EMPTY_NAME>>(BooleanEnum A_0)
		{
			this.ooo_o._0O_0o0. = A_0;
			oooO0.O_0.Oo_00.(this, this.o.O0.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06003E2D RID: 15917 RVA: 0x001AF6E9 File Offset: 0x001AD8E9
		public bool <<EMPTY_NAME>>()
		{
			return this.o0.O0__O.;
		}

		// Token: 0x06003E2E RID: 15918 RVA: 0x001AF6F1 File Offset: 0x001AD8F1
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.o0.O0__O. = A_0;
		}

		// Token: 0x06003E2F RID: 15919 RVA: 0x001AF6FA File Offset: 0x001AD8FA
		public System.Windows.Forms.ListBox.ObjectCollection <<EMPTY_NAME>>()
		{
			return this.o.O0.().Items;
		}

		// Token: 0x06003E30 RID: 15920 RVA: 0x001AF707 File Offset: 0x001AD907
		public string <<EMPTY_NAME>>()
		{
			return this.o.O0.().DisplayMember;
		}

		// Token: 0x06003E31 RID: 15921 RVA: 0x001AF714 File Offset: 0x001AD914
		public void <<EMPTY_NAME>>(string A_0)
		{
			this.o.O0.().DisplayMember = A_0;
		}

		// Token: 0x06003E32 RID: 15922 RVA: 0x001AF722 File Offset: 0x001AD922
		public string <<EMPTY_NAME>>()
		{
			return this.o.O0.().ValueMember;
		}

		// Token: 0x06003E33 RID: 15923 RVA: 0x001AF72F File Offset: 0x001AD92F
		public void <<EMPTY_NAME>>(string A_0)
		{
			this.o.O0.().ValueMember = A_0;
		}

		// Token: 0x06003E34 RID: 15924 RVA: 0x001AF73D File Offset: 0x001AD93D
		public object <<EMPTY_NAME>>()
		{
			return this.o.O0.().DataSource;
		}

		// Token: 0x06003E35 RID: 15925 RVA: 0x001AF74C File Offset: 0x001AD94C
		public void <<EMPTY_NAME>>(object A_0)
		{
			string a_ = this.Ooo._OO0oo0_0o.();
			this.o.O0.().DataSource = RuntimeHelpers.GetObjectValue(A_0);
			this.O0.ooo.(a_);
		}

		// Token: 0x06003E36 RID: 15926 RVA: 0x001AF778 File Offset: 0x001AD978
		public bool <<EMPTY_NAME>>()
		{
			return this.o.O0.().MultiColumn;
		}

		// Token: 0x06003E37 RID: 15927 RVA: 0x001AF785 File Offset: 0x001AD985
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.o.O0.().MultiColumn = A_0;
		}

		// Token: 0x06003E38 RID: 15928 RVA: 0x001AF793 File Offset: 0x001AD993
		public int <<EMPTY_NAME>>()
		{
			return this.o.O0.().ColumnWidth;
		}

		// Token: 0x06003E39 RID: 15929 RVA: 0x001AF7A0 File Offset: 0x001AD9A0
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.o.O0.().ColumnWidth = A_0;
		}

		// Token: 0x06003E3A RID: 15930 RVA: 0x001AF7AE File Offset: 0x001AD9AE
		public int <<EMPTY_NAME>>()
		{
			return this.ooo_o._0O_0o0.;
		}

		// Token: 0x06003E3B RID: 15931 RVA: 0x001AF7B6 File Offset: 0x001AD9B6
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.ooo_o._0O_0o0. = A_0;
		}

		// Token: 0x06003E3C RID: 15932 RVA: 0x001AF7BF File Offset: 0x001AD9BF
		public int <<EMPTY_NAME>>()
		{
			return this.o__0.0Oo.;
		}

		// Token: 0x06003E3D RID: 15933 RVA: 0x001AF7C7 File Offset: 0x001AD9C7
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.o__0.0Oo. = A_0;
		}

		// Token: 0x06003E3E RID: 15934 RVA: 0x001AF7D0 File Offset: 0x001AD9D0
		public int <<EMPTY_NAME>>()
		{
			return this.OO0.o_0OO_0_.;
		}

		// Token: 0x06003E3F RID: 15935 RVA: 0x001AF7D8 File Offset: 0x001AD9D8
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.OO0.o_0OO_0_. = A_0;
		}

		// Token: 0x06003E40 RID: 15936 RVA: 0x001AF7E4 File Offset: 0x001AD9E4
		private void <<EMPTY_NAME>>(object A_0, DropDownClosedEventArgs A_1)
		{
			if (this.DropDownForm != this.ooo_o._0O_0o0.)
			{
				this.DropDownForm = this.ooo_o._0O_0o0.;
			}
			if (this.ooOO_00___O.o.() != null & this.OoOO.O_.)
			{
				this.OoOO.O_. = false;
				((DataView)this.ooOO_00___O.o.()).RowFilter = this.ooo_o._0O_0o0.;
			}
			if (this.o_o_._OOo0O0oo. != this.o.O0.().SelectedIndex && base.UpdateValueWithCurrentText() && base.DataBindings.Count > 0)
			{
				base.DataBindings[0].WriteValue();
			}
		}

		// Token: 0x06003E41 RID: 15937 RVA: 0x001AF874 File Offset: 0x001ADA74
		internal void <<EMPTY_NAME>>()
		{
			if (this.DropDownForm == this.ooo_o._0O_0o0.)
			{
				this.o_o_._OOo0O0oo. = true;
				if (this.Value == null)
				{
					this.o.O0.().SelectedIndex = -1;
				}
				else if (this.o.O0.().DataSource == null)
				{
					this.o.O0.().SelectedIndex = this.o.O0.().FindStringExact(this.Value.ToString());
				}
				else
				{
					this.o.O0.().SelectedIndex = ((DataView)this.o.O0.().DataSource).Find(RuntimeHelpers.GetObjectValue(this.Value));
				}
				this.o_o_._OOo0O0oo. = false;
				if (this.O___0.O00.() > 0)
				{
					this.ooo_o._0O_0o0..Width = Math.Max(60, this.O___0.O00.());
				}
				else
				{
					this.ooo_o._0O_0o0..Width = Math.Max(60, base.Width);
				}
				int num = Math.Min(this.O.o_O_.(), Math.Max(1, this.o.O0.().Items.Count));
				if (this.Ooo._OO0oo0_0o.() > 0)
				{
					num = Math.Min(num, (int)Convert.ToInt16(Math.Floor((double)(this.Ooo._OO0oo0_0o.() - 4) / (double)this.o.O0.().ItemHeight)));
				}
				num = Math.Max(1, Math.Min(num, this.o.O0.().Items.Count));
				this.ooo_o._0O_0o0..O_O0.0.().Height = this.ooo_o._0O_0o0..O_O0.0.().ItemHeight * num + 4;
				this.ooo_o._0O_0o0..Height = this.ooo_o._0O_0o0..O_O0.0.().Height;
				this.o_o_._OOo0O0oo. = this.o.O0.().SelectedIndex;
			}
		}

		// Token: 0x06003E42 RID: 15938 RVA: 0x001AFA0B File Offset: 0x001ADC0B
		internal int <<EMPTY_NAME>>()
		{
			return this.ooo_o._0O_0o0..O_O0.0.();
		}

		// Token: 0x06003E43 RID: 15939 RVA: 0x001AFA18 File Offset: 0x001ADC18
		internal void <<EMPTY_NAME>>(int A_0)
		{
			this.ooo_o._0O_0o0..o_.0oooooO0O0_.(A_0);
		}

		// Token: 0x06003E44 RID: 15940 RVA: 0x001AFA28 File Offset: 0x001ADC28
		public int <<EMPTY_NAME>>()
		{
			int result;
			if (base.DroppedDown || this.ooo_o._0O_0o0..Visible)
			{
				result = this.o.O0.().SelectedIndex;
			}
			else if (this.Value == null)
			{
				result = -1;
			}
			else if (this.ooOO_00___O.o.() == null)
			{
				result = this.o.O0.().IndexOf(RuntimeHelpers.GetObjectValue(this.Value));
			}
			else
			{
				result = ((DataView)this.ooOO_00___O.o.()).Find(RuntimeHelpers.GetObjectValue(this.Value));
			}
			return result;
		}

		// Token: 0x06003E45 RID: 15941 RVA: 0x001AFAA4 File Offset: 0x001ADCA4
		public void <<EMPTY_NAME>>(int A_0)
		{
			if (base.DroppedDown)
			{
				this.o.O0.().SelectedIndex = A_0;
				return;
			}
			if (A_0 == -1)
			{
				this.Value = null;
				return;
			}
			if (this.o.O0.().DataSource == null)
			{
				this.Value = RuntimeHelpers.GetObjectValue(this.o.O0.().Items[A_0]);
				return;
			}
			this.Value = RuntimeHelpers.GetObjectValue(((DataView)this.ooOO_00___O.o.())[A_0][this.O__._Oo00_.()]);
		}

		// Token: 0x06003E46 RID: 15942 RVA: 0x001AFB24 File Offset: 0x001ADD24
		public object <<EMPTY_NAME>>()
		{
			object result;
			if (base.DroppedDown || this.ooo_o._0O_0o0..Visible)
			{
				if (this.o.O0.().SelectedIndex == -1)
				{
					result = null;
				}
				else if (this.ooOO_00___O.o.() == null)
				{
					result = this.o.O0.().SelectedItem;
				}
				else
				{
					result = new DataRow(((DataRowView)this.o.O0.().SelectedItem).Row);
				}
			}
			else if (this.Value == null)
			{
				result = null;
			}
			else if (this.ooOO_00___O.o.() == null)
			{
				if (this.o.O0.().Contains(RuntimeHelpers.GetObjectValue(this.Value)))
				{
					result = this.Value;
				}
				else
				{
					result = null;
				}
			}
			else
			{
				int num = ((DataView)this.ooOO_00___O.o.()).Find(RuntimeHelpers.GetObjectValue(this.Value));
				if (num >= 0)
				{
					result = new DataRow(((DataView)this.ooOO_00___O.o.())[num].Row);
				}
				else
				{
					result = null;
				}
			}
			return result;
		}

		// Token: 0x06003E47 RID: 15943 RVA: 0x001AFC0C File Offset: 0x001ADE0C
		public void <<EMPTY_NAME>>(object A_0)
		{
			if (base.DroppedDown)
			{
				if (A_0 == null)
				{
					this.o.O0.().SelectedIndex = -1;
					return;
				}
				if (this.ooOO_00___O.o.() != null)
				{
					DataRow dataRow = (DataRow)A_0;
					int num = ((DataView)this.ooOO_00___O.o.()).Find(RuntimeHelpers.GetObjectValue(dataRow[this.O__._Oo00_.()]));
					if (num >= 0)
					{
						this.oO.0o0.(num);
					}
					return;
				}
				if (this.o.O0.().Contains(RuntimeHelpers.GetObjectValue(A_0)))
				{
					this.o.O0.().SelectedIndex = this.o.O0.().IndexOf(RuntimeHelpers.GetObjectValue(A_0));
					return;
				}
			}
			else
			{
				if (A_0 == null)
				{
					this.Value = null;
					return;
				}
				if (this.ooOO_00___O.o.() == null)
				{
					if (this.o.O0.().Contains(RuntimeHelpers.GetObjectValue(A_0)))
					{
						this.Value = RuntimeHelpers.GetObjectValue(A_0);
						return;
					}
				}
				else
				{
					DataRow dataRow2 = (DataRow)A_0;
					if (((DataView)this.ooOO_00___O.o.()).Find(RuntimeHelpers.GetObjectValue(dataRow2[this.O__._Oo00_.()])) >= 0)
					{
						this.Value = RuntimeHelpers.GetObjectValue(dataRow2[this.O__._Oo00_.()]);
					}
				}
			}
		}

		// Token: 0x06003E48 RID: 15944 RVA: 0x001AFD20 File Offset: 0x001ADF20
		public object <<EMPTY_NAME>>()
		{
			object result;
			if (this.ooOO_00___O.o.() == null)
			{
				result = this.O__._Oo00_.();
			}
			else
			{
				object objectValue = RuntimeHelpers.GetObjectValue(this.O__._Oo00_.());
				if (objectValue == null)
				{
					result = null;
				}
				else
				{
					result = ((DataRow)objectValue)[this.O__._Oo00_.()];
				}
			}
			return result;
		}

		// Token: 0x06003E49 RID: 15945 RVA: 0x001AFD64 File Offset: 0x001ADF64
		public void <<EMPTY_NAME>>(object A_0)
		{
			if (A_0 != null && this.ooOO_00___O.o.() != null)
			{
				int num = ((DataView)this.ooOO_00___O.o.()).Find(RuntimeHelpers.GetObjectValue(A_0));
				if (num >= 0)
				{
					A_0 = new DataRow(((DataView)this.ooOO_00___O.o.())[num].Row);
				}
				else
				{
					A_0 = null;
				}
			}
			this.o.O0OoO0.(RuntimeHelpers.GetObjectValue(A_0));
		}

		// Token: 0x06003E4A RID: 15946 RVA: 0x001AFDC7 File Offset: 0x001ADFC7
		public bool <<EMPTY_NAME>>()
		{
			return this.o.O0.().FormattingEnabled;
		}

		// Token: 0x06003E4B RID: 15947 RVA: 0x001AFDD4 File Offset: 0x001ADFD4
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.o.O0.().FormattingEnabled = A_0;
		}

		// Token: 0x06003E4C RID: 15948 RVA: 0x001AFDE2 File Offset: 0x001ADFE2
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o.O0OoO0.();
			if (this.DropDownForm != null)
			{
				this.DropDownForm.Owner = null;
			}
		}

		// Token: 0x06003E4D RID: 15949 RVA: 0x001AFE00 File Offset: 0x001AE000
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			oooO0.O_0.Oo_00.(this, this.o.O0.());
			base.ReadOnly = base.ReadOnly;
			if (base.ReadOnly)
			{
				if (Operators.CompareString(base.DisplayFormat.CustomFormat, "", true) > 0 && this.DataType == typeof(DateTime))
				{
					base.DisplayFormat.FormatType = FormatTypeEnum.CustomFormat;
					return;
				}
				base.DisplayFormat.FormatType = FormatTypeEnum.DefaultFormat;
				return;
			}
			else
			{
				if (Operators.CompareString(base.DisplayFormat.CustomFormat, "", true) > 0 && this.DataType == typeof(DateTime))
				{
					base.EditFormat.FormatType = FormatTypeEnum.CustomFormat;
					base.EditFormat.CustomFormat = base.DisplayFormat.CustomFormat;
					return;
				}
				base.EditFormat.FormatType = FormatTypeEnum.DefaultFormat;
				base.EditFormat.CustomFormat = "";
				return;
			}
		}

		// Token: 0x06003E4E RID: 15950 RVA: 0x001AFEDC File Offset: 0x001AE0DC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o.O0.().Font = this.Font;
		}

		// Token: 0x06003E4F RID: 15951 RVA: 0x001AFEF0 File Offset: 0x001AE0F0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (base.DataBindings.Count > 0 && base.DataBindings[0].BindingManagerBase.Count == 0)
			{
				base.ReadOnly = true;
				return;
			}
			oooO0.O_0.Oo_00.(this, this.o.O0.());
			base.ReadOnly = base.ReadOnly;
			this.o.O0OoO0.();
			if (this.OoO0o0O.o__.)
			{
				this.OO_o.oo0.();
			}
		}

		// Token: 0x06003E50 RID: 15952 RVA: 0x001AFF58 File Offset: 0x001AE158
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			if (A_1.KeyCode == Keys.Space && (Operators.CompareString(this.Text, "", true) == 0 || !this.Ooo.oO0_O_.()) && !base.DroppedDown)
			{
				A_1.Handled = true;
				A_1.SuppressKeyPress = true;
				this.OpenDropDown();
				this.ooo_o._0O_0o0..Focus();
				SendKeys.Send("{DOWN}");
				if (this.ooo_o._0O_0o0..O_O0.0.().Items.Count > 0)
				{
					this.ooo_o._0O_0o0..O_O0.0.().SelectedIndex = 0;
					return;
				}
			}
			else
			{
				if (!this.Ooo.oO0_O_.() && A_1.KeyCode == Keys.Delete)
				{
					A_1.Handled = true;
					A_1.SuppressKeyPress = true;
					return;
				}
				if (A_1.Control && A_1.KeyCode == Keys.Return)
				{
					A_1.Handled = true;
					A_1.SuppressKeyPress = true;
					this.SelectedText = "";
					if (Operators.CompareString(this.Text, "", true) == 0)
					{
						this.OpenDropDown();
						return;
					}
					if (A_1.Shift)
					{
						this.OO_o.oo0.();
					}
					if (this.ooOO_00___O.o.() != null)
					{
						DataView dataView = (DataView)this.ooOO_00___O.o.();
						this.OoOO.O_. = true;
						this.ooo_o._0O_0o0. = dataView.RowFilter;
						if (Operators.CompareString(this.ooo_o._0O_0o0., "", true) > 0)
						{
							dataView.RowFilter = string.Concat(new string[]
							{
								this.ooo_o._0O_0o0.,
								" And [",
								this.O__._Oo00_.(),
								"] Like '*",
								this.Text,
								"*'"
							});
						}
						else
						{
							dataView.RowFilter = string.Concat(new string[]
							{
								"[",
								this.O__._Oo00_.(),
								"] Like '*",
								this.Text,
								"*'"
							});
						}
						if (dataView.Count == 0)
						{
							this.OoOO.O_. = false;
							dataView.RowFilter = this.ooo_o._0O_0o0.;
							this.ooo_o._0O_0o0. = "";
						}
						this.OpenDropDown();
						if (this.DropDownForm != null)
						{
							o\u3002\u3002\u3002\u3002\u3000 o_u3002_u3002_u3002_u3002_u = (o\u3002\u3002\u3002\u3002\u3000)this.DropDownForm;
							o_u3002_u3002_u3002_u3002_u.O_O0.0.().Select();
							if (o_u3002_u3002_u3002_u3002_u.O_O0.0.().SelectedIndex < 0 && o_u3002_u3002_u3002_u3002_u.O_O0.0.().Items.Count > 0)
							{
								o_u3002_u3002_u3002_u3002_u.O_O0.0.().SelectedIndex = 0;
							}
							return;
						}
					}
					else if (this.o.O0.() != null)
					{
						List<string> list = new List<string>();
						try
						{
							foreach (object value in this.o.O0.())
							{
								string text = Conversions.ToString(value);
								if (text.IndexOf(this.Text, StringComparison.CurrentCultureIgnoreCase) >= 0)
								{
									list.Add(text);
								}
							}
						}
						finally
						{
							IEnumerator enumerator;
							if (enumerator is IDisposable)
							{
								(enumerator as IDisposable).Dispose();
							}
						}
						if (list.Count > 1 || (list.Count == 1 && Operators.CompareString(this.Text, list[0], true) != 0))
						{
							o\u3002\u3002\u3002\u3002\u3000 o_u3002_u3002_u3002_u3002_u2 = new o\u3002\u3002\u3002\u3002\u3000();
							o_u3002_u3002_u3002_u3002_u2.O_O0.0.().Items.AddRange(list.ToArray());
							o_u3002_u3002_u3002_u3002_u2.O_O0.0.().Font = this.Font;
							this.ooo_o._0O_0o0..O_O0.0.().SelectedIndex = 0;
							if (this.O___0.O00.() > 0)
							{
								o_u3002_u3002_u3002_u3002_u2.Width = Math.Max(60, this.O___0.O00.());
							}
							else
							{
								o_u3002_u3002_u3002_u3002_u2.Width = Math.Max(60, base.Width);
							}
							o_u3002_u3002_u3002_u3002_u2.O_O0.0.().Height = Math.Min(this.O.o_O_.(), list.Count) * this.ooo_o._0O_0o0..O_O0.0.().ItemHeight + 4;
							o_u3002_u3002_u3002_u3002_u2.Height = o_u3002_u3002_u3002_u3002_u2.O_O0.0.().Height;
							this.DropDownForm = o_u3002_u3002_u3002_u3002_u2;
						}
						this.OpenDropDown();
						if (this.DropDownForm != null)
						{
							o\u3002\u3002\u3002\u3002\u3000 o_u3002_u3002_u3002_u3002_u3 = (o\u3002\u3002\u3002\u3002\u3000)this.DropDownForm;
							o_u3002_u3002_u3002_u3002_u3.O_O0.0.().Select();
							if (o_u3002_u3002_u3002_u3002_u3.O_O0.0.().SelectedIndex < 0 && o_u3002_u3002_u3002_u3002_u3.O_O0.0.().Items.Count > 0)
							{
								o_u3002_u3002_u3002_u3002_u3.O_O0.0.().SelectedIndex = 0;
							}
						}
					}
				}
			}
		}

		// Token: 0x06003E51 RID: 15953 RVA: 0x001B035C File Offset: 0x001AE55C
		private void <<EMPTY_NAME>>(object A_0, KeyPressEventArgs A_1)
		{
			if (!this.Ooo.oO0_O_.())
			{
				A_1.Handled = true;
				A_1.KeyChar = '\0';
				return;
			}
			if (this.OoO0o0O.o__.)
			{
				this.OO_o.oo0.();
			}
		}

		// Token: 0x17000D99 RID: 3481
		// (get) Token: 0x06003E52 RID: 15954 RVA: 0x001B0384 File Offset: 0x001AE584
		// (set) Token: 0x06003E53 RID: 15955 RVA: 0x001B03AA File Offset: 0x001AE5AA
		public new object Value
		{
			get
			{
				object result;
				if (base.Value == DBNull.Value)
				{
					result = null;
				}
				else
				{
					result = base.Value;
				}
				return result;
			}
			set
			{
				base.Value = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x06003E54 RID: 15956 RVA: 0x001B03B8 File Offset: 0x001AE5B8
		private void <<EMPTY_NAME>>()
		{
			if (base.AutoCompleteMode != AutoCompleteMode.None)
			{
				List<string> list = new List<string>();
				base.AutoCompleteCustomSource.Clear();
				if (this.ooOO_00___O.o.() != null)
				{
					DataView dataView = (DataView)this.ooOO_00___O.o.();
					int num = dataView.Count - 1;
					for (int i = 0; i <= num; i++)
					{
						if (!dataView[i].Row.IsNull(this.O__._Oo00_.()))
						{
							list.Add(dataView[i][this.O__._Oo00_.()].ToString());
						}
					}
				}
				else
				{
					try
					{
						foreach (object value in this.o.O0.())
						{
							string item = Conversions.ToString(value);
							list.Add(item);
						}
					}
					finally
					{
						IEnumerator enumerator;
						if (enumerator is IDisposable)
						{
							(enumerator as IDisposable).Dispose();
						}
					}
				}
				base.AutoCompleteCustomSource.AddRange(list.ToArray());
				this.OoO0o0O.o__. = false;
			}
		}

		// Token: 0x06003E55 RID: 15957 RVA: 0x001B04B4 File Offset: 0x001AE6B4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (!this.o_o_._OOo0O0oo.)
			{
				oo00o0o_00O.oOO0o0___ oOO0o0___ = this.oo.Oo_.;
				if (oOO0o0___ != null)
				{
					oOO0o0___(this, A_1);
				}
			}
		}

		// Token: 0x06003E56 RID: 15958 RVA: 0x001B04DC File Offset: 0x001AE6DC
		private void <<EMPTY_NAME>>(object A_0, ListControlConvertEventArgs A_1)
		{
			oo00o0o_00O.O0O_OoOo o0O_OoOo = this.ooo_o._0O_0o0.;
			if (o0O_OoOo != null)
			{
				o0O_OoOo(this, A_1);
			}
		}

		// Token: 0x06003E57 RID: 15959 RVA: 0x001B04FB File Offset: 0x001AE6FB
		public void <<EMPTY_NAME>>()
		{
			oooO0.O_0.Oo_00.(this, this.o.O0.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06003E58 RID: 15960 RVA: 0x001B0518 File Offset: 0x001AE718
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			string a_ = "DataFormat_" + Conversions.ToString(base.Tag);
			if (O_0_OoOoO.O__o0O__oO._.(this, a_))
			{
				base.DisplayFormat.FormatType = FormatTypeEnum.UseEvent;
				return;
			}
			if (Operators.CompareString(base.DisplayFormat.CustomFormat, "", true) > 0)
			{
				base.DisplayFormat.FormatType = FormatTypeEnum.CustomFormat;
				return;
			}
			base.DisplayFormat.FormatType = FormatTypeEnum.DefaultFormat;
		}

		// Token: 0x17000D9A RID: 3482
		// (get) Token: 0x06003E59 RID: 15961 RVA: 0x001B0583 File Offset: 0x001AE783
		// (set) Token: 0x06003E5A RID: 15962 RVA: 0x001B058B File Offset: 0x001AE78B
		public object Value2
		{
			get
			{
				return this.Value;
			}
			set
			{
				this.Value = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x06003E5B RID: 15963 RVA: 0x001B0599 File Offset: 0x001AE799
		public bool <<EMPTY_NAME>>()
		{
			return this.OOOO.OoOo0o__.;
		}

		// Token: 0x06003E5C RID: 15964 RVA: 0x001B05A1 File Offset: 0x001AE7A1
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.OOOO.OoOo0o__. = A_0;
		}

		// Token: 0x04001943 RID: 6467
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001944 RID: 6468
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001945 RID: 6469
		private int <<EMPTY_NAME>>;

		// Token: 0x04001946 RID: 6470
		private int <<EMPTY_NAME>>;

		// Token: 0x04001947 RID: 6471
		private int <<EMPTY_NAME>>;

		// Token: 0x04001948 RID: 6472
		private int <<EMPTY_NAME>>;

		// Token: 0x04001949 RID: 6473
		[CompilerGenerated]
		private System.Windows.Forms.ListBox <<EMPTY_NAME>>;

		// Token: 0x0400194A RID: 6474
		private o\u3002\u3002\u3002\u3002\u3000 <<EMPTY_NAME>>;

		// Token: 0x0400194B RID: 6475
		private string <<EMPTY_NAME>>;

		// Token: 0x0400194C RID: 6476
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400194D RID: 6477
		[CompilerGenerated]
		private oo00o0o_00O.oOO0o0___ <<EMPTY_NAME>>;

		// Token: 0x0400194E RID: 6478
		[CompilerGenerated]
		private oo00o0o_00O.O0O_OoOo <<EMPTY_NAME>>;

		// Token: 0x0400194F RID: 6479
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04001950 RID: 6480
		private static string <<EMPTY_NAME>> = "";

		// Token: 0x04001951 RID: 6481
		private static string <<EMPTY_NAME>> = "";

		// Token: 0x04001952 RID: 6482
		private static DataRow <<EMPTY_NAME>>;

		// Token: 0x04001953 RID: 6483
		private static string <<EMPTY_NAME>> = "(";

		// Token: 0x04001954 RID: 6484
		private static string <<EMPTY_NAME>> = ")";

		// Token: 0x04001955 RID: 6485
		private static string <<EMPTY_NAME>>;

		// Token: 0x04001956 RID: 6486
		private static int <<EMPTY_NAME>> = 7;

		// Token: 0x04001957 RID: 6487
		private static string <<EMPTY_NAME>>;

		// Token: 0x04001958 RID: 6488
		internal Foxtable.WinForm.Form <<EMPTY_NAME>>;

		// Token: 0x04001959 RID: 6489
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400195A RID: 6490
		private const int <<EMPTY_NAME>> = 770;

		// Token: 0x0400195B RID: 6491
		private bool <<EMPTY_NAME>>;

		// Token: 0x020003CF RID: 975
		// (Invoke) Token: 0x06003E60 RID: 15968
		public delegate void oOO0o0___(object A_0, EventArgs A_1);

		// Token: 0x020003D0 RID: 976
		// (Invoke) Token: 0x06003E64 RID: 15972
		public delegate void O0O_OoOo(object A_0, ListControlConvertEventArgs A_1);
	}
}
