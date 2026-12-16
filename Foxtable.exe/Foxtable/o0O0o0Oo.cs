using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003E1 RID: 993
	internal class o0O0o0Oo : C1DropDownControl, O_OoO
	{
		// Token: 0x060040D2 RID: 16594 RVA: 0x001D5B38 File Offset: 0x001D3D38
		internal o0O0o0Oo()
		{
			base.DropDownClosed += this.o0O.o_O__.;
			base.KeyDown += this.o0O.o_O__.;
			base.Enter += this.Oo._O0.;
			base.Leave += this.oo0.__0oo.;
			base.PreviewKeyDown += this.o_o.O.;
			base.GotFocus += this.OO.o.;
			base.Validated += this.O_o0o.0__.;
			base.DropDownOpened += this.o_o0Oooo.Ooo.;
			base.KeyPress += this.o0O.o_O__.;
			base.MouseEnter += this.o_o.O.;
			this.Oo__o0O0Ooo.0. = BooleanEnum.Default;
			this.O0O.Oo0oO0o. = new Size(1, 1);
			base.VisualStyle = VisualStyle.Custom;
			Main.O0.oOO00..o_._OO.(new object[]
			{
				this
			});
			this.DataType = typeof(DateTime);
			base.DisplayFormat.FormatType = FormatTypeEnum.CustomFormat;
			base.DisplayFormat.CustomFormat = "yyyy-MM-dd";
			base.EditFormat.FormatType = FormatTypeEnum.CustomFormat;
			base.EditFormat.CustomFormat = base.DisplayFormat.CustomFormat;
			base.VerticalAlign = VerticalAlignEnum.Middle;
			base.EmptyAsNull = true;
			this.DateTimeInput = false;
			base.MaskInfo.ShowLiterals = ShowLiteralsEnum.WhenPrevFilled;
			base.MaskInfo.AutoTabWhenFilled = true;
			base.MaskInfo.EmptyAsNull = true;
			base.Padding = new Padding(1, 2, 1, 1);
			this.O0O.Oo0oO0o.("0000-00-00");
			base.ErrorInfo.ShowErrorMessage = false;
			this.ShowUpDownButtons = false;
			base.ImeMode = ImeMode.Close;
			base.AutoSize = false;
		}

		// Token: 0x060040D3 RID: 16595 RVA: 0x001D5CF1 File Offset: 0x001D3EF1
		public BooleanEnum <<EMPTY_NAME>>()
		{
			return this.Oo__o0O0Ooo.0.;
		}

		// Token: 0x060040D4 RID: 16596 RVA: 0x001D5CF9 File Offset: 0x001D3EF9
		public void <<EMPTY_NAME>>(BooleanEnum A_0)
		{
			this.Oo__o0O0Ooo.0. = A_0;
			oooO0.O_0.Oo_00.(this, this.o_o.O.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x060040D5 RID: 16597 RVA: 0x001D5D1A File Offset: 0x001D3F1A
		public bool <<EMPTY_NAME>>()
		{
			return this.Oo__o0O0Ooo.0.;
		}

		// Token: 0x060040D6 RID: 16598 RVA: 0x001D5D22 File Offset: 0x001D3F22
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.Oo__o0O0Ooo.0. = A_0;
			if (this.Oo__o0O0Ooo.0. != null)
			{
				this.Oo__o0O0Ooo.0..O0oO__o.OooOo.().ShowWeekNumbers = true;
			}
		}

		// Token: 0x060040D7 RID: 16599 RVA: 0x001D5D44 File Offset: 0x001D3F44
		public Size <<EMPTY_NAME>>()
		{
			return this.O0O.Oo0oO0o.;
		}

		// Token: 0x060040D8 RID: 16600 RVA: 0x001D5D4C File Offset: 0x001D3F4C
		public void <<EMPTY_NAME>>(Size A_0)
		{
			this.O0O.Oo0oO0o. = A_0;
			if (this.Oo__o0O0Ooo.0. != null)
			{
				this.Oo__o0O0Ooo.0..O0oO__o.OooOo.().CalendarDimensions = A_0;
			}
		}

		// Token: 0x060040D9 RID: 16601 RVA: 0x001D5D6E File Offset: 0x001D3F6E
		private void <<EMPTY_NAME>>(object A_0, DropDownClosedEventArgs A_1)
		{
			base.UpdateValueWithCurrentText();
		}

		// Token: 0x060040DA RID: 16602 RVA: 0x001D5D78 File Offset: 0x001D3F78
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			if (A_1.KeyCode == Keys.Space && Operators.CompareString(this.Text, "", true) == 0 && !base.ReadOnly)
			{
				this.Value = Strings.Format(DateTime.Now, base.CustomFormat);
				base.SelectionStart = this.Text.Length;
			}
		}

		// Token: 0x060040DB RID: 16603 RVA: 0x001D5DD6 File Offset: 0x001D3FD6
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			oooO0.O_0.Oo_00.(this, this.o_o.O.());
			base.ReadOnly = base.ReadOnly;
			base.MaskInfo.EditMask = this.o_o.O.();
			if (base.ReadOnly)
			{
				base.DisplayFormat.FormatType = FormatTypeEnum.CustomFormat;
			}
		}

		// Token: 0x17000DA0 RID: 3488
		// (get) Token: 0x060040DC RID: 16604 RVA: 0x001D5E18 File Offset: 0x001D4018
		// (set) Token: 0x060040DD RID: 16605 RVA: 0x001D5E4A File Offset: 0x001D404A
		public new object Value
		{
			get
			{
				object result;
				if (!base.UpdateValueWithCurrentText())
				{
					result = null;
				}
				else if (base.Value == DBNull.Value)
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

		// Token: 0x060040DE RID: 16606 RVA: 0x001D5E58 File Offset: 0x001D4058
		public void <<EMPTY_NAME>>()
		{
			oooO0.O_0.Oo_00.(this, this.o_o.O.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x060040DF RID: 16607 RVA: 0x001D5E72 File Offset: 0x001D4072
		internal string <<EMPTY_NAME>>()
		{
			return this.Oo__o0O0Ooo.0.;
		}

		// Token: 0x060040E0 RID: 16608 RVA: 0x001D5E7A File Offset: 0x001D407A
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.Oo__o0O0Ooo.0. = A_0;
		}

		// Token: 0x060040E1 RID: 16609 RVA: 0x001D5E83 File Offset: 0x001D4083
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.MaskInfo.EditMask = "";
		}

		// Token: 0x060040E2 RID: 16610 RVA: 0x001D5E95 File Offset: 0x001D4095
		public DateTimeFormatEnum <<EMPTY_NAME>>()
		{
			return this.O0O.Oo0oO0o.;
		}

		// Token: 0x060040E3 RID: 16611 RVA: 0x001D5EA0 File Offset: 0x001D40A0
		public void <<EMPTY_NAME>>(DateTimeFormatEnum A_0)
		{
			this.O0O.Oo0oO0o. = A_0;
			switch (A_0)
			{
			case DateTimeFormatEnum.Date:
				base.DisplayFormat.CustomFormat = "yyyy-MM-dd";
				base.EditFormat.CustomFormat = "yyyy-MM-dd";
				this.O0O.Oo0oO0o.("0000-00-00");
				return;
			case DateTimeFormatEnum.Time:
				base.DisplayFormat.CustomFormat = "HH:mm";
				base.EditFormat.CustomFormat = "HH:mm";
				this.O0O.Oo0oO0o.("00:00");
				return;
			case DateTimeFormatEnum.LongTime:
				base.DisplayFormat.CustomFormat = "HH:mm:ss";
				base.EditFormat.CustomFormat = "HH:mm:ss";
				this.O0O.Oo0oO0o.("00:00:00");
				return;
			case DateTimeFormatEnum.DateTime:
				base.DisplayFormat.CustomFormat = "yyyy-MM-dd HH:mm";
				base.EditFormat.CustomFormat = "yyyy-MM-dd HH:mm";
				this.O0O.Oo0oO0o.("0000-00-00 00:00");
				return;
			case DateTimeFormatEnum.DateLongTime:
				base.DisplayFormat.CustomFormat = "yyyy-MM-dd HH:mm:ss";
				base.EditFormat.CustomFormat = "yyyy-MM-dd HH:mm:ss";
				this.O0O.Oo0oO0o.("0000-00-00 00:00:00");
				return;
			default:
				return;
			}
		}

		// Token: 0x060040E4 RID: 16612 RVA: 0x001D5FAC File Offset: 0x001D41AC
		private void <<EMPTY_NAME>>(object A_0, PreviewKeyDownEventArgs A_1)
		{
			if (A_1.KeyCode == Keys.Return || A_1.KeyCode == Keys.Tab)
			{
				DateTime dateTime;
				if (Operators.CompareString(this.Text, "", true) > 0 && this.Text.Length < 10 && DateTime.TryParse(this.Text, out dateTime))
				{
					this.Value = dateTime;
					return;
				}
			}
			else if (this.o_o.O.() == DateTimeFormatEnum.Date)
			{
				if (this.Text.Length == 5 && A_1.KeyCode >= Keys.D2 && A_1.KeyCode <= Keys.D9 && base.SelectionStart == 5)
				{
					this.SelectedText = "0";
					return;
				}
				if (this.Text.Length == 6 && base.SelectionStart == 6 && A_1.KeyCode == Keys.OemMinus)
				{
					string[] array = this.Text.Split(new char[]
					{
						'-'
					});
					SendKeys.Send("{BS}");
					SendKeys.Send("0");
					SendKeys.Send(array[1]);
					return;
				}
				if (this.Text.Length == 8 && A_1.KeyCode >= Keys.D4 && A_1.KeyCode <= Keys.D9 && base.SelectionStart == 8)
				{
					this.SelectedText = "0";
					return;
				}
				if (A_1.KeyCode == Keys.Right && Operators.CompareString(this.Text, "", true) > 0)
				{
					string[] array2 = this.Text.Split(new char[]
					{
						'-'
					});
					if (array2.Length == 3)
					{
						if (array2[2].Length >= 1)
						{
							DateTime dateTime2;
							if (DateTime.TryParse(this.Text, out dateTime2))
							{
								this.Value = dateTime2;
								SendKeys.Send("{TAB}");
								return;
							}
						}
						else if (array2[2].Length == 2)
						{
							SendKeys.Send("{TAB}");
						}
					}
				}
			}
		}

		// Token: 0x060040E5 RID: 16613 RVA: 0x001D6168 File Offset: 0x001D4368
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (base.DataBindings.Count > 0 && base.DataBindings[0].BindingManagerBase.Count == 0)
			{
				base.ReadOnly = true;
				return;
			}
			oooO0.O_0.Oo_00.(this, this.o_o.O.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x060040E6 RID: 16614 RVA: 0x001D61BC File Offset: 0x001D43BC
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

		// Token: 0x060040E7 RID: 16615 RVA: 0x001D6228 File Offset: 0x001D4428
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.Oo__o0O0Ooo.0..ClientSize = this.Oo__o0O0Ooo.0..Controls[0].ClientSize;
			if (this.Value == null)
			{
				this.Oo__o0O0Ooo.0..O0oO__o.OooOo.().SetDate(DateTime.Today);
			}
			else
			{
				this.Oo__o0O0Ooo.0..O0oO__o.OooOo.().SetDate(Conversions.ToDate(this.Value));
			}
			this.DropDownForm.Owner = null;
		}

		// Token: 0x060040E8 RID: 16616 RVA: 0x001D629C File Offset: 0x001D449C
		protected override void OnKeyDown(KeyEventArgs e)
		{
			if (base.ReadOnly && ((e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9) || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back))
			{
				base.FindForm().SelectNextControl(this, true, false, true, true);
				base.Focus();
				return;
			}
			base.OnKeyDown(e);
		}

		// Token: 0x060040E9 RID: 16617 RVA: 0x001D62F8 File Offset: 0x001D44F8
		private void <<EMPTY_NAME>>(object A_0, KeyPressEventArgs A_1)
		{
			if (base.ReadOnly)
			{
				A_1.Handled = true;
				A_1.KeyChar = '\0';
			}
		}

		// Token: 0x060040EA RID: 16618 RVA: 0x001D6310 File Offset: 0x001D4510
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.Oo__o0O0Ooo.0. == null)
			{
				this.Oo__o0O0Ooo.0. = new o__();
				this.DropDownForm = this.Oo__o0O0Ooo.0.;
				Main.O0.oOO00..O_00_ooO_o_.O.(Main.O0.oOO00..o0_O._oO00_0O.(this), new object[]
				{
					this.Oo__o0O0Ooo.0..O0oO__o.OooOo.()
				});
				this.Oo__o0O0Ooo.0..BackColor = this.Oo__o0O0Ooo.0..O0oO__o.OooOo.().TitleBackColor;
				this.Oo__o0O0Ooo.0..O0oO__o.OooOo.().ShowWeekNumbers = this.o_o.O.();
				this.Oo__o0O0Ooo.0..O0oO__o.OooOo.().CalendarDimensions = this.o_o.O.();
			}
		}

		// Token: 0x17000DA1 RID: 3489
		// (get) Token: 0x060040EB RID: 16619 RVA: 0x001D63AF File Offset: 0x001D45AF
		// (set) Token: 0x060040EC RID: 16620 RVA: 0x001D63B7 File Offset: 0x001D45B7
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

		// Token: 0x060040ED RID: 16621 RVA: 0x001D63C5 File Offset: 0x001D45C5
		public bool <<EMPTY_NAME>>()
		{
			return this.o_o0._oO.;
		}

		// Token: 0x060040EE RID: 16622 RVA: 0x001D63CD File Offset: 0x001D45CD
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.o_o0._oO. = A_0;
		}

		// Token: 0x04001A2C RID: 6700
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001A2D RID: 6701
		private string <<EMPTY_NAME>>;

		// Token: 0x04001A2E RID: 6702
		private DateTimeFormatEnum <<EMPTY_NAME>>;

		// Token: 0x04001A2F RID: 6703
		internal o__ <<EMPTY_NAME>>;

		// Token: 0x04001A30 RID: 6704
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001A31 RID: 6705
		private Size <<EMPTY_NAME>>;

		// Token: 0x04001A32 RID: 6706
		private bool <<EMPTY_NAME>>;
	}
}
