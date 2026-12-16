using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003DE RID: 990
	internal class oo00o0o_00O : C1DropDownControl, O_OoO
	{
		// Token: 0x06004090 RID: 16528 RVA: 0x001D495B File Offset: 0x001D2B5B
		[CompilerGenerated]
		internal virtual System.Windows.Forms.ListBox <<EMPTY_NAME>>()
		{
			return this.ooo_o._0O_0o0.;
		}

		// Token: 0x06004091 RID: 16529 RVA: 0x001D4964 File Offset: 0x001D2B64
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

		// Token: 0x06004092 RID: 16530 RVA: 0x001D49C4 File Offset: 0x001D2BC4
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

		// Token: 0x06004093 RID: 16531 RVA: 0x001D49FC File Offset: 0x001D2BFC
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

		// Token: 0x06004094 RID: 16532 RVA: 0x001D4A34 File Offset: 0x001D2C34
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

		// Token: 0x06004095 RID: 16533 RVA: 0x001D4A6C File Offset: 0x001D2C6C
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

		// Token: 0x06004096 RID: 16534 RVA: 0x001D4AA4 File Offset: 0x001D2CA4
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

		// Token: 0x06004097 RID: 16535 RVA: 0x001D4C2F File Offset: 0x001D2E2F
		protected virtual void <<EMPTY_NAME>>(ref Message A_0)
		{
			if (A_0.Msg != 770 || this.Ooo.oO0_O_.())
			{
				base.WndProc(ref A_0);
			}
		}

		// Token: 0x06004098 RID: 16536 RVA: 0x001D4C4D File Offset: 0x001D2E4D
		public BooleanEnum <<EMPTY_NAME>>()
		{
			return this.ooo_o._0O_0o0.;
		}

		// Token: 0x06004099 RID: 16537 RVA: 0x001D4C55 File Offset: 0x001D2E55
		public void <<EMPTY_NAME>>(BooleanEnum A_0)
		{
			this.ooo_o._0O_0o0. = A_0;
			oooO0.O_0.Oo_00.(this, this.o.O0.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x0600409A RID: 16538 RVA: 0x001D4C76 File Offset: 0x001D2E76
		public bool <<EMPTY_NAME>>()
		{
			return this.o0.O0__O.;
		}

		// Token: 0x0600409B RID: 16539 RVA: 0x001D4C7E File Offset: 0x001D2E7E
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.o0.O0__O. = A_0;
		}

		// Token: 0x0600409C RID: 16540 RVA: 0x001D4C87 File Offset: 0x001D2E87
		public System.Windows.Forms.ListBox.ObjectCollection <<EMPTY_NAME>>()
		{
			return this.o.O0.().Items;
		}

		// Token: 0x0600409D RID: 16541 RVA: 0x001D4C94 File Offset: 0x001D2E94
		public string <<EMPTY_NAME>>()
		{
			return this.o.O0.().DisplayMember;
		}

		// Token: 0x0600409E RID: 16542 RVA: 0x001D4CA1 File Offset: 0x001D2EA1
		public void <<EMPTY_NAME>>(string A_0)
		{
			this.o.O0.().DisplayMember = A_0;
		}

		// Token: 0x0600409F RID: 16543 RVA: 0x001D4CAF File Offset: 0x001D2EAF
		public string <<EMPTY_NAME>>()
		{
			return this.o.O0.().ValueMember;
		}

		// Token: 0x060040A0 RID: 16544 RVA: 0x001D4CBC File Offset: 0x001D2EBC
		public void <<EMPTY_NAME>>(string A_0)
		{
			this.o.O0.().ValueMember = A_0;
		}

		// Token: 0x060040A1 RID: 16545 RVA: 0x001D4CCA File Offset: 0x001D2ECA
		public object <<EMPTY_NAME>>()
		{
			return this.o.O0.().DataSource;
		}

		// Token: 0x060040A2 RID: 16546 RVA: 0x001D4CD8 File Offset: 0x001D2ED8
		public void <<EMPTY_NAME>>(object A_0)
		{
			string a_ = this.Ooo._OO0oo0_0o.();
			this.o.O0.().DataSource = RuntimeHelpers.GetObjectValue(A_0);
			this.O0.ooo.(a_);
		}

		// Token: 0x060040A3 RID: 16547 RVA: 0x001D4D04 File Offset: 0x001D2F04
		public bool <<EMPTY_NAME>>()
		{
			return this.o.O0.().MultiColumn;
		}

		// Token: 0x060040A4 RID: 16548 RVA: 0x001D4D11 File Offset: 0x001D2F11
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.o.O0.().MultiColumn = A_0;
		}

		// Token: 0x060040A5 RID: 16549 RVA: 0x001D4D1F File Offset: 0x001D2F1F
		public int <<EMPTY_NAME>>()
		{
			return this.o.O0.().ColumnWidth;
		}

		// Token: 0x060040A6 RID: 16550 RVA: 0x001D4D2C File Offset: 0x001D2F2C
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.o.O0.().ColumnWidth = A_0;
		}

		// Token: 0x060040A7 RID: 16551 RVA: 0x001D4D3A File Offset: 0x001D2F3A
		public int <<EMPTY_NAME>>()
		{
			return this.ooo_o._0O_0o0.;
		}

		// Token: 0x060040A8 RID: 16552 RVA: 0x001D4D42 File Offset: 0x001D2F42
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.ooo_o._0O_0o0. = A_0;
		}

		// Token: 0x060040A9 RID: 16553 RVA: 0x001D4D4B File Offset: 0x001D2F4B
		public int <<EMPTY_NAME>>()
		{
			return this.o__0.0Oo.;
		}

		// Token: 0x060040AA RID: 16554 RVA: 0x001D4D53 File Offset: 0x001D2F53
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.o__0.0Oo. = A_0;
		}

		// Token: 0x060040AB RID: 16555 RVA: 0x001D4D5C File Offset: 0x001D2F5C
		public int <<EMPTY_NAME>>()
		{
			return this.OO0.o_0OO_0_.;
		}

		// Token: 0x060040AC RID: 16556 RVA: 0x001D4D64 File Offset: 0x001D2F64
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.OO0.o_0OO_0_. = A_0;
		}

		// Token: 0x060040AD RID: 16557 RVA: 0x001D4D70 File Offset: 0x001D2F70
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

		// Token: 0x060040AE RID: 16558 RVA: 0x001D4E00 File Offset: 0x001D3000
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

		// Token: 0x060040AF RID: 16559 RVA: 0x001D4F97 File Offset: 0x001D3197
		internal int <<EMPTY_NAME>>()
		{
			return this.ooo_o._0O_0o0..O_O0.0.();
		}

		// Token: 0x060040B0 RID: 16560 RVA: 0x001D4FA4 File Offset: 0x001D31A4
		internal void <<EMPTY_NAME>>(int A_0)
		{
			this.ooo_o._0O_0o0..o_.0oooooO0O0_.(A_0);
		}

		// Token: 0x060040B1 RID: 16561 RVA: 0x001D4FB4 File Offset: 0x001D31B4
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

		// Token: 0x060040B2 RID: 16562 RVA: 0x001D5030 File Offset: 0x001D3230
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

		// Token: 0x060040B3 RID: 16563 RVA: 0x001D50B0 File Offset: 0x001D32B0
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

		// Token: 0x060040B4 RID: 16564 RVA: 0x001D5198 File Offset: 0x001D3398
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

		// Token: 0x060040B5 RID: 16565 RVA: 0x001D52AC File Offset: 0x001D34AC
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

		// Token: 0x060040B6 RID: 16566 RVA: 0x001D52F0 File Offset: 0x001D34F0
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

		// Token: 0x060040B7 RID: 16567 RVA: 0x001D5353 File Offset: 0x001D3553
		public bool <<EMPTY_NAME>>()
		{
			return this.o.O0.().FormattingEnabled;
		}

		// Token: 0x060040B8 RID: 16568 RVA: 0x001D5360 File Offset: 0x001D3560
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.o.O0.().FormattingEnabled = A_0;
		}

		// Token: 0x060040B9 RID: 16569 RVA: 0x001D536E File Offset: 0x001D356E
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o.O0OoO0.();
			if (this.DropDownForm != null)
			{
				this.DropDownForm.Owner = null;
			}
		}

		// Token: 0x060040BA RID: 16570 RVA: 0x001D538C File Offset: 0x001D358C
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

		// Token: 0x060040BB RID: 16571 RVA: 0x001D5468 File Offset: 0x001D3668
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o.O0.().Font = this.Font;
		}

		// Token: 0x060040BC RID: 16572 RVA: 0x001D547C File Offset: 0x001D367C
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

		// Token: 0x060040BD RID: 16573 RVA: 0x001D54E4 File Offset: 0x001D36E4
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

		// Token: 0x060040BE RID: 16574 RVA: 0x001D58E8 File Offset: 0x001D3AE8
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

		// Token: 0x17000D9E RID: 3486
		// (get) Token: 0x060040BF RID: 16575 RVA: 0x001D5910 File Offset: 0x001D3B10
		// (set) Token: 0x060040C0 RID: 16576 RVA: 0x001D5936 File Offset: 0x001D3B36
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

		// Token: 0x060040C1 RID: 16577 RVA: 0x001D5944 File Offset: 0x001D3B44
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

		// Token: 0x060040C2 RID: 16578 RVA: 0x001D5A40 File Offset: 0x001D3C40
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

		// Token: 0x060040C3 RID: 16579 RVA: 0x001D5A68 File Offset: 0x001D3C68
		private void <<EMPTY_NAME>>(object A_0, ListControlConvertEventArgs A_1)
		{
			oo00o0o_00O.O0O_OoOo o0O_OoOo = this.ooo_o._0O_0o0.;
			if (o0O_OoOo != null)
			{
				o0O_OoOo(this, A_1);
			}
		}

		// Token: 0x060040C4 RID: 16580 RVA: 0x001D5A87 File Offset: 0x001D3C87
		public void <<EMPTY_NAME>>()
		{
			oooO0.O_0.Oo_00.(this, this.o.O0.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x060040C5 RID: 16581 RVA: 0x001D5AA4 File Offset: 0x001D3CA4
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

		// Token: 0x17000D9F RID: 3487
		// (get) Token: 0x060040C6 RID: 16582 RVA: 0x001D5B0F File Offset: 0x001D3D0F
		// (set) Token: 0x060040C7 RID: 16583 RVA: 0x001D5B17 File Offset: 0x001D3D17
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

		// Token: 0x060040C8 RID: 16584 RVA: 0x001D5B25 File Offset: 0x001D3D25
		public bool <<EMPTY_NAME>>()
		{
			return this.OOOO.OoOo0o__.;
		}

		// Token: 0x060040C9 RID: 16585 RVA: 0x001D5B2D File Offset: 0x001D3D2D
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.OOOO.OoOo0o__. = A_0;
		}

		// Token: 0x04001A13 RID: 6675
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001A14 RID: 6676
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001A15 RID: 6677
		private int <<EMPTY_NAME>>;

		// Token: 0x04001A16 RID: 6678
		private int <<EMPTY_NAME>>;

		// Token: 0x04001A17 RID: 6679
		private int <<EMPTY_NAME>>;

		// Token: 0x04001A18 RID: 6680
		private int <<EMPTY_NAME>>;

		// Token: 0x04001A19 RID: 6681
		[CompilerGenerated]
		private System.Windows.Forms.ListBox <<EMPTY_NAME>>;

		// Token: 0x04001A1A RID: 6682
		private o\u3002\u3002\u3002\u3002\u3000 <<EMPTY_NAME>>;

		// Token: 0x04001A1B RID: 6683
		private string <<EMPTY_NAME>>;

		// Token: 0x04001A1C RID: 6684
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001A1D RID: 6685
		[CompilerGenerated]
		private oo00o0o_00O.oOO0o0___ <<EMPTY_NAME>>;

		// Token: 0x04001A1E RID: 6686
		[CompilerGenerated]
		private oo00o0o_00O.O0O_OoOo <<EMPTY_NAME>>;

		// Token: 0x04001A1F RID: 6687
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04001A20 RID: 6688
		private static string <<EMPTY_NAME>> = "";

		// Token: 0x04001A21 RID: 6689
		private static string <<EMPTY_NAME>> = "";

		// Token: 0x04001A22 RID: 6690
		private static DataRow <<EMPTY_NAME>>;

		// Token: 0x04001A23 RID: 6691
		private static string <<EMPTY_NAME>> = "(";

		// Token: 0x04001A24 RID: 6692
		private static string <<EMPTY_NAME>> = ")";

		// Token: 0x04001A25 RID: 6693
		private static string <<EMPTY_NAME>>;

		// Token: 0x04001A26 RID: 6694
		private static int <<EMPTY_NAME>> = 7;

		// Token: 0x04001A27 RID: 6695
		private static string <<EMPTY_NAME>>;

		// Token: 0x04001A28 RID: 6696
		internal Foxtable.WinForm.Form <<EMPTY_NAME>>;

		// Token: 0x04001A29 RID: 6697
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001A2A RID: 6698
		private const int <<EMPTY_NAME>> = 770;

		// Token: 0x04001A2B RID: 6699
		private bool <<EMPTY_NAME>>;

		// Token: 0x020003DF RID: 991
		// (Invoke) Token: 0x060040CD RID: 16589
		public delegate void oOO0o0___(object A_0, EventArgs A_1);

		// Token: 0x020003E0 RID: 992
		// (Invoke) Token: 0x060040D1 RID: 16593
		public delegate void O0O_OoOo(object A_0, ListControlConvertEventArgs A_1);
	}
}
