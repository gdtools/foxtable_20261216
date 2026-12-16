using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200006D RID: 109
	internal class o_OO__OOoO0O_ : C1DropDownControl
	{
		// Token: 0x060003BF RID: 959 RVA: 0x0000CA00 File Offset: 0x0000AC00
		[CompilerGenerated]
		internal virtual ListBox <<EMPTY_NAME>>()
		{
			return this.OO_.o_0.;
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x0000CA08 File Offset: 0x0000AC08
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ListBox A_0)
		{
			this.OO_.o_0. = A_0;
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x0000CA11 File Offset: 0x0000AC11
		[CompilerGenerated]
		private virtual o\u3002\u3002\u3002\u3002\u3000 <<EMPTY_NAME>>()
		{
			return this.OO_.o_0.;
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x0000CA1C File Offset: 0x0000AC1C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(o\u3002\u3002\u3002\u3002\u3000 A_0)
		{
			EventHandler value = new EventHandler(this.oO._o.);
			o\u3002\u3002\u3002\u3002\u3000 oo_.o_0. = this.OO_.o_0.;
			if (oo_.o_0. != null)
			{
				oo_.o_0..Disposed -= value;
			}
			this.OO_.o_0. = A_0;
			oo_.o_0. = this.OO_.o_0.;
			if (oo_.o_0. != null)
			{
				oo_.o_0..Disposed += value;
			}
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x0000CA60 File Offset: 0x0000AC60
		public o_OO__OOoO0O_()
		{
			base.DropDownClosed += this.oO._o.;
			base.DropDownOpened += this.o0o_.0O.;
			base.FontChanged += this.oo.o000_00o.;
			base.GotFocus += this.o.OoOOoo__.;
			base.KeyDown += this.oO._o.;
			base.KeyPress += this.oO._o.;
			this.OO_.o_0. = true;
			this.OoOO_O.o000__0. = -1;
			this.ShowUpDownButtons = false;
			this.OO.oo0oooO.(new o\u3002\u3002\u3002\u3002\u3000());
			this.OO.oo0oooO.(this.oO_O_oO.O_0oO.().O_O0.0.());
			this.DropDownForm = this.oO_O_oO.O_0oO.();
			base.VisualStyle = C1.Win.C1Input.VisualStyle.System;
			base.EmptyAsNull = true;
			base.MaskInfo.ShowLiterals = ShowLiteralsEnum.WhenPrevFilled;
			base.MaskInfo.AutoTabWhenFilled = true;
			base.MaskInfo.EmptyAsNull = true;
			base.ErrorInfo.ShowErrorMessage = false;
			this.oO_O_oO.O_0oO.().Font = this.Font;
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x0000CB6B File Offset: 0x0000AD6B
		protected virtual void <<EMPTY_NAME>>(ref Message A_0)
		{
			if (A_0.Msg != 770 || this.o.OoOOoo__.())
			{
				base.WndProc(ref A_0);
			}
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x0000CB89 File Offset: 0x0000AD89
		public bool <<EMPTY_NAME>>()
		{
			return this.OO_.o_0.;
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x0000CB91 File Offset: 0x0000AD91
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.OO_.o_0. = A_0;
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x0000CB9A File Offset: 0x0000AD9A
		public ListBox.ObjectCollection <<EMPTY_NAME>>()
		{
			return this.oO_O_oO.O_0oO.().Items;
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x0000CBA7 File Offset: 0x0000ADA7
		public string <<EMPTY_NAME>>()
		{
			return this.oO_O_oO.O_0oO.().DisplayMember;
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x0000CBB4 File Offset: 0x0000ADB4
		public void <<EMPTY_NAME>>(string A_0)
		{
			this.oO_O_oO.O_0oO.().DisplayMember = A_0;
		}

		// Token: 0x060003CA RID: 970 RVA: 0x0000CBC2 File Offset: 0x0000ADC2
		public string <<EMPTY_NAME>>()
		{
			return this.oO_O_oO.O_0oO.().ValueMember;
		}

		// Token: 0x060003CB RID: 971 RVA: 0x0000CBCF File Offset: 0x0000ADCF
		public void <<EMPTY_NAME>>(string A_0)
		{
			this.oO_O_oO.O_0oO.().ValueMember = A_0;
		}

		// Token: 0x060003CC RID: 972 RVA: 0x0000CBDD File Offset: 0x0000ADDD
		public object <<EMPTY_NAME>>()
		{
			return this.oO_O_oO.O_0oO.().DataSource;
		}

		// Token: 0x060003CD RID: 973 RVA: 0x0000CBEC File Offset: 0x0000ADEC
		public void <<EMPTY_NAME>>(object A_0)
		{
			string a_ = this.oO_O_oO.O_0oO.();
			this.oO_O_oO.O_0oO.().DataSource = RuntimeHelpers.GetObjectValue(A_0);
			this.ooo00o.O.(a_);
		}

		// Token: 0x060003CE RID: 974 RVA: 0x0000CC18 File Offset: 0x0000AE18
		public bool <<EMPTY_NAME>>()
		{
			return this.oO_O_oO.O_0oO.().MultiColumn;
		}

		// Token: 0x060003CF RID: 975 RVA: 0x0000CC25 File Offset: 0x0000AE25
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.oO_O_oO.O_0oO.().MultiColumn = A_0;
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x0000CC33 File Offset: 0x0000AE33
		public int <<EMPTY_NAME>>()
		{
			return this.oO_O_oO.O_0oO.().ColumnWidth;
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x0000CC40 File Offset: 0x0000AE40
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.oO_O_oO.O_0oO.().ColumnWidth = A_0;
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x0000CC4E File Offset: 0x0000AE4E
		public int <<EMPTY_NAME>>()
		{
			return this.OO_.o_0.;
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x0000CC56 File Offset: 0x0000AE56
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.OO_.o_0. = A_0;
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x0000CC5F File Offset: 0x0000AE5F
		public int <<EMPTY_NAME>>()
		{
			return this.o._OO_O0.;
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x0000CC67 File Offset: 0x0000AE67
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.o._OO_O0. = A_0;
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x0000CC70 File Offset: 0x0000AE70
		public int <<EMPTY_NAME>>()
		{
			return this.Oo.000.;
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x0000CC78 File Offset: 0x0000AE78
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.Oo.000. = A_0;
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x0000CC81 File Offset: 0x0000AE81
		internal int <<EMPTY_NAME>>()
		{
			return this.oO_O_oO.O_0oO.().O_O0.0.();
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x0000CC8E File Offset: 0x0000AE8E
		internal void <<EMPTY_NAME>>(int A_0)
		{
			this.oO_O_oO.O_0oO.().o_.0oooooO0O0_.(A_0);
		}

		// Token: 0x060003DA RID: 986 RVA: 0x0000CC9C File Offset: 0x0000AE9C
		private void <<EMPTY_NAME>>(object A_0, DropDownClosedEventArgs A_1)
		{
			if (this.DropDownForm != this.oO_O_oO.O_0oO.())
			{
				this.DropDownForm = this.oO_O_oO.O_0oO.();
			}
			if (this.oo.o000_00o.() != null & this.OO0.0.)
			{
				this.OO0.0. = false;
				((DataView)this.oo.o000_00o.()).RowFilter = this.o.ooO_.;
			}
			if (this.OoOO_O.o000__0. != this.oO_O_oO.O_0oO.().SelectedIndex && base.UpdateValueWithCurrentText() && base.DataBindings.Count > 0)
			{
				base.DataBindings[0].WriteValue();
			}
		}

		// Token: 0x060003DB RID: 987 RVA: 0x0000CD2C File Offset: 0x0000AF2C
		internal void <<EMPTY_NAME>>()
		{
			int num2;
			int num5;
			object obj;
			try
			{
				IL_00:
				int num = 1;
				if (this.DropDownForm != this.oO_O_oO.O_0oO.())
				{
					goto IL_1A7;
				}
				IL_13:
				num = 3;
				if (this.Value != null)
				{
					goto IL_30;
				}
				IL_1D:
				num = 4;
				this.oO_O_oO.O_0oO.().SelectedIndex = -1;
				goto IL_BB;
				IL_30:
				num = 6;
				if (this.oO_O_oO.O_0oO.().DataSource != null)
				{
					goto IL_64;
				}
				IL_3F:
				num = 7;
				this.oO_O_oO.O_0oO.().SelectedIndex = this.oO_O_oO.O_0oO.().FindStringExact(this.Value.ToString());
				goto IL_BB;
				IL_64:
				num = 9;
				DataView dataView = (DataView)this.oO_O_oO.O_0oO.().DataSource;
				IL_79:
				num = 10;
				if (Operators.CompareString(dataView.Sort, this.ooo00o.O.(), true) != 0)
				{
					goto IL_B8;
				}
				IL_91:
				ProjectData.ClearProjectError();
				num2 = 1;
				IL_98:
				num = 12;
				this.oO_O_oO.O_0oO.().SelectedIndex = dataView.Find(RuntimeHelpers.GetObjectValue(this.Value));
				IL_B8:
				dataView = null;
				IL_BB:
				num = 14;
				if (this.o._0O_0_0_O.() <= 0)
				{
					goto IL_E4;
				}
				IL_C7:
				num = 15;
				this.oO_O_oO.O_0oO.().Width = Math.Max(60, this.o._0O_0_0_O.());
				goto IL_FF;
				IL_E4:
				num = 17;
				this.oO_O_oO.O_0oO.().Width = Math.Max(60, base.Width);
				IL_FF:
				num = 18;
				int num3 = Math.Max(this.O_0o_Oo0o_.o0.(), (int)Convert.ToInt16(Math.Floor((double)(this.oO_O_oO.O_0oO.() - 4) / (double)this.oO_O_oO.O_0oO.().ItemHeight)));
				IL_12E:
				num = 19;
				num3 = Math.Min(num3, Math.Max(1, this.oO_O_oO.O_0oO.().Items.Count));
				IL_14E:
				num = 20;
				this.oO_O_oO.O_0oO.().O_O0.0.().Height = this.oO_O_oO.O_0oO.().O_O0.0.().ItemHeight * num3 + 4;
				IL_175:
				num = 21;
				this.oO_O_oO.O_0oO.().Height = this.oO_O_oO.O_0oO.().O_O0.0.().Height;
				IL_193:
				num = 22;
				this.OoOO_O.o000__0. = this.oO_O_oO.O_0oO.().SelectedIndex;
				IL_1A7:
				goto IL_255;
				IL_1AC:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_216:
				goto IL_24A;
				IL_218:
				num5 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_228:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_218;
			}
			IL_24A:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_255:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060003DC RID: 988 RVA: 0x0000CFB4 File Offset: 0x0000B1B4
		public int <<EMPTY_NAME>>()
		{
			return this.oO_O_oO.O_0oO.().SelectedIndex;
		}

		// Token: 0x060003DD RID: 989 RVA: 0x0000CFC1 File Offset: 0x0000B1C1
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.oO_O_oO.O_0oO.().SelectedIndex = A_0;
		}

		// Token: 0x060003DE RID: 990 RVA: 0x0000CFCF File Offset: 0x0000B1CF
		public object <<EMPTY_NAME>>()
		{
			return this.oO_O_oO.O_0oO.().SelectedItem;
		}

		// Token: 0x060003DF RID: 991 RVA: 0x0000CFDC File Offset: 0x0000B1DC
		public void <<EMPTY_NAME>>(object A_0)
		{
			this.oO_O_oO.O_0oO.().SelectedItem = RuntimeHelpers.GetObjectValue(A_0);
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x0000CFEF File Offset: 0x0000B1EF
		public object <<EMPTY_NAME>>()
		{
			return this.oO_O_oO.O_0oO.().SelectedValue;
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x0000CFFC File Offset: 0x0000B1FC
		public void <<EMPTY_NAME>>(object A_0)
		{
			this.oO_O_oO.O_0oO.().SelectedValue = RuntimeHelpers.GetObjectValue(A_0);
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x0000D00F File Offset: 0x0000B20F
		public bool <<EMPTY_NAME>>()
		{
			return this.oO_O_oO.O_0oO.().FormattingEnabled;
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x0000D01C File Offset: 0x0000B21C
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.oO_O_oO.O_0oO.().FormattingEnabled = A_0;
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x0000D02A File Offset: 0x0000B22A
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OO_.o_0.();
			this.oO_O_oO.O_0oO.().Owner = null;
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x0000D03E File Offset: 0x0000B23E
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oO_O_oO.O_0oO.().Font = this.Font;
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x0000D051 File Offset: 0x0000B251
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OO_.o_0.();
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x0000D05C File Offset: 0x0000B25C
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			int num;
			int num4;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (A_1.KeyCode != Keys.Down)
				{
					goto IL_4D;
				}
				IL_13:
				num2 = 3;
				if (!(base.Parent is oO0__0Oo0))
				{
					goto IL_5A2;
				}
				IL_25:
				num2 = 4;
				if (!((oO0__0Oo0)base.Parent).FinishEditing())
				{
					goto IL_5A2;
				}
				IL_3C:
				num2 = 5;
				SendKeys.Send("{DOWN}");
				goto IL_5A2;
				IL_4D:
				num2 = 7;
				if (A_1.KeyCode != Keys.Up)
				{
					goto IL_95;
				}
				IL_59:
				num2 = 8;
				if (!(base.Parent is oO0__0Oo0))
				{
					goto IL_5A2;
				}
				IL_6B:
				num2 = 9;
				if (!((oO0__0Oo0)base.Parent).FinishEditing())
				{
					goto IL_5A2;
				}
				IL_83:
				num2 = 10;
				SendKeys.Send("{UP}");
				goto IL_5A2;
				IL_95:
				num2 = 12;
				if (A_1.KeyCode != Keys.Space || (Operators.CompareString(this.Text, "", true) != 0 && this.o.OoOOoo__.()) || base.DroppedDown)
				{
					goto IL_138;
				}
				IL_C8:
				num2 = 13;
				A_1.Handled = true;
				IL_D2:
				num2 = 14;
				A_1.SuppressKeyPress = true;
				IL_DC:
				num2 = 15;
				this.OpenDropDown();
				IL_E5:
				num2 = 16;
				this.oO_O_oO.O_0oO.().Focus();
				IL_F4:
				num2 = 17;
				SendKeys.Send("{DOWN}");
				IL_101:
				num2 = 18;
				if (this.oO_O_oO.O_0oO.().O_O0.0.().Items.Count <= 0)
				{
					goto IL_5A2;
				}
				IL_11F:
				num2 = 19;
				this.oO_O_oO.O_0oO.().O_O0.0.().SelectedIndex = 0;
				goto IL_5A2;
				IL_138:
				num2 = 21;
				if (this.o.OoOOoo__.())
				{
					goto IL_16C;
				}
				IL_143:
				num2 = 22;
				if (A_1.KeyCode != Keys.Delete)
				{
					goto IL_5A2;
				}
				IL_153:
				num2 = 23;
				A_1.Handled = true;
				IL_15D:
				num2 = 24;
				A_1.SuppressKeyPress = true;
				goto IL_5A2;
				IL_16C:
				num2 = 26;
				if (!A_1.Control || A_1.KeyCode != Keys.Return)
				{
					goto IL_5A2;
				}
				IL_187:
				num2 = 27;
				A_1.Handled = true;
				IL_191:
				num2 = 28;
				A_1.SuppressKeyPress = true;
				IL_19B:
				num2 = 29;
				this.SelectedText = "";
				IL_1A9:
				num2 = 30;
				if (!(base.Parent is oO0__0Oo0))
				{
					goto IL_218;
				}
				IL_1B9:
				num2 = 31;
				oO0__0Oo0 oO0__0Oo = (oO0__0Oo0)base.Parent;
				IL_1C8:
				num2 = 32;
				if (!A_1.Shift)
				{
					goto IL_201;
				}
				IL_1D3:
				num2 = 33;
				oO0__0Oo.o.OoO00OOo0O0o..Cols[oO0__0Oo.Cols[oO0__0Oo.Col].Name].ResetAutoCompleteSource();
				IL_201:
				num2 = 34;
				if (oO0__0Oo.Editor != null)
				{
					goto IL_216;
				}
				IL_20C:
				num2 = 35;
				oO0__0Oo.StartEditing();
				IL_216:
				oO0__0Oo = null;
				IL_218:
				num2 = 37;
				if (Operators.CompareString(this.Text, "", true) != 0)
				{
					goto IL_23C;
				}
				IL_22E:
				num2 = 38;
				this.OpenDropDown();
				goto IL_5A2;
				IL_23C:
				num2 = 40;
				if (this.oo.o000_00o.() == null)
				{
					goto IL_3BC;
				}
				IL_24A:
				num2 = 41;
				DataView dataView = (DataView)this.oo.o000_00o.();
				IL_25A:
				num2 = 42;
				this.OO0.0. = true;
				IL_264:
				num2 = 43;
				this.o.ooO_. = dataView.RowFilter;
				IL_274:
				num2 = 44;
				if (Operators.CompareString(this.o.ooO_., "", true) <= 0)
				{
					goto IL_2D5;
				}
				IL_28B:
				num2 = 45;
				dataView.RowFilter = string.Concat(new string[]
				{
					this.o.ooO_.,
					" And [",
					this.ooo00o.O.(),
					"] Like '*",
					this.Text,
					"*'"
				});
				goto IL_314;
				IL_2D5:
				num2 = 47;
				dataView.RowFilter = string.Concat(new string[]
				{
					"[",
					this.ooo00o.O.(),
					"] Like '*",
					this.Text,
					"*'"
				});
				IL_314:
				num2 = 48;
				if (dataView.Count != 0)
				{
					goto IL_348;
				}
				IL_320:
				num2 = 49;
				this.OO0.0. = false;
				IL_32A:
				num2 = 50;
				dataView.RowFilter = this.o.ooO_.;
				IL_33A:
				num2 = 51;
				this.o.ooO_. = "";
				IL_348:
				num2 = 52;
				this.OpenDropDown();
				IL_351:
				num2 = 53;
				if (this.DropDownForm == null)
				{
					goto IL_5A2;
				}
				IL_35F:
				num2 = 54;
				o\u3002\u3002\u3002\u3002\u3000 o_u3002_u3002_u3002_u3002_u = (o\u3002\u3002\u3002\u3002\u3000)this.DropDownForm;
				IL_36F:
				num2 = 55;
				o_u3002_u3002_u3002_u3002_u.O_O0.0.().Select();
				IL_37E:
				num2 = 56;
				if (o_u3002_u3002_u3002_u3002_u.O_O0.0.().SelectedIndex >= 0 || o_u3002_u3002_u3002_u3002_u.O_O0.0.().Items.Count <= 0)
				{
					goto IL_3B4;
				}
				IL_3A4:
				num2 = 57;
				o_u3002_u3002_u3002_u3002_u.O_O0.0.().SelectedIndex = 0;
				IL_3B4:
				o_u3002_u3002_u3002_u3002_u = null;
				goto IL_5A2;
				IL_3BC:
				num2 = 60;
				if (this.oO_O_oO.O_0oO.() == null)
				{
					goto IL_5A2;
				}
				IL_3CA:
				num2 = 61;
				List<string> list = new List<string>();
				IL_3D4:
				num2 = 62;
				IEnumerator enumerator = this.oO_O_oO.O_0oO.().GetEnumerator();
				while (enumerator.MoveNext())
				{
					object value = enumerator.Current;
					string text = Conversions.ToString(value);
					IL_3F4:
					num2 = 63;
					if (text.IndexOf(this.Text) >= 0)
					{
						IL_407:
						num2 = 64;
						list.Add(text);
					}
					IL_413:
					num2 = 65;
				}
				IL_41F:
				num2 = 66;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_437:
				num2 = 67;
				if (list.Count <= 1 && (list.Count != 1 || Operators.CompareString(this.Text, list[0], true) == 0))
				{
					goto IL_536;
				}
				IL_46A:
				num2 = 68;
				o\u3002\u3002\u3002\u3002\u3000 o_u3002_u3002_u3002_u3002_u2 = new o\u3002\u3002\u3002\u3002\u3000();
				IL_474:
				num2 = 69;
				o_u3002_u3002_u3002_u3002_u2.O_O0.0.().Items.AddRange(list.ToArray());
				IL_48F:
				num2 = 70;
				o_u3002_u3002_u3002_u3002_u2.O_O0.0.().Font = this.oO_O_oO.O_0oO.().Font;
				IL_4A9:
				num2 = 71;
				if (this.o._0O_0_0_O.() <= 0)
				{
					goto IL_4CE;
				}
				IL_4B5:
				num2 = 72;
				o_u3002_u3002_u3002_u3002_u2.Width = Math.Max(60, this.o._0O_0_0_O.());
				goto IL_4E5;
				IL_4CE:
				num2 = 74;
				o_u3002_u3002_u3002_u3002_u2.Width = Math.Max(60, base.Width);
				IL_4E5:
				num2 = 75;
				o_u3002_u3002_u3002_u3002_u2.O_O0.0.().Height = Math.Min(list.Count, this.O_0o_Oo0o_.o0.()) * o_u3002_u3002_u3002_u3002_u2.O_O0.0.().ItemHeight + 4;
				IL_515:
				num2 = 76;
				o_u3002_u3002_u3002_u3002_u2.Height = o_u3002_u3002_u3002_u3002_u2.O_O0.0.().Height;
				IL_52B:
				num2 = 77;
				this.DropDownForm = o_u3002_u3002_u3002_u3002_u2;
				IL_536:
				num2 = 78;
				this.OpenDropDown();
				IL_53F:
				num2 = 79;
				if (this.DropDownForm == null)
				{
					goto IL_5A2;
				}
				IL_54A:
				num2 = 80;
				o\u3002\u3002\u3002\u3002\u3000 o_u3002_u3002_u3002_u3002_u3 = (o\u3002\u3002\u3002\u3002\u3000)this.DropDownForm;
				IL_55A:
				num2 = 81;
				o_u3002_u3002_u3002_u3002_u3.O_O0.0.().Select();
				IL_569:
				num2 = 82;
				if (o_u3002_u3002_u3002_u3002_u3.O_O0.0.().SelectedIndex >= 0 || o_u3002_u3002_u3002_u3002_u3.O_O0.0.().Items.Count <= 0)
				{
					goto IL_59F;
				}
				IL_58F:
				num2 = 83;
				o_u3002_u3002_u3002_u3002_u3.O_O0.0.().SelectedIndex = 0;
				IL_59F:
				o_u3002_u3002_u3002_u3002_u3 = null;
				IL_5A2:
				goto IL_748;
				IL_5A7:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_709:
				goto IL_73D;
				IL_70B:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_71B:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_70B;
			}
			IL_73D:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_748:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x0000D7D8 File Offset: 0x0000B9D8
		private void <<EMPTY_NAME>>(object A_0, KeyPressEventArgs A_1)
		{
			if (!this.o.OoOOoo__.())
			{
				A_1.Handled = true;
				A_1.KeyChar = '\0';
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x060003E9 RID: 1001 RVA: 0x0000D7F0 File Offset: 0x0000B9F0
		// (set) Token: 0x060003EA RID: 1002 RVA: 0x0000D816 File Offset: 0x0000BA16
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

		// Token: 0x060003EB RID: 1003 RVA: 0x0000D824 File Offset: 0x0000BA24
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (!Main.O0.oOO00..Disposing && !Main.O0.oOO00..IsDisposed && !Main.O0.oOO00..OO._O0O00OO0_.)
			{
				string right = "";
				bool flag;
				try
				{
					foreach (Table table in OO_00oOO.Tables)
					{
						if (Operators.CompareString(table.Name, table.DataTable.Name, true) == 0)
						{
							try
							{
								foreach (object obj in ((IEnumerable)table.Grid.Cols))
								{
									Column column = (Column)obj;
									if (column.Editor == this && table.DataTable.DataCols[column.Name].OO._oOO0_OO. == this)
									{
										flag = true;
										right = table.DataTable.Name;
										table.DataTable.DataCols[column.Name].OO._oOO0_OO. = null;
										break;
									}
								}
							}
							finally
							{
								IEnumerator enumerator2;
								if (enumerator2 is IDisposable)
								{
									(enumerator2 as IDisposable).Dispose();
								}
							}
						}
					}
				}
				finally
				{
					IEnumerator<Table> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				if (flag)
				{
					try
					{
						foreach (Table table2 in OO_00oOO.Tables)
						{
							if (Operators.CompareString(table2.DataTable.Name, right, true) == 0)
							{
								try
								{
									foreach (object obj2 in ((IEnumerable)table2.Grid.Cols))
									{
										Column column2 = (Column)obj2;
										if (column2.Editor == this)
										{
											column2.Editor = null;
											table2.Cols[column2.Name].o0._.();
										}
									}
								}
								finally
								{
									IEnumerator enumerator4;
									if (enumerator4 is IDisposable)
									{
										(enumerator4 as IDisposable).Dispose();
									}
								}
							}
						}
						return;
					}
					finally
					{
						IEnumerator<Table> enumerator3;
						if (enumerator3 != null)
						{
							enumerator3.Dispose();
						}
					}
				}
				try
				{
					foreach (Table table3 in OO_00oOO.Tables)
					{
						try
						{
							foreach (object obj3 in ((IEnumerable)table3.Grid.Cols))
							{
								Column column3 = (Column)obj3;
								if (column3.Editor == this)
								{
									column3.Editor = null;
									Col col = table3.Cols[column3.Name];
									if (Operators.CompareString(col.o.0_., "", true) > 0)
									{
										col.ComboList = col.o.0_.;
									}
									else if (Operators.CompareString(col.DataSource, "", true) > 0)
									{
										col.DataSource = col.DataSource;
									}
								}
							}
						}
						finally
						{
							IEnumerator enumerator6;
							if (enumerator6 is IDisposable)
							{
								(enumerator6 as IDisposable).Dispose();
							}
						}
					}
				}
				finally
				{
					IEnumerator<Table> enumerator5;
					if (enumerator5 != null)
					{
						enumerator5.Dispose();
					}
				}
			}
		}

		// Token: 0x040000CE RID: 206
		private bool <<EMPTY_NAME>>;

		// Token: 0x040000CF RID: 207
		private int <<EMPTY_NAME>>;

		// Token: 0x040000D0 RID: 208
		private int <<EMPTY_NAME>>;

		// Token: 0x040000D1 RID: 209
		private int <<EMPTY_NAME>>;

		// Token: 0x040000D2 RID: 210
		private int <<EMPTY_NAME>>;

		// Token: 0x040000D3 RID: 211
		[CompilerGenerated]
		private ListBox <<EMPTY_NAME>>;

		// Token: 0x040000D4 RID: 212
		[CompilerGenerated]
		private o\u3002\u3002\u3002\u3002\u3000 <<EMPTY_NAME>>;

		// Token: 0x040000D5 RID: 213
		private string <<EMPTY_NAME>>;

		// Token: 0x040000D6 RID: 214
		private bool <<EMPTY_NAME>>;

		// Token: 0x040000D7 RID: 215
		private const int <<EMPTY_NAME>> = 770;
	}
}
