using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003DC RID: 988
	[DesignerGenerated]
	internal partial class o\u3002\u3002\u3002\u3002\u3000 : DropDownForm
	{
		// Token: 0x06003EEB RID: 16107 RVA: 0x001B2D8C File Offset: 0x001B0F8C
		public o\u3002\u3002\u3002\u3002\u3000()
		{
			base.Activated += this.o.o_0.;
			base.Load += this.oO00_0.0_.;
			this.o_.0oooooO0O0_. = new StringFormat();
			this.o_.0oooooO0O0_. = 6;
			this.O_O0.0.();
		}

		// Token: 0x06003EEC RID: 16108 RVA: 0x001B2DDC File Offset: 0x001B0FDC
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o_.0oooooO0O0_. != null)
				{
					this.o_.0oooooO0O0_..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06003EED RID: 16109 RVA: 0x001B2E1C File Offset: 0x001B101C
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o_.0oooooO0O0_.(new System.Windows.Forms.ListBox());
			base.SuspendLayout();
			this.O_O0.0.().Dock = DockStyle.Top;
			this.O_O0.0.().DrawMode = DrawMode.OwnerDrawFixed;
			this.O_O0.0.().FormattingEnabled = true;
			this.O_O0.0.().IntegralHeight = false;
			this.O_O0.0.().ItemHeight = 18;
			this.O_O0.0.().Location = new Point(0, 0);
			this.O_O0.0.().Name = "ListBox";
			this.O_O0.0.().Size = new Size(148, 220);
			this.O_O0.0.().TabIndex = 0;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.BorderStyle = BorderStyle.None;
			base.ClientSize = new Size(148, 220);
			base.Controls.Add(this.O_O0.0.());
			base.Name = "o....o.O";
			this.Text = "frmListBox";
			base.ResumeLayout(false);
		}

		// Token: 0x06003EEE RID: 16110 RVA: 0x001B2F25 File Offset: 0x001B1125
		[CompilerGenerated]
		internal virtual System.Windows.Forms.ListBox <<EMPTY_NAME>>()
		{
			return this.o_.0oooooO0O0_.;
		}

		// Token: 0x06003EEF RID: 16111 RVA: 0x001B2F30 File Offset: 0x001B1130
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(System.Windows.Forms.ListBox A_0)
		{
			EventHandler value = new EventHandler(this.Oo.0O_00_0o_OO.);
			KeyEventHandler value2 = new KeyEventHandler(this.o_.0oooooO0O0_.);
			DrawItemEventHandler value3 = new DrawItemEventHandler(this.O_O0.0.);
			EventHandler value4 = new EventHandler(this.O_O0.0.);
			System.Windows.Forms.ListBox listBox = this.o_.0oooooO0O0_.;
			if (listBox != null)
			{
				listBox.Click -= value;
				listBox.KeyDown -= value2;
				listBox.DrawItem -= value3;
				listBox.FontChanged -= value4;
			}
			this.o_.0oooooO0O0_. = A_0;
			listBox = this.o_.0oooooO0O0_.;
			if (listBox != null)
			{
				listBox.Click += value;
				listBox.KeyDown += value2;
				listBox.DrawItem += value3;
				listBox.FontChanged += value4;
			}
		}

		// Token: 0x06003EF0 RID: 16112 RVA: 0x001B2FD0 File Offset: 0x001B11D0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O_O0.0.().SelectedIndex >= 0)
			{
				base.OwnerControl.Value = RuntimeHelpers.GetObjectValue(this.Value);
			}
			base.CloseDropDown();
		}

		// Token: 0x06003EF1 RID: 16113 RVA: 0x001B2FFC File Offset: 0x001B11FC
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			if (A_1.KeyCode == Keys.Return || A_1.KeyCode == Keys.Space)
			{
				if (this.O_O0.0.().SelectedIndex >= 0)
				{
					base.OwnerControl.Value = RuntimeHelpers.GetObjectValue(this.Value);
				}
				A_1.SuppressKeyPress = true;
				A_1.Handled = true;
				base.CloseDropDown();
			}
		}

		// Token: 0x17000DB1 RID: 3505
		// (get) Token: 0x06003EF2 RID: 16114 RVA: 0x001B3058 File Offset: 0x001B1258
		private object Value
		{
			get
			{
				object result;
				if (this.O_O0.0.().DataSource == null)
				{
					result = this.O_O0.0.().SelectedItem;
				}
				else
				{
					result = this.O_O0.0.().SelectedValue;
				}
				return result;
			}
		}

		// Token: 0x06003EF3 RID: 16115 RVA: 0x001B308D File Offset: 0x001B128D
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O_O0.0.().Focus();
		}

		// Token: 0x06003EF4 RID: 16116 RVA: 0x001B309B File Offset: 0x001B129B
		internal int <<EMPTY_NAME>>()
		{
			return this.o_.0oooooO0O0_.;
		}

		// Token: 0x06003EF5 RID: 16117 RVA: 0x001B30A3 File Offset: 0x001B12A3
		internal void <<EMPTY_NAME>>(int A_0)
		{
			this.o_.0oooooO0O0_. = A_0;
			this.O_O0.0.().ItemHeight = (int)Math.Ceiling((double)(this.O_O0.0.().Font.Size / 9f * 12f)) + A_0;
		}

		// Token: 0x06003EF6 RID: 16118 RVA: 0x001B30DC File Offset: 0x001B12DC
		private void <<EMPTY_NAME>>(object A_0, DrawItemEventArgs A_1)
		{
			if (A_1.Index >= 0)
			{
				A_1.DrawBackground();
				A_1.DrawFocusRectangle();
				string text = "";
				if (this.O_O0.0.().DataSource != null)
				{
					if (base.OwnerControl is oo00o0o_00O)
					{
						Foxtable.WinForm.Form ooo_o._0O_0o0. = ((oo00o0o_00O)base.OwnerControl).ooo_o._0O_0o0.;
						System.Windows.Forms.Control ownerControl = base.OwnerControl;
						ListItemFormatEventArgs listItemFormatEventArgs = new ListItemFormatEventArgs(ownerControl, ooo_o._0O_0o0., (DataRowView)this.O_O0.0.().Items[A_1.Index]);
						string a_ = "ListItemFormat_" + Conversions.ToString(ownerControl.Tag);
						O00O0_oo_.OOoo0_00.O0o_O.(ooo_o._0O_0o0..O0_o_O.oOo., a_, new object[]
						{
							listItemFormatEventArgs
						}, false, ooo_o._0O_0o0..mmname + "," + ownerControl.Name, false);
						if (Operators.CompareString(listItemFormatEventArgs.Text, "", true) > 0)
						{
							text = listItemFormatEventArgs.Text;
						}
					}
					if (Operators.CompareString(text, "", true) == 0)
					{
						DataRowView dataRowView = (DataRowView)this.O_O0.0.().Items[A_1.Index];
						if (Operators.CompareString(this.O_O0.0.().DisplayMember, "", true) > 0)
						{
							text = dataRowView[this.O_O0.0.().DisplayMember].ToString();
						}
						else
						{
							text = dataRowView.ToString();
						}
					}
				}
				else
				{
					text = this.O_O0.0.().Items[A_1.Index].ToString();
				}
				A_1.Graphics.DrawString(text, A_1.Font, new SolidBrush(A_1.ForeColor), A_1.Bounds, this.o_.0oooooO0O0_.);
			}
		}

		// Token: 0x06003EF7 RID: 16119 RVA: 0x001B3278 File Offset: 0x001B1478
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o_.0oooooO0O0_..LineAlignment = StringAlignment.Center;
			this.o_.0oooooO0O0_..Alignment = StringAlignment.Near;
			this.o_.0oooooO0O0_..FormatFlags = (this.o_.0oooooO0O0_..FormatFlags | StringFormatFlags.NoWrap);
		}

		// Token: 0x06003EF8 RID: 16120 RVA: 0x001B32AE File Offset: 0x001B14AE
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O_O0.0.().ItemHeight = (int)Math.Ceiling((double)(this.O_O0.0.().Font.Size / 9f * 12f)) + this.O_O0.0.();
		}

		// Token: 0x0400198D RID: 6541
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400198E RID: 6542
		[CompilerGenerated]
		private System.Windows.Forms.ListBox <<EMPTY_NAME>>;

		// Token: 0x0400198F RID: 6543
		private StringFormat <<EMPTY_NAME>>;

		// Token: 0x04001990 RID: 6544
		internal int <<EMPTY_NAME>>;
	}
}
