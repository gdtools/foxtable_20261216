using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003D1 RID: 977
	internal class o0O0o0Oo : C1DropDownControl, O_OoO
	{
		// Token: 0x06003E65 RID: 15973 RVA: 0x001B05AC File Offset: 0x001AE7AC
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

		// Token: 0x06003E66 RID: 15974 RVA: 0x001B0765 File Offset: 0x001AE965
		public BooleanEnum <<EMPTY_NAME>>()
		{
			return this.Oo__o0O0Ooo.0.;
		}

		// Token: 0x06003E67 RID: 15975 RVA: 0x001B076D File Offset: 0x001AE96D
		public void <<EMPTY_NAME>>(BooleanEnum A_0)
		{
			this.Oo__o0O0Ooo.0. = A_0;
			oooO0.O_0.Oo_00.(this, this.o_o.O.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06003E68 RID: 15976 RVA: 0x001B078E File Offset: 0x001AE98E
		public bool <<EMPTY_NAME>>()
		{
			return this.Oo__o0O0Ooo.0.;
		}

		// Token: 0x06003E69 RID: 15977 RVA: 0x001B0796 File Offset: 0x001AE996
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.Oo__o0O0Ooo.0. = A_0;
			if (this.Oo__o0O0Ooo.0. != null)
			{
				this.Oo__o0O0Ooo.0..O0oO__o.OooOo.().ShowWeekNumbers = true;
			}
		}

		// Token: 0x06003E6A RID: 15978 RVA: 0x001B07B8 File Offset: 0x001AE9B8
		public Size <<EMPTY_NAME>>()
		{
			return this.O0O.Oo0oO0o.;
		}

		// Token: 0x06003E6B RID: 15979 RVA: 0x001B07C0 File Offset: 0x001AE9C0
		public void <<EMPTY_NAME>>(Size A_0)
		{
			this.O0O.Oo0oO0o. = A_0;
			if (this.Oo__o0O0Ooo.0. != null)
			{
				this.Oo__o0O0Ooo.0..O0oO__o.OooOo.().CalendarDimensions = A_0;
			}
		}

		// Token: 0x06003E6C RID: 15980 RVA: 0x001B07E2 File Offset: 0x001AE9E2
		private void <<EMPTY_NAME>>(object A_0, DropDownClosedEventArgs A_1)
		{
			base.UpdateValueWithCurrentText();
		}

		// Token: 0x06003E6D RID: 15981 RVA: 0x001B07EC File Offset: 0x001AE9EC
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			if (A_1.KeyCode == Keys.Space && Operators.CompareString(this.Text, "", true) == 0 && !base.ReadOnly)
			{
				this.Value = Strings.Format(DateTime.Now, base.CustomFormat);
				base.SelectionStart = this.Text.Length;
			}
		}

		// Token: 0x06003E6E RID: 15982 RVA: 0x001B084A File Offset: 0x001AEA4A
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

		// Token: 0x17000D9B RID: 3483
		// (get) Token: 0x06003E6F RID: 15983 RVA: 0x001B088C File Offset: 0x001AEA8C
		// (set) Token: 0x06003E70 RID: 15984 RVA: 0x001B08BE File Offset: 0x001AEABE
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

		// Token: 0x06003E71 RID: 15985 RVA: 0x001B08CC File Offset: 0x001AEACC
		public void <<EMPTY_NAME>>()
		{
			oooO0.O_0.Oo_00.(this, this.o_o.O.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06003E72 RID: 15986 RVA: 0x001B08E6 File Offset: 0x001AEAE6
		internal string <<EMPTY_NAME>>()
		{
			return this.Oo__o0O0Ooo.0.;
		}

		// Token: 0x06003E73 RID: 15987 RVA: 0x001B08EE File Offset: 0x001AEAEE
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.Oo__o0O0Ooo.0. = A_0;
		}

		// Token: 0x06003E74 RID: 15988 RVA: 0x001B08F7 File Offset: 0x001AEAF7
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.MaskInfo.EditMask = "";
		}

		// Token: 0x06003E75 RID: 15989 RVA: 0x001B0909 File Offset: 0x001AEB09
		public DateTimeFormatEnum <<EMPTY_NAME>>()
		{
			return this.O0O.Oo0oO0o.;
		}

		// Token: 0x06003E76 RID: 15990 RVA: 0x001B0914 File Offset: 0x001AEB14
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

		// Token: 0x06003E77 RID: 15991 RVA: 0x001B0A20 File Offset: 0x001AEC20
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

		// Token: 0x06003E78 RID: 15992 RVA: 0x001B0BDC File Offset: 0x001AEDDC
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

		// Token: 0x06003E79 RID: 15993 RVA: 0x001B0C30 File Offset: 0x001AEE30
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

		// Token: 0x06003E7A RID: 15994 RVA: 0x001B0C9C File Offset: 0x001AEE9C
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

		// Token: 0x06003E7B RID: 15995 RVA: 0x001B0D10 File Offset: 0x001AEF10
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

		// Token: 0x06003E7C RID: 15996 RVA: 0x001B0D6C File Offset: 0x001AEF6C
		private void <<EMPTY_NAME>>(object A_0, KeyPressEventArgs A_1)
		{
			if (base.ReadOnly)
			{
				A_1.Handled = true;
				A_1.KeyChar = '\0';
			}
		}

		// Token: 0x06003E7D RID: 15997 RVA: 0x001B0D84 File Offset: 0x001AEF84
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

		// Token: 0x17000D9C RID: 3484
		// (get) Token: 0x06003E7E RID: 15998 RVA: 0x001B0E23 File Offset: 0x001AF023
		// (set) Token: 0x06003E7F RID: 15999 RVA: 0x001B0E2B File Offset: 0x001AF02B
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

		// Token: 0x06003E80 RID: 16000 RVA: 0x001B0E39 File Offset: 0x001AF039
		public bool <<EMPTY_NAME>>()
		{
			return this.o_o0._oO.;
		}

		// Token: 0x06003E81 RID: 16001 RVA: 0x001B0E41 File Offset: 0x001AF041
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.o_o0._oO. = A_0;
		}

		// Token: 0x0400195C RID: 6492
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x0400195D RID: 6493
		private string <<EMPTY_NAME>>;

		// Token: 0x0400195E RID: 6494
		private DateTimeFormatEnum <<EMPTY_NAME>>;

		// Token: 0x0400195F RID: 6495
		internal o__ <<EMPTY_NAME>>;

		// Token: 0x04001960 RID: 6496
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001961 RID: 6497
		private Size <<EMPTY_NAME>>;

		// Token: 0x04001962 RID: 6498
		private bool <<EMPTY_NAME>>;
	}
}
