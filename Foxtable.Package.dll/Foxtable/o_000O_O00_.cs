using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200006F RID: 111
	internal class o_000O_O00_ : C1DateEdit
	{
		// Token: 0x060003ED RID: 1005 RVA: 0x0000DB67 File Offset: 0x0000BD67
		[CompilerGenerated]
		private virtual DropDownCalendar <<EMPTY_NAME>>()
		{
			return this.o_O.o_.;
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x0000DB6F File Offset: 0x0000BD6F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(DropDownCalendar A_0)
		{
			this.o_O.o_. = A_0;
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x0000DB78 File Offset: 0x0000BD78
		public o_000O_O00_()
		{
			base.DropDownOpened += this.o.ooO_.;
			base.KeyDown += this.o.ooO_.;
			base.PreviewKeyDown += this.o.ooO_.;
			this.o_O.o_.((DropDownCalendar)this.DropDownForm);
			base.VisualStyle = VisualStyle.System;
			base.FormatType = FormatTypeEnum.CustomFormat;
			base.CustomFormat = "yyyy-MM-dd";
			base.EmptyAsNull = true;
			this.DateTimeInput = false;
			base.MaskInfo.ShowLiterals = ShowLiteralsEnum.WhenPrevFilled;
			base.MaskInfo.EmptyAsNull = true;
			base.MaskInfo.EditMask = "0000-00-00";
			base.ErrorInfo.ShowErrorMessage = false;
			this.ShowUpDownButtons = false;
			base.ImeMode = ImeMode.Close;
			base.Calendar.TodayText = "今日";
			base.Calendar.ClearText = "清除";
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x0000DC5C File Offset: 0x0000BE5C
		public bool <<EMPTY_NAME>>()
		{
			return base.Calendar.ShowWeekNumbers;
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0000DC69 File Offset: 0x0000BE69
		public void <<EMPTY_NAME>>(bool A_0)
		{
			base.Calendar.ShowWeekNumbers = A_0;
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0000DC77 File Offset: 0x0000BE77
		public Size <<EMPTY_NAME>>()
		{
			return base.Calendar.CalendarDimensions;
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x0000DC84 File Offset: 0x0000BE84
		public void <<EMPTY_NAME>>(Size A_0)
		{
			base.Calendar.CalendarDimensions = A_0;
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x0000DC92 File Offset: 0x0000BE92
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.DropDownForm.Owner = null;
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x0000DCA0 File Offset: 0x0000BEA0
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			if (A_1.KeyCode == Keys.Down)
			{
				if (base.Parent is oO0__0Oo0 && ((oO0__0Oo0)base.Parent).FinishEditing())
				{
					SendKeys.Send("{DOWN}");
					return;
				}
			}
			else if (A_1.KeyCode == Keys.Up)
			{
				if (base.Parent is oO0__0Oo0 && ((oO0__0Oo0)base.Parent).FinishEditing())
				{
					SendKeys.Send("{UP}");
					return;
				}
			}
			else if (A_1.KeyCode == Keys.Space && Operators.CompareString(base.Text, "", true) == 0)
			{
				base.Value = Strings.Format(DateTime.Now, base.CustomFormat);
				base.SelectionStart = base.Text.Length;
			}
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0000DD64 File Offset: 0x0000BF64
		private void <<EMPTY_NAME>>(object A_0, PreviewKeyDownEventArgs A_1)
		{
			if (A_1.KeyCode == Keys.Return || A_1.KeyCode == Keys.Tab)
			{
				DateTime dateTime;
				if (Operators.CompareString(base.Text, "", true) > 0 && base.Text.Length < 10 && DateTime.TryParse(base.Text, out dateTime))
				{
					base.Value = dateTime;
					return;
				}
			}
			else
			{
				if (base.Text.Length == 5 && A_1.KeyCode >= Keys.D2 && A_1.KeyCode <= Keys.D9 && base.SelectionStart == 5)
				{
					this.SelectedText = "0";
					return;
				}
				if (base.Text.Length == 6 && base.SelectionStart == 6 && A_1.KeyCode == Keys.OemMinus)
				{
					string[] array = base.Text.Split(new char[]
					{
						'-'
					});
					SendKeys.Send("{BS}");
					SendKeys.Send("0");
					SendKeys.Send(array[1]);
					return;
				}
				if (base.Text.Length == 8 && A_1.KeyCode >= Keys.D4 && A_1.KeyCode <= Keys.D9 && base.SelectionStart == 8)
				{
					this.SelectedText = "0";
					return;
				}
				if (A_1.KeyCode == Keys.Right && Operators.CompareString(base.Text, "", true) > 0)
				{
					string[] array2 = base.Text.Split(new char[]
					{
						'-'
					});
					if (array2.Length == 3)
					{
						if (array2[2].Length >= 1)
						{
							DateTime dateTime2;
							if (DateTime.TryParse(base.Text, out dateTime2))
							{
								base.Value = dateTime2;
								if (array2[2].Length == 1)
								{
									SendKeys.Send("{TAB}");
									return;
								}
							}
						}
						else
						{
							int length = array2[2].Length;
						}
					}
				}
			}
		}

		// Token: 0x040000D8 RID: 216
		[CompilerGenerated]
		private DropDownCalendar <<EMPTY_NAME>>;
	}
}
